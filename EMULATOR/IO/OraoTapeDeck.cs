using System.Text;

namespace ORAO_BASKET.EMULATOR.IO;

public sealed class OraoTapeDeck
{
    private const int Bit0HalfPeriodCycles = 180; // 360 ciklusa perioda -> X ~ 32 (< 51)
    private const int Bit1HalfPeriodCycles = 500; // 1000 ciklusa perioda -> X ~ 90 (>> 51)
    private const long MaxReadGapCycles = 64;
    private const long MaxWavReadGapCycles = 200_000; // 50 ms: pokriva ispis "LOADING..." između blokova

    private byte[] _tapeBytes = [];
    private int _startOffset;
    private int _byteIndex;
    private int _bitIndex;
    private long _phaseCycles;
    private long _lastReadCycle = -1;
    private bool _phaseHigh;
    private bool _isMsbBitstream;

    // WAV režim (direktna reprodukcija audio uzoraka na $87FF)
    private bool _isWav;
    private float[] _wavSamples = [];
    private int _wavSampleRate = 44100;
    private int _wavSampleIndex;
    private long _wavElapsedCycles;
    private bool _wavLevelHigh;

    // Snimanje sa $8800 (SAVE / DMEM) i trocifreni brojač trake (000-999)
    private readonly List<long> _recordToggleCycles = [];
    private long _lastWriteCycle = -1;
    private int _recordStartSampleIndex;
    private int _counterZeroOffset;
    private const long MaxRecordSilenceCycles = 2_000_000; // 2 sekunde tišine -> automatski kraj snimanja

    public bool IsLoaded => _isWav ? (_wavSamples.Length > 0 || IsRecording || !string.IsNullOrEmpty(TapeName)) : _tapeBytes.Length > 0;
    public bool IsWavTape => _isWav;
    public bool IsPlaying { get; private set; }
    public bool IsRecording { get; private set; }
    public bool HasRecordedData => _recordToggleCycles.Count >= 2 || (_isWav && _wavSamples.Length > 0);
    public double RecordedSeconds => _recordToggleCycles.Count >= 2
        ? (_recordToggleCycles[^1] - _recordToggleCycles[0]) / 1_000_000.0
        : 0.0;
    public double TotalSeconds => _isWav && _wavSampleRate > 0 ? _wavSamples.Length / (double)_wavSampleRate : 0.0;
    public double PositionSeconds => _isWav && _wavSampleRate > 0
        ? (_wavSampleIndex / (double)_wavSampleRate) + (IsRecording ? RecordedSeconds : 0.0)
        : Math.Max(0, _byteIndex - _startOffset) * 0.0054;
    public int Counter
    {
        get
        {
            int raw = (int)Math.Floor(PositionSeconds * 2.0);
            return ((raw - _counterZeroOffset) % 1000 + 1000) % 1000;
        }
    }
    public string TapeName { get; private set; } = string.Empty;

    public int ProgressPercent
    {
        get
        {
            if (_isWav)
            {
                if (_wavSamples.Length == 0)
                    return 0;

                int doneWav = Math.Clamp(_wavSampleIndex, 0, _wavSamples.Length);
                return (int)Math.Round(doneWav * 100.0 / _wavSamples.Length);
            }

            int total = _tapeBytes.Length - _startOffset;
            if (total <= 0)
                return 0;

            int done = Math.Clamp(_byteIndex - _startOffset, 0, total);
            return (int)Math.Round(done * 100.0 / total);
        }
    }

