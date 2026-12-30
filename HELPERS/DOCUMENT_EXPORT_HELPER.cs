/******************************************************************************
 * Class name    : DOCUMENT_EXPORT_HELPER                                     *
 * Revizija      : 30.12.2026 - Validacija imena (samo slova i brojevi)       *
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

        private static readonly string[] KnownMultiExtensions =
        {
            ".disassembler.txt",
            ".assembler.tap",
            ".assembler.wav",
            ".assembler.txt",
            ".hexdump.txt",
            ".osnovni.txt",
            ".letter.txt",
            ".sprite.txt",
            ".basic.tap",
            ".basic.wav",
            ".basic.txt",
            ".font.txt",
            ".tap",
            ".wav",
            ".txt",
            ".dmp"
        };

        /// <summary>
        /// Izdvaja folder (sa završnom kosom crtom) i osnovni naziv fajla
        /// uklanjanjem poznate ORAO ekstenzije (ili poslednje ekstenzije).
        /// </summary>
        public static (string Folder, string BaseName) SplitFolderAndBaseName(string filePath)
        {
            string dir = Path.GetDirectoryName(filePath) ?? string.Empty;
            string folder = dir.Length > 0 ? dir + Path.DirectorySeparatorChar : string.Empty;
            string fileName = Path.GetFileName(filePath);

            foreach (string ext in KnownMultiExtensions)
            {
                if (fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase))
                {
                    return (folder, fileName.Substring(0, fileName.Length - ext.Length));
                }
            }

            return (folder, Path.GetFileNameWithoutExtension(fileName));
        }

        /// <summary>
        /// Prikazuje SaveFileDialog i zahteva da naziv dokumenta sadrži samo slova i brojeve
        /// (za TAP i WAV najviše 10 znakova). Vraća validiranu putanju ili null ako je otkazano.
        /// </summary>
        public static string? ShowValidatedSaveDialog(
            SaveFileDialog dialog,
            string outputSuffix,
            bool isTapeProgram = false,
            IWin32Window? owner = null,
            string? resetFileName = null)
        {
            string normalizedSuffix = string.IsNullOrEmpty(outputSuffix)
                ? string.Empty
                : (outputSuffix.StartsWith('.') ? outputSuffix : "." + outputSuffix);

            if (!string.IsNullOrEmpty(dialog.FileName))
            {
                (string initFolder, string initName) = SplitFolderAndBaseName(dialog.FileName);
                if (initFolder.Length > 0)
                    dialog.InitialDirectory = initFolder.TrimEnd(Path.DirectorySeparatorChar);
                dialog.FileName = initName;
            }

            while (true)
            {
                DialogResult result = owner != null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
                if (result != DialogResult.OK)
                {
                    if (resetFileName != null)
                        dialog.FileName = resetFileName;
                    return null;
                }

                (string folder, string rawName) = SplitFolderAndBaseName(dialog.FileName);

                bool valid = isTapeProgram
                    ? FILE_NAME_HELPER.TryPrepareTapNames(rawName, out _, out string safeFileName)
                    : FILE_NAME_HELPER.TryPrepareDocumentName(rawName, out safeFileName);

                if (valid)
                {
                    if (resetFileName != null)
                        dialog.FileName = resetFileName;
                    return folder + safeFileName + normalizedSuffix;
                }

                string msg = isTapeProgram
                    ? "Naziv TAP/WAV dokumenta (programa) sme da sadrži samo slova i brojeve, najviše 10 znakova, i ne sme biti rezervisano Windows ime (npr. CON, PRN, AUX, NUL)."
                    : "Naziv dokumenta sme da sadrži samo slova i brojeve (bez razmaka i drugih znakova) i ne sme biti rezervisano Windows ime (npr. CON, PRN, AUX, NUL).";

                MessageBox.Show(
                    owner,
                    msg,
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                // Vrati samo ime fajla u polje dijaloga (bez pune putanje)
                if (folder.Length > 0)
                    dialog.InitialDirectory = folder.TrimEnd(Path.DirectorySeparatorChar);
                dialog.FileName = rawName;
            }
        }

        /// <summary>
        /// Prikazuje SaveFileDialog za TAP fajl, validira naziv programa (samo slova i brojevi,
        /// maks. 10 znakova) preko FILE_NAME_HELPER i snima generisani TAP sadržaj.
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
                "PROGRAM",
                defaultExt,
                filter,
                title);

            string? outputPath = ShowValidatedSaveDialog(
                tapDialog,
                outputSuffix,
                isTapeProgram: true,
                owner: null,
                resetFileName: "PROGRAM");

            if (outputPath == null)
                return true;

            (_, string safeName) = SplitFolderAndBaseName(outputPath);
            string yusciiProgramName = safeName.PadRight(FILE_NAME_HELPER.MaxTapeNameLength, ' ');

            beforeCreate?.Invoke();
            string tapContent = buildTapContent(yusciiProgramName);
            File.WriteAllText(outputPath, tapContent, YusciiEncoding);
            return true;
        }
    }
}
