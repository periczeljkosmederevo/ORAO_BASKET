using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET;

public partial class MainForm
{
    //
    //
    //
    #region-   BASIC   -

    #region-   SET BASIC PROGRAM LINE NUMBERS   -
    bool Numeriši_Osnovni_Dokument()
    {
        var numerator = new BASIC_LINE_NUMERATOR();
        BasicNumberingResult result = numerator.Numeriši_Sa_Proverom(
            Izvorni_Program.Lines,
            (int)Broj_Prve_Linije.Value,
            (int)Korak.Value,
            stripEmptyLines: true,
            checkDuplicateLabels: true,
            maxLineNumber: 63999);

        if (!result.Success)
        {
            MessageBoxIcon icon = result.ErrorKind == BasicNumberingErrorKind.DuplicateLabel
                ? MessageBoxIcon.Warning
                : MessageBoxIcon.Error;

            MessageBox.Show(result.ErrorMessage,
                            result.ErrorTitle,
                            MessageBoxButtons.OK,
                            icon);
            return false;
        }

        Numerisani_Program.Lines = result.Lines;

        foreach (string unusedLabel in result.UnusedLabels)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.bas_unused_label", unusedLabel),
                            LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }

        return true;
    }

    bool Kopiraj_Osnovni_Dokument()
    {
        bool OK = true;

        // Kopiraj Izvorni Program, bez praznih redova
        var kopijaLista = new List<string>(Izvorni_Program.Lines.Length);
        foreach (var element in Izvorni_Program.Lines)
        {
            string linija = element.Trim();
            if (linija != string.Empty)
            {
                kopijaLista.Add(linija);
            }
        }

        Numerisani_Program.Lines = kopijaLista.ToArray();

        return OK;
    }
    #endregion

    #region-   Syntax check   -
    //
    // Sintaksna provera se zasniva na gramatičkim pravilima za
    // ORAO BASIC verzija 103 (ROM 13: BAS13.ROM + CRT13.ROM),
    // implementiranim u samostalnom C# parseru ORAO_BASIC_PARSER.
    //
    // Podržana su dva režima provere:
    // 1. OsnovniDokument – nenumerisani kod sa :LABEL: oznakama
    //    za potrebe ORAO BASIC tekst procesora.
    // 2. FinalniDokument – strogo numerisani ORAO BASIC ROM 13 kod.
    //
    bool Proveri_Sintaksu_Numerisanog_Dokumenta()
    {
        Refresh();

        bool OK = true;

        int maxLineLength = Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked
                ? (int)Maksimalno_Karaktera_Finalni_Dokument.Value
                : 0;

        BasicParseResult result = Basic_Parser.ParseProgram(Numerisani_Program.Text,
                                                                BasicParseMode.FinalniDokument,
                                                                maxLineLength);

        if (!result.IsValid)
        {
            int line = Math.Min(result.ErrorLine, Math.Max(0, Numerisani_Program.Lines.Length - 1));
            int f = Numerisani_Program.GetFirstCharIndexFromLine(line);
            int j = (int)Broj_Prve_Linije.Value;
            int k = (int)Korak.Value;

            Numerisani_Program.Select(f + result.ErrorColumn, 1);

            MessageBox.Show(
                LOCALIZATION_HELPER.GetString("mf.msg.bas_syntax_err", j + result.ErrorLine * k, result.ErrorMessage),
                LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            OK = false;
        }

        return OK;
    }
    #endregion

    #region-   Program code compression   -
    void Erase_Space_Characters()
    {
        string source = Numerisani_Program.Text;
        var sb = new StringBuilder(source.Length);
        bool outsideQuotes = true;

        foreach (char ch in source)
        {
            if (ch == '"')
                outsideQuotes = !outsideQuotes;

            if (!outsideQuotes || ch != ' ')
                sb.Append(ch);
        }

        Numerisani_Program.Clear();
        Numerisani_Program.Text = sb.ToString();
    }

    void Erase_REM()
    {
        string[] lines = Numerisani_Program.Lines;
        var output = new string[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            int remIndex = FindRemKeywordOutsideQuotes(line);
            output[i] = remIndex >= 0 ? line.Substring(0, remIndex) + ":" : line;
        }

        Numerisani_Program.Clear();
        Numerisani_Program.Lines = output;
    }

    private static int FindRemKeywordOutsideQuotes(string line)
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

            if (!inQuotes &&
                line[i] == 'R' && line[i + 1] == 'E' && line[i + 2] == 'M')
            {
                bool leftOk = i == 0 || !char.IsLetter(line[i - 1]);
                bool rightOk = (i + 3) >= line.Length || !char.IsLetterOrDigit(line[i + 3]);
                if (leftOk && rightOk)
                    return i;
            }
        }
        return -1;
    }
    #endregion

    #region -   I/O  methods  -
    void Učitaj_Osnovni_Dokument()
    {
        Učitaj_Dokument_Dijalog.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO OSNOVNI");
        Učitaj_Dokument_Dijalog.FileName = " Izaberite dokument";
        Učitaj_Dokument_Dijalog.DefaultExt = ".osnovni.txt";
        Učitaj_Dokument_Dijalog.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
        Učitaj_Dokument_Dijalog.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_load_src");
        Učitaj_Dokument_Dijalog.Multiselect = false;
        Učitaj_Dokument_Dijalog.SupportMultiDottedExtensions = true;
        Učitaj_Dokument_Dijalog.RestoreDirectory = true;

        DialogResult OK = Učitaj_Dokument_Dijalog.ShowDialog();

        if (OK == DialogResult.OK)
        {
            string Putanja_Dokumenta = Učitaj_Dokument_Dijalog.FileName;
            Izvorni_Program.Clear();
            Izvorni_Program.Lines = File.ReadAllLines(Putanja_Dokumenta);
        }
    }

    void Snimi_Osnovni_Dokument()
    {
        SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO OSNOVNI");
        SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite dokument";
        SNIMI_DOKUMENT_DIJALOG.DefaultExt = ".osnovni.txt";
        SNIMI_DOKUMENT_DIJALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
        SNIMI_DOKUMENT_DIJALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_save_src");
        SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
        SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;

        DialogResult OK = SNIMI_DOKUMENT_DIJALOG.ShowDialog();

        if (OK == DialogResult.OK)
        {
            string Putanja_Dokumenta = SNIMI_DOKUMENT_DIJALOG.FileName;

            File.WriteAllLines(Putanja_Dokumenta, Izvorni_Program.Lines);
        }
    }

    void Uvezi_Numerisani_Dokument()
    {
        Učitaj_Dokument_Dijalog.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO OSNOVNI");
        Učitaj_Dokument_Dijalog.FileName = "";
        Učitaj_Dokument_Dijalog.DefaultExt = ".txt";
        Učitaj_Dokument_Dijalog.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_import_num");
        Učitaj_Dokument_Dijalog.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_import_num");
        Učitaj_Dokument_Dijalog.Multiselect = false;
        Učitaj_Dokument_Dijalog.SupportMultiDottedExtensions = true;
        Učitaj_Dokument_Dijalog.RestoreDirectory = true;

        if (Učitaj_Dokument_Dijalog.ShowDialog() != DialogResult.OK)
            return;

        string[] rawLines;
        if (BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;
            rawLines = File.ReadAllLines(Učitaj_Dokument_Dijalog.FileName, YUSCII);

            /* Obrnuto YU ASCII mapiranje za ORAO
             * (redosled mora biti obrnut od Snimi_Numerisani_Dokument:
             *  prvo ^ -> Š, pa tek na kraju ` -> ^)
             */
            for (int i = 0; i < rawLines.Length; i++)
            {
                rawLines[i] = YUSCII_HELPER.ConvertFromYuscii(rawLines[i]);
            }
        }
        else
        {
            rawLines = File.ReadAllLines(Učitaj_Dokument_Dijalog.FileName);
        }

        var denumerator = new BASIC_LINE_DENUMERATOR();
        var result = denumerator.Denumeriši(rawLines, useSequentialLabels: true);

        Izvorni_Program.Clear();
        Izvorni_Program.Lines = result.Lines;

        if (result.MissingTargets.Count > 0 || result.DynamicJumps.Count > 0)
        {
            var sb = new StringBuilder();
            sb.AppendLine(LOCALIZATION_HELPER.GetString("mf.msg.bas_import_notes"));
            if (result.MissingTargets.Count > 0)
                sb.AppendLine(LOCALIZATION_HELPER.GetString("mf.msg.bas_import_missing_targets", string.Join(", ", result.MissingTargets)));
            if (result.DynamicJumps.Count > 0)
                sb.AppendLine(LOCALIZATION_HELPER.GetString("mf.msg.bas_import_dynamic_jumps", string.Join(", ", result.DynamicJumps)));

            MessageBox.Show(sb.ToString(), LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_import_num"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    void Snimi_Numerisani_Dokument()
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO BASIC");
        SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite dokument";
        SNIMI_DOKUMENT_DIJALOG.DefaultExt = ".basic.txt";
        SNIMI_DOKUMENT_DIJALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic");
        SNIMI_DOKUMENT_DIJALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_save_num");
        SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
        SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;

        DialogResult OK = SNIMI_DOKUMENT_DIJALOG.ShowDialog();

        if (OK == DialogResult.OK)
        {
            // Numeriši linije osnovnog dokumenta
            Numeriši_Osnovni_Dokument();

            string Putanja_Dokumenta = SNIMI_DOKUMENT_DIJALOG.FileName;

            if (BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                /* YU ASCII za ORAO
                 * [ { ] } \ | ^ ~ _ 
                 * Č č Đ đ Ć ć Š š Ž ž
                 */
                string yusciiText = YUSCII_HELPER.ConvertToYuscii(Numerisani_Program.Text);
                string[] yusciiLines = yusciiText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                File.WriteAllLines(Putanja_Dokumenta, yusciiLines, YUSCII);
            }
            else
                File.WriteAllLines(Putanja_Dokumenta, Numerisani_Program.Lines);
        }
    }
    #endregion

    #region-   Conversion methods   -
    void Izvezi_U_TAP_Dokument_OpcijaClick(object sender, EventArgs e)
    {
        if (!Numeriši_Linije.Checked)
        {
            MessageBox.Show(
                LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        if (!Numeriši_Osnovni_Dokument() || string.IsNullOrWhiteSpace(Numerisani_Program.Text))
            return;

        if (BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

            /* YU ASCII za ORAO
             * [ { ] } \ | ^ ~ _ 
             * Č č Đ đ Ć ć Š š Ž ž
             */
            string yusciiText = YUSCII_HELPER.ConvertToYuscii(Numerisani_Program.Text);

            //
            // Snimi osnovni i finalni basic dokument
            //
            #region
            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO TEMP");
            SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite naziv novih dokumenta";
            SNIMI_DOKUMENT_DIJALOG.DefaultExt = "txt";
            SNIMI_DOKUMENT_DIJALOG.Filter = LOCALIZATION_HELPER.GetString("mf.bas.filter_txt");
            SNIMI_DOKUMENT_DIJALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_save_both");
            SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
            SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;

            DialogResult basic = SNIMI_DOKUMENT_DIJALOG.ShowDialog();

            if (basic == DialogResult.OK)
            {
                string Putanja_Dokumenta = Path.ChangeExtension(SNIMI_DOKUMENT_DIJALOG.FileName, null);

                // Snimi Osnovni dokument
                File.WriteAllLines(Putanja_Dokumenta + ".osnovni.txt", Izvorni_Program.Lines);

                // Snimi Finalni dokument
                File.WriteAllLines(Putanja_Dokumenta + ".basic.txt", yusciiText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None), YUSCII);
            }
            #endregion

            //
            // Kreiraj i snimi TAP dokument
            //
            #region
            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Path.Combine(Directory.GetCurrentDirectory(), "ORAO TAP");
            SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite naziv TAP dokumenta";
            SNIMI_DOKUMENT_DIJALOG.DefaultExt = "basic.tap";
            SNIMI_DOKUMENT_DIJALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap");
            SNIMI_DOKUMENT_DIJALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_save_tap");
            SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
            SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;

            bool OK = false;
            while (!OK)
            {
                DialogResult tap = SNIMI_DOKUMENT_DIJALOG.ShowDialog();

                if (tap == DialogResult.OK)
                {
                    string Putanja_Dokumenta = SNIMI_DOKUMENT_DIJALOG.FileName;

                    // Putanja fascikle i osnovni naziv dokumenta
                    (string Fascikla, string Naziv_Dokumenta) = DOCUMENT_EXPORT_HELPER.SplitFolderAndBaseName(Putanja_Dokumenta);
                    string Naziv_Programa = Naziv_Dokumenta;

                    //
                    // Promeni slova
                    //
                    if (FILE_NAME_HELPER.TryPrepareTapNames(Naziv_Dokumenta, out Naziv_Programa, out Naziv_Dokumenta))
                    {

                        BASIC_TAP Create = new BASIC_TAP();

                        string TAP = Create.TAP( yusciiText, Naziv_Programa );

                        Putanja_Dokumenta = Fascikla + Naziv_Dokumenta + ".basic.tap";

                        File.WriteAllText(Putanja_Dokumenta, TAP, YUSCII);

                        OK = true;

                        SNIMI_DOKUMENT_DIJALOG.Reset();
                    }
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.tap_name_max10"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        OK = false;
                    }
                }
                else
                {
                    OK = true;
                }
            }
            #endregion
        }
        else
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.bas_yuscii_tab"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
        }
    }
    #endregion

    #region-   Menu events   -
    void Snimi_Osnovni_Dokument_OpcijaClick(object sender, EventArgs e)
    {
        Snimi_Osnovni_Dokument();
    }

    void Učitaj_Osnovni_Dokument_OpcijaClick(object sender, EventArgs e)
    {
        Učitaj_Osnovni_Dokument();
    }

    void Snimi_Numerisani_Dokument_OpcijaClick(object sender, EventArgs e)
    {
        Snimi_Numerisani_Dokument();
    }

    void Uvezi_Finalni_Dokument_OpcijaClick(object sender, EventArgs e)
    {
        Uvezi_Numerisani_Dokument();
    }

    private void Učitaj_i_Pokreni_u_Emulatoru_Opcija_Click(object sender, EventArgs e)
    {
        RunBasicInEmulator(autoStart: true);
    }

    private void Učitaj_U_Emulator_Opcija_Click(object sender, EventArgs e)
    {
        RunBasicInEmulator(autoStart: false);
    }
    #endregion

    #region-   Osnovni dokument events   -
    void Osnovni_DokumentKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            Izvorni_Program.SelectAll();
        }
    }

    void Osnovni_DokumentKeyPress(object sender, KeyPressEventArgs e)
    {
        // Provera dužine linije se sada radi kroz živu proveru sintakse u OraoCodeEditor.
    }
    #endregion

    #region-   Finalni dokument events   -
    void Numerisani_ProgramKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            Numerisani_Program.SelectAll();
        }
    }

    void Numerisani_ProgramKeyPress(object sender, KeyPressEventArgs e)
    {
        // Provera dužine linije se sada radi kroz proveru sintakse.
    }
    #endregion

    #region-   Basic tab events   -
    void BASIC_TABSelecting(object sender, TabControlCancelEventArgs e)
    {
        bool OK = true;
        if (BASIC_TAB.SelectedIndex == 1)
        {
            if (OK)
            {
                if (Numeriši_Linije.Checked)
                    OK = Numeriši_Osnovni_Dokument();
                else
                    OK = Kopiraj_Osnovni_Dokument();
                if (OK)
                {
                    if (OK && Proveri_Sintaksu_Finalnog_Dokumenta.Checked)
                    {
                        OK = Proveri_Sintaksu_Numerisanog_Dokumenta();
                    }

                    if (OK)
                    {
                        int B = Numerisani_Program.Text.Length;

                        if (Ukloni_REM_Komentare.Checked)
                            Erase_REM();

                        if (Ukloni_Space_Karaktere.Checked)
                            Erase_Space_Characters();

                        B -= Numerisani_Program.Text.Length;
                        if (B > 0)
                            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.bas_compressed", B),
                                            LOCALIZATION_HELPER.GetString("mf.caption.compression"),
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                    }
                    // Provera dužine linije je sada sastavni deo Proveri_Sintaksu_Numerisanog_Dokumenta().

                    if (OK && Numeriši_Linije.Checked)
                    {
                        Učitaj_U_Emulator_Opcija.Visible = true;
                        toolStripSeparator12.Visible = true;

                        Učitaj_i_Pokreni_u_Emulatoru_Opcija.Visible = true;
                        toolStripSeparator13.Visible = true;
                    }
                    else
                    {
                        Učitaj_U_Emulator_Opcija.Visible = false;
                        toolStripSeparator12.Visible = false;

                        Učitaj_i_Pokreni_u_Emulatoru_Opcija.Visible = false;
                        toolStripSeparator13.Visible = false;
                    }

                }
                else
                    BASIC_TAB.SelectedIndex = 0;
            }
            else
                BASIC_TAB.SelectedIndex = 0;
        }
    }

    void BASIC_TABSelectedIndexChanged(object sender, EventArgs e)
    {
        if (BASIC_TAB.SelectedIndex == 0)
        {
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Visible = false;
            toolStripSeparator13.Visible = false;
            Učitaj_U_Emulator_Opcija.Visible = false;
            toolStripSeparator12.Visible = false;
            Izvezi_U_TAP_Dokument_Opcija.Visible = false;
            toolStripSeparator4.Visible = false;
            Kreiraj_WAV_Opcija.Visible = false;
            toolStripSeparator13.Visible = false;
            Učitaj_Osnovni_Dokument_Opcija.Visible = true;
            Snimi_Osnovni_Dokument_Opcija.Visible = true;
            Snimi_Finalni_Dokument_Opcija.Visible = false;
            toolStripSeparator22.Visible = true;
            Uvezi_Finalni_Dokument_Opcija.Visible = true;

            Izvorni_Program.Select();
            Izvorni_Program.ScrollToCaret();
        }
        else if (BASIC_TAB.SelectedIndex == 1)
        {
            Izvezi_U_TAP_Dokument_Opcija.Visible = true;
            toolStripSeparator4.Visible = true;
            Kreiraj_WAV_Opcija.Visible = true;
            toolStripSeparator13.Visible = true;
            Učitaj_Osnovni_Dokument_Opcija.Visible = false;
            Snimi_Osnovni_Dokument_Opcija.Visible = false;
            Snimi_Finalni_Dokument_Opcija.Visible = true;
            toolStripSeparator22.Visible = false;
            Uvezi_Finalni_Dokument_Opcija.Visible = false;

            Numerisani_Program.Select();
            Numerisani_Program.ScrollToCaret();
        }
    }

    private void Proveri_Sintaksu_Osnovnog_Dokumenta_CheckedChanged(object sender, EventArgs e)
    {
        Izvorni_Program.EnableLiveSyntaxCheck = Proveri_Sintaksu_Osnovnog_Dokumenta.Checked;
    }

    private void Proveri_Sintaksu_Finalnog_Dokumenta_CheckedChanged(object sender, EventArgs e)
    {
        Numerisani_Program.EnableLiveSyntaxCheck = Proveri_Sintaksu_Finalnog_Dokumenta.Checked;
    }

    #endregion

    #endregion

}
