/******************************************************************************
 * Class name    : ASSEMBLER TAP                                              *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 28.7.2018                                                  *
 * Time created  : 15:29                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira TAP dokument iz objektnog koda dobijenog        *
 *                     direktnim disasembliranjem izvornog assembler          *
 *                     programa u hexdump dokument.                           *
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
 *   - Bez suvišnih alokacija       *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET.CORE.ASSEMBLER
{
    /// <summary>
    /// Kreira TAP dokument iz objektnog koda dobijenog
    /// direktnim disasembliranjem izvornog assembler
    /// programa u hexdump dokument.
    /// </summary>
    public class ASSEMBLER_TAP
    {
        private static readonly string BlankBlockPad235 = new(PAGE1251_HELPER.Page1251[32], 235);
        private static readonly string HeaderTailLine = BuildHeaderTailLine();

        private static string BuildHeaderTailLine()
        {
            var sb = new StringBuilder(340);
            string prvaLinija = new string(PAGE1251_HELPER.Page1251[0], 3) + new string(PAGE1251_HELPER.Page1251[32], 11);
            string drugaLinija = new string(PAGE1251_HELPER.Page1251[0], 4) + prvaLinija;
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

        public string TAP(string[] HEXDUMP, string Naziv_Programa)
        {
            //
            // Memorija računara ORAO ima kapacitet 65536 bajtova (64 KB)
            // Adresni prostor je od 0000 do FFFF heksadecimalno
            //
            string[] MEMORIJA_RAČUNARA = new string[65536];

            // Prva memorijska adresa objektnog koda
            string prva_adresa = HEXDUMP[0].Substring(0, 4);
            int start = Convert.ToInt32(prva_adresa, 16);
            int HH = Convert.ToInt32(prva_adresa.Substring(0, 2), 16);
            int LL = Convert.ToInt32(prva_adresa.Substring(2, 2), 16);

            // Poslednja memorijska adresa objektnog koda
            string poslednja_adresa = HEXDUMP[HEXDUMP.Length - 1].Substring(0, 4);
            int kraj = Convert.ToInt32(poslednja_adresa, 16) + 1;

            // Broj bajtova objektnog koda
            int bb = kraj - start;
            string BB = bb.ToString("X4");
            int bh = Convert.ToInt32(BB.Substring(0, 2), 16);
            int bl = Convert.ToInt32(BB.Substring(2, 2), 16);

            foreach (var element in HEXDUMP)
            {
                int adresa = Convert.ToInt32(element.Substring(0, 4), 16);
                string kod = element.Substring(5, 2);
                MEMORIJA_RAČUNARA[adresa] = kod;
            }

            var sb = new StringBuilder(1200 + bb);

            //
            // Kreiraj zaglavlje
            //
            sb.Append(PAGE1251_HELPER.Page1251[104]);  // 'h'
            sb.Append(PAGE1251_HELPER.Page1251[1]);    // 'SOH'
            sb.Append(PAGE1251_HELPER.Page1251[0]);    // 'NUL'

            foreach (char e in Naziv_Programa)
                sb.Append(ToPage1251(e));

            sb.Append(PAGE1251_HELPER.Page1251[79]);   // 'O' - tip programa
            sb.Append(PAGE1251_HELPER.Page1251[LL]);   // LL bajt početne adrese
            sb.Append(PAGE1251_HELPER.Page1251[HH]);   // HH bajt početne adrese
            sb.Append(PAGE1251_HELPER.Page1251[bl]);   // LL bajt ukupnog broja bajtova
            sb.Append(PAGE1251_HELPER.Page1251[bh]);   // HH bajt ukupnog broja bajtova
            sb.Append(HeaderTailLine);
            sb.Append(PAGE1251_HELPER.SyncLine256);

            //
            // Kreiraj prazan blok
            //
            sb.Append(PAGE1251_HELPER.Page1251[127]);  // 'DEL'
            sb.Append(PAGE1251_HELPER.Page1251[27]);   // 'ESC'
            sb.Append(PAGE1251_HELPER.Page1251[27]);
            sb.Append(PAGE1251_HELPER.Page1251[27]);
            sb.Append(PAGE1251_HELPER.Page1251[27]);
            sb.Append(PAGE1251_HELPER.Page1251[79]);   // 'O'
            sb.Append(Naziv_Programa);
            sb.Append(PAGE1251_HELPER.Page1251[0]);    // 'NUL'
            sb.Append(PAGE1251_HELPER.Page1251[LL]);
            sb.Append(PAGE1251_HELPER.Page1251[HH]);
            sb.Append(PAGE1251_HELPER.Page1251[bl]);
            sb.Append(PAGE1251_HELPER.Page1251[bh]);
            sb.Append(BlankBlockPad235);
            sb.Append(PAGE1251_HELPER.SyncLine256);

            //
            // Kreiraj kod
            //
            sb.Append(PAGE1251_HELPER.Page1251[127]);  // 'DEL' - početak zaglavlja koda

            // Uvećanje LL i HH bajta dužine za 1 (prema ORAO TAP formatu)
            bl = bl < 255 ? bl + 1 : 0;
            bh = bh < 255 ? bh + 1 : 0;

            sb.Append(PAGE1251_HELPER.Page1251[bl]);
            sb.Append(PAGE1251_HELPER.Page1251[bh]);

            for (int i = start; i < kraj; i++)
                sb.Append(PAGE1251_HELPER.Page1251[Convert.ToInt32(MEMORIJA_RAČUNARA[i], 16)]);

            return sb.ToString();
        }
    }
}
