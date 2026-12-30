using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using ORAO_BASKET.HELPERS;

namespace ORAO_BASKET.CORE.ASSEMBLER;

//
// Podaci o jednoj korisnickoj labeli dobijeni iz live analize asemblerskog koda.
//
public sealed class AssemblerLabelInfo
{
    public required string Name { get; init; }
    public string Address { get; set; } = string.Empty;
    public int LineIndex { get; init; }
    public int EndLineIndex { get; set; } = -1;
    public bool IsDataBlock { get; set; }
    public bool IsStartAddress { get; set; }
    public int RefCount { get; set; }
    public int DataByteCount { get; set; }
}

//
// Podaci o jednoj liniji asemblerskog koda (adresa, velicina, mnemonik).
//
public sealed class AssemblerLineInfo
{
    public required int LineIndex { get; init; }
    public string Address { get; set; } = string.Empty;
    public int ByteCount { get; set; }
    public string Mnemonic { get; set; } = string.Empty;
    public string Operand { get; set; } = string.Empty;
    public bool IsInsideData { get; set; }
}

//
// Nepromenljiv rezultat brze live sintaksne i semanticke analize.
// Koristi se i za isticanje gresaka/upozorenja i za bogate hover tooltip-ove.
//
public sealed class AssemblerAnalysisSnapshot
{
    public static readonly AssemblerAnalysisSnapshot Empty = new(
        new Dictionary<int, string>(),
        new Dictionary<int, string>(),
        new Dictionary<string, AssemblerLabelInfo>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<int, AssemblerLineInfo>(),
        HasCode: false);

    public Dictionary<int, string> Errors { get; }
    public Dictionary<int, string> Warnings { get; }
    public Dictionary<string, AssemblerLabelInfo> Labels { get; }
    public Dictionary<int, AssemblerLineInfo> Lines { get; }
    public bool HasCode { get; }

    public int ErrorCount => Errors.Count;
    public int WarningCount => Warnings.Count;

    public AssemblerAnalysisSnapshot(
        Dictionary<int, string> errors,
        Dictionary<int, string> warnings,
        Dictionary<string, AssemblerLabelInfo> labels,
        Dictionary<int, AssemblerLineInfo> lines,
        bool HasCode)
    {
        Errors = errors;
        Warnings = warnings;
        Labels = labels;
        Lines = lines;
        this.HasCode = HasCode;
    }
}

//
// Centralni, thread-safe analizator za MOS 6502 asembler u ORAO BASKET-u.
// Jedan izvor istine za live proveru u editoru i za zajednicka pravila
// (ukljucujuci :END DATA...: izuzetak i poznate ORAO ROM rutine kao sto je $E762).
// Optimizovan kesiranjem parsiranih linija za 5000+ linija bez blokade UI-ja.
//
public static class ASSEMBLER_LIVE_ANALYZER
{
    private const int MaxSyntaxCacheEntries = 25000;

    // Kes sintaksnog parsiranja po normalizovanom tekstu linije (bez ponovnog parsiranja neizmenjenih linija)
    private static readonly ConcurrentDictionary<string, MainForm.Disassembly> _syntaxCache =
        new(StringComparer.Ordinal);

    // Poznata ORAO ROM i sistemska/I/O mesta (4 hex cifre bez znaka '$')
    // Adrese iz ovog skupa NE smeju izazivati lazno upozorenje mf.msg.op_addr_missing.
    public static readonly HashSet<string> OraoRomAddresses = new(StringComparer.OrdinalIgnoreCase)
    {
        "0218", "0219", "0280",
        "0400", "5FFF", "6000", "7FFF", "8800",
        "E000", "E39D", "E4F4", "E500", "E5B0", "E63B",
        "E71C", "E762", "E79F", "E803", "ED80", "EE65",
        "F3E4", "F5F4", "FE69", "FEBB", "FF06", "FF89",
        "FFA7", "FFF1"
    };

