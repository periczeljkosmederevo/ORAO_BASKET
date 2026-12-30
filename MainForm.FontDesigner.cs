using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.CONVERTERS.FONT;
using ORAO_BASKET.HELPERS;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;

namespace ORAO_BASKET;

public partial class MainForm
{
    //
    //
    #region-   FONT DESIGNER   -
    void Initialize_Letter()
    {

        Letter_Pencil = new Pen(Color.Gray, 1.0f);

        Letter_Brush = new SolidBrush(Color.White);

        Letter_Edges = new SolidBrush(Color.Pink);

        Letter_Rubber = new SolidBrush(Color.Black);

        Letter_Pencil_Rubber = new Color();
        Letter_Pencil_Rubber = Color.Black;

        Letter_Table_Height = LETTER.Height - 1;
        Letter_Table_Width = LETTER.Width - 1;


        //
        // Obriši znak
        //
        PIXEL_GRID_HELPER.EnableDoubleBuffer(LETTER);
        LETTER.BackColor = Letter_Pencil_Rubber;

        //
        // Inicijalizuj bitove znaka
        //
        int x = 0;
        int y = 0;
        for (x = 0; x < 8; x++)
        {
            for (y = 0; y < 8; y++)
            {
                //
                // -1 prazna ćelija (bit = 0)
                //  1 popunjena ćelija (bit = 1)
                //
                Letter_Bits[x, y] = -1;
            }
        }

        Letter_start_X = 0;
        Letter_start_Y = 0;

        Letter_end_X = 0;
        Letter_end_Y = 0;

        Letter_delta_X = 0;
        Letter_delta_Y = 0;

        //
        // Inicijalizuj kopiju bitova znaka
        //
        x = 0;
        y = 0;
        for (x = 0; x < 8; x++)
        {
            for (y = 0; y < 8; y++)
            {
                //
                // -1 prazna ćelija (bit = 0)
                //  1 popunjena ćelija (bit = 1)
                //
                Letter_Bits_S[x, y] = -1;
                Letter_Bits_E[x, y] = -1;
            }
        }

        Letter_Drawing_Option = "Point";

        FONT_Start_Address = FONT_ASSEMBLER_DECIMAL_ADDRESS.Value.ToString();

        REDRAW_LETTER();

        UPDATE_LETTER_PREVIEW_IMAGE();


    }

    void Initialize_Font()
    {
        //
        // Inicijalizuj bitove fonta
        //
        int x = 0;
        int y = 0;
        for (y = 0; y < 256; y++)
        {
            for (x = 0; x < 8; x++)
            {
                //
                // -1 prazna ćelija (bit = 0)
                //  1 popunjena ćelija (bit = 1)
                //
                Font_Bits[x, y] = -1;
            }
        }

        REDRAW_FONT_BITS();

        //
        // Brojač znakova fonta
        //
        // Slobodna pozicija znaka unutar
        // tabele fonta
        //
        Font_Letter_Counter = 0;
    }

