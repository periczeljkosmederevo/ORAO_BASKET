/******************************************************************************
 * Class name    : OraoAudio                                                  *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Audio izlaz emulatora preko WinMM waveOut API-ja za 1-bitni                *
 * ORAO zvučnik (beeper) i reprodukciju zvuka virtuelne kasete.               *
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
 * Date   : 29.12.2026                  *
 * Faza 4 optimizacije: sigurnosni      *
 * finalizator (~OraoAudio), provera    *
 * _disposed u javnim metodama,         *
 * čišćenje header-a ako waveOutWrite   *
 * ne uspe, i GC.SuppressFinalize.      *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 ****************************************/

using ORAO_BASKET.EMULATOR.IO;
using System.Runtime.InteropServices;

namespace ORAO_BASKET.EMULATOR.Emulation;

public sealed class OraoAudio : IDisposable
{
    public const int SampleRate = 44100;
    public const double CpuClockHz = 1_000_000.0;
    private const double CyclesPerSample = CpuClockHz / SampleRate;
    private const int BufferCount = 8;
    private const int MaxSamplesPerFrame = 2048;
    private const double Amplitude = 7000.0;
    private const double TapeAmplitude = 9000.0;

    private const int WaveMapper = -1;
    private const int WaveFormatPcm = 1;
    private const uint WhdrDone = 0x00000001;

    private static readonly int WaveHdrSize = Marshal.SizeOf<WaveHdr>();
    private static readonly int DwFlagsOffset = (int)Marshal.OffsetOf<WaveHdr>(nameof(WaveHdr.dwFlags));

    private readonly List<(long Cycle, bool Level)> _toggleEvents = new(256);
    private readonly WaveSlot[] _slots = new WaveSlot[BufferCount];
    private readonly float[] _tapeSpeakerBuffer = new float[MaxSamplesPerFrame];

    private IntPtr _hWaveOut;
    private bool _initialized;
    private bool _speakerLevel;
    private bool _renderLevel;
    private double _prevX;
    private double _prevY;
    private int _nextSlot;
    private bool _disposed;

    public bool Enabled { get; set; } = true;

    public OraoAudio()
    {
        TryInitWaveOut();
    }

    ~OraoAudio()
    {
        Dispose(disposing: false);
    }

    public void Reset()
    {
        _toggleEvents.Clear();
        _speakerLevel = false;
        _renderLevel = false;
        _prevX = 0;
        _prevY = 0;
    }

    public void ToggleSpeaker(long cpuCycle)
    {
        if (_disposed)
            return;

        _speakerLevel = !_speakerLevel;
        if (Enabled && _initialized)
        {
            _toggleEvents.Add((cpuCycle, _speakerLevel));
        }
    }

    public void SetSpeakerLevel(long cpuCycle, bool level)
    {
        if (_disposed || _speakerLevel == level)
            return;

        _speakerLevel = level;
        if (Enabled && _initialized)
        {
            _toggleEvents.Add((cpuCycle, _speakerLevel));
        }
    }

    public void RenderFrame(
        long frameStartCycle,
        long frameEndCycle,
        double speedScale = 1.0,
        OraoTapeDeck? tape = null,
        bool allowBeeper = true)
    {
        bool doBeeper = Enabled && allowBeeper;
        bool playTape = tape is not null && tape.IsPlayingAudio;

        if (_disposed || !_initialized || (!doBeeper && !playTape) || frameEndCycle <= frameStartCycle)
        {
            _toggleEvents.Clear();
            _renderLevel = _speakerLevel;
            return;
        }

        double effectiveScale = speedScale > 1.0 ? speedScale : 1.0;
        double cyclesPerSample = CyclesPerSample * effectiveScale;
        double totalCycles = frameEndCycle - frameStartCycle;
        int sampleCount = Math.Clamp((int)Math.Round(totalCycles / cyclesPerSample), 1, MaxSamplesPerFrame);

        WaveSlot slot = _slots[_nextSlot];
        if (!slot.IsAvailable())
        {
            // Svi baferi su još u reprodukciji — preskoči frejm da latencija ne raste
            _toggleEvents.Clear();
            _renderLevel = _speakerLevel;
            return;
        }

        int eventIndex = 0;
        int eventCount = _toggleEvents.Count;

        if (playTape)
        {
            if (tape!.IsWavTape)
                tape.FillWavAudioSamples(_tapeSpeakerBuffer, sampleCount);
            else
                tape.FillTapAudioSamples(_tapeSpeakerBuffer, sampleCount);
        }

        for (int i = 0; i < sampleCount; i++)
        {
            double winStart = frameStartCycle + i * cyclesPerSample;
            double winEnd = winStart + cyclesPerSample;

            // Integracija 1-bitnog pravougaonog signala unutar prozora jednog sempla
            double cursor = winStart;
            double highCycles = 0.0;

            while (eventIndex < eventCount && _toggleEvents[eventIndex].Cycle < winEnd)
            {
                long evCycle = _toggleEvents[eventIndex].Cycle;
                if (evCycle > cursor)
                {
                    if (_renderLevel)
                        highCycles += evCycle - cursor;
                    cursor = evCycle;
                }

                _renderLevel = _toggleEvents[eventIndex].Level;
                eventIndex++;
            }

            if (winEnd > cursor && _renderLevel)
            {
                highCycles += winEnd - cursor;
            }

            double beeperSample = 0.0;
            if (doBeeper)
            {
                double duty = (highCycles / cyclesPerSample) * 2.0 - 1.0; // [-1.0, +1.0]
                double x = duty * Amplitude;

                // Jednostavan DC-blocker (high-pass) filter da membrana ne krcka kad zvuk stane
                double y = x - _prevX + 0.995 * _prevY;
                _prevX = x;
                _prevY = y;
                beeperSample = y;
            }

            double tapeSample = playTape ? _tapeSpeakerBuffer[i] * TapeAmplitude : 0.0;
            int pcm = (int)Math.Clamp(beeperSample + tapeSample, short.MinValue, short.MaxValue);
            slot.Samples[i] = (short)pcm;
        }

        _toggleEvents.Clear();
        _renderLevel = _speakerLevel;

        QueueSlot(slot, sampleCount * sizeof(short));
        _nextSlot = (_nextSlot + 1) % BufferCount;
    }

