/******************************************************************************
 * Class name    : Program                                                    *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 13.4.2019                                                  *
 * Time created  : 2:11                                                       *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira BASIC program koji prikazuje sprajt iz        *
 *                       objektnog koda sprajta.                                  *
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
 * Copyright  13.4.2019  , Perić Željko                                 *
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
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

namespace ORAO_BASKET.CORE.CONVERTERS.SPRITES
{
    /// <summary>
    /// Kreira BASIC program koji prikazuje sprajt iz objektnog koda.
    /// </summary>
    public class SPRITE_TO_BASIC
    {
        public string Convert_To_Basic(string Object_Code)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = 0;
            int m = 0;
            int i = 0;


            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     SPRITE CODE   *" + "\n";
            BASIC += "     REM *********************" + "\n";

            n = OC.Length;
            m = 0;
            while (m < n)
            {
                string line = "     DATA ";

                i = 0;
                while (m < n && (line.Length + OC[m].Length) < 70)
                {
                    line += OC[m] + ',';
                    m++;
                    i++;
                }

                BASIC += line.TrimEnd(',');
                BASIC += "\n";
            }
            //
            // ISCRTAJ SPRAJT
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW SPRITE   *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM" + "\n";
            BASIC += "     REM Set sprite code to" + "\n";
            BASIC += "     REM memory, starting at" + "\n";
            BASIC += "     REM address 4096 decimal" + "\n";
            BASIC += "     REM $1000 hexadecimal" + "\n";
            BASIC += "     REM" + "\n";
            BASIC += "     CLEAR" + "\n";
            BASIC += "     RESTORE" + "\n";
            BASIC += "     S=4096" + "\n";
            BASIC += "     FOR I=0 TO 31" + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     POKE S+I,J" + "\n";
            BASIC += "     NEXT I" + "\n";
            BASIC += "     REM" + "\n";
            BASIC += "     REM Draw sprite at" + "\n";
            BASIC += "     REM coordinates 100,100" + "\n";
            BASIC += "     REM" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     X=100" + "\n";
            BASIC += "     Y=100" + "\n";
            BASIC += "     MOVE X,Y" + "\n";
            BASIC += "     SMOVE 0,S" + "\n";
            BASIC += "     END" + "\n";
            //
            //
            //

            return BASIC;
        }

    }
}
