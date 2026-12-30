/******************************************************************************
 * Class name    : OraoTapeDeck                                               *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Emulacija virtuelnog kasetofona sa podrškom za TAP i WAV trake,            *
 * reprodukciju, snimanje u realnom vremenu i četvorocifreni brojač.          *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/****************************************
 * List Of Revisions                    *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 *--------------------------------------*
 * Author : Perić Željko with Gemini AI *
 * Date   : 30.12.2026                  *
 * Dodat završni 0xFF sync rep za TAP   *
 * reprodukciju (da poslednji bit/bajt  *
 * dobije čistu silaznu ivicu) i tačna  *
 * provera kraja trake u CheckAutoStop. *
 ****************************************/

using System.Text;

namespace ORAO_BASKET.EMULATOR.IO;

public sealed class OraoTapeDeck
{
    private const int Bit0HalfPeriodCycles = 181; // 362 ciklusa perioda -> ~2762 Hz (poklapa se sa 8 uz. na 44.1 kHz)
    private const int Bit1HalfPeriodCycles = 363; // 726 ciklusa perioda -> ~1377 Hz (poklapa se sa 16 uz. na 44.1 kHz)
    private const long MaxReadGapCycles = 200_000;
    private const long MaxWavReadGapCycles = 200_000; // 200 ms: pokriva ispis "LOADING..." između blokova
    private const long AudioPauseThresholdCycles = 20_000; // 20 ms: odmah utišava pauzu između blokova
    private const long MaxBlockProcessingPauseCycles = 10_000_000; // 10 s: pokriva BASIC tokenizaciju
    private const float AudioRampStep = 1f / 96f; // ~2.2 ms fade-in/out (uklanja "tup" klikove)
    private const int TapTrailingSyncBytes = 4; // Završni 0xFF rep kao u ORAO_WAV_EXPORTER-u

    private byte[] _tapeBytes = [];
    private int _startOffset;
    private int _byteIndex;
    private int _bitIndex;
    private long _phaseCycles;
    private long _lastReadCycle = -1;
    private bool _phaseHigh;
    private bool _inBlockProcessingPause;
    private bool _releasedFromBlockPause;
    private float _audioGain;

    private bool _isMsbBitstream;
    private int _trailingSyncBytesDone;

    // WAV režim (direktna reprodukcija audio uzoraka na $87FF)
    private bool _isWav;
    private float[] _wavSamples = [];
    private int _wavSampleRate = 44100;
    private int _wavSampleIndex;
    private long _wavElapsedCycles;
    private bool _wavLevelHigh;

    // Snimanje sa $8800 (SAVE / DMEM) u realnom vremenu / overwrite-in-place i četvorocifreni brojač (0000-9999)
    private readonly List<float> _recBuffer = [];
    private readonly List<long> _tapRecToggleCycles = [];
    private long _lastWriteCycle = -1;
    private int _recordStartSampleIndex;
    private int _recordHeadIndex;
    private bool _recLevelHigh;
    private int _counterZeroOffset;
    private const long MaxActiveWriteGapCycles = 500_000; // 0.5s: pokriva pauze između blokova (OPENW/WRITE)

    public bool IsLoaded => !string.IsNullOrEmpty(TapeName) || _wavSamples.Length > 0 || _tapeBytes.Length > 0 || IsRecording;
    public bool IsWavTape => _isWav;
    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsRecording { get; private set; }
    public bool TapeSpeakerEnabled { get; set; } = true;
    public bool IsPlayingAudio => IsPlaying && !IsPaused && !IsRecording && TapeSpeakerEnabled;
    private double _audioWavCursor;
    private readonly List<(long Cycle, bool Level)> _tapAudioEvents = new(128);
    private bool _lastTapAudioLevel;

    private int _audioTapByte;
    private int _audioTapBit;
    private double _audioTapPhase;
    private bool _audioTapHigh;

    public bool HasTapeData => _isWav ? _wavSamples.Length > 0 : _tapeBytes.Length > 0;
    public double RecordedSeconds
    {
        get
        {
            if (!IsRecording)
                return 0.0;
            if (_isWav)
                return _wavSampleRate > 0 ? Math.Max(0, _recordHeadIndex - _recordStartSampleIndex) / (double)_wavSampleRate : 0.0;
            return _tapRecToggleCycles.Count >= 2
                ? Math.Max(0.0, (_tapRecToggleCycles[^1] - _tapRecToggleCycles[0]) / 1_000_000.0)
                : 0.0;
        }
    }
    public double TotalSeconds => _isWav && _wavSampleRate > 0 ? _wavSamples.Length / (double)_wavSampleRate : 0.0;

