using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.CONVERTERS.SPRITES;
using ORAO_BASKET.HELPERS;
using System.Drawing.Imaging;
using System.Text;

namespace ORAO_BASKET;

public partial class MainForm
{
    //
    //
    //
    #region-   SPRITE DESIGNER   -
    void Initialize_Sprite()
    {

        Sprite_Pencil = new Pen(Color.Gray, 1.0f);

        Sprite_Brush = new SolidBrush(Color.White);

        Sprite_Edges = new SolidBrush(Color.Pink);

        Sprite_Rubber = new SolidBrush(Color.Black);

        Sprite_Pencil_Rubber = new Color();
        Sprite_Pencil_Rubber = Color.Black;

        Sprite_Table_Height = SPRITE.Height - 1;
        Sprite_Table_Width = SPRITE.Width - 1;


        //
        // Obriši sprajt
        //
        PIXEL_GRID_HELPER.EnableDoubleBuffer(SPRITE);
        SPRITE.BackColor = Sprite_Pencil_Rubber;

        //
        // Inicijalizuj bitove sprajta
        //
        int x = 0;
        int y = 0;
        for (x = 0; x < 16; x++)
        {
            for (y = 0; y < 16; y++)
            {
                //
                // -1 prazna ćelija (bit = 0)
                //  1 popunjena ćelija (bit = 1)
                //
                Sprite_Bits[x, y] = -1;
            }
        }

        Sprite_start_X = 0;
        Sprite_start_Y = 0;

        Sprite_end_X = 0;
        Sprite_end_Y = 0;

        Sprite_delta_X = 0;
        Sprite_delta_Y = 0;

        //
        // Inicijalizuj kopiju bitova sprajta
        //
        x = 0;
        y = 0;
        for (x = 0; x < 16; x++)
        {
            for (y = 0; y < 16; y++)
            {
                //
                // -1 prazna ćelija (bit = 0)
                //  1 popunjena ćelija (bit = 1)
                //
                Sprite_Bits_S[x, y] = -1;
                Sprite_Bits_E[x, y] = -1;
            }
        }

        Sprite_Drawing_Option = "Point";

        SPRITE_Start_Address = SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value.ToString();

        REDRAW_SPRITE();
    }

