/******************************************************************************
 * Class name    : OraoTapLoader                                              *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Parser ORAO TAP kasetnih formata (v1.34 i v1.54 bitstream)                 *
 * za učitavanje BASIC i višekodeksnih mašinskih programa.                    *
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
 * Dekodiranje imena programa iz TAP    *
 * zaglavlja preko YUSCII_HELPER.       *
 ****************************************/

using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET.EMULATOR.IO;

public enum OraoTapType
{
    Basic,
    ObjectCode
}

public sealed record OraoTapSegment(
    string Name,
    ushort StartAddress,
    byte[] Bytes);

public sealed record OraoTapProgram(
    OraoTapType Type,
    string Name,
    string BasicText,
    ushort StartAddress,
    byte[] ObjectBytes,
    IReadOnlyList<OraoTapSegment> Segments,
    ushort? AutoStartAddress);

public static class OraoTapLoader
{
    private static readonly byte[] BasicBlockMarker = [0x7F, 0x1B, 0x1B, 0x1B, 0x1B, (byte)'B'];
    private static readonly byte[] ObjectBlockMarker = [0x7F, 0x1B, 0x1B, 0x1B, 0x1B, (byte)'O'];

    private const byte BasicLnkToken = 0xC9;

    public static OraoTapProgram LoadFromFile(string filePath)
    {
        byte[] data = File.ReadAllBytes(filePath);
        return Parse(data, Path.GetFileNameWithoutExtension(filePath));
    }

    public static OraoTapProgram Parse(ReadOnlySpan<byte> data, string fallbackName = "PROGRAM")
    {
        if (data.Length >= 18 && data[0] == (byte)'h' && data[1] == 0x01 && data[2] == 0x00)
        {
            byte typeByte = data[13];
            if (typeByte == (byte)'B' || typeByte == (byte)'O')
                return ParseV134(data, fallbackName);

            // Prazan/oštećen v1.34 heder (npr. Teksted_103.tap): probaj sirovi tok bitova posle 360 B
            ReadOnlySpan<byte> body = data.Length > 360 ? data.Slice(360) : data;
            if (TryParseV154AnyBitOrder(body, fallbackName, out OraoTapProgram? hybridProgram))
                return hybridProgram!;

            if (body.Length != data.Length && TryParseV154AnyBitOrder(data, fallbackName, out hybridProgram))
                return hybridProgram!;

            throw new InvalidDataException(LOCALIZATION_HELPER.GetString("emu.err.tap_unknown_type", typeByte));
        }

        if (IsV154Format(data))
        {
            return ParseV154(data, fallbackName);
        }

        // Poslednja alternativa: skeniraj tok bitova bez obzira na zaglavlje / MSB ili LSB pakovanje
        if (TryParseV154AnyBitOrder(data, fallbackName, out OraoTapProgram? fallbackProgram))
            return fallbackProgram!;

        throw new InvalidDataException(LOCALIZATION_HELPER.GetString("emu.err.tap_header"));
    }

    private static OraoTapProgram ParseV134(ReadOnlySpan<byte> data, string fallbackName)
    {

        string name = YUSCII_HELPER.ConvertFromYuscii(Encoding.ASCII.GetString(data.Slice(3, 10)).Trim());
        if (string.IsNullOrEmpty(name))
            name = fallbackName;

        byte typeByte = data[13];
        if (typeByte == (byte)'B')
        {
            string basicText = ExtractBasicText(data);
            return new OraoTapProgram(
                OraoTapType.Basic,
                name,
                basicText,
                0,
                Array.Empty<byte>(),
                Array.Empty<OraoTapSegment>(),
                null);
        }

        if (typeByte == (byte)'O')
        {
            List<OraoTapSegment> segments = ExtractAllObjectSegments(data, fallbackName);
            if (segments.Count == 0)
            {
                ushort startAddr = (ushort)(data[14] | (data[15] << 8));
                ushort byteCount = (ushort)(data[16] | (data[17] << 8));
                byte[] objBytes = ExtractObjectBytes(data, 0, byteCount);
                segments.Add(new OraoTapSegment(name, startAddr, objBytes));
            }

            OraoTapSegment primary = segments[^1];
            ushort? autoStart = TryDetectAutoStartAddress(segments);

            return new OraoTapProgram(
                OraoTapType.ObjectCode,
                name,
                string.Empty,
                primary.StartAddress,
                primary.Bytes,
                segments,
                autoStart);
        }

        throw new InvalidDataException(LOCALIZATION_HELPER.GetString("emu.err.tap_unknown_type", typeByte));
    }

