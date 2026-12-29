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
 * 29.12.2026 - Faza 1 optimizacije *
 *   (Perić Željko with Gemini AI): *
 *   - LockBits umesto GetPixel() u *
 *     Convert_To_Line_Array        *
 *   - StringBuilder umesto += u    *
 *     svim petljama                *
 *   - using Bitmap u               *
 *     Convert_To_Byte_Array        *
 *   - Tabela za obrtanje bitova    *
 *     umesto Convert.ToString(2)   *
 *   - Zaštita opsega kod n == 255  *
 *     u Assembler_Code_Compression *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;

namespace ORAO_BASKET.CORE.CONVERTERS.IMAGE
{
    public class IMAGE_TO_OBJECT_CODE
    {
        public string Number_of_bytes_in_line = string.Empty;

        private static readonly byte[] BitReverseTable = BuildBitReverseTable();

        private static byte[] BuildBitReverseTable()
        {
            byte[] table = new byte[256];
            for (int i = 0; i < 256; i++)
            {
                int v = i;
                int r = 0;
                for (int bit = 0; bit < 8; bit++)
                {
                    r = (r << 1) | (v & 1);
                    v >>= 1;
                }
                table[i] = (byte)r;
            }
            return table;
        }

        private static int ReadPixelBrightnessState(byte[] buffer, int rowOffset, int x)
        {
            int idx = rowOffset + (x << 2);
            byte b = buffer[idx];
            byte g = buffer[idx + 1];
            byte r = buffer[idx + 2];

            // Ekvivalentno Color.GetBrightness(): 1.0f samo za (255,255,255), 0.0f samo za (0,0,0)
            if (r == 255 && g == 255 && b == 255)
                return 1;
            if (r == 0 && g == 0 && b == 0)
                return 0;
            return 2;
        }

