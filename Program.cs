/******************************************************************************
 * Program name  : ORAO BASKET                                                *
 * Program ver.  : 2.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 1.7.2018                                                   *
 * Time created  : 9:02                                                       *
 *                                                                            *
 *                                                                            *
 * Program Description :  Programming tools for eight bit computer ORAO.      *
 * 						  https://hr.wikipedia.org/wiki/Orao_(ra%C4%8Dunalo)  *
 *                                                                            *
 *                        ORAO MOS_6502 Assembler Text Processor.             *
 *                        ORAO BASIC Line Numerator And Text Processor.       *
 *                        ORAO BASIC v.103 Syntax Check.                      *
 *                        BASIC AND ASSEMBLER TAP Exporter.                   *
 *                        IMAGE IMPORTER.                                     *
 * 						  SPRITE DESIGNER                                     *
 *                        FONT DESIGNER                                       *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
* Program Licence :                                                    *
*                                                                      *
* Copyright  1.7.2018  , Perić Željko                                  *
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
/******************************************************
 * List Of Revisions                                  *
 ******************************************************
 * Major version 1.0 revision                         *
 * Author : Perić Željko                              *
 * Date   : 11.12.2026                                *     
 * Updated to .NET 10                                 *
 * Implemented OraoEmulatorControl                    *
 * for ORAO emulator integration.                     *
 * New version 2.0                                    *
 * Revizija komentara na srpsku latinicu.             *
 * Author : Perić Željko with Gemini AI               *
 * Date   : 27.12.2026                                *
 * Svi komentari revidirani na srpsku latinicu.       *
 ******************************************************/

using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET
{
    /// <summary>
    /// Klasa sa ulaznom tačkom programa.
    /// </summary>
    internal sealed class Program
    {
        /// <summary>
        /// Ulazna tačka programa.
        /// </summary>
        [STAThread]
        private static void Main(string[] args)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LOCALIZATION_HELPER.Initialize(LOCALIZATION_HELPER.ResolveInitialLanguage());
            Application.Run(new MainForm());
        }

    }
}