    private static List<OraoTapSegment> ExtractAllObjectSegments(ReadOnlySpan<byte> data, string fallbackName)
    {
        var segments = new List<OraoTapSegment>();
        int searchPos = 0;

        while (searchPos < data.Length)
        {
            int idx = data[searchPos..].IndexOf(ObjectBlockMarker);
            if (idx < 0)
                break;

            int headerOffset = searchPos + idx;
            // Struktura bloka: [0..5]=7F 1B 1B 1B 1B 'O', [6..15]=Ime (10 B), [16]=00, [17..18]=StartAddr, [19..20]=ByteCount
            if (headerOffset + 21 > data.Length)
                break;

            string segName = YUSCII_HELPER.ConvertFromYuscii(Encoding.ASCII.GetString(data.Slice(headerOffset + 6, 10)).Trim());
            if (string.IsNullOrEmpty(segName))
                segName = fallbackName;

            ushort startAddr = (ushort)(data[headerOffset + 17] | (data[headerOffset + 18] << 8));
            ushort byteCount = (ushort)(data[headerOffset + 19] | (data[headerOffset + 20] << 8));

            int dataSearchStart = headerOffset + 21;
            byte[] objBytes = ExtractObjectBytes(data, dataSearchStart, byteCount, out int nextOffset);
            segments.Add(new OraoTapSegment(segName, startAddr, objBytes));

            searchPos = nextOffset > dataSearchStart ? nextOffset : dataSearchStart;
        }

        return segments;
    }

    private static ushort? TryDetectAutoStartAddress(IReadOnlyList<OraoTapSegment> segments)
    {
        foreach (OraoTapSegment seg in segments)
        {
            // Zero-Page autostart blok (npr. $0000 sa :LMEM "...":LNK 5768)
            if (seg.StartAddress == 0x0000 || seg.Bytes.Length <= 256)
            {
                ushort? lnk = FindLnkTokenAddress(seg.Bytes);
                if (lnk.HasValue && lnk.Value > 0)
                    return lnk.Value;
            }
        }

        return null;
    }

    private static ushort? FindLnkTokenAddress(ReadOnlySpan<byte> bytes)
    {
        for (int i = 0; i < bytes.Length - 1; i++)
        {
            if (bytes[i] != BasicLnkToken)
                continue;

            int j = i + 1;
            while (j < bytes.Length && bytes[j] == (byte)' ')
                j++;

            int value = 0;
            int digits = 0;
            while (j < bytes.Length && bytes[j] >= (byte)'0' && bytes[j] <= (byte)'9')
            {
                value = value * 10 + (bytes[j] - (byte)'0');
                digits++;
                j++;
            }

            if (digits > 0 && value <= 0xFFFF)
                return (ushort)value;
        }

        return null;
    }

    private static string ExtractBasicText(ReadOnlySpan<byte> data)
    {
        var sb = new StringBuilder();
        int searchPos = 0;

        while (searchPos < data.Length)
        {
            int idx = data[searchPos..].IndexOf(BasicBlockMarker);
            if (idx < 0)
                break;

            int blockStart = searchPos + idx;
            int payloadStart = blockStart + 17; // 6 (marker+'B') + 10 (ime) + 1 (broj bloka)
            if (payloadStart >= data.Length)
                break;

            int maxBlockEnd = Math.Min(blockStart + 256, data.Length);
            int payloadEnd = payloadStart;

            // Blok se završava na max 256 bajtova ili pre niza 0xFF bajtova
            while (payloadEnd < maxBlockEnd)
            {
                if (data[payloadEnd] == 0xFF &&
                    payloadEnd + 3 < data.Length &&
                    data[payloadEnd + 1] == 0xFF &&
                    data[payloadEnd + 2] == 0xFF &&
                    data[payloadEnd + 3] == 0xFF)
                {
                    break;
                }
                payloadEnd++;
            }

            for (int i = payloadStart; i < payloadEnd; i++)
            {
                byte b = data[i];
                if (b == 0x1A || b == 0x00) // SUB / NUL kraj teksta
                {
                    return NormalizeBasicNewLines(sb.ToString());
                }

                sb.Append((char)b);
            }

            searchPos = payloadEnd;
        }

        return NormalizeBasicNewLines(sb.ToString());
    }

    private static string NormalizeBasicNewLines(string raw)
    {
        return raw.Replace("\r\n", "\r").Replace("\n", "\r").TrimEnd('\r', ' ');
    }