    public double PositionSeconds
    {
        get
        {
            if (_isWav && _wavSampleRate > 0)
                return (IsRecording ? _recordHeadIndex : _wavSampleIndex) / (double)_wavSampleRate;

            double baseSeconds = Math.Max(0, _byteIndex - _startOffset) * 0.0054;
            return IsRecording ? baseSeconds + RecordedSeconds : baseSeconds;
        }
    }


    public int Counter
    {
        get
        {
            int raw = (int)Math.Floor(PositionSeconds * 2.0);
            return ((raw - _counterZeroOffset) % 10000 + 10000) % 10000;
        }
    }


    public string TapeName { get; private set; } = string.Empty;

    public string LoadedFilePath { get; private set; } = string.Empty;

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

        bool looksLikeWav = filePath.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ||
                            (data.Length >= 12 &&
                             data[0] == (byte)'R' && data[1] == (byte)'I' && data[2] == (byte)'F' && data[3] == (byte)'F' &&
                             data[8] == (byte)'W' && data[9] == (byte)'A' && data[10] == (byte)'V' && data[11] == (byte)'E');

        if (looksLikeWav)
        {
            if (data.Length == 0)
            {
                IsPlaying = false;
                IsPaused = false;
                IsRecording = false;
                _recBuffer.Clear();
                _tapRecToggleCycles.Clear();
                _lastWriteCycle = -1;
                _isWav = true;
                _tapeBytes = [];
                _wavSamples = [];
                _wavSampleRate = 44100;
                _counterZeroOffset = 0;
                TapeName = Path.GetFileName(filePath);
                LoadedFilePath = filePath;
                Rewind();
                return;
            }

            LoadWavBytes(data, Path.GetFileName(filePath));
            LoadedFilePath = filePath;
            return;
        }

        LoadedFilePath = filePath;
        IsPlaying = false;
        IsPaused = false;
        IsRecording = false;
        _recBuffer.Clear();
        _tapRecToggleCycles.Clear();
        _lastWriteCycle = -1;
        _isWav = false;
        _wavSamples = [];
        _tapeBytes = data;
        _counterZeroOffset = 0;
        TapeName = Path.GetFileName(filePath);

        if (data.Length == 0)
        {
            _isMsbBitstream = true;
            _startOffset = 0;
        }
        else
        {
            bool isV134 = data.Length >= 360 && data[0] == (byte)'h' && data[1] == 0x01 && data[2] == 0x00;
            _isMsbBitstream = !isV134 && IsV154TapeFormat(data);
            _startOffset = isV134
                ? DetectTapeStreamStart(data)
                : (_isMsbBitstream && (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0);
        }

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
        _recBuffer.Clear();
        _lastWriteCycle = -1;
        _isWav = true;
        _tapeBytes = [];
        _wavSamples = samples;
        _wavSampleRate = sampleRate;
        TapeName = fileName;
        Rewind();
    }

    public void Eject()
    {
        if (IsRecording)
            FinalizeRecording();

        IsPlaying = false;
        IsPaused = false;
        IsRecording = false;
        _isWav = false;
        _tapeBytes = [];
        _wavSamples = [];
        _wavSampleRate = 44100;
        _wavSampleIndex = 0;
        _wavElapsedCycles = 0;
        _wavLevelHigh = false;
        _byteIndex = 0;
        _bitIndex = 0;
        _startOffset = 0;
        _phaseCycles = 0;
        _phaseHigh = false;
        _isMsbBitstream = false;
        _trailingSyncBytesDone = 0;
        _lastReadCycle = -1;
        _lastWriteCycle = -1;
        _recordStartSampleIndex = 0;
        _recordHeadIndex = 0;
        _recLevelHigh = false;
        _counterZeroOffset = 0;
        _recBuffer.Clear();
        _tapRecToggleCycles.Clear();
        TapeName = string.Empty;
        LoadedFilePath = string.Empty;
        _inBlockProcessingPause = false;
        _releasedFromBlockPause = false;
        _audioGain = 0f;
    }

