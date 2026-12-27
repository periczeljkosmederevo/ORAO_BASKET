/******************************************************************************
 * Class name    : IMAGE TO OBJECT CODE                                       *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 10.8.2018                                                  *
 * Time created  : 19:37                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira objektni kod slike.                             *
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

using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ORAO_BASKET.CORE.CONVERTERS.IMAGE
{
    public class IMAGE_TO_OBJECT_CODE
    {
        public string Number_of_bytes_in_line = string.Empty;

        public string Convert_To_Line_Array(Bitmap ORG,
                                            string Background_Color,
                                            string Compression,
                                            string Method)
        {
            int w = ORG.Width;
            int h = ORG.Height;

            string Line_Array = string.Empty;

            float a = 0;

            int n = 0;
            int y = 0;
            int x = 0;

            //
            // Generiši objektni kod slike
            //
            if (Background_Color == "WHITE")
            {
                for (y = 0; y < h; y++)
                {
                    for (x = 0; x < w; x++)
                    {
                        a = ORG.GetPixel(x, y).GetBrightness();

                        n = 0;
                        while (a == 1)
                        {
                            n++;
                            x++;
                            if (x < w)
                                a = ORG.GetPixel(x, y).GetBrightness();
                            else
                                a = -1;
                        }

                        Line_Array += n.ToString() + ',';

                        if (x < w)
                        {
                            n = 0;
                            while (a == 0)
                            {
                                n++;
                                x++;
                                if (x < w)
                                    a = ORG.GetPixel(x, y).GetBrightness();
                                else
                                    a = -1;

                            }

                            Line_Array += n.ToString() + ',';

                            if (x < w)
                                x--;
                        }
                    }
                }

                Line_Array = Line_Array.TrimEnd(',');
            }
            else
            {
                for (y = 0; y < h; y++)
                {
                    for (x = 0; x < w; x++)
                    {
                        a = ORG.GetPixel(x, y).GetBrightness();

                        n = 0;
                        while (a == 0)
                        {
                            n++;
                            x++;
                            if (x < w)
                                a = ORG.GetPixel(x, y).GetBrightness();
                            else
                                a = -1;
                        }

                        Line_Array += n.ToString() + ',';

                        if (x < w)
                        {
                            n = 0;
                            while (a == 1)
                            {
                                n++;
                                x++;
                                if (x < w)
                                    a = ORG.GetPixel(x, y).GetBrightness();
                                else
                                    a = -1;

                            }

                            Line_Array += n.ToString() + ',';

                            if (x < w)
                                x--;
                        }
                    }
                }

                Line_Array = Line_Array.TrimEnd(',');
            }

            //
            // Komprimuj objektni kod
            //
            if (Compression == "YES")
            {
                if (Method == "BASIC")
                    Line_Array = Basic_Code_Compression(Line_Array);
                else
                    Line_Array = Assembler_Code_Compression(Line_Array);
            }

            return Line_Array;
        }

        public string Convert_To_Byte_Array(Bitmap Original_image,
                                            string Image_Type,
                                            string Compression,
                                            string Method)
        {
            // Kopiraj originalnu sliku u novu bitmapu
            Bitmap bmp = (Bitmap)Original_image.Clone();

            // Širina i visina slike
            int Image_width = bmp.Width;
            int Image_height = bmp.Height;

            // Dimenzije pravougaonika
            Rectangle Rectangle = new Rectangle(0, 0, Image_width, Image_height);

            // Zaključaj bitmapu u memoriji radi brže obrade i učitaj podatke
            BitmapData bmp_Data = bmp.LockBits(Rectangle, ImageLockMode.ReadOnly, bmp.PixelFormat);

            // Učitaj adresu prvog bajta bitmape
            // (pokazivač na adresu)
            IntPtr bmp_First_byte_ADDRESS = bmp_Data.Scan0;

            // Tačan ukupan broj bajtova
            int Number_of_bytes = bmp_Data.Stride * bmp_Data.Height;

            //
            // Izračunaj broj bajtova za poravnanje
            //
            int  line_byte_number = 0;
            if (bmp_Data.Width % 8 == 0)
                line_byte_number = bmp_Data.Width / 8;
            else
                line_byte_number = (bmp_Data.Width / 8) + 1;


            Number_of_bytes_in_line = line_byte_number.ToString();

            int Number_of_aligment_bytes = bmp_Data.Stride - line_byte_number;

            // Jednodimenzionalni niz za čuvanje bajtova bitmape
            byte[] bmp_RGB_values = new byte[Number_of_bytes];

            // Kopiraj RGB komponente boje piksela iz bitmape u niz
            Marshal.Copy(bmp_First_byte_ADDRESS, bmp_RGB_values, 0, Number_of_bytes);


            // Otključaj bitmapu u memoriji
            bmp.UnlockBits(bmp_Data);

            //
            // Kopiraj bajtove u izlazni niz,
            // i preskoči bajtove za poravnanje
            //
            string Byte_Array = string.Empty;

            // Brojač bajtova
            int b = 0;
            for (int i = 0; i < Number_of_bytes; i++)
            {

                //
                // Uzmi vrednost
                //
                string bin = (Convert.ToString(bmp_RGB_values[i],2));
                string rb = bin;

                if (Image_Type == "RASTER IMAGE")
                {
                    //
                    // Za rasterski tip slike
                    // Obrni redosled bitova i uzmi vrednost
                    //					
                    while (bin.Length < 8)
                    {
                        bin = bin.Insert(0, "0");
                    }

                    rb = string.Empty;
                    for (int j = 0; j < 8; j++)
                    {
                        rb = rb.Insert(0, bin[j].ToString());
                    }
                }

                Byte_Array += Convert.ToInt32(rb, 2) + ",";


                b++;
                if (b == line_byte_number)
                {
                    // Resetuj brojač bajtova
                    b = 0;

                    // Preskoči bajtove za poravnanje na početku linije
                    i += Number_of_aligment_bytes;
                }
            }


            Byte_Array = Byte_Array.TrimEnd(',');

            //
            // Komprimuj objektni kod
            //
            if (Compression == "YES")
            {
                if (Method == "BASIC")
                    Byte_Array = Basic_Code_Compression(Byte_Array);
                else
                    Byte_Array = Assembler_Code_Compression(Byte_Array);
            }


            //
            // Vrati konvertovane bajtove slike
            // 
            return Byte_Array;
        }

        public string Basic_Code_Compression(string Code)
        {
            //
            // Ako objektni kod sadrži
            // više od tri ista uzastopna bajta, komprimuj u:
            //
            // - Broj bajtova, vrednost bajta
            //
            // - oznaka početka komprimovanog koda
            //

            //
            // Niz bajtova slike
            //
            string [] Bytes = Code.Split(',');

            string CC = string.Empty; // Komprimovani kod

            string b = string.Empty; // Vrednost bajta

            int n = 0; // Brojač istih uzastopnih bajtova
            int x = 0; // Krajnja pozicija brojača bajtova
            int y = 0; // Početna pozicija brojača bajtova

            while (x < Bytes.Length)
            {
                b = Bytes[x];
                n = 0;
                while (x < Bytes.Length && b == Bytes[x])
                {
                    n++;
                    x++;
                }

                if (n > 2)
                {
                    CC += '-' + n.ToString() + ',' + b + ',';
                    y = x;
                }
                else
                {
                    while (y != x)
                    {
                        CC += Bytes[y] + ",";
                        y++;
                    }
                }
            }

            Code = string.Empty;
            Code = CC.TrimEnd(',');

            return Code;
        }

        public string Assembler_Code_Compression(string Code)
        {
            //
            // Ako objektni kod sadrži
            // uzastopne $FF ili $00 bajtove, komprimuj u:
            //
            //  Vrednost bajta, broj bajtova
            //
            //

            //
            // Niz bajtova slike
            //
            string [] Bytes = Code.Split(',');

            string CC = string.Empty; // Komprimovani kod

            string b = string.Empty; // Vrednost bajta

            int n = 0; // Brojač istih uzastopnih bajtova
            int x = 0; // Brojač bajtova

            for (x = 0; x < Bytes.Length; x++)
            {
                CC += Bytes[x] + ',';

                if (Bytes[x] == "255")
                {
                    n = 0;
                    while (x < Bytes.Length && Bytes[x] == "255")
                    {
                        n++;
                        x++;

                        if (n == 255)
                        {
                            CC += n.ToString() + ',' + Bytes[x] + ',';
                            n = 0;
                        }
                    }

                    CC += n.ToString() + ',';

                    if (x < Bytes.Length)
                        x--;
                }
                else if (Bytes[x] == "0")
                {
                    n = 0;
                    while (x < Bytes.Length && Bytes[x] == "0")
                    {
                        n++;
                        x++;
                        if (n == 255)
                        {
                            CC += n.ToString() + ',' + Bytes[x] + ',';
                            n = 0;
                        }

                    }

                    CC += n.ToString() + ',';

                    if (x < Bytes.Length)
                        x--;
                }
            }

            Code = string.Empty;
            Code = CC.TrimEnd(',');

            return Code;
        }
    }

}