    private static byte[] ExtractObjectBytes(ReadOnlySpan<byte> data, int searchStart, ushort byteCount)
    {
        return ExtractObjectBytes(data, searchStart, byteCount, out _);
    }

    private static byte[] ExtractObjectBytes(ReadOnlySpan<byte> data, int searchStart, ushort byteCount, out int nextOffset)
    {
        byte expectedBl = (byte)((byteCount & 0xFF) < 255 ? (byteCount & 0xFF) + 1 : 0);
        byte expectedBh = (byte)(((byteCount >> 8) & 0xFF) < 255 ? ((byteCount >> 8) & 0xFF) + 1 : 0);
        byte[] kodMarker = [0x7F, expectedBl, expectedBh];

        if (searchStart < data.Length)
        {
            int relIdx = data[searchStart..].IndexOf(kodMarker);
            if (relIdx >= 0)
            {
                int payloadStart = searchStart + relIdx + 3;
                if (payloadStart + byteCount <= data.Length)
                {
                    nextOffset = payloadStart + byteCount;
                    return data.Slice(payloadStart, byteCount).ToArray();
                }
            }
        }

        // Alternativa: poslednjih byteCount bajtova
        if (data.Length >= byteCount)
        {
            nextOffset = data.Length;
            return data[^byteCount..].ToArray();
        }

        throw new InvalidDataException(LOCALIZATION_HELPER.GetString("emu.err.tap_truncated"));
    }

