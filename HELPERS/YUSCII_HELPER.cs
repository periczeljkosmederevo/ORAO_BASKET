/******************************************************************************
 * Class name    : YUSCII_HELPER                                              *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 29.12.2026                                                 *
 * Time created  : 16:30                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Pomoćna statička klasa za dvosmernu konverziju između UTF-8 teksta         *
 * (srpska latinica) i ORAO YUSCII kodne tabele.                              *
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

/********************************************
 * List Of Revisions                        *
 ********************************************
 ********************************************/

namespace ORAO_BASKET.HELPERS
{
    /// <summary>
    /// Dvosmerna konverzija između UTF-8 srpske latinice i ORAO YUSCII kodne tabele.
    /// Mapiranje: Ć=\, ć=|, Č=[, č={, Đ=], đ=}, Š=^, š=~, Ž=_, ž=DEL (0x7F), ^=`.
    /// </summary>
    public static class YUSCII_HELPER
    {
        /// <summary>
        /// Pretvara UTF-8 tekst (srpska latinica) u ORAO YUSCII format.
        /// </summary>
        /// <param name="text">Ulazni tekst.</param>
        /// <param name="replaceCaret">Ako je true, znak '^' se prvo zamenjuje sa '`' pre zamene 'Š' u '^'.</param>
        public static string ConvertToYuscii(string text, bool replaceCaret = true)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            if (replaceCaret)
                text = text.Replace("^", "`");

            return text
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

        /// <summary>
        /// Pretvara ORAO YUSCII tekst nazad u čitljivu UTF-8 srpsku latinicu.
        /// Redosled je obrnut od ConvertToYuscii: prvo '^' -> 'Š', pa tek na kraju '`' -> '^'.
        /// </summary>
        public static string ConvertFromYuscii(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text
                .Replace("\u007f", "ž")
                .Replace("_", "Ž")
                .Replace("~", "š")
                .Replace("^", "Š")
                .Replace("}", "đ")
                .Replace("]", "Đ")
                .Replace("{", "č")
                .Replace("[", "Č")
                .Replace("|", "ć")
                .Replace("\\", "Ć")
                .Replace("`", "^");
        }
    }
}
