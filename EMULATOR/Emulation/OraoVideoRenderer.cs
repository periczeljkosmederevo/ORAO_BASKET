/******************************************************************************
 * Class name    : OraoVideoRenderer                                          *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Brzi render 256x256 monohromatskog video RAM-a ($6000-$7FFF)               *
 * u 32bpp ARGB Bitmap pomoću nesigurnog (unsafe) pristupa pikselima.         *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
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

/****************************************
 * List Of Revisions                    *
 ****************************************
 * Author : Perić Željko with Gemini AI *
 * Date   : 27.12.2026                  *
 * Dodato zaglavlje i izvršena revizija *
 * komentara na srpskoj latinici.       *
 ****************************************/

using System.Drawing.Imaging;

namespace ORAO_BASKET.EMULATOR.Emulation;

public static class OraoVideoRenderer
{
    public const int Width = 256;
    public const int Height = 256;

    public static void Render(ReadOnlySpan<byte> videoRam, Bitmap target, Color foreground, Color background)
    {
        var rect = new Rectangle(0, 0, Width, Height);
        BitmapData data = target.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

        unsafe
        {
            uint* pixels = (uint*)data.Scan0;
            uint fg = (uint)foreground.ToArgb();
            uint bg = (uint)background.ToArgb();

            for (int offset = 0; offset < OraoMachine.VideoRamLength; offset++)
            {
                byte b = videoRam[offset];
                int pixelIndex = offset * 8;
                int y = pixelIndex / Width;
                int xBase = pixelIndex % Width;

                for (int bit = 0; bit < 8; bit++)
                {
                    bool set = ((b >> bit) & 1) != 0;
                    pixels[y * Width + xBase + bit] = set ? fg : bg;
                }
            }
        }

        target.UnlockBits(data);
    }
}