    private static bool IsV154Format(ReadOnlySpan<byte> data)
    {
        if (data.Length < 32)
            return false;

        int start = (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0;
        int ffCount = 0;
        for (int i = start; i < Math.Min(data.Length, start + 16); i++)
        {
            if (data[i] == 0xFF)
                ffCount++;
        }
        return ffCount >= 4;
    }

    private static OraoTapProgram ParseV154(ReadOnlySpan<byte> data, string fallbackName)
    {
        if (TryParseV154AnyBitOrder(data, fallbackName, out OraoTapProgram? program))
            return program!;

        throw new InvalidDataException(LOCALIZATION_HELPER.GetString("emu.err.tap_v154_blocks"));
    }

    private static bool TryParseV154AnyBitOrder(ReadOnlySpan<byte> data, string fallbackName, out OraoTapProgram? program)
    {
        if (TryParseBitstream(data, msbFirst: true, fallbackName, out program))
            return true;

        return TryParseBitstream(data, msbFirst: false, fallbackName, out program);
    }

    private static bool TryParseBitstream(ReadOnlySpan<byte> data, bool msbFirst, string fallbackName, out OraoTapProgram? program)
    {
        program = null;
        if (data.Length < 32)
            return false;

        int startByte = (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0;
        int totalBits = (data.Length - startByte) * 8;
        byte[] bits = new byte[totalBits];
        int bi = 0;
        for (int i = startByte; i < data.Length; i++)
        {
            byte b = data[i];
            if (msbFirst)
            {
                for (int k = 7; k >= 0; k--)
                    bits[bi++] = (byte)((b >> k) & 1);
            }
            else
            {
                for (int k = 0; k < 8; k++)
                    bits[bi++] = (byte)((b >> k) & 1);
            }
        }

        var segments = new List<OraoTapSegment>();
        var basicSb = new StringBuilder();
        byte detectedType = 0;
        string primaryName = fallbackName;

        int pos = 0;
        while (pos + 21 * 8 <= bits.Length)
        {
            if (ReadLsbByte(bits, pos) == 0x7F &&
                ReadLsbByte(bits, pos + 8) == 0x1B &&
                ReadLsbByte(bits, pos + 16) == 0x1B &&
                ReadLsbByte(bits, pos + 24) == 0x1B &&
                ReadLsbByte(bits, pos + 32) == 0x1B)
            {
                byte blockType = ReadLsbByte(bits, pos + 40);
                if (blockType == (byte)'B')
                {
                    detectedType = blockType;
                    if (primaryName == fallbackName)
                        primaryName = ReadAsciiName(bits, pos + 48, fallbackName);

                    int payloadBit = pos + 17 * 8;
                    int maxEndBit = Math.Min(bits.Length, pos + 256 * 8);
                    bool ended = false;
                    while (payloadBit + 8 <= maxEndBit)
                    {
                        byte ch = ReadLsbByte(bits, payloadBit);
                        if (ch == 0x1A || ch == 0x00)
                        {
                            ended = true;
                            break;
                        }
                        if (ch == 0xFF && payloadBit + 32 <= bits.Length &&
                            ReadLsbByte(bits, payloadBit + 8) == 0xFF &&
                            ReadLsbByte(bits, payloadBit + 16) == 0xFF &&
                            ReadLsbByte(bits, payloadBit + 24) == 0xFF)
                        {
                            break;
                        }
                        basicSb.Append((char)ch);
                        payloadBit += 8;
                    }

                    if (ended)
                        break;

                    pos = payloadBit;
                    continue;
                }
                else if (blockType == (byte)'O')
                {
                    detectedType = blockType;
                    string segName = ReadAsciiName(bits, pos + 48, fallbackName);
                    if (primaryName == fallbackName)
                        primaryName = segName;

                    ushort startAddr = (ushort)(ReadLsbByte(bits, pos + 17 * 8) | (ReadLsbByte(bits, pos + 18 * 8) << 8));
                    ushort byteCount = (ushort)(ReadLsbByte(bits, pos + 19 * 8) | (ReadLsbByte(bits, pos + 20 * 8) << 8));

                    byte expectedBl = (byte)((byteCount & 0xFF) < 255 ? (byteCount & 0xFF) + 1 : 0);
                    byte expectedBh = (byte)(((byteCount >> 8) & 0xFF) < 255 ? ((byteCount >> 8) & 0xFF) + 1 : 0);

                    // Posle 256-bajtnog zaglavlja preskačemo lider i tražimo 0x7F početak koda (ili tačan kodMarker)
                    int searchBit = pos + 256 * 8;
                    while (searchBit < bits.Length && bits[searchBit] == 0)
                        searchBit++;
                    while (searchBit < bits.Length && bits[searchBit] == 1)
                        searchBit++;

                    int dataMarkerBit = searchBit - 7;
                    if (dataMarkerBit < 0 || dataMarkerBit + (3 + byteCount) * 8 > bits.Length ||
                        ReadLsbByte(bits, dataMarkerBit) != 0x7F)
                    {
                        dataMarkerBit = -1;
                        for (int p = pos + 256 * 8; p + (3 + byteCount) * 8 <= bits.Length; p++)
                        {
                            if (ReadLsbByte(bits, p) == 0x7F &&
                                ReadLsbByte(bits, p + 8) == expectedBl &&
                                ReadLsbByte(bits, p + 16) == expectedBh)
                            {
                                dataMarkerBit = p;
                                break;
                            }
                        }
                    }

                    if (dataMarkerBit >= 0 && dataMarkerBit + (3 + byteCount) * 8 <= bits.Length)
                    {
                        int payloadBit = dataMarkerBit + 3 * 8;
                        byte[] objBytes = new byte[byteCount];
                        for (int k = 0; k < byteCount; k++)
                            objBytes[k] = ReadLsbByte(bits, payloadBit + k * 8);

                        segments.Add(new OraoTapSegment(segName, startAddr, objBytes));
                        pos = payloadBit + byteCount * 8;
                        continue;
                    }
                }
            }
            pos++;
        }

        if (detectedType == (byte)'B')
        {
            program = new OraoTapProgram(
                OraoTapType.Basic,
                primaryName,
                NormalizeBasicNewLines(basicSb.ToString()),
                0,
                Array.Empty<byte>(),
                Array.Empty<OraoTapSegment>(),
                null);
            return true;
        }

        if (detectedType == (byte)'O' && segments.Count > 0)
        {
            OraoTapSegment primary = segments[^1];
            program = new OraoTapProgram(
                OraoTapType.ObjectCode,
                primaryName,
                string.Empty,
                primary.StartAddress,
                primary.Bytes,
                segments,
                TryDetectAutoStartAddress(segments));
            return true;
        }

        return false;
    }

    private static byte ReadLsbByte(byte[] bits, int bitPos)
    {
        int v = 0;
        for (int k = 0; k < 8; k++)
            v |= (bits[bitPos + k] << k);
        return (byte)v;
    }

    private static string ReadAsciiName(byte[] bits, int bitPos, string fallbackName)
    {
        byte[] buf = new byte[10];
        for (int k = 0; k < 10; k++)
            buf[k] = ReadLsbByte(bits, bitPos + k * 8);
        string s = YUSCII_HELPER.ConvertFromYuscii(Encoding.ASCII.GetString(buf).Trim());
        return string.IsNullOrEmpty(s) ? fallbackName : s;
    }
}