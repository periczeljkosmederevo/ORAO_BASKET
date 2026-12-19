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

public static class OraoTapeLoader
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
            return ParseV134(data, fallbackName);
        }

        if (IsV154Format(data))
        {
            return ParseV154(data, fallbackName);
        }

        throw new InvalidDataException("Fajl nema validno ORAO TAP zaglavlje ('h' 01 00 ili v1.54 bit-tok).");
    }

    private static OraoTapProgram ParseV134(ReadOnlySpan<byte> data, string fallbackName)
    {

        string name = Encoding.ASCII.GetString(data.Slice(3, 10)).Trim();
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

        throw new InvalidDataException($"Nepoznat tip TAP programa: 0x{typeByte:X2}.");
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

            string segName = Encoding.ASCII.GetString(data.Slice(headerOffset + 6, 10)).Trim();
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

        // Fallback: poslednjih byteCount bajtova
        if (data.Length >= byteCount)
        {
            nextOffset = data.Length;
            return data[^byteCount..].ToArray();
        }

        throw new InvalidDataException("TAP fajl je skraćen i ne sadrži kompletan objektni kod.");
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
        int startByte = (data[0] == (byte)'O' || data[0] == (byte)'B') ? 1 : 0;
        int totalBits = (data.Length - startByte) * 8;
        byte[] bits = new byte[totalBits];
        int bi = 0;
        for (int i = startByte; i < data.Length; i++)
        {
            byte b = data[i];
            for (int k = 7; k >= 0; k--)
                bits[bi++] = (byte)((b >> k) & 1);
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

                    // Posle 256-bajtnog zaglavlja preskačemo 0xFF lider i tražimo sledeći 0x7F početak koda
                    int searchBit = pos + 256 * 8;
                    while (searchBit < bits.Length && bits[searchBit] == 0)
                        searchBit++;
                    while (searchBit < bits.Length && bits[searchBit] == 1)
                        searchBit++;

                    int dataMarkerBit = searchBit - 7;
                    if (dataMarkerBit >= 0 && dataMarkerBit + (3 + byteCount) * 8 <= bits.Length &&
                        ReadLsbByte(bits, dataMarkerBit) == 0x7F)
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
            return new OraoTapProgram(
                OraoTapType.Basic,
                primaryName,
                NormalizeBasicNewLines(basicSb.ToString()),
                0,
                Array.Empty<byte>(),
                Array.Empty<OraoTapSegment>(),
                null);
        }

        if (detectedType == (byte)'O' && segments.Count > 0)
        {
            OraoTapSegment primary = segments[^1];
            return new OraoTapProgram(
                OraoTapType.ObjectCode,
                primaryName,
                string.Empty,
                primary.StartAddress,
                primary.Bytes,
                segments,
                TryDetectAutoStartAddress(segments));
        }

        throw new InvalidDataException("v1.54 TAP fajl ne sadrži prepoznatljive ORAO blokove.");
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
        string s = Encoding.ASCII.GetString(buf).Trim();
        return string.IsNullOrEmpty(s) ? fallbackName : s;
    }
}