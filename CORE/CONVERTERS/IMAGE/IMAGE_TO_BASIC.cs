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

using System.Text;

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
            var BASIC = new StringBuilder(4096);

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
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW IMAGE    *");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     W=").Append(Image_Width.ToString()).Append("\n");
            BASIC.Append("     H=").Append(Image_Height.ToString()).Append("\n");
            BASIC.Append("     XS=0").Append("\n");
            BASIC.Append("     YS=255").Append("\n");
            BASIC.Append("     X=XS").Append("\n");
            BASIC.Append("     Y=YS").Append("\n");
            BASIC.Append("     M=").Append(draw_mode).Append("\n");
            BASIC.Append("     FOR I=0 TO ").Append(n.ToString()).Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     IF J=0 THEN M=-M:GOTO :L1:").Append("\n");
            BASIC.Append("     MOVE X,Y").Append("\n");
            BASIC.Append("     X=X+J").Append("\n");
            BASIC.Append("     IF M=1 THEN DRAW X-1,Y").Append("\n");
            BASIC.Append("     M=-M").Append("\n");
            BASIC.Append("     IF X=XS+W THEN Y=Y-1:X=XS:M=").Append(draw_mode).Append("\n");
            BASIC.Append(":L1: NEXT I").Append("\n");
            BASIC.Append("     END").Append("\n");
            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     IMAGE CODE    *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);

            while (BASIC.Length > 0 && BASIC[^1] == '\n') BASIC.Length--;

            return BASIC.ToString();
        }

        #endregion

        #region-   Byte Array No Compression   -
        string Byte_Array_No_Compression(string Object_Code,
                                         int Image_Width,
                                         int Image_Height)
        {
            var BASIC = new StringBuilder(4096);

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
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW IMAGE    *");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     W=").Append(w.ToString()).Append("\n");
            BASIC.Append("     H=").Append(h.ToString()).Append("\n");
            BASIC.Append("     X=0").Append("\n");
            BASIC.Append("     Y=0").Append("\n");
            BASIC.Append("     M=(24576+(Y*32*8))+X").Append("\n");
            BASIC.Append("     N=0").Append("\n");
            BASIC.Append("     FOR I=0 TO ").Append(n.ToString()).Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     POKE M+I,J").Append("\n");
            BASIC.Append("     N=N+1").Append("\n");
            BASIC.Append("     IF N=W THEN M=M+(32-W):N=0").Append("\n");
            BASIC.Append("     NEXT I").Append("\n");
            BASIC.Append("     END").Append("\n");
            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     IMAGE CODE    *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);

            while (BASIC.Length > 0 && BASIC[^1] == '\n') BASIC.Length--;

            return BASIC.ToString();
        }
        #endregion


        #region-  Line Array Basic Compression   -
        string Line_Array_Basic_Compression(string Object_Code,
                                             int Image_Width,
                                             int Image_Height,
                                             string Image_Back_Color)
        {
            var BASIC = new StringBuilder(4096);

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
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW IMAGE    *");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     W=").Append(Image_Width.ToString()).Append("\n");
            BASIC.Append("     H=").Append(Image_Height.ToString()).Append("\n");
            BASIC.Append("     XS=0").Append("\n");
            BASIC.Append("     YS=255").Append("\n");
            BASIC.Append("     X=XS").Append("\n");
            BASIC.Append("     Y=YS").Append("\n");
            BASIC.Append("     M=").Append(draw_mode).Append("\n");
            BASIC.Append("     FOR I=0 TO ").Append(n.ToString()).Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     IF J=0 THEN M=-M:GOTO :L1:").Append("\n");
            BASIC.Append("     IF J<0 THEN GOSUB :L2::GOTO :L1:").Append("\n");
            BASIC.Append("     MOVE X,Y").Append("\n");
            BASIC.Append("     X=X+J").Append("\n");
            BASIC.Append("     IF M=1 THEN DRAW X-1,Y").Append("\n");
            BASIC.Append("     M=-M").Append("\n");
            BASIC.Append("     IF X=XS+W THEN Y=Y-1:X=XS:M=").Append(draw_mode).Append("\n");
            BASIC.Append(":L1: NEXT I").Append("\n");
            BASIC.Append("     END").Append("\n");
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *  DECOMPRESS IMAGE *");
            BASIC.Append(":L2: L=J").Append("\n");
            BASIC.Append("     I=I+1").Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     IF J=0 THEN M=-M:RETURN").Append("\n");
            BASIC.Append("     FOR D=L TO -1").Append("\n");
            BASIC.Append("     MOVE X,Y").Append("\n");
            BASIC.Append("     X=X+J").Append("\n");
            BASIC.Append("     IF M=1 THEN DRAW X-1,Y").Append("\n");
            BASIC.Append("     M=-M").Append("\n");
            BASIC.Append("     IF X=XS+W THEN Y=Y-1:X=XS:M=").Append(draw_mode).Append("\n");
            BASIC.Append("     NEXT D").Append("\n");
            BASIC.Append("     RETURN").Append("\n");
            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     IMAGE CODE    *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);

            while (BASIC.Length > 0 && BASIC[^1] == '\n') BASIC.Length--;

            return BASIC.ToString();
        }


        #endregion

        #region-   Byte Array Basic Compression   -
        string Byte_Array_Basic_Compression(string Object_Code,
                                            int Image_Width,
                                            int Image_Height)
        {
            var BASIC = new StringBuilder(4096);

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
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW IMAGE    *");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     W=").Append(w.ToString()).Append("\n");
            BASIC.Append("     H=").Append(h.ToString()).Append("\n");
            BASIC.Append("     X=0").Append("\n");
            BASIC.Append("     Y=0").Append("\n");
            BASIC.Append("     T=0").Append("\n");
            BASIC.Append("     M=(24576+(Y*32*8))+X").Append("\n");
            BASIC.Append("     N=0").Append("\n");
            BASIC.Append("     FOR I=0 TO ").Append(n.ToString()).Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     IF J<0 THEN GOSUB :L1::GOTO :L0:").Append("\n");
            BASIC.Append("     POKE M+T,J").Append("\n");
            BASIC.Append("     T=T+1").Append("\n");
            BASIC.Append("     N=N+1").Append("\n");
            BASIC.Append("     IF N=W THEN M=M+(32-W):N=0").Append("\n");
            BASIC.Append(":L0: NEXT I").Append("\n");
            BASIC.Append("     END").Append("\n");
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *  DECOMPRESS IMAGE *");
            BASIC.Append(":L1: L=J").Append("\n");
            BASIC.Append("     I=I+1").Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     FOR K=L TO -1").Append("\n");
            BASIC.Append("     POKE M+T,J").Append("\n");
            BASIC.Append("     T=T+1").Append("\n");
            BASIC.Append("     N=N+1").Append("\n");
            BASIC.Append("     IF N=W THEN M=M+(32-W):N=0").Append("\n");
            BASIC.Append("     NEXT K").Append("\n");
            BASIC.Append("     RETURN").Append("\n");

            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     IMAGE CODE    *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);

            while (BASIC.Length > 0 && BASIC[^1] == '\n') BASIC.Length--;

            return BASIC.ToString();
        }
        #endregion

        #region-   Byte Array Assembler Compression   -
        string Byte_Array_Assembler_Compression(string Object_Code,
                                            int Image_Width,
                                            int Image_Height)
        {
            var BASIC = new StringBuilder(4096);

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
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     DRAW IMAGE    *");
            BASIC.Append("     CLS").Append("\n");
            BASIC.Append("     W=").Append(w.ToString()).Append("\n");
            BASIC.Append("     H=").Append(h.ToString()).Append("\n");
            BASIC.Append("     X=0").Append("\n");
            BASIC.Append("     Y=0").Append("\n");
            BASIC.Append("     T=0").Append("\n");
            BASIC.Append("     M=(24576+(Y*32*8))+X").Append("\n");
            BASIC.Append("     N=0").Append("\n");
            BASIC.Append("     FOR I=0 TO ").Append(n.ToString()).Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     IF J=255 OR J=0 THEN GOSUB :L1::GOTO :L0:").Append("\n");
            BASIC.Append("     POKE M+T,J").Append("\n");
            BASIC.Append("     T=T+1").Append("\n");
            BASIC.Append("     N=N+1").Append("\n");
            BASIC.Append("     IF N=W THEN M=M+(32-W):N=0").Append("\n");
            BASIC.Append(":L0: NEXT I").Append("\n");
            BASIC.Append("     END").Append("\n");
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *  DECOMPRESS IMAGE *");
            BASIC.Append(":L1: L=J").Append("\n");
            BASIC.Append("     I=I+1").Append("\n");
            BASIC.Append("     READ J").Append("\n");
            BASIC.Append("     FOR K=0 TO J-1").Append("\n");
            BASIC.Append("     POKE M+T,L").Append("\n");
            BASIC.Append("     T=T+1").Append("\n");
            BASIC.Append("     N=N+1").Append("\n");
            BASIC.Append("     IF N=W THEN M=M+(32-W):N=0").Append("\n");
            BASIC.Append("     NEXT K").Append("\n");
            BASIC.Append("     RETURN").Append("\n");
            //
            // DATA LINIJE
            //
            BASIC_DATA_BUILDER.AppendRemBanner(BASIC, "     REM *     IMAGE CODE    *");

            n = OC.Length;
            BASIC_DATA_BUILDER.AppendDataLines(BASIC, OC);

            while (BASIC.Length > 0 && BASIC[^1] == '\n') BASIC.Length--;

            return BASIC.ToString();
        }
        #endregion

    }
}
