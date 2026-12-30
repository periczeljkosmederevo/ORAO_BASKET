using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.CONVERTERS.IMAGE;
using ORAO_BASKET.CORE.EDITOR;
using ORAO_BASKET.HELPERS;
using System.Drawing.Imaging;

namespace ORAO_BASKET;

public partial class MainForm
{
    //
    //
    //
    #region-   IMAGE IMPORTER   -

    #region-   I/O   -
    void LOAD_IMAGE_BUTTONClick(object sender, EventArgs e)
    {
        IMAGE_LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO IMAGES";
        IMAGE_LOAD_DIALOG.FileName = "";
        IMAGE_LOAD_DIALOG.DefaultExt = "png";
        IMAGE_LOAD_DIALOG.Filter = "Slike|*.bmp;*.png;*.jpg;*.jpeg;*.gif;*.tif;*.tiff|BMP|*.bmp|PNG|*.png|JPEG|*.jpg;*.jpeg|Svi fajlovi|*.*";
        IMAGE_LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.img.dlg_title");
        IMAGE_LOAD_DIALOG.SupportMultiDottedExtensions = true;
        IMAGE_LOAD_DIALOG.RestoreDirectory = true;
        IMAGE_LOAD_DIALOG.Multiselect = false;

        if (IMAGE_LOAD_DIALOG.ShowDialog() != DialogResult.OK)
            return;

        using Bitmap loaded = new Bitmap(IMAGE_LOAD_DIALOG.FileName);
        Bitmap prepared = PrepareOraoMonochromeBitmap(loaded, maxSize: 255, threshold: 128, useDithering: true);

        IMAGE_PICTUREBOX.Image?.Dispose();
        IMAGE_PICTUREBOX.Image = prepared;

        Refresh();
        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_SAVE_EXPORT_DOCUMENTClick(object sender, EventArgs e)
    {
        string outputSuffix = "txt";
        if (IMAGE_BASIC_BUTTON.Checked)
        {
            if (IMAGE_SET_LINE_NUMBERS.Checked)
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
        else if (IMAGE_HEXDUMP_BUTTON.Checked)
        {
            outputSuffix = "hexdump.txt";
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO HEXDUMP", "Dokument", outputSuffix,
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump"));
        }
        else if (IMAGE_ASSEMBLER_BUTTON.Checked)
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
            if (!IMAGE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(IMAGE_EXPORT_DOCUMENT.Text))
                UPDATE_IMAGE_EXPORT_DOCUMENT();
            File.WriteAllLines(outputPath, IMAGE_EXPORT_DOCUMENT.Lines, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
        }
    }

    void IMAGE_SAVE_TAP_DOCUMENTClick(object sender, EventArgs e)
    {
        if (IMAGE_BASIC_BUTTON.Checked)
        {
            SAVE_IMAGE_BASIC_DOCUMENT();
        }
        else if (IMAGE_HEXDUMP_BUTTON.Checked)
        {
            SAVE_IMAGE_HEXDUMP_DOCUMENT();
        }
        else if (IMAGE_ASSEMBLER_BUTTON.Checked)
        {
            SAVE_IMAGE_ASSEMBLER_DOCUMENT();
        }
    }

    void SAVE_IMAGE_BASIC_DOCUMENT()
    {
        if (!IMAGE_SET_LINE_NUMBERS.Checked)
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
            () => { if (string.IsNullOrWhiteSpace(IMAGE_EXPORT_DOCUMENT.Text)) UPDATE_IMAGE_EXPORT_DOCUMENT(); },
            programName => new BASIC_TAP().TAP(IMAGE_EXPORT_DOCUMENT.Text, programName));
    }

    void SAVE_IMAGE_HEXDUMP_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_IMAGE_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void SAVE_IMAGE_ASSEMBLER_DOCUMENT()
    {
        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.dlg.filter.asm_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            UPDATE_IMAGE_EXPORT_DOCUMENT,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    private static Bitmap PrepareOraoMonochromeBitmap(Bitmap source, int maxSize = 255, int threshold = 128, bool useDithering = true)
    {
        // Ako je već 1bpp i unutar 255x255, samo napravi kopiju bez izmena
        if (source.PixelFormat == PixelFormat.Format1bppIndexed && source.Width <= maxSize && source.Height <= maxSize)
        {
            return (Bitmap)source.Clone();
        }

        // Proporcionalno skaliranje da duža strana ne prelazi maxSize (255 px)
        int newW = source.Width;
        int newH = source.Height;
        if (newW > maxSize || newH > maxSize)
        {
            double ratio = Math.Min((double)maxSize / newW, (double)maxSize / newH);
            newW = Math.Max(1, (int)Math.Round(newW * ratio));
            newH = Math.Max(1, (int)Math.Round(newH * ratio));
        }

        // Iscrtaj na 32bpp belu pozadinu (rešava providnost kod PNG/GIF)
        using Bitmap scaled = new Bitmap(newW, newH, PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(scaled))
        {
            g.Clear(Color.White);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(source, 0, 0, newW, newH);
        }

        // Pretvori u sive tonove (0..255) preko LockBits umesto sporog GetPixel
        float[,] gray = new float[newH, newW];
        BitmapData srcData = scaled.LockBits(new Rectangle(0, 0, newW, newH), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            int srcStride = srcData.Stride;
            byte[] srcBuffer = new byte[Math.Abs(srcStride) * newH];
            System.Runtime.InteropServices.Marshal.Copy(srcData.Scan0, srcBuffer, 0, srcBuffer.Length);
            for (int y = 0; y < newH; y++)
            {
                int rowOffset = y * srcStride;
                for (int x = 0; x < newW; x++)
                {
                    int offset = rowOffset + (x * 4);
                    byte b = srcBuffer[offset];
                    byte g = srcBuffer[offset + 1];
                    byte r = srcBuffer[offset + 2];
                    gray[y, x] = 0.299f * r + 0.587f * g + 0.114f * b;
                }
            }
        }
        finally
        {
            scaled.UnlockBits(srcData);
        }

        // Kreiraj pravi 1bpp monohromatski Bitmap (0 = crna, 1 = bela)
        Bitmap mono = new Bitmap(newW, newH, PixelFormat.Format1bppIndexed);
        ColorPalette palette = mono.Palette;
        palette.Entries[0] = Color.Black;
        palette.Entries[1] = Color.White;
        mono.Palette = palette;

        BitmapData data = mono.LockBits(new Rectangle(0, 0, newW, newH), ImageLockMode.WriteOnly, PixelFormat.Format1bppIndexed);
        try
        {
            byte[] rowBuffer = new byte[data.Stride];
            for (int y = 0; y < newH; y++)
            {
                Array.Clear(rowBuffer, 0, rowBuffer.Length);

                for (int x = 0; x < newW; x++)
                {
                    float oldPixel = Math.Clamp(gray[y, x], 0f, 255f);
                    bool isWhite = oldPixel >= threshold;
                    float newPixel = isWhite ? 255f : 0f;

                    if (isWhite)
                    {
                        rowBuffer[x >> 3] |= (byte)(0x80 >> (x & 7));
                    }

                    if (useDithering)
                    {
                        float err = oldPixel - newPixel;
                        if (x + 1 < newW)
                            gray[y, x + 1] += err * (7f / 16f);
                        if (y + 1 < newH)
                        {
                            if (x > 0)
                                gray[y + 1, x - 1] += err * (3f / 16f);
                            gray[y + 1, x] += err * (5f / 16f);
                            if (x + 1 < newW)
                                gray[y + 1, x + 1] += err * (1f / 16f);
                        }
                    }
                }

                System.Runtime.InteropServices.Marshal.Copy(rowBuffer, 0, data.Scan0 + y * data.Stride, data.Stride);
            }
        }
        finally
        {
            mono.UnlockBits(data);
        }

        return mono;
    }

    #endregion

    #region-   CONVERT IMAGE TO CODE   -
    string CONVERT_IMAGE_TO_LINE_ARRAY()
    {
        string image_code = string.Empty;

        IMAGE_TO_OBJECT_CODE itoc = new IMAGE_TO_OBJECT_CODE();

        string Image_BackGround_Color = string.Empty;

        if (IMAGE_BACKGROUND_BLACK_BUTTON.Checked)
            Image_BackGround_Color = "BLACK";
        else
            Image_BackGround_Color = "WHITE";


        image_code = itoc.Convert_To_Line_Array((Bitmap)IMAGE_PICTUREBOX.Image,
                                                Image_BackGround_Color,
                                                Use_Image_Compression,
                                                Compression_Method);

        return image_code;
    }

    string CONVERT_IMAGE_TO_BYTE_ARRAY()
    {
        string image_code;

        IMAGE_TO_OBJECT_CODE itoc = new IMAGE_TO_OBJECT_CODE();

        image_code = itoc.Convert_To_Byte_Array((Bitmap)IMAGE_PICTUREBOX.Image,
                                                Bit_Numbering,
                                                Use_Image_Compression,
                                                Compression_Method);

        return image_code;
    }
    #endregion

    #region-   EXPORT DOCUMENT GROUP BOX EVENTS   -
    void IMAGE_HEXDUMP_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_HEXDUMP_BUTTON.Checked)
        {
            IMAGE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");

            IMAGE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");


            IMAGE_SET_LINE_NUMBERS.Enabled = false;
            label10.Enabled = false;
            IMAGE_FIRST_LINE_NUMBER.Enabled = false;
            label9.Enabled = false;
            IMAGE_STEP.Enabled = false;

            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Enabled = true;
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Enabled = false;

            ASSEMBLER_COMPRESION_METHOD.Enabled = true;
            ASSEMBLER_COMPRESION_METHOD.Checked = true;

            BASIC_COMPRESSION_METHOD.Enabled = false;
            IMAGE_COMPRESSION.Checked = false;


            label11.Enabled = true;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label12.Enabled = true;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_IMAGE_EXPORT_DOCUMENT();
        }
    }

