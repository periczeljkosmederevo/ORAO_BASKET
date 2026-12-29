/******************************************************************************
 * Class name    : FILE_NAME_HELPER                                            *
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
        /// Normalizuje naziv programa za ORAO TAP/WAV zaglavlje:
        /// Trim, YUSCII konverzija, skraćivanje na 10 znakova i dopuna razmacima do 10.
        /// </summary>
        public static string NormalizeTapeProgramName(string? name, bool replaceCaret = true)
        {
            string converted = YUSCII_HELPER.ConvertToYuscii((name ?? string.Empty).Trim(), replaceCaret);
            if (converted.Length > MaxTapeNameLength)
                converted = converted.Substring(0, MaxTapeNameLength);

            return converted.PadRight(MaxTapeNameLength, ' ');
        }

        /// <summary>
        /// Priprema YUSCII naziv programa (strogo do 10 znakova, dopunjen razmacima)
        /// i bezbedno ime fajla bez dijakritika. Vraća false ako naziv prelazi 10 znakova.
        /// </summary>
        public static bool TryPrepareTapNames(
            string rawName,
            out string yusciiProgramName,
            out string safeFileName,
            bool replaceCaret = false)
        {
            string converted = YUSCII_HELPER.ConvertToYuscii(rawName ?? string.Empty, replaceCaret);
            if (converted.Length > MaxTapeNameLength)
            {
                yusciiProgramName = string.Empty;
                safeFileName = string.Empty;
                return false;
            }

            yusciiProgramName = converted.PadRight(MaxTapeNameLength, ' ');
            safeFileName = RemoveDiacritics(rawName);
            return true;
        }
    }
}