    public void StartRecording()
    {
        if (!IsLoaded && string.IsNullOrEmpty(TapeName))
            return;

        IsPlaying = false;
        IsPaused = false;
        IsRecording = true;
        _recLevelHigh = false;
        _lastWriteCycle = -1;

        if (!_isWav)
        {
            _tapRecToggleCycles.Clear();
            return;
        }

        _wavSampleRate = _wavSampleRate > 0 ? _wavSampleRate : 44100;
        _recBuffer.Clear();
        if (_wavSamples.Length > 0)
            _recBuffer.AddRange(_wavSamples);

        _recordStartSampleIndex = Math.Clamp(_wavSampleIndex, 0, _recBuffer.Count);
        _recordHeadIndex = _recordStartSampleIndex;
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
        IsPaused = false;
        _lastReadCycle = -1;
        int deltaSamples = (int)Math.Round(deltaSeconds * _wavSampleRate);
        _wavSampleIndex = Math.Clamp(_wavSampleIndex + deltaSamples, 0, _wavSamples.Length);
        _wavElapsedCycles = (long)(_wavSampleIndex * 1_000_000.0 / _wavSampleRate);
    }

    private void WriteSamplesAtRecordHead(int count, float value)
    {
        for (int i = 0; i < count; i++)
        {
            if (_recordHeadIndex < _recBuffer.Count)
                _recBuffer[_recordHeadIndex] = value;
            else
                _recBuffer.Add(value);

            _recordHeadIndex++;
        }
    }

    public void RecordPortToggle(long cpuCycles)
    {
        if (!IsRecording || IsPaused)
            return;

        if (!_isWav)
        {
            _tapRecToggleCycles.Add(cpuCycles);
            _lastWriteCycle = cpuCycles;
            return;
        }

        if (_lastWriteCycle >= 0)
        {
            long dtCycles = cpuCycles - _lastWriteCycle;
            if (dtCycles > 0 && dtCycles <= MaxActiveWriteGapCycles)
            {
                int sampleCount = Math.Max(1, (int)Math.Round(dtCycles * (_wavSampleRate / 1_000_000.0)));
                WriteSamplesAtRecordHead(sampleCount, _recLevelHigh ? 0.6f : -0.6f);
            }
        }
        else
        {
            int firstHalfSamples = Math.Max(1, (int)Math.Round(400 * (_wavSampleRate / 1_000_000.0)));
            WriteSamplesAtRecordHead(firstHalfSamples, _recLevelHigh ? 0.6f : -0.6f);
        }

        _recLevelHigh = !_recLevelHigh;
        _lastWriteCycle = cpuCycles;
    }

    public void Play()
    {
        if (IsRecording)
            FinalizeRecording();

        if (!IsLoaded || !HasTapeData)
            return;

        if (_isWav)
        {
            if (_wavSampleIndex >= _wavSamples.Length)
                Rewind();
        }
        else if (_byteIndex >= _tapeBytes.Length && _trailingSyncBytesDone >= TapTrailingSyncBytes)
        {
            Rewind();
        }

        _lastReadCycle = -1;
        IsPaused = false;
        IsPlaying = true;

        SyncAudioCursorToPlaybackState();
    }

    public void TogglePause()
    {
        if (IsRecording)
        {
            IsPaused = !IsPaused;
            _lastWriteCycle = -1;
            return;
        }

        if (IsPlaying)
        {
            IsPlaying = false;
            IsPaused = true;
            _lastReadCycle = -1;
        }
        else if (IsPaused)
        {
            IsPaused = false;
        }
        else
        {
            IsPaused = true;
        }
    }

    public void Stop()
    {
        if (IsRecording)
            FinalizeRecording();

        IsPlaying = false;
        IsPaused = false;
        _lastReadCycle = -1;

        SyncAudioCursorToPlaybackState();
    }

    public void AdvanceFreeRun(double elapsedSeconds, long cpuCycles)
    {
        if (IsPaused)
            return;

        if (IsRecording)
        {
            if (!_isWav)
                return;

            if (!IsActivelyWriting(cpuCycles))
            {
                int silenceSamples = Math.Max(1, (int)Math.Round(elapsedSeconds * _wavSampleRate));
                WriteSamplesAtRecordHead(silenceSamples, 0f);
                _wavSampleIndex = _recordHeadIndex;
                _wavElapsedCycles = (long)(_wavSampleIndex * 1_000_000.0 / _wavSampleRate);
            }
            return;
        }

        if (!IsPlaying || IsActivelyReading(cpuCycles))
            return;

        long deltaCycles = Math.Max(1, (long)Math.Round(elapsedSeconds * 1_000_000.0));

        if (_isWav)
        {
            if (_wavSampleIndex >= _wavSamples.Length)
            {
                IsPlaying = false;
                return;
            }

            _wavElapsedCycles += deltaCycles;
            _wavSampleIndex = (int)((_wavElapsedCycles * _wavSampleRate) / 1_000_000L);
            if (_wavSampleIndex >= _wavSamples.Length)
            {
                _wavSampleIndex = _wavSamples.Length;
                IsPlaying = false;
            }
            return;
        }

        if (_byteIndex >= _tapeBytes.Length && _trailingSyncBytesDone >= TapTrailingSyncBytes)
        {
            IsPlaying = false;
            return;
        }

        _phaseCycles += deltaCycles;
        AdvanceTapeBitstream(cpuCycles, subtractPhaseFromAudioTimestamp: true);
    }

