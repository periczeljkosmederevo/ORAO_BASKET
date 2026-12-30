/******************************************************************************
 * Class name  	 : BASIC TAP                                                  *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 28.7.2018                                                  *
 * Time created  : 13:37                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira TAP dokument iz BASIC programskog koda.         *
 *                                                                            *
 *                                                                            *
 *                                                                            *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  28.7.2018  , Perić Željko                                 *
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

/************************************
 * List Of Revisions                *
 ************************************
 * 30.12.2026 - Zaštita Page1251    *
 *   (Perić Željko with Gemini AI): *
 *   - Provera char > 255 pre       *
 *     indeksiranja Page1251        *
 ************************************
 * 29.12.2026 - Faza 2 optimizacije *
 *   (Perić Željko with Gemini AI): *
 *   - Statička tabela Page1251     *
 *   - StringBuilder umesto +=      *
 *   - Indeksiranje umesto          *
 *     BASIC_PROGRAM.Remove(0, 1)   *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET.CORE.BASIC
{
    /// <summary>
    /// Kreira TAP dokument iz BASIC programskog koda.
    /// </summary>
    public class BASIC_TAP
    {
        private static readonly string EndPadding37 = new string(PAGE1251_HELPER.Page1251[32], 36) + PAGE1251_HELPER.Page1251[0];
        private static readonly string HeaderTailLine = BuildHeaderTailLine();

        private static string BuildHeaderTailLine()
        {
            var sb = new StringBuilder(350);
            string prvaLinija = new string(PAGE1251_HELPER.Page1251[0], 6) + new string(PAGE1251_HELPER.Page1251[32], 11);
            string drugaLinija = PAGE1251_HELPER.Page1251[0] + prvaLinija;
            string trecaLinija = new string(PAGE1251_HELPER.Page1251[0], 4);

            sb.Append(prvaLinija);
            for (int i = 0; i < 18; i++)
                sb.Append(drugaLinija);
            sb.Append(trecaLinija);
            return sb.ToString();
        }

        private static char ToPage1251(char c)
        {
            int code = c;
            return code <= 255 ? PAGE1251_HELPER.Page1251[code] : PAGE1251_HELPER.Page1251[(int)'?'];
        }

        public string TAP(string BASIC_PROGRAM, string Naziv_Programa)
        {
            //
            // Napravi BASIC blokove
            //
            BASIC_PROGRAM = BASIC_PROGRAM.Trim();
            // BASIC program mora da se završi sa CR, LF, SUB
            string source = string.Concat(BASIC_PROGRAM, PAGE1251_HELPER.Page1251[13], PAGE1251_HELPER.Page1251[10], PAGE1251_HELPER.Page1251[26]);

            var blocksBuilder = new StringBuilder(source.Length * 2 + 512);
            int brojBloka = 0;
            int pos = 0;

            while (pos < source.Length)
            {
                var blockBuilder = new StringBuilder(256);
                blockBuilder.Append(PAGE1251_HELPER.Page1251[127]);  // 'DEL'
                blockBuilder.Append(PAGE1251_HELPER.Page1251[27]);   // 'ESC'
                blockBuilder.Append(PAGE1251_HELPER.Page1251[27]);
                blockBuilder.Append(PAGE1251_HELPER.Page1251[27]);
                blockBuilder.Append(PAGE1251_HELPER.Page1251[27]);
                blockBuilder.Append(PAGE1251_HELPER.Page1251[66]);   // 'B'

                foreach (char e in Naziv_Programa)
                    blockBuilder.Append(ToPage1251(e));

                blockBuilder.Append(PAGE1251_HELPER.Page1251[brojBloka]);

                while (pos < source.Length && blockBuilder.Length < 256)
                    blockBuilder.Append(ToPage1251(source[pos++]));

                blocksBuilder.Append(blockBuilder);
                brojBloka++;

                if (pos < source.Length)
                    blocksBuilder.Append(PAGE1251_HELPER.SyncLine256);
            }

            // Završni red
            blocksBuilder.Append(EndPadding37);

            //
            // Napravi zaglavlje
            //
            var tapBuilder = new StringBuilder(650 + blocksBuilder.Length);
            tapBuilder.Append(PAGE1251_HELPER.Page1251[104]);        // 'h'
            tapBuilder.Append(PAGE1251_HELPER.Page1251[1]);          // 'SOH'
            tapBuilder.Append(PAGE1251_HELPER.Page1251[0]);          // 'NUL'

            foreach (char e in Naziv_Programa)
                tapBuilder.Append(ToPage1251(e));

            tapBuilder.Append(PAGE1251_HELPER.Page1251[66]);         // 'B'
            int brojBlokova = brojBloka - 1;
            tapBuilder.Append(PAGE1251_HELPER.Page1251[brojBlokova]);
            tapBuilder.Append(HeaderTailLine);
            tapBuilder.Append(PAGE1251_HELPER.SyncLine256);
            tapBuilder.Append(blocksBuilder);

            return tapBuilder.ToString();
        }
    }
}
