/******************************************************************************
 * Class name    : IMAGE TO BASIC                                             *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 10.8.2018                                                  *
 * Time created  : 22:01                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira BASIC program koji prikazuje sliku iz           *
 *                       objektnog koda slike.                                *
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
 * Copyright  10.8.2018  , Perić Željko                                 *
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
    public class IMAGE_TO_BASIC
    {
        public string Convert_To_Basic(string Object_Code,
                                       int Image_Width,
                                       int Image_Height,
                                       string Use_Image_Compression,
                                       string Compression_Method,
                                       string Conversion_Method,
                                       string Image_Back_Color)
        {
            string BASIC = string.Empty;


            if (Use_Image_Compression == "NO")
            {
                if (Conversion_Method == "LINE ARRAY")
                {
                    BASIC = Line_Array_No_Compression(Object_Code,
                                                      Image_Width,
                                                      Image_Height,
                                                      Image_Back_Color);
                }
                else
                {
                    BASIC = Byte_Array_No_Compression(Object_Code,
                                                      Image_Width, Image_Height);
                }
            }
            else
            {
                if (Conversion_Method == "LINE ARRAY" && Compression_Method == "BASIC")
                {
                    BASIC = Line_Array_Basic_Compression(Object_Code,
                                                         Image_Width,
                                                         Image_Height,
                                                         Image_Back_Color);
                }
                else if (Conversion_Method == "BYTE ARRAY" && Compression_Method == "BASIC")
                {
                    BASIC = Byte_Array_Basic_Compression(Object_Code,
                                                         Image_Width,
                                                         Image_Height);
                }
                else if (Conversion_Method == "BYTE ARRAY" && Compression_Method == "ASSEMBLER")
                {
                    BASIC = Byte_Array_Assembler_Compression(Object_Code,
                                                         Image_Width,
                                                         Image_Height);
                }
            }
            //
            //
            //
            return BASIC;
        }

        #region-  Line Array No Compression   -
        string Line_Array_No_Compression(string Object_Code,
                                          int Image_Width,
                                          int Image_Height,
                                          string Image_Back_Color)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = OC.Length-1;
            int m = 0;
            int i = 0;

            int draw_mode = 0;
            if (Image_Back_Color == "WHITE")
                draw_mode = 1;
            else
                draw_mode = -1;

            //
            // ISCRTAJ SLIKU
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW IMAGE    *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     W=" + Image_Width.ToString() + "\n";
            BASIC += "     H=" + Image_Height.ToString() + "\n";
            BASIC += "     XS=0" + "\n";
            BASIC += "     YS=255" + "\n";
            BASIC += "     X=XS" + "\n";
            BASIC += "     Y=YS" + "\n";
            BASIC += "     M=" + draw_mode + "\n";
            BASIC += "     FOR I=0 TO " + n.ToString() + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     IF J=0 THEN M=-M:GOTO :L1:" + "\n";
            BASIC += "     MOVE X,Y" + "\n";
            BASIC += "     X=X+J" + "\n";
            BASIC += "     IF M=1 THEN DRAW X-1,Y" + "\n";
            BASIC += "     M=-M" + "\n";
            BASIC += "     IF X=XS+W THEN Y=Y-1:X=XS:M=" + draw_mode + "\n";
            BASIC += ":L1: NEXT I" + "\n";
            BASIC += "     END" + "\n";
            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     IMAGE CODE    *" + "\n";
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

            BASIC = BASIC.TrimEnd('\n');

            return BASIC;
        }

        #endregion

        #region-   Byte Array No Compression   -
        string Byte_Array_No_Compression(string Object_Code,
                                         int Image_Width,
                                         int Image_Height)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = OC.Length-1;
            int m = 0;
            int i = 0;

            int w = 0;
            int h = 0;

            if (Image_Width % 8 == 0)
                w = Image_Width / 8;
            else
                w = (Image_Width / 8) + 1;

            if (Image_Height % 8 == 0)
                h = Image_Height / 8;
            else
                h = (Image_Height / 8) + 1;

            //
            // ISCRTAJ SLIKU
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW IMAGE    *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     W=" + w.ToString() + "\n";
            BASIC += "     H=" + h.ToString() + "\n";
            BASIC += "     X=0" + "\n";
            BASIC += "     Y=0" + "\n";
            BASIC += "     M=(24576+(Y*32*8))+X" + "\n";
            BASIC += "     N=0" + "\n";
            BASIC += "     FOR I=0 TO " + n.ToString() + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     POKE M+I,J" + "\n";
            BASIC += "     N=N+1" + "\n";
            BASIC += "     IF N=W THEN M=M+(32-W):N=0" + "\n";
            BASIC += "     NEXT I" + "\n";
            BASIC += "     END" + "\n";
            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     IMAGE CODE    *" + "\n";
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

            BASIC = BASIC.TrimEnd('\n');

            return BASIC;
        }
        #endregion


        #region-  Line Array Basic Compression   -
        string Line_Array_Basic_Compression(string Object_Code,
                                             int Image_Width,
                                             int Image_Height,
                                             string Image_Back_Color)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = OC.Length-1;
            int m = 0;
            int i = 0;

            int draw_mode = 0;
            if (Image_Back_Color == "WHITE")
                draw_mode = 1;
            else
                draw_mode = -1;

            //
            // ISCRTAJ SLIKU
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW IMAGE    *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     W=" + Image_Width.ToString() + "\n";
            BASIC += "     H=" + Image_Height.ToString() + "\n";
            BASIC += "     XS=0" + "\n";
            BASIC += "     YS=255" + "\n";
            BASIC += "     X=XS" + "\n";
            BASIC += "     Y=YS" + "\n";
            BASIC += "     M=" + draw_mode + "\n";
            BASIC += "     FOR I=0 TO " + n.ToString() + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     IF J=0 THEN M=-M:GOTO :L1:" + "\n";
            BASIC += "     IF J<0 THEN GOSUB :L2::GOTO :L1:" + "\n";
            BASIC += "     MOVE X,Y" + "\n";
            BASIC += "     X=X+J" + "\n";
            BASIC += "     IF M=1 THEN DRAW X-1,Y" + "\n";
            BASIC += "     M=-M" + "\n";
            BASIC += "     IF X=XS+W THEN Y=Y-1:X=XS:M=" + draw_mode + "\n";
            BASIC += ":L1: NEXT I" + "\n";
            BASIC += "     END" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *  DECOMPRESS IMAGE *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += ":L2: L=J" + "\n";
            BASIC += "     I=I+1" + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     IF J=0 THEN M=-M:RETURN" + "\n";
            BASIC += "     FOR D=L TO -1" + "\n";
            BASIC += "     MOVE X,Y" + "\n";
            BASIC += "     X=X+J" + "\n";
            BASIC += "     IF M=1 THEN DRAW X-1,Y" + "\n";
            BASIC += "     M=-M" + "\n";
            BASIC += "     IF X=XS+W THEN Y=Y-1:X=XS:M=" + draw_mode + "\n";
            BASIC += "     NEXT D" + "\n";
            BASIC += "     RETURN" + "\n";
            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     IMAGE CODE    *" + "\n";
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

            BASIC = BASIC.TrimEnd('\n');

            return BASIC;
        }


        #endregion

        #region-   Byte Array Basic Compression   -
        string Byte_Array_Basic_Compression(string Object_Code,
                                            int Image_Width,
                                            int Image_Height)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = OC.Length-1;
            int m = 0;
            int i = 0;

            int w = 0;
            int h = 0;

            if (Image_Width % 8 == 0)
                w = Image_Width / 8;
            else
                w = (Image_Width / 8) + 1;

            if (Image_Height % 8 == 0)
                h = Image_Height / 8;
            else
                h = (Image_Height / 8) + 1;

            //
            // ISCRTAJ SLIKU
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW IMAGE    *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     W=" + w.ToString() + "\n";
            BASIC += "     H=" + h.ToString() + "\n";
            BASIC += "     X=0" + "\n";
            BASIC += "     Y=0" + "\n";
            BASIC += "     T=0" + "\n";
            BASIC += "     M=(24576+(Y*32*8))+X" + "\n";
            BASIC += "     N=0" + "\n";
            BASIC += "     FOR I=0 TO " + n.ToString() + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     IF J<0 THEN GOSUB :L1::GOTO :L0:" + "\n";
            BASIC += "     POKE M+T,J" + "\n";
            BASIC += "     T=T+1" + "\n";
            BASIC += "     N=N+1" + "\n";
            BASIC += "     IF N=W THEN M=M+(32-W):N=0" + "\n";
            BASIC += ":L0: NEXT I" + "\n";
            BASIC += "     END" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *  DECOMPRESS IMAGE *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += ":L1: L=J" + "\n";
            BASIC += "     I=I+1" + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     FOR K=L TO -1" + "\n";
            BASIC += "     POKE M+T,J" + "\n";
            BASIC += "     T=T+1" + "\n";
            BASIC += "     N=N+1" + "\n";
            BASIC += "     IF N=W THEN M=M+(32-W):N=0" + "\n";
            BASIC += "     NEXT K" + "\n";
            BASIC += "     RETURN" + "\n";

            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     IMAGE CODE    *" + "\n";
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

            BASIC = BASIC.TrimEnd('\n');

            return BASIC;
        }
        #endregion

        #region-   Byte Array Assembler Compression   -
        string Byte_Array_Assembler_Compression(string Object_Code,
                                            int Image_Width,
                                            int Image_Height)
        {
            string BASIC = string.Empty;

            string [] OC = Object_Code.Split(',');

            int n = OC.Length-1;
            int m = 0;
            int i = 0;

            int w = 0;
            int h = 0;

            if (Image_Width % 8 == 0)
                w = Image_Width / 8;
            else
                w = (Image_Width / 8) + 1;

            if (Image_Height % 8 == 0)
                h = Image_Height / 8;
            else
                h = (Image_Height / 8) + 1;

            //
            // ISCRTAJ SLIKU
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     DRAW IMAGE    *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     CLS" + "\n";
            BASIC += "     W=" + w.ToString() + "\n";
            BASIC += "     H=" + h.ToString() + "\n";
            BASIC += "     X=0" + "\n";
            BASIC += "     Y=0" + "\n";
            BASIC += "     T=0" + "\n";
            BASIC += "     M=(24576+(Y*32*8))+X" + "\n";
            BASIC += "     N=0" + "\n";
            BASIC += "     FOR I=0 TO " + n.ToString() + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     IF J=255 OR J=0 THEN GOSUB :L1::GOTO :L0:" + "\n";
            BASIC += "     POKE M+T,J" + "\n";
            BASIC += "     T=T+1" + "\n";
            BASIC += "     N=N+1" + "\n";
            BASIC += "     IF N=W THEN M=M+(32-W):N=0" + "\n";
            BASIC += ":L0: NEXT I" + "\n";
            BASIC += "     END" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *  DECOMPRESS IMAGE *" + "\n";
            BASIC += "     REM *********************" + "\n";
            BASIC += ":L1: L=J" + "\n";
            BASIC += "     I=I+1" + "\n";
            BASIC += "     READ J" + "\n";
            BASIC += "     FOR K=0 TO J-1" + "\n";
            BASIC += "     POKE M+T,L" + "\n";
            BASIC += "     T=T+1" + "\n";
            BASIC += "     N=N+1" + "\n";
            BASIC += "     IF N=W THEN M=M+(32-W):N=0" + "\n";
            BASIC += "     NEXT K" + "\n";
            BASIC += "     RETURN" + "\n";
            //
            // DATA LINIJE
            //
            BASIC += "     REM *********************" + "\n";
            BASIC += "     REM *     IMAGE CODE    *" + "\n";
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

            BASIC = BASIC.TrimEnd('\n');

            return BASIC;
        }
        #endregion

    }
}
