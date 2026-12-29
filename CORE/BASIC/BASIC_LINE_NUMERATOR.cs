/******************************************************************************
 * Class name    : Program                                                    *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 26.7.2018                                                  *
 * Time created  : 20:09                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Numeriše linije osnovnog ORAO BASIC dokumenta i        *
 *                     zamenjuje labele brojevima linija.                     *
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
 * Copyright  26.7.2018  , Perić Željko                                 *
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
 * 29.12.2026 - Korak 1 (duplikati) *
 *   (Perić Željko with Gemini AI): *
 *   - Dodat BasicNumberingResult,  *
 *     BasicNumberingErrorKind i    *
 *     Numeriši_Sa_Proverom(...)    *
 *   - Objedinjena logika iz        *
 *     MainForm.cs i                *
 *     MainForm.Basic.cs (provera   *
 *     duplih/neiskorišćenih labela,*
 *     praznih linija i max 63999)  *
 ************************************
 * 29.12.2026 - Faza 2 optimizacije *
 *   (Perić Željko with Gemini AI): *
 *   - Uklonjen MessageBox.Show iz  *
 *     CORE/BASIC (opciono callback *
 *     upozorenje onDuplicateLabel) *
 *   - IndexOf/Substring umesto     *
 *     Remove(0, 1) po karakteru    *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

using ORAO_BASKET.HELPERS;

namespace ORAO_BASKET.CORE.BASIC
{
    /// <summary>
    /// Vrsta greške prilikom numeracije osnovnog ORAO BASIC dokumenta.
    /// </summary>
    public enum BasicNumberingErrorKind
    {
        None = 0,
        DuplicateLabel = 1,
        LineNumberOverflow = 2
    }

    /// <summary>
    /// Rezultat numeracije linija osnovnog ORAO BASIC dokumenta.
    /// </summary>
    public sealed class BasicNumberingResult
    {
        public bool Success { get; init; }
        public string[] Lines { get; init; } = Array.Empty<string>();
        public BasicNumberingErrorKind ErrorKind { get; init; } = BasicNumberingErrorKind.None;
        public string? ErrorTitle { get; init; }
        public string? ErrorMessage { get; init; }
        public List<string> UnusedLabels { get; init; } = new();
    }

    /// <summary>
    /// Numeriše linije osnovnog ORAO BASIC dokumenta i zamenjuje labele brojevima linija.
    /// </summary>
    public class BASIC_LINE_NUMERATOR
    {
        /// <summary>
        /// Numeriše linije uz punu validaciju (prazne linije, duple labele, granica 63999,
        /// neiskorišćene labele) bez direktnog pozivanja UI dijaloga.
        /// </summary>
        public BasicNumberingResult Numeriši_Sa_Proverom(
            string[] basicLines,
            int start,
            int step,
            bool stripEmptyLines = false,
            bool checkDuplicateLabels = true,
            int maxLineNumber = 63999)
        {
            if (basicLines == null || basicLines.Length == 0)
            {
                return new BasicNumberingResult
                {
                    Success = true,
                    Lines = Array.Empty<string>()
                };
            }

            var kopijaLista = new List<string>(basicLines.Length);
            for (int i = 0; i < basicLines.Length; i++)
            {
                string linija = (basicLines[i] ?? string.Empty).Trim();
                if (!stripEmptyLines || linija.Length > 0)
                {
                    kopijaLista.Add(linija);
                }
            }

            string[] kopija = kopijaLista.ToArray();
            int l = kopija.Length;

            // Pronađi i ukloni labele sa početka reda bez char-by-char Remove(0, 1)
            var labelNames = new List<string>();
            var labelNumbers = new List<string>();
            var labelUsed = new List<bool>();

            for (int i = 0; i < l; i++)
            {
                string line = kopija[i];
                if (line.StartsWith(':') && line.Length > 1 && !line.StartsWith("::"))
                {
                    int closingColon = line.IndexOf(':', 1);
                    if (closingColon > 1)
                    {
                        labelNames.Add(line.Substring(0, closingColon + 1));
                        labelNumbers.Add((start + (i * step)).ToString());
                        labelUsed.Add(false);
                        kopija[i] = line.Substring(closingColon + 1).TrimStart();
                    }
                }
            }

            int r = labelNames.Count;

            // Proveri duplikate labela
            if (checkDuplicateLabels)
            {
                for (int i = 0; i < r - 1; i++)
                {
                    for (int j = i + 1; j < r; j++)
                    {
                        if (labelNames[i] == labelNames[j])
                        {
                            return new BasicNumberingResult
                            {
                                Success = false,
                                Lines = basicLines,
                                ErrorKind = BasicNumberingErrorKind.DuplicateLabel,
                                ErrorTitle = LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                ErrorMessage = LOCALIZATION_HELPER.GetString("mf.msg.bas_dup_label", labelNames[i])
                            };
                        }
                    }
                }
            }

            // Numeriši linije i proveri gornju granicu (podrazumevano 63999)
            for (int i = 0; i < l; i++)
            {
                if (kopija[i].Length > 0)
                {
                    int bl = start + (i * step);
                    if (bl > maxLineNumber)
                    {
                        return new BasicNumberingResult
                        {
                            Success = false,
                            Lines = basicLines,
                            ErrorKind = BasicNumberingErrorKind.LineNumberOverflow,
                            ErrorTitle = LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            ErrorMessage = LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999")
                        };
                    }

                    kopija[i] = $"{bl} {kopija[i]}";
                }
            }

            // Zameni labele u GOSUB, GOTO i THEN naredbama
            for (int i = 0; i < l; i++)
            {
                if (kopija[i].Contains("GOSUB") ||
                    kopija[i].Contains("GOTO") ||
                    kopija[i].Contains("THEN"))
                {
                    for (int j = 0; j < r; j++)
                    {
                        if (kopija[i].Contains(labelNames[j]))
                        {
                            kopija[i] = kopija[i].Replace(labelNames[j], labelNumbers[j]);
                            labelUsed[j] = true;
                        }
                    }
                }
            }

            // Sakupi eventualne neiskorišćene labele
            var unusedLabels = new List<string>();
            for (int j = 0; j < r; j++)
            {
                if (!labelUsed[j])
                {
                    unusedLabels.Add(labelNames[j]);
                }
            }

            return new BasicNumberingResult
            {
                Success = true,
                Lines = kopija,
                UnusedLabels = unusedLabels
            };
        }

        /// <summary>
        /// Postojeći potpis zadržan zbog kompatibilnosti (npr. BASIC_LINE_DENUMERATOR).
        /// </summary>
        public string[] Numeriši_Osnovni_Dokument(
            string[] BASIC,
            int start,
            int step,
            Action<string, string>? onDuplicateLabel = null)
        {
            BasicNumberingResult result = Numeriši_Sa_Proverom(
                BASIC,
                start,
                step,
                stripEmptyLines: false,
                checkDuplicateLabels: true,
                maxLineNumber: int.MaxValue);

            if (!result.Success && result.ErrorKind == BasicNumberingErrorKind.DuplicateLabel)
            {
                string dupTitle = LOCALIZATION_HELPER.GetString("num.err.dup_label_title");
                onDuplicateLabel?.Invoke(dupTitle, result.ErrorMessage ?? string.Empty);
                return BASIC;
            }

            return result.Lines;
        }
    }
}
