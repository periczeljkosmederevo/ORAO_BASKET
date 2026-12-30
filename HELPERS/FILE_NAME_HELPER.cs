/******************************************************************************
 * Class name    : FILE_NAME_HELPER                                            *
 * Revizija      : 30.12.2026 - Samo slova i brojevi u imenima dokumenata     *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C# (.NET 10)                                               *
 * Date created  : 29.12.2026                                                 *
 *                                                                            *
 * Class Description : Centralizovana pomoćna klasa za normalizaciju naziva   *
 *                     ORAO programa za TAP i WAV izvoz (YUSCII konverzija,   *
 *                     provera dužine do 10 znakova, dopuna razmacima) i      *
 *                     uklanjanje dijakritika za bezbedna imena fajlova.      *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  29.12.2026  , Perić Željko                                *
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
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by its author        *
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

namespace ORAO_BASKET.HELPERS
{
    /// <summary>
    /// Pomoćna klasa za normalizaciju naziva programa u TAP/WAV formatu
    /// i uklanjanje srpskih dijakritika iz imena fajlova na disku.
    /// </summary>
    public static class FILE_NAME_HELPER
    {
        public const int MaxTapeNameLength = 10;

        private static readonly HashSet<string> ReservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        /// <summary>
        /// Zamenjuje srpske dijakritike (Š š Đ đ Č č Ć ć Ž ž) ASCII ekvivalentima.
        /// </summary>
        public static string RemoveDiacritics(string? name)
        {
            if (string.IsNullOrEmpty(name))
                return string.Empty;

            return name
                .Replace("Ć", "C")
                .Replace("ć", "c")
                .Replace("Č", "C")
                .Replace("č", "c")
                .Replace("Đ", "D")
                .Replace("đ", "d")
                .Replace("Š", "S")
                .Replace("š", "s")
                .Replace("Ž", "Z")
                .Replace("ž", "z");
        }

        /// <summary>
        /// Proverava da li je znak ASCII slovo (A-Z, a-z) ili cifra (0-9) ili razmak.
        /// </summary>
        public static bool IsAsciiLetterOrDigit(char c)
        {
            return (c >= 'A' && c <= 'Z')
                || (c >= 'a' && c <= 'z')
                || (c >= '0' && c <= '9')
                || (c == ' ');
        }

        /// <summary>
        /// Proverava da li je naziv rezervisano Windows ime uređaja (CON, PRN, AUX, NUL, COM1-9, LPT1-9).
        /// </summary>
        public static bool IsReservedWindowsName(string? name)
        {
            return !string.IsNullOrEmpty(name) && ReservedWindowsNames.Contains(name);
        }

        /// <summary>
        /// Uklanja srpske dijakritike i zadržava isključivo ASCII slova i brojeve.
        /// </summary>
        public static string KeepOnlyLettersAndDigits(string? name)
        {
            string normalized = RemoveDiacritics(name);
            if (normalized.Length == 0)
                return string.Empty;

            var chars = new char[normalized.Length];
            int count = 0;
            foreach (char c in normalized)
            {
                if (IsAsciiLetterOrDigit(c))
                    chars[count++] = c;
            }

            return count == 0 ? string.Empty : new string(chars, 0, count);
        }

        /// <summary>
        /// Validira naziv dokumenta: sme da sadrži samo slova i brojeve (srpski dijakritici
        /// se zamenjuju ASCII slovima) i ne sme biti rezervisano Windows ime.
        /// </summary>
        public static bool TryPrepareDocumentName(string? rawName, out string safeFileName)
        {
            string normalized = RemoveDiacritics(rawName ?? string.Empty);
            if (normalized.Length == 0)
            {
                safeFileName = string.Empty;
                return false;
            }

            foreach (char c in normalized)
            {
                if (!IsAsciiLetterOrDigit(c))
                {
                    safeFileName = string.Empty;
                    return false;
                }
            }

            if (IsReservedWindowsName(normalized))
            {
                safeFileName = string.Empty;
                return false;
            }

            safeFileName = normalized;
            return true;
        }

        /// <summary>
        /// Normalizuje naziv programa za ORAO TAP/WAV zaglavlje:
        /// uklanja dijakritike, zadržava samo slova i brojeve, skraćuje na 10 znakova
        /// i dopunjuje razmacima do 10.
        /// </summary>
        public static string NormalizeTapeProgramName(string? name, bool replaceCaret = true)
        {
            _ = replaceCaret;
            string cleaned = KeepOnlyLettersAndDigits((name ?? string.Empty).Trim());
            if (cleaned.Length == 0 || IsReservedWindowsName(cleaned))
                cleaned = "PROGRAM";

            if (cleaned.Length > MaxTapeNameLength)
                cleaned = cleaned.Substring(0, MaxTapeNameLength);

            return cleaned.PadRight(MaxTapeNameLength, ' ');
        }

        /// <summary>
        /// Priprema naziv programa za TAP/WAV zaglavlje (strogo do 10 znakova, dopunjen razmacima)
        /// i bezbedno ime fajla koje sadrži samo slova i brojeve.
        /// </summary>
        public static bool TryPrepareTapNames(
            string rawName,
            out string yusciiProgramName,
            out string safeFileName,
            bool replaceCaret = false)
        {
            _ = replaceCaret;
            if (!TryPrepareDocumentName(rawName, out string cleaned) || cleaned.Length > MaxTapeNameLength)
            {
                yusciiProgramName = string.Empty;
                safeFileName = string.Empty;
                return false;
            }

            yusciiProgramName = cleaned.PadRight(MaxTapeNameLength, ' ');
            safeFileName = cleaned;
            return true;
        }
    }
}