    public void FinalizeRecording()
    {
        if (!IsRecording)
            return;

        IsRecording = false;
        IsPaused = false;
        _lastWriteCycle = -1;

        if (!_isWav)
        {
            if (_tapRecToggleCycles.Count >= 2)
            {
                string fallbackName = string.IsNullOrWhiteSpace(TapeName)
                    ? "PROGRAM"
                    : Path.GetFileNameWithoutExtension(TapeName);
                _tapeBytes = DecodeTogglesToTapBytes(_tapRecToggleCycles, fallbackName);
                _isMsbBitstream = false;
                _startOffset = DetectTapeStreamStart(_tapeBytes);
                Rewind();

                if (!string.IsNullOrEmpty(LoadedFilePath))
                {
                    File.WriteAllBytes(LoadedFilePath, _tapeBytes);
                }
            }
            _tapRecToggleCycles.Clear();
            return;
        }

        _isWav = true;
        _wavSamples = _recBuffer.ToArray();
        _wavSampleIndex = Math.Clamp(_recordHeadIndex, 0, _wavSamples.Length);
        _wavElapsedCycles = (long)(_wavSampleIndex * 1_000_000.0 / _wavSampleRate);
        _wavLevelHigh = false;
        _recBuffer.Clear();

        if (!string.IsNullOrEmpty(LoadedFilePath))
        {
            File.WriteAllBytes(LoadedFilePath, BuildPcm8Wav(_wavSamples, _wavSampleRate));
        }
    }

