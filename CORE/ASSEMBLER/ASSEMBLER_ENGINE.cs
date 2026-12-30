using ORAO_BASKET.CORE.CONVERTERS;
using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET.CORE.ASSEMBLER;

//
// UI-nezavisan MOS 6502 asemblerski endžin i graditelji izvoznih dokumenata
// (Disassembler, HEXDUMP, BASIC DATA). Izdvojeno iz MainForm.Assembler.cs.
//
public sealed class ASSEMBLER_ENGINE
{
    public readonly record struct AssemblerDiagnostic(
        string Message,
        string Title,
        bool IsWarning = false,
        bool IsConfirmable = false,
        int LineIndex = -1,
        bool SelectEndOfLine = true);

    public readonly record struct BasicExportResult(
        string[] Lines,
        bool LineNumberOverflow);

    public readonly record struct AssemblerBuildResult(
        bool Success,
        MainForm.Disassembly[] Dasm,
        MainForm.Disassembly[] NewDasm,
        string StartAddress);

    private MainForm.Disassembly[] DASM = [];
    private MainForm.Disassembly[] NEW_DASM = [];
    private string Start = string.Empty;
    private string End = string.Empty;

    private Func<AssemblerDiagnostic, bool>? _onDiagnostic;
    private Action<int, bool>? _selectLine;

    private bool Emit(AssemblerDiagnostic diagnostic)
    {
        if (diagnostic.LineIndex >= 0)
            _selectLine?.Invoke(diagnostic.LineIndex, diagnostic.SelectEndOfLine);

        return _onDiagnostic?.Invoke(diagnostic) ?? !diagnostic.IsConfirmable;
    }

    public AssemblerBuildResult Assemble(
        string[] sourceLines,
        int ramLimit,
        bool useYuscii,
        bool ignoreWarnings,
        Func<AssemblerDiagnostic, bool>? onDiagnostic = null,
        Action<int, bool>? selectLine = null)
    {
        _onDiagnostic = onDiagnostic;
        _selectLine = selectLine;
        DASM = [];
        NEW_DASM = [];
        Start = string.Empty;
        End = string.Empty;

        bool ok = GET_DASM(sourceLines, useYuscii, ignoreWarnings);
        if (ok)
            ok = LABEL_CHECK(ignoreWarnings);
        if (ok)
            ok = GET_NEW_DASM(ramLimit, ignoreWarnings);

        return new AssemblerBuildResult(ok, DASM, NEW_DASM, Start);
    }

    public static string[] BuildDisassemblerLines(MainForm.Disassembly[] newDasm)
    {
        string[] disassembler = new string[newDasm.Length];

        for (int n = 0; n < newDasm.Length; n++)
        {
            var d = newDasm[n];
            if (d.Mnemonic != string.Empty)
            {
                disassembler[n] = string.Format("{0}{1,4}{2,3}{3,3}{4,5}",
                                                d.Current_Instruction_Memory_ADDRESS,
                                                d.Mnemonic_Opcode,
                                                d.Operand_ADDRESS_LL_Byte,
                                                d.Operand_ADDRESS_HH_Byte,
                                                d.Mnemonic);

                if (d.Operand_ADDRESS != string.Empty)
                {
                    disassembler[n] += " " + d.Operand.Replace(d.Operand_ADDRESS, d.Operand_ADDRESS_Value);
                }
            }
            else
            {
                disassembler[n] = string.Format("{0}{1,18}",
                                                d.Current_Instruction_Memory_ADDRESS,
                                                d.Operand_ADDRESS_LL_Byte);
            }
        }

        Array.Sort(disassembler);
        return disassembler;
    }

    public static string[] BuildHexdumpLines(MainForm.Disassembly[] newDasm)
    {
        int totalBytes = 0;
        foreach (var d in newDasm)
            totalBytes += int.Parse(d.Number_Of_Bytes);

        string[] hexdump = new string[totalBytes];
        int n = 0;

        foreach (var d in newDasm)
        {
            if (d.Mnemonic != string.Empty)
            {
                hexdump[n++] = d.Current_Instruction_Memory_ADDRESS + " " + d.Mnemonic_Opcode;

                if (d.Operand_ADDRESS_LL_Byte != string.Empty)
                {
                    int addr = Convert.ToInt32(d.Current_Instruction_Memory_ADDRESS, 16);
                    hexdump[n++] = (addr + 1).ToString("X4") + " " + d.Operand_ADDRESS_LL_Byte;

                    if (d.Operand_ADDRESS_HH_Byte != string.Empty)
                        hexdump[n++] = (addr + 2).ToString("X4") + " " + d.Operand_ADDRESS_HH_Byte;
                }
            }
            else if (d.Operand_ADDRESS_LL_Byte != string.Empty)
            {
                hexdump[n++] = d.Current_Instruction_Memory_ADDRESS + " " + d.Operand_ADDRESS_LL_Byte;
            }
        }

        Array.Sort(hexdump);
        return hexdump;
    }