    void SPRITE_EXPORT_DOCUMENTKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            SPRITE_EXPORT_DOCUMENT.SelectAll();
        }
    }


    #region-   SPRITE events   -
    void SPRITE_DRAWING_OPTIONSItemClicked(object sender, ToolStripItemClickedEventArgs e)
    {
        string newOption = null;

        if (e.ClickedItem == SPRITE_Point)
            newOption = "Point";
        else if (e.ClickedItem == SPRITE_Line)
            newOption = "Line";
        else if (e.ClickedItem == SPRITE_Rectangle)
            newOption = "Rectangle";
        else if (e.ClickedItem == SPRITE_Filled_Rectangle)
            newOption = "Filled Rectangle";
        else if (e.ClickedItem == SPRITE_Fill_Area)
            newOption = "Fill Area";
        else if (e.ClickedItem == SPRITE_Rubber)
            newOption = "Rubber";

        if (newOption == null)
            return;

        SPRITE_Point.Checked = (newOption == "Point");
        SPRITE_Line.Checked = (newOption == "Line");
        SPRITE_Rectangle.Checked = (newOption == "Rectangle");
        SPRITE_Filled_Rectangle.Checked = (newOption == "Filled Rectangle");
        SPRITE_Fill_Area.Checked = (newOption == "Fill Area");
        SPRITE_Rubber.Checked = (newOption == "Rubber");

        Sprite_Drawing_Option = newOption;
    }

    void SPRITEMouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Sprite_start_X = e.X / 30;
            Sprite_start_Y = e.Y / 30;

            Sprite_end_X = e.X / 30;
            Sprite_end_Y = e.Y / 30;

            if (Sprite_start_X > 15)
                Sprite_start_X = 15;
            if (Sprite_start_Y > 15)
                Sprite_start_Y = 15;
            if (Sprite_start_X < 0)
                Sprite_start_X = 0;
            if (Sprite_start_Y < 0)
                Sprite_start_Y = 0;

            Sprite_delta = 0;
            Sprite_delta_X = 0;
            Sprite_delta_Y = 0;

            for (int i = 0; i < 16; i++)
            {
                for (int j = 0; j < 16; j++)
                {
                    Sprite_Bits_S[i, j] = Sprite_Bits[i, j];
                    Sprite_Bits_E[i, j] = Sprite_Bits[i, j];
                }
            }

            UPDATE_SPRITE_BITS_EDGES();

            Sprite_Bits = Sprite_Bits_E;

            REDRAW_SPRITE();
        }
    }

    void SPRITEMouseMove(object sender, MouseEventArgs e)
    {

        if (e.Button == MouseButtons.Left)
        {
            Sprite_end_X = e.X / 30;
            Sprite_end_Y = e.Y / 30;

            if (Sprite_end_X > 15)
                Sprite_end_X = 15;
            if (Sprite_end_Y > 15)
                Sprite_end_Y = 15;

            if (Sprite_end_X < 0)
                Sprite_end_X = 0;
            if (Sprite_end_Y < 0)
                Sprite_end_Y = 0;

            Sprite_delta = 0;
            if (Math.Abs(Sprite_start_X - Sprite_end_X) - Sprite_delta_X != 0 ||
               Math.Abs(Sprite_start_Y - Sprite_end_Y) - Sprite_delta_Y != 0)
            {
                Sprite_delta_X = Math.Abs(Sprite_start_X - Sprite_end_X);
                Sprite_delta_Y = Math.Abs(Sprite_start_Y - Sprite_end_Y);
                Sprite_delta = 1;
            }
            if (Sprite_delta >= 0 && Sprite_Drawing_Option != "Fill Area")
            {
                for (int i = 0; i < 16; i++)
                {
                    for (int j = 0; j < 16; j++)
                    {
                        Sprite_Bits_E[i, j] = Sprite_Bits_S[i, j];
                    }
                }


                UPDATE_SPRITE_BITS_EDGES();

                Sprite_Bits = Sprite_Bits_E;

                REDRAW_SPRITE();
            }

        }
    }

    void SPRITEMouseUp(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Sprite_end_X = e.X / 30;
            Sprite_end_Y = e.Y / 30;


            if (Sprite_end_X > 15)
                Sprite_end_X = 15;
            if (Sprite_end_Y > 15)
                Sprite_end_Y = 15;

            if (Sprite_end_X < 0)
                Sprite_end_X = 0;
            if (Sprite_end_Y < 0)
                Sprite_end_Y = 0;

            if (SPRITE_Inverse.Checked)
            {
                Sprite_Bits = Sprite_Bits_S;

                UPDATE_SPRITE_BITS();
                REDRAW_SPRITE();
            }
            else
            {
                if (Sprite_Drawing_Option == "Fill Area" && Sprite_Bits_S[Sprite_start_X, Sprite_start_Y] == 1)
                {
                    Sprite_Bits = Sprite_Bits_S;
                    REDRAW_SPRITE();
                }
                else
                {
                    UPDATE_SPRITE_BITS_E();
                    Sprite_Bits = Sprite_Bits_E;
                    REDRAW_SPRITE();
                }
            }

            UPDATE_SPRITE_PREVIEW_IMAGE();

            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }
    }


    void UPDATE_SPRITE_BITS_EDGES()
    {
        PIXEL_GRID_HELPER.ApplyPreviewEdges(
            Sprite_Bits_E, 16, Sprite_Drawing_Option,
            Sprite_start_X, Sprite_start_Y, Sprite_end_X, Sprite_end_Y);
    }

    void UPDATE_SPRITE_BITS_E()
    {
        PIXEL_GRID_HELPER.ApplyEdit(
            Sprite_Bits_E, 16, Sprite_Drawing_Option,
            Sprite_start_X, Sprite_start_Y, Sprite_end_X, Sprite_end_Y);
    }

    void UPDATE_SPRITE_BITS()
    {
        PIXEL_GRID_HELPER.ApplyInvert(
            Sprite_Bits, 16, Sprite_Drawing_Option,
            Sprite_start_X, Sprite_start_Y, Sprite_end_X, Sprite_end_Y);
    }

    void REDRAW_SPRITE()
    {
        SPRITE.Invalidate();
    }

    void SPRITEPaint(object sender, PaintEventArgs e)
    {
        PIXEL_GRID_HELPER.DrawGrid(
            e.Graphics,
            Sprite_Bits,
            16,
            30,
            Sprite_Table_Width,
            Sprite_Table_Height,
            Sprite_Pencil,
            Sprite_Brush,
            Sprite_Rubber,
            Sprite_Edges);
    }

    void UPDATE_SPRITE_PREVIEW_IMAGE()
    {
        MONO_BITMAP_HELPER.RenderIntGridToBitmap(Sprite_Preview, Sprite_Bits, 16, 16);
        SPRITE_PREVIEW_IMAGE.Image = Sprite_Preview;
    }
    #endregion

    #region-   SPRITE EXPORT DOCUMENT GROUP BOX EVENTS   -
    void SPRITE_HEXDUMP_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (SPRITE_HEXDUMP_BUTTON.Checked)
        {
            SPRITE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");

            SPRITE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");


            SPRITE_SET_LINE_NUMBERS.Enabled = false;
            label15.Enabled = false;
            SPRITE_FIRST_LINE_NUMBER.Enabled = false;
            label16.Enabled = false;
            SPRITE_STEP.Enabled = false;

            label13.Enabled = true;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label14.Enabled = true;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }
    }

    void SPRITE_ASSEMBLER_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (SPRITE_ASSEMBLER_BUTTON.Checked)
        {
            SPRITE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.asm_program");

            SPRITE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            SPRITE_SET_LINE_NUMBERS.Enabled = false;
            label15.Enabled = false;
            SPRITE_FIRST_LINE_NUMBER.Enabled = false;
            label16.Enabled = false;
            SPRITE_STEP.Enabled = false;

            label13.Enabled = true;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label14.Enabled = true;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }

    }

    void SPRITE_BASIC_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (SPRITE_BASIC_BUTTON.Checked)
        {
            SPRITE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.basic_program");

            SPRITE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");

            SPRITE_SET_LINE_NUMBERS.Enabled = true;
            if (SPRITE_SET_LINE_NUMBERS.Checked)
            {
                label15.Enabled = true;
                SPRITE_FIRST_LINE_NUMBER.Enabled = true;
                label16.Enabled = true;
                SPRITE_STEP.Enabled = true;
            }

            label13.Enabled = false;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            label14.Enabled = false;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;

            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }
    }

    void SPRITE_UPDATE_BUTTONClick(object sender, EventArgs e)
    {
        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }

    void UPDATE_SPRITE_EXPORT_DOCUMENT()
    {
        ConfigureExportCodeEditor(SPRITE_EXPORT_DOCUMENT, SPRITE_ASSEMBLER_BUTTON.Checked, SPRITE_BASIC_BUTTON.Checked);
        //
        // Kopiraj bitove sprajta u niz bajtova sprajta,
        //
        string Sprite_Bytes = string.Empty;

        Sprite_Bytes = COPY_SPRITE_BITS_TO_BYTES();

        //
        // Ažuriraj izvozni dokument
        //

        //
        // Kreiraj Hexdump dokument
        //
        HEXDUMP.Clear();

        SPRITE_TO_HEXDUMP hd = new SPRITE_TO_HEXDUMP();

        HEXDUMP.Lines = hd.Convert_TO_HEXDUMP(Sprite_Bytes,
                                               SPRITE_Start_Address).Split('\n');
        ;


        //
        //
        //
        if (SPRITE_BASIC_BUTTON.Checked)
        {

            SPRITE_TO_BASIC b = new SPRITE_TO_BASIC();

            BASIC.Clear();

            BASIC.Lines = b.Convert_To_Basic(Sprite_Bytes).Split('\n');

            SPRITE_EXPORT_DOCUMENT.Lines = BASIC.Lines;

            if (SPRITE_SET_LINE_NUMBERS.Checked)
                SET_BASIC_PROGRAM_LINE_NUMBERS((int)SPRITE_FIRST_LINE_NUMBER.Value, (int)SPRITE_STEP.Value);

            SPRITE_EXPORT_DOCUMENT.Lines = BASIC.Lines;
        }
        else if (SPRITE_HEXDUMP_BUTTON.Checked)
        {
            SPRITE_EXPORT_DOCUMENT.Lines = HEXDUMP.Lines;
        }
        else if (SPRITE_ASSEMBLER_BUTTON.Checked)
        {
            ASSEMBLER.Clear();

            SPRITE_TO_ASSEMBLER a = new SPRITE_TO_ASSEMBLER();

            ASSEMBLER.Lines = a.Convert_TO_ASSEMBLER(Sprite_Bytes,
                                                     SPRITE_Start_Address).Split('\n');

            SPRITE_EXPORT_DOCUMENT.Lines = ASSEMBLER.Lines;
        }
    }

    string COPY_SPRITE_BITS_TO_BYTES()
    {
        var sb = new StringBuilder(128);

        for (int y = 0; y < 16; y++)
        {
            int leftByte = 0;
            for (int x = 0; x < 8; x++)
                leftByte = (leftByte << 1) | (Sprite_Bits[x, y] == 1 ? 1 : 0);

            int rightByte = 0;
            for (int x = 8; x < 16; x++)
                rightByte = (rightByte << 1) | (Sprite_Bits[x, y] == 1 ? 1 : 0);

            if (y > 0)
                sb.Append(',');
            sb.Append(leftByte).Append(',').Append(rightByte);
        }

        return sb.ToString();
    }
    #endregion


    #region-   SPRITE DOCUMENT OPTIONS GROUP BOX EVENTS   -
    void SPRITE_SET_LINE_NUMBERSCheckedChanged(object sender, EventArgs e)
    {
        if (SPRITE_SET_LINE_NUMBERS.Checked)
        {
            label15.Enabled = true;
            SPRITE_FIRST_LINE_NUMBER.Enabled = true;
            label16.Enabled = true;
            SPRITE_STEP.Enabled = true;
        }
        else
        {
            label15.Enabled = false;
            SPRITE_FIRST_LINE_NUMBER.Enabled = false;
            label16.Enabled = false;
            SPRITE_STEP.Enabled = false;
        }

        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }

    void SPRITE_FIRST_LINE_NUMBERValueChanged(object sender, EventArgs e)
    {
        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }

    void SPRITE_STEPValueChanged(object sender, EventArgs e)
    {
        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }

    void SPRITE_ASSEMBLER_DECIMAL_ADDRESSValueChanged(object sender, EventArgs e)
    {
        int Converted_SPRITE_Start_ADDRESS =
                (int)SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value;

        SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = string.Empty;

        SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text =
            Converted_SPRITE_Start_ADDRESS.ToString("X4");

        SPRITE_Start_Address = SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Text;

        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }

    void SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return || e.KeyChar == (char)Keys.Enter)
        {
            if (int.TryParse(
                    SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text.Trim(),
                    System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out int parsedAddr))
            {
                int clamped = Math.Clamp(
                    parsedAddr,
                    (int)SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Minimum,
                    (int)SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Maximum);
                SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value = clamped;
                SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = clamped.ToString("X4");
                SPRITE_Start_Address = SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Text;
            }
        }

        UPDATE_SPRITE_EXPORT_DOCUMENT();
    }
    #endregion

    #region-   I/O   -

    void SPRITE_SAVEClick(object sender, EventArgs e)
    {
        SAVE_SPRITE();
    }

    void SPRITE_LOADClick(object sender, EventArgs e)
    {
        LOAD_SPRITE();

        UPDATE_SPRITE_PREVIEW_IMAGE();
    }

    void SPRITE_SAVE_EXPORT_DOCUMENTClick(object sender, EventArgs e)
    {
        string outputSuffix = "txt";
        if (SPRITE_BASIC_BUTTON.Checked)
        {
            if (SPRITE_SET_LINE_NUMBERS.Checked)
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
        else if (SPRITE_HEXDUMP_BUTTON.Checked)
        {
            outputSuffix = "hexdump.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO HEXDUMP", "Dokument", outputSuffix,
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump"));
        }
        else if (SPRITE_ASSEMBLER_BUTTON.Checked)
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
            if (!SPRITE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(SPRITE_EXPORT_DOCUMENT.Text))
                UPDATE_SPRITE_EXPORT_DOCUMENT();
            File.WriteAllLines(outputPath, SPRITE_EXPORT_DOCUMENT.Lines, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
        }
    }

    void SPRITE_SAVE_TAP_DOCUMENTClick(object sender, EventArgs e)
    {
        if (SPRITE_BASIC_BUTTON.Checked)
        {
            SAVE_SPRITE_BASIC_DOCUMENT();
        }
        else if (SPRITE_HEXDUMP_BUTTON.Checked)
        {
            SAVE_SPRITE_HEXDUMP_DOCUMENT();
        }
        else if (SPRITE_ASSEMBLER_BUTTON.Checked)
        {
            SAVE_SPRITE_ASSEMBLER_DOCUMENT();
        }
    }

    void SAVE_SPRITE_BASIC_DOCUMENT()
    {
        if (!SPRITE_SET_LINE_NUMBERS.Checked)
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
            () => { if (string.IsNullOrWhiteSpace(SPRITE_EXPORT_DOCUMENT.Text)) UPDATE_SPRITE_EXPORT_DOCUMENT(); },
            programName => new BASIC_TAP().TAP(SPRITE_EXPORT_DOCUMENT.Text, programName));
    }

    void SAVE_SPRITE_HEXDUMP_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_SPRITE_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void SAVE_SPRITE_ASSEMBLER_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_SPRITE_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void SAVE_SPRITE()
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO SPRITES";
        SAVE_DIALOG.FileName = "Sprajt";
        SAVE_DIALOG.DefaultExt = "sprite.txt";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.sprite");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_sprite");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(SAVE_DIALOG, "sprite.txt");

        if (outputPath != null)
        {

            string Sprite_Bytes = string.Empty;
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    Sprite_Bytes += Sprite_Bits[x, y].ToString() + ",";
                }
            }

            Sprite_Bytes = Sprite_Bytes.TrimEnd(',');

            File.WriteAllText(outputPath, Sprite_Bytes, YUSCII);
        }

    }

    void LOAD_SPRITE()
    {
        Encoding YUSCII = DOCUMENT_EXPORT_HELPER.YusciiEncoding;

        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO SPRITES";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "basic.txt";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.sprite");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_sprite");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            string Sprite_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

            //
            // Konvertuj bajtove sprajta u bitove
            //
            string[] SB = Sprite_Bytes.Split( ',' );
            int i = 0;
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    Sprite_Bits[x, y] = int.Parse(SB[i]);
                    i++;
                }
            }

            REDRAW_SPRITE();
            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }

    }

    void SPRITE_SAVE_IMAGEClick(object sender, EventArgs e)
    {
        SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO SPRITE IMAGES";
        SAVE_DIALOG.FileName = "Select document";
        SAVE_DIALOG.DefaultExt = "sprite.bmp";
        SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.sprite_bmp");
        SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_sprite_bmp");
        SAVE_DIALOG.SupportMultiDottedExtensions = true;
        SAVE_DIALOG.RestoreDirectory = true;

        DialogResult result = SAVE_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            Sprite_Preview.Save(SAVE_DIALOG.FileName, ImageFormat.Bmp);
        }

    }

    void SPRITE_LOAD_IMAGEClick(object sender, EventArgs e)
    {
        LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO SPRITE IMAGES";
        LOAD_DIALOG.FileName = "Select document";
        LOAD_DIALOG.DefaultExt = "sprite.bmp";
        LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.sprite_bmp");
        LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.load_sprite_bmp");
        LOAD_DIALOG.SupportMultiDottedExtensions = true;
        LOAD_DIALOG.RestoreDirectory = true;

        DialogResult result = LOAD_DIALOG.ShowDialog();

        if (result == DialogResult.OK)
        {
            using var Import = new Bitmap(LOAD_DIALOG.FileName);


            MONO_BITMAP_HELPER.ReadBitmapToIntGrid(Import, Sprite_Bits, 16, 16);

            REDRAW_SPRITE();
            UPDATE_SPRITE_PREVIEW_IMAGE();

            UPDATE_SPRITE_EXPORT_DOCUMENT();
        }
    }

    #endregion

    #endregion

}