    private static byte[] DecodeTogglesToTapBytes(List<long> toggleCycles, string fallbackName)
    {
        var segmentsBits = new List<List<int>>();
        var curBits = new List<int>(Math.Max(64, toggleCycles.Count / 2));
        long lastCycle = -1;
        long firstHalf = -1;

        for (int i = 0; i < toggleCycles.Count; i++)
        {
            long c = toggleCycles[i];
            if (lastCycle >= 0)
            {
                long dt = c - lastCycle;
                if (dt <= 0 || dt > 5000)
                {
                    if (curBits.Count > 0)
                    {
                        segmentsBits.Add(curBits);
                        curBits = [];
                    }
                    firstHalf = -1;
                }
                else if (firstHalf < 0)
                {
                    firstHalf = dt;
                }
                else
                {
                    bool long1 = firstHalf >= 300;
                    bool long2 = dt >= 300;
                    if (long1 != long2)
                    {
                        // Sinhronizacija faze na prelazu iz 0xFF zaglavlja u prvi '0' bit
                        firstHalf = dt;
                        lastCycle = c;
                        continue;
                    }

                    firstHalf = -1;
                    curBits.Add(long2 ? 1 : 0);
                }
            }
            lastCycle = c;
        }

        if (curBits.Count > 0)
            segmentsBits.Add(curBits);

        var decodedSegments = new List<byte[]>(segmentsBits.Count);
        foreach (var bits in segmentsBits)
        {
            int pos = 0;
            while (pos < bits.Count)
            {
                int idx = pos;
                int ones = 0;
                while (idx < bits.Count && bits[idx] == 1)
                {
                    ones++;
                    idx++;
                }

                if (ones >= 7 && idx < bits.Count && bits[idx] == 0)
                {
                    if (idx + 9 <= bits.Count && ReadLsbByte(bits, idx + 1) == 0x7F)
                        idx += 1;
                    else
                        idx -= 7;
                }
                else
                {
                    idx = pos;
                }

                if (idx + 8 > bits.Count)
                    break;

                bool isHeaderBlock =
                    idx + 6 * 8 <= bits.Count &&
                    ReadLsbByte(bits, idx) == 0x7F &&
                    ReadLsbByte(bits, idx + 8) == 0x1B &&
                    ReadLsbByte(bits, idx + 16) == 0x1B &&
                    ReadLsbByte(bits, idx + 24) == 0x1B &&
                    ReadLsbByte(bits, idx + 32) == 0x1B &&
                    (ReadLsbByte(bits, idx + 40) == (byte)'B' || ReadLsbByte(bits, idx + 40) == (byte)'O');

                var segBytes = new List<byte>(Math.Max(16, (bits.Count - idx) / 8));
                int maxBytes = isHeaderBlock ? 256 : int.MaxValue;
                while (idx + 8 <= bits.Count && segBytes.Count < maxBytes)
                {
                    segBytes.Add(ReadLsbByte(bits, idx));
                    idx += 8;
                }

                if (segBytes.Count > 0)
                    decodedSegments.Add(segBytes.ToArray());

                if (!isHeaderBlock)
                    break;

                // Preskoči eventualnu dopunu iza 256-bajtnog zaglavlja i pronađi sledeći 0xFF pilot
                int nextPos = idx;
                while (nextPos < bits.Count)
                {
                    int run = 0;
                    while (nextPos + run < bits.Count && bits[nextPos + run] == 1)
                        run++;

                    if (run >= 64)
                        break;

                    nextPos += run > 0 ? run : 1;
                }

                pos = nextPos;
            }
        }

        byte progType = (byte)'B';
        string cleanFallback = string.IsNullOrWhiteSpace(fallbackName) ? "PROGRAM" : fallbackName.Trim();
        byte[] progName = Encoding.ASCII.GetBytes(cleanFallback.PadRight(10)[..10]);
        ushort startAddr = 0;
        ushort byteCount = 0;
        int blockCount = 0;

        ReadOnlySpan<byte> marker = [0x7F, 0x1B, 0x1B, 0x1B, 0x1B];
        foreach (byte[] seg in decodedSegments)
        {
            int m = seg.AsSpan().IndexOf(marker);
            if (m >= 0 && m + 16 <= seg.Length)
            {
                byte t = seg[m + 5];
                if (t == (byte)'B' || t == (byte)'O')
                {
                    progType = t;
                    Array.Copy(seg, m + 6, progName, 0, 10);
                    if (t == (byte)'O' && m + 21 <= seg.Length)
                    {
                        startAddr = (ushort)(seg[m + 17] | (seg[m + 18] << 8));
                        byteCount = (ushort)(seg[m + 19] | (seg[m + 20] << 8));
                    }
                    break;
                }
            }
        }

        if (progType == (byte)'B')
        {
            ReadOnlySpan<byte> basicMarker = [0x7F, 0x1B, 0x1B, 0x1B, 0x1B, (byte)'B'];
            foreach (byte[] seg in decodedSegments)
            {
                if (seg.AsSpan().IndexOf(basicMarker) >= 0)
                    blockCount++;
            }
        }

        int totalSize = 360;
        foreach (byte[] seg in decodedSegments)
            totalSize += 256 + seg.Length;

        byte[] tap = new byte[totalSize];
        tap[0] = (byte)'h';
        tap[1] = 0x01;
        tap[2] = 0x00;
        Array.Copy(progName, 0, tap, 3, 10);
        tap[13] = progType;
        if (progType == (byte)'O')
        {
            tap[14] = (byte)(startAddr & 0xFF);
            tap[15] = (byte)((startAddr >> 8) & 0xFF);
            tap[16] = (byte)(byteCount & 0xFF);
            tap[17] = (byte)((byteCount >> 8) & 0xFF);
        }
        else
        {
            tap[14] = (byte)Math.Max(0, blockCount - 1);
        }

        int writePos = 360;
        foreach (byte[] seg in decodedSegments)
        {
            Array.Fill(tap, (byte)0xFF, writePos, 256);
            writePos += 256;
            Array.Copy(seg, 0, tap, writePos, seg.Length);
            writePos += seg.Length;
        }

        return tap;
    }

    private static byte ReadLsbByte(List<int> bits, int pos)
    {
        int v = 0;
        for (int k = 0; k < 8; k++)
            v |= bits[pos + k] << k;
        return (byte)v;
    }

