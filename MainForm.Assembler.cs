using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.CONVERTERS;
using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET;

public partial class MainForm
{
    //
    //
    //
    #region-    MOS 6502 ASSEMBLER   -
    #region-   DISASSEMBLER   -
    private readonly ASSEMBLER_ENGINE _assemblerEngine = new();

    private void SelectAssemblerSourceLine(int lineIndex, bool toEndOfLine)
    {
        if (lineIndex < 0 || lineIndex >= ASSEMBLER_IMPORT_DOCUMENT.Lines.Length)
        {
            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
            ASSEMBLER_IMPORT_DOCUMENT.Select();
            return;
        }

        int pos = ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(lineIndex);
        if (toEndOfLine)
            pos += ASSEMBLER_IMPORT_DOCUMENT.Lines[lineIndex].Length;

        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = pos;
        ASSEMBLER_IMPORT_DOCUMENT.Select();
    }

    private bool ShowAssemblerDiagnostic(ASSEMBLER_ENGINE.AssemblerDiagnostic diag)
    {
        MessageBoxButtons buttons = diag.IsConfirmable ? MessageBoxButtons.YesNo : MessageBoxButtons.OK;
        MessageBoxIcon icon = diag.IsWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
        DialogResult result = MessageBox.Show(diag.Message, diag.Title, buttons, icon);
        return !diag.IsConfirmable || result == DialogResult.Yes;
    }

    bool RunAssemblerEngine()
    {
        var result = _assemblerEngine.Assemble(
            ASSEMBLER_IMPORT_DOCUMENT.Lines,
            RAM,
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked,
            IGNORE_WARNINGS.Checked,
            ShowAssemblerDiagnostic,
            SelectAssemblerSourceLine);

        DASM = result.Dasm;
        NEW_DASM = result.NewDasm;
        Start = result.StartAddress;
        return result.Success;
    }

    bool GET_DASM() => RunAssemblerEngine();
    bool LABEL_CHECK() => true;
    bool GET_NEW_DASM() => true;
    #endregion

    #region-   CREATE EXPORT DOCUMENTS   -
    void CREATE_DISASSEMBLER_DOCUMENT()
    {
        DISASSEMBLER.Clear();
        DISASSEMBLER.Lines = ASSEMBLER_ENGINE.BuildDisassemblerLines(NEW_DASM);
    }

    void CREATE_BASIC_DOCUMENT()
    {
        CREATE_HEXDUMP_DOCUMENT();
        BASIC.Clear();

        var result = ASSEMBLER_ENGINE.BuildBasicLines(
            HEXDUMP.Lines,
            Start,
            ASSEMBLER_SET_LINE_NUMBERS.Checked,
            (int)ASSEMBLER_FIRST_LINE_NUMBER.Value,
            (int)ASSEMBLER_STEP.Value);

        if (result.LineNumberOverflow)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                            LOCALIZATION_HELPER.GetString("mf.caption.line_num_error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
        }

        BASIC.Lines = result.Lines;
    }

    void CREATE_HEXDUMP_DOCUMENT()
    {
        HEXDUMP.Clear();
        HEXDUMP.Lines = ASSEMBLER_ENGINE.BuildHexdumpLines(NEW_DASM);
    }
    #endregion

    #region-   ASSEMBLER TO DISASSEMBLER   -
    bool DISASSEMBLER_UPDATE()
    {
        bool Syntax_Ok = true;

        Syntax_Ok = GET_DASM();

        if (Syntax_Ok)
            Syntax_Ok = LABEL_CHECK();

        if (Syntax_Ok)
            Syntax_Ok = GET_NEW_DASM();

        if (Syntax_Ok)
        {
            CREATE_DISASSEMBLER_DOCUMENT();

            ConfigureExportCodeEditor(ASSEMBLER_EXPORT_DOCUMENT, isAssembler: false, isBasic: false);
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

            ASSEMBLER_EXPORT_DOCUMENT.Lines = DISASSEMBLER.Lines;
        }

        if (!Syntax_Ok)
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

        return Syntax_Ok;
    }
    #endregion

    #region-   ASSEMBLER TO BASIC DATA   -
    bool BASIC_UPDATE()
    {
        bool Syntax_Ok = true;

        Syntax_Ok = GET_DASM();

        if (Syntax_Ok)
            Syntax_Ok = LABEL_CHECK();

        if (Syntax_Ok)
            Syntax_Ok = GET_NEW_DASM();

        if (Syntax_Ok)
        {
            CREATE_BASIC_DOCUMENT();

            ConfigureExportCodeEditor(ASSEMBLER_EXPORT_DOCUMENT, isAssembler: false, isBasic: true);
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

            ASSEMBLER_EXPORT_DOCUMENT.Lines = BASIC.Lines;
        }

        if (!Syntax_Ok)
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

        return Syntax_Ok;
    }
    #endregion

