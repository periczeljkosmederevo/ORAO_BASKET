/******************************************************************************
 * Class name    : BASIC LINE DENUMERATOR                                     *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 17:10                                                      *
 *                                                                            *
 * Class Description : Denumeriše numerisani ORAO BASIC kod u                 *
 *                     nenumerisani osnovni dokument (:L1:, :L2:, ...).       *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  27.12.2026  , Perić Željko                                *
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
 * 29.12.2026 - Faza 2 optimizacije *
 *   (Perić Željko with Gemini AI): *
 *   Usklađen namespace na          *
 *   ORAO_BASKET.CORE.BASIC.        *
 ************************************
 * 27.12.2026 - Dodato zaglavlje i  *
 *   revizija komentara na srpskoj  *
 *   latinici (bez izmene koda)     *
 ************************************/

using System.Text;
using System.Text.RegularExpressions;

namespace ORAO_BASKET.CORE.BASIC
{
    public sealed class DenumerateResult
    {
        public string[] Lines { get; init; } = Array.Empty<string>();
        public Dictionary<int, string> LabelMap { get; init; } = new Dictionary<int, string>();
        public List<int> MissingTargets { get; init; } = new List<int>();
        public List<int> DynamicJumps { get; init; } = new List<int>();
    }

    /// <summary>
    /// Čista denumeracija numerisanog BASIC koda u nenumerisani "Osnovni dokument" format (:L1:, :L2:, ...).
    /// Sav ostali kod ostaje nepromenjen (komande, stringovi i REM komentari se ne diraju).
    /// Kompatibilno sa BASIC_LINE_NUMERATOR.Numeriši_Osnovni_Dokument().
    /// </summary>
    public class BASIC_LINE_DENUMERATOR
    {
        // Vodeći broj linije: npr. "10 PRINT A" ili "10PRINT A"
        private static readonly Regex LeadingLineNumberRegex = new Regex(
            @"^\s*(\d+)[ \t]*(.*)$",
            RegexOptions.Compiled);

        // Podržane naredbe skoka (radi i bez razmaka, npr. 10IFX=1THEN200)
        // Obrađuje se samo deo linije VAN stringova ("...") i PRE komentara (REM).
        private static readonly Regex JumpClauseRegex = new Regex(
            @"(?<kw>\b(?:GOTO|GOSUB|THEN|RESTORE)\b|\bON\b(?<onexpr>[^:]*?)\b(?<onkw>GOTO|GOSUB)\b)(?<tail>\s*\d+(?:\s*,\s*\d+)*)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // Detekcija "GO TO" sa razmakom (retko kod nekih 8-bitnih BASIC dijalekata)
        private static readonly Regex DynamicJumpRegex = new Regex(
            @"\b(?:GOTO|GOSUB)\b\s*(?!\d)(?![:;\r\n]|$)([A-Za-z(])",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public string[] Denumeriši_Finalni_Dokument(string[] numberedBasic, bool useSequentialLabels = true)
        {
            return Denumeriši(numberedBasic, useSequentialLabels).Lines;
        }

        public DenumerateResult Denumeriši(string[] numberedBasic, bool useSequentialLabels = true)
        {
            if (numberedBasic == null || numberedBasic.Length == 0)
                return new DenumerateResult();

            var parsed = new List<(int? LineNumber, string Body)>(numberedBasic.Length);
            var existingLines = new HashSet<int>();

            // 1. Razdvajanje broja linije od ostatka reda
            foreach (string raw in numberedBasic)
            {
                string line = raw ?? string.Empty;
                var m = LeadingLineNumberRegex.Match(line);
                if (m.Success && int.TryParse(m.Groups[1].Value, out int lineNum))
                {
                    existingLines.Add(lineNum);
                    parsed.Add((lineNum, m.Groups[2].Value));
                }
                else
                {
                    // Prazan red ili red bez broja linije — ostavlja se kakav jeste
                    parsed.Add((null, line.TrimStart()));
                }
            }

            // 2. Prvi prolaz: pronalaženje svih numeričkih meta skokova (van stringova i REM-a)
            var referencedTargets = new HashSet<int>();
            var missingTargets = new HashSet<int>();
            var dynamicJumps = new List<int>();

            for (int i = 0; i < parsed.Count; i++)
            {
                var (lineNum, body) = parsed[i];
                if (string.IsNullOrWhiteSpace(body))
                    continue;

                string codePart = ExtractCodeBeforeRem(body);
                string masked = MaskStrings(codePart);

                foreach (Match jm in JumpClauseRegex.Matches(masked))
                {
                    string tail = jm.Groups["tail"].Value;
                    foreach (Match nm in Regex.Matches(tail, @"\d+"))
                    {
                        if (int.TryParse(nm.Value, out int target))
                        {
                            referencedTargets.Add(target);
                            if (!existingLines.Contains(target))
                                missingTargets.Add(target);
                        }
                    }
                }

                // Zabeleži dinamičke skokove (npr. GOTO X) radi informisanja korisnika — kod se ne menja
                if (lineNum.HasValue && DynamicJumpRegex.IsMatch(masked))
                {
                    // Ignoriši ako je već uhvaćeno kao :labela:
                    if (!masked.Contains(":L", StringComparison.OrdinalIgnoreCase))
                        dynamicJumps.Add(lineNum.Value);
                }
            }

            // 3. Formiranje mape stariBroj -> ":Lx:" samo za linije na koje se stvarno skače
            var labelMap = new Dictionary<int, string>();
            int seq = 1;
            foreach (var (lineNum, _) in parsed)
            {
                if (lineNum.HasValue && referencedTargets.Contains(lineNum.Value) && !labelMap.ContainsKey(lineNum.Value))
                {
                    labelMap[lineNum.Value] = useSequentialLabels
                        ? $":L{seq++}:"
                        : $":L{lineNum.Value}:";
                }
            }

            // 4. Drugi prolaz: zamena meta skokova labelama (bez diranja ostatka koda, stringova i REM-a)
            var output = new string[parsed.Count];
            for (int i = 0; i < parsed.Count; i++)
            {
                var (lineNum, body) = parsed[i];
                string rewritten = RewriteJumpTargets(body, labelMap);

                if (lineNum.HasValue && labelMap.TryGetValue(lineNum.Value, out string? label))
                {
                    output[i] = string.IsNullOrEmpty(rewritten)
                        ? label
                        : $"{label} {rewritten}";
                }
                else
                {
                    output[i] = rewritten;
                }
            }

            var missingSorted = new List<int>(missingTargets);
            missingSorted.Sort();

            return new DenumerateResult
            {
                Lines = output,
                LabelMap = labelMap,
                MissingTargets = missingSorted,
                DynamicJumps = dynamicJumps
            };
        }

        private static string RewriteJumpTargets(string body, Dictionary<int, string> labelMap)
        {
            if (string.IsNullOrEmpty(body) || labelMap.Count == 0)
                return body;

            // Razdvoji deo pre REM od samog REM komentara (koji se nikad ne menja)
            int remIndex = FindRemStartIndex(body);
            string codePart = remIndex >= 0 ? body.Substring(0, remIndex) : body;
            string remPart = remIndex >= 0 ? body.Substring(remIndex) : string.Empty;

            // Zamena samo u delovima VAN string literala ("...")
            var sb = new StringBuilder(codePart.Length + 16);
            int idx = 0;
            while (idx < codePart.Length)
            {
                int qStart = codePart.IndexOf('"', idx);
                if (qStart < 0)
                {
                    sb.Append(ReplaceJumpsInPlainCode(codePart.Substring(idx), labelMap));
                    break;
                }

                // Običan kod pre navodnika
                if (qStart > idx)
                    sb.Append(ReplaceJumpsInPlainCode(codePart.Substring(idx, qStart - idx), labelMap));

                // String literal — kopira se doslovno, neizmenjen
                int qEnd = codePart.IndexOf('"', qStart + 1);
                if (qEnd < 0)
                {
                    sb.Append(codePart.Substring(qStart));
                    break;
                }

                sb.Append(codePart.Substring(qStart, qEnd - qStart + 1));
                idx = qEnd + 1;
            }

            return sb.ToString() + remPart;
        }

        private static string ReplaceJumpsInPlainCode(string segment, Dictionary<int, string> labelMap)
        {
            return JumpClauseRegex.Replace(segment, match =>
            {
                string kw = match.Groups["kw"].Value;
                string tail = match.Groups["tail"].Value;

                string newTail = Regex.Replace(tail, @"\d+", numMatch =>
                {
                    if (int.TryParse(numMatch.Value, out int target) &&
                        labelMap.TryGetValue(target, out string? label))
                    {
                        return label;
                    }
                    return numMatch.Value;
                });

                return kw + newTail;
            });
        }

        private static string ExtractCodeBeforeRem(string body)
        {
            int remIndex = FindRemStartIndex(body);
            return remIndex >= 0 ? body.Substring(0, remIndex) : body;
        }

        /// <summary>
        /// Pronalazi indeks početka REM komentara van navodnika (npr. "10 PRINT A : REM GOTO 50").
        /// </summary>
        private static int FindRemStartIndex(string line)
        {
            bool inQuotes = false;
            for (int i = 0; i <= line.Length - 3; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }
                if (inQuotes)
                    continue;

                if ((line[i] == 'R' || line[i] == 'r') &&
                    (line[i + 1] == 'E' || line[i + 1] == 'e') &&
                    (line[i + 2] == 'M' || line[i + 2] == 'm'))
                {
                    bool leftBoundary = (i == 0) || !char.IsLetterOrDigit(line[i - 1]);
                    bool rightBoundary = (i + 3 == line.Length) || !char.IsLetterOrDigit(line[i + 3]);
                    if (leftBoundary && rightBoundary)
                        return i;
                }
            }
            return -1;
        }

        /// <summary>
        /// Zamenjuje sadržaj unutar "..." razmacima iste dužine radi bezbednog regex skeniranja.
        /// </summary>
        private static string MaskStrings(string line)
        {
            char[] chars = line.ToCharArray();
            bool inQuotes = false;
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }
                if (inQuotes)
                    chars[i] = ' ';
            }
            return new string(chars);
        }
    }
}