    public static BasicExportResult BuildBasicLines(
        string[] hexLines,
        string startAddressHex,
        bool numberLines,
        int firstLine,
        int step)
    {
        if (hexLines.Length == 0)
            return new BasicExportResult([], false);

        var ranges = new List<(int StartAddr, int EndAddr)>();
        int firstAddr = Convert.ToInt32(hexLines[0].Substring(0, 4), 16);
        int rangeStart = firstAddr;
        int prevAddr = firstAddr;

        for (int i = 1; i < hexLines.Length; i++)
        {
            int curAddr = Convert.ToInt32(hexLines[i].Substring(0, 4), 16);
            if ((curAddr - prevAddr) > 1)
            {
                ranges.Add((rangeStart, prevAddr));
                rangeStart = curAddr;
            }
            prevAddr = curAddr;
        }
        ranges.Add((rangeStart, prevAddr));

        var sb = new StringBuilder(Math.Max(256, hexLines.Length * 5));

        foreach (var (s, e) in ranges)
        {
            AppendRemBanner(sb, "REM * Assembler program *");
            sb.Append("FOR I = ").Append(s).Append(" TO ").Append(e).Append('\n');
            sb.Append("READ X\n");
            sb.Append("POKE I,X\n");
            sb.Append("NEXT I\n");
        }

        if (!string.IsNullOrEmpty(startAddressHex))
        {
            AppendRemBanner(sb, "REM *   Start program   *");
            sb.Append("LNK ").Append(Convert.ToInt32(startAddressHex, 16)).Append('\n');
            sb.Append("END\n");
            AppendRemBanner(sb, "REM *        DATA       *");
        }

        const int MaxLineLength = 65;

        for (int i = 0; i < hexLines.Length;)
        {
            sb.Append("DATA ");
            int lineLen = 5; // dužina prefiksa "DATA "
            bool first = true;

            while (i < hexLines.Length)
            {
                string valStr = Convert.ToInt32(hexLines[i].Substring(5, 2), 16).ToString();
                int needed = (first ? 0 : 1) + valStr.Length; // ',' + broj

                if (lineLen + needed > MaxLineLength)
                    break;

                if (!first)
                    sb.Append(',');
                sb.Append(valStr);

                lineLen += needed;
                first = false;
                i++;
            }

            sb.Append('\n');
        }

        string[] basicLines = sb.ToString().Trim().Split('\n');
        if (!numberLines)
            return new BasicExportResult(basicLines, false);

        int lineNum = firstLine;
        var numberedLines = new List<string>(basicLines.Length);
        bool overflow = false;

        foreach (var l in basicLines)
        {
            if (lineNum < 64000)
            {
                numberedLines.Add(lineNum + " " + l);
            }
            else
            {
                overflow = true;
                break;
            }
            lineNum += step;
        }

        return new BasicExportResult(numberedLines.ToArray(), overflow);
    }

    private static void AppendRemBanner(StringBuilder sb, string titleLine)
    {
        sb.Append("REM *********************\n");
        sb.Append(titleLine).Append('\n');
        sb.Append("REM *********************\n");
    }

