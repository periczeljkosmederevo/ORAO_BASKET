/******************************************************************************
 * Class name    : DOCUMENT_EXPORT_HELPER                                     *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C# (.NET 10)                                               *
 * Date created  : 29.12.2026                                                 *
 *                                                                            *
 * Class Description : Centralizovana pomoćna klasa za podešavanje dijaloga   *
 *                     za snimanje dokumenata (BASIC, OSNOVNI, HEXDUMP,       *
 *                     ASSEMBLER, DISASSEMBLER, TAP), razdvajanje putanje i   *
 *                     snimanje TAP fajlova sa validacijom imena programa.    *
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

using System.Text;

namespace ORAO_BASKET.HELPERS
{
    /// <summary>
    /// Zajednički helper za konfiguraciju SaveFileDialog-a, obradu putanje
    /// i snimanje izvoznih/TAP dokumenata na disk u Windows-1251/YUSCII kodiranju.
    /// </summary>
    public static class DOCUMENT_EXPORT_HELPER
    {
        public static Encoding YusciiEncoding => Encoding.GetEncoding("windows-1251");

        /// <summary>
        /// Podešava SaveFileDialog za zadati podfolder u trenutnom radnom direktorijumu.
        /// </summary>
        public static void ConfigureSaveDialog(
            SaveFileDialog dialog,
            string subfolder,
            string defaultFileName,
            string defaultExt,
            string filter,
            string title)
        {
            dialog.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), subfolder);
            dialog.FileName = defaultFileName;
            dialog.DefaultExt = defaultExt;
            dialog.Filter = filter;
            dialog.Title = title;
            dialog.SupportMultiDottedExtensions = true;
            dialog.RestoreDirectory = true;
        }

        /// <summary>
        /// Izdvaja folder (sa završnom kosom crtom) i osnovni naziv fajla (pre prve tačke).
        /// </summary>
        public static (string Folder, string BaseName) SplitFolderAndBaseName(string filePath)
        {
            string dir = Path.GetDirectoryName(filePath) ?? string.Empty;
            string folder = dir.Length > 0 ? dir + Path.DirectorySeparatorChar : string.Empty;
            string fileName = Path.GetFileName(filePath);
            int dotIndex = fileName.IndexOf('.');
            string baseName = dotIndex >= 0 ? fileName.Substring(0, dotIndex) : fileName;
            return (folder, baseName);
        }

        /// <summary>
        /// Prikazuje SaveFileDialog za TAP fajl, normalizuje naziv programa (maks. 10 znakova)
        /// preko FILE_NAME_HELPER i snima generisani TAP sadržaj.
        /// </summary>
        public static bool SaveTapWithDialog(
            SaveFileDialog tapDialog,
            string defaultExt,
            string filter,
            string title,
            string outputSuffix,
            Action? beforeCreate,
            Func<string, string> buildTapContent)
        {
            ConfigureSaveDialog(
                tapDialog,
                "ORAO TAP",
                "Select TAP document",
                defaultExt,
                filter,
                title);

            while (true)
            {
                if (tapDialog.ShowDialog() != DialogResult.OK)
                {
                    tapDialog.FileName = "Select TAP document";
                    return true;
                }

                (string folder, string rawName) = SplitFolderAndBaseName(tapDialog.FileName);

                if (FILE_NAME_HELPER.TryPrepareTapNames(rawName, out string yusciiProgramName, out string safeFileName))
                {
                    beforeCreate?.Invoke();
                    string tapContent = buildTapContent(yusciiProgramName);
                    string outputPath = folder + safeFileName + outputSuffix;
                    File.WriteAllText(outputPath, tapContent, YusciiEncoding);
                    tapDialog.FileName = "Select TAP document";
                    return true;
                }

                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.tap_name_max10"),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