    void IMAGE_ASSEMBLER_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_ASSEMBLER_BUTTON.Checked)
        {
            IMAGE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.asm_program");

            IMAGE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");

            IMAGE_SET_LINE_NUMBERS.Enabled = false;
            label10.Enabled = false;
            IMAGE_FIRST_LINE_NUMBER.Enabled = false;
            label9.Enabled = false;
            IMAGE_STEP.Enabled = false;

            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Enabled = true;
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Enabled = false;

            ASSEMBLER_COMPRESION_METHOD.Enabled = true;
            ASSEMBLER_COMPRESION_METHOD.Checked = true;

            BASIC_COMPRESSION_METHOD.Enabled = false;
            IMAGE_COMPRESSION.Checked = false;


            label11.Enabled = true;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = true;
            label12.Enabled = true;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = true;

            UPDATE_IMAGE_EXPORT_DOCUMENT();
        }

    }

    void IMAGE_BASIC_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_BASIC_BUTTON.Checked)
        {
            IMAGE_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.group.basic_program");

            IMAGE_SAVE_TAP_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");

            IMAGE_SET_LINE_NUMBERS.Enabled = true;
            if (IMAGE_SET_LINE_NUMBERS.Checked)
            {
                label10.Enabled = true;
                IMAGE_FIRST_LINE_NUMBER.Enabled = true;
                label9.Enabled = true;
                IMAGE_STEP.Enabled = true;
            }

            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Enabled = true;
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Enabled = true;

            ASSEMBLER_COMPRESION_METHOD.Enabled = true;
            ASSEMBLER_COMPRESION_METHOD.Checked = true;

            BASIC_COMPRESSION_METHOD.Enabled = true;
            IMAGE_COMPRESSION.Checked = false;

            label11.Enabled = false;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            label12.Enabled = false;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;

            UPDATE_IMAGE_EXPORT_DOCUMENT();
        }
    }

    void IMAGE_UPDATE_BUTTONClick(object sender, EventArgs e)
    {
        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    private static void ConfigureExportCodeEditor(OraoCodeEditor editor, bool isAssembler, bool isBasic)
    {
        editor.EnableLiveSyntaxCheck = false;
        editor.ReadOnly = !isBasic;

        if (isAssembler)
        {
            editor.ConfigureOraoAssembler();
        }
        else if (isBasic)
        {
            editor.ConfigureOraoBasic(BasicParseMode.FinalniDokument);
        }
        else
        {
            editor.ConfigurePlainText();
        }
    }

    void UPDATE_IMAGE_EXPORT_DOCUMENT()
    {
        ConfigureExportCodeEditor(IMAGE_EXPORT_DOCUMENT, IMAGE_ASSEMBLER_BUTTON.Checked, IMAGE_BASIC_BUTTON.Checked);
        //
        // Konvertuj sliku u objektni kod
        //
        Image_Code = string.Empty;

        IMAGE_TO_OBJECT_CODE i = new IMAGE_TO_OBJECT_CODE();

        if (IMAGE_CONVERSION_METHOD_LINE_ARRAY.Checked)
            Image_Code = i.Convert_To_Line_Array((Bitmap)IMAGE_PICTUREBOX.Image,
                                                 Image_Back_Color,
                                                 Use_Image_Compression,
                                                 Compression_Method);
        else
        {
            Image_Code = i.Convert_To_Byte_Array((Bitmap)IMAGE_PICTUREBOX.Image,
                                                 Bit_Numbering,
                                                 Use_Image_Compression,
                                                 Compression_Method);
        }

        //
        // Kreiraj Hexdump dokument
        //
        HEXDUMP.Clear();

        IMAGE_TO_HEXDUMP hd = new IMAGE_TO_HEXDUMP();

        HEXDUMP.Lines = hd.Convert_TO_HEXDUMP(Image_Code,
                                              Image_Start_Address,
                                              Use_Image_Compression).Split('\n');

        //
        //
        //
        if (IMAGE_BASIC_BUTTON.Checked)
        {
            int w = IMAGE_PICTUREBOX.Image.Width;
            int h = IMAGE_PICTUREBOX.Image.Height;

            IMAGE_TO_BASIC b = new IMAGE_TO_BASIC();

            BASIC.Clear();

            BASIC.Lines = b.Convert_To_Basic(Image_Code, w, h,
                                             Use_Image_Compression,
                                             Compression_Method,
                                             Image_Conversion_Method,
                                             Image_Back_Color).Split('\n');

            if (IMAGE_SET_LINE_NUMBERS.Checked)
                SET_BASIC_PROGRAM_LINE_NUMBERS((int)IMAGE_FIRST_LINE_NUMBER.Value, (int)IMAGE_STEP.Value);

            IMAGE_EXPORT_DOCUMENT.Lines = BASIC.Lines;
        }
        else if (IMAGE_HEXDUMP_BUTTON.Checked)
        {
            IMAGE_EXPORT_DOCUMENT.Lines = HEXDUMP.Lines;
        }
        else if (IMAGE_ASSEMBLER_BUTTON.Checked)
        {
            ASSEMBLER.Clear();

            IMAGE_TO_ASSEMBLER a = new IMAGE_TO_ASSEMBLER();

            ASSEMBLER.Lines = a.Convert_TO_ASSEMBLER(Image_Code,
                                                     Image_Start_Address).Split('\n');

            IMAGE_EXPORT_DOCUMENT.Lines = ASSEMBLER.Lines;
        }
    }
    #endregion

    #region-   IMAGE CONVERSION METHOD OTIONS GROUP BOX   -
    void IMAGE_MSB_0CheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_MSB_0.Checked)
        {
            Bit_Numbering = "RASTER IMAGE";
        }
        else if (IMAGE_LSB_0.Checked)
        {
            Bit_Numbering = "SPRITE IMAGE";
        }

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_CONVERSION_METHOD_BYTE_ARRAYCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_CONVERSION_METHOD_LINE_ARRAY.Checked)
        {
            IMAGE_BIT_NUMBERING_GROUPBOX.Enabled = false;

            Image_Conversion_Method = "LINE ARRAY";

            IMAGE_BACKGROUND_GROUPBOX.Enabled = true;
            ASSEMBLER_COMPRESION_METHOD.Checked = false;
            BASIC_COMPRESSION_METHOD.Checked = true;
            ASSEMBLER_COMPRESION_METHOD.Enabled = false;

            if (IMAGE_BACKGORUND_WHITE_BUTTON.Checked)
                Image_Back_Color = "WHITE";
            else
                Image_Back_Color = "BLACK";

        }
        else if (IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked)
        {
            IMAGE_BIT_NUMBERING_GROUPBOX.Enabled = true;

            Image_Conversion_Method = "BYTE ARRAY";

            IMAGE_BACKGROUND_GROUPBOX.Enabled = false;
            ASSEMBLER_COMPRESION_METHOD.Enabled = true;

            Image_Back_Color = string.Empty;
        }

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }


    void IMAGE_BACKGROUND_BLACK_BUTTONCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_BACKGORUND_WHITE_BUTTON.Checked)
            Image_Back_Color = "WHITE";
        else
            Image_Back_Color = "BLACK";

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }


    void IMAGE_COMPRESSIONCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_COMPRESSION.Checked)
        {
            Use_Image_Compression = "YES";

            if (BASIC_COMPRESSION_METHOD.Checked)
                Compression_Method = "BASIC";
            else
                Compression_Method = "ASSEMBLER";
        }
        else
        {
            Use_Image_Compression = "NO";

            Compression_Method = string.Empty;
        }

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void BASIC_COMPRESSION_METHODCheckedChanged(object sender, EventArgs e)
    {
        if (BASIC_COMPRESSION_METHOD.Checked)
            Compression_Method = "BASIC";
        else
            Compression_Method = "ASSEMBLER";

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }
    #endregion

    #region-   DOCUMENT OPTIONS GROUP BOX EVENTS   -
    void IMAGE_SET_LINE_NUMBERSCheckedChanged(object sender, EventArgs e)
    {
        if (IMAGE_SET_LINE_NUMBERS.Checked)
        {
            label10.Enabled = true;
            IMAGE_FIRST_LINE_NUMBER.Enabled = true;
            label9.Enabled = true;
            IMAGE_STEP.Enabled = true;
        }
        else
        {
            label10.Enabled = false;
            IMAGE_FIRST_LINE_NUMBER.Enabled = false;
            label9.Enabled = false;
            IMAGE_STEP.Enabled = false;
        }

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_FIRST_LINE_NUMBERValueChanged(object sender, EventArgs e)
    {
        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_STEPValueChanged(object sender, EventArgs e)
    {
        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_HEXDUMP_DECIMAL_ADDRESSValueChanged(object sender, EventArgs e)
    {
        int Converted_Image_Start_Address =
                (int)IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Value;

        IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = string.Empty;

        IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text =
            Converted_Image_Start_Address.ToString("X4");

        Image_Start_Address = IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Text;

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }

    void IMAGE_HEXDUMP_HEXADECIMAL_ADDRESSKeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Return || e.KeyChar == (char)Keys.Enter)
        {
            if (int.TryParse(
                    IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text.Trim(),
                    System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out int parsedAddr))
            {
                int clamped = Math.Clamp(
                    parsedAddr,
                    (int)IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Minimum,
                    (int)IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Maximum);
                IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Value = clamped;
                IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = clamped.ToString("X4");
                Image_Start_Address = IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Text;
            }
        }

        UPDATE_IMAGE_EXPORT_DOCUMENT();
    }
    #endregion


    #region-   IMAGE EXPORT DOCUMENT EVENTS   -
    void IMAGE_EXPORT_DOCUMENTKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.A)
        {
            IMAGE_EXPORT_DOCUMENT.SelectAll();
        }
    }
    #endregion

    #endregion

}
