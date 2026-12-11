/******************************************************************************
 * Program name  : Program                                                    *
 * Program ver.  : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 26.7.2018                                                  *
 * Time created  : 20:09                                                      *
 *                                                                            *
 *                                                                            *
 * Program Description :
 *                                                                            *
 *                                                                            *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  26.7.2018  , Perić Željko                                 *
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

namespace ORAO_BASKET
{
    /// <summary>
    /// Description of BASIC_LINE_NUMERATOR.
    /// </summary>
    public class BASIC_LINE_NUMERATOR
    {
        public string[] Numeriši_Osnovni_Dokument(string[] BASIC, int start, int step)
        {
            bool OK = true;

            int n = start;
            int k = step;

            int l = BASIC.Length;

            string [] kopija = new string[l];

            string [,] labela;
            int r = 0;

            int i = 0;
            int j = 0;

            // Ukloni blanko sa početka i kraja linije
            // Izbroj labele na početku reda
            for (i = 0; i < l; i++)
            {
                kopija[i] = BASIC[i].Trim();
                if (kopija[i].StartsWith(":"))
                    r++;
            }

            // Popiši labele na početku linija
            labela = new string[r, 2];
            r = 0;

            for (i = 0; i < l; i++)
            {
                if (kopija[i].StartsWith(":"))
                {
                    labela[r, 0] += kopija[i][0].ToString();
                    kopija[i] = kopija[i].Remove(0, 1);
                    while (kopija[i][0] != ':')
                    {
                        labela[r, 0] += kopija[i][0].ToString();
                        kopija[i] = kopija[i].Remove(0, 1);
                    }
                    labela[r, 0] += kopija[i][0].ToString();
                    kopija[i] = kopija[i].Remove(0, 1);
                    kopija[i] = kopija[i].TrimStart();

                    labela[r, 1] = (n + (i * k)).ToString();

                    r++;
                }
            }


            //
            // Proveri duplicate labela
            //
            OK = true;
            for (i = 0; i < r - 1; i++)
            {
                int c = 0;
                for (j = i + 1; j < r; j++)
                {
                    if (labela[i, 0] == labela[j, 0])
                    {
                        c = 1;
                        break;
                    }

                }

                if (c > 0)
                {
                    MessageBox.Show("   Pronađen je duplikat labele.   \n\n" +
                                    "   Labela " + labela[i, 0] +
                                    " ima duplikat u programskom kodu.   \n\n",
                                    " Greška !",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    OK = !OK;
                    return BASIC;
                }
            }



            // Numeriši linije
            for (i = 0; i < l; i++)
            {
                if (kopija[i] != string.Empty)
                    kopija[i] = kopija[i].Insert(0, (n + (i * k)).ToString() + " ");
            }

            // Zameni labele u GOSUB, GOTO i THEN naredbama
            //
            // Proveri postojanje labele u programskom kodu
            //
            for (i = 0; i < l; i++)
            {
                if (kopija[i].Contains("GOSUB") ||
                   kopija[i].Contains("GOTO") ||
                   kopija[i].Contains("THEN"))
                {
                    for (j = 0; j < r; j++)
                    {
                        if (kopija[i].Contains(labela[j, 0]))
                        {
                            kopija[i] = kopija[i].Replace(labela[j, 0], labela[j, 1]);
                        }
                    }
                }
            }

            BASIC = kopija;

            return BASIC;
        }

    }
}