    // Proverava da li je zadata adresa ($HHLL ili HHLL) poznata ORAO ROM / sistemska adresa.
    public static bool IsKnownRomAddress(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return false;

        string clean = address.Trim();
        if (clean.StartsWith('$'))
            clean = clean[1..];

        return OraoRomAddresses.Contains(clean);
    }

    // Brise kes (npr. ako se promeni konfiguracija ili jezik).
    public static void ClearCache()
    {
        _syntaxCache.Clear();
    }

    // Izvrsava kompletnu sintaksnu i semanticku proveru (svih 17 pravila).
    public static AssemblerAnalysisSnapshot Analyze(
        string sourceText,
        bool useYuscii,
        bool ignoreWarnings = false,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(sourceText))
            return AssemblerAnalysisSnapshot.Empty;

        string[] rawLines = sourceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        int lineCount = rawLines.Length;

        if (lineCount == 0)
            return AssemblerAnalysisSnapshot.Empty;

        if (_syntaxCache.Count > MaxSyntaxCacheEntries)
            _syntaxCache.Clear();

        var errors = new Dictionary<int, string>();
        var warnings = new Dictionary<int, string>();
        var labels = new Dictionary<string, AssemblerLabelInfo>(StringComparer.OrdinalIgnoreCase);
        var lineInfos = new Dictionary<int, AssemblerLineInfo>(lineCount);

        var parser = new DISASSEMBLER();
        var dasm = new MainForm.Disassembly[lineCount];

        // 1. Sintaksna provera svake linije (uz kesiranje neizmenjenih linija)
        for (int i = 0; i < lineCount; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                return AssemblerAnalysisSnapshot.Empty;

            string line = rawLines[i];
            if (useYuscii && line.Length > 0)
                line = YUSCII_HELPER.ConvertToYusciiInStrings(line);

            MainForm.Disassembly parsed;
            if (string.IsNullOrWhiteSpace(line))
            {
                parsed = default;
                parsed.Label = string.Empty;
                parsed.Mnemonic = string.Empty;
                parsed.Operand = string.Empty;
                parsed.Operand_ADDRESS = string.Empty;
                parsed.Operand_ADDRESS_Value = string.Empty;
                parsed.Operand_ADDRESS_Value_Format = string.Empty;
                parsed.Number_Of_Bytes = string.Empty;
                parsed.Syntax_Ok = " Syntax OK";
            }
            else if (!_syntaxCache.TryGetValue(line, out parsed))
            {
                parsed = parser.Code_Syntax(line);
                parsed.Label ??= string.Empty;
                parsed.Mnemonic ??= string.Empty;
                parsed.Operand ??= string.Empty;
                parsed.Operand_ADDRESS ??= string.Empty;
                parsed.Operand_ADDRESS_Value ??= string.Empty;
                parsed.Operand_ADDRESS_Value_Format ??= string.Empty;
                parsed.Number_Of_Bytes ??= string.Empty;
                parsed.Syntax_Ok ??= " Syntax OK";
                _syntaxCache[line] = parsed;
            }

            dasm[i] = parsed;

            if (!string.IsNullOrWhiteSpace(line) && parsed.Syntax_Ok != " Syntax OK")
            {
                AddDiagnostic(errors, i, parsed.Syntax_Ok.Trim());
            }
        }

        if (cancellationToken.IsCancellationRequested)
            return AssemblerAnalysisSnapshot.Empty;

        // 2. Provera da li uopste postoji bar jedan bajt asemblerskog koda
        bool hasCode = false;
        for (int i = 0; i < lineCount; i++)
        {
            if (dasm[i].Number_Of_Bytes != string.Empty)
            {
                hasCode = true;
                break;
            }
        }

        if (!hasCode)
        {
            AddDiagnostic(warnings, 0, FirstLineOnly(LOCALIZATION_HELPER.GetString("mf.msg.no_asm_code")));
            return new AssemblerAnalysisSnapshot(errors, warnings, labels, lineInfos, HasCode: false);
        }

