/******************************************************************************
 * Class name    : OraoMemoryMap                                              *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Memorijska mapa punog 64 KB adresnog prostora ($0000-$FFFF),               *
 * upravljanje RAM, VRAM, I/O oblastima i 8/16 KB ROM slikama.                *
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
 ****************************************/

namespace ORAO_BASKET.EMULATOR.Emulation;

public sealed class OraoMemoryMap
{
    public const int TotalAddressSpaceSize = 0x10000; // 64 KB
    public const ushort RamStart = 0x0000;
    public const int RamSize = 0x6000; // 24 KB
    public const ushort VideoRamStart = 0x6000;
    public const int VideoRamSize = 0x2000; // 8 KB
    public const ushort IoStart = 0x8000;
    public const int IoSize = 0x4000; // 16 KB ($8000-$BFFF)
    public const ushort RomC000Start = 0xC000;
    public const int RomBlockSize = 0x2000; // 8 KB
    public const int Rom16KSize = 0x4000;   // 16 KB
    public const ushort RomE000Start = 0xE000;

    private readonly byte[] _memory = new byte[TotalAddressSpaceSize];
    private bool _romC000Loaded;
    private bool _romE000Loaded;

    public string RomC000Name { get; private set; } = string.Empty;
    public string RomE000Name { get; private set; } = string.Empty;
    public bool IsRomC000Loaded => _romC000Loaded;
    public bool IsRomE000Loaded => _romE000Loaded;

    public OraoMemoryMap()
    {
        ClearAll(0xFF);
    }

    public ReadOnlySpan<byte> AsSpan(int start, int length) => _memory.AsSpan(start, length);

    public byte[] RawArray => _memory;

    public void ClearAll(byte fillValue = 0xFF)
    {
        Array.Fill(_memory, fillValue);
        _romC000Loaded = false;
        _romE000Loaded = false;
        RomC000Name = string.Empty;
        RomE000Name = string.Empty;
    }

    public void ClearRam()
    {
        Array.Fill(_memory, (byte)0x00, RamStart, RamSize);
        Array.Fill(_memory, (byte)0x00, VideoRamStart, VideoRamSize);
        Array.Fill(_memory, (byte)0xFF, IoStart, IoSize);
    }

    public void LoadRom8K(string filePath, ushort targetStartAddress)
    {
        byte[] data = File.ReadAllBytes(filePath);
        LoadRom8K(data, targetStartAddress, Path.GetFileName(filePath));
    }

    public void LoadRom8K(ReadOnlySpan<byte> data, ushort targetStartAddress, string sourceName = "ROM")
    {
        if (targetStartAddress != RomC000Start && targetStartAddress != RomE000Start)
        {
            throw new ArgumentException(
                "8 KB ROM blokovi se učitavaju na $C000 ili $E000.",
                nameof(targetStartAddress));
        }

        if (data.Length != RomBlockSize)
        {
            throw new ArgumentException(
                $"Očekivan je ROM od tačno {RomBlockSize} bajtova (8 KB), a dobijeno je {data.Length} bajtova.",
                nameof(data));
        }

        data.CopyTo(_memory.AsSpan(targetStartAddress, RomBlockSize));

        if (targetStartAddress == RomC000Start)
        {
            _romC000Loaded = true;
            RomC000Name = sourceName;
        }
        else
        {
            _romE000Loaded = true;
            RomE000Name = sourceName;
        }
    }

    public void LoadRom16K(string filePath)
    {
        byte[] data = File.ReadAllBytes(filePath);
        LoadRom16K(data, Path.GetFileName(filePath));
    }

    public void LoadRom16K(ReadOnlySpan<byte> data, string sourceName = "ROM16K")
    {
        if (data.Length != Rom16KSize)
        {
            throw new ArgumentException(
                $"Očekivan je ROM od tačno {Rom16KSize} bajtova (16 KB), a dobijeno je {data.Length} bajtova.",
                nameof(data));
        }

        LoadRom8K(data[..RomBlockSize], RomC000Start, sourceName);
        LoadRom8K(data.Slice(RomBlockSize, RomBlockSize), RomE000Start, sourceName);
    }

    public byte Read(ushort address) => _memory[address];

    public void Write(ushort address, byte value)
    {
        if (_romC000Loaded && address >= RomC000Start && address < RomE000Start)
        {
            return;
        }

        if (_romE000Loaded && address >= RomE000Start)
        {
            return;
        }

        _memory[address] = value;
    }

    public byte ReadDebug(ushort address) => _memory[address];

    public void WriteDebug(ushort address, byte value) => _memory[address] = value;
}