    #region-   ASSEMBLER TO HEXDUMP   -
    bool HEXDUMP_UPDATE()
    {
        bool Syntax_Ok = true;

        Syntax_Ok = GET_DASM();

        if (Syntax_Ok)
            Syntax_Ok = LABEL_CHECK();

        if (Syntax_Ok)
            Syntax_Ok = GET_NEW_DASM();

        if (Syntax_Ok)
        {
            CREATE_HEXDUMP_DOCUMENT();

            ConfigureExportCodeEditor(ASSEMBLER_EXPORT_DOCUMENT, isAssembler: false, isBasic: false);
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

            ASSEMBLER_EXPORT_DOCUMENT.Lines = HEXDUMP.Lines;
        }

        if (!Syntax_Ok)
            ASSEMBLER_EXPORT_DOCUMENT.Clear();

        return Syntax_Ok;
    }
    #endregion

    #region-   TEXT BOX KEY PRESS EVENTS   -
    void ASSEMBLERKeyPress(object sender, KeyPressEventArgs e)
    {
        if (ASSEMBLER_IMPORT_DOCUMENT.Text != "")
        {
            int First_Char_Index = ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexOfCurrentLine();
            int Current_Line_Index = ASSEMBLER_IMPORT_DOCUMENT.GetLineFromCharIndex(First_Char_Index);
            int Current_Line_Length =
            (ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Replace("\t", "        ")).Length;

            if (e.KeyChar == (char)Keys.Tab)
            {
                Current_Line_Length += 8;
                if (Current_Line_Length > 251)
                    e.Handled = true;
            }
            else if (
                Current_Line_Length == 251 &&
                e.KeyChar != (char)Keys.Back &&
                e.KeyChar != (char)Keys.Enter &&
                e.KeyChar != (char)Keys.Return
            )
            {
                e.Handled = true;
            }
        }
    }