    void REDRAW_FONT_BITS()
    {
        // Brzo iscrtavanje Font_Preview (8x256) preko zajedničkog LockBits helpera
        MONO_BITMAP_HELPER.RenderIntGridToBitmap(Font_Preview, Font_Bits, 8, 256);

        // Brzo iscrtavanje trake slova FONT_LETTERS (256x8) preko LockBits
        Bitmap b = new Bitmap(256, 8, PixelFormat.Format32bppArgb);
        var stripRect = new Rectangle(0, 0, 256, 8);
        BitmapData stripData = b.LockBits(stripRect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        try
        {
            int stride = stripData.Stride;
            byte[] buffer = new byte[stride * 8];
            for (int y = 0; y < 256; y++)
            {
                int charIndex = y >> 3;
                int j = y & 7;
                int baseX = charIndex << 3;
                int rowOffset = j * stride;
                for (int x = 0; x < 8; x++)
                {
                    byte v = Font_Bits[x, y] == 1 ? (byte)255 : (byte)0;
                    int idx = rowOffset + (baseX + x) * 4;
                    buffer[idx] = v;
                    buffer[idx + 1] = v;
                    buffer[idx + 2] = v;
                    buffer[idx + 3] = 255;
                }
            }
            Marshal.Copy(buffer, 0, stripData.Scan0, buffer.Length);
        }
        finally
        {
            b.UnlockBits(stripData);
        }

        Image? oldImage = FONT_LETTERS.Image;
        FONT_LETTERS.Image = b;
        oldImage?.Dispose();
    }

    void FONT_EXPORT_DOCUMENTKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            FONT_EXPORT_DOCUMENT.SelectAll();
        }
    }


    #region-   Font events   -
    void FONT_UPPER_CASECheckedChanged(object sender, EventArgs e)
    {
        FONT_Character_Set = "Upper case";

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_LOWER_CASECheckedChanged(object sender, EventArgs e)
    {
        FONT_Character_Set = "Lower case";

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_SPECIAL_CHARCheckedChanged(object sender, EventArgs e)
    {
        FONT_Character_Set = "Special char";

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    #endregion

    #region-   LETTER events   -
    void LETTER_DRAWING_OPTIONSItemClicked(object sender, ToolStripItemClickedEventArgs e)
    {
        string newOption = null;

        if (e.ClickedItem == LETTER_Point)
            newOption = "Point";
        else if (e.ClickedItem == LETTER_Line)
            newOption = "Line";
        else if (e.ClickedItem == LETTER_Rectangle)
            newOption = "Rectangle";
        else if (e.ClickedItem == LETTER_Filled_Rectangle)
            newOption = "Filled Rectangle";
        else if (e.ClickedItem == LETTER_Fill_Area)
            newOption = "Fill Area";
        else if (e.ClickedItem == LETTER_Ruber)
            newOption = "Rubber";

        if (newOption == null)
            return;

        LETTER_Point.Checked = (newOption == "Point");
        LETTER_Line.Checked = (newOption == "Line");
        LETTER_Rectangle.Checked = (newOption == "Rectangle");
        LETTER_Filled_Rectangle.Checked = (newOption == "Filled Rectangle");
        LETTER_Fill_Area.Checked = (newOption == "Fill Area");
        LETTER_Ruber.Checked = (newOption == "Rubber");

        Letter_Drawing_Option = newOption;
    }

    void LETTERMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Letter_start_X = e.X / 30;
            Letter_start_Y = e.Y / 30;

            Letter_end_X = e.X / 30;
            Letter_end_Y = e.Y / 30;

            if (Letter_start_X > 7)
                Letter_start_X = 7;
            if (Letter_start_Y > 7)
                Letter_start_Y = 7;
            if (Letter_start_X < 0)
                Letter_start_X = 0;
            if (Letter_start_Y < 0)
                Letter_start_Y = 0;

            Letter_delta = 0;
            Letter_delta_X = 0;
            Letter_delta_Y = 0;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Letter_Bits_S[i, j] = Letter_Bits[i, j];
                    Letter_Bits_E[i, j] = Letter_Bits[i, j];
                }
            }

            UPDATE_LETTER_BITS_EDGES();

            Letter_Bits = Letter_Bits_E;

            REDRAW_LETTER();
        }
    }

    void LETTERMouseMove(object sender, MouseEventArgs e)
    {

        if (e.Button == MouseButtons.Left)
        {
            Letter_end_X = e.X / 30;
            Letter_end_Y = e.Y / 30;

            if (Letter_end_X > 7)
                Letter_end_X = 7;
            if (Letter_end_Y > 7)
                Letter_end_Y = 7;

            if (Letter_end_X < 0)
                Letter_end_X = 0;
            if (Letter_end_Y < 0)
                Letter_end_Y = 0;

            Letter_delta = 0;
            if (Math.Abs(Letter_start_X - Letter_end_X) - Letter_delta_X != 0 ||
               Math.Abs(Letter_start_Y - Letter_end_Y) - Letter_delta_Y != 0)
            {
                Letter_delta_X = Math.Abs(Letter_start_X - Letter_end_X);
                Letter_delta_Y = Math.Abs(Letter_start_Y - Letter_end_Y);
                Letter_delta = 1;
            }
            if (Letter_delta >= 0 && Letter_Drawing_Option != "Fill Area")
            {
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        Letter_Bits_E[i, j] = Letter_Bits_S[i, j];
                    }
                }


                UPDATE_LETTER_BITS_EDGES();

                Letter_Bits = Letter_Bits_E;

                REDRAW_LETTER();
            }

        }
    }

    void LETTERMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Letter_end_X = e.X / 30;
            Letter_end_Y = e.Y / 30;


            if (Letter_end_X > 7)
                Letter_end_X = 7;
            if (Letter_end_Y > 7)
                Letter_end_Y = 7;

            if (Letter_end_X < 0)
                Letter_end_X = 0;
            if (Letter_end_Y < 0)
                Letter_end_Y = 0;

            if (LETTER_Inverse.Checked)
            {
                Letter_Bits = Letter_Bits_S;

                UPDATE_LETTER_BITS();
                REDRAW_LETTER();
            }
            else
            {
                if (Letter_Drawing_Option == "Fill Area" && Letter_Bits_S[Letter_start_X, Letter_start_Y] == 1)
                {
                    Letter_Bits = Letter_Bits_S;
                    REDRAW_LETTER();
                }
                else
                {
                    UPDATE_LETTER_BITS_E();
                    Letter_Bits = Letter_Bits_E;
                    REDRAW_LETTER();
                }
            }

            UPDATE_LETTER_PREVIEW_IMAGE();

            UPDATE_FONT_EXPORT_DOCUMENT();
        }
    }


    void UPDATE_LETTER_BITS_EDGES()
    {
        PIXEL_GRID_HELPER.ApplyPreviewEdges(
            Letter_Bits_E, 8, Letter_Drawing_Option,
            Letter_start_X, Letter_start_Y, Letter_end_X, Letter_end_Y);
    }

    void UPDATE_LETTER_BITS_E()
    {
        PIXEL_GRID_HELPER.ApplyEdit(
            Letter_Bits_E, 8, Letter_Drawing_Option,
            Letter_start_X, Letter_start_Y, Letter_end_X, Letter_end_Y);
    }

    void UPDATE_LETTER_BITS()
    {
        PIXEL_GRID_HELPER.ApplyInvert(
            Letter_Bits, 8, Letter_Drawing_Option,
            Letter_start_X, Letter_start_Y, Letter_end_X, Letter_end_Y);
    }

    void REDRAW_LETTER()
    {
        LETTER.Invalidate();
    }

    void LETTERPaint(object sender, PaintEventArgs e)
    {
        PIXEL_GRID_HELPER.DrawGrid(
            e.Graphics,
            Letter_Bits,
            8,
            30,
            Letter_Table_Width,
            Letter_Table_Height,
            Letter_Pencil,
            Letter_Brush,
            Letter_Rubber,
            Letter_Edges);
    }

    void UPDATE_LETTER_PREVIEW_IMAGE()
    {
        MONO_BITMAP_HELPER.RenderIntGridToBitmap(Letter_Preview, Letter_Bits, 8, 8);
        LETTER_PREVIEW_IMAGE.Image = Letter_Preview;
    }
    #endregion

    #region-   FONT EXPORT DOCUMENT GROUP BOX EVENTS   -
    void FONT_HEXDUMP_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (FONT_HEXDUMP_BUTTON.Checked)
        {
            FONT_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");

            FONT_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");


            FONT_SET_LINE_NUMBERS.Enabled = false;
            label20.Enabled = false;
            FONT_FIRST_LINE_NUMBER.Enabled = false;
            label19.Enabled = false;
            FONT_STEP.Enabled = false;

            label17.Enabled = true;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label18.Enabled = true;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_FONT_EXPORT_DOCUMENT();
        }
    }

    void FONT_ASSEMBLER_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (FONT_ASSEMBLER_BUTTON.Checked)
        {
            FONT_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.asm_program");

            FONT_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            FONT_SET_LINE_NUMBERS.Enabled = false;
            label20.Enabled = false;
            FONT_FIRST_LINE_NUMBER.Enabled = false;
            label19.Enabled = false;
            FONT_STEP.Enabled = false;

            label17.Enabled = true;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label18.Enabled = true;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_FONT_EXPORT_DOCUMENT();
        }

    }

    void FONT_BASIC_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (FONT_BASIC_BUTTON.Checked)
        {
            FONT_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.basic_program");

            FONT_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");

            FONT_SET_LINE_NUMBERS.Enabled = true;
            if (FONT_SET_LINE_NUMBERS.Checked)
            {
                label20.Enabled = true;
                FONT_FIRST_LINE_NUMBER.Enabled = true;
                label19.Enabled = true;
                FONT_STEP.Enabled = true;
            }

            label18.Enabled = false;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            label17.Enabled = false;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;

            UPDATE_FONT_EXPORT_DOCUMENT();
        }
    }

    void FONT_UPDATE_BUTTONClick(object sender, EventArgs e)
    {
        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void UPDATE_FONT_EXPORT_DOCUMENT()
    {
        ConfigureExportCodeEditor(FONT_EXPORT_DOCUMENT, FONT_ASSEMBLER_BUTTON.Checked, FONT_BASIC_BUTTON.Checked);
        //
        // Kopiraj bitove fonta u niz bajtova fonta,
        //
        string Font_Bytes = string.Empty;

        if (FONT_Export_Document == "Letter")
            Font_Bytes = COPY_LETTER_BITS_TO_BYTES();
        else
            Font_Bytes = COPY_FONT_BITS_TO_BYTES();
        //
        // Ažuriraj izvozni dokument
        //

        //
        // Kreiraj Hexdump dokument
        //
        HEXDUMP.Clear();

        FONT_TO_HEXDUMP hd = new FONT_TO_HEXDUMP();

        HEXDUMP.Lines = hd.Convert_TO_HEXDUMP(Font_Bytes,
                                               FONT_Start_Address).Split('\n');
        ;


        //
        //
        //
        if (FONT_BASIC_BUTTON.Checked)
        {

            FONT_TO_BASIC b = new FONT_TO_BASIC();

            BASIC.Clear();

            BASIC.Lines = b.Convert_To_Basic(Font_Bytes,
                                             FONT_Export_Document,
                                             FONT_Character_Set).Split('\n');

            FONT_EXPORT_DOCUMENT.Lines = BASIC.Lines;

            if (FONT_SET_LINE_NUMBERS.Checked)
                SET_BASIC_PROGRAM_LINE_NUMBERS((int)FONT_FIRST_LINE_NUMBER.Value, (int)FONT_STEP.Value);

            FONT_EXPORT_DOCUMENT.Lines = BASIC.Lines;
        }
        else if (FONT_HEXDUMP_BUTTON.Checked)
        {
            FONT_EXPORT_DOCUMENT.Lines = HEXDUMP.Lines;
        }
        else if (FONT_ASSEMBLER_BUTTON.Checked)
        {
            ASSEMBLER.Clear();

            FONT_TO_ASSEMBLER a = new FONT_TO_ASSEMBLER();

            ASSEMBLER.Lines = a.Convert_TO_ASSEMBLER(Font_Bytes,
                                                     FONT_Start_Address).Split('\n');

            FONT_EXPORT_DOCUMENT.Lines = ASSEMBLER.Lines;
        }
    }

    string COPY_LETTER_BITS_TO_BYTES()
    {
        // Izračunaj bajt fonta iz bitova u obrnutom redosledu (ORAO LSB-first)
        var sb = new StringBuilder(32);

        for (int y = 0; y < 8; y++)
        {
            int value = 0;
            for (int x = 0; x < 8; x++)
            {
                if (Letter_Bits[x, y] == 1)
                    value |= 1 << x;
            }
            if (y > 0)
                sb.Append(',');
            sb.Append(value);
        }

        return sb.ToString();
    }

    string COPY_FONT_BITS_TO_BYTES()
    {
        // Izračunaj bajtove fonta iz bitova u obrnutom redosledu (ORAO LSB-first)
        var sb = new StringBuilder(1024);

        for (int y = 0; y < 256; y++)
        {
            int value = 0;
            for (int x = 0; x < 8; x++)
            {
                if (Font_Bits[x, y] == 1)
                    value |= 1 << x;
            }
            if (y > 0)
                sb.Append(',');
            sb.Append(value);
        }

        return sb.ToString();
    }
    #endregion


    #region-   FONT DOCUMENT OPTIONS GROUP BOX EVENTS   -
    void Letter_ButtonCheckedChanged(object sender, EventArgs e)
    {
        if (Letter_Button.Checked)
            FONT_Export_Document = "Letter";
        else
            FONT_Export_Document = "Font";

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_SET_LINE_NUMBERSCheckedChanged(object sender, EventArgs e)
    {
        if (FONT_SET_LINE_NUMBERS.Checked)
        {
            label20.Enabled = true;
            FONT_FIRST_LINE_NUMBER.Enabled = true;
            label19.Enabled = true;
            FONT_STEP.Enabled = true;
        }
        else
        {
            label20.Enabled = false;
            FONT_FIRST_LINE_NUMBER.Enabled = false;
            label19.Enabled = false;
            FONT_STEP.Enabled = false;
        }

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_FIRST_LINE_NUMBERValueChanged(object sender, EventArgs e)
    {
        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_STEPValueChanged(object sender, EventArgs e)
    {
        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_ASSEMBLER_DECIMAL_ADDRESSValueChanged(object sender, EventArgs e)
    {
        int Converted_FONT_Start_ADDRESS =
                (int)FONT_ASSEMBLER_DECIMAL_ADDRESS.Value;

        FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = string.Empty;

        FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text =
            Converted_FONT_Start_ADDRESS.ToString("X4");

        FONT_Start_Address = FONT_ASSEMBLER_DECIMAL_ADDRESS.Text;

        UPDATE_FONT_EXPORT_DOCUMENT();
    }

    void FONT_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return || e.KeyChar == (char)Keys.Enter)
        {
            if (int.TryParse(
                    FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text.Trim(),
                    System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out int parsedAddr))
            {
                int clamped = Math.Clamp(
                    parsedAddr,
                    (int)FONT_ASSEMBLER_DECIMAL_ADDRESS.Minimum,
                    (int)FONT_ASSEMBLER_DECIMAL_ADDRESS.Maximum);
                FONT_ASSEMBLER_DECIMAL_ADDRESS.Value = clamped;
                FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = clamped.ToString("X4");
                FONT_Start_Address = FONT_ASSEMBLER_DECIMAL_ADDRESS.Text;
            }
        }

        UPDATE_FONT_EXPORT_DOCUMENT();
    }
    #endregion

    #region-   I/O   -

    void LETTER_SAVEClick(object sender, EventArgs e)
    {
        SAVE_LETTER();
    }

    void LETTER_LOADClick(object sender, EventArgs e)
    {
        LOAD_LETTER();

        UPDATE_LETTER_PREVIEW_IMAGE();
    }


    void FONT_SAVE_EXPORT_DOCUMENTClick(object sender, EventArgs e)
    {
        string outputSuffix = "txt";
        if (FONT_BASIC_BUTTON.Checked)
        {
            if (FONT_SET_LINE_NUMBERS.Checked)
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
        else if (FONT_HEXDUMP_BUTTON.Checked)
        {
            outputSuffix = "hexdump.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO HEXDUMP", "Dokument", outputSuffix,
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump"));
        }
        else if (FONT_ASSEMBLER_BUTTON.Checked)
        {
            outputSuffix = "assembler.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO ASSEMBLER", "Dokument", outputSuffix,
                "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*",
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm"));
        }

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, outputSuffix);
        if (outputPath != null)
        {
            if (!FONT_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(FONT_EXPORT_DOCUMENT.Text))
                UPDATE_FONT_EXPORT_DOCUMENT();
            File.WriteAllLines(outputPath, FONT_EXPORT_DOCUMENT.Lines, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
        }
    }

    void FONT_SAVE_TAP_DOCUMENTClick(object sender, EventArgs e)
    {
        if (FONT_BASIC_BUTTON.Checked)
        {
            SAVE_FONT_BASIC_DOCUMENT();
        }
        else if (FONT_HEXDUMP_BUTTON.Checked)
        {
            SAVE_FONT_HEXDUMP_DOCUMENT();
        }
        else if (FONT_ASSEMBLER_BUTTON.Checked)
        {
            SAVE_FONT_ASSEMBLER_DOCUMENT();
        }
    }

    void SAVE_FONT_BASIC_DOCUMENT()
    {
        if (!FONT_SET_LINE_NUMBERS.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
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
            () => { if (string.IsNullOrWhiteSpace(FONT_EXPORT_DOCUMENT.Text)) UPDATE_FONT_EXPORT_DOCUMENT(); },
            programName => new BASIC_TAP().TAP(FONT_EXPORT_DOCUMENT.Text, programName));
    }

    void SAVE_FONT_HEXDUMP_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_FONT_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void SAVE_FONT_ASSEMBLER_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_FONT_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }



    void SAVE_LETTER()
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTERS";
        SAVE_DIALOG.FileName = "Slovo";
        SAVE_DIALOG.DefaultExt = "letter.txt";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_letter");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, "letter.txt");

        if (outputPath != null)
        {

            string Letter_Bytes = string.Empty;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Letter_Bytes += Letter_Bits[y, x].ToString() + ",";
                }
            }

            Letter_Bytes = Letter_Bytes.TrimEnd(',');

            File.WriteAllText(outputPath, Letter_Bytes, YUSCII);
        }

    }

    void LOAD_LETTER()
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTERS";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "letter.txt";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_letter");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            string Letter_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

            //
            // Konvertuj bajtove znaka u bitove
            //
            string[] SB = Letter_Bytes.Split( ',' );
            int i = 0;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Letter_Bits[y, x] = int.Parse(SB[i]);
                    i++;
                }
            }

            REDRAW_LETTER();

            UPDATE_LETTER_PREVIEW_IMAGE();

            UPDATE_FONT_EXPORT_DOCUMENT();
        }

    }

    void LETTER_SAVE_IMAGEClick(object sender, EventArgs e)
    {
        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTER IMAGES";
        SAVE_DIALOG.FileName = "Select document";
        SAVE_DIALOG.DefaultExt = "letter.bmp";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter_bmp");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_letter_bmp");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        DialogResult result = SAVE_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            Letter_Preview.Save(SAVE_DIALOG.FileName, ImageFormat.Bmp);
        }

    }

    void LETTER_LOAD_IMAGEClick(object sender, EventArgs e)
    {
        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTER IMAGES";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "letter.bmp";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter_bmp");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_letter_bmp");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            using var Import = new Bitmap(LOAD_DIALOG.FileName);


            MONO_BITMAP_HELPER.ReadBitmapToIntGrid(Import, Letter_Bits, 8, 8);

            UPDATE_LETTER_PREVIEW_IMAGE();

            REDRAW_LETTER();

            UPDATE_FONT_EXPORT_DOCUMENT();
        }
    }



    void FONT_I_O_LOAD_LETTERClick(object sender, EventArgs e)
    {
        if (Font_Letter_Counter < 32)
        {
            Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

            LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTERS";
            LOAD_DIALOG.FileName = "Select document";
            LOAD_DIALOG.DefaultExt = "letter.txt";
            LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter");
            LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_letter");
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            LOAD_DIALOG.RestoreDirectory = true;

            DialogResult result = LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                string Letter_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                //
                // Konvertuj bajtove znaka u bitove fonta
                //
                string[] SB = Letter_Bytes.Split( ',' );
                int i = 0;
                for (int x = 0; x < 8; x++)
                {
                    for (int y = 0; y < 8; y++)
                    {
                        Font_Bits[y, x + (Font_Letter_Counter * 8)] = int.Parse(SB[i]);
                        i++;
                    }
                }

                REDRAW_FONT_BITS();

                UPDATE_FONT_EXPORT_DOCUMENT();

                //
                //
                //
                Font_Letter_Counter++;
            }
        }
        else
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.font_limit_32"),
                            LOCALIZATION_HELPER.GetString("mf.caption.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    void FONT_I_O_ERASE_LETTERClick(object sender, EventArgs e)
    {
        if (Font_Letter_Counter > 0)
        {

            //
            //
            //
            Font_Letter_Counter--;

            //
            // Obriši bitove fonta
            //
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Font_Bits[y, x + (Font_Letter_Counter * 8)] = -1;
                }
            }

            REDRAW_FONT_BITS();

            UPDATE_FONT_EXPORT_DOCUMENT();



        }
        else
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.no_letter_erase"),
                            LOCALIZATION_HELPER.GetString("mf.caption.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    void FONT_I_O_ERASE_ALL_LETTERSClick(object sender, EventArgs e)
    {
        if (Font_Letter_Counter > 0)
        {

            Initialize_Font();

            REDRAW_FONT_BITS();

            UPDATE_FONT_EXPORT_DOCUMENT();

        }
        else
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.no_letter_erase"),
                            LOCALIZATION_HELPER.GetString("mf.caption.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }


    void FONT_I_O_SAVEClick(object sender, EventArgs e)
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONTS";
        SAVE_DIALOG.FileName = "Font";
        SAVE_DIALOG.DefaultExt = "font.txt";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.font");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_font");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, "font.txt");

        if (outputPath != null)
        {

            string Font_Bytes = string.Empty;
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Font_Bytes += Font_Bits[x, y].ToString() + ",";
                }
            }

            Font_Bytes = Font_Bytes.TrimEnd(',');

            File.WriteAllText(outputPath, Font_Bytes, YUSCII);
        }
    }

    void FONT_I_O_LOADClick(object sender, EventArgs e)
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONTS";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "font.txt";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.font");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_font");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            string Font_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

            //
            // Konvertuj bajtove fonta u bitove
            //
            string[] SB = Font_Bytes.Split( ',' );
            int[] B = new int[SB.Length];
            int i = 0;
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    B[i] = Font_Bits[x, y] = int.Parse(SB[i]);
                    i++;
                }
            }

            Font_Letter_Counter = 0;
            i--;
            while (i > -1 && B[i] == -1)
            {
                Font_Letter_Counter++;
                i--;
            }

            //
            //
            //
            Font_Letter_Counter = 32 - (Font_Letter_Counter / 64);


            REDRAW_FONT_BITS();

            UPDATE_FONT_EXPORT_DOCUMENT();
        }
    }

    void FONT_I_O_SAVE_IMAGEClick(object sender, EventArgs e)
    {
        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONT IMAGES";
        SAVE_DIALOG.FileName = "Select document";
        SAVE_DIALOG.DefaultExt = "font.bmp";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.font_bmp");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_font_bmp");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        DialogResult result = SAVE_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            Font_Preview.Save(SAVE_DIALOG.FileName, ImageFormat.Bmp);
        }

    }

    void FONT_I_O_LOAD_IMAGEClick(object sender, EventArgs e)
    {
        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONT IMAGES";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "font.bmp";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.font_bmp");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_font_bmp");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            using var Import = new Bitmap(LOAD_DIALOG.FileName);

            int[] B = new int[256 * 8];
            int i = 0;
            MONO_BITMAP_HELPER.ReadBitmapToIntGrid(Import, Font_Bits, 8, 256);
            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    B[i] = Font_Bits[x, y];
                    i++;
                }
            }

            //
            //
            //
            Font_Letter_Counter = 0;
            i--;
            while (i > -1 && B[i] == -1)
            {
                Font_Letter_Counter++;
                i--;
            }

            //
            //
            //
            Font_Letter_Counter = 32 - (Font_Letter_Counter / 64);

            REDRAW_FONT_BITS();

            UPDATE_FONT_EXPORT_DOCUMENT();


        }
    }
    #endregion

    #endregion

}