    public void LoadTapFile(string filePath)
    {
        byte[] data = File.ReadAllBytes(filePath);
        if (data.Length == 0)
            throw new InvalidDataException("Fajl kasete je prazan.");

        bool looksLikeWav = filePath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                            (data.Length >= 12 &&
                             data[0] == (byte)'R' && data[1] == (byte)'I' && data[2] == (byte)'F' && data[3] == (byte)'F' &&
                             data[8] == (byte)'W' && data[9] == (byte)'A' && data[10] == (byte)'V' && data[11] == (byte)'E');

        if (looksLikeWav)
        {
            LoadWavBytes(data, Path.GetFileName(filePath));
            return;
        }

        IsRecording = false;
        _recordToggleCycles.Clear();
        _lastWriteCycle = -1;
        _isWav = false;
        _wavSamples = [];
        _tapeBytes = data;
        TapeName = Path.GetFileName(filePath);
        bool isV134 = data.Length > 360 && data[0] == (byte)'h' && data[1] == 0x01 && data[2] == 0x00;
        _isMsbBitstream = !isV134 && IsV154TapeFormat(data);
        _startOffset = isV134
            ? DetectTapeStreamStart(data)
            : (_isMsbBitstream && (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0);
        Rewind();
    }

    private void LoadWavBytes(byte[] data, string fileName)
    {
        if (data.Length < 44 ||
            data[0] != (byte)'R' || data[1] != (byte)'I' || data[2] != (byte)'F' || data[3] != (byte)'F' ||
            data[8] != (byte)'W' || data[9] != (byte)'A' || data[10] != (byte)'V' || data[11] != (byte)'E')
        {
            throw new InvalidDataException("Neispravan RIFF/WAVE zaglavlje.");
        }

        ushort audioFormat = 0;
        ushort channels = 0;
        int sampleRate = 0;
        ushort bitsPerSample = 0;
        int dataOffset = -1;
        int dataSize = 0;

        int pos = 12;
        while (pos + 8 <= data.Length)
        {
            string chunkId = Encoding.ASCII.GetString(data, pos, 4);
            int chunkSize = BitConverter.ToInt32(data, pos + 4);
            int chunkDataStart = pos + 8;

            if (chunkSize < 0 || chunkDataStart + chunkSize > data.Length)
                break;

            if (chunkId == "fmt " && chunkSize >= 16)
            {
                audioFormat = BitConverter.ToUInt16(data, chunkDataStart);
                channels = BitConverter.ToUInt16(data, chunkDataStart + 2);
                sampleRate = BitConverter.ToInt32(data, chunkDataStart + 4);
                bitsPerSample = BitConverter.ToUInt16(data, chunkDataStart + 14);
            }
            else if (chunkId == "data")
            {
                dataOffset = chunkDataStart;
                dataSize = chunkSize;
                break;
            }

            pos = chunkDataStart + chunkSize + (chunkSize & 1);
        }

        if (audioFormat != 1)
            throw new InvalidDataException("Podržan je samo nekomprimovani PCM WAV format.");
        if (channels < 1 || channels > 2)
            throw new InvalidDataException($"Nepodržan broj audio kanala: {channels}.");
        if (bitsPerSample != 8 && bitsPerSample != 16)
            throw new InvalidDataException($"Podržani su samo 8-bitni i 16-bitni PCM WAV fajlovi (dobijeno: {bitsPerSample}-bit).");
        if (sampleRate <= 0 || dataOffset < 0 || dataSize <= 0)
            throw new InvalidDataException("WAV fajl ne sadrži validne audio podatke.");

        int bytesPerSample = bitsPerSample / 8;
        int frameBytes = bytesPerSample * channels;
        int frameCount = dataSize / frameBytes;
        float[] samples = new float[frameCount];

        for (int i = 0; i < frameCount; i++)
        {
            int frameStart = dataOffset + i * frameBytes;
            if (bitsPerSample == 8)
            {
                float sum = 0f;
                for (int ch = 0; ch < channels; ch++)
                {
                    sum += (data[frameStart + ch] - 128) / 128f;
                }
                samples[i] = sum / channels;
            }
            else
            {
                float sum = 0f;
                for (int ch = 0; ch < channels; ch++)
                {
                    short pcm = BitConverter.ToInt16(data, frameStart + ch * 2);
                    sum += pcm / 32768f;
                }
                samples[i] = sum / channels;
            }
        }

        IsRecording = false;
        _recordToggleCycles.Clear();
        _lastWriteCycle = -1;
        _isWav = true;
        _tapeBytes = [];
        _wavSamples = samples;
        _wavSampleRate = sampleRate;
        TapeName = fileName;
        Rewind();
    }

    public void InsertBlankTapeAndRecord(string tapeName = "Nova kaseta.wav")
    {
        IsPlaying = false;
        IsRecording = true;
        _isWav = true;
        _tapeBytes = [];
        _wavSamples = [];
        _wavSampleRate = 44100;
        _wavSampleIndex = 0;
        _wavElapsedCycles = 0;
        _wavLevelHigh = false;
        _lastReadCycle = -1;
        _recordStartSampleIndex = 0;
        _counterZeroOffset = 0;
        _recordToggleCycles.Clear();
        _lastWriteCycle = -1;
        TapeName = tapeName;
    }

    public void StartRecording()
    {
        if (!IsLoaded && string.IsNullOrEmpty(TapeName))
        {
            InsertBlankTapeAndRecord();
            return;
        }

        if (!_isWav)
        {
            throw new InvalidOperationException("Sekvencijalno snimanje je podržano na praznoj ili WAV kaseti.");
        }

        IsPlaying = false;
        IsRecording = true;
        _recordStartSampleIndex = Math.Clamp(_wavSampleIndex, 0, _wavSamples.Length);
        _recordToggleCycles.Clear();
        _lastWriteCycle = -1;
    }

    public void ResetCounter()
    {
        _counterZeroOffset = (int)Math.Floor(PositionSeconds * 2.0);
    }

    public void StepTape(double deltaSeconds)
    {
        if (IsRecording)
            FinalizeRecording();

        if (!_isWav || _wavSamples.Length == 0)
            return;

        IsPlaying = false;
        _lastReadCycle = -1;
        int deltaSamples = (int)Math.Round(deltaSeconds * _wavSampleRate);
        _wavSampleIndex = Math.Clamp(_wavSampleIndex + deltaSamples, 0, _wavSamples.Length);
        _wavElapsedCycles = (long)(_wavSampleIndex * 1_000_000.0 / _wavSampleRate);
    }

    public void RecordPortToggle(long cpuCycles)
    {
        if (!IsRecording)
            return;

        _recordToggleCycles.Add(cpuCycles);
        _lastWriteCycle = cpuCycles;
    }

    public void Play()
    {
        if (IsRecording)
            FinalizeRecording();

        if (!IsLoaded)
            return;

        if (_isWav)
        {
            if (_wavSampleIndex >= _wavSamples.Length)
                Rewind();
        }
        else if (_byteIndex >= _tapeBytes.Length)
        {
            Rewind();
        }

        _lastReadCycle = -1;
        IsPlaying = true;
    }

    public void Stop()
    {
        if (IsRecording)
            FinalizeRecording();

        IsPlaying = false;
        _lastReadCycle = -1;
    }

    public void FinalizeRecording()
    {
        if (!IsRecording)
            return;

        IsRecording = false;
        _lastWriteCycle = -1;

        if (_recordToggleCycles.Count < 2)
        {
            return;
        }

        const int sampleRate = 44100;
        const long maxIdleGapCycles = 500_000; // 0.5s maks. pauza između OPENW/WRITE/CLOSEW blokova
        int prefixLen = Math.Clamp(_recordStartSampleIndex, 0, _wavSamples.Length);
        int leadSamples = prefixLen > 0 ? sampleRate / 2 : sampleRate / 10; // 0.5s razmak između programa
        const int tailSamples = sampleRate / 5; // 200 ms tišine na kraju

        long[] adjustedCycles = new long[_recordToggleCycles.Count];
        adjustedCycles[0] = 0;
        for (int k = 1; k < _recordToggleCycles.Count; k++)
        {
            long dt = _recordToggleCycles[k] - _recordToggleCycles[k - 1];
            if (dt > maxIdleGapCycles)
                dt = maxIdleGapCycles;
            else if (dt < 0)
                dt = 0;
            adjustedCycles[k] = adjustedCycles[k - 1] + dt;
        }

        long totalCycles = Math.Max(1, adjustedCycles[^1]);
        int activeSamples = (int)Math.Ceiling(totalCycles * (sampleRate / 1_000_000.0)) + 1;

        int segmentLen = leadSamples + activeSamples + tailSamples;
        float[] combined = new float[prefixLen + segmentLen];
        if (prefixLen > 0)
            Array.Copy(_wavSamples, 0, combined, 0, prefixLen);

        int toggleIdx = 0;
        bool levelHigh = false;
        double cyclesPerSample = 1_000_000.0 / sampleRate;

        for (int i = 0; i < activeSamples; i++)
        {
            long cycle = (long)(i * cyclesPerSample);
            while (toggleIdx < adjustedCycles.Length && adjustedCycles[toggleIdx] <= cycle)
            {
                levelHigh = !levelHigh;
                toggleIdx++;
            }

            combined[prefixLen + leadSamples + i] = levelHigh ? 0.6f : -0.6f;
        }

        _isWav = true;
        _wavSampleRate = sampleRate;
        _wavSamples = combined;
        _wavSampleIndex = combined.Length; // Ostaje na kraju snimka radi sledećeg sekvencijalnog snimanja
        _wavElapsedCycles = (long)(_wavSampleIndex * 1_000_000.0 / _wavSampleRate);
        _wavLevelHigh = false;
        _recordToggleCycles.Clear();
    }

    public void SaveRecordedWav(string filePath)
    {
        if (IsRecording)
            FinalizeRecording();

        if (!_isWav || _wavSamples.Length == 0)
            throw new InvalidOperationException("Nema snimljenog sadržaja na kaseti.");

        byte[] wavBytes = BuildPcm8Wav(_wavSamples, _wavSampleRate);
        File.WriteAllBytes(filePath, wavBytes);
        TapeName = Path.GetFileName(filePath);
    }

    private static byte[] BuildPcm8Wav(float[] samples, int sampleRate)
    {
        int dataSize = samples.Length;
        byte[] wav = new byte[44 + dataSize];

        Encoding.ASCII.GetBytes("RIFF", wav.AsSpan(0, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(4, 4), 36 + dataSize);
        Encoding.ASCII.GetBytes("WAVE", wav.AsSpan(8, 4));
        Encoding.ASCII.GetBytes("fmt ", wav.AsSpan(12, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(16, 4), 16); // PCM fmt chunk size
        BitConverter.TryWriteBytes(wav.AsSpan(20, 2), (ushort)1); // PCM
        BitConverter.TryWriteBytes(wav.AsSpan(22, 2), (ushort)1); // Mono
        BitConverter.TryWriteBytes(wav.AsSpan(24, 4), sampleRate);
        BitConverter.TryWriteBytes(wav.AsSpan(28, 4), sampleRate); // ByteRate = SampleRate * 1 * 1
        BitConverter.TryWriteBytes(wav.AsSpan(32, 2), (ushort)1); // BlockAlign
        BitConverter.TryWriteBytes(wav.AsSpan(34, 2), (ushort)8); // BitsPerSample
        Encoding.ASCII.GetBytes("data", wav.AsSpan(36, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(40, 4), dataSize);

        for (int i = 0; i < samples.Length; i++)
        {
            int pcm = (int)Math.Round(samples[i] * 127f + 128f);
            wav[44 + i] = (byte)Math.Clamp(pcm, 0, 255);
        }

        return wav;
    }

    public void Rewind()
    {
        IsPlaying = false;
        _byteIndex = _startOffset;
        _bitIndex = 0;
        _phaseCycles = 0;
        _phaseHigh = false;
        _wavSampleIndex = 0;
        _wavElapsedCycles = 0;
        _wavLevelHigh = false;
        _lastReadCycle = -1;
    }

    public byte ReadPort(long cpuCycles)
    {
        if (_isWav)
            return ReadWavPort(cpuCycles);

        if (!IsPlaying || _byteIndex >= _tapeBytes.Length)
            return 0xFF;

        if (_lastReadCycle < 0)
        {
            _lastReadCycle = cpuCycles;
            return _phaseHigh ? (byte)0xFF : (byte)0xBF;
        }

        long delta = cpuCycles - _lastReadCycle;
        _lastReadCycle = cpuCycles;

        // Ako CPU obrađuje bajt/ekran između dva čitanja ($87FF), ne troši cikluse narednog bita
        if (delta > 0 && delta <= MaxReadGapCycles)
        {
            _phaseCycles += delta;

            while (IsPlaying && _byteIndex < _tapeBytes.Length)
            {
                int bitShift = _isMsbBitstream ? (7 - _bitIndex) : _bitIndex;
                bool bitIsOne = ((_tapeBytes[_byteIndex] >> bitShift) & 1) != 0;
                int halfPeriod = bitIsOne ? Bit1HalfPeriodCycles : Bit0HalfPeriodCycles;

                if (_phaseCycles < halfPeriod)
                    break;

                _phaseCycles -= halfPeriod;
                _phaseHigh = !_phaseHigh;

                if (!_phaseHigh)
                {
                    _bitIndex++;
                    if (_bitIndex >= 8)
                    {
                        _bitIndex = 0;
                        _byteIndex++;
                        if (_byteIndex >= _tapeBytes.Length)
                        {
                            IsPlaying = false;
                            return 0xFF;
                        }
                    }
                }
            }
        }

        return _phaseHigh ? (byte)0xFF : (byte)0xBF;
    }

    private byte ReadWavPort(long cpuCycles)
    {
        if (!IsPlaying || _wavSampleIndex >= _wavSamples.Length)
            return 0xFF;

        if (_lastReadCycle < 0)
        {
            _lastReadCycle = cpuCycles;
        }
        else
        {
            long delta = cpuCycles - _lastReadCycle;
            _lastReadCycle = cpuCycles;

            if (delta > 0 && delta <= MaxWavReadGapCycles)
            {
                _wavElapsedCycles += delta;
                _wavSampleIndex = (int)((_wavElapsedCycles * _wavSampleRate) / 1_000_000L);

                if (_wavSampleIndex >= _wavSamples.Length)
                {
                    _wavSampleIndex = _wavSamples.Length;
                    IsPlaying = false;
                    return 0xFF;
                }
            }
        }

        float s = _wavSamples[_wavSampleIndex];
        if (s > 0.02f)
            _wavLevelHigh = true;
        else if (s < -0.02f)
            _wavLevelHigh = false;

        return _wavLevelHigh ? (byte)0xFF : (byte)0xBF;
    }

    public bool IsActivelyReading(long cpuCycles)
    {
        return IsPlaying && _lastReadCycle >= 0 && (cpuCycles - _lastReadCycle) < 20_000;
    }

    public bool IsActivelyWriting(long cpuCycles)
    {
        return IsRecording && _lastWriteCycle >= 0 && (cpuCycles - _lastWriteCycle) < 100_000;
    }

    public void CheckAutoStop(long cpuCycles)
    {
        if (IsPlaying && _lastReadCycle >= 0 && ProgressPercent >= 100 && (cpuCycles - _lastReadCycle) > 250_000)
        {
            Stop();
        }

    }

    private static bool IsV154TapeFormat(byte[] data)
    {
        if (data.Length < 16)
            return false;

        int checkStart = (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0;
        int ones = 0;
        for (int i = checkStart; i < Math.Min(data.Length, checkStart + 16); i++)
        {
            if (data[i] == 0xFF)
                ones++;
        }
        return ones >= 4;
    }

    private static int DetectTapeStreamStart(byte[] data)
    {
        if (data.Length > 360 && data[0] == (byte)'h' && data[1] == 0x01 && data[2] == 0x00)
        {
            for (int i = 360; i < data.Length; i++)
            {
                if (data[i] == 0xFF)
                    return i;
            }
            return 360;
        }

        return 0;
    }
}