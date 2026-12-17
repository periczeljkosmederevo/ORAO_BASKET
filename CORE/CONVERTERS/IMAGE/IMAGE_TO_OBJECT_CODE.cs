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
 * Class Description : Creates image object code.                             *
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
 * Copyright  10.8.2018  , Perić Željko                                 *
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
            // Generate image object code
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
            // Compress object code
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
            // Copy original image to new bitmap
            Bitmap bmp = (Bitmap)Original_image.Clone();

            // image width and height
            int Image_width = bmp.Width;
            int Image_height = bmp.Height;

            // Rectangle size
            Rectangle Rectangle = new Rectangle(0, 0, Image_width, Image_height);

            // Lock bitmap inside memory for faster processing and load bitmap data
            BitmapData bmp_Data = bmp.LockBits(Rectangle, ImageLockMode.ReadOnly, bmp.PixelFormat);

            // Load ADDRESS of the first byte of the bitmap,
            // it is pointer to the ADDRESS
            IntPtr bmp_First_byte_ADDRESS = bmp_Data.Scan0;

            // Exact total number of bytes
            int Number_of_bytes = bmp_Data.Stride * bmp_Data.Height;

            //
            // Calculate number of aligment bytes
            //
            int  line_byte_number = 0;
            if (bmp_Data.Width % 8 == 0)
                line_byte_number = bmp_Data.Width / 8;
            else
                line_byte_number = (bmp_Data.Width / 8) + 1;


            Number_of_bytes_in_line = line_byte_number.ToString();

            int Number_of_aligment_bytes = bmp_Data.Stride - line_byte_number;

            // One dimensional byte array for memorizing bitmap bytes
            byte[] bmp_RGB_values = new byte[Number_of_bytes];

            // Copy values of RGB components of pixel color from bitmap to matrix
            Marshal.Copy(bmp_First_byte_ADDRESS, bmp_RGB_values, 0, Number_of_bytes);


            // Unlock bitmap inside memory
            bmp.UnlockBits(bmp_Data);

            //
            // Copy bytes to Byte Array,
            // and skip aligment bytes
            //
            string Byte_Array = string.Empty;

            // Byte counter
            int b = 0;
            for (int i = 0; i < Number_of_bytes; i++)
            {

                //
                // Get
                //
                string bin = (Convert.ToString(bmp_RGB_values[i],2));
                string rb = bin;

                if (Image_Type == "RASTER IMAGE")
                {
                    //
                    // For Raster image type
                    // Reverse bit order and get value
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
                    // reset byte counter
                    b = 0;

                    // skip aligment bytes at the begining of line
                    i += Number_of_aligment_bytes;
                }
            }


            Byte_Array = Byte_Array.TrimEnd(',');

            //
            // Compress object code
            //
            if (Compression == "YES")
            {
                if (Method == "BASIC")
                    Byte_Array = Basic_Code_Compression(Byte_Array);
                else
                    Byte_Array = Assembler_Code_Compression(Byte_Array);
            }


            //
            // Return converted image bytes to byte array
            // 
            return Byte_Array;
        }

        public string Basic_Code_Compression(string Code)
        {
            //
            // If object code contains
            // more than three same byte values in a row compress it to :
            //
            // - Count of bytes, Byte value
            //
            // - for start of compressed code
            //

            //
            // Array of image bytes
            //
            string [] Bytes = Code.Split(',');

            string CC = string.Empty; // compresed code

            string b = string.Empty; // byte value

            int n = 0; // counter of same byte values
            int x = 0; // byte counter end position
            int y = 0; // byte counter start position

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
            // If object code contains
            // $FF or $00 byte values in a row compress it to :
            //
            //  Byte value, Count of bytes,
            //
            //

            //
            // Array of image bytes
            //
            string [] Bytes = Code.Split(',');

            string CC = string.Empty; // compresed code

            string b = string.Empty; // byte value

            int n = 0; // counter of same byte values
            int x = 0; // byte counter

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
