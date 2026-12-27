/******************************************************************************
 * Class name    : OraoMemoryDump                                             *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Učitavanje i čuvanje snimaka memorije emulatora u formatima                *
 * 32 KB snapshot (.dmp), 32/64 KB sirovi binarni i 64 KB heks tekst.         *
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

using ORAO_BASKET.EMULATOR.Emulation;
using System.Globalization;
using System.Text;

namespace ORAO_BASKET.EMULATOR.IO;

public enum OraoMemoryDumpKind
{
    Snapshot32KWithCpuHeader,
    RawRam32K,
    RawMemory64K,
    HexText64K
}

public readonly record struct OraoMemoryDumpLoadResult(
    OraoMemoryDumpKind Kind,
    bool CpuRestored,
    int BytesLoaded);

public static class OraoMemoryDump
{
    public const int HeaderSize = 32;
    public const int RamAndVideoSize = 0x8000; // 32768 B ($0000-$7FFF)
    public const int FullMemorySize = OraoMemoryMap.TotalAddressSpaceSize; // 65536 B ($0000-$FFFF)
    public const int Snapshot32KFileSize = HeaderSize + RamAndVideoSize; // 32800 B (npr. igra.dmp)
    public const int Snapshot64KFileSize = HeaderSize + FullMemorySize;  // 65568 B

    private const uint DefaultFrameCycleCount = 20_000;

    public static byte[] CreateSnapshot32KBytes(OraoMachine machine)
    {
        ArgumentNullException.ThrowIfNull(machine);

        byte[] buffer = new byte[Snapshot32KFileSize];
        WriteCpuHeader(buffer.AsSpan(0, HeaderSize), machine.Cpu);
        Buffer.BlockCopy(machine.Memory, 0, buffer, HeaderSize, RamAndVideoSize);
        return buffer;
    }

    public static byte[] CreateRaw64KBytes(OraoMachine machine)
    {
        ArgumentNullException.ThrowIfNull(machine);

        byte[] buffer = new byte[FullMemorySize];
        Buffer.BlockCopy(machine.Memory, 0, buffer, 0, FullMemorySize);
        return buffer;
    }

    public static string CreateHexText64K(OraoMachine machine)
    {
        ArgumentNullException.ThrowIfNull(machine);

        byte[] mem = machine.Memory;
        var cpu = machine.Cpu;
        var sb = new StringBuilder(FullMemorySize * 4);

        sb.AppendLine("; ORAO BASKET — Dump memorije (65536 bajtova, $0000-$FFFF)");
        sb.AppendLine($"; PC=${cpu.Pc:X4} A=${cpu.A:X2} X=${cpu.X:X2} Y=${cpu.Y:X2} SP=${cpu.Sp:X2} P=${cpu.Flags:X2}");
        sb.AppendLine();

        for (int addr = 0; addr < FullMemorySize; addr += 16)
        {
            sb.Append($"{addr:X4}: ");
            for (int i = 0; i < 16; i++)
            {
                sb.Append($"{mem[addr + i]:X2} ");
                if (i == 7)
                    sb.Append(' ');
            }

            sb.Append(" |");
            for (int i = 0; i < 16; i++)
            {
                byte b = mem[addr + i];
                char ch = b is >= 0x20 and <= 0x7E ? (char)b : '.';
                sb.Append(ch);
            }
            sb.AppendLine("|");
        }

        return sb.ToString();
    }

    public static OraoMemoryDumpLoadResult LoadFromFile(string filePath, OraoMachine machine)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(machine);

        string ext = Path.GetExtension(filePath);
        if (ext.Equals(".txt", StringComparison.OrdinalIgnoreCase))
        {
            string text = File.ReadAllText(filePath);
            return LoadFromHexText(text, machine);
        }

        byte[] data = File.ReadAllBytes(filePath);
        return LoadFromBytes(data, machine);
    }

    public static OraoMemoryDumpLoadResult LoadFromBytes(ReadOnlySpan<byte> data, OraoMachine machine)
    {
        ArgumentNullException.ThrowIfNull(machine);

        if (data.Length == Snapshot32KFileSize)
        {
            PrepareMachineForDumpLoad(machine);
            data.Slice(HeaderSize, RamAndVideoSize).CopyTo(machine.Memory.AsSpan(0, RamAndVideoSize));
            RestoreCpuHeader(data[..HeaderSize], machine.Cpu);
            return new OraoMemoryDumpLoadResult(OraoMemoryDumpKind.Snapshot32KWithCpuHeader, CpuRestored: true, RamAndVideoSize);
        }

        if (data.Length == RamAndVideoSize)
        {
            PrepareMachineForDumpLoad(machine);
            data.CopyTo(machine.Memory.AsSpan(0, RamAndVideoSize));
            return new OraoMemoryDumpLoadResult(OraoMemoryDumpKind.RawRam32K, CpuRestored: false, RamAndVideoSize);
        }

        if (data.Length == FullMemorySize)
        {
            PrepareMachineForDumpLoad(machine);
            data[..RamAndVideoSize].CopyTo(machine.Memory.AsSpan(0, RamAndVideoSize));
            return new OraoMemoryDumpLoadResult(OraoMemoryDumpKind.RawMemory64K, CpuRestored: false, FullMemorySize);
        }

        if (data.Length == Snapshot64KFileSize)
        {
            PrepareMachineForDumpLoad(machine);
            data.Slice(HeaderSize, RamAndVideoSize).CopyTo(machine.Memory.AsSpan(0, RamAndVideoSize));
            RestoreCpuHeader(data[..HeaderSize], machine.Cpu);
            return new OraoMemoryDumpLoadResult(OraoMemoryDumpKind.Snapshot32KWithCpuHeader, CpuRestored: true, FullMemorySize);
        }

        throw new InvalidDataException(
            $"Nepodržana veličina DMP fajla ({data.Length} bajtova). " +
            $"Očekivano je {Snapshot32KFileSize} B (32 KB + CPU stanje), {RamAndVideoSize} B (32 KB RAM) ili {FullMemorySize} B (64 KB).");
    }

    public static OraoMemoryDumpLoadResult LoadFromHexText(string text, OraoMachine machine)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(machine);

        byte[] parsed = new byte[FullMemorySize];
        bool[] written = new bool[FullMemorySize];
        int count = 0;

        byte? cpuA = null, cpuX = null, cpuY = null, cpuSp = null, cpuP = null;
        ushort? cpuPc = null;

        using var reader = new StringReader(text);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0)
                continue;

            if (trimmed.StartsWith(';'))
            {
                TryParseCpuCommentLine(trimmed, ref cpuPc, ref cpuA, ref cpuX, ref cpuY, ref cpuSp, ref cpuP);
                continue;
            }

            int colonIdx = trimmed.IndexOf(':');
            if (colonIdx <= 0)
                continue;

            if (!int.TryParse(trimmed[..colonIdx].Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int baseAddr))
                continue;

            if (baseAddr is < 0 or >= FullMemorySize)
                continue;

            string rest = trimmed[(colonIdx + 1)..];
            int pipeIdx = rest.IndexOf('|');
            if (pipeIdx >= 0)
                rest = rest[..pipeIdx];

            string[] tokens = rest.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length && baseAddr + i < FullMemorySize; i++)
            {
                if (byte.TryParse(tokens[i], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte val))
                {
                    int addr = baseAddr + i;
                    parsed[addr] = val;
                    if (!written[addr])
                    {
                        written[addr] = true;
                        count++;
                    }
                }
            }
        }

        if (count == 0)
            throw new InvalidDataException("Tekstualni dump ne sadrži prepoznatljive heksadecimalne bajtove (format AAAA: HH HH ...).");

        PrepareMachineForDumpLoad(machine);
        Buffer.BlockCopy(parsed, 0, machine.Memory, 0, RamAndVideoSize);

        bool cpuRestored = false;
        if (cpuPc.HasValue && cpuA.HasValue && cpuX.HasValue && cpuY.HasValue && cpuSp.HasValue && cpuP.HasValue)
        {
            machine.Cpu.Pc = cpuPc.Value;
            machine.Cpu.A = cpuA.Value;
            machine.Cpu.X = cpuX.Value;
            machine.Cpu.Y = cpuY.Value;
            machine.Cpu.Sp = cpuSp.Value;
            machine.Cpu.Flags = (byte)(cpuP.Value | Cpu6502.UnusedFlag);
            cpuRestored = true;
        }

        return new OraoMemoryDumpLoadResult(OraoMemoryDumpKind.HexText64K, cpuRestored, count);
    }

    private static void PrepareMachineForDumpLoad(OraoMachine machine)
    {
        machine.Tape.Stop();
        machine.ClearAutoType();
        machine.Audio.Reset();
    }

    private static void WriteCpuHeader(Span<byte> header, Cpu6502 cpu)
    {
        header.Clear();
        header[0] = cpu.A;
        header[1] = cpu.Flags;
        header[2] = cpu.X;
        header[3] = cpu.Y;
        header[4] = cpu.Sp;
        header[5] = 0x00;
        header[6] = (byte)(cpu.Pc & 0xFF);
        header[7] = (byte)((cpu.Pc >> 8) & 0xFF);
        header[8] = (byte)(DefaultFrameCycleCount & 0xFF);
        header[9] = (byte)((DefaultFrameCycleCount >> 8) & 0xFF);
        header[10] = (byte)((DefaultFrameCycleCount >> 16) & 0xFF);
        header[11] = (byte)((DefaultFrameCycleCount >> 24) & 0xFF);
    }

    private static void RestoreCpuHeader(ReadOnlySpan<byte> header, Cpu6502 cpu)
    {
        cpu.A = header[0];
        cpu.Flags = (byte)(header[1] | Cpu6502.UnusedFlag);
        cpu.X = header[2];
        cpu.Y = header[3];
        cpu.Sp = header[4];
        cpu.Pc = (ushort)(header[6] | (header[7] << 8));
    }

    private static void TryParseCpuCommentLine(
        string line,
        ref ushort? pc,
        ref byte? a,
        ref byte? x,
        ref byte? y,
        ref byte? sp,
        ref byte? p)
    {
        string[] parts = line[1..].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        foreach (string part in parts)
        {
            int eq = part.IndexOf('=');
            if (eq <= 0)
                continue;

            string key = part[..eq].Trim().ToUpperInvariant();
            string valStr = part[(eq + 1)..].Trim().TrimStart('$');

            switch (key)
            {
                case "PC" when ushort.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort pcVal):
                    pc = pcVal;
                    break;
                case "A" when byte.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte aVal):
                    a = aVal;
                    break;
                case "X" when byte.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte xVal):
                    x = xVal;
                    break;
                case "Y" when byte.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte yVal):
                    y = yVal;
                    break;
                case "SP" when byte.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte spVal):
                    sp = spVal;
                    break;
                case "P" when byte.TryParse(valStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte pVal):
                    p = pVal;
                    break;
            }
        }
    }
}