    private bool GET_DASM(string[] sourceLines, bool useYuscii, bool ignoreWarnings)
    {
        //
        // Učitaj disasemblirani programski kod u DASM tabelu
        //

        // Dobij broj linija asemblerskog programskog koda
        int n = sourceLines.Length;

        //
        // Tabela disasembliranog asemblerskog koda
        //
        DASM = new MainForm.Disassembly[n];

        //
        // Postavi početne vrednosti u DASM tabelu
        //
        #region
        n = 0;
        foreach (var element in DASM)
        {
            // Postavi početne vrednosti za DASM
            DASM[n].Current_Instruction_Memory_ADDRESS = string.Empty;

            DASM[n].Label = string.Empty;
            DASM[n].Mnemonic = string.Empty;
            DASM[n].Operand = string.Empty;
            DASM[n].Comment = string.Empty;

            DASM[n].Operand_ADDRESS = string.Empty;
            DASM[n].Operand_ADDRESS_Value = string.Empty;
            DASM[n].Operand_ADDRESS_Value_Format = string.Empty;
            DASM[n].Operand_ADDRESS_LL_Byte = string.Empty;
            DASM[n].Operand_ADDRESS_HH_Byte = string.Empty;

            DASM[n].Mnemonic_ADDRESSing_Mode = string.Empty;

            DASM[n].Mnemonic_Opcode = string.Empty;
            DASM[n].Number_Of_Bytes = string.Empty;
            DASM[n].Next_Instruction_Memory_ADDRESS = string.Empty;

            DASM[n].Syntax_Ok = " Syntax OK";
            n++;
        }
        #endregion

        //
        //
        //
        bool DASM_OK = true;

        //
        // DOBIJ DISEASMBLIRANI ASEMBLERSKI PROGRAMSKI KOD
        //

        // Provera sintakse
        DISASSEMBLER Check = new DISASSEMBLER();

        n = 0;
        foreach (var line in sourceLines)
        {
            string l = line;

            //
            // Primeni ORAO YUSCII kodnu tabelu
            // zamena karaktera
            //
            if (useYuscii)
            {
                l = YUSCII_HELPER.ConvertToYuscii(line);
            }

            DASM[n] = Check.Code_Syntax(l);

            if (DASM[n].Syntax_Ok != " Syntax OK")
            {
                Emit(new AssemblerDiagnostic(
                    DASM[n].Syntax_Ok,
                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                    IsWarning: false,
                    IsConfirmable: false,
                    LineIndex: n,
                    SelectEndOfLine: true));

                DASM_OK = false;

                return DASM_OK;
            }
            n++;
        }

        //
        // Proveri broj bajtova
        // ako je broj bajtova nula
        // nema programskog koda
        //
        DASM_OK = false;
        foreach (var d in DASM)
        {
            if (d.Number_Of_Bytes != "0" && d.Number_Of_Bytes != string.Empty)
            {
                DASM_OK = true;
                break;
            }
        }

        if (!DASM_OK)
        {
            if (!ignoreWarnings)
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.no_asm_code"),
                    LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                    IsWarning: true));
        }

        return DASM_OK;
    }

    private bool LABEL_CHECK(bool ignoreWarnings)
    {
        bool Label_Ok = true;

        int n = 0;
        int k = 0;

        //
        // Provera nedostajuće labele (O(n) preko HashSet)
        //
        #region
        var definedLabels = new HashSet<string>(DASM.Length);
        foreach (var e in DASM)
        {
            if (e.Label != string.Empty)
                definedLabels.Add(e.Label);
        }

        n = 0;
        foreach (var d in DASM)
        {
            if (d.Operand_ADDRESS_Value != string.Empty && d.Operand_ADDRESS_Value[0] == ':' &&
                !definedLabels.Contains(d.Operand_ADDRESS_Value))
            {
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.missing_label", d.Operand_ADDRESS_Value),
                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                    IsWarning: false,
                    IsConfirmable: false,
                    LineIndex: n,
                    SelectEndOfLine: true));

                return false;
            }

            n++;
        }
        #endregion
        //
        // Provera neiskorišćene labele (O(n) preko HashSet)
        //
        #region
        var usedLabels = new HashSet<string>(DASM.Length);
        foreach (var e in DASM)
        {
            if (e.Operand_ADDRESS_Value != string.Empty)
                usedLabels.Add(e.Operand_ADDRESS_Value);
        }

        Label_Ok = true;
        n = 0;
        foreach (var d in DASM)
        {
            Label_Ok = true;
            if (d.Label != string.Empty &&
                d.Label != ":START ADDRESS:" &&
                d.Label != ":START:" &&
                d.Label != ":END:")
            {
                // Labela :END DATA...: je par uz :DATA...: i ne mora biti referencirana kao operand.
                if (d.Label.StartsWith(":END DATA") && definedLabels.Contains(d.Label.Remove(1, 4)))
                    Label_Ok = true;
                else
                    Label_Ok = usedLabels.Contains(d.Label);
            }

            if (!Label_Ok && !ignoreWarnings)
            {
                bool cont = Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.unused_label", d.Label),
                    LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                    IsWarning: true,
                    IsConfirmable: true,
                    LineIndex: n,
                    SelectEndOfLine: false));

                if (!cont)
                    return Label_Ok;
            }

            n++;
        }
        #endregion
        //
        // Provera dupliranih labela (O(n) preko Dictionary)
        //
        #region
        var labelCounts = new Dictionary<string, int>(DASM.Length);
        var startAddrCounts = new Dictionary<string, int>();
        foreach (var e in DASM)
        {
            if (e.Label == string.Empty)
                continue;

            if (e.Label == ":START ADDRESS:")
                startAddrCounts[e.Operand_ADDRESS_Value] = startAddrCounts.GetValueOrDefault(e.Operand_ADDRESS_Value) + 1;
            else
                labelCounts[e.Label] = labelCounts.GetValueOrDefault(e.Label) + 1;
        }

        Label_Ok = true;
        n = 0;
        foreach (var d in DASM)
        {
            k = 0;
            if (d.Label == ":START ADDRESS:")
                k = startAddrCounts.GetValueOrDefault(d.Operand_ADDRESS_Value);
            else if (d.Label != string.Empty)
                k = labelCounts.GetValueOrDefault(d.Label);

            if (k > 1)
            {
                k--;
                string dupMsg = d.Label == ":START ADDRESS:"
                    ? LOCALIZATION_HELPER.GetString("mf.msg.same_start_addr", d.Label, d.Operand_ADDRESS_Value, k)
                    : LOCALIZATION_HELPER.GetString("mf.msg.dup_label", d.Label, k);
                Emit(new AssemblerDiagnostic(
                    dupMsg,
                    LOCALIZATION_HELPER.GetString("mf.caption.logical_error"),
                    IsWarning: true,
                    IsConfirmable: false,
                    LineIndex: n,
                    SelectEndOfLine: false));

                return false;
            }

            n++;
        }
        #endregion
        //
        // Provera nedostajućeg para labela :DATA: => :END DATA:
        //
        #region
        Label_Ok = true;

        for (int j = 0; j < DASM.Count(); j++)
        {
            Label_Ok = true;
            if (DASM[j].Label.StartsWith(":DATA"))
            {
                //
                // Pronađi labelu :END DATA: u programskom kodu
                //
                Label_Ok = false;
                j++;
                for (int i = j; i < DASM.Count(); i++)
                {
                    if (DASM[i].Label == (":END " + DASM[j - 1].Label.Remove(0, 1)))
                    {
                        Label_Ok = true;
                        j = i;
                        break;
                    }
                    else if (DASM[i].Label == DASM[j - 1].Label)
                    {
                        Label_Ok = false;
                        break;
                    }
                }

                if (!Label_Ok)
                {
                    Emit(new AssemblerDiagnostic(
                        LOCALIZATION_HELPER.GetString("mf.msg.missing_end_data", DASM[j - 1].Label, DASM[j - 1].Label.Remove(0, 1)),
                        LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                        IsWarning: true,
                        IsConfirmable: false,
                        LineIndex: j - 1,
                        SelectEndOfLine: false));

                    return Label_Ok;
                }
            }
            else if (DASM[j].Label.StartsWith(":END DATA"))
            {
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.missing_data_label", DASM[j].Label, DASM[j].Label.Remove(1, 4)),
                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                    IsWarning: true,
                    IsConfirmable: false,
                    LineIndex: j,
                    SelectEndOfLine: false));

                Label_Ok = false;

                return Label_Ok;
            }


        }
        #endregion
        //
        // Blok podataka van opsega labela :DATA: => :END DATA:
        //
        #region
        Label_Ok = true;

        for (int j = 0; j < DASM.Count(); j++)
        {
            Label_Ok = true;
            if (DASM[j].Label.StartsWith(":DATA"))
            {
                //
                // Pronađi labelu :END DATA: u programskom kodu
                //
                j++;
                for (int i = j; i < DASM.Count(); i++)
                {
                    if (DASM[i].Label.StartsWith(":END DATA"))
                    {
                        j = i;
                        break;
                    }
                }
            }
            else if (DASM[j].Label == string.Empty &&
                    DASM[j].Mnemonic == string.Empty &&
                    DASM[j].Operand_ADDRESS_Value != string.Empty)
            {
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.data_out_of_range", DASM[j].Operand_ADDRESS),
                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                    IsWarning: true,
                    IsConfirmable: false,
                    LineIndex: j,
                    SelectEndOfLine: false));

                Label_Ok = false;

                return Label_Ok;
            }


        }
        #endregion
        //
        // Nedozvoljen sadržaj unutar opsega labela :DATA: => :END DATA:
        //
        #region
        Label_Ok = true;

        for (int j = 0; j < DASM.Count(); j++)
        {
            Label_Ok = true;
            if (DASM[j].Label.StartsWith(":DATA"))
            {
                //
                // Pronađi labelu :END DATA: u programskom kodu
                // i proveri da li ima nedozvoljenog sadržaja
                //
                j++;
                for (int i = j; i < DASM.Count(); i++)
                {
                    if (DASM[i].Label == (":END " + DASM[j - 1].Label.Remove(0, 1)))
                    {
                        j = i;
                        break;
                    }
                    else if (DASM[i].Label != string.Empty ||
                            DASM[i].Mnemonic != string.Empty)
                    {
                        Emit(new AssemblerDiagnostic(
                            LOCALIZATION_HELPER.GetString("mf.msg.only_data_permitted"),
                            LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                            IsWarning: true,
                            IsConfirmable: false,
                            LineIndex: i,
                            SelectEndOfLine: false));

                        Label_Ok = false;

                        return Label_Ok;
                    }
                }
            }
        }
        #endregion
        //
        // Nema podataka unutar opsega labela :DATA: => :END DATA:
        //
        #region
        Label_Ok = true;

        for (int j = 0; j < DASM.Count(); j++)
        {
            if (DASM[j].Label.StartsWith(":DATA"))
            {
                Label_Ok = false;

                //
                // Pronađi labelu :END DATA: u programskom kodu
                // i proveri da li ima podataka
                //
                for (int i = j; i < DASM.Count(); i++)
                {
                    if (DASM[i].Label != string.Empty && DASM[i].Label.StartsWith(":END") &&
                        DASM[i].Label == (":END " + DASM[j].Label.Remove(0, 1)))
                    {
                        if (DASM[i].Number_Of_Bytes != string.Empty &&
                            DASM[i].Number_Of_Bytes != "0")
                            Label_Ok = true;

                        break;
                    }
                    else if (DASM[i].Number_Of_Bytes != string.Empty &&
                            DASM[i].Number_Of_Bytes != "0")
                    {
                        Label_Ok = true;

                        break;
                    }
                }

                if (!Label_Ok)
                {
                    Emit(new AssemblerDiagnostic(
                        LOCALIZATION_HELPER.GetString("mf.msg.empty_data_block"),
                        LOCALIZATION_HELPER.GetString("mf.caption.empty_data"),
                        IsWarning: true,
                        IsConfirmable: false,
                        LineIndex: j,
                        SelectEndOfLine: false));

                    return Label_Ok;
                }
            }
        }
        #endregion

        return Label_Ok;
    }

    private bool GET_NEW_DASM(int ramLimit, bool ignoreWarnings)
    {
        //
        //
        //
        bool Syntax_Ok = true;

        //
        //
        //
        int n = 0;
        int b = 0;

        //
        // Izračunaj ukupan broj bajtova instrukcija
        //
        int BYTES = 0;
        foreach (var d in DASM)
        {
            if (d.Number_Of_Bytes != string.Empty)
                BYTES += int.Parse(d.Number_Of_Bytes);
        }

        //
        // NOVI DASM
        //
        NEW_DASM = new MainForm.Disassembly[BYTES + 1];

        //
        // Postavi početne vrednosti u tabelu NEW DASM
        //
        #region
        n = 0;
        foreach (var element in NEW_DASM)
        {
            // Postavi početne vrednosti za NEW DASM
            NEW_DASM[n].Current_Instruction_Memory_ADDRESS = string.Empty;

            NEW_DASM[n].Label = string.Empty;
            NEW_DASM[n].Mnemonic = string.Empty;
            NEW_DASM[n].Operand = string.Empty;
            NEW_DASM[n].Comment = string.Empty;

            NEW_DASM[n].Operand_ADDRESS = string.Empty;
            NEW_DASM[n].Operand_ADDRESS_Value = string.Empty;
            NEW_DASM[n].Operand_ADDRESS_Value_Format = string.Empty;
            NEW_DASM[n].Operand_ADDRESS_LL_Byte = string.Empty;
            NEW_DASM[n].Operand_ADDRESS_HH_Byte = string.Empty;

            NEW_DASM[n].Mnemonic_ADDRESSing_Mode = string.Empty;

            NEW_DASM[n].Mnemonic_Opcode = string.Empty;
            NEW_DASM[n].Number_Of_Bytes = string.Empty;
            NEW_DASM[n].Next_Instruction_Memory_ADDRESS = string.Empty;

            NEW_DASM[n].Syntax_Ok = " Syntax OK";

            n++;
        }
        #endregion

        //
        // KOPIRAJ I POSTAVI HEKSADECIMALNU MEMORIJSKU ADRESU INSTRUKCIJE
        // ( ADRESA LINIJE PROGRAMA )
        //
        #region
        n = 0;
        b = 0;

        Start = "0";
        End = "0";

        // Početna,
        // tekuća i sledeća heksadecimalna memorijska adresa instrukcije
        //
        NEW_DASM[n].Current_Instruction_Memory_ADDRESS = "0000";
        NEW_DASM[n].Next_Instruction_Memory_ADDRESS = "0001";

        foreach (var d in DASM)
        {
            if (d.Label + d.Mnemonic + d.Operand != string.Empty)
            {
                if (d.Label == ":START:")
                {
                    Start = NEW_DASM[n].Current_Instruction_Memory_ADDRESS;
                }
                else if (d.Label == ":END:")
                {
                    End = NEW_DASM[n].Current_Instruction_Memory_ADDRESS;
                }
                else if (d.Label == ":START ADDRESS:")
                {
                    //
                    // Postavi memorijsku adresu tekuće instrukcije
                    //
                    NEW_DASM[n].Current_Instruction_Memory_ADDRESS = d.Operand_ADDRESS_Value;
                }

                if (d.Number_Of_Bytes != string.Empty && d.Number_Of_Bytes != "0")
                {
                    if (d.Operand_ADDRESS_Value_Format == "String Value")
                    {
                        //
                        // Postavi labelu :DATA:
                        //
                        if (d.Label != string.Empty && d.Label.StartsWith(":DATA") &&
                           NEW_DASM[n].Label == string.Empty)
                            NEW_DASM[n].Label = d.Label;

                        string oav = d.Operand_ADDRESS_Value;
                        string ope = d.Operand;

                        b = Convert.ToInt32(NEW_DASM[n].Current_Instruction_Memory_ADDRESS, 16);
                        while (oav != string.Empty)
                        {

                            b += Convert.ToInt32("1", 16);
                            NEW_DASM[n].Next_Instruction_Memory_ADDRESS = b.ToString("X4");

                            NEW_DASM[n].Mnemonic = d.Mnemonic;
                            NEW_DASM[n].Operand = ope.Substring(0, 1);

                            NEW_DASM[n].Mnemonic_ADDRESSing_Mode = d.Mnemonic_ADDRESSing_Mode;

                            NEW_DASM[n].Mnemonic_Opcode = d.Mnemonic_Opcode;

                            NEW_DASM[n].Operand_ADDRESS = ope.Substring(0, 1);
                            NEW_DASM[n].Operand_ADDRESS_Value = oav.Substring(0, 2);

                            NEW_DASM[n].Operand_ADDRESS_Value_Format = d.Operand_ADDRESS_Value_Format;

                            NEW_DASM[n].Operand_ADDRESS_LL_Byte = oav.Substring(0, 2);
                            NEW_DASM[n].Operand_ADDRESS_HH_Byte = d.Operand_ADDRESS_HH_Byte;

                            NEW_DASM[n].Number_Of_Bytes = "1";


                            if (n < BYTES)
                            {
                                n++;

                                NEW_DASM[n].Current_Instruction_Memory_ADDRESS = b.ToString("X4");

                            }

                            oav = oav.Remove(0, 2);
                            ope = ope.Remove(0, 1);
                        }

                        //
                        // Postavi labelu :END DATA:
                        //
                        if (d.Label != string.Empty && d.Label.StartsWith(":END DATA") &&
                           NEW_DASM[n].Label == string.Empty)
                        {
                            NEW_DASM[n - 1].Label = d.Label;
                        }
                    }
                    else
                    {
                        b = Convert.ToInt32(d.Number_Of_Bytes);
                        b += Convert.ToInt32(NEW_DASM[n].Current_Instruction_Memory_ADDRESS, 16);

                        NEW_DASM[n].Next_Instruction_Memory_ADDRESS = b.ToString("X4");

                        if (d.Label != string.Empty && NEW_DASM[n].Label == string.Empty)
                            NEW_DASM[n].Label = d.Label;

                        NEW_DASM[n].Mnemonic = d.Mnemonic;
                        NEW_DASM[n].Operand = d.Operand;

                        NEW_DASM[n].Mnemonic_ADDRESSing_Mode = d.Mnemonic_ADDRESSing_Mode;

                        NEW_DASM[n].Mnemonic_Opcode = d.Mnemonic_Opcode;

                        NEW_DASM[n].Operand_ADDRESS = d.Operand_ADDRESS;
                        NEW_DASM[n].Operand_ADDRESS_Value = d.Operand_ADDRESS_Value;

                        NEW_DASM[n].Operand_ADDRESS_Value_Format = d.Operand_ADDRESS_Value_Format;

                        NEW_DASM[n].Operand_ADDRESS_LL_Byte = d.Operand_ADDRESS_LL_Byte;
                        NEW_DASM[n].Operand_ADDRESS_HH_Byte = d.Operand_ADDRESS_HH_Byte;

                        NEW_DASM[n].Number_Of_Bytes = d.Number_Of_Bytes;

                        if (n < BYTES)
                        {
                            n += Convert.ToInt32(d.Number_Of_Bytes);

                            NEW_DASM[n].Current_Instruction_Memory_ADDRESS = b.ToString("X4");
                        }
                    }
                }
                else if (NEW_DASM[n].Label == string.Empty &&
                        d.Label != string.Empty && d.Label.StartsWith(":DATA"))
                {
                    //
                    // Postavi labelu :DATA:
                    //
                    NEW_DASM[n].Label = d.Label;
                }
                else if (NEW_DASM[n].Label == string.Empty &&
                        d.Label != string.Empty && d.Label.StartsWith(":END DATA"))
                {
                    //
                    // Postavi labelu :END DATA:
                    //
                    if (NEW_DASM[n - 1].Label == string.Empty)
                        NEW_DASM[n - 1].Label = d.Label;
                    else if (d.Number_Of_Bytes != string.Empty && d.Number_Of_Bytes != "0")
                        NEW_DASM[n].Label = d.Label;
                }
            }
        }
        #endregion

        //
        // UKLONI PRAZNE LINIJE
        //
        #region

        //
        // Dobij broj nepraznih linija
        //
        n = 0;
        foreach (var e in NEW_DASM)
        {
            if (e.Label + e.Mnemonic + e.Operand != string.Empty)
                n++;
        }

        //
        // Kopiraj tabelu NEW DASM bez praznih linija u NDM
        //
        MainForm.Disassembly[] NDM = new MainForm.Disassembly[n];

        //
        // Postavi početne vrednosti u tabelu NDM
        //
        #region
        n = 0;
        foreach (var element in NDM)
        {
            // Postavi početne vrednosti za NEW DASM
            NDM[n].Current_Instruction_Memory_ADDRESS = string.Empty;

            NDM[n].Label = string.Empty;
            NDM[n].Mnemonic = string.Empty;
            NDM[n].Operand = string.Empty;
            NDM[n].Comment = string.Empty;

            NDM[n].Operand_ADDRESS = string.Empty;
            NDM[n].Operand_ADDRESS_Value = string.Empty;
            NDM[n].Operand_ADDRESS_Value_Format = string.Empty;
            NDM[n].Operand_ADDRESS_LL_Byte = string.Empty;
            NDM[n].Operand_ADDRESS_HH_Byte = string.Empty;

            NDM[n].Mnemonic_ADDRESSing_Mode = string.Empty;

            NDM[n].Mnemonic_Opcode = string.Empty;
            NDM[n].Number_Of_Bytes = string.Empty;
            NDM[n].Next_Instruction_Memory_ADDRESS = string.Empty;

            NDM[n].Syntax_Ok = " Syntax OK";

            n++;
        }
        #endregion


        b = 0;
        n = 0;
        foreach (var e in NEW_DASM)
        {
            if (e.Label + e.Mnemonic + e.Operand != string.Empty)
            {
                NDM[n] = NEW_DASM[b];
                n++;
            }
            b++;
        }

        //
        // Kopiraj NDM nazad u NEW DASM
        //
        NEW_DASM = new MainForm.Disassembly[n];
        NEW_DASM = NDM;

        #endregion

        //
        // ZAMENI LABELE U OPERANDIMA BAJTOVIMA ADRESA (O(n) preko Dictionary)
        //
        #region
        var labelAddresses = new Dictionary<string, string>(NEW_DASM.Length);
        foreach (var nd in NEW_DASM)
        {
            if (nd.Label != string.Empty && nd.Label != ":START ADDRESS:")
                labelAddresses[nd.Label] = nd.Current_Instruction_Memory_ADDRESS;
        }

        for (b = 0; b < NEW_DASM.Length; b++)
        {
            string opVal = NEW_DASM[b].Operand_ADDRESS_Value;
            if (opVal != string.Empty && labelAddresses.TryGetValue(opVal, out string? targetAddr))
            {
                NEW_DASM[b].Operand_ADDRESS_Value = targetAddr;
                if (NEW_DASM[b].Mnemonic_ADDRESSing_Mode != "Relative")
                {
                    NEW_DASM[b].Operand_ADDRESS_HH_Byte = targetAddr.Substring(0, 2);
                    NEW_DASM[b].Operand_ADDRESS_LL_Byte = targetAddr.Substring(2);
                }
            }
        }
        #endregion

        //
        // PROVERI VREDNOSTI MEMORIJSKIH ADRESA LINIJA PROGRAMA
        //
        #region
        Syntax_Ok = true;
        n = NEW_DASM.Length - 1;
        for (int i = 0; i < n; i++)
        {
            if (NEW_DASM[i].Current_Instruction_Memory_ADDRESS ==
               NEW_DASM[i + 1].Current_Instruction_Memory_ADDRESS)
            {
                Syntax_Ok = false;
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.same_line_addr", NEW_DASM[i].Current_Instruction_Memory_ADDRESS),
                    LOCALIZATION_HELPER.GetString("mf.caption.addr_error"),
                    IsWarning: false));

                return Syntax_Ok;
            }
        }
        foreach (var m in NEW_DASM)
        {
            if (!ignoreWarnings && Convert.ToInt32(m.Current_Instruction_Memory_ADDRESS, 16) < 1024)
            {
                Syntax_Ok = false;
                bool contSmall = Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.small_line_addr", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                    LOCALIZATION_HELPER.GetString("mf.caption.addr_warning"),
                    IsWarning: true,
                    IsConfirmable: true));

                if (!contSmall)
                {
                    b = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == ":START ADDRESS:" &&
                           Convert.ToInt32(e.Operand_ADDRESS_Value, 16) < 1024)
                        {
                            //
                            // Postavi kursor na liniju sa greškom
                            //
                            _selectLine?.Invoke(b, true);

                            b = 0;

                            break;
                        }
                        b++;
                    }

                    if (b != 0)
                    {
                        //
                        // Postavi kursor na prvu liniju
                        //
                        _selectLine?.Invoke(0, false);
                    }

                    return Syntax_Ok;
                }
            }
            else if (!ignoreWarnings && Convert.ToInt32(m.Current_Instruction_Memory_ADDRESS, 16) > 24575)
            {
                Syntax_Ok = false;
                bool contBigWarn = Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_warn", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                    LOCALIZATION_HELPER.GetString("mf.caption.addr_warning"),
                    IsWarning: true,
                    IsConfirmable: true));

                if (!contBigWarn)
                {
                    b = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == ":START ADDRESS:" &&
                           Convert.ToInt32(e.Operand_ADDRESS_Value, 16) + BYTES > 24575)
                        {
                            //
                            // Postavi kursor na liniju sa greškom
                            //
                            _selectLine?.Invoke(b, true);

                            b = 0;

                            break;
                        }
                        b++;
                    }

                    if (b != 0)
                    {
                        //
                        // Postavi kursor na prvu liniju
                        //
                        _selectLine?.Invoke(0, false);
                    }

                    return Syntax_Ok;
                }
            }
            else if (Convert.ToInt32(m.Next_Instruction_Memory_ADDRESS, 16) > ramLimit)
            {
                Syntax_Ok = false;
                Emit(new AssemblerDiagnostic(
                    LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_err", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                    LOCALIZATION_HELPER.GetString("mf.caption.addr_error"),
                    IsWarning: false));


                b = 0;
                foreach (var e in DASM)
                {
                    if (e.Label == ":START ADDRESS:" &&
                       Convert.ToInt32(e.Operand_ADDRESS_Value, 16) + BYTES > ramLimit)
                    {
                        //
                        // Postavi kursor na liniju sa greškom
                        //
                        _selectLine?.Invoke(b, true);

                        b = 0;

                        break;
                    }
                    b++;
                }

                if (b != 0)
                {
                    //
                    // Postavi kursor na prvu liniju
                    //
                    _selectLine?.Invoke(0, false);
                }

                return Syntax_Ok;
            }
        }
        #endregion

        //
        // PROVERI POSTOJANJE MEMORIJSKE ADRESE INSTRUKCIJE (O(n) preko HashSet)
        //
        #region
        var existingAddresses = new HashSet<string>(NEW_DASM.Length);
        foreach (var a in NEW_DASM)
        {
            existingAddresses.Add(a.Current_Instruction_Memory_ADDRESS);
        }

        Syntax_Ok = true;
        foreach (var m in NEW_DASM)
        {
            if (m.Mnemonic != string.Empty && m.Operand_ADDRESS_Value_Format == "$HHLL")
            {
                Syntax_Ok = existingAddresses.Contains(m.Operand_ADDRESS_Value) || ASSEMBLER_LIVE_ANALYZER.IsKnownRomAddress(m.Operand_ADDRESS_Value);

                if (!Syntax_Ok && !ignoreWarnings)
                {
                    bool contOpMissing = Emit(new AssemblerDiagnostic(
                        LOCALIZATION_HELPER.GetString("mf.msg.op_addr_missing", m.Mnemonic, m.Operand),
                        LOCALIZATION_HELPER.GetString("mf.caption.op_addr_warning"),
                        IsWarning: true,
                        IsConfirmable: true));

                    if (!contOpMissing)
                    {
                        b = 0;
                        foreach (var e in DASM)
                        {
                            if (e.Label == m.Label &&
                                e.Mnemonic == m.Mnemonic &&
                                e.Operand == m.Operand)
                            {
                                _selectLine?.Invoke(b, true);
                                break;
                            }
                            b++;
                        }

                        return Syntax_Ok;
                    }
                }
            }
        }
        #endregion

        //
        // PRERAČUNAJ RELATIVNE ADRESNE BAJTOVE GRANANJA
        //
        #region
        Syntax_Ok = true;

        n = 0;
        foreach (var nd in NEW_DASM)
        {
            if (nd.Mnemonic_ADDRESSing_Mode == "Relative")
            {
                int ba = 0;
                int bb = 0;
                int rb = 0;

                ba = Convert.ToInt32(nd.Current_Instruction_Memory_ADDRESS, 16);
                bb = Convert.ToInt32(nd.Operand_ADDRESS_Value, 16);

                //
                // Proveri rastojanje adrese skoka
                //
                if (Math.Abs(bb - ba) > 127)
                {
                    Syntax_Ok = false;
                    Emit(new AssemblerDiagnostic(
                        LOCALIZATION_HELPER.GetString("mf.msg.branch_too_far", nd.Mnemonic, nd.Operand),
                        LOCALIZATION_HELPER.GetString("mf.caption.op_addr_error"),
                        IsWarning: false));

                    b = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == nd.Label &&
                           e.Mnemonic == nd.Mnemonic &&
                           e.Operand == nd.Operand)
                        {
                            //
                            // Postavi kursor na liniju sa greškom
                            //
                            _selectLine?.Invoke(b, true);

                            break;
                        }
                        b++;
                    }

                    return Syntax_Ok;
                }

                if (Syntax_Ok)
                {
                    if (ba >= bb)
                        rb = 254 - (ba - bb);
                    else
                        rb = bb - ba - 2;

                    NEW_DASM[n].Operand_ADDRESS_LL_Byte = rb.ToString("X2");
                }
            }
            n++;
        }


        #endregion


        return Syntax_Ok;
    }
}
