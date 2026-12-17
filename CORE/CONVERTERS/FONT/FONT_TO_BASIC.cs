/******************************************************************************
 * Program name  : Program                                                    *
 * Program ver.  : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 20.4.2019                                                  *
 * Time created  : 9:55                                                       *
 *                                                                            *
 *                                                                            *
 * Program Description : Creates BASIC program that shows font from,          *
 *                       font object code.                                    *
 *                                                                            *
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
 * Copyright  20.4.2019  , Perić Željko                                   *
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

namespace ORAO_BASKET.CORE.CONVERTERS.FONT
{
    /// <summary>
    /// Description of FONT_TO_BASIC.
    /// </summary>
    public class FONT_TO_BASIC
    {
        public string Convert_To_Basic(string Object_Code, string Document_Type, string Character_Set)
        {
            //
            //
            //
            string BASIC = string.Empty;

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
            // TITLE
            //
            BASIC += "     REM *********************" + "\n";
            if (Document_Type == "Font")
                BASIC += "     REM *     FONT CODE     *" + "\n";
            else
                BASIC += "     REM *   LETTER CODE     *" + "\n";
            BASIC += "     REM *********************" + "\n";
            //
            // DATA LINES
            //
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
            if (Document_Type == "Font")
            {
                //
                // SET FONT CODE TO MEMORY ZERO PAGE 10
                // AND SET VECTOR DECIMAL ADDRESS
                // 
                // SPECIAL CHAR - 513
                // UPPER CASE 	- 514
                // LOWER CASE 	- 515
                //
                BASIC += "     REM *********************" + "\n";
                BASIC += "     REM *      SET FONT     *" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     CLEAR" + "\n";
                BASIC += "     RESTORE" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     REM Font vector address *" + "\n";
                BASIC += "     REM special char - 513  *" + "\n";
                BASIC += "     REM upper case   - 514  *" + "\n";
                BASIC += "     REM lower case   - 515  *" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     VA=" + Font_Vector_Address + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     REM Font zero page      *" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     ZP=16" + "\n";
                BASIC += "     POKE VA,ZP" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     REM Font memory address *" + "\n";
                BASIC += "     REM *********************" + "\n";
                BASIC += "     MA=4096" + "\n";
                BASIC += "     FOR I=0 TO " + (+n - 1).ToString() + "\n";
                BASIC += "     READ J" + "\n";
                BASIC += "     POKE MA+I,J" + "\n";
                BASIC += "     NEXT I" + "\n";
                BASIC += "     END" + "\n";
            }
            else
            {

                BASIC += "     END" + "\n";
            }

            return BASIC;
        }

    }
}
