/******************************************************************************
 * Class name    : MONO_BITMAP_HELPER                                         *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C# (.NET 10)                                               *
 * Date created  : 29.12.2026                                                 *
 *                                                                            *
 * Class Description : Brza pomoćna klasa za rad sa monohromatskim bitmapama  *
 *                     i int[,] mrežama (1 = belo, -1 = crno) preko LockBits  *
 *                     i Marshal.Copy bez sporih SetPixel/GetPixel poziva.    *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  29.12.2026  , Perić Željko                                *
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

using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ORAO_BASKET.HELPERS
{
    /// <summary>
    /// Zajednički helper za brzo iscrtavanje i čitanje crno-belih bitmapa
    /// (FontDesigner, SpriteDesigner) preko LockBits umesto SetPixel/GetPixel.
    /// </summary>
    public static class MONO_BITMAP_HELPER
    {
        /// <summary>
        /// Upisuje int[,] matricu (1 = bela, ostalo = crna) direktno u Bitmap preko LockBits.
        /// </summary>
        public static void RenderIntGridToBitmap(Bitmap target, int[,] bits, int width, int height)
        {
            var rect = new Rectangle(0, 0, width, height);
            BitmapData data = target.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = data.Stride;
                byte[] buffer = new byte[Math.Abs(stride) * height];

                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        byte v = bits[x, y] == 1 ? (byte)255 : (byte)0;
                        int offset = rowOffset + (x * 4);
                        buffer[offset] = v;       // B
                        buffer[offset + 1] = v;   // G
                        buffer[offset + 2] = v;   // R
                        buffer[offset + 3] = 255; // A
                    }
                }

                Marshal.Copy(buffer, 0, data.Scan0, buffer.Length);
            }
            finally
            {
                target.UnlockBits(data);
            }
        }

        /// <summary>
        /// Čita Bitmap preko LockBits i popunjava int[,] matricu (1 = potpuno belo, -1 = ostalo).
        /// </summary>
        public static void ReadBitmapToIntGrid(Bitmap source, int[,] target, int width, int height)
        {
            var rect = new Rectangle(0, 0, width, height);
            BitmapData data = source.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = data.Stride;
                byte[] buffer = new byte[Math.Abs(stride) * height];
                Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                for (int y = 0; y < height; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < width; x++)
                    {
                        int offset = rowOffset + (x * 4);
                        byte b = buffer[offset];
                        byte g = buffer[offset + 1];
                        byte r = buffer[offset + 2];
                        target[x, y] = (r == 255 && g == 255 && b == 255) ? 1 : -1;
                    }
                }
            }
            finally
            {
                source.UnlockBits(data);
            }
        }
    }
}