    private static byte[] BuildPcm8Wav(float[] samples, int sampleRate)
    {
        int dataSize = samples.Length;
        byte[] wav = new byte[44 + dataSize];

        Encoding.ASCII.GetBytes("RIFF", wav.AsSpan(0, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(4, 4), 36 + dataSize);
        Encoding.ASCII.GetBytes("WAVE", wav.AsSpan(8, 4));
        Encoding.ASCII.GetBytes("fmt ", wav.AsSpan(12, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(16, 4), 16); // Veličina PCM fmt bloka
        BitConverter.TryWriteBytes(wav.AsSpan(20, 2), (ushort)1); // PCM format
        BitConverter.TryWriteBytes(wav.AsSpan(22, 2), (ushort)1); // Mono kanal
        BitConverter.TryWriteBytes(wav.AsSpan(24, 4), sampleRate);
        BitConverter.TryWriteBytes(wav.AsSpan(28, 4), sampleRate); // Protok bajtova (ByteRate = SampleRate * 1 * 1)
        BitConverter.TryWriteBytes(wav.AsSpan(32, 2), (ushort)1); // Poravnanje bloka (BlockAlign)
        BitConverter.TryWriteBytes(wav.AsSpan(34, 2), (ushort)8); // Broj bitova po uzorku (BitsPerSample)
        Encoding.ASCII.GetBytes("data", wav.AsSpan(36, 4));
        BitConverter.TryWriteBytes(wav.AsSpan(40, 4), dataSize);

        for (int i = 0; i < samples.Length; i++)
        {
            int pcm = (int)Math.Round(samples[i] * 127f + 128f);
            wav[44 + i] = (byte)Math.Clamp(pcm, 0, 255);
        }

        return wav;
    }

    public void ConsumeTapAudioEvents(List<(long Cycle, bool Level)> dest, out bool startLevel)
    {
        startLevel = _lastTapAudioLevel;
        dest.Clear();
        if (_tapAudioEvents.Count > 0)
        {
            dest.AddRange(_tapAudioEvents);
            _lastTapAudioLevel = _tapAudioEvents[^1].Level;
            _tapAudioEvents.Clear();
        }
        else
        {
            _lastTapAudioLevel = _phaseHigh;
        }
    }

    public void FillWavAudioSamples(float[] dest, int sampleCount)
    {
        if (!_isWav || !IsPlayingAudio || _wavSamples.Length == 0 || sampleCount <= 0)
        {
            Array.Clear(dest, 0, Math.Max(0, sampleCount));
            _audioWavCursor = _wavSampleIndex;
            _audioGain = 0f;
            return;
        }

        if (_inBlockProcessingPause)
        {
            // Meko utišavanje bez "tup" udara i zaključavanje kursora na kraju bloka
            for (int i = 0; i < sampleCount; i++)
            {
                _audioGain = Math.Max(0f, _audioGain - AudioRampStep);
                dest[i] = 0f;
            }
            _audioWavCursor = _wavSampleIndex;
            return;
        }

        double maxDrift = _wavSampleRate * 0.15;
        if (Math.Abs(_audioWavCursor - _wavSampleIndex) > maxDrift)
            _audioWavCursor = _wavSampleIndex;

        double step = _wavSampleRate / 44100.0;
        int len = _wavSamples.Length;

        for (int i = 0; i < sampleCount; i++)
        {
            int idx = (int)_audioWavCursor;
            if (idx >= len)
            {
                dest[i] = 0f;
                _audioGain = Math.Max(0f, _audioGain - AudioRampStep);
                continue;
            }

            _audioGain = Math.Min(1f, _audioGain + AudioRampStep);
            double frac = _audioWavCursor - idx;
            float s0 = _wavSamples[idx];
            float s1 = (idx + 1 < len) ? _wavSamples[idx + 1] : s0;
            dest[i] = (float)(s0 + (s1 - s0) * frac) * _audioGain;

            _audioWavCursor += step;
        }
    }

    public void FillTapAudioSamples(float[] dest, int sampleCount)
    {
        if (_isWav || !IsPlayingAudio || _tapeBytes.Length == 0 || sampleCount <= 0)
        {
            Array.Clear(dest, 0, Math.Max(0, sampleCount));
            _audioGain = 0f;
            return;
        }

        if (_inBlockProcessingPause)
        {
            for (int i = 0; i < sampleCount; i++)
            {
                _audioGain = Math.Max(0f, _audioGain - AudioRampStep);
                dest[i] = 0f;
            }
            _audioTapByte = _byteIndex;
            _audioTapBit = _bitIndex;
            _audioTapPhase = _phaseCycles;
            _audioTapHigh = _phaseHigh;
            return;
        }

        if (Math.Abs(_audioTapByte - _byteIndex) > 200)
        {
            _audioTapByte = _byteIndex;
            _audioTapBit = _bitIndex;
            _audioTapPhase = _phaseCycles;
            _audioTapHigh = _phaseHigh;
        }

        const double cyclesPerSample = 1_000_000.0 / 44_100.0;
        int len = _tapeBytes.Length;

        for (int i = 0; i < sampleCount; i++)
        {
            if (_audioTapByte >= len)
            {
                dest[i] = 0f;
                _audioGain = Math.Max(0f, _audioGain - AudioRampStep);
                continue;
            }

            _audioGain = Math.Min(1f, _audioGain + AudioRampStep);
            double remaining = cyclesPerSample;
            double highCycles = 0.0;

            while (remaining > 0.0 && _audioTapByte < len)
            {
                int bitShift = _isMsbBitstream ? (7 - _audioTapBit) : _audioTapBit;
                bool bitIsOne = ((_tapeBytes[_audioTapByte] >> bitShift) & 1) != 0;
                int halfPeriod = bitIsOne ? Bit1HalfPeriodCycles : Bit0HalfPeriodCycles;
                double untilFlip = halfPeriod - _audioTapPhase;

                if (remaining < untilFlip)
                {
                    if (_audioTapHigh)
                        highCycles += remaining;
                    _audioTapPhase += remaining;
                    remaining = 0.0;
                }
                else
                {
                    if (_audioTapHigh)
                        highCycles += untilFlip;
                    remaining -= untilFlip;
                    _audioTapPhase = 0.0;
                    _audioTapHigh = !_audioTapHigh;

                    if (!_audioTapHigh)
                    {
                        _audioTapBit++;
                        if (_audioTapBit >= 8)
                        {
                            _audioTapBit = 0;
                            _audioTapByte++;
                        }
                    }
                }
            }

            double duty = (highCycles / cyclesPerSample) * 2.0 - 1.0;
            dest[i] = (float)(duty * 0.6) * _audioGain;
        }
    }

    public void Rewind()
    {
        IsPlaying = false;
        IsPaused = false;
        _byteIndex = _startOffset;
        _bitIndex = 0;
        _trailingSyncBytesDone = 0;
        _phaseCycles = 0;
        _phaseHigh = false;
        _wavSampleIndex = 0;
        _wavElapsedCycles = 0;
        _wavLevelHigh = false;
        _lastReadCycle = -1;

        _audioWavCursor = 0;
        _tapAudioEvents.Clear();
        _lastTapAudioLevel = false;

        _audioTapByte = _startOffset;
        _audioTapBit = 0;
        _audioTapPhase = 0;
        _audioTapHigh = false;
        _inBlockProcessingPause = false;
        _releasedFromBlockPause = false;
        _audioGain = 0f;
    }

    public byte ReadPort(long cpuCycles)
    {
        if (_isWav)
            return ReadWavPort(cpuCycles);

        if (!IsPlaying || (_byteIndex >= _tapeBytes.Length && _trailingSyncBytesDone >= TapTrailingSyncBytes))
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

            if (!AdvanceTapeBitstream(cpuCycles, subtractPhaseFromAudioTimestamp: false))
                return 0xFF;
        }

        return _phaseHigh ? (byte)0xFF : (byte)0xBF;
    }

    private byte ReadWavPort(long cpuCycles)
    {
        if (!IsPlaying || _wavSampleIndex >= _wavSamples.Length)
            return 0xFF;

        _releasedFromBlockPause = false;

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

    private bool HasWavSilenceGapAhead(double minGapSeconds = 0.25, double lookaheadSeconds = 0.50)
    {
        if (!_isWav || _wavSamples.Length == 0 || _wavSampleRate <= 0)
            return false;

        int start = Math.Clamp(_wavSampleIndex, 0, _wavSamples.Length);
        int end = Math.Min(_wavSamples.Length, start + (int)(_wavSampleRate * lookaheadSeconds));
        int requiredSilentSamples = Math.Max(1, (int)(_wavSampleRate * minGapSeconds));
        const float silenceThreshold = 0.03f;

        int consecutiveSilent = 0;
        for (int i = start; i < end; i++)
        {
            if (Math.Abs(_wavSamples[i]) < silenceThreshold)
            {
                consecutiveSilent++;
                if (consecutiveSilent >= requiredSilentSamples)
                    return true;
            }
            else
            {
                consecutiveSilent = 0;
            }
        }

        // Ako smo na samom kraju WAV trake (manje od 250 ms preostalo) i sve je tišina
        return end >= _wavSamples.Length && consecutiveSilent == (end - start);
    }

    public bool IsActivelyReading(long cpuCycles)
    {
        if (!IsPlaying || _lastReadCycle < 0 || _releasedFromBlockPause)
            return false;

        long sinceRead = cpuCycles - _lastReadCycle;
        if (sinceRead >= MaxBlockProcessingPauseCycles)
            return false;

        // Kad CPU prestane da čita i ispred glave je prava pauza (>= 250 ms tišine u sledećih 500 ms),
        // zaključaj oslobađanje (_releasedFromBlockPause = true) da se traka NE bi ponovo zamrzla
        // kad naredni rekord (npr. t1) uđe u prozor pregleda unapred.
        if (_isWav && sinceRead > AudioPauseThresholdCycles && HasWavSilenceGapAhead())
        {
            _releasedFromBlockPause = true;
            return false;
        }

        return true;
    }

    public bool IsActivelyWriting(long cpuCycles)
    {
        return IsRecording && _lastWriteCycle >= 0 && (cpuCycles - _lastWriteCycle) < 100_000;
    }

    public void CheckAutoStop(long cpuCycles)
    {
        long sinceRead = cpuCycles - _lastReadCycle;

        if (IsPlaying && _lastReadCycle >= 0 && !_releasedFromBlockPause && _isWav
            && sinceRead > AudioPauseThresholdCycles && HasWavSilenceGapAhead())
        {
            _releasedFromBlockPause = true;
        }

        _inBlockProcessingPause = IsPlaying
            && _lastReadCycle >= 0
            && !_releasedFromBlockPause
            && sinceRead > AudioPauseThresholdCycles
            && sinceRead < MaxBlockProcessingPauseCycles;

        bool atEnd = _isWav
            ? _wavSampleIndex >= _wavSamples.Length
            : (_byteIndex >= _tapeBytes.Length && _trailingSyncBytesDone >= TapTrailingSyncBytes);
        if (IsPlaying && _lastReadCycle >= 0 && atEnd && sinceRead > 250_000)
        {
            _inBlockProcessingPause = false;
            _releasedFromBlockPause = false;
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

    private void SyncAudioCursorToPlaybackState()
    {
        _audioWavCursor = _wavSampleIndex;
        _tapAudioEvents.Clear();
        _lastTapAudioLevel = _phaseHigh;

        _audioTapByte = _byteIndex;
        _audioTapBit = _bitIndex;
        _audioTapPhase = _phaseCycles;
        _audioTapHigh = _phaseHigh;
        _inBlockProcessingPause = false;
        _releasedFromBlockPause = false;
        _audioGain = 0f;
    }

    private bool AdvanceTapeBitstream(long cpuCycles, bool subtractPhaseFromAudioTimestamp)
    {
        while (IsPlaying && (_byteIndex < _tapeBytes.Length || _trailingSyncBytesDone < TapTrailingSyncBytes))
        {
            byte currentByte = _byteIndex < _tapeBytes.Length ? _tapeBytes[_byteIndex] : (byte)0xFF;
            int bitShift = _isMsbBitstream ? (7 - _bitIndex) : _bitIndex;
            bool bitIsOne = ((currentByte >> bitShift) & 1) != 0;
            int halfPeriod = bitIsOne ? Bit1HalfPeriodCycles : Bit0HalfPeriodCycles;

            if (_phaseCycles < halfPeriod)
                break;

            _phaseCycles -= halfPeriod;
            _phaseHigh = !_phaseHigh;

            if (IsPlayingAudio)
            {
                long eventCycle = subtractPhaseFromAudioTimestamp ? (cpuCycles - _phaseCycles) : cpuCycles;
                _tapAudioEvents.Add((eventCycle, _phaseHigh));
            }

            if (!_phaseHigh)
            {
                _bitIndex++;
                if (_bitIndex >= 8)
                {
                    _bitIndex = 0;
                    if (_byteIndex < _tapeBytes.Length)
                    {
                        _byteIndex++;
                    }
                    else
                    {
                        _trailingSyncBytesDone++;
                        if (_trailingSyncBytesDone >= TapTrailingSyncBytes)
                        {
                            IsPlaying = false;
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }
}