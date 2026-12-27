/******************************************************************************
 * Class name    : IMAGE TO HEXDUMP                                           *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 11.8.2018                                                  *
 * Time created  : 18:29                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira Hexdump dokument iz objektnog koda slike.       *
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
 * Copyright  11.8.2018  , Perić Željko                                 *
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

namespace ORAO_BASKET.CORE.CONVERTERS.IMAGE
{
    /// <summary>
    /// Kreira Hexdump dokument iz objektnog koda slike.
    /// </summary>
    public class IMAGE_TO_HEXDUMP
    {
        public string Convert_TO_HEXDUMP(string Object_Code,
                                         string Start_Address,
                                         string Use_Compression)
        {
            string hexdump = string.Empty;

            int ADDRESS = Convert.ToInt32(Start_Address);

            string [] OC = Object_Code.Split(',');

            foreach (var o in OC)
            {
                int x = Convert.ToInt32(o);
                hexdump += ADDRESS.ToString("X4") + " " + x.ToString("X2") + "\n";
                ADDRESS++;
            }

            hexdump = hexdump.TrimEnd('\n');


            return hexdump;
        }
    }
}
