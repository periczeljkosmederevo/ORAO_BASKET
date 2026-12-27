/******************************************************************************
 * Class name    : Program                                                    *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 13.4.2019                                                  *
 * Time created  : 2:52                                                       *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira asemblerski dokument iz objektnog koda sprajta.    *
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
    /// Kreira asemblerski dokument iz objektnog koda sprajta.
    /// </summary>
    public class SPRITE_TO_ASSEMBLER
    {
        public string Convert_TO_ASSEMBLER(string Object_Code, string Start_Address)
        {
            string assembler = string.Empty;

            int ADDRESS = Convert.ToInt32(Start_Address);

            assembler += ":START ADDRESS: $" + ADDRESS.ToString("X4") + "\n\n";

            assembler += ":DATA:" + "\n";

            string [] OC = Object_Code.Split(',');

            foreach (var o in OC)
            {
                int x = Convert.ToInt32(o);
                assembler += "	$" + x.ToString("X2") + "\n";
            }

            assembler += ":END DATA:";

            return assembler;
        }
    }
}
