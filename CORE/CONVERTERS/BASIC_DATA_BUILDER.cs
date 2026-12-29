/******************************************************************************
 * Class name    : BASIC_DATA_BUILDER                                         *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C# (.NET 10)                                               *
 * Date created  : 29.12.2026                                                 *
 *                                                                            *
 * Class Description : Zajednička pomoćna klasa za generisanje REM zaglavlja  *
 *                     i pakovanje DATA linija u ORAO BASIC konverterima      *
 *                     (FONT_TO_BASIC, SPRITE_TO_BASIC, IMAGE_TO_BASIC).      *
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

using System.Text;

namespace ORAO_BASKET.CORE.CONVERTERS
{
    /// <summary>
    /// Pomoćna klasa za generisanje REM zaglavlja i pakovanje DATA linija
    /// bez nepotrebnih string konkatenacija.
    /// </summary>
    public static class BASIC_DATA_BUILDER
    {
        public const int DefaultMaxDataLineLength = 70;
        private const string RemBorder = "     REM *********************";

        /// <summary>
        /// Dodaje standardno REM zaglavlje sa zadatim tekstom između zvezdica.
        /// </summary>
        public static void AppendRemBanner(StringBuilder sb, string middleLine)
        {
            sb.Append(RemBorder).Append('\n');
            sb.Append(middleLine).Append('\n');
            sb.Append(RemBorder).Append('\n');
        }

        /// <summary>
        /// Pakuje niz vrednosti u BASIC DATA linije dužine manje od maxLineLength znakova.
        /// </summary>
        public static void AppendDataLines(StringBuilder sb, string[] items, int maxLineLength = DefaultMaxDataLineLength)
        {
            if (items == null || items.Length == 0)
                return;

            int index = 0;
            int total = items.Length;

            while (index < total)
            {
                const string prefix = "     DATA ";
                int lineStartLength = sb.Length;
                sb.Append(prefix);
                int currentLineLength = prefix.Length;
                bool firstItem = true;

                while (index < total && (firstItem || (currentLineLength + items[index].Length) < maxLineLength))
                {
                    if (!firstItem)
                    {
                        sb.Append(',');
                        currentLineLength++;
                    }

                    sb.Append(items[index]);
                    currentLineLength += items[index].Length;
                    index++;
                    firstItem = false;
                }

                if (sb.Length > lineStartLength)
                    sb.Append('\n');
            }
        }
    }
}