/******************************************************************************
 * Class name    : ORAO WAV EXPORTER                                          *
 * Class ver.    : 1.0                                                        *
 * Code author   : Perić Željko used Gemini AI                                *
 * Code language : C# (.NET 10)                                               *
 * Date created  : 14.12.2026                                                 *
 *                                                                            *
 * Class Description : Samostalni generator ORAO WAV audio fajlova (44100 Hz, *
 *                     8-bit Mono PCM) za snimanje na kasetu i učitavanje na  *
 *                     originalnom računaru ORAO 102/103 (CRT13.ROM) bez      *
 *                     eksternih alata.                                       *
 *                                                                            *
 *                     - Bit 0: 8 + 8 uzoraka   (2756.25 Hz, ~362.8 us)       *
 *                     - Bit 1: 16 + 16 uzoraka (1378.125 Hz, ~725.6 us)      *
 *                     - Redosled bitova u bajtu: LSB-first                   *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  1.7.2018  , Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to its main purpose, this program is licensed              *
 * under the terms of 'Free Software' license agreement.                *
 *                                                                      *
 * If You do not know what those terms apply to                         *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************/
/************************************
 * List Of Revisions                *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET.CORE.AUDIO
{
    public static class ORAO_WAV_EXPORTER
    {
        public const int SampleRate = 44100;
        public const int Channels = 1;
        public const int BitsPerSample = 8;

        private const int Bit0HalfPeriodSamples = 8;   // 8 + 8 = 16 uzoraka (2756.25 Hz)
        private const int Bit1HalfPeriodSamples = 16;  // 16 + 16 = 32 uzorka (1378.125 Hz)

        private const byte HighSample = 240;
        private const byte LowSample = 16;
        private const byte SilenceSample = 128;

        private const int InitialExtraLeaderBytes = 512; // uz 256 iz TAP-a = 768 B (~4.5 s)
        private const int InterBlockSilenceSamples = 1916; // ~43.4 ms pauze između blokova
        private const int TrailingSilenceSamples = 4410;   // 100 ms tišine na kraju

        private static readonly byte[] BasicBlockMarker = { 0x7F, 0x1B, 0x1B, 0x1B, 0x1B, (byte)'B' };
        private static readonly byte[] ObjectBlockMarker = { 0x7F, 0x1B, 0x1B, 0x1B, 0x1B, (byte)'O' };

        /// <summary>
        /// Konvertuje postojeći .tap fajl u ORAO .wav audio fajl.
        /// </summary>
        public static void ConvertTapFileToWav(string tapFilePath, string outputWavPath)
        {
            if (string.IsNullOrWhiteSpace(tapFilePath) || !File.Exists(tapFilePath))
                throw new FileNotFoundException(LOCALIZATION_HELPER.GetString("wav.err.tap_not_found"), tapFilePath);

            byte[] tapBytes = File.ReadAllBytes(tapFilePath);
            ExportTapBytesToWav(tapBytes, outputWavPath);
        }

        /// <summary>
        /// Konvertuje TAP string (kodiran u Windows-1251) u .wav fajl.
        /// </summary>
        public static void ExportTapStringToWav(string tapContent, string outputWavPath)
        {
            if (string.IsNullOrEmpty(tapContent))
                throw new ArgumentException(LOCALIZATION_HELPER.GetString("wav.err.tap_empty"), nameof(tapContent));

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Encoding yuscii = Encoding.GetEncoding("windows-1251");
            byte[] tapBytes = yuscii.GetBytes(tapContent);
            ExportTapBytesToWav(tapBytes, outputWavPath);
        }

        /// <summary>
        /// Konvertuje ORAO BASIC tekst (sa već postavljenim brojevima linija) direktno u .wav fajl.
        /// </summary>
        public static void ExportBasicToWav(string basicText, string programName, string outputWavPath)
        {
            if (string.IsNullOrWhiteSpace(basicText))
                throw new ArgumentException(LOCALIZATION_HELPER.GetString("wav.err.basic_empty"), nameof(basicText));

            string yusciiName = NormalizeTapeProgramName(programName);
            string normalizedBasic = basicText.Replace("\r\n", "\r").Replace("\n", "\r");
            string yusciiText = ConvertToYuscii(normalizedBasic);

            var tapBuilder = new BASIC_TAP();
            string tapContent = tapBuilder.TAP(yusciiText, yusciiName);
            ExportTapStringToWav(tapContent, outputWavPath);
        }

        /// <summary>
        /// Konvertuje ORAO Assembler HEXDUMP linije direktno u .wav fajl.
        /// </summary>
        public static void ExportAssemblerToWav(string[] hexdumpLines, string programName, string outputWavPath)
        {
            if (hexdumpLines == null || hexdumpLines.Length == 0)
                throw new ArgumentException(LOCALIZATION_HELPER.GetString("wav.err.hexdump_empty"), nameof(hexdumpLines));

            string yusciiName = NormalizeTapeProgramName(programName);

            var tapBuilder = new ASSEMBLER_TAP();
            string tapContent = tapBuilder.TAP(hexdumpLines, yusciiName);
            ExportTapStringToWav(tapContent, outputWavPath);
        }

        /// <summary>
        /// Upisuje sirove TAP bajtove u standardni 44100 Hz 8-bit Mono WAV fajl.
        /// </summary>
        public static void ExportTapBytesToWav(ReadOnlySpan<byte> tapBytes, string outputWavPath)
        {
            if (string.IsNullOrWhiteSpace(outputWavPath))
                throw new ArgumentException(LOCALIZATION_HELPER.GetString("wav.err.out_path_empty"), nameof(outputWavPath));

            byte[] wavBytes = CreateWavFromTapBytes(tapBytes);

            string? dir = Path.GetDirectoryName(outputWavPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            File.WriteAllBytes(outputWavPath, wavBytes);
        }

        /// <summary>
        /// Generiše kompletan WAV fajl u memoriji od TAP bajtova.
        /// </summary>
        public static byte[] CreateWavFromTapBytes(ReadOnlySpan<byte> tapBytes)
        {
            if (tapBytes.IsEmpty)
                throw new ArgumentException(LOCALIZATION_HELPER.GetString("wav.err.tap_bytes_empty"), nameof(tapBytes));

            bool isLargeProgram = tapBytes.Length > 10_240; // > 10 KB

            int streamStart = DetectTapeStreamStart(tapBytes);
            ReadOnlySpan<byte> stream = tapBytes.Slice(streamStart);

            // Procena kapaciteta: ~200 uzoraka po bajtu + dodatni lider
            int estimatedSamples = (stream.Length + InitialExtraLeaderBytes + 512) * 200 + TrailingSilenceSamples;
            using var pcmStream = new MemoryStream(estimatedSamples);

            // Početni produženi lider (0xFF) za pouzdanu sinhronizaciju pravog kasetofona
            WriteRepeatedByte(pcmStream, 0xFF, InitialExtraLeaderBytes);

            int i = 0;
            int blockBytesRemaining = 0;
            while (i < stream.Length)
            {
                if (blockBytesRemaining == 0 &&
                    (StartsWithAt(stream, i, BasicBlockMarker) || StartsWithAt(stream, i, ObjectBlockMarker)))
                {
                    blockBytesRemaining = 258;
                }

                WriteEncodedByte(pcmStream, stream[i]);
                i++;

                if (blockBytesRemaining > 0)
                {
                    blockBytesRemaining--;
                    if (blockBytesRemaining == 0 && i < stream.Length)
                    {
                        // Nakon svakog 256-bajtnog zaglavlja/bloka ('B' ili 'O') sledi pauza i pojačan 0xFF lider
                        // pre sledećeg bloka (uključujući 0x7F bl bh blok objektnog koda)
                        WriteSilence(pcmStream, isLargeProgram ? InterBlockSilenceSamples * 2 : InterBlockSilenceSamples);
                        WriteRepeatedByte(pcmStream, 0xFF, isLargeProgram ? InitialExtraLeaderBytes * 2 : InitialExtraLeaderBytes);
                    }
                }
            }

            // Kratki završni rep (0xFF) da bi i poslednji bajt koda imao čiste ivice za dekodere
            WriteRepeatedByte(pcmStream, 0xFF, 4);
            WriteSilence(pcmStream, TrailingSilenceSamples);

            byte[] pcmData = pcmStream.ToArray();
            return BuildWaveFile(pcmData);
        }

        public static string NormalizeTapeProgramName(string? name)
        {
            string converted = ConvertToYuscii(name ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(converted))
                converted = "PROGRAM";

            if (converted.Length > 10)
                converted = converted.Substring(0, 10);

            return converted.PadRight(10, ' ');
        }

        public static string ConvertToYuscii(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return text
                .Replace("^", "`")
                .Replace("Ć", "\\")
                .Replace("ć", "|")
                .Replace("Č", "[")
                .Replace("č", "{")
                .Replace("Đ", "]")
                .Replace("đ", "}")
                .Replace("Š", "^")
                .Replace("š", "~")
                .Replace("Ž", "_")
                .Replace("ž", "\u007f");
        }

        private static int DetectTapeStreamStart(ReadOnlySpan<byte> data)
        {
            // Preskače emulator zaglavlje ('h' 01 00 ... 360 bajtova) i kreće od 0xFF lidera
            if (data.Length > 360 && data[0] == (byte)'h' && data[1] == 0x01 && data[2] == 0x00)
            {
                for (int i = 355; i < data.Length - 8; i++)
                {
                    if (data[i] == 0xFF && data[i + 1] == 0xFF && data[i + 2] == 0xFF && data[i + 3] == 0xFF)
                        return i;
                }
                return 360;
            }

            return 0;
        }

        private static bool StartsWithAt(ReadOnlySpan<byte> data, int index, byte[] marker)
        {
            if (index + marker.Length > data.Length)
                return false;

            for (int k = 0; k < marker.Length; k++)
            {
                if (data[index + k] != marker[k])
                    return false;
            }
            return true;
        }

        private static void WriteEncodedByte(Stream output, byte value)
        {
            // Prvo najniži bit (LSB): bit 0 .. bit 7
            for (int bit = 0; bit < 8; bit++)
            {
                bool isOne = ((value >> bit) & 1) != 0;
                int halfPeriod = isOne ? Bit1HalfPeriodSamples : Bit0HalfPeriodSamples;

                for (int s = 0; s < halfPeriod; s++)
                    output.WriteByte(HighSample);
                for (int s = 0; s < halfPeriod; s++)
                    output.WriteByte(LowSample);
            }
        }

        private static void WriteRepeatedByte(Stream output, byte value, int count)
        {
            for (int i = 0; i < count; i++)
            {
                WriteEncodedByte(output, value);
            }
        }

        private static void WriteSilence(Stream output, int sampleCount)
        {
            for (int i = 0; i < sampleCount; i++)
            {
                output.WriteByte(SilenceSample);
            }
        }

        private static byte[] BuildWaveFile(byte[] pcmData)
        {
            int dataLength = pcmData.Length;
            int riffChunkSize = 36 + dataLength;
            int byteRate = SampleRate * Channels * (BitsPerSample / 8);
            short blockAlign = (short)(Channels * (BitsPerSample / 8));

            using var ms = new MemoryStream(44 + dataLength);
            using var bw = new BinaryWriter(ms, Encoding.ASCII, leaveOpen: true);

            // RIFF zaglavlje
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(riffChunkSize);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));

            // fmt podblok
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);                       // Veličina fmt podbloka (PCM)
            bw.Write((short)1);                 // Format zvuka (1 = PCM)
            bw.Write((short)Channels);
            bw.Write(SampleRate);
            bw.Write(byteRate);
            bw.Write(blockAlign);
            bw.Write((short)BitsPerSample);

            // data podblok
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(dataLength);
            bw.Write(pcmData);

            bw.Flush();
            return ms.ToArray();
        }
    }
}