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

using System.Text;

namespace ORAO_BASKET.CORE.CONVERTERS.SPRITES
{
    /// <summary>
    /// Kreira BASIC program koji prikazuje sprajt iz objektnog koda.
    /// </summary>
    public class SPRITE_TO_BASIC
    {
        public string Convert_To_Basic(string Object_Code)
        {
            var BASIC = new StringBuilder(1024);

            string [] OC = Object_Code.Split(',');

            int n = 0;
            int m = 0;
            int i = 0;


            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     SPRITE CODE   *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);
            //
            // ISCRTAJ SPRAJT
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW SPRITE   *");
            BASIC.Append("     REM").Append("\n");
            BASIC.Append("     REM Set sprite code to").Append("\n");
            BASIC.Append("     REM memory, starting at").Append("\n");
            BASIC.Append("     REM address 4096 decimal").Append("\n");
            BASIC.Append("     REM $1000 hexadecimal").Append("\n");
            BASIC.Append("     REM").Append("\n");
            BASIC.Append("     CLEAR").Append("\n");
            BASIC.Append("     RESTORE").Append("\n");
            BASIC.Append("     S=4096").Append("\n");
            BASIC.Append("     FOR I=0 TO 31").Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     POKE S+I,J").Append("\n");
            BASIC.Append("     NEXT I").Append("\n");
            BASIC.Append("     REM").Append("\n");
            BASIC.Append("     REM Draw sprite at").Append("\n");
            BASIC.Append("     REM coordinates 100,100").Append("\n");
            BASIC.Append("     REM").Append("\n");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     X=100").Append("\n");
            BASIC.Append("     Y=100").Append("\n");
            BASIC.Append("     MOVE X,Y").Append("\n");
            BASIC.Append("     SMOVE 0,S").Append("\n");
            BASIC.Append("     END").Append("\n");
            //
            //
            //

            return BASIC.ToString();
        }

    }
}