    void ASSEMBLERKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            ASSEMBLER_IMPORT_DOCUMENT.SelectAll();
        }
    }

    void ASSEMBLER_EXPORT_DOCUMENTKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            ASSEMBLER_EXPORT_DOCUMENT.SelectAll();
        }
    }
    #endregion

    #region-   EXPORT DOCUMENT GROUP BOX EVENTS   -
    void DISASSEMBLER_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.basic_program");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = true;
            if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
            {
                label1.Enabled = true;
                ASSEMBLER_FIRST_LINE_NUMBER.Enabled = true;
                label2.Enabled = true;
                ASSEMBLER_STEP.Enabled = true;
            }

            BASIC_UPDATE();
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            label1.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            label2.Enabled = false;
            ASSEMBLER_STEP.Enabled = false;

            HEXDUMP_UPDATE();
        }
    }

    void BASIC_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.disassembler");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            label1.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            label2.Enabled = false;
            ASSEMBLER_STEP.Enabled = false;

            DISASSEMBLER_UPDATE();
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            label1.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            label2.Enabled = false;
            ASSEMBLER_STEP.Enabled = false;

            HEXDUMP_UPDATE();
        }
    }

    void HEXDUMP_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.basic_program");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = true;
            if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
            {
                label1.Enabled = true;
                ASSEMBLER_FIRST_LINE_NUMBER.Enabled = true;
                label2.Enabled = true;
                ASSEMBLER_STEP.Enabled = true;
            }

            BASIC_UPDATE();
        }
        else if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.disassembler");

            SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            label1.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            label2.Enabled = false;
            ASSEMBLER_STEP.Enabled = false;

            DISASSEMBLER_UPDATE();
        }
    }

    void UPDATE_BUTTONClick(object sender, EventArgs e)
    {
        if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            DISASSEMBLER_UPDATE();
        }
        else if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            BASIC_UPDATE();
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            HEXDUMP_UPDATE();
        }
    }
    #endregion

    #region-   DOCUMENT OPTIONS GROUP BOX EVENTS   -
    void YUSCII_CODE_TABLE_CHECKBOXCheckedChanged(object sender, EventArgs e)
    {
        ASSEMBLER_IMPORT_DOCUMENT.RefreshLiveSyntaxCheck();

        if (ASSEMBLER_IMPORT_DOCUMENT.Text != string.Empty)
        {
            if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
            {
                DISASSEMBLER_UPDATE();
            }
            else if (ASSEMBLER_BASIC_BUTTON.Checked)
            {
                BASIC_UPDATE();
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
            {
                HEXDUMP_UPDATE();
            }
        }
    }

    void ASSEMBLER_SET_LINE_NUMBERSCheckedChanged(object sender, EventArgs e)
    {
        if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
        {
            label1.Enabled = true;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = true;
            label2.Enabled = true;
            ASSEMBLER_STEP.Enabled = true;
        }
        else
        {
            label1.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            label2.Enabled = false;
            ASSEMBLER_STEP.Enabled = false;
        }

        BASIC_UPDATE();
    }

    void FIRST_LINE_NUMBERValueChanged(object sender, EventArgs e)
    {
        BASIC_UPDATE();
    }

    void STEPValueChanged(object sender, EventArgs e)
    {
        BASIC_UPDATE();
    }
    #endregion

    #region-   I/O   -
    private void UPLOAD_TO_EMULATORClick(object sender, EventArgs e)
    {
        UploadActiveTabToEmulator(autoStart: true, enterBasic: true);
    }

    void SAVE_EXPORT_DOCUMENTClick(object sender, EventArgs e)
    {
        string outputSuffix = "txt";
        if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            outputSuffix = "disassembler.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO DISASSEMBLER", "Dokument", outputSuffix,
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.dasm"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_dasm"));
        }
        else if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
            {
                outputSuffix = "basic.txt";
                DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                    SAVE_DIALOG, "ORAO BASIC", "Dokument", outputSuffix,
                    LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic"),
                    LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic"));
            }
            else
            {
                outputSuffix = "osnovni.txt";
                DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                    SAVE_DIALOG, "ORAO OSNOVNI", "Dokument", outputSuffix,
                    LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src"),
                    LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src"));
            }
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            outputSuffix = "hexdump.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO HEXDUMP", "Dokument", outputSuffix,
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump"));
        }

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, outputSuffix);
        if (outputPath != null)
        {
            File.WriteAllLines(outputPath, ASSEMBLER_EXPORT_DOCUMENT.Lines, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
        }
    }

    void SAVE_ASSEMBLER_DOCUMENTClick(object sender, EventArgs e)
    {
        DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
            SAVE_DIALOG,
            "ORAO ASSEMBLER",
            "Dokument",
            "assembler.txt",
            LOCALIZATION_HELPER.GetString("mf.asm.filter_txt"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm"));

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, "assembler.txt");

        if (outputPath != null && ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            string text = YUSCII_HELPER.ConvertToYuscii(ASSEMBLER_IMPORT_DOCUMENT.Text);
            File.WriteAllText(outputPath, text, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
        }
        else if (outputPath != null)
        {
            File.WriteAllLines(outputPath, ASSEMBLER_IMPORT_DOCUMENT.Lines, Encoding.UTF8);
        }
    }

    void LOAD_ASSEMBLER_DOCUMENTClick(object sender, EventArgs e)
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;


        LOAD_DIALOG.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO ASSEMBLER");
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "assembler.txt";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_txt");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_asm");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;
        LOAD_DIALOG.Multiselect = false;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK && ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            string Text = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

            // Zameni YUSCII karaktere
            Text = YUSCII_HELPER.ConvertFromYuscii(Text);


            ASSEMBLER_IMPORT_DOCUMENT.Text = Text;
        }
        else if (result == DialogResult.OK)
        {
            ASSEMBLER_IMPORT_DOCUMENT.Lines = File.ReadAllLines(LOAD_DIALOG.FileName, Encoding.UTF8);
        }
    }

    void SAVE_TAP_DOCUMENTClick(object sender, EventArgs e)
    {
        if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            bool OK = DISASSEMBLER_UPDATE();

            if (OK)
            {
                CREATE_HEXDUMP_DOCUMENT();

                if (HEXDUMP.Lines.Length > RAM)
                {
                    MessageBox.Show(
                        $"Program je veći od dostupne RAM memorije računara ORAO ({HEXDUMP.Lines.Length} > {RAM} bajtova).",
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else if (HEXDUMP.Text != string.Empty)
                {
                    CREATE_ASSEMBLER_TAP();
                }
            }
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            bool OK = HEXDUMP_UPDATE();

            if (OK && HEXDUMP.Lines.Length > RAM)
            {
                MessageBox.Show(
                    $"Program je veći od dostupne RAM memorije računara ORAO ({HEXDUMP.Lines.Length} > {RAM} bajtova).",
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (OK && HEXDUMP.Text != string.Empty)
            {
                CREATE_ASSEMBLER_TAP();
            }
        }
        else if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            bool OK = string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text)
                ? BASIC_UPDATE()
                : true;

            if (OK && ASSEMBLER_EXPORT_DOCUMENT.Text.Length > RAM)
            {
                MessageBox.Show(
                    $"BASIC program je veći od dostupne RAM memorije računara ORAO ({ASSEMBLER_EXPORT_DOCUMENT.Text.Length} > {RAM} znakova).\n\nZa velike asemblerske programe koristite izvoz preko DISASSEMBLER ili HEX DUMP opcije.",
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else if (OK && !string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text))
            {
                CREATE_BASIC_TAP();
            }
        }
    }

    void CREATE_ASSEMBLER_TAP()
    {
        if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            return;
        }

        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.asm.filter_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            beforeCreate: null,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void CREATE_BASIC_TAP()
    {
        if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            return;
        }

        if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            return;
        }

        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "basic.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_bas_tap"),
            ".basic.tap",
            beforeCreate: null,
            programName => new BASIC_TAP().TAP(ASSEMBLER_EXPORT_DOCUMENT.Text, programName));
    }
    #endregion
    #endregion

}