        public string Convert_To_Line_Array(Bitmap ORG,
                                            string Background_Color,
                                            string Compression,
                                            string Method)
        {
            int w = ORG.Width;
            int h = ORG.Height;

            Rectangle rect = new Rectangle(0, 0, w, h);
            BitmapData data = ORG.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            int stride = data.Stride;
            byte[] pixels = new byte[stride * h];
            try
            {
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
            }
            finally
            {
                ORG.UnlockBits(data);
            }

            var sb = new StringBuilder(Math.Max(64, (w * h) / 2));
            int firstState = Background_Color == "WHITE" ? 1 : 0;
            int secondState = Background_Color == "WHITE" ? 0 : 1;

            //
            // Generiši objektni kod slike
            //
            for (int y = 0; y < h; y++)
            {
                int rowOffset = y * stride;
                for (int x = 0; x < w; x++)
                {
                    int state = ReadPixelBrightnessState(pixels, rowOffset, x);

                    int n = 0;
                    while (state == firstState)
                    {
                        n++;
                        x++;
                        state = x < w ? ReadPixelBrightnessState(pixels, rowOffset, x) : -1;
                    }

                    sb.Append(n).Append(',');

                    if (x < w)
                    {
                        n = 0;
                        while (state == secondState)
                        {
                            n++;
                            x++;
                            state = x < w ? ReadPixelBrightnessState(pixels, rowOffset, x) : -1;
                        }

                        sb.Append(n).Append(',');

                        if (x < w && n > 0)
                            x--;
                    }
                }
            }

            if (sb.Length > 0)
                sb.Length--;

            string Line_Array = sb.ToString();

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
            // Kopiraj originalnu sliku u novu bitmapu i obezbedi njeno oslobađanje
            using Bitmap bmp = (Bitmap)Original_image.Clone();

            // Širina i visina slike
            int Image_width = bmp.Width;
            int Image_height = bmp.Height;

            // Dimenzije pravougaonika
            Rectangle Rectangle = new Rectangle(0, 0, Image_width, Image_height);

            // Zaključaj bitmapu u memoriji radi brže obrade i učitaj podatke
            BitmapData bmp_Data = bmp.LockBits(Rectangle, ImageLockMode.ReadOnly, bmp.PixelFormat);

            byte[] bmp_RGB_values;
            int Number_of_bytes;
            int line_byte_number;
            int Number_of_aligment_bytes;

            try
            {
                // Tačan ukupan broj bajtova
                Number_of_bytes = bmp_Data.Stride * bmp_Data.Height;

                // Izračunaj broj bajtova za poravnanje
                line_byte_number = (bmp_Data.Width + 7) / 8;
                Number_of_bytes_in_line = line_byte_number.ToString();
                Number_of_aligment_bytes = bmp_Data.Stride - line_byte_number;

                // Jednodimenzionalni niz za čuvanje bajtova bitmape
                bmp_RGB_values = new byte[Number_of_bytes];

                // Kopiraj bajtove iz bitmape u niz
                Marshal.Copy(bmp_Data.Scan0, bmp_RGB_values, 0, Number_of_bytes);
            }
            finally
            {
                // Otključaj bitmapu u memoriji
                bmp.UnlockBits(bmp_Data);
            }

            //
            // Kopiraj bajtove u izlazni niz,
            // i preskoči bajtove za poravnanje
            //
            bool isRaster = Image_Type == "RASTER IMAGE";
            var sb = new StringBuilder(Math.Max(64, Image_height * line_byte_number * 4));

            // Brojač bajtova u liniji
            int b = 0;
            for (int i = 0; i < Number_of_bytes; i++)
            {
                byte value = bmp_RGB_values[i];
                if (isRaster)
                {
                    // Za rasterski tip slike obrni redosled bitova preko tabele
                    value = BitReverseTable[value];
                }

                sb.Append(value).Append(',');

                b++;
                if (b == line_byte_number)
                {
                    b = 0;
                    i += Number_of_aligment_bytes;
                }
            }

            if (sb.Length > 0)
                sb.Length--;

            string Byte_Array = sb.ToString();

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
            // više od dva ista uzastopna bajta, komprimuj u:
            // -Broj bajtova, vrednost bajta
            //
            string[] Bytes = Code.Split(',');
            var sb = new StringBuilder(Code.Length);

            int x = 0; // Krajnja pozicija brojača bajtova
            int y = 0; // Početna pozicija brojača bajtova

            while (x < Bytes.Length)
            {
                string b = Bytes[x];
                int n = 0;
                while (x < Bytes.Length && b == Bytes[x])
                {
                    n++;
                    x++;
                }

                if (n > 2)
                {
                    sb.Append('-').Append(n).Append(',').Append(b).Append(',');
                    y = x;
                }
                else
                {
                    while (y != x)
                    {
                        sb.Append(Bytes[y]).Append(',');
                        y++;
                    }
                }
            }

            if (sb.Length > 0)
                sb.Length--;

            return sb.ToString();
        }

        public string Assembler_Code_Compression(string Code)
        {
            //
            // Ako objektni kod sadrži
            // uzastopne $FF ili $00 bajtove, komprimuj u:
            //  Vrednost bajta, broj bajtova
            //
            string[] Bytes = Code.Split(',');
            var sb = new StringBuilder(Code.Length);

            for (int x = 0; x < Bytes.Length; x++)
            {
                sb.Append(Bytes[x]).Append(',');

                if (Bytes[x] == "255" || Bytes[x] == "0")
                {
                    string target = Bytes[x];
                    int n = 0;
                    while (x < Bytes.Length && Bytes[x] == target)
                    {
                        n++;
                        x++;

                        if (n == 255)
                        {
                            sb.Append(n).Append(',');
                            if (x < Bytes.Length)
                                sb.Append(Bytes[x]).Append(',');
                            n = 0;
                        }
                    }

                    sb.Append(n).Append(',');

                    if (x < Bytes.Length)
                        x--;
                }
            }

            if (sb.Length > 0)
                sb.Length--;

            return sb.ToString();
        }
    }

}
