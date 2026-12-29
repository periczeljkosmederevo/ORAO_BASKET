/******************************************************************************
 * Class name    : Program                                                    *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 20.4.2019                                                  *
 * Time created  : 9:55                                                       *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira BASIC program koji prikazuje font iz            *
 *                     objektnog koda fonta.                                  *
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
 * Copyright  20.4.2019  , Perić Željko                                   *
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

namespace ORAO_BASKET.CORE.CONVERTERS.FONT
{
    /// <summary>
    /// Kreira BASIC program koji prikazuje font iz objektnog koda.
    /// </summary>
    public class FONT_TO_BASIC
    {
        public string Convert_To_Basic(string Object_Code, string Document_Type, string Character_Set)
        {
            //
            //
            //
            var BASIC = new StringBuilder(1024);

            string [] OC = Object_Code.Split(',');

            int Font_Vector_Address = 0;
            switch (Character_Set)
            {
                case "Upper case":
                    Font_Vector_Address = 514;
                    break;
                case "Lower case":
                    Font_Vector_Address = 515;
                    break;
                case "Special char":
                    Font_Vector_Address = 513;
                    break;
            }

            int n = 0;
            int m = 0;
            int i = 0;

            //
            // NASLOV
            //
            BASIC.Append("     REM *********************").Append("\n");
            if (Document_Type == "Font")
                BASIC.Append("     REM *     FONT CODE     *").Append("\n");
            else
                BASIC.Append("     REM *   LETTER CODE     *").Append("\n");
            BASIC.Append("     REM *********************").Append("\n");
            //
            // DATA LINIJE
            //
            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);
            if (Document_Type == "Font")
            {
                //
                // UPIŠI KOD FONTA U NULTU STRANU (ZP=16 dec. / $10 hex.)
                // I POSTAVI DECIMALNU ADRESU VEKTORA
                // 
                // SPECIJALNI ZNACI - 513
                // VELIKA SLOVA     - 514
                // MALA SLOVA       - 515
                //
                BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *      SET FONT     *");
                BASIC.Append("     CLEAR").Append("\n");
                BASIC.Append("     RESTORE").Append("\n");
                BASIC.Append("     REM *********************").Append("\n");
                BASIC.Append("     REM Font vector address *").Append("\n");
                BASIC.Append("     REM special char - 513  *").Append("\n");
                BASIC.Append("     REM upper case   - 514  *").Append("\n");
                BASIC.Append("     REM lower case   - 515  *").Append("\n");
                BASIC.Append("     REM *********************").Append("\n");
                BASIC.Append("     VA=").Append(Font_Vector_Address).Append("\n");
                BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM Font zero page      *");
                BASIC.Append("     ZP=16").Append("\n");
                BASIC.Append("     POKE VA,ZP").Append("\n");
                BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM Font memory address *");
                BASIC.Append("     MA=4096").Append("\n");
                BASIC.Append("     FOR I=0 TO ").Append((+n - 1).ToString()).Append("\n");
                BASIC.Append("     READ J").Append("\n");
                BASIC.Append("     POKE MA+I,J").Append("\n");
                BASIC.Append("     NEXT I").Append("\n");
                BASIC.Append("     END").Append("\n");
            }
            else
            {

                BASIC.Append("     END").Append("\n");
            }

            return BASIC.ToString();
        }

    }
}
