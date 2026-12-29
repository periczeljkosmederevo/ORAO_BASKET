/******************************************************************************
 * Class name    : BYTE_ARRAY_EXPORTER                                        *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 29.12.2026                                                 *
 * Time created  : 18:00                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Zajednički statički eksporter objektnog koda (zarezom razdvojeni bajtovi)  *
 * u MOS 6502 asemblerski i Hexdump format.                                   *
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

/************************************
 * List Of Revisions                *
 ************************************
 ************************************/

using System.Text;

namespace ORAO_BASKET.CORE.CONVERTERS
{
    /// <summary>
    /// Zajednički eksporter objektnog koda u asemblerski i Hexdump format.
    /// </summary>
    public static class BYTE_ARRAY_EXPORTER
    {
        /// <summary>
        /// Pretvara zarezom razdvojene decimalne bajtove u ORAO asemblerski :DATA: blok.
        /// </summary>
        public static string ToAssembler(string objectCode, string startAddress)
        {
            int address = Convert.ToInt32(startAddress);
            string[] oc = objectCode.Split(',');

            var sb = new StringBuilder(64 + oc.Length * 6);
            sb.Append(":START ADDRESS: $").Append(address.ToString("X4")).Append("\n\n");
            sb.Append(":DATA:\n");

            foreach (var o in oc)
            {
                int x = Convert.ToInt32(o);
                sb.Append("\t$").Append(x.ToString("X2")).Append('\n');
            }

            sb.Append(":END DATA:");
            return sb.ToString();
        }

        /// <summary>
        /// Pretvara zarezom razdvojene decimalne bajtove u Hexdump listu (XXXX XX).
        /// </summary>
        public static string ToHexdump(string objectCode, string startAddress)
        {
            int address = Convert.ToInt32(startAddress);
            string[] oc = objectCode.Split(',');

            var sb = new StringBuilder(oc.Length * 8);
            for (int i = 0; i < oc.Length; i++)
            {
                int x = Convert.ToInt32(oc[i]);
                if (i > 0)
                    sb.Append('\n');
                sb.Append(address.ToString("X4")).Append(' ').Append(x.ToString("X2"));
                address++;
            }

            return sb.ToString();
        }
    }
}