    private void TryInitWaveOut()
    {
        var format = new WaveFormatEx
        {
            wFormatTag = WaveFormatPcm,
            nChannels = 1,
            nSamplesPerSec = SampleRate,
            wBitsPerSample = 16,
            nBlockAlign = 2,
            nAvgBytesPerSec = SampleRate * 2,
            cbSize = 0
        };

        int result = waveOutOpen(out _hWaveOut, WaveMapper, ref format, IntPtr.Zero, IntPtr.Zero, 0);
        if (result != 0 || _hWaveOut == IntPtr.Zero)
        {
            _hWaveOut = IntPtr.Zero;
            _initialized = false;
            return;
        }

        for (int i = 0; i < BufferCount; i++)
        {
            _slots[i] = new WaveSlot(MaxSamplesPerFrame);
        }

        _initialized = true;
    }

    private void QueueSlot(WaveSlot slot, int byteLength)
    {
        if (slot.Prepared)
        {
            waveOutUnprepareHeader(_hWaveOut, slot.HeaderPtr, WaveHdrSize);
            slot.Prepared = false;
        }

        var hdr = new WaveHdr
        {
            lpData = slot.PinnedSamples.AddrOfPinnedObject(),
            dwBufferLength = (uint)byteLength,
            dwFlags = 0
        };
        Marshal.StructureToPtr(hdr, slot.HeaderPtr, fDeleteOld: false);

        if (waveOutPrepareHeader(_hWaveOut, slot.HeaderPtr, WaveHdrSize) == 0)
        {
            slot.Prepared = true;
            if (waveOutWrite(_hWaveOut, slot.HeaderPtr, WaveHdrSize) != 0)
            {
                waveOutUnprepareHeader(_hWaveOut, slot.HeaderPtr, WaveHdrSize);
                slot.Prepared = false;
            }
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        _disposed = true;

        if (_hWaveOut != IntPtr.Zero)
        {
            waveOutReset(_hWaveOut);

            foreach (WaveSlot slot in _slots)
            {
                if (slot is null)
                    continue;

                if (slot.Prepared)
                {
                    waveOutUnprepareHeader(_hWaveOut, slot.HeaderPtr, WaveHdrSize);
                    slot.Prepared = false;
                }

                slot.Dispose();
            }

            waveOutClose(_hWaveOut);
            _hWaveOut = IntPtr.Zero;
        }

        _initialized = false;
        if (disposing)
        {
            _toggleEvents.Clear();
        }
    }

    private sealed class WaveSlot : IDisposable
    {
        public readonly short[] Samples;
        public GCHandle PinnedSamples;
        public IntPtr HeaderPtr;
        public bool Prepared;

        public WaveSlot(int maxSamples)
        {
            Samples = new short[maxSamples];
            PinnedSamples = GCHandle.Alloc(Samples, GCHandleType.Pinned);
            HeaderPtr = Marshal.AllocHGlobal(WaveHdrSize);
        }

        public bool IsAvailable()
        {
            if (!Prepared)
                return true;

            uint flags = (uint)Marshal.ReadInt32(HeaderPtr, DwFlagsOffset);
            return (flags & WhdrDone) != 0;
        }

        public void Dispose()
        {
            if (HeaderPtr != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(HeaderPtr);
                HeaderPtr = IntPtr.Zero;
            }

            if (PinnedSamples.IsAllocated)
                PinnedSamples.Free();
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 2)]
    private struct WaveFormatEx
    {
        public ushort wFormatTag;
        public ushort nChannels;
        public uint nSamplesPerSec;
        public uint nAvgBytesPerSec;
        public ushort nBlockAlign;
        public ushort wBitsPerSample;
        public ushort cbSize;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WaveHdr
    {
        public IntPtr lpData;
        public uint dwBufferLength;
        public uint dwBytesRecorded;
        public IntPtr dwUser;
        public uint dwFlags;
        public uint dwLoops;
        public IntPtr lpNext;
        public IntPtr reserved;
    }

    [DllImport("winmm.dll")]
    private static extern int waveOutOpen(out IntPtr hWaveOut, int uDeviceId, ref WaveFormatEx lpFormat, IntPtr dwCallback, IntPtr dwInstance, int fdwOpen);

    [DllImport("winmm.dll")]
    private static extern int waveOutPrepareHeader(IntPtr hWaveOut, IntPtr lpWaveHdr, int uSize);

    [DllImport("winmm.dll")]
    private static extern int waveOutWrite(IntPtr hWaveOut, IntPtr lpWaveHdr, int uSize);

    [DllImport("winmm.dll")]
    private static extern int waveOutUnprepareHeader(IntPtr hWaveOut, IntPtr lpWaveHdr, int uSize);

    [DllImport("winmm.dll")]
    private static extern int waveOutReset(IntPtr hWaveOut);

    [DllImport("winmm.dll")]
    private static extern int waveOutClose(IntPtr hWaveOut);
}