        // 3. Skupljanje definisanih i koriscenih labela (O(n))
        var definedLabels = new HashSet<string>(StringComparer.Ordinal);
        var usedLabels = new HashSet<string>(StringComparer.Ordinal);
        var labelCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var startAddrCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var labelFirstLine = new Dictionary<string, int>(StringComparer.Ordinal);

        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Label != string.Empty)
            {
                if (d.Label == ":START ADDRESS:")
                {
                    if (d.Operand_ADDRESS_Value != string.Empty)
                    {
                        startAddrCounts[d.Operand_ADDRESS_Value] =
                            startAddrCounts.GetValueOrDefault(d.Operand_ADDRESS_Value) + 1;
                    }
                }
                else
                {
                    definedLabels.Add(d.Label);
                    labelCounts[d.Label] = labelCounts.GetValueOrDefault(d.Label) + 1;
                    labelFirstLine.TryAdd(d.Label, i);

                    if (!labels.ContainsKey(d.Label))
                    {
                        labels[d.Label] = new AssemblerLabelInfo
                        {
                            Name = d.Label,
                            LineIndex = i,
                            IsDataBlock = d.Label.StartsWith(":DATA", StringComparison.Ordinal)
                        };
                    }
                }
            }

            if (d.Operand_ADDRESS != string.Empty && d.Operand_ADDRESS.StartsWith(':'))
            {
                usedLabels.Add(d.Operand_ADDRESS_Value);
                if (labels.TryGetValue(d.Operand_ADDRESS_Value, out var refInfo))
                    refInfo.RefCount++;
            }
        }

        // Osvezi refCount za forward reference (labela koriscena pre definicije)
        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Operand_ADDRESS != string.Empty &&
                d.Operand_ADDRESS.StartsWith(':') &&
                labels.TryGetValue(d.Operand_ADDRESS_Value, out var info))
            {
                // Racunaj tacno jednom u sledecoj petlji dole
                info.RefCount = 0;
            }
        }
        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Operand_ADDRESS != string.Empty &&
                d.Operand_ADDRESS.StartsWith(':') &&
                labels.TryGetValue(d.Operand_ADDRESS_Value, out var info))
            {
                info.RefCount++;
            }
        }

        // 4. Nedostajuce labele
        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Operand_ADDRESS != string.Empty &&
                d.Operand_ADDRESS.StartsWith(':') &&
                !definedLabels.Contains(d.Operand_ADDRESS_Value))
            {
                AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.missing_label", d.Operand_ADDRESS_Value));
            }
        }

        // 5. Neiskoriscene labele (uz izuzetak za :END DATA...: kad postoji :DATA...:)
        if (!ignoreWarnings)
        {
            for (int i = 0; i < lineCount; i++)
            {
                var d = dasm[i];
                if (d.Label == string.Empty ||
                    d.Label == ":START ADDRESS:" ||
                    d.Label == ":START:" ||
                    d.Label == ":END:")
                {
                    continue;
                }

                bool labelOk;
                if (d.Label.StartsWith(":END DATA", StringComparison.Ordinal) &&
                    d.Label.Length > 5 &&
                    definedLabels.Contains(d.Label.Remove(1, 4)))
                {
                    labelOk = true;
                }
                else
                {
                    labelOk = usedLabels.Contains(d.Label);
                }

                if (!labelOk)
                {
                    AddDiagnostic(warnings, i, StripConfirmPrompt(LOCALIZATION_HELPER.GetString("mf.msg.unused_label", d.Label)));
                }
            }
        }

        // 6. Duple :START ADDRESS: vrednosti i duple labele
        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Label == ":START ADDRESS:" &&
                d.Operand_ADDRESS_Value != string.Empty &&
                startAddrCounts.TryGetValue(d.Operand_ADDRESS_Value, out int sc) &&
                sc > 1)
            {
                AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.same_start_addr", d.Label, d.Operand_ADDRESS_Value, sc));
            }
            else if (d.Label != string.Empty &&
                     d.Label != ":START ADDRESS:" &&
                     labelCounts.TryGetValue(d.Label, out int lc) &&
                     lc > 1)
            {
                AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.dup_label", d.Label, lc));
            }
        }

        // 7. Parovi :DATA...: / :END DATA...:, opseg podataka i prazni DATA blokovi
        bool insideData = false;
        string currentDataLabel = string.Empty;
        int currentDataStartLine = -1;
        int currentDataBytes = 0;

        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Label.StartsWith(":DATA", StringComparison.Ordinal))
            {
                string expectedEnd = d.Label.Insert(1, "END ");
                if (!definedLabels.Contains(expectedEnd))
                {
                    AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.missing_end_data", d.Label, d.Label.Remove(0, 1)));
                }

                insideData = true;
                currentDataLabel = d.Label;
                currentDataStartLine = i;
                currentDataBytes = 0;
            }
            else if (d.Label.StartsWith(":END DATA", StringComparison.Ordinal))
            {
                string expectedData = d.Label.Length > 5 ? d.Label.Remove(1, 4) : string.Empty;
                if (!definedLabels.Contains(expectedData))
                {
                    AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.missing_data_label", d.Label, expectedData));
                }

                if (insideData && currentDataBytes == 0)
                {
                    AddDiagnostic(errors, currentDataStartLine >= 0 ? currentDataStartLine : i,
                        LOCALIZATION_HELPER.GetString("mf.msg.empty_data_block"));
                }

                if (insideData && labels.TryGetValue(currentDataLabel, out var dInfo))
                {
                    dInfo.EndLineIndex = i;
                    dInfo.DataByteCount = currentDataBytes;
                }

                insideData = false;
                currentDataLabel = string.Empty;
                currentDataStartLine = -1;
                currentDataBytes = 0;
            }
            else if (insideData)
            {
                if (d.Mnemonic != string.Empty)
                {
                    AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.only_data_permitted"));
                }
                else if (d.Number_Of_Bytes != string.Empty && int.TryParse(d.Number_Of_Bytes, out int nb))
                {
                    currentDataBytes += nb;
                }
            }
            else if (d.Label == string.Empty && d.Mnemonic == string.Empty && d.Operand_ADDRESS_Value != string.Empty)
            {
                AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.data_out_of_range", d.Operand_ADDRESS));
            }
        }

        // 8. Proracun memorijskih adresa i provera preklapanja / granica ($0400 - $5FFF / $FFFF)
        int currentAddr = 0x0400;
        var addrToLine = new Dictionary<int, int>(lineCount);
        var validAddresses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        insideData = false;

        for (int i = 0; i < lineCount; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                return AssemblerAnalysisSnapshot.Empty;

            var d = dasm[i];
            if (d.Label == ":START ADDRESS:" &&
                d.Operand_ADDRESS_Value.Length >= 4 &&
                int.TryParse(d.Operand_ADDRESS_Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int newStart))
            {
                currentAddr = newStart;
                continue;
            }

            if (d.Label.StartsWith(":DATA", StringComparison.Ordinal))
                insideData = true;
            else if (d.Label.StartsWith(":END DATA", StringComparison.Ordinal))
                insideData = false;

            int bytes = 0;
            if (d.Number_Of_Bytes != string.Empty)
                int.TryParse(d.Number_Of_Bytes, out bytes);

            string hexAddr = (currentAddr & 0xFFFF).ToString("X4", CultureInfo.InvariantCulture);

            if (d.Label != string.Empty && d.Label != ":START ADDRESS:" && labels.TryGetValue(d.Label, out var lInfo))
            {
                if (string.IsNullOrEmpty(lInfo.Address))
                    lInfo.Address = "$" + hexAddr;
            }

            if (bytes > 0 || d.Label != string.Empty || d.Mnemonic != string.Empty)
            {
                lineInfos[i] = new AssemblerLineInfo
                {
                    LineIndex = i,
                    Address = "$" + hexAddr,
                    ByteCount = bytes,
                    Mnemonic = d.Mnemonic,
                    Operand = d.Operand,
                    IsInsideData = insideData
                };
            }

            if (bytes > 0)
            {
                if (currentAddr > 0xFFFF)
                {
                    AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_err",
                        currentAddr.ToString("X", CultureInfo.InvariantCulture), d.Label, d.Mnemonic, d.Operand));
                }
                else
                {
                    validAddresses.Add(hexAddr);

                    if (!addrToLine.TryAdd(currentAddr, i))
                    {
                        AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.same_line_addr", hexAddr));
                    }

                    if (!ignoreWarnings)
                    {
                        if (currentAddr < 0x0400)
                        {
                            AddDiagnostic(warnings, i, StripConfirmPrompt(
                                LOCALIZATION_HELPER.GetString("mf.msg.small_line_addr", hexAddr, d.Label, d.Mnemonic, d.Operand)));
                        }
                        else if (currentAddr > 0x5FFF)
                        {
                            AddDiagnostic(warnings, i, StripConfirmPrompt(
                                LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_warn", hexAddr, d.Label, d.Mnemonic, d.Operand)));
                        }
                    }
                }

                currentAddr += bytes;
            }
        }

        // 9. Provera da li adresa operanda ($HHLL) postoji u kodu ili poznatim ORAO ROM rutinama
        //    i provera relativnog skoka (branch range <= 127)
        for (int i = 0; i < lineCount; i++)
        {
            var d = dasm[i];
            if (d.Mnemonic == string.Empty)
                continue;

            // Relativni skok (BCC, BCS, BEQ, BMI, BNE, BPL, BVC, BVS)
            if (IsBranchMnemonic(d.Mnemonic) &&
                d.Operand_ADDRESS.StartsWith(':') &&
                labels.TryGetValue(d.Operand_ADDRESS_Value, out var targetInfo) &&
                !string.IsNullOrEmpty(targetInfo.Address) &&
                lineInfos.TryGetValue(i, out var srcInfo) &&
                !string.IsNullOrEmpty(srcInfo.Address))
            {
                if (int.TryParse(srcInfo.Address[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int srcAddr) &&
                    int.TryParse(targetInfo.Address[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int dstAddr))
                {
                    int delta = dstAddr - (srcAddr + srcInfo.ByteCount);
                    if (delta < -128 || delta > 127)
                    {
                        AddDiagnostic(errors, i, LOCALIZATION_HELPER.GetString("mf.msg.branch_too_far", d.Mnemonic, d.Operand));
                    }
                }
            }

            // Apsolutna adresa $HHLL (izuzev poznatih ORAO ROM rutina kao sto je $E762!)
            if (!ignoreWarnings &&
                d.Operand_ADDRESS_Value_Format == "$HHLL" &&
                !d.Operand_ADDRESS.StartsWith(':') &&
                !string.IsNullOrEmpty(d.Operand_ADDRESS_Value) &&
                !d.Operand_ADDRESS_Value.StartsWith(':') &&
                !validAddresses.Contains(d.Operand_ADDRESS_Value) &&
                !IsKnownRomAddress(d.Operand_ADDRESS_Value))
            {
                AddDiagnostic(warnings, i, StripConfirmPrompt(
                    LOCALIZATION_HELPER.GetString("mf.msg.op_addr_missing", d.Mnemonic, d.Operand)));
            }
        }

        return new AssemblerAnalysisSnapshot(errors, warnings, labels, lineInfos, hasCode);
    }

    // Formatira bogat tooltip za korisnicku labelu na osnovu zivog snapshot-a.
    public static string FormatLabelTooltip(AssemblerLabelInfo info)
    {
        var sb = new StringBuilder();
        string baseHeader = info.IsDataBlock
            ? LOCALIZATION_HELPER.Format("ed.tip.label_data_hdr", info.Name, info.Address)
            : LOCALIZATION_HELPER.Format("ed.tip.label_code_hdr", info.Name, info.Address);

        sb.AppendLine(baseHeader);
        sb.Append(LOCALIZATION_HELPER.Format("ed.tip.label_meta", info.LineIndex + 1, info.RefCount));

        if (info.IsDataBlock && info.DataByteCount > 0)
        {
            sb.AppendLine();
            sb.Append(LOCALIZATION_HELPER.Format("ed.tip.label_size", info.DataByteCount));
        }

        return sb.ToString();
    }

    // Pokusava da formatira brzi konvertor vrednosti (HEX/DEC/BIN/ASCII) za brojnu konstantu.
    public static bool TryFormatNumericTooltip(string token, out string tooltip)
    {
        tooltip = string.Empty;
        if (string.IsNullOrWhiteSpace(token))
            return false;

        int value;
        if (token.StartsWith('$'))
        {
            if (!int.TryParse(token[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value))
                return false;
        }
        else if (token.StartsWith('%'))
        {
            if (!int.TryParse(token[1..], NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return false;
        }
        else if (char.IsAsciiDigit(token[0]))
        {
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return false;
        }
        else
        {
            return false;
        }

        if (value < 0 || value > 0xFFFF)
            return false;

        string hex = value <= 0xFF ? $"${value:X2}" : $"${value:X4}";
        string bin = value <= 0xFF
            ? Convert.ToString(value, 2).PadLeft(8, '0')
            : Convert.ToString(value, 2).PadLeft(16, '0');

        string asciiPart = (value >= 32 && value <= 126)
            ? $"  |  ASCII: '{(char)value}'"
            : string.Empty;

        tooltip = LOCALIZATION_HELPER.Format("ed.tip.num_info", hex, value, bin, asciiPart);
        return true;
    }

    private static bool IsBranchMnemonic(string m) => m is "BCC" or "BCS" or "BEQ" or "BMI" or "BNE" or "BPL" or "BVC" or "BVS";

    private static void AddDiagnostic(Dictionary<int, string> dict, int lineIndex, string message)
    {
        if (lineIndex < 0 || string.IsNullOrWhiteSpace(message))
            return;

        if (!dict.ContainsKey(lineIndex))
            dict[lineIndex] = message;
    }

    private static string FirstLineOnly(string text)
    {
        int idx = text.IndexOfAny(['\r', '\n']);
        return idx >= 0 ? text[..idx].Trim() : text.Trim();
    }

    private static string StripConfirmPrompt(string message)
    {
        if (string.IsNullOrEmpty(message))
            return message;

        // U live tooltip-u uklanjamo "Za ignorisanje kliknite DA / Za ispravku kliknite NE" deo
        string[] lines = message.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        int keep = lines.Length;
        while (keep > 1 && string.IsNullOrWhiteSpace(lines[keep - 1]))
            keep--;
        if (keep >= 2)
        {
            string last = lines[keep - 1];
            string prev = lines[keep - 2];
            if ((last.Contains("NO") || last.Contains("NE") || last.Contains("НЕ") || last.Contains("click") || last.Contains("kliknite") || last.Contains("кликните")) &&
                (prev.Contains("YES") || prev.Contains("DA") || prev.Contains("ДА") || prev.Contains("click") || prev.Contains("kliknite") || prev.Contains("кликните")))
            {
                keep -= 2;
            }
        }
        while (keep > 1 && string.IsNullOrWhiteSpace(lines[keep - 1]))
            keep--;

        return string.Join(Environment.NewLine, lines[..keep]).Trim();
    }
}
