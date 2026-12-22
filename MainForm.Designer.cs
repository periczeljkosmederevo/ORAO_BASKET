/******************************************************************************
 * Program name  : ORAO BASKET                                                *
 * Program ver.  : 2.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 1.7.2018                                                   *
 * Time created  : 9:02                                                       *
 *                                                                            *
 *                                                                            *
 * Program Description :  Programming tools for eight bit computer ORAO.      *
 * 						  https://hr.wikipedia.org/wiki/Orao_(ra%C4%8Dunalo)  *
 *                                                                            *
 *                        ORAO MOS_6502 Assembler Text Processor.             *
 *                        ORAO BASIC Line Numerator And Text Processor.       *
 *                        ORAO BASIC v.103 Syntax Check.                      *
 *                        BASIC AND ASSEMBLER TAP Exporter.                   *
 *                        IMAGE IMPORTER.                                     *
 * 						  SPRITE DESIGNER                                     *
 *                        FONT DESIGNER                                       *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
* Program Licence :                                                    *
*                                                                      *
* Copyright  1.7.2018  , Perić Željko                                  *
* (periczeljkosmederevo@yahoo.com)                                     *
*                                                                      *
* According to it's main purpose , this program is licensed            *
* under the therms of 'Free Software' licence agreement.               *
*                                                                      *
* If You do not know what those therms applies to                      *
* please read explanation at the following link :                      *
* (http://www.gnu.org/philosophy/free-sw.html.en)                      *
*                                                                      *
* Since it is Free Software this program has no warranty of any kind.  *
************************************************************************
* Ethical Notice :                                                     *
*                                                                      *
* It is not ethical to change program code signed by it's author       *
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
 * Major version 1.0 revision       *
 * Author : Perić Željko            *
 * Date   : 11.12.2026              *     
 * Updated to .NET 10               *
 * Implemented OraoEmulatorControl  *
 * for ORAO emulator integration.   *
 * New version 2.0                  *
 ************************************/

using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.EDITOR;

namespace ORAO_BASKET
{
    partial class MainForm
    {
        /// <summary>
        /// Designer variable used to keep track of non-visual components.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Disposes resources used by the form.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// This method is required for Windows Forms designer support.
        /// Do not change the method contents inside the source code editor. The Forms designer might
        /// not be able to load this method if it was changed manually.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ToolStripMenuItem FONT_I_O_ERASE_ALL_LETTERS;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            ASSEMBLER_MENI = new ContextMenuStrip(components);
            SAVE_ASSEMBLER_DOCUMENT = new ToolStripMenuItem();
            LOAD_ASSEMBLER_DOCUMENT = new ToolStripMenuItem();
            EXPORT_MENI = new ContextMenuStrip(components);
            UPLOAD_TO_EMULATOR = new ToolStripMenuItem();
            toolStripSeparator16 = new ToolStripSeparator();
            SAVE_EXPORT_DOCUMENT = new ToolStripMenuItem();
            SAVE_TAP_DOCUMENT = new ToolStripMenuItem();
            toolStripSeparator11 = new ToolStripSeparator();
            CREATE_WAV = new ToolStripMenuItem();
            LOAD_DIALOG = new OpenFileDialog();
            SAVE_DIALOG = new SaveFileDialog();
            BASIC_MENI = new ContextMenuStrip(components);
            Učitaj_i_Pokreni_u_Emulatoru_Opcija = new ToolStripMenuItem();
            toolStripSeparator15 = new ToolStripSeparator();
            Učitaj_U_Emulator_Opcija = new ToolStripMenuItem();
            toolStripSeparator12 = new ToolStripSeparator();
            Izvezi_U_TAP_Dokument_Opcija = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            Kreiraj_WAV_Opcija = new ToolStripMenuItem();
            toolStripSeparator13 = new ToolStripSeparator();
            Učitaj_Osnovni_Dokument_Opcija = new ToolStripMenuItem();
            Snimi_Osnovni_Dokument_Opcija = new ToolStripMenuItem();
            Snimi_Finalni_Dokument_Opcija = new ToolStripMenuItem();
            Učitaj_Dokument_Dijalog = new OpenFileDialog();
            SNIMI_DOKUMENT_DIJALOG = new SaveFileDialog();
            SAVE_TAP_DIALOG = new SaveFileDialog();
            label6 = new Label();
            label7 = new Label();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            label8 = new Label();
            numericUpDown3 = new NumericUpDown();
            IMAGE_EXPORT_MENU = new ContextMenuStrip(components);
            UPLOAD_IMAGE_TO_EMULATOR = new ToolStripMenuItem();
            toolStripSeparator18 = new ToolStripSeparator();
            IMAGE_SAVE_EXPORT_DOCUMENT = new ToolStripMenuItem();
            IMAGE_SAVE_TAP_DOCUMENT = new ToolStripMenuItem();
            toolStripSeparator14 = new ToolStripSeparator();
            toolStripMenuItem2 = new ToolStripMenuItem();
            IMAGE_LOAD_DIALOG = new OpenFileDialog();
            tabPage6 = new TabPage();
            IMAGE_GROUPBOX = new GroupBox();
            IMAGE_BIT_NUMBERING_GROUPBOX = new GroupBox();
            IMAGE_LSB_0 = new RadioButton();
            IMAGE_MSB_0 = new RadioButton();
            IMAGE_BACKGROUND_GROUPBOX = new GroupBox();
            IMAGE_BACKGORUND_WHITE_BUTTON = new RadioButton();
            IMAGE_BACKGROUND_BLACK_BUTTON = new RadioButton();
            COMPRESSION_METHOD_GROUPBOX = new GroupBox();
            ASSEMBLER_COMPRESION_METHOD = new RadioButton();
            IMAGE_COMPRESSION = new CheckBox();
            BASIC_COMPRESSION_METHOD = new RadioButton();
            CONVERSION_METHOD_GROUPBOX = new GroupBox();
            IMAGE_CONVERSION_METHOD_LINE_ARRAY = new RadioButton();
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY = new RadioButton();
            IMAGE_PICTUREBOX = new PictureBox();
            LOAD_IMAGE_BUTTON = new Button();
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX = new GroupBox();
            label12 = new Label();
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS = new TextBox();
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS = new NumericUpDown();
            label11 = new Label();
            IMAGE_SET_LINE_NUMBERS = new CheckBox();
            label9 = new Label();
            IMAGE_STEP = new NumericUpDown();
            IMAGE_FIRST_LINE_NUMBER = new NumericUpDown();
            label10 = new Label();
            IMAGE_EXPORT_DOCUMENT_GROUPBOX = new GroupBox();
            IMAGE_ASSEMBLER_BUTTON = new RadioButton();
            IMAGE_HEXDUMP_BUTTON = new RadioButton();
            IMAGE_BASIC_BUTTON = new RadioButton();
            IMAGE_UPDATE_BUTTON = new Button();
            IMAGE_EXPORT_GROUP_BOX = new GroupBox();
            IMAGE_EXPORT_DOCUMENT = new OraoCodeEditor();
            tabPage2 = new TabPage();
            BASIC_TAB = new TabControl();
            tabPage3 = new TabPage();
            Provera_Sintakse_Brojač_1 = new ProgressBar();
            Labela_Provera_Sintakse_1 = new Label();
            Izvorni_Program = new OraoCodeEditor();
            tabPage4 = new TabPage();
            Numerisani_Program = new OraoCodeEditor();
            tabPage5 = new TabPage();
            Provera_Sintakse_Brojač = new ProgressBar();
            Labela_Provera_Sintakse = new Label();
            groupBox6 = new GroupBox();
            Ukloni_REM_Komentare = new CheckBox();
            Ukloni_Space_Karaktere = new CheckBox();
            groupBox4 = new GroupBox();
            Proveri_Sintaksu_Finalnog_Dokumenta = new CheckBox();
            Proveri_Sintaksu_Osnovnog_Dokumenta = new CheckBox();
            groupBox3 = new GroupBox();
            BASIC_YUSCII_CODE_TABLE_CHECKBOX = new CheckBox();
            groupBox2 = new GroupBox();
            label21 = new Label();
            Maksimalno_Karaktera_Finalni_Dokument = new NumericUpDown();
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji = new CheckBox();
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji = new CheckBox();
            label5 = new Label();
            Maksimalno_Karaktera_Osnovni_Dokument = new NumericUpDown();
            groupBox1 = new GroupBox();
            Numeriši_Linije = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            Korak = new NumericUpDown();
            Broj_Prve_Linije = new NumericUpDown();
            tabPage1 = new TabPage();
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX = new GroupBox();
            ASSEMBLER_SET_LINE_NUMBERS = new CheckBox();
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX = new CheckBox();
            IGNORE_WARNINGS = new CheckBox();
            label2 = new Label();
            ASSEMBLER_STEP = new NumericUpDown();
            ASSEMBLER_FIRST_LINE_NUMBER = new NumericUpDown();
            label1 = new Label();
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX = new GroupBox();
            ASSEMBLER_HEXDUMP_BUTTON = new RadioButton();
            ASSEMBLER_BASIC_BUTTON = new RadioButton();
            ASSEMBLER_DISASSEMBLER_BUTTON = new RadioButton();
            ASSEMBLER_UPDATE_BUTTON = new Button();
            ASSEMBLER_GROUPBOX = new GroupBox();
            ASSEMBLER_IMPORT_DOCUMENT = new OraoCodeEditor();
            ASSEMBLER_EXPORT_GROUP_BOX = new GroupBox();
            ASSEMBLER_EXPORT_DOCUMENT = new TextBox();
            GLAVNI_TAB = new TabControl();
            tabPage7 = new TabPage();
            SPRITE_PREVIEW_GROUP_BOX = new GroupBox();
            SPRITE_PREVIEW_IMAGE = new PictureBox();
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX = new GroupBox();
            SPRITE_FIRST_LINE_NUMBER = new NumericUpDown();
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS = new TextBox();
            label13 = new Label();
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS = new NumericUpDown();
            label14 = new Label();
            SPRITE_SET_LINE_NUMBERS = new CheckBox();
            label15 = new Label();
            SPRITE_STEP = new NumericUpDown();
            label16 = new Label();
            SPRITE_EXPORT_DOCUMENT_GROUPBOX = new GroupBox();
            SPRITE_ASSEMBLER_BUTTON = new RadioButton();
            SPRITE_HEXDUMP_BUTTON = new RadioButton();
            SPRITE_BASIC_BUTTON = new RadioButton();
            SPRITE_UPDATE_BUTTON = new Button();
            SPRITE_GROUP_BOX = new GroupBox();
            SPRITE = new Panel();
            SPRITE_DRAWING_OPTIONS = new ContextMenuStrip(components);
            SPRITE_Point = new ToolStripMenuItem();
            SPRITE_Line = new ToolStripMenuItem();
            SPRITE_Rectangle = new ToolStripMenuItem();
            SPRITE_Filled_Rectangle = new ToolStripMenuItem();
            SPRITE_Fill_Area = new ToolStripMenuItem();
            SPRITE_Rubber = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            SPRITE_Inverse = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            SPRITE_SAVE = new ToolStripMenuItem();
            SPRITE_LOAD = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            SPRITE_SAVE_IMAGE = new ToolStripMenuItem();
            SPRITE_LOAD_IMAGE = new ToolStripMenuItem();
            SPRITE_EXPORT_GROUP_BOX = new GroupBox();
            SPRITE_EXPORT_DOCUMENT = new OraoCodeEditor();
            SPRITE_EXPORT_MENU = new ContextMenuStrip(components);
            UPLOAD_SPRITE_TO_EMULATOR = new ToolStripMenuItem();
            toolStripSeparator20 = new ToolStripSeparator();
            SPRITE_SAVE_EXPORT_DOCUMENT = new ToolStripMenuItem();
            SPRITE_SAVE_TAP_DOCUMENT = new ToolStripMenuItem();
            toolStripSeparator17 = new ToolStripSeparator();
            toolStripMenuItem3 = new ToolStripMenuItem();
            tabPage8 = new TabPage();
            FONT_GROUP_BOX = new GroupBox();
            FONT_I_O = new ContextMenuStrip(components);
            FONT_I_O_LOAD_LETTER = new ToolStripMenuItem();
            FONT_I_O_ERASE_LETTER = new ToolStripMenuItem();
            toolStripSeparator8 = new ToolStripSeparator();
            toolStripSeparator10 = new ToolStripSeparator();
            FONT_I_O_SAVE = new ToolStripMenuItem();
            FONT_I_O_LOAD = new ToolStripMenuItem();
            toolStripSeparator9 = new ToolStripSeparator();
            FONT_I_O_SAVE_IMAGE = new ToolStripMenuItem();
            FONT_I_O_LOAD_IMAGE = new ToolStripMenuItem();
            groupBox7 = new GroupBox();
            FONT_LETTERS = new PictureBox();
            pictureBox1 = new PictureBox();
            groupBox5 = new GroupBox();
            FONT_UPPER_CASE = new RadioButton();
            FONT_SPECIAL_CHAR = new RadioButton();
            FONT_LOWER_CASE = new RadioButton();
            FONT_DOCUMENT_OPTIONS_GROUPBOX = new GroupBox();
            label17 = new Label();
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS = new TextBox();
            FONT_ASSEMBLER_DECIMAL_ADDRESS = new NumericUpDown();
            label18 = new Label();
            FONT_SET_LINE_NUMBERS = new CheckBox();
            label19 = new Label();
            FONT_STEP = new NumericUpDown();
            FONT_FIRST_LINE_NUMBER = new NumericUpDown();
            label20 = new Label();
            FONT_EXPORT_DOCUMENT_GROUPBOX = new GroupBox();
            groupBox8 = new GroupBox();
            Font_Button = new RadioButton();
            Letter_Button = new RadioButton();
            FONT_ASSEMBLER_BUTTON = new RadioButton();
            FONT_HEXDUMP_BUTTON = new RadioButton();
            FONT_BASIC_BUTTON = new RadioButton();
            FONT_UPDATE_BUTTON = new Button();
            LETTER_GROUP_BOX = new GroupBox();
            panel1 = new Panel();
            LETTER_PREVIEW_IMAGE = new PictureBox();
            LETTER = new Panel();
            LETTER_DRAWING_OPTIONS = new ContextMenuStrip(components);
            LETTER_Point = new ToolStripMenuItem();
            LETTER_Line = new ToolStripMenuItem();
            LETTER_Rectangle = new ToolStripMenuItem();
            LETTER_Filled_Rectangle = new ToolStripMenuItem();
            LETTER_Fill_Area = new ToolStripMenuItem();
            LETTER_Ruber = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            LETTER_Inverse = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            LETTER_Save = new ToolStripMenuItem();
            LETTER_Load = new ToolStripMenuItem();
            toolStripSeparator7 = new ToolStripSeparator();
            LETTER_SAVE_IMAGE = new ToolStripMenuItem();
            LETTER_LOAD_IMAGE = new ToolStripMenuItem();
            FONT_EXPORT_GROUP_BOX = new GroupBox();
            FONT_EXPORT_DOCUMENT = new OraoCodeEditor();
            FONT_EXPORT_MENU = new ContextMenuStrip(components);
            UPLOAD_FONT_TO_EMULATOR = new ToolStripMenuItem();
            toolStripSeparator21 = new ToolStripSeparator();
            FONT_SAVE_EXPORT_DOCUMENT = new ToolStripMenuItem();
            FONT_SAVE_TAP_DOCUMENT = new ToolStripMenuItem();
            toolStripSeparator19 = new ToolStripSeparator();
            toolStripMenuItem4 = new ToolStripMenuItem();
            tabPage9 = new TabPage();
            FONT_I_O_ERASE_ALL_LETTERS = new ToolStripMenuItem();
            ASSEMBLER_MENI.SuspendLayout();
            EXPORT_MENI.SuspendLayout();
            BASIC_MENI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            IMAGE_EXPORT_MENU.SuspendLayout();
            tabPage6.SuspendLayout();
            IMAGE_GROUPBOX.SuspendLayout();
            IMAGE_BIT_NUMBERING_GROUPBOX.SuspendLayout();
            IMAGE_BACKGROUND_GROUPBOX.SuspendLayout();
            COMPRESSION_METHOD_GROUPBOX.SuspendLayout();
            CONVERSION_METHOD_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)IMAGE_PICTUREBOX).BeginInit();
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)IMAGE_ASSEMBLER_DECIMAL_ADDRESS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IMAGE_STEP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IMAGE_FIRST_LINE_NUMBER).BeginInit();
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            IMAGE_EXPORT_GROUP_BOX.SuspendLayout();
            tabPage2.SuspendLayout();
            BASIC_TAB.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Maksimalno_Karaktera_Finalni_Dokument).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Maksimalno_Karaktera_Osnovni_Dokument).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Korak).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Broj_Prve_Linije).BeginInit();
            tabPage1.SuspendLayout();
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ASSEMBLER_STEP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ASSEMBLER_FIRST_LINE_NUMBER).BeginInit();
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            ASSEMBLER_GROUPBOX.SuspendLayout();
            ASSEMBLER_EXPORT_GROUP_BOX.SuspendLayout();
            GLAVNI_TAB.SuspendLayout();
            tabPage7.SuspendLayout();
            SPRITE_PREVIEW_GROUP_BOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SPRITE_PREVIEW_IMAGE).BeginInit();
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)SPRITE_FIRST_LINE_NUMBER).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SPRITE_ASSEMBLER_DECIMAL_ADDRESS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SPRITE_STEP).BeginInit();
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            SPRITE_GROUP_BOX.SuspendLayout();
            SPRITE_DRAWING_OPTIONS.SuspendLayout();
            SPRITE_EXPORT_GROUP_BOX.SuspendLayout();
            SPRITE_EXPORT_MENU.SuspendLayout();
            tabPage8.SuspendLayout();
            FONT_GROUP_BOX.SuspendLayout();
            FONT_I_O.SuspendLayout();
            groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FONT_LETTERS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox5.SuspendLayout();
            FONT_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FONT_ASSEMBLER_DECIMAL_ADDRESS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FONT_STEP).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FONT_FIRST_LINE_NUMBER).BeginInit();
            FONT_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            groupBox8.SuspendLayout();
            LETTER_GROUP_BOX.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LETTER_PREVIEW_IMAGE).BeginInit();
            LETTER_DRAWING_OPTIONS.SuspendLayout();
            FONT_EXPORT_GROUP_BOX.SuspendLayout();
            FONT_EXPORT_MENU.SuspendLayout();
            SuspendLayout();
            // 
            // FONT_I_O_ERASE_ALL_LETTERS
            // 
            FONT_I_O_ERASE_ALL_LETTERS.Name = "FONT_I_O_ERASE_ALL_LETTERS";
            FONT_I_O_ERASE_ALL_LETTERS.Size = new Size(267, 26);
            FONT_I_O_ERASE_ALL_LETTERS.Text = "Erase all letters";
            FONT_I_O_ERASE_ALL_LETTERS.Click += FONT_I_O_ERASE_ALL_LETTERSClick;
            // 
            // ASSEMBLER_MENI
            // 
            ASSEMBLER_MENI.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_MENI.Items.AddRange(new ToolStripItem[] { SAVE_ASSEMBLER_DOCUMENT, LOAD_ASSEMBLER_DOCUMENT });
            ASSEMBLER_MENI.Name = "EXPORT_MENI";
            ASSEMBLER_MENI.RenderMode = ToolStripRenderMode.System;
            ASSEMBLER_MENI.Size = new Size(356, 56);
            // 
            // SAVE_ASSEMBLER_DOCUMENT
            // 
            SAVE_ASSEMBLER_DOCUMENT.Name = "SAVE_ASSEMBLER_DOCUMENT";
            SAVE_ASSEMBLER_DOCUMENT.Size = new Size(355, 26);
            SAVE_ASSEMBLER_DOCUMENT.Text = "Export to text document";
            SAVE_ASSEMBLER_DOCUMENT.Click += SAVE_ASSEMBLER_DOCUMENTClick;
            // 
            // LOAD_ASSEMBLER_DOCUMENT
            // 
            LOAD_ASSEMBLER_DOCUMENT.Name = "LOAD_ASSEMBLER_DOCUMENT";
            LOAD_ASSEMBLER_DOCUMENT.Size = new Size(355, 26);
            LOAD_ASSEMBLER_DOCUMENT.Text = "Import from text document";
            LOAD_ASSEMBLER_DOCUMENT.Click += LOAD_ASSEMBLER_DOCUMENTClick;
            // 
            // EXPORT_MENI
            // 
            EXPORT_MENI.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            EXPORT_MENI.Items.AddRange(new ToolStripItem[] { UPLOAD_TO_EMULATOR, toolStripSeparator16, SAVE_EXPORT_DOCUMENT, SAVE_TAP_DOCUMENT, toolStripSeparator11, CREATE_WAV });
            EXPORT_MENI.Name = "EXPORT_MENI";
            EXPORT_MENI.RenderMode = ToolStripRenderMode.System;
            EXPORT_MENI.Size = new Size(433, 120);
            // 
            // UPLOAD_TO_EMULATOR
            // 
            UPLOAD_TO_EMULATOR.Name = "UPLOAD_TO_EMULATOR";
            UPLOAD_TO_EMULATOR.Size = new Size(432, 26);
            UPLOAD_TO_EMULATOR.Text = "Upload to Emulator";
            UPLOAD_TO_EMULATOR.Click += UPLOAD_TO_EMULATORClick;
            // 
            // toolStripSeparator16
            // 
            toolStripSeparator16.Name = "toolStripSeparator16";
            toolStripSeparator16.Size = new Size(429, 6);
            // 
            // SAVE_EXPORT_DOCUMENT
            // 
            SAVE_EXPORT_DOCUMENT.Name = "SAVE_EXPORT_DOCUMENT";
            SAVE_EXPORT_DOCUMENT.Size = new Size(432, 26);
            SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            SAVE_EXPORT_DOCUMENT.Click += SAVE_EXPORT_DOCUMENTClick;
            // 
            // SAVE_TAP_DOCUMENT
            // 
            SAVE_TAP_DOCUMENT.Name = "SAVE_TAP_DOCUMENT";
            SAVE_TAP_DOCUMENT.Size = new Size(432, 26);
            SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";
            SAVE_TAP_DOCUMENT.Click += SAVE_TAP_DOCUMENTClick;
            // 
            // toolStripSeparator11
            // 
            toolStripSeparator11.Name = "toolStripSeparator11";
            toolStripSeparator11.Size = new Size(429, 6);
            // 
            // CREATE_WAV
            // 
            CREATE_WAV.Name = "CREATE_WAV";
            CREATE_WAV.Size = new Size(432, 26);
            CREATE_WAV.Text = "Create WAV";
            CREATE_WAV.Click += CREATE_WAV_ARCHIVE_Click;
            // 
            // LOAD_DIALOG
            // 
            LOAD_DIALOG.DefaultExt = "txt";
            LOAD_DIALOG.FileName = "Select document";
            LOAD_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            LOAD_DIALOG.InitialDirectory = "My documents";
            LOAD_DIALOG.RestoreDirectory = true;
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // SAVE_DIALOG
            // 
            SAVE_DIALOG.DefaultExt = "txt";
            SAVE_DIALOG.FileName = "Select  document";
            SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            SAVE_DIALOG.InitialDirectory = "My documents";
            SAVE_DIALOG.RestoreDirectory = true;
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // BASIC_MENI
            // 
            BASIC_MENI.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            BASIC_MENI.Items.AddRange(new ToolStripItem[] { Učitaj_i_Pokreni_u_Emulatoru_Opcija, toolStripSeparator15, Učitaj_U_Emulator_Opcija, toolStripSeparator12, Izvezi_U_TAP_Dokument_Opcija, toolStripSeparator4, Kreiraj_WAV_Opcija, toolStripSeparator13, Učitaj_Osnovni_Dokument_Opcija, Snimi_Osnovni_Dokument_Opcija, Snimi_Finalni_Dokument_Opcija });
            BASIC_MENI.Name = "Osnovni_Dokument_Meni";
            BASIC_MENI.RenderMode = ToolStripRenderMode.System;
            BASIC_MENI.ShowImageMargin = false;
            BASIC_MENI.Size = new Size(364, 210);
            // 
            // Učitaj_i_Pokreni_u_Emulatoru_Opcija
            // 
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Name = "Učitaj_i_Pokreni_u_Emulatoru_Opcija";
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Size = new Size(363, 26);
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Text = "Učitaj i Pokreni u Emulatoru";
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Visible = false;
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Click += Učitaj_i_Pokreni_u_Emulatoru_Opcija_Click;
            // 
            // toolStripSeparator15
            // 
            toolStripSeparator15.Name = "toolStripSeparator15";
            toolStripSeparator15.Size = new Size(360, 6);
            toolStripSeparator15.Visible = false;
            // 
            // Učitaj_U_Emulator_Opcija
            // 
            Učitaj_U_Emulator_Opcija.Name = "Učitaj_U_Emulator_Opcija";
            Učitaj_U_Emulator_Opcija.Size = new Size(363, 26);
            Učitaj_U_Emulator_Opcija.Text = "Učitaj u Emulator";
            Učitaj_U_Emulator_Opcija.Visible = false;
            Učitaj_U_Emulator_Opcija.Click += Učitaj_U_Emulator_Opcija_Click;
            // 
            // toolStripSeparator12
            // 
            toolStripSeparator12.Name = "toolStripSeparator12";
            toolStripSeparator12.Size = new Size(360, 6);
            toolStripSeparator12.Visible = false;
            // 
            // Izvezi_U_TAP_Dokument_Opcija
            // 
            Izvezi_U_TAP_Dokument_Opcija.Name = "Izvezi_U_TAP_Dokument_Opcija";
            Izvezi_U_TAP_Dokument_Opcija.Size = new Size(363, 26);
            Izvezi_U_TAP_Dokument_Opcija.Text = "Izvezi u TAP dokument";
            Izvezi_U_TAP_Dokument_Opcija.ToolTipText = " \r\n   PRVO POKREĆE OPCIJU ZA SNIMANJE OBA DOKUMENTA,   \r\n   A ZATIM I KONVERZIJU FINALNOG BASIC PROGRAMA         \r\n   U  TAP DOKUMENT.\r\n\r\n";
            Izvezi_U_TAP_Dokument_Opcija.Visible = false;
            Izvezi_U_TAP_Dokument_Opcija.Click += Izvezi_U_TAP_Dokument_OpcijaClick;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(360, 6);
            toolStripSeparator4.Visible = false;
            // 
            // Kreiraj_WAV_Opcija
            // 
            Kreiraj_WAV_Opcija.Name = "Kreiraj_WAV_Opcija";
            Kreiraj_WAV_Opcija.Size = new Size(363, 26);
            Kreiraj_WAV_Opcija.Text = "Kreiraj WAV";
            Kreiraj_WAV_Opcija.Visible = false;
            Kreiraj_WAV_Opcija.Click += CREATE_WAV_ARCHIVE_Click;
            // 
            // toolStripSeparator13
            // 
            toolStripSeparator13.Name = "toolStripSeparator13";
            toolStripSeparator13.Size = new Size(360, 6);
            toolStripSeparator13.Visible = false;
            // 
            // Učitaj_Osnovni_Dokument_Opcija
            // 
            Učitaj_Osnovni_Dokument_Opcija.Name = "Učitaj_Osnovni_Dokument_Opcija";
            Učitaj_Osnovni_Dokument_Opcija.Size = new Size(363, 26);
            Učitaj_Osnovni_Dokument_Opcija.Text = "Učitaj osnovni dokument";
            Učitaj_Osnovni_Dokument_Opcija.Click += Učitaj_Osnovni_Dokument_OpcijaClick;
            // 
            // Snimi_Osnovni_Dokument_Opcija
            // 
            Snimi_Osnovni_Dokument_Opcija.Name = "Snimi_Osnovni_Dokument_Opcija";
            Snimi_Osnovni_Dokument_Opcija.Size = new Size(363, 26);
            Snimi_Osnovni_Dokument_Opcija.Text = "Snimi osnovni dokument";
            Snimi_Osnovni_Dokument_Opcija.Click += Snimi_Osnovni_Dokument_OpcijaClick;
            // 
            // Snimi_Finalni_Dokument_Opcija
            // 
            Snimi_Finalni_Dokument_Opcija.Name = "Snimi_Finalni_Dokument_Opcija";
            Snimi_Finalni_Dokument_Opcija.Size = new Size(363, 26);
            Snimi_Finalni_Dokument_Opcija.Text = "Snimi finalni dokument";
            Snimi_Finalni_Dokument_Opcija.Visible = false;
            Snimi_Finalni_Dokument_Opcija.Click += Snimi_Numerisani_Dokument_OpcijaClick;
            // 
            // Učitaj_Dokument_Dijalog
            // 
            Učitaj_Dokument_Dijalog.DefaultExt = "txt";
            Učitaj_Dokument_Dijalog.FileName = "Novi dokument";
            Učitaj_Dokument_Dijalog.Filter = "Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            Učitaj_Dokument_Dijalog.InitialDirectory = "My documents";
            Učitaj_Dokument_Dijalog.RestoreDirectory = true;
            Učitaj_Dokument_Dijalog.SupportMultiDottedExtensions = true;
            // 
            // SNIMI_DOKUMENT_DIJALOG
            // 
            SNIMI_DOKUMENT_DIJALOG.DefaultExt = "txt";
            SNIMI_DOKUMENT_DIJALOG.FileName = "Novi dokument";
            SNIMI_DOKUMENT_DIJALOG.Filter = "Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = "My documents";
            SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;
            SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
            // 
            // SAVE_TAP_DIALOG
            // 
            SAVE_TAP_DIALOG.DefaultExt = "tap";
            SAVE_TAP_DIALOG.FileName = "Select  document";
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.InitialDirectory = "My documents";
            SAVE_TAP_DIALOG.RestoreDirectory = true;
            SAVE_TAP_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // label6
            // 
            label6.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label6.Location = new Point(6, 35);
            label6.Name = "label6";
            label6.Size = new Size(186, 26);
            label6.TabIndex = 1;
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(6, 67);
            label7.Name = "label7";
            label7.Size = new Size(186, 26);
            label7.TabIndex = 3;
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numericUpDown1
            // 
            numericUpDown1.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown1.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numericUpDown1.Location = new Point(198, 35);
            numericUpDown1.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(77, 29);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.TextAlign = HorizontalAlignment.Right;
            numericUpDown1.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // numericUpDown2
            // 
            numericUpDown2.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown2.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numericUpDown2.Location = new Point(198, 67);
            numericUpDown2.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            numericUpDown2.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(77, 29);
            numericUpDown2.TabIndex = 2;
            numericUpDown2.TextAlign = HorizontalAlignment.Right;
            numericUpDown2.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // label8
            // 
            label8.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label8.Location = new Point(6, 35);
            label8.Name = "label8";
            label8.Size = new Size(232, 26);
            label8.TabIndex = 1;
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numericUpDown3
            // 
            numericUpDown3.BorderStyle = BorderStyle.FixedSingle;
            numericUpDown3.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            numericUpDown3.Location = new Point(244, 35);
            numericUpDown3.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(77, 29);
            numericUpDown3.TabIndex = 0;
            numericUpDown3.TextAlign = HorizontalAlignment.Right;
            numericUpDown3.Value = new decimal(new int[] { 72, 0, 0, 0 });
            // 
            // IMAGE_EXPORT_MENU
            // 
            IMAGE_EXPORT_MENU.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_EXPORT_MENU.Items.AddRange(new ToolStripItem[] { UPLOAD_IMAGE_TO_EMULATOR, toolStripSeparator18, IMAGE_SAVE_EXPORT_DOCUMENT, IMAGE_SAVE_TAP_DOCUMENT, toolStripSeparator14, toolStripMenuItem2 });
            IMAGE_EXPORT_MENU.Name = "EXPORT_MENI";
            IMAGE_EXPORT_MENU.RenderMode = ToolStripRenderMode.System;
            IMAGE_EXPORT_MENU.Size = new Size(389, 120);
            // 
            // UPLOAD_IMAGE_TO_EMULATOR
            // 
            UPLOAD_IMAGE_TO_EMULATOR.Name = "UPLOAD_IMAGE_TO_EMULATOR";
            UPLOAD_IMAGE_TO_EMULATOR.Size = new Size(388, 26);
            UPLOAD_IMAGE_TO_EMULATOR.Text = "Upload to Emulator";
            UPLOAD_IMAGE_TO_EMULATOR.Click += UPLOAD_TO_EMULATORClick;
            // 
            // toolStripSeparator18
            // 
            toolStripSeparator18.Name = "toolStripSeparator18";
            toolStripSeparator18.Size = new Size(385, 6);
            // 
            // IMAGE_SAVE_EXPORT_DOCUMENT
            // 
            IMAGE_SAVE_EXPORT_DOCUMENT.Name = "IMAGE_SAVE_EXPORT_DOCUMENT";
            IMAGE_SAVE_EXPORT_DOCUMENT.Size = new Size(388, 26);
            IMAGE_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            IMAGE_SAVE_EXPORT_DOCUMENT.Click += IMAGE_SAVE_EXPORT_DOCUMENTClick;
            // 
            // IMAGE_SAVE_TAP_DOCUMENT
            // 
            IMAGE_SAVE_TAP_DOCUMENT.Name = "IMAGE_SAVE_TAP_DOCUMENT";
            IMAGE_SAVE_TAP_DOCUMENT.Size = new Size(388, 26);
            IMAGE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            IMAGE_SAVE_TAP_DOCUMENT.Click += IMAGE_SAVE_TAP_DOCUMENTClick;
            // 
            // toolStripSeparator14
            // 
            toolStripSeparator14.Name = "toolStripSeparator14";
            toolStripSeparator14.Size = new Size(385, 6);
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(388, 26);
            toolStripMenuItem2.Text = "Create WAV";
            toolStripMenuItem2.Click += CREATE_WAV_ARCHIVE_Click;
            // 
            // IMAGE_LOAD_DIALOG
            // 
            IMAGE_LOAD_DIALOG.DefaultExt = "bmp";
            IMAGE_LOAD_DIALOG.FileName = "Select image";
            IMAGE_LOAD_DIALOG.Filter = "Monochrome bitmap images|*.bmp|All files|*.*";
            IMAGE_LOAD_DIALOG.InitialDirectory = "ORAO IMAGES";
            IMAGE_LOAD_DIALOG.SupportMultiDottedExtensions = true;
            IMAGE_LOAD_DIALOG.Title = "Select monochrome image";
            // 
            // tabPage6
            // 
            tabPage6.BackColor = Color.White;
            tabPage6.Controls.Add(IMAGE_GROUPBOX);
            tabPage6.Controls.Add(IMAGE_DOCUMENT_OPTIONS_GROUPBOX);
            tabPage6.Controls.Add(IMAGE_EXPORT_DOCUMENT_GROUPBOX);
            tabPage6.Controls.Add(IMAGE_EXPORT_GROUP_BOX);
            tabPage6.Location = new Point(4, 4);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(1000, 701);
            tabPage6.TabIndex = 2;
            tabPage6.Text = "IMAGE IMPORTER";
            // 
            // IMAGE_GROUPBOX
            // 
            IMAGE_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            IMAGE_GROUPBOX.Controls.Add(IMAGE_BIT_NUMBERING_GROUPBOX);
            IMAGE_GROUPBOX.Controls.Add(IMAGE_BACKGROUND_GROUPBOX);
            IMAGE_GROUPBOX.Controls.Add(COMPRESSION_METHOD_GROUPBOX);
            IMAGE_GROUPBOX.Controls.Add(CONVERSION_METHOD_GROUPBOX);
            IMAGE_GROUPBOX.Controls.Add(IMAGE_PICTUREBOX);
            IMAGE_GROUPBOX.Controls.Add(LOAD_IMAGE_BUTTON);
            IMAGE_GROUPBOX.Location = new Point(479, 6);
            IMAGE_GROUPBOX.MinimumSize = new Size(300, 685);
            IMAGE_GROUPBOX.Name = "IMAGE_GROUPBOX";
            IMAGE_GROUPBOX.Size = new Size(300, 685);
            IMAGE_GROUPBOX.TabIndex = 11;
            IMAGE_GROUPBOX.TabStop = false;
            IMAGE_GROUPBOX.Text = "IMAGE";
            // 
            // IMAGE_BIT_NUMBERING_GROUPBOX
            // 
            IMAGE_BIT_NUMBERING_GROUPBOX.Controls.Add(IMAGE_LSB_0);
            IMAGE_BIT_NUMBERING_GROUPBOX.Controls.Add(IMAGE_MSB_0);
            IMAGE_BIT_NUMBERING_GROUPBOX.Location = new Point(10, 416);
            IMAGE_BIT_NUMBERING_GROUPBOX.Name = "IMAGE_BIT_NUMBERING_GROUPBOX";
            IMAGE_BIT_NUMBERING_GROUPBOX.Size = new Size(280, 81);
            IMAGE_BIT_NUMBERING_GROUPBOX.TabIndex = 8;
            IMAGE_BIT_NUMBERING_GROUPBOX.TabStop = false;
            IMAGE_BIT_NUMBERING_GROUPBOX.Text = "Bit numbering";
            // 
            // IMAGE_LSB_0
            // 
            IMAGE_LSB_0.Location = new Point(19, 48);
            IMAGE_LSB_0.Name = "IMAGE_LSB_0";
            IMAGE_LSB_0.Size = new Size(243, 24);
            IMAGE_LSB_0.TabIndex = 1;
            IMAGE_LSB_0.Text = "LSBo - sprite";
            IMAGE_LSB_0.UseVisualStyleBackColor = true;
            // 
            // IMAGE_MSB_0
            // 
            IMAGE_MSB_0.Checked = true;
            IMAGE_MSB_0.Location = new Point(19, 22);
            IMAGE_MSB_0.Name = "IMAGE_MSB_0";
            IMAGE_MSB_0.Size = new Size(243, 24);
            IMAGE_MSB_0.TabIndex = 0;
            IMAGE_MSB_0.TabStop = true;
            IMAGE_MSB_0.Text = "MSBo - raster,font";
            IMAGE_MSB_0.UseVisualStyleBackColor = true;
            IMAGE_MSB_0.CheckedChanged += IMAGE_MSB_0CheckedChanged;
            // 
            // IMAGE_BACKGROUND_GROUPBOX
            // 
            IMAGE_BACKGROUND_GROUPBOX.Controls.Add(IMAGE_BACKGORUND_WHITE_BUTTON);
            IMAGE_BACKGROUND_GROUPBOX.Controls.Add(IMAGE_BACKGROUND_BLACK_BUTTON);
            IMAGE_BACKGROUND_GROUPBOX.Enabled = false;
            IMAGE_BACKGROUND_GROUPBOX.Location = new Point(10, 599);
            IMAGE_BACKGROUND_GROUPBOX.Name = "IMAGE_BACKGROUND_GROUPBOX";
            IMAGE_BACKGROUND_GROUPBOX.Size = new Size(280, 75);
            IMAGE_BACKGROUND_GROUPBOX.TabIndex = 2;
            IMAGE_BACKGROUND_GROUPBOX.TabStop = false;
            IMAGE_BACKGROUND_GROUPBOX.Text = "Image background";
            // 
            // IMAGE_BACKGORUND_WHITE_BUTTON
            // 
            IMAGE_BACKGORUND_WHITE_BUTTON.Checked = true;
            IMAGE_BACKGORUND_WHITE_BUTTON.Location = new Point(27, 45);
            IMAGE_BACKGORUND_WHITE_BUTTON.Name = "IMAGE_BACKGORUND_WHITE_BUTTON";
            IMAGE_BACKGORUND_WHITE_BUTTON.Size = new Size(235, 24);
            IMAGE_BACKGORUND_WHITE_BUTTON.TabIndex = 1;
            IMAGE_BACKGORUND_WHITE_BUTTON.TabStop = true;
            IMAGE_BACKGORUND_WHITE_BUTTON.Text = "white";
            IMAGE_BACKGORUND_WHITE_BUTTON.UseVisualStyleBackColor = true;
            // 
            // IMAGE_BACKGROUND_BLACK_BUTTON
            // 
            IMAGE_BACKGROUND_BLACK_BUTTON.Location = new Point(27, 20);
            IMAGE_BACKGROUND_BLACK_BUTTON.Name = "IMAGE_BACKGROUND_BLACK_BUTTON";
            IMAGE_BACKGROUND_BLACK_BUTTON.Size = new Size(235, 24);
            IMAGE_BACKGROUND_BLACK_BUTTON.TabIndex = 0;
            IMAGE_BACKGROUND_BLACK_BUTTON.Text = "black";
            IMAGE_BACKGROUND_BLACK_BUTTON.UseVisualStyleBackColor = true;
            IMAGE_BACKGROUND_BLACK_BUTTON.CheckedChanged += IMAGE_BACKGROUND_BLACK_BUTTONCheckedChanged;
            // 
            // COMPRESSION_METHOD_GROUPBOX
            // 
            COMPRESSION_METHOD_GROUPBOX.Controls.Add(ASSEMBLER_COMPRESION_METHOD);
            COMPRESSION_METHOD_GROUPBOX.Controls.Add(IMAGE_COMPRESSION);
            COMPRESSION_METHOD_GROUPBOX.Controls.Add(BASIC_COMPRESSION_METHOD);
            COMPRESSION_METHOD_GROUPBOX.Location = new Point(10, 503);
            COMPRESSION_METHOD_GROUPBOX.Name = "COMPRESSION_METHOD_GROUPBOX";
            COMPRESSION_METHOD_GROUPBOX.Size = new Size(280, 92);
            COMPRESSION_METHOD_GROUPBOX.TabIndex = 2;
            COMPRESSION_METHOD_GROUPBOX.TabStop = false;
            COMPRESSION_METHOD_GROUPBOX.Text = "Compression method";
            // 
            // ASSEMBLER_COMPRESION_METHOD
            // 
            ASSEMBLER_COMPRESION_METHOD.Location = new Point(25, 43);
            ASSEMBLER_COMPRESION_METHOD.Name = "ASSEMBLER_COMPRESION_METHOD";
            ASSEMBLER_COMPRESION_METHOD.Size = new Size(237, 24);
            ASSEMBLER_COMPRESION_METHOD.TabIndex = 3;
            ASSEMBLER_COMPRESION_METHOD.Text = "assembler";
            ASSEMBLER_COMPRESION_METHOD.UseVisualStyleBackColor = true;
            // 
            // IMAGE_COMPRESSION
            // 
            IMAGE_COMPRESSION.Location = new Point(25, 66);
            IMAGE_COMPRESSION.Name = "IMAGE_COMPRESSION";
            IMAGE_COMPRESSION.Size = new Size(237, 24);
            IMAGE_COMPRESSION.TabIndex = 1;
            IMAGE_COMPRESSION.Text = "use compression";
            IMAGE_COMPRESSION.UseVisualStyleBackColor = true;
            IMAGE_COMPRESSION.CheckedChanged += IMAGE_COMPRESSIONCheckedChanged;
            // 
            // BASIC_COMPRESSION_METHOD
            // 
            BASIC_COMPRESSION_METHOD.Checked = true;
            BASIC_COMPRESSION_METHOD.Location = new Point(25, 20);
            BASIC_COMPRESSION_METHOD.Name = "BASIC_COMPRESSION_METHOD";
            BASIC_COMPRESSION_METHOD.Size = new Size(237, 24);
            BASIC_COMPRESSION_METHOD.TabIndex = 2;
            BASIC_COMPRESSION_METHOD.TabStop = true;
            BASIC_COMPRESSION_METHOD.Text = "basic";
            BASIC_COMPRESSION_METHOD.UseVisualStyleBackColor = true;
            BASIC_COMPRESSION_METHOD.CheckedChanged += BASIC_COMPRESSION_METHODCheckedChanged;
            // 
            // CONVERSION_METHOD_GROUPBOX
            // 
            CONVERSION_METHOD_GROUPBOX.Controls.Add(IMAGE_CONVERSION_METHOD_LINE_ARRAY);
            CONVERSION_METHOD_GROUPBOX.Controls.Add(IMAGE_CONVERSION_METHOD_BYTE_ARRAY);
            CONVERSION_METHOD_GROUPBOX.Location = new Point(10, 329);
            CONVERSION_METHOD_GROUPBOX.Name = "CONVERSION_METHOD_GROUPBOX";
            CONVERSION_METHOD_GROUPBOX.Size = new Size(280, 74);
            CONVERSION_METHOD_GROUPBOX.TabIndex = 7;
            CONVERSION_METHOD_GROUPBOX.TabStop = false;
            CONVERSION_METHOD_GROUPBOX.Text = "Conversion method";
            // 
            // IMAGE_CONVERSION_METHOD_LINE_ARRAY
            // 
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Location = new Point(19, 45);
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Name = "IMAGE_CONVERSION_METHOD_LINE_ARRAY";
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Size = new Size(243, 24);
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.TabIndex = 1;
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Text = "line array";
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.UseVisualStyleBackColor = true;
            // 
            // IMAGE_CONVERSION_METHOD_BYTE_ARRAY
            // 
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Location = new Point(19, 19);
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Name = "IMAGE_CONVERSION_METHOD_BYTE_ARRAY";
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Size = new Size(243, 24);
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.TabIndex = 0;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.TabStop = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Text = "byte array";
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.UseVisualStyleBackColor = true;
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.CheckedChanged += IMAGE_CONVERSION_METHOD_BYTE_ARRAYCheckedChanged;
            // 
            // IMAGE_PICTUREBOX
            // 
            IMAGE_PICTUREBOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IMAGE_PICTUREBOX.BackColor = Color.White;
            IMAGE_PICTUREBOX.BorderStyle = BorderStyle.FixedSingle;
            IMAGE_PICTUREBOX.Image = (Image)resources.GetObject("IMAGE_PICTUREBOX.Image");
            IMAGE_PICTUREBOX.Location = new Point(23, 28);
            IMAGE_PICTUREBOX.MaximumSize = new Size(255, 255);
            IMAGE_PICTUREBOX.MinimumSize = new Size(255, 255);
            IMAGE_PICTUREBOX.Name = "IMAGE_PICTUREBOX";
            IMAGE_PICTUREBOX.Size = new Size(255, 255);
            IMAGE_PICTUREBOX.SizeMode = PictureBoxSizeMode.CenterImage;
            IMAGE_PICTUREBOX.TabIndex = 0;
            IMAGE_PICTUREBOX.TabStop = false;
            // 
            // LOAD_IMAGE_BUTTON
            // 
            LOAD_IMAGE_BUTTON.Anchor = AnchorStyles.Top;
            LOAD_IMAGE_BUTTON.FlatStyle = FlatStyle.System;
            LOAD_IMAGE_BUTTON.Location = new Point(10, 289);
            LOAD_IMAGE_BUTTON.Name = "LOAD_IMAGE_BUTTON";
            LOAD_IMAGE_BUTTON.Size = new Size(280, 27);
            LOAD_IMAGE_BUTTON.TabIndex = 1;
            LOAD_IMAGE_BUTTON.Text = "LOAD IMAGE";
            LOAD_IMAGE_BUTTON.UseVisualStyleBackColor = true;
            LOAD_IMAGE_BUTTON.Click += LOAD_IMAGE_BUTTONClick;
            // 
            // IMAGE_DOCUMENT_OPTIONS_GROUPBOX
            // 
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label12);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IMAGE_ASSEMBLER_DECIMAL_ADDRESS);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label11);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IMAGE_SET_LINE_NUMBERS);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label9);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IMAGE_STEP);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IMAGE_FIRST_LINE_NUMBER);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label10);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Location = new Point(791, 193);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.MinimumSize = new Size(201, 498);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Name = "IMAGE_DOCUMENT_OPTIONS_GROUPBOX";
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Size = new Size(201, 498);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 10;
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // label12
            // 
            label12.Enabled = false;
            label12.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label12.Location = new Point(6, 366);
            label12.Name = "label12";
            label12.Size = new Size(194, 85);
            label12.TabIndex = 17;
            label12.Text = "ASSEMBLER first line decimal ADDRESS value";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new Point(65, 331);
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS";
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new Size(90, 26);
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += IMAGE_HEXDUMP_HEXADECIMAL_ADDRESSKeyPress;
            // 
            // IMAGE_ASSEMBLER_DECIMAL_ADDRESS
            // 
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = BorderStyle.FixedSingle;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Location = new Point(65, 454);
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Name = "IMAGE_ASSEMBLER_DECIMAL_ADDRESS";
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Size = new Size(108, 26);
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] { 24576, 0, 0, 0 });
            IMAGE_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += IMAGE_HEXDUMP_DECIMAL_ADDRESSValueChanged;
            // 
            // label11
            // 
            label11.Enabled = false;
            label11.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label11.Location = new Point(6, 246);
            label11.Name = "label11";
            label11.Size = new Size(194, 85);
            label11.TabIndex = 15;
            label11.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IMAGE_SET_LINE_NUMBERS
            // 
            IMAGE_SET_LINE_NUMBERS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_SET_LINE_NUMBERS.Location = new Point(16, 28);
            IMAGE_SET_LINE_NUMBERS.Name = "IMAGE_SET_LINE_NUMBERS";
            IMAGE_SET_LINE_NUMBERS.Size = new Size(167, 68);
            IMAGE_SET_LINE_NUMBERS.TabIndex = 13;
            IMAGE_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            IMAGE_SET_LINE_NUMBERS.TextAlign = ContentAlignment.MiddleCenter;
            IMAGE_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            IMAGE_SET_LINE_NUMBERS.CheckedChanged += IMAGE_SET_LINE_NUMBERSCheckedChanged;
            // 
            // label9
            // 
            label9.Enabled = false;
            label9.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label9.Location = new Point(43, 192);
            label9.Name = "label9";
            label9.Size = new Size(150, 22);
            label9.TabIndex = 6;
            label9.Text = "Step";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IMAGE_STEP
            // 
            IMAGE_STEP.BorderStyle = BorderStyle.FixedSingle;
            IMAGE_STEP.Enabled = false;
            IMAGE_STEP.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_STEP.Location = new Point(96, 217);
            IMAGE_STEP.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            IMAGE_STEP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            IMAGE_STEP.Name = "IMAGE_STEP";
            IMAGE_STEP.Size = new Size(77, 26);
            IMAGE_STEP.TabIndex = 4;
            IMAGE_STEP.TextAlign = HorizontalAlignment.Right;
            IMAGE_STEP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            IMAGE_STEP.ValueChanged += IMAGE_STEPValueChanged;
            // 
            // IMAGE_FIRST_LINE_NUMBER
            // 
            IMAGE_FIRST_LINE_NUMBER.BorderStyle = BorderStyle.FixedSingle;
            IMAGE_FIRST_LINE_NUMBER.Enabled = false;
            IMAGE_FIRST_LINE_NUMBER.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_FIRST_LINE_NUMBER.Location = new Point(96, 154);
            IMAGE_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            IMAGE_FIRST_LINE_NUMBER.Name = "IMAGE_FIRST_LINE_NUMBER";
            IMAGE_FIRST_LINE_NUMBER.Size = new Size(77, 26);
            IMAGE_FIRST_LINE_NUMBER.TabIndex = 3;
            IMAGE_FIRST_LINE_NUMBER.TextAlign = HorizontalAlignment.Right;
            IMAGE_FIRST_LINE_NUMBER.Value = new decimal(new int[] { 10, 0, 0, 0 });
            IMAGE_FIRST_LINE_NUMBER.ValueChanged += IMAGE_FIRST_LINE_NUMBERValueChanged;
            // 
            // label10
            // 
            label10.Enabled = false;
            label10.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.Location = new Point(43, 87);
            label10.Name = "label10";
            label10.Size = new Size(150, 64);
            label10.TabIndex = 5;
            label10.Text = "First line number";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // IMAGE_EXPORT_DOCUMENT_GROUPBOX
            // 
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(IMAGE_ASSEMBLER_BUTTON);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(IMAGE_HEXDUMP_BUTTON);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(IMAGE_BASIC_BUTTON);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(IMAGE_UPDATE_BUTTON);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Location = new Point(791, 6);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new Size(201, 180);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Name = "IMAGE_EXPORT_DOCUMENT_GROUPBOX";
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Size = new Size(201, 180);
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 9;
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // IMAGE_ASSEMBLER_BUTTON
            // 
            IMAGE_ASSEMBLER_BUTTON.Location = new Point(16, 54);
            IMAGE_ASSEMBLER_BUTTON.Name = "IMAGE_ASSEMBLER_BUTTON";
            IMAGE_ASSEMBLER_BUTTON.Size = new Size(167, 22);
            IMAGE_ASSEMBLER_BUTTON.TabIndex = 1;
            IMAGE_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            IMAGE_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            IMAGE_ASSEMBLER_BUTTON.CheckedChanged += IMAGE_ASSEMBLER_BUTTONCheckedChanged;
            // 
            // IMAGE_HEXDUMP_BUTTON
            // 
            IMAGE_HEXDUMP_BUTTON.Location = new Point(16, 80);
            IMAGE_HEXDUMP_BUTTON.Name = "IMAGE_HEXDUMP_BUTTON";
            IMAGE_HEXDUMP_BUTTON.Size = new Size(167, 22);
            IMAGE_HEXDUMP_BUTTON.TabIndex = 0;
            IMAGE_HEXDUMP_BUTTON.Text = "HEX DUMP";
            IMAGE_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            IMAGE_HEXDUMP_BUTTON.CheckedChanged += IMAGE_HEXDUMP_BUTTONCheckedChanged;
            // 
            // IMAGE_BASIC_BUTTON
            // 
            IMAGE_BASIC_BUTTON.Checked = true;
            IMAGE_BASIC_BUTTON.Location = new Point(16, 28);
            IMAGE_BASIC_BUTTON.Name = "IMAGE_BASIC_BUTTON";
            IMAGE_BASIC_BUTTON.Size = new Size(167, 22);
            IMAGE_BASIC_BUTTON.TabIndex = 0;
            IMAGE_BASIC_BUTTON.TabStop = true;
            IMAGE_BASIC_BUTTON.Text = "BASIC";
            IMAGE_BASIC_BUTTON.UseVisualStyleBackColor = true;
            IMAGE_BASIC_BUTTON.CheckedChanged += IMAGE_BASIC_BUTTONCheckedChanged;
            // 
            // IMAGE_UPDATE_BUTTON
            // 
            IMAGE_UPDATE_BUTTON.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IMAGE_UPDATE_BUTTON.Location = new Point(16, 119);
            IMAGE_UPDATE_BUTTON.Name = "IMAGE_UPDATE_BUTTON";
            IMAGE_UPDATE_BUTTON.Size = new Size(177, 50);
            IMAGE_UPDATE_BUTTON.TabIndex = 0;
            IMAGE_UPDATE_BUTTON.TabStop = false;
            IMAGE_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            IMAGE_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            IMAGE_UPDATE_BUTTON.Click += IMAGE_UPDATE_BUTTONClick;
            // 
            // IMAGE_EXPORT_GROUP_BOX
            // 
            IMAGE_EXPORT_GROUP_BOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            IMAGE_EXPORT_GROUP_BOX.Controls.Add(IMAGE_EXPORT_DOCUMENT);
            IMAGE_EXPORT_GROUP_BOX.Location = new Point(8, 6);
            IMAGE_EXPORT_GROUP_BOX.MinimumSize = new Size(464, 685);
            IMAGE_EXPORT_GROUP_BOX.Name = "IMAGE_EXPORT_GROUP_BOX";
            IMAGE_EXPORT_GROUP_BOX.Size = new Size(464, 685);
            IMAGE_EXPORT_GROUP_BOX.TabIndex = 5;
            IMAGE_EXPORT_GROUP_BOX.TabStop = false;
            IMAGE_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // IMAGE_EXPORT_DOCUMENT
            // 
            IMAGE_EXPORT_DOCUMENT.BackColor = Color.White;
            IMAGE_EXPORT_DOCUMENT.BorderStyle = BorderStyle.FixedSingle;
            IMAGE_EXPORT_DOCUMENT.ContextMenuStrip = IMAGE_EXPORT_MENU;
            IMAGE_EXPORT_DOCUMENT.Dock = DockStyle.Fill;
            IMAGE_EXPORT_DOCUMENT.GutterBackColor = Color.FromArgb(20, 56, 128);
            IMAGE_EXPORT_DOCUMENT.GutterForeColor = Color.White;
            IMAGE_EXPORT_DOCUMENT.Location = new Point(3, 25);
            IMAGE_EXPORT_DOCUMENT.MaxLength = 65536;
            IMAGE_EXPORT_DOCUMENT.Name = "IMAGE_EXPORT_DOCUMENT";
            IMAGE_EXPORT_DOCUMENT.ReadOnly = true;
            IMAGE_EXPORT_DOCUMENT.Size = new Size(458, 657);
            IMAGE_EXPORT_DOCUMENT.TabIndex = 0;
            IMAGE_EXPORT_DOCUMENT.TabStop = false;
            IMAGE_EXPORT_DOCUMENT.Text = resources.GetString("IMAGE_EXPORT_DOCUMENT.Text");
            IMAGE_EXPORT_DOCUMENT.KeyDown += IMAGE_EXPORT_DOCUMENTKeyDown;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(BASIC_TAB);
            tabPage2.Location = new Point(4, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1000, 701);
            tabPage2.TabIndex = 1;
            tabPage2.Text = " BASIC ";
            // 
            // BASIC_TAB
            // 
            BASIC_TAB.Controls.Add(tabPage3);
            BASIC_TAB.Controls.Add(tabPage4);
            BASIC_TAB.Controls.Add(tabPage5);
            BASIC_TAB.Dock = DockStyle.Fill;
            BASIC_TAB.HotTrack = true;
            BASIC_TAB.Location = new Point(3, 3);
            BASIC_TAB.Name = "BASIC_TAB";
            BASIC_TAB.SelectedIndex = 0;
            BASIC_TAB.Size = new Size(994, 695);
            BASIC_TAB.TabIndex = 1;
            BASIC_TAB.SelectedIndexChanged += BASIC_TABSelectedIndexChanged;
            BASIC_TAB.Selecting += BASIC_TABSelecting;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(Provera_Sintakse_Brojač_1);
            tabPage3.Controls.Add(Labela_Provera_Sintakse_1);
            tabPage3.Controls.Add(Izvorni_Program);
            tabPage3.Location = new Point(4, 30);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(986, 661);
            tabPage3.TabIndex = 1;
            tabPage3.Text = " Pregled osnovnog dokumenta ";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // Provera_Sintakse_Brojač_1
            // 
            Provera_Sintakse_Brojač_1.Anchor = AnchorStyles.None;
            Provera_Sintakse_Brojač_1.Location = new Point(323, 324);
            Provera_Sintakse_Brojač_1.Name = "Provera_Sintakse_Brojač_1";
            Provera_Sintakse_Brojač_1.Size = new Size(339, 23);
            Provera_Sintakse_Brojač_1.Step = 1;
            Provera_Sintakse_Brojač_1.Style = ProgressBarStyle.Continuous;
            Provera_Sintakse_Brojač_1.TabIndex = 11;
            Provera_Sintakse_Brojač_1.Visible = false;
            // 
            // Labela_Provera_Sintakse_1
            // 
            Labela_Provera_Sintakse_1.Anchor = AnchorStyles.None;
            Labela_Provera_Sintakse_1.BackColor = Color.White;
            Labela_Provera_Sintakse_1.BorderStyle = BorderStyle.FixedSingle;
            Labela_Provera_Sintakse_1.Cursor = Cursors.WaitCursor;
            Labela_Provera_Sintakse_1.Location = new Point(309, 299);
            Labela_Provera_Sintakse_1.Name = "Labela_Provera_Sintakse_1";
            Labela_Provera_Sintakse_1.Size = new Size(368, 62);
            Labela_Provera_Sintakse_1.TabIndex = 12;
            Labela_Provera_Sintakse_1.Text = "Provera Sintakse";
            Labela_Provera_Sintakse_1.TextAlign = ContentAlignment.TopCenter;
            Labela_Provera_Sintakse_1.Visible = false;
            // 
            // Izvorni_Program
            // 
            Izvorni_Program.AllowDrop = true;
            Izvorni_Program.BorderStyle = BorderStyle.FixedSingle;
            Izvorni_Program.ContextMenuStrip = BASIC_MENI;
            Izvorni_Program.Dock = DockStyle.Fill;
            Izvorni_Program.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Izvorni_Program.GutterBackColor = Color.FromArgb(20, 56, 128);
            Izvorni_Program.GutterForeColor = Color.White;
            Izvorni_Program.HighlightLabels = true;
            Izvorni_Program.LineCommentKeyword = "REM";
            Izvorni_Program.Location = new Point(3, 3);
            Izvorni_Program.Name = "Izvorni_Program";
            Izvorni_Program.ParseMode = BasicParseMode.OsnovniDokument;
            Izvorni_Program.ScrollBars = ScrollBars.Vertical;
            Izvorni_Program.Size = new Size(980, 655);
            Izvorni_Program.TabIndex = 0;
            Izvorni_Program.Text = "        REM  Osnovni dokument\r\n        CLS\r\n        I=0\r\n:L1:    PRINT I;\".\"\r\n        I=I+1\r\n        IF I<10 THEN :L1:\r\n        END";
            Izvorni_Program.KeyDown += Osnovni_DokumentKeyDown;
            Izvorni_Program.KeyPress += Osnovni_DokumentKeyPress;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(Numerisani_Program);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(986, 667);
            tabPage4.TabIndex = 2;
            tabPage4.Text = " Pregled finalnog dokumenta ";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // Numerisani_Program
            // 
            Numerisani_Program.BackColor = Color.White;
            Numerisani_Program.BorderStyle = BorderStyle.FixedSingle;
            Numerisani_Program.ContextMenuStrip = BASIC_MENI;
            Numerisani_Program.Dock = DockStyle.Fill;
            Numerisani_Program.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Numerisani_Program.GutterBackColor = Color.FromArgb(20, 56, 128);
            Numerisani_Program.GutterForeColor = Color.White;
            Numerisani_Program.HighlightLabels = true;
            Numerisani_Program.LineCommentKeyword = "REM";
            Numerisani_Program.Location = new Point(3, 3);
            Numerisani_Program.Name = "Numerisani_Program";
            Numerisani_Program.ParseMode = BasicParseMode.FinalniDokument;
            Numerisani_Program.ScrollBars = ScrollBars.Vertical;
            Numerisani_Program.Size = new Size(980, 661);
            Numerisani_Program.TabIndex = 1;
            Numerisani_Program.Text = "10 REM  Obrađeni dokument\r\n20 CLS\r\n30 I=0\r\n40 PRINT I;\".\"\r\n50 I=I+1\r\n60 IF I=10 THEN 40\r\n70 END";
            Numerisani_Program.KeyDown += Numerisani_ProgramKeyDown;
            Numerisani_Program.KeyPress += Numerisani_ProgramKeyPress;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(Provera_Sintakse_Brojač);
            tabPage5.Controls.Add(Labela_Provera_Sintakse);
            tabPage5.Controls.Add(groupBox6);
            tabPage5.Controls.Add(groupBox4);
            tabPage5.Controls.Add(groupBox3);
            tabPage5.Controls.Add(groupBox2);
            tabPage5.Controls.Add(groupBox1);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(986, 667);
            tabPage5.TabIndex = 3;
            tabPage5.Text = " Opcije ";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // Provera_Sintakse_Brojač
            // 
            Provera_Sintakse_Brojač.Anchor = AnchorStyles.None;
            Provera_Sintakse_Brojač.Location = new Point(531, 555);
            Provera_Sintakse_Brojač.Name = "Provera_Sintakse_Brojač";
            Provera_Sintakse_Brojač.Size = new Size(339, 23);
            Provera_Sintakse_Brojač.Step = 1;
            Provera_Sintakse_Brojač.Style = ProgressBarStyle.Continuous;
            Provera_Sintakse_Brojač.TabIndex = 9;
            Provera_Sintakse_Brojač.Visible = false;
            // 
            // Labela_Provera_Sintakse
            // 
            Labela_Provera_Sintakse.Anchor = AnchorStyles.None;
            Labela_Provera_Sintakse.BackColor = Color.White;
            Labela_Provera_Sintakse.BorderStyle = BorderStyle.FixedSingle;
            Labela_Provera_Sintakse.Cursor = Cursors.WaitCursor;
            Labela_Provera_Sintakse.Location = new Point(517, 530);
            Labela_Provera_Sintakse.Name = "Labela_Provera_Sintakse";
            Labela_Provera_Sintakse.Size = new Size(368, 62);
            Labela_Provera_Sintakse.TabIndex = 10;
            Labela_Provera_Sintakse.Text = "Provera Sintakse";
            Labela_Provera_Sintakse.TextAlign = ContentAlignment.TopCenter;
            Labela_Provera_Sintakse.Visible = false;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(Ukloni_REM_Komentare);
            groupBox6.Controls.Add(Ukloni_Space_Karaktere);
            groupBox6.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox6.Location = new Point(9, 129);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(480, 108);
            groupBox6.TabIndex = 8;
            groupBox6.TabStop = false;
            groupBox6.Text = "Kompresija programskog koda";
            // 
            // Ukloni_REM_Komentare
            // 
            Ukloni_REM_Komentare.Font = new Font("Courier New", 12F);
            Ukloni_REM_Komentare.Location = new Point(38, 64);
            Ukloni_REM_Komentare.Name = "Ukloni_REM_Komentare";
            Ukloni_REM_Komentare.Size = new Size(436, 30);
            Ukloni_REM_Komentare.TabIndex = 8;
            Ukloni_REM_Komentare.Text = "Zameni REM komentare ':'";
            Ukloni_REM_Komentare.UseVisualStyleBackColor = true;
            // 
            // Ukloni_Space_Karaktere
            // 
            Ukloni_Space_Karaktere.Font = new Font("Courier New", 12F);
            Ukloni_Space_Karaktere.Location = new Point(38, 28);
            Ukloni_Space_Karaktere.Name = "Ukloni_Space_Karaktere";
            Ukloni_Space_Karaktere.Size = new Size(436, 30);
            Ukloni_Space_Karaktere.TabIndex = 2;
            Ukloni_Space_Karaktere.Text = "Ukloni 'space' karaktere";
            Ukloni_Space_Karaktere.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(Proveri_Sintaksu_Finalnog_Dokumenta);
            groupBox4.Controls.Add(Proveri_Sintaksu_Osnovnog_Dokumenta);
            groupBox4.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox4.Location = new Point(9, 15);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(480, 108);
            groupBox4.TabIndex = 7;
            groupBox4.TabStop = false;
            groupBox4.Text = "Provera BASIC sintakse";
            // 
            // Proveri_Sintaksu_Finalnog_Dokumenta
            // 
            Proveri_Sintaksu_Finalnog_Dokumenta.Checked = true;
            Proveri_Sintaksu_Finalnog_Dokumenta.CheckState = CheckState.Checked;
            Proveri_Sintaksu_Finalnog_Dokumenta.Font = new Font("Courier New", 12F);
            Proveri_Sintaksu_Finalnog_Dokumenta.Location = new Point(38, 64);
            Proveri_Sintaksu_Finalnog_Dokumenta.Name = "Proveri_Sintaksu_Finalnog_Dokumenta";
            Proveri_Sintaksu_Finalnog_Dokumenta.Size = new Size(436, 30);
            Proveri_Sintaksu_Finalnog_Dokumenta.TabIndex = 8;
            Proveri_Sintaksu_Finalnog_Dokumenta.Text = "Finalni dokument";
            Proveri_Sintaksu_Finalnog_Dokumenta.UseVisualStyleBackColor = true;
            Proveri_Sintaksu_Finalnog_Dokumenta.CheckedChanged += Proveri_Sintaksu_Finalnog_Dokumenta_CheckedChanged;
            // 
            // Proveri_Sintaksu_Osnovnog_Dokumenta
            // 
            Proveri_Sintaksu_Osnovnog_Dokumenta.Checked = true;
            Proveri_Sintaksu_Osnovnog_Dokumenta.CheckState = CheckState.Checked;
            Proveri_Sintaksu_Osnovnog_Dokumenta.Font = new Font("Courier New", 12F);
            Proveri_Sintaksu_Osnovnog_Dokumenta.Location = new Point(38, 28);
            Proveri_Sintaksu_Osnovnog_Dokumenta.Name = "Proveri_Sintaksu_Osnovnog_Dokumenta";
            Proveri_Sintaksu_Osnovnog_Dokumenta.Size = new Size(436, 30);
            Proveri_Sintaksu_Osnovnog_Dokumenta.TabIndex = 2;
            Proveri_Sintaksu_Osnovnog_Dokumenta.Text = "Osnovni dokument";
            Proveri_Sintaksu_Osnovnog_Dokumenta.UseVisualStyleBackColor = true;
            Proveri_Sintaksu_Osnovnog_Dokumenta.CheckedChanged += Proveri_Sintaksu_Osnovnog_Dokumenta_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(BASIC_YUSCII_CODE_TABLE_CHECKBOX);
            groupBox3.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox3.Location = new Point(498, 15);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(482, 108);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Kodna strana finalnog dokumenta";
            // 
            // BASIC_YUSCII_CODE_TABLE_CHECKBOX
            // 
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked = true;
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.CheckState = CheckState.Checked;
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Font = new Font("Courier New", 12F);
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Location = new Point(41, 43);
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Name = "BASIC_YUSCII_CODE_TABLE_CHECKBOX";
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Size = new Size(435, 30);
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.TabIndex = 2;
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Text = "YUSCII windows-1251";
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label21);
            groupBox2.Controls.Add(Maksimalno_Karaktera_Finalni_Dokument);
            groupBox2.Controls.Add(Finalni_Dokument_Maksimalno_Karaktera_U_Liniji);
            groupBox2.Controls.Add(Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(Maksimalno_Karaktera_Osnovni_Dokument);
            groupBox2.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox2.Location = new Point(498, 129);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(482, 361);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Provera dužine linija";
            // 
            // label21
            // 
            label21.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label21.Location = new Point(57, 214);
            label21.Name = "label21";
            label21.Size = new Size(419, 26);
            label21.TabIndex = 12;
            label21.Text = "Maksimalno karaktera";
            label21.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Maksimalno_Karaktera_Finalni_Dokument
            // 
            Maksimalno_Karaktera_Finalni_Dokument.BorderStyle = BorderStyle.FixedSingle;
            Maksimalno_Karaktera_Finalni_Dokument.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Maksimalno_Karaktera_Finalni_Dokument.Location = new Point(57, 246);
            Maksimalno_Karaktera_Finalni_Dokument.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            Maksimalno_Karaktera_Finalni_Dokument.Name = "Maksimalno_Karaktera_Finalni_Dokument";
            Maksimalno_Karaktera_Finalni_Dokument.Size = new Size(129, 26);
            Maksimalno_Karaktera_Finalni_Dokument.TabIndex = 11;
            Maksimalno_Karaktera_Finalni_Dokument.TextAlign = HorizontalAlignment.Right;
            Maksimalno_Karaktera_Finalni_Dokument.Value = new decimal(new int[] { 72, 0, 0, 0 });
            // 
            // Finalni_Dokument_Maksimalno_Karaktera_U_Liniji
            // 
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked = true;
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.CheckState = CheckState.Checked;
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Font = new Font("Courier New", 12F);
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Location = new Point(41, 181);
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Name = "Finalni_Dokument_Maksimalno_Karaktera_U_Liniji";
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Size = new Size(436, 30);
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.TabIndex = 10;
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Text = "Finalni dokument";
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.UseVisualStyleBackColor = true;
            // 
            // Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji
            // 
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked = true;
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.CheckState = CheckState.Checked;
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Font = new Font("Courier New", 12F);
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Location = new Point(41, 64);
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Name = "Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji";
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Size = new Size(436, 30);
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.TabIndex = 9;
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Text = "Osnovni dokument";
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(57, 97);
            label5.Name = "label5";
            label5.Size = new Size(419, 26);
            label5.TabIndex = 1;
            label5.Text = "Maksimalno karaktera";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Maksimalno_Karaktera_Osnovni_Dokument
            // 
            Maksimalno_Karaktera_Osnovni_Dokument.BorderStyle = BorderStyle.FixedSingle;
            Maksimalno_Karaktera_Osnovni_Dokument.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Maksimalno_Karaktera_Osnovni_Dokument.Location = new Point(57, 129);
            Maksimalno_Karaktera_Osnovni_Dokument.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            Maksimalno_Karaktera_Osnovni_Dokument.Name = "Maksimalno_Karaktera_Osnovni_Dokument";
            Maksimalno_Karaktera_Osnovni_Dokument.Size = new Size(129, 26);
            Maksimalno_Karaktera_Osnovni_Dokument.TabIndex = 0;
            Maksimalno_Karaktera_Osnovni_Dokument.TextAlign = HorizontalAlignment.Right;
            Maksimalno_Karaktera_Osnovni_Dokument.Value = new decimal(new int[] { 72, 0, 0, 0 });
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Numeriši_Linije);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(Korak);
            groupBox1.Controls.Add(Broj_Prve_Linije);
            groupBox1.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(9, 243);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(480, 247);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opcije numeracije linija";
            // 
            // Numeriši_Linije
            // 
            Numeriši_Linije.Checked = true;
            Numeriši_Linije.CheckState = CheckState.Checked;
            Numeriši_Linije.Font = new Font("Courier New", 12F);
            Numeriši_Linije.Location = new Point(38, 34);
            Numeriši_Linije.Name = "Numeriši_Linije";
            Numeriši_Linije.Size = new Size(237, 30);
            Numeriši_Linije.TabIndex = 4;
            Numeriši_Linije.Text = "Numeriši linije";
            Numeriši_Linije.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(70, 67);
            label3.Name = "label3";
            label3.Size = new Size(337, 30);
            label3.TabIndex = 1;
            label3.Text = "Broj prve linije";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(107, 129);
            label4.Name = "label4";
            label4.Size = new Size(129, 26);
            label4.TabIndex = 3;
            label4.Text = "Korak";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Korak
            // 
            Korak.BorderStyle = BorderStyle.FixedSingle;
            Korak.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Korak.Location = new Point(107, 158);
            Korak.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            Korak.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            Korak.Name = "Korak";
            Korak.Size = new Size(129, 26);
            Korak.TabIndex = 2;
            Korak.TextAlign = HorizontalAlignment.Right;
            Korak.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // Broj_Prve_Linije
            // 
            Broj_Prve_Linije.BorderStyle = BorderStyle.FixedSingle;
            Broj_Prve_Linije.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Broj_Prve_Linije.Location = new Point(107, 100);
            Broj_Prve_Linije.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            Broj_Prve_Linije.Name = "Broj_Prve_Linije";
            Broj_Prve_Linije.Size = new Size(129, 26);
            Broj_Prve_Linije.TabIndex = 0;
            Broj_Prve_Linije.TextAlign = HorizontalAlignment.Right;
            Broj_Prve_Linije.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX);
            tabPage1.Controls.Add(ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX);
            tabPage1.Controls.Add(ASSEMBLER_GROUPBOX);
            tabPage1.Controls.Add(ASSEMBLER_EXPORT_GROUP_BOX);
            tabPage1.Location = new Point(4, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1000, 695);
            tabPage1.TabIndex = 0;
            tabPage1.Text = " MOS_6502 ASSEMBLER ";
            // 
            // ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX
            // 
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(ASSEMBLER_SET_LINE_NUMBERS);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(IGNORE_WARNINGS);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label2);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(ASSEMBLER_STEP);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(ASSEMBLER_FIRST_LINE_NUMBER);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label1);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Location = new Point(791, 240);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.MinimumSize = new Size(203, 449);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Name = "ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX";
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Size = new Size(203, 449);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 8;
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // ASSEMBLER_SET_LINE_NUMBERS
            // 
            ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            ASSEMBLER_SET_LINE_NUMBERS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_SET_LINE_NUMBERS.Location = new Point(16, 162);
            ASSEMBLER_SET_LINE_NUMBERS.Name = "ASSEMBLER_SET_LINE_NUMBERS";
            ASSEMBLER_SET_LINE_NUMBERS.Size = new Size(167, 78);
            ASSEMBLER_SET_LINE_NUMBERS.TabIndex = 13;
            ASSEMBLER_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            ASSEMBLER_SET_LINE_NUMBERS.TextAlign = ContentAlignment.MiddleCenter;
            ASSEMBLER_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            ASSEMBLER_SET_LINE_NUMBERS.CheckedChanged += ASSEMBLER_SET_LINE_NUMBERSCheckedChanged;
            // 
            // ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX
            // 
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked = true;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.CheckState = CheckState.Checked;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Location = new Point(16, 62);
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Name = "ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX";
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Size = new Size(167, 44);
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.TabIndex = 12;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Text = "Use YUSCII code table";
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.TextAlign = ContentAlignment.MiddleCenter;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.UseVisualStyleBackColor = true;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.CheckedChanged += YUSCII_CODE_TABLE_CHECKBOXCheckedChanged;
            // 
            // IGNORE_WARNINGS
            // 
            IGNORE_WARNINGS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IGNORE_WARNINGS.Location = new Point(16, 112);
            IGNORE_WARNINGS.Name = "IGNORE_WARNINGS";
            IGNORE_WARNINGS.Size = new Size(167, 44);
            IGNORE_WARNINGS.TabIndex = 11;
            IGNORE_WARNINGS.Text = "   Ignore    Warnings";
            IGNORE_WARNINGS.TextAlign = ContentAlignment.MiddleCenter;
            IGNORE_WARNINGS.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.Enabled = false;
            label2.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(54, 339);
            label2.Name = "label2";
            label2.Size = new Size(129, 22);
            label2.TabIndex = 6;
            label2.Text = "Step";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ASSEMBLER_STEP
            // 
            ASSEMBLER_STEP.BorderStyle = BorderStyle.FixedSingle;
            ASSEMBLER_STEP.Enabled = false;
            ASSEMBLER_STEP.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_STEP.Location = new Point(54, 364);
            ASSEMBLER_STEP.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            ASSEMBLER_STEP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            ASSEMBLER_STEP.Name = "ASSEMBLER_STEP";
            ASSEMBLER_STEP.Size = new Size(129, 26);
            ASSEMBLER_STEP.TabIndex = 4;
            ASSEMBLER_STEP.TextAlign = HorizontalAlignment.Right;
            ASSEMBLER_STEP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            ASSEMBLER_STEP.ValueChanged += STEPValueChanged;
            // 
            // ASSEMBLER_FIRST_LINE_NUMBER
            // 
            ASSEMBLER_FIRST_LINE_NUMBER.BorderStyle = BorderStyle.FixedSingle;
            ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            ASSEMBLER_FIRST_LINE_NUMBER.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_FIRST_LINE_NUMBER.Location = new Point(54, 294);
            ASSEMBLER_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            ASSEMBLER_FIRST_LINE_NUMBER.Name = "ASSEMBLER_FIRST_LINE_NUMBER";
            ASSEMBLER_FIRST_LINE_NUMBER.Size = new Size(129, 26);
            ASSEMBLER_FIRST_LINE_NUMBER.TabIndex = 3;
            ASSEMBLER_FIRST_LINE_NUMBER.TextAlign = HorizontalAlignment.Right;
            ASSEMBLER_FIRST_LINE_NUMBER.Value = new decimal(new int[] { 10, 0, 0, 0 });
            ASSEMBLER_FIRST_LINE_NUMBER.ValueChanged += FIRST_LINE_NUMBERValueChanged;
            // 
            // label1
            // 
            label1.Enabled = false;
            label1.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(16, 236);
            label1.Name = "label1";
            label1.Size = new Size(181, 55);
            label1.TabIndex = 5;
            label1.Text = "First line number";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX
            // 
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(ASSEMBLER_HEXDUMP_BUTTON);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(ASSEMBLER_BASIC_BUTTON);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(ASSEMBLER_DISASSEMBLER_BUTTON);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(ASSEMBLER_UPDATE_BUTTON);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Location = new Point(791, 6);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Name = "ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX";
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Size = new Size(201, 228);
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 7;
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // ASSEMBLER_HEXDUMP_BUTTON
            // 
            ASSEMBLER_HEXDUMP_BUTTON.Location = new Point(16, 70);
            ASSEMBLER_HEXDUMP_BUTTON.Name = "ASSEMBLER_HEXDUMP_BUTTON";
            ASSEMBLER_HEXDUMP_BUTTON.Size = new Size(167, 22);
            ASSEMBLER_HEXDUMP_BUTTON.TabIndex = 0;
            ASSEMBLER_HEXDUMP_BUTTON.Text = "HEX DUMP";
            ASSEMBLER_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            ASSEMBLER_HEXDUMP_BUTTON.CheckedChanged += HEXDUMP_BUTTONCheckedChanged;
            // 
            // ASSEMBLER_BASIC_BUTTON
            // 
            ASSEMBLER_BASIC_BUTTON.Location = new Point(16, 97);
            ASSEMBLER_BASIC_BUTTON.Name = "ASSEMBLER_BASIC_BUTTON";
            ASSEMBLER_BASIC_BUTTON.Size = new Size(167, 22);
            ASSEMBLER_BASIC_BUTTON.TabIndex = 0;
            ASSEMBLER_BASIC_BUTTON.Text = "BASIC";
            ASSEMBLER_BASIC_BUTTON.UseVisualStyleBackColor = true;
            ASSEMBLER_BASIC_BUTTON.CheckedChanged += BASIC_BUTTONCheckedChanged;
            // 
            // ASSEMBLER_DISASSEMBLER_BUTTON
            // 
            ASSEMBLER_DISASSEMBLER_BUTTON.Checked = true;
            ASSEMBLER_DISASSEMBLER_BUTTON.Location = new Point(16, 44);
            ASSEMBLER_DISASSEMBLER_BUTTON.Name = "ASSEMBLER_DISASSEMBLER_BUTTON";
            ASSEMBLER_DISASSEMBLER_BUTTON.Size = new Size(167, 22);
            ASSEMBLER_DISASSEMBLER_BUTTON.TabIndex = 0;
            ASSEMBLER_DISASSEMBLER_BUTTON.TabStop = true;
            ASSEMBLER_DISASSEMBLER_BUTTON.Text = "DISASSEMBLER";
            ASSEMBLER_DISASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            ASSEMBLER_DISASSEMBLER_BUTTON.CheckedChanged += DISASSEMBLER_BUTTONCheckedChanged;
            // 
            // ASSEMBLER_UPDATE_BUTTON
            // 
            ASSEMBLER_UPDATE_BUTTON.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ASSEMBLER_UPDATE_BUTTON.Location = new Point(16, 135);
            ASSEMBLER_UPDATE_BUTTON.Name = "ASSEMBLER_UPDATE_BUTTON";
            ASSEMBLER_UPDATE_BUTTON.Size = new Size(177, 50);
            ASSEMBLER_UPDATE_BUTTON.TabIndex = 0;
            ASSEMBLER_UPDATE_BUTTON.TabStop = false;
            ASSEMBLER_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            ASSEMBLER_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            ASSEMBLER_UPDATE_BUTTON.Click += UPDATE_BUTTONClick;
            // 
            // ASSEMBLER_GROUPBOX
            // 
            ASSEMBLER_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ASSEMBLER_GROUPBOX.Controls.Add(ASSEMBLER_IMPORT_DOCUMENT);
            ASSEMBLER_GROUPBOX.Location = new Point(387, 6);
            ASSEMBLER_GROUPBOX.MinimumSize = new Size(398, 683);
            ASSEMBLER_GROUPBOX.Name = "ASSEMBLER_GROUPBOX";
            ASSEMBLER_GROUPBOX.Size = new Size(398, 683);
            ASSEMBLER_GROUPBOX.TabIndex = 3;
            ASSEMBLER_GROUPBOX.TabStop = false;
            ASSEMBLER_GROUPBOX.Text = "ASSEMBLER";
            // 
            // ASSEMBLER_IMPORT_DOCUMENT
            // 
            ASSEMBLER_IMPORT_DOCUMENT.BackColor = Color.White;
            ASSEMBLER_IMPORT_DOCUMENT.BorderStyle = BorderStyle.FixedSingle;
            ASSEMBLER_IMPORT_DOCUMENT.ContextMenuStrip = ASSEMBLER_MENI;
            ASSEMBLER_IMPORT_DOCUMENT.Dock = DockStyle.Fill;
            ASSEMBLER_IMPORT_DOCUMENT.GutterBackColor = Color.FromArgb(20, 56, 128);
            ASSEMBLER_IMPORT_DOCUMENT.GutterForeColor = Color.White;
            ASSEMBLER_IMPORT_DOCUMENT.Location = new Point(3, 25);
            ASSEMBLER_IMPORT_DOCUMENT.MaxLength = 65536;
            ASSEMBLER_IMPORT_DOCUMENT.Name = "ASSEMBLER_IMPORT_DOCUMENT";
            ASSEMBLER_IMPORT_DOCUMENT.Size = new Size(392, 655);
            ASSEMBLER_IMPORT_DOCUMENT.TabIndex = 3;
            ASSEMBLER_IMPORT_DOCUMENT.Text = resources.GetString("ASSEMBLER_IMPORT_DOCUMENT.Text");
            ASSEMBLER_IMPORT_DOCUMENT.KeyDown += ASSEMBLERKeyDown;
            ASSEMBLER_IMPORT_DOCUMENT.KeyPress += ASSEMBLERKeyPress;
            // 
            // ASSEMBLER_EXPORT_GROUP_BOX
            // 
            ASSEMBLER_EXPORT_GROUP_BOX.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            ASSEMBLER_EXPORT_GROUP_BOX.Controls.Add(ASSEMBLER_EXPORT_DOCUMENT);
            ASSEMBLER_EXPORT_GROUP_BOX.Location = new Point(6, 6);
            ASSEMBLER_EXPORT_GROUP_BOX.MinimumSize = new Size(375, 683);
            ASSEMBLER_EXPORT_GROUP_BOX.Name = "ASSEMBLER_EXPORT_GROUP_BOX";
            ASSEMBLER_EXPORT_GROUP_BOX.Size = new Size(375, 683);
            ASSEMBLER_EXPORT_GROUP_BOX.TabIndex = 4;
            ASSEMBLER_EXPORT_GROUP_BOX.TabStop = false;
            ASSEMBLER_EXPORT_GROUP_BOX.Text = "DISASSEMBLER";
            // 
            // ASSEMBLER_EXPORT_DOCUMENT
            // 
            ASSEMBLER_EXPORT_DOCUMENT.AcceptsReturn = true;
            ASSEMBLER_EXPORT_DOCUMENT.AcceptsTab = true;
            ASSEMBLER_EXPORT_DOCUMENT.BackColor = Color.White;
            ASSEMBLER_EXPORT_DOCUMENT.BorderStyle = BorderStyle.None;
            ASSEMBLER_EXPORT_DOCUMENT.ContextMenuStrip = EXPORT_MENI;
            ASSEMBLER_EXPORT_DOCUMENT.Dock = DockStyle.Fill;
            ASSEMBLER_EXPORT_DOCUMENT.Location = new Point(3, 25);
            ASSEMBLER_EXPORT_DOCUMENT.MaxLength = 65536;
            ASSEMBLER_EXPORT_DOCUMENT.Multiline = true;
            ASSEMBLER_EXPORT_DOCUMENT.Name = "ASSEMBLER_EXPORT_DOCUMENT";
            ASSEMBLER_EXPORT_DOCUMENT.ReadOnly = true;
            ASSEMBLER_EXPORT_DOCUMENT.ScrollBars = ScrollBars.Vertical;
            ASSEMBLER_EXPORT_DOCUMENT.Size = new Size(369, 655);
            ASSEMBLER_EXPORT_DOCUMENT.TabIndex = 0;
            ASSEMBLER_EXPORT_DOCUMENT.TabStop = false;
            ASSEMBLER_EXPORT_DOCUMENT.Text = resources.GetString("ASSEMBLER_EXPORT_DOCUMENT.Text");
            ASSEMBLER_EXPORT_DOCUMENT.WordWrap = false;
            ASSEMBLER_EXPORT_DOCUMENT.KeyDown += ASSEMBLER_EXPORT_DOCUMENTKeyDown;
            // 
            // GLAVNI_TAB
            // 
            GLAVNI_TAB.Alignment = TabAlignment.Bottom;
            GLAVNI_TAB.Controls.Add(tabPage1);
            GLAVNI_TAB.Controls.Add(tabPage2);
            GLAVNI_TAB.Controls.Add(tabPage6);
            GLAVNI_TAB.Controls.Add(tabPage7);
            GLAVNI_TAB.Controls.Add(tabPage8);
            GLAVNI_TAB.Controls.Add(tabPage9);
            GLAVNI_TAB.Dock = DockStyle.Fill;
            GLAVNI_TAB.Location = new Point(0, 0);
            GLAVNI_TAB.Name = "GLAVNI_TAB";
            GLAVNI_TAB.SelectedIndex = 0;
            GLAVNI_TAB.Size = new Size(1008, 729);
            GLAVNI_TAB.TabIndex = 0;
            GLAVNI_TAB.SelectedIndexChanged += GLAVNI_TABSelectedIndexChanged;
            GLAVNI_TAB.Selecting += GLAVNI_TABSelecting;
            // 
            // tabPage7
            // 
            tabPage7.BackColor = Color.White;
            tabPage7.Controls.Add(SPRITE_PREVIEW_GROUP_BOX);
            tabPage7.Controls.Add(SPRITE_DOCUMENT_OPTIONS_GROUPBOX);
            tabPage7.Controls.Add(SPRITE_EXPORT_DOCUMENT_GROUPBOX);
            tabPage7.Controls.Add(SPRITE_GROUP_BOX);
            tabPage7.Controls.Add(SPRITE_EXPORT_GROUP_BOX);
            tabPage7.Location = new Point(4, 4);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(1000, 701);
            tabPage7.TabIndex = 3;
            tabPage7.Text = "SPRITE DESIGNER";
            // 
            // SPRITE_PREVIEW_GROUP_BOX
            // 
            SPRITE_PREVIEW_GROUP_BOX.BackColor = Color.White;
            SPRITE_PREVIEW_GROUP_BOX.Controls.Add(SPRITE_PREVIEW_IMAGE);
            SPRITE_PREVIEW_GROUP_BOX.Location = new Point(212, 528);
            SPRITE_PREVIEW_GROUP_BOX.MinimumSize = new Size(153, 161);
            SPRITE_PREVIEW_GROUP_BOX.Name = "SPRITE_PREVIEW_GROUP_BOX";
            SPRITE_PREVIEW_GROUP_BOX.Size = new Size(153, 161);
            SPRITE_PREVIEW_GROUP_BOX.TabIndex = 12;
            SPRITE_PREVIEW_GROUP_BOX.TabStop = false;
            SPRITE_PREVIEW_GROUP_BOX.Text = "SPRITE PREVIEW";
            // 
            // SPRITE_PREVIEW_IMAGE
            // 
            SPRITE_PREVIEW_IMAGE.BorderStyle = BorderStyle.FixedSingle;
            SPRITE_PREVIEW_IMAGE.Location = new Point(60, 66);
            SPRITE_PREVIEW_IMAGE.MaximumSize = new Size(32, 32);
            SPRITE_PREVIEW_IMAGE.MinimumSize = new Size(32, 32);
            SPRITE_PREVIEW_IMAGE.Name = "SPRITE_PREVIEW_IMAGE";
            SPRITE_PREVIEW_IMAGE.Size = new Size(32, 32);
            SPRITE_PREVIEW_IMAGE.SizeMode = PictureBoxSizeMode.StretchImage;
            SPRITE_PREVIEW_IMAGE.TabIndex = 0;
            SPRITE_PREVIEW_IMAGE.TabStop = false;
            // 
            // SPRITE_DOCUMENT_OPTIONS_GROUPBOX
            // 
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(SPRITE_FIRST_LINE_NUMBER);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label13);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(SPRITE_ASSEMBLER_DECIMAL_ADDRESS);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label14);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(SPRITE_SET_LINE_NUMBERS);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label15);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(SPRITE_STEP);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label16);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Location = new Point(371, 528);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.MinimumSize = new Size(618, 161);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Name = "SPRITE_DOCUMENT_OPTIONS_GROUPBOX";
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Size = new Size(618, 161);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 11;
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // SPRITE_FIRST_LINE_NUMBER
            // 
            SPRITE_FIRST_LINE_NUMBER.BorderStyle = BorderStyle.FixedSingle;
            SPRITE_FIRST_LINE_NUMBER.Enabled = false;
            SPRITE_FIRST_LINE_NUMBER.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_FIRST_LINE_NUMBER.Location = new Point(61, 101);
            SPRITE_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            SPRITE_FIRST_LINE_NUMBER.Name = "SPRITE_FIRST_LINE_NUMBER";
            SPRITE_FIRST_LINE_NUMBER.Size = new Size(77, 26);
            SPRITE_FIRST_LINE_NUMBER.TabIndex = 3;
            SPRITE_FIRST_LINE_NUMBER.TextAlign = HorizontalAlignment.Right;
            SPRITE_FIRST_LINE_NUMBER.Value = new decimal(new int[] { 10, 0, 0, 0 });
            SPRITE_FIRST_LINE_NUMBER.ValueChanged += SPRITE_FIRST_LINE_NUMBERValueChanged;
            // 
            // SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new Point(517, 37);
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS";
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new Size(90, 26);
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress;
            // 
            // label13
            // 
            label13.Enabled = false;
            label13.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label13.Location = new Point(252, 99);
            label13.Name = "label13";
            label13.Size = new Size(259, 54);
            label13.TabIndex = 17;
            label13.Text = "ASSEMBLER first line decimal ADDRESS value";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SPRITE_ASSEMBLER_DECIMAL_ADDRESS
            // 
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = BorderStyle.FixedSingle;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Location = new Point(517, 115);
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Name = "SPRITE_ASSEMBLER_DECIMAL_ADDRESS";
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Size = new Size(90, 26);
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] { 24576, 0, 0, 0 });
            SPRITE_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += SPRITE_ASSEMBLER_DECIMAL_ADDRESSValueChanged;
            // 
            // label14
            // 
            label14.Enabled = false;
            label14.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label14.Location = new Point(252, 21);
            label14.Name = "label14";
            label14.Size = new Size(259, 60);
            label14.TabIndex = 15;
            label14.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SPRITE_SET_LINE_NUMBERS
            // 
            SPRITE_SET_LINE_NUMBERS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_SET_LINE_NUMBERS.Location = new Point(16, 28);
            SPRITE_SET_LINE_NUMBERS.Name = "SPRITE_SET_LINE_NUMBERS";
            SPRITE_SET_LINE_NUMBERS.Size = new Size(204, 44);
            SPRITE_SET_LINE_NUMBERS.TabIndex = 13;
            SPRITE_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            SPRITE_SET_LINE_NUMBERS.TextAlign = ContentAlignment.MiddleCenter;
            SPRITE_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            SPRITE_SET_LINE_NUMBERS.CheckedChanged += SPRITE_SET_LINE_NUMBERSCheckedChanged;
            // 
            // label15
            // 
            label15.Enabled = false;
            label15.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label15.Location = new Point(17, 130);
            label15.Name = "label15";
            label15.Size = new Size(121, 22);
            label15.TabIndex = 6;
            label15.Text = "Step";
            label15.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SPRITE_STEP
            // 
            SPRITE_STEP.BorderStyle = BorderStyle.FixedSingle;
            SPRITE_STEP.Enabled = false;
            SPRITE_STEP.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_STEP.Location = new Point(144, 130);
            SPRITE_STEP.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            SPRITE_STEP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            SPRITE_STEP.Name = "SPRITE_STEP";
            SPRITE_STEP.Size = new Size(77, 26);
            SPRITE_STEP.TabIndex = 4;
            SPRITE_STEP.TextAlign = HorizontalAlignment.Right;
            SPRITE_STEP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            SPRITE_STEP.ValueChanged += SPRITE_STEPValueChanged;
            // 
            // label16
            // 
            label16.Enabled = false;
            label16.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label16.Location = new Point(16, 75);
            label16.Name = "label16";
            label16.Size = new Size(261, 23);
            label16.TabIndex = 5;
            label16.Text = "First line number";
            // 
            // SPRITE_EXPORT_DOCUMENT_GROUPBOX
            // 
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(SPRITE_ASSEMBLER_BUTTON);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(SPRITE_HEXDUMP_BUTTON);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(SPRITE_BASIC_BUTTON);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(SPRITE_UPDATE_BUTTON);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Location = new Point(5, 528);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new Size(201, 161);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Name = "SPRITE_EXPORT_DOCUMENT_GROUPBOX";
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Size = new Size(201, 161);
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 10;
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // SPRITE_ASSEMBLER_BUTTON
            // 
            SPRITE_ASSEMBLER_BUTTON.Location = new Point(16, 47);
            SPRITE_ASSEMBLER_BUTTON.Name = "SPRITE_ASSEMBLER_BUTTON";
            SPRITE_ASSEMBLER_BUTTON.Size = new Size(167, 22);
            SPRITE_ASSEMBLER_BUTTON.TabIndex = 1;
            SPRITE_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            SPRITE_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            SPRITE_ASSEMBLER_BUTTON.CheckedChanged += SPRITE_ASSEMBLER_BUTTONCheckedChanged;
            // 
            // SPRITE_HEXDUMP_BUTTON
            // 
            SPRITE_HEXDUMP_BUTTON.Location = new Point(16, 73);
            SPRITE_HEXDUMP_BUTTON.Name = "SPRITE_HEXDUMP_BUTTON";
            SPRITE_HEXDUMP_BUTTON.Size = new Size(167, 22);
            SPRITE_HEXDUMP_BUTTON.TabIndex = 0;
            SPRITE_HEXDUMP_BUTTON.Text = "HEX DUMP";
            SPRITE_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            SPRITE_HEXDUMP_BUTTON.CheckedChanged += SPRITE_HEXDUMP_BUTTONCheckedChanged;
            // 
            // SPRITE_BASIC_BUTTON
            // 
            SPRITE_BASIC_BUTTON.Checked = true;
            SPRITE_BASIC_BUTTON.Location = new Point(16, 21);
            SPRITE_BASIC_BUTTON.Name = "SPRITE_BASIC_BUTTON";
            SPRITE_BASIC_BUTTON.Size = new Size(167, 22);
            SPRITE_BASIC_BUTTON.TabIndex = 0;
            SPRITE_BASIC_BUTTON.TabStop = true;
            SPRITE_BASIC_BUTTON.Text = "BASIC";
            SPRITE_BASIC_BUTTON.UseVisualStyleBackColor = true;
            SPRITE_BASIC_BUTTON.CheckedChanged += SPRITE_BASIC_BUTTONCheckedChanged;
            // 
            // SPRITE_UPDATE_BUTTON
            // 
            SPRITE_UPDATE_BUTTON.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_UPDATE_BUTTON.Location = new Point(12, 104);
            SPRITE_UPDATE_BUTTON.Name = "SPRITE_UPDATE_BUTTON";
            SPRITE_UPDATE_BUTTON.Size = new Size(177, 50);
            SPRITE_UPDATE_BUTTON.TabIndex = 0;
            SPRITE_UPDATE_BUTTON.TabStop = false;
            SPRITE_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            SPRITE_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            SPRITE_UPDATE_BUTTON.Click += SPRITE_UPDATE_BUTTONClick;
            // 
            // SPRITE_GROUP_BOX
            // 
            SPRITE_GROUP_BOX.Controls.Add(SPRITE);
            SPRITE_GROUP_BOX.Location = new Point(8, 7);
            SPRITE_GROUP_BOX.Name = "SPRITE_GROUP_BOX";
            SPRITE_GROUP_BOX.Size = new Size(515, 520);
            SPRITE_GROUP_BOX.TabIndex = 7;
            SPRITE_GROUP_BOX.TabStop = false;
            SPRITE_GROUP_BOX.Text = "SPRITE";
            // 
            // SPRITE
            // 
            SPRITE.BackColor = Color.White;
            SPRITE.ContextMenuStrip = SPRITE_DRAWING_OPTIONS;
            SPRITE.Location = new Point(20, 28);
            SPRITE.Name = "SPRITE";
            SPRITE.Size = new Size(481, 481);
            SPRITE.TabIndex = 0;
            SPRITE.Paint += SPRITEPaint;
            SPRITE.MouseDown += SPRITEMouseDown;
            SPRITE.MouseMove += SPRITEMouseMove;
            SPRITE.MouseUp += SPRITEMouseUp;
            // 
            // SPRITE_DRAWING_OPTIONS
            // 
            SPRITE_DRAWING_OPTIONS.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_DRAWING_OPTIONS.Items.AddRange(new ToolStripItem[] { SPRITE_Point, SPRITE_Line, SPRITE_Rectangle, SPRITE_Filled_Rectangle, SPRITE_Fill_Area, SPRITE_Rubber, toolStripSeparator1, SPRITE_Inverse, toolStripSeparator3, SPRITE_SAVE, SPRITE_LOAD, toolStripSeparator5, SPRITE_SAVE_IMAGE, SPRITE_LOAD_IMAGE });
            SPRITE_DRAWING_OPTIONS.Name = "EXPORT_MENI";
            SPRITE_DRAWING_OPTIONS.RenderMode = ToolStripRenderMode.System;
            SPRITE_DRAWING_OPTIONS.ShowCheckMargin = true;
            SPRITE_DRAWING_OPTIONS.ShowImageMargin = false;
            SPRITE_DRAWING_OPTIONS.Size = new Size(257, 308);
            SPRITE_DRAWING_OPTIONS.ItemClicked += SPRITE_DRAWING_OPTIONSItemClicked;
            // 
            // SPRITE_Point
            // 
            SPRITE_Point.Checked = true;
            SPRITE_Point.CheckState = CheckState.Checked;
            SPRITE_Point.Name = "SPRITE_Point";
            SPRITE_Point.Size = new Size(256, 26);
            SPRITE_Point.Text = "Point";
            // 
            // SPRITE_Line
            // 
            SPRITE_Line.Name = "SPRITE_Line";
            SPRITE_Line.Size = new Size(256, 26);
            SPRITE_Line.Text = "Line";
            // 
            // SPRITE_Rectangle
            // 
            SPRITE_Rectangle.Name = "SPRITE_Rectangle";
            SPRITE_Rectangle.Size = new Size(256, 26);
            SPRITE_Rectangle.Text = "Rectangle";
            // 
            // SPRITE_Filled_Rectangle
            // 
            SPRITE_Filled_Rectangle.DisplayStyle = ToolStripItemDisplayStyle.Text;
            SPRITE_Filled_Rectangle.Name = "SPRITE_Filled_Rectangle";
            SPRITE_Filled_Rectangle.Size = new Size(256, 26);
            SPRITE_Filled_Rectangle.Text = "Filled Rectangle";
            SPRITE_Filled_Rectangle.TextImageRelation = TextImageRelation.TextBeforeImage;
            // 
            // SPRITE_Fill_Area
            // 
            SPRITE_Fill_Area.Name = "SPRITE_Fill_Area";
            SPRITE_Fill_Area.Size = new Size(256, 26);
            SPRITE_Fill_Area.Text = "Fill Area";
            // 
            // SPRITE_Rubber
            // 
            SPRITE_Rubber.Name = "SPRITE_Rubber";
            SPRITE_Rubber.Size = new Size(256, 26);
            SPRITE_Rubber.Text = "Rubber";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(253, 6);
            // 
            // SPRITE_Inverse
            // 
            SPRITE_Inverse.CheckOnClick = true;
            SPRITE_Inverse.Name = "SPRITE_Inverse";
            SPRITE_Inverse.Size = new Size(256, 26);
            SPRITE_Inverse.Text = "Inverse";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(253, 6);
            // 
            // SPRITE_SAVE
            // 
            SPRITE_SAVE.Name = "SPRITE_SAVE";
            SPRITE_SAVE.Size = new Size(256, 26);
            SPRITE_SAVE.Text = "Save sprite";
            SPRITE_SAVE.Click += SPRITE_SAVEClick;
            // 
            // SPRITE_LOAD
            // 
            SPRITE_LOAD.Name = "SPRITE_LOAD";
            SPRITE_LOAD.Size = new Size(256, 26);
            SPRITE_LOAD.Text = "Load sprite";
            SPRITE_LOAD.Click += SPRITE_LOADClick;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(253, 6);
            // 
            // SPRITE_SAVE_IMAGE
            // 
            SPRITE_SAVE_IMAGE.Name = "SPRITE_SAVE_IMAGE";
            SPRITE_SAVE_IMAGE.Size = new Size(256, 26);
            SPRITE_SAVE_IMAGE.Text = "Save image";
            SPRITE_SAVE_IMAGE.Click += SPRITE_SAVE_IMAGEClick;
            // 
            // SPRITE_LOAD_IMAGE
            // 
            SPRITE_LOAD_IMAGE.Name = "SPRITE_LOAD_IMAGE";
            SPRITE_LOAD_IMAGE.Size = new Size(256, 26);
            SPRITE_LOAD_IMAGE.Text = "Load image";
            SPRITE_LOAD_IMAGE.Click += SPRITE_LOAD_IMAGEClick;
            // 
            // SPRITE_EXPORT_GROUP_BOX
            // 
            SPRITE_EXPORT_GROUP_BOX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SPRITE_EXPORT_GROUP_BOX.Controls.Add(SPRITE_EXPORT_DOCUMENT);
            SPRITE_EXPORT_GROUP_BOX.Location = new Point(529, 7);
            SPRITE_EXPORT_GROUP_BOX.Name = "SPRITE_EXPORT_GROUP_BOX";
            SPRITE_EXPORT_GROUP_BOX.Size = new Size(463, 520);
            SPRITE_EXPORT_GROUP_BOX.TabIndex = 6;
            SPRITE_EXPORT_GROUP_BOX.TabStop = false;
            SPRITE_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // SPRITE_EXPORT_DOCUMENT
            // 
            SPRITE_EXPORT_DOCUMENT.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SPRITE_EXPORT_DOCUMENT.BackColor = Color.White;
            SPRITE_EXPORT_DOCUMENT.BorderStyle = BorderStyle.FixedSingle;
            SPRITE_EXPORT_DOCUMENT.ContextMenuStrip = SPRITE_EXPORT_MENU;
            SPRITE_EXPORT_DOCUMENT.GutterBackColor = Color.FromArgb(20, 56, 128);
            SPRITE_EXPORT_DOCUMENT.GutterForeColor = Color.White;
            SPRITE_EXPORT_DOCUMENT.Location = new Point(3, 26);
            SPRITE_EXPORT_DOCUMENT.MaxLength = 65536;
            SPRITE_EXPORT_DOCUMENT.Name = "SPRITE_EXPORT_DOCUMENT";
            SPRITE_EXPORT_DOCUMENT.ReadOnly = true;
            SPRITE_EXPORT_DOCUMENT.Size = new Size(457, 488);
            SPRITE_EXPORT_DOCUMENT.TabIndex = 0;
            SPRITE_EXPORT_DOCUMENT.TabStop = false;
            SPRITE_EXPORT_DOCUMENT.Text = resources.GetString("SPRITE_EXPORT_DOCUMENT.Text");
            SPRITE_EXPORT_DOCUMENT.KeyDown += SPRITE_EXPORT_DOCUMENTKeyDown;
            // 
            // SPRITE_EXPORT_MENU
            // 
            SPRITE_EXPORT_MENU.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SPRITE_EXPORT_MENU.Items.AddRange(new ToolStripItem[] { UPLOAD_SPRITE_TO_EMULATOR, toolStripSeparator20, SPRITE_SAVE_EXPORT_DOCUMENT, SPRITE_SAVE_TAP_DOCUMENT, toolStripSeparator17, toolStripMenuItem3 });
            SPRITE_EXPORT_MENU.Name = "EXPORT_MENI";
            SPRITE_EXPORT_MENU.RenderMode = ToolStripRenderMode.System;
            SPRITE_EXPORT_MENU.Size = new Size(389, 120);
            // 
            // UPLOAD_SPRITE_TO_EMULATOR
            // 
            UPLOAD_SPRITE_TO_EMULATOR.Name = "UPLOAD_SPRITE_TO_EMULATOR";
            UPLOAD_SPRITE_TO_EMULATOR.Size = new Size(388, 26);
            UPLOAD_SPRITE_TO_EMULATOR.Text = "Upload to Emulator";
            UPLOAD_SPRITE_TO_EMULATOR.Click += UPLOAD_TO_EMULATORClick;
            // 
            // toolStripSeparator20
            // 
            toolStripSeparator20.Name = "toolStripSeparator20";
            toolStripSeparator20.Size = new Size(385, 6);
            // 
            // SPRITE_SAVE_EXPORT_DOCUMENT
            // 
            SPRITE_SAVE_EXPORT_DOCUMENT.Name = "SPRITE_SAVE_EXPORT_DOCUMENT";
            SPRITE_SAVE_EXPORT_DOCUMENT.Size = new Size(388, 26);
            SPRITE_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            SPRITE_SAVE_EXPORT_DOCUMENT.Click += SPRITE_SAVE_EXPORT_DOCUMENTClick;
            // 
            // SPRITE_SAVE_TAP_DOCUMENT
            // 
            SPRITE_SAVE_TAP_DOCUMENT.Name = "SPRITE_SAVE_TAP_DOCUMENT";
            SPRITE_SAVE_TAP_DOCUMENT.Size = new Size(388, 26);
            SPRITE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            SPRITE_SAVE_TAP_DOCUMENT.Click += SPRITE_SAVE_TAP_DOCUMENTClick;
            // 
            // toolStripSeparator17
            // 
            toolStripSeparator17.Name = "toolStripSeparator17";
            toolStripSeparator17.Size = new Size(385, 6);
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(388, 26);
            toolStripMenuItem3.Text = "Create WAV";
            toolStripMenuItem3.Click += CREATE_WAV_ARCHIVE_Click;
            // 
            // tabPage8
            // 
            tabPage8.BackColor = Color.White;
            tabPage8.Controls.Add(FONT_GROUP_BOX);
            tabPage8.Controls.Add(FONT_DOCUMENT_OPTIONS_GROUPBOX);
            tabPage8.Controls.Add(FONT_EXPORT_DOCUMENT_GROUPBOX);
            tabPage8.Controls.Add(LETTER_GROUP_BOX);
            tabPage8.Controls.Add(FONT_EXPORT_GROUP_BOX);
            tabPage8.Location = new Point(4, 4);
            tabPage8.Name = "tabPage8";
            tabPage8.Padding = new Padding(3);
            tabPage8.Size = new Size(1000, 701);
            tabPage8.TabIndex = 4;
            tabPage8.Text = "FONT DESIGNER";
            // 
            // FONT_GROUP_BOX
            // 
            FONT_GROUP_BOX.ContextMenuStrip = FONT_I_O;
            FONT_GROUP_BOX.Controls.Add(groupBox7);
            FONT_GROUP_BOX.Controls.Add(groupBox5);
            FONT_GROUP_BOX.Location = new Point(8, 405);
            FONT_GROUP_BOX.Name = "FONT_GROUP_BOX";
            FONT_GROUP_BOX.Size = new Size(648, 163);
            FONT_GROUP_BOX.TabIndex = 14;
            FONT_GROUP_BOX.TabStop = false;
            FONT_GROUP_BOX.Text = "FONT DESIGNER";
            // 
            // FONT_I_O
            // 
            FONT_I_O.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_I_O.Items.AddRange(new ToolStripItem[] { FONT_I_O_LOAD_LETTER, FONT_I_O_ERASE_LETTER, toolStripSeparator8, FONT_I_O_ERASE_ALL_LETTERS, toolStripSeparator10, FONT_I_O_SAVE, FONT_I_O_LOAD, toolStripSeparator9, FONT_I_O_SAVE_IMAGE, FONT_I_O_LOAD_IMAGE });
            FONT_I_O.Name = "EXPORT_MENI";
            FONT_I_O.RenderMode = ToolStripRenderMode.System;
            FONT_I_O.Size = new Size(268, 204);
            // 
            // FONT_I_O_LOAD_LETTER
            // 
            FONT_I_O_LOAD_LETTER.Name = "FONT_I_O_LOAD_LETTER";
            FONT_I_O_LOAD_LETTER.Size = new Size(267, 26);
            FONT_I_O_LOAD_LETTER.Text = "Load letter";
            FONT_I_O_LOAD_LETTER.Click += FONT_I_O_LOAD_LETTERClick;
            // 
            // FONT_I_O_ERASE_LETTER
            // 
            FONT_I_O_ERASE_LETTER.Name = "FONT_I_O_ERASE_LETTER";
            FONT_I_O_ERASE_LETTER.Size = new Size(267, 26);
            FONT_I_O_ERASE_LETTER.Text = "Erase letter";
            FONT_I_O_ERASE_LETTER.Click += FONT_I_O_ERASE_LETTERClick;
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            toolStripSeparator8.Size = new Size(264, 6);
            // 
            // toolStripSeparator10
            // 
            toolStripSeparator10.Name = "toolStripSeparator10";
            toolStripSeparator10.Size = new Size(264, 6);
            // 
            // FONT_I_O_SAVE
            // 
            FONT_I_O_SAVE.Name = "FONT_I_O_SAVE";
            FONT_I_O_SAVE.Size = new Size(267, 26);
            FONT_I_O_SAVE.Text = "Save font";
            FONT_I_O_SAVE.Click += FONT_I_O_SAVEClick;
            // 
            // FONT_I_O_LOAD
            // 
            FONT_I_O_LOAD.Name = "FONT_I_O_LOAD";
            FONT_I_O_LOAD.Size = new Size(267, 26);
            FONT_I_O_LOAD.Text = "Load font";
            FONT_I_O_LOAD.Click += FONT_I_O_LOADClick;
            // 
            // toolStripSeparator9
            // 
            toolStripSeparator9.Name = "toolStripSeparator9";
            toolStripSeparator9.Size = new Size(264, 6);
            // 
            // FONT_I_O_SAVE_IMAGE
            // 
            FONT_I_O_SAVE_IMAGE.Name = "FONT_I_O_SAVE_IMAGE";
            FONT_I_O_SAVE_IMAGE.Size = new Size(267, 26);
            FONT_I_O_SAVE_IMAGE.Text = "Save font image";
            FONT_I_O_SAVE_IMAGE.Click += FONT_I_O_SAVE_IMAGEClick;
            // 
            // FONT_I_O_LOAD_IMAGE
            // 
            FONT_I_O_LOAD_IMAGE.Name = "FONT_I_O_LOAD_IMAGE";
            FONT_I_O_LOAD_IMAGE.Size = new Size(267, 26);
            FONT_I_O_LOAD_IMAGE.Text = "Load font image";
            FONT_I_O_LOAD_IMAGE.Click += FONT_I_O_LOAD_IMAGEClick;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(FONT_LETTERS);
            groupBox7.Controls.Add(pictureBox1);
            groupBox7.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox7.Location = new Point(6, 28);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(617, 59);
            groupBox7.TabIndex = 18;
            groupBox7.TabStop = false;
            groupBox7.Text = "Font characters";
            // 
            // FONT_LETTERS
            // 
            FONT_LETTERS.BackColor = Color.Black;
            FONT_LETTERS.BackgroundImageLayout = ImageLayout.Stretch;
            FONT_LETTERS.Location = new Point(61, 27);
            FONT_LETTERS.Name = "FONT_LETTERS";
            FONT_LETTERS.Size = new Size(512, 16);
            FONT_LETTERS.SizeMode = PictureBoxSizeMode.StretchImage;
            FONT_LETTERS.TabIndex = 4;
            FONT_LETTERS.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Black;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(54, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(526, 24);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(FONT_UPPER_CASE);
            groupBox5.Controls.Add(FONT_SPECIAL_CHAR);
            groupBox5.Controls.Add(FONT_LOWER_CASE);
            groupBox5.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox5.Location = new Point(6, 93);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(635, 58);
            groupBox5.TabIndex = 17;
            groupBox5.TabStop = false;
            groupBox5.Text = "Export font to ORAO character set";
            // 
            // FONT_UPPER_CASE
            // 
            FONT_UPPER_CASE.Checked = true;
            FONT_UPPER_CASE.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_UPPER_CASE.Location = new Point(213, 25);
            FONT_UPPER_CASE.Name = "FONT_UPPER_CASE";
            FONT_UPPER_CASE.Size = new Size(207, 24);
            FONT_UPPER_CASE.TabIndex = 14;
            FONT_UPPER_CASE.TabStop = true;
            FONT_UPPER_CASE.Text = "Upper case letters";
            FONT_UPPER_CASE.UseVisualStyleBackColor = true;
            FONT_UPPER_CASE.CheckedChanged += FONT_UPPER_CASECheckedChanged;
            // 
            // FONT_SPECIAL_CHAR
            // 
            FONT_SPECIAL_CHAR.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_SPECIAL_CHAR.Location = new Point(6, 25);
            FONT_SPECIAL_CHAR.Name = "FONT_SPECIAL_CHAR";
            FONT_SPECIAL_CHAR.Size = new Size(201, 24);
            FONT_SPECIAL_CHAR.TabIndex = 16;
            FONT_SPECIAL_CHAR.Text = "Special charaters";
            FONT_SPECIAL_CHAR.UseVisualStyleBackColor = true;
            FONT_SPECIAL_CHAR.CheckedChanged += FONT_SPECIAL_CHARCheckedChanged;
            // 
            // FONT_LOWER_CASE
            // 
            FONT_LOWER_CASE.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_LOWER_CASE.Location = new Point(426, 25);
            FONT_LOWER_CASE.Name = "FONT_LOWER_CASE";
            FONT_LOWER_CASE.Size = new Size(208, 24);
            FONT_LOWER_CASE.TabIndex = 15;
            FONT_LOWER_CASE.Text = "Lower case letters";
            FONT_LOWER_CASE.UseVisualStyleBackColor = true;
            FONT_LOWER_CASE.CheckedChanged += FONT_LOWER_CASECheckedChanged;
            // 
            // FONT_DOCUMENT_OPTIONS_GROUPBOX
            // 
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label17);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(FONT_ASSEMBLER_HEXADECIMAL_ADDRESS);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(FONT_ASSEMBLER_DECIMAL_ADDRESS);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label18);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(FONT_SET_LINE_NUMBERS);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label19);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(FONT_STEP);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(FONT_FIRST_LINE_NUMBER);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(label20);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Location = new Point(6, 569);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Name = "FONT_DOCUMENT_OPTIONS_GROUPBOX";
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Size = new Size(987, 120);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 15;
            FONT_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // label17
            // 
            label17.Enabled = false;
            label17.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label17.Location = new Point(678, 27);
            label17.Name = "label17";
            label17.Size = new Size(194, 85);
            label17.TabIndex = 17;
            label17.Text = "ASSEMBLER first line decimal ADDRESS value";
            label17.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FONT_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new Point(582, 57);
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "FONT_ASSEMBLER_HEXADECIMAL_ADDRESS";
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new Size(90, 26);
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += FONT_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress;
            // 
            // FONT_ASSEMBLER_DECIMAL_ADDRESS
            // 
            FONT_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = BorderStyle.FixedSingle;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Location = new Point(888, 58);
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Name = "FONT_ASSEMBLER_DECIMAL_ADDRESS";
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Size = new Size(89, 26);
            FONT_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = HorizontalAlignment.Center;
            FONT_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] { 24576, 0, 0, 0 });
            FONT_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += FONT_ASSEMBLER_DECIMAL_ADDRESSValueChanged;
            // 
            // label18
            // 
            label18.Enabled = false;
            label18.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label18.Location = new Point(382, 27);
            label18.Name = "label18";
            label18.Size = new Size(194, 85);
            label18.TabIndex = 15;
            label18.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            label18.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FONT_SET_LINE_NUMBERS
            // 
            FONT_SET_LINE_NUMBERS.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_SET_LINE_NUMBERS.Location = new Point(11, 29);
            FONT_SET_LINE_NUMBERS.Name = "FONT_SET_LINE_NUMBERS";
            FONT_SET_LINE_NUMBERS.Size = new Size(115, 83);
            FONT_SET_LINE_NUMBERS.TabIndex = 13;
            FONT_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            FONT_SET_LINE_NUMBERS.TextAlign = ContentAlignment.MiddleCenter;
            FONT_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            FONT_SET_LINE_NUMBERS.CheckedChanged += FONT_SET_LINE_NUMBERSCheckedChanged;
            // 
            // label19
            // 
            label19.Enabled = false;
            label19.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label19.Location = new Point(302, 51);
            label19.Name = "label19";
            label19.Size = new Size(53, 22);
            label19.TabIndex = 6;
            label19.Text = "Step";
            // 
            // FONT_STEP
            // 
            FONT_STEP.BorderStyle = BorderStyle.FixedSingle;
            FONT_STEP.Enabled = false;
            FONT_STEP.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_STEP.Location = new Point(302, 86);
            FONT_STEP.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            FONT_STEP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            FONT_STEP.Name = "FONT_STEP";
            FONT_STEP.Size = new Size(77, 26);
            FONT_STEP.TabIndex = 4;
            FONT_STEP.TextAlign = HorizontalAlignment.Right;
            FONT_STEP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            FONT_STEP.ValueChanged += FONT_STEPValueChanged;
            // 
            // FONT_FIRST_LINE_NUMBER
            // 
            FONT_FIRST_LINE_NUMBER.BorderStyle = BorderStyle.FixedSingle;
            FONT_FIRST_LINE_NUMBER.Enabled = false;
            FONT_FIRST_LINE_NUMBER.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_FIRST_LINE_NUMBER.Location = new Point(177, 86);
            FONT_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] { 63999, 0, 0, 0 });
            FONT_FIRST_LINE_NUMBER.Name = "FONT_FIRST_LINE_NUMBER";
            FONT_FIRST_LINE_NUMBER.Size = new Size(77, 26);
            FONT_FIRST_LINE_NUMBER.TabIndex = 3;
            FONT_FIRST_LINE_NUMBER.TextAlign = HorizontalAlignment.Right;
            FONT_FIRST_LINE_NUMBER.Value = new decimal(new int[] { 10, 0, 0, 0 });
            FONT_FIRST_LINE_NUMBER.ValueChanged += FONT_FIRST_LINE_NUMBERValueChanged;
            // 
            // label20
            // 
            label20.Enabled = false;
            label20.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label20.Location = new Point(132, 29);
            label20.Name = "label20";
            label20.Size = new Size(164, 44);
            label20.TabIndex = 5;
            label20.Text = "First line number";
            label20.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FONT_EXPORT_DOCUMENT_GROUPBOX
            // 
            FONT_EXPORT_DOCUMENT_GROUPBOX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(groupBox8);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(FONT_ASSEMBLER_BUTTON);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(FONT_HEXDUMP_BUTTON);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(FONT_BASIC_BUTTON);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(FONT_UPDATE_BUTTON);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Location = new Point(658, 405);
            FONT_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new Size(201, 163);
            FONT_EXPORT_DOCUMENT_GROUPBOX.Name = "FONT_EXPORT_DOCUMENT_GROUPBOX";
            FONT_EXPORT_DOCUMENT_GROUPBOX.Size = new Size(335, 163);
            FONT_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 14;
            FONT_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            FONT_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(Font_Button);
            groupBox8.Controls.Add(Letter_Button);
            groupBox8.Location = new Point(189, 13);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(139, 142);
            groupBox8.TabIndex = 2;
            groupBox8.TabStop = false;
            // 
            // Font_Button
            // 
            Font_Button.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Font_Button.Location = new Point(9, 84);
            Font_Button.Name = "Font_Button";
            Font_Button.Size = new Size(124, 51);
            Font_Button.TabIndex = 19;
            Font_Button.Text = "Export Font";
            Font_Button.TextAlign = ContentAlignment.TopLeft;
            Font_Button.UseVisualStyleBackColor = true;
            // 
            // Letter_Button
            // 
            Letter_Button.Checked = true;
            Letter_Button.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Letter_Button.Location = new Point(9, 18);
            Letter_Button.Name = "Letter_Button";
            Letter_Button.Size = new Size(124, 55);
            Letter_Button.TabIndex = 18;
            Letter_Button.TabStop = true;
            Letter_Button.Text = "Export Letter";
            Letter_Button.TextAlign = ContentAlignment.TopLeft;
            Letter_Button.UseVisualStyleBackColor = true;
            Letter_Button.CheckedChanged += Letter_ButtonCheckedChanged;
            // 
            // FONT_ASSEMBLER_BUTTON
            // 
            FONT_ASSEMBLER_BUTTON.Font = new Font("Courier New", 12F);
            FONT_ASSEMBLER_BUTTON.Location = new Point(16, 40);
            FONT_ASSEMBLER_BUTTON.Name = "FONT_ASSEMBLER_BUTTON";
            FONT_ASSEMBLER_BUTTON.Size = new Size(167, 22);
            FONT_ASSEMBLER_BUTTON.TabIndex = 1;
            FONT_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            FONT_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            FONT_ASSEMBLER_BUTTON.CheckedChanged += FONT_ASSEMBLER_BUTTONCheckedChanged;
            // 
            // FONT_HEXDUMP_BUTTON
            // 
            FONT_HEXDUMP_BUTTON.Font = new Font("Courier New", 12F);
            FONT_HEXDUMP_BUTTON.Location = new Point(16, 62);
            FONT_HEXDUMP_BUTTON.Name = "FONT_HEXDUMP_BUTTON";
            FONT_HEXDUMP_BUTTON.Size = new Size(167, 22);
            FONT_HEXDUMP_BUTTON.TabIndex = 0;
            FONT_HEXDUMP_BUTTON.Text = "HEX DUMP";
            FONT_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            FONT_HEXDUMP_BUTTON.CheckedChanged += FONT_HEXDUMP_BUTTONCheckedChanged;
            // 
            // FONT_BASIC_BUTTON
            // 
            FONT_BASIC_BUTTON.Checked = true;
            FONT_BASIC_BUTTON.Font = new Font("Courier New", 12F);
            FONT_BASIC_BUTTON.Location = new Point(16, 20);
            FONT_BASIC_BUTTON.Name = "FONT_BASIC_BUTTON";
            FONT_BASIC_BUTTON.Size = new Size(167, 22);
            FONT_BASIC_BUTTON.TabIndex = 0;
            FONT_BASIC_BUTTON.TabStop = true;
            FONT_BASIC_BUTTON.Text = "BASIC";
            FONT_BASIC_BUTTON.UseVisualStyleBackColor = true;
            FONT_BASIC_BUTTON.CheckedChanged += FONT_BASIC_BUTTONCheckedChanged;
            // 
            // FONT_UPDATE_BUTTON
            // 
            FONT_UPDATE_BUTTON.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_UPDATE_BUTTON.Location = new Point(12, 85);
            FONT_UPDATE_BUTTON.Name = "FONT_UPDATE_BUTTON";
            FONT_UPDATE_BUTTON.Size = new Size(171, 72);
            FONT_UPDATE_BUTTON.TabIndex = 0;
            FONT_UPDATE_BUTTON.TabStop = false;
            FONT_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            FONT_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            FONT_UPDATE_BUTTON.Click += FONT_UPDATE_BUTTONClick;
            // 
            // LETTER_GROUP_BOX
            // 
            LETTER_GROUP_BOX.Controls.Add(panel1);
            LETTER_GROUP_BOX.Controls.Add(LETTER);
            LETTER_GROUP_BOX.Location = new Point(8, 3);
            LETTER_GROUP_BOX.Name = "LETTER_GROUP_BOX";
            LETTER_GROUP_BOX.Size = new Size(335, 399);
            LETTER_GROUP_BOX.TabIndex = 13;
            LETTER_GROUP_BOX.TabStop = false;
            LETTER_GROUP_BOX.Text = "LETTER DESIGNER";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(LETTER_PREVIEW_IMAGE);
            panel1.Location = new Point(284, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(20, 20);
            panel1.TabIndex = 4;
            // 
            // LETTER_PREVIEW_IMAGE
            // 
            LETTER_PREVIEW_IMAGE.BackColor = Color.Black;
            LETTER_PREVIEW_IMAGE.BackgroundImageLayout = ImageLayout.Stretch;
            LETTER_PREVIEW_IMAGE.Location = new Point(2, 2);
            LETTER_PREVIEW_IMAGE.Name = "LETTER_PREVIEW_IMAGE";
            LETTER_PREVIEW_IMAGE.Size = new Size(16, 16);
            LETTER_PREVIEW_IMAGE.SizeMode = PictureBoxSizeMode.StretchImage;
            LETTER_PREVIEW_IMAGE.TabIndex = 3;
            LETTER_PREVIEW_IMAGE.TabStop = false;
            // 
            // LETTER
            // 
            LETTER.BackColor = Color.White;
            LETTER.ContextMenuStrip = LETTER_DRAWING_OPTIONS;
            LETTER.Location = new Point(20, 28);
            LETTER.Name = "LETTER";
            LETTER.Size = new Size(241, 241);
            LETTER.TabIndex = 0;
            LETTER.Paint += LETTERPaint;
            LETTER.MouseDown += LETTERMouseDown;
            LETTER.MouseMove += LETTERMouseMove;
            LETTER.MouseUp += LETTERMouseUp;
            // 
            // LETTER_DRAWING_OPTIONS
            // 
            LETTER_DRAWING_OPTIONS.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LETTER_DRAWING_OPTIONS.Items.AddRange(new ToolStripItem[] { LETTER_Point, LETTER_Line, LETTER_Rectangle, LETTER_Filled_Rectangle, LETTER_Fill_Area, LETTER_Ruber, toolStripSeparator2, LETTER_Inverse, toolStripSeparator6, LETTER_Save, LETTER_Load, toolStripSeparator7, LETTER_SAVE_IMAGE, LETTER_LOAD_IMAGE });
            LETTER_DRAWING_OPTIONS.Name = "EXPORT_MENI";
            LETTER_DRAWING_OPTIONS.RenderMode = ToolStripRenderMode.System;
            LETTER_DRAWING_OPTIONS.ShowCheckMargin = true;
            LETTER_DRAWING_OPTIONS.ShowImageMargin = false;
            LETTER_DRAWING_OPTIONS.Size = new Size(268, 308);
            LETTER_DRAWING_OPTIONS.ItemClicked += LETTER_DRAWING_OPTIONSItemClicked;
            // 
            // LETTER_Point
            // 
            LETTER_Point.Checked = true;
            LETTER_Point.CheckState = CheckState.Checked;
            LETTER_Point.Name = "LETTER_Point";
            LETTER_Point.Size = new Size(267, 26);
            LETTER_Point.Text = "Point";
            // 
            // LETTER_Line
            // 
            LETTER_Line.Name = "LETTER_Line";
            LETTER_Line.Size = new Size(267, 26);
            LETTER_Line.Text = "Line";
            // 
            // LETTER_Rectangle
            // 
            LETTER_Rectangle.Name = "LETTER_Rectangle";
            LETTER_Rectangle.Size = new Size(267, 26);
            LETTER_Rectangle.Text = "Rectangle";
            // 
            // LETTER_Filled_Rectangle
            // 
            LETTER_Filled_Rectangle.DisplayStyle = ToolStripItemDisplayStyle.Text;
            LETTER_Filled_Rectangle.Name = "LETTER_Filled_Rectangle";
            LETTER_Filled_Rectangle.Size = new Size(267, 26);
            LETTER_Filled_Rectangle.Text = "Filled Rectangle";
            LETTER_Filled_Rectangle.TextImageRelation = TextImageRelation.TextBeforeImage;
            // 
            // LETTER_Fill_Area
            // 
            LETTER_Fill_Area.Name = "LETTER_Fill_Area";
            LETTER_Fill_Area.Size = new Size(267, 26);
            LETTER_Fill_Area.Text = "Fill Area";
            // 
            // LETTER_Ruber
            // 
            LETTER_Ruber.Name = "LETTER_Ruber";
            LETTER_Ruber.Size = new Size(267, 26);
            LETTER_Ruber.Text = "Rubber";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(264, 6);
            // 
            // LETTER_Inverse
            // 
            LETTER_Inverse.CheckOnClick = true;
            LETTER_Inverse.Name = "LETTER_Inverse";
            LETTER_Inverse.Size = new Size(267, 26);
            LETTER_Inverse.Text = "Inverse";
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(264, 6);
            // 
            // LETTER_Save
            // 
            LETTER_Save.Name = "LETTER_Save";
            LETTER_Save.Size = new Size(267, 26);
            LETTER_Save.Text = "Save letter";
            LETTER_Save.Click += LETTER_SAVEClick;
            // 
            // LETTER_Load
            // 
            LETTER_Load.Name = "LETTER_Load";
            LETTER_Load.Size = new Size(267, 26);
            LETTER_Load.Text = "Load letter";
            LETTER_Load.Click += LETTER_LOADClick;
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new Size(264, 6);
            // 
            // LETTER_SAVE_IMAGE
            // 
            LETTER_SAVE_IMAGE.Name = "LETTER_SAVE_IMAGE";
            LETTER_SAVE_IMAGE.Size = new Size(267, 26);
            LETTER_SAVE_IMAGE.Text = "Save letter image";
            LETTER_SAVE_IMAGE.Click += LETTER_SAVE_IMAGEClick;
            // 
            // LETTER_LOAD_IMAGE
            // 
            LETTER_LOAD_IMAGE.Name = "LETTER_LOAD_IMAGE";
            LETTER_LOAD_IMAGE.Size = new Size(267, 26);
            LETTER_LOAD_IMAGE.Text = "Load letter image";
            LETTER_LOAD_IMAGE.Click += LETTER_LOAD_IMAGEClick;
            // 
            // FONT_EXPORT_GROUP_BOX
            // 
            FONT_EXPORT_GROUP_BOX.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FONT_EXPORT_GROUP_BOX.Controls.Add(FONT_EXPORT_DOCUMENT);
            FONT_EXPORT_GROUP_BOX.Location = new Point(349, 3);
            FONT_EXPORT_GROUP_BOX.Name = "FONT_EXPORT_GROUP_BOX";
            FONT_EXPORT_GROUP_BOX.Size = new Size(644, 399);
            FONT_EXPORT_GROUP_BOX.TabIndex = 12;
            FONT_EXPORT_GROUP_BOX.TabStop = false;
            FONT_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // FONT_EXPORT_DOCUMENT
            // 
            FONT_EXPORT_DOCUMENT.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FONT_EXPORT_DOCUMENT.BackColor = Color.White;
            FONT_EXPORT_DOCUMENT.BorderStyle = BorderStyle.FixedSingle;
            FONT_EXPORT_DOCUMENT.ContextMenuStrip = FONT_EXPORT_MENU;
            FONT_EXPORT_DOCUMENT.GutterBackColor = Color.FromArgb(20, 56, 128);
            FONT_EXPORT_DOCUMENT.GutterForeColor = Color.White;
            FONT_EXPORT_DOCUMENT.Location = new Point(3, 26);
            FONT_EXPORT_DOCUMENT.MaxLength = 65536;
            FONT_EXPORT_DOCUMENT.Name = "FONT_EXPORT_DOCUMENT";
            FONT_EXPORT_DOCUMENT.ReadOnly = true;
            FONT_EXPORT_DOCUMENT.Size = new Size(638, 367);
            FONT_EXPORT_DOCUMENT.TabIndex = 0;
            FONT_EXPORT_DOCUMENT.TabStop = false;
            FONT_EXPORT_DOCUMENT.Text = resources.GetString("FONT_EXPORT_DOCUMENT.Text");
            FONT_EXPORT_DOCUMENT.KeyDown += FONT_EXPORT_DOCUMENTKeyDown;
            // 
            // FONT_EXPORT_MENU
            // 
            FONT_EXPORT_MENU.Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FONT_EXPORT_MENU.Items.AddRange(new ToolStripItem[] { UPLOAD_FONT_TO_EMULATOR, toolStripSeparator21, FONT_SAVE_EXPORT_DOCUMENT, FONT_SAVE_TAP_DOCUMENT, toolStripSeparator19, toolStripMenuItem4 });
            FONT_EXPORT_MENU.Name = "EXPORT_MENI";
            FONT_EXPORT_MENU.RenderMode = ToolStripRenderMode.System;
            FONT_EXPORT_MENU.Size = new Size(389, 120);
            // 
            // UPLOAD_FONT_TO_EMULATOR
            // 
            UPLOAD_FONT_TO_EMULATOR.Name = "UPLOAD_FONT_TO_EMULATOR";
            UPLOAD_FONT_TO_EMULATOR.Size = new Size(388, 26);
            UPLOAD_FONT_TO_EMULATOR.Text = "Upload to Emulator";
            UPLOAD_FONT_TO_EMULATOR.Click += UPLOAD_TO_EMULATORClick;
            // 
            // toolStripSeparator21
            // 
            toolStripSeparator21.Name = "toolStripSeparator21";
            toolStripSeparator21.Size = new Size(385, 6);
            // 
            // FONT_SAVE_EXPORT_DOCUMENT
            // 
            FONT_SAVE_EXPORT_DOCUMENT.Name = "FONT_SAVE_EXPORT_DOCUMENT";
            FONT_SAVE_EXPORT_DOCUMENT.Size = new Size(388, 26);
            FONT_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            FONT_SAVE_EXPORT_DOCUMENT.Click += FONT_SAVE_EXPORT_DOCUMENTClick;
            // 
            // FONT_SAVE_TAP_DOCUMENT
            // 
            FONT_SAVE_TAP_DOCUMENT.Name = "FONT_SAVE_TAP_DOCUMENT";
            FONT_SAVE_TAP_DOCUMENT.Size = new Size(388, 26);
            FONT_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            FONT_SAVE_TAP_DOCUMENT.Click += FONT_SAVE_TAP_DOCUMENTClick;
            // 
            // toolStripSeparator19
            // 
            toolStripSeparator19.Name = "toolStripSeparator19";
            toolStripSeparator19.Size = new Size(385, 6);
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(388, 26);
            toolStripMenuItem4.Text = "Create WAV";
            toolStripMenuItem4.Click += CREATE_WAV_ARCHIVE_Click;
            // 
            // tabPage9
            // 
            tabPage9.Location = new Point(4, 4);
            tabPage9.Name = "tabPage9";
            tabPage9.Padding = new Padding(3);
            tabPage9.Size = new Size(1000, 701);
            tabPage9.TabIndex = 5;
            tabPage9.Text = " ORAO EMULATOR ";
            tabPage9.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1008, 729);
            Controls.Add(GLAVNI_TAB);
            DoubleBuffered = true;
            Font = new Font("Courier New", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            KeyPreview = true;
            MinimumSize = new Size(1024, 768);
            Name = "MainForm";
            Text = " ORAO  MOS 6502  ASSEMBLER";
            KeyDown += MainForm_KeyDown;
            ASSEMBLER_MENI.ResumeLayout(false);
            EXPORT_MENI.ResumeLayout(false);
            BASIC_MENI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            IMAGE_EXPORT_MENU.ResumeLayout(false);
            tabPage6.ResumeLayout(false);
            IMAGE_GROUPBOX.ResumeLayout(false);
            IMAGE_BIT_NUMBERING_GROUPBOX.ResumeLayout(false);
            IMAGE_BACKGROUND_GROUPBOX.ResumeLayout(false);
            COMPRESSION_METHOD_GROUPBOX.ResumeLayout(false);
            CONVERSION_METHOD_GROUPBOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)IMAGE_PICTUREBOX).EndInit();
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)IMAGE_ASSEMBLER_DECIMAL_ADDRESS).EndInit();
            ((System.ComponentModel.ISupportInitialize)IMAGE_STEP).EndInit();
            ((System.ComponentModel.ISupportInitialize)IMAGE_FIRST_LINE_NUMBER).EndInit();
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            IMAGE_EXPORT_GROUP_BOX.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            BASIC_TAB.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Maksimalno_Karaktera_Finalni_Dokument).EndInit();
            ((System.ComponentModel.ISupportInitialize)Maksimalno_Karaktera_Osnovni_Dokument).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Korak).EndInit();
            ((System.ComponentModel.ISupportInitialize)Broj_Prve_Linije).EndInit();
            tabPage1.ResumeLayout(false);
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ASSEMBLER_STEP).EndInit();
            ((System.ComponentModel.ISupportInitialize)ASSEMBLER_FIRST_LINE_NUMBER).EndInit();
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            ASSEMBLER_GROUPBOX.ResumeLayout(false);
            ASSEMBLER_EXPORT_GROUP_BOX.ResumeLayout(false);
            ASSEMBLER_EXPORT_GROUP_BOX.PerformLayout();
            GLAVNI_TAB.ResumeLayout(false);
            tabPage7.ResumeLayout(false);
            SPRITE_PREVIEW_GROUP_BOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)SPRITE_PREVIEW_IMAGE).EndInit();
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)SPRITE_FIRST_LINE_NUMBER).EndInit();
            ((System.ComponentModel.ISupportInitialize)SPRITE_ASSEMBLER_DECIMAL_ADDRESS).EndInit();
            ((System.ComponentModel.ISupportInitialize)SPRITE_STEP).EndInit();
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            SPRITE_GROUP_BOX.ResumeLayout(false);
            SPRITE_DRAWING_OPTIONS.ResumeLayout(false);
            SPRITE_EXPORT_GROUP_BOX.ResumeLayout(false);
            SPRITE_EXPORT_MENU.ResumeLayout(false);
            tabPage8.ResumeLayout(false);
            FONT_GROUP_BOX.ResumeLayout(false);
            FONT_I_O.ResumeLayout(false);
            groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)FONT_LETTERS).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox5.ResumeLayout(false);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            FONT_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FONT_ASSEMBLER_DECIMAL_ADDRESS).EndInit();
            ((System.ComponentModel.ISupportInitialize)FONT_STEP).EndInit();
            ((System.ComponentModel.ISupportInitialize)FONT_FIRST_LINE_NUMBER).EndInit();
            FONT_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            LETTER_GROUP_BOX.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)LETTER_PREVIEW_IMAGE).EndInit();
            LETTER_DRAWING_OPTIONS.ResumeLayout(false);
            FONT_EXPORT_GROUP_BOX.ResumeLayout(false);
            FONT_EXPORT_MENU.ResumeLayout(false);
            ResumeLayout(false);

        }
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_LOAD_IMAGE;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_SAVE_IMAGE;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.RadioButton FONT_LOWER_CASE;
        private System.Windows.Forms.RadioButton FONT_SPECIAL_CHAR;
        private System.Windows.Forms.RadioButton FONT_UPPER_CASE;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_ERASE_LETTER;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_LOAD_LETTER;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.RadioButton Letter_Button;
        private System.Windows.Forms.RadioButton Font_Button;
        private System.Windows.Forms.PictureBox FONT_LETTERS;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_SAVE;
        private System.Windows.Forms.ToolStripMenuItem FONT_I_O_LOAD;
        private System.Windows.Forms.ContextMenuStrip FONT_I_O;
        private System.Windows.Forms.GroupBox FONT_GROUP_BOX;
        private System.Windows.Forms.PictureBox LETTER_PREVIEW_IMAGE;
        private System.Windows.Forms.ToolStripMenuItem LETTER_LOAD_IMAGE;
        private System.Windows.Forms.ToolStripMenuItem LETTER_SAVE_IMAGE;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Load;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Save;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Inverse;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Ruber;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Fill_Area;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Filled_Rectangle;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Rectangle;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Line;
        private System.Windows.Forms.ToolStripMenuItem LETTER_Point;
        private System.Windows.Forms.ContextMenuStrip LETTER_DRAWING_OPTIONS;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Line;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Point;
        private System.Windows.Forms.ContextMenuStrip EXPORT_MENI;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_LOAD_IMAGE;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_SAVE_IMAGE;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.PictureBox SPRITE_PREVIEW_IMAGE;
        private System.Windows.Forms.GroupBox SPRITE_PREVIEW_GROUP_BOX;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Inverse;
        private System.Windows.Forms.ToolStripMenuItem FONT_SAVE_TAP_DOCUMENT;
        private System.Windows.Forms.ToolStripMenuItem FONT_SAVE_EXPORT_DOCUMENT;
        private System.Windows.Forms.ContextMenuStrip FONT_EXPORT_MENU;
        public OraoCodeEditor FONT_EXPORT_DOCUMENT;
        private System.Windows.Forms.GroupBox FONT_EXPORT_GROUP_BOX;
        private System.Windows.Forms.Panel LETTER;
        private System.Windows.Forms.GroupBox LETTER_GROUP_BOX;
        private System.Windows.Forms.Button FONT_UPDATE_BUTTON;
        private System.Windows.Forms.RadioButton FONT_BASIC_BUTTON;
        private System.Windows.Forms.RadioButton FONT_HEXDUMP_BUTTON;
        private System.Windows.Forms.RadioButton FONT_ASSEMBLER_BUTTON;
        private System.Windows.Forms.GroupBox FONT_EXPORT_DOCUMENT_GROUPBOX;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.NumericUpDown FONT_FIRST_LINE_NUMBER;
        private System.Windows.Forms.NumericUpDown FONT_STEP;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.CheckBox FONT_SET_LINE_NUMBERS;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.NumericUpDown FONT_ASSEMBLER_DECIMAL_ADDRESS;
        private System.Windows.Forms.TextBox FONT_ASSEMBLER_HEXADECIMAL_ADDRESS;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.GroupBox FONT_DOCUMENT_OPTIONS_GROUPBOX;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_LOAD;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_SAVE;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Rubber;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Filled_Rectangle;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Rectangle;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_Fill_Area;
        private System.Windows.Forms.ContextMenuStrip SPRITE_DRAWING_OPTIONS;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_SAVE_TAP_DOCUMENT;
        private System.Windows.Forms.ToolStripMenuItem SPRITE_SAVE_EXPORT_DOCUMENT;
        private System.Windows.Forms.ContextMenuStrip SPRITE_EXPORT_MENU;
        private System.Windows.Forms.RadioButton SPRITE_ASSEMBLER_BUTTON;
        private System.Windows.Forms.RadioButton IMAGE_MSB_0;
        private System.Windows.Forms.RadioButton IMAGE_LSB_0;
        private System.Windows.Forms.GroupBox IMAGE_BIT_NUMBERING_GROUPBOX;
        private System.Windows.Forms.RadioButton IMAGE_ASSEMBLER_BUTTON;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.NumericUpDown SPRITE_FIRST_LINE_NUMBER;
        private System.Windows.Forms.NumericUpDown SPRITE_STEP;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckBox SPRITE_SET_LINE_NUMBERS;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.NumericUpDown SPRITE_ASSEMBLER_DECIMAL_ADDRESS;
        private System.Windows.Forms.TextBox SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.GroupBox SPRITE_DOCUMENT_OPTIONS_GROUPBOX;
        private System.Windows.Forms.Button SPRITE_UPDATE_BUTTON;
        private System.Windows.Forms.RadioButton SPRITE_BASIC_BUTTON;
        private System.Windows.Forms.RadioButton SPRITE_HEXDUMP_BUTTON;
        private System.Windows.Forms.GroupBox SPRITE_EXPORT_DOCUMENT_GROUPBOX;
        private System.Windows.Forms.Panel SPRITE;
        public OraoCodeEditor SPRITE_EXPORT_DOCUMENT;
        private System.Windows.Forms.GroupBox SPRITE_EXPORT_GROUP_BOX;
        private System.Windows.Forms.GroupBox SPRITE_GROUP_BOX;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.Label Labela_Provera_Sintakse_1;
        private System.Windows.Forms.ProgressBar Provera_Sintakse_Brojač_1;
        private System.Windows.Forms.CheckBox Numeriši_Linije;
        private System.Windows.Forms.Label Labela_Provera_Sintakse;
        private System.Windows.Forms.ProgressBar Provera_Sintakse_Brojač;
        private System.Windows.Forms.CheckBox Proveri_Sintaksu_Osnovnog_Dokumenta;
        private System.Windows.Forms.CheckBox Proveri_Sintaksu_Finalnog_Dokumenta;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox Ukloni_Space_Karaktere;
        private System.Windows.Forms.CheckBox Ukloni_REM_Komentare;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.RadioButton BASIC_COMPRESSION_METHOD;
        private System.Windows.Forms.RadioButton ASSEMBLER_COMPRESION_METHOD;
        private System.Windows.Forms.GroupBox COMPRESSION_METHOD_GROUPBOX;
        private System.Windows.Forms.CheckBox IMAGE_COMPRESSION;
        private System.Windows.Forms.RadioButton IMAGE_CONVERSION_METHOD_BYTE_ARRAY;
        private System.Windows.Forms.RadioButton IMAGE_CONVERSION_METHOD_LINE_ARRAY;
        private System.Windows.Forms.GroupBox CONVERSION_METHOD_GROUPBOX;
        private System.Windows.Forms.RadioButton IMAGE_BACKGROUND_BLACK_BUTTON;
        private System.Windows.Forms.RadioButton IMAGE_BACKGORUND_WHITE_BUTTON;
        private System.Windows.Forms.GroupBox IMAGE_BACKGROUND_GROUPBOX;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown IMAGE_ASSEMBLER_DECIMAL_ADDRESS;
        private System.Windows.Forms.TextBox IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ToolStripMenuItem IMAGE_SAVE_TAP_DOCUMENT;
        private System.Windows.Forms.ToolStripMenuItem IMAGE_SAVE_EXPORT_DOCUMENT;
        private System.Windows.Forms.ContextMenuStrip IMAGE_EXPORT_MENU;
        private System.Windows.Forms.OpenFileDialog IMAGE_LOAD_DIALOG;
        private System.Windows.Forms.Button LOAD_IMAGE_BUTTON;
        private System.Windows.Forms.PictureBox IMAGE_PICTUREBOX;
        private System.Windows.Forms.GroupBox IMAGE_GROUPBOX;
        private System.Windows.Forms.Button IMAGE_UPDATE_BUTTON;
        private System.Windows.Forms.RadioButton IMAGE_BASIC_BUTTON;
        private System.Windows.Forms.RadioButton IMAGE_HEXDUMP_BUTTON;
        private System.Windows.Forms.GroupBox IMAGE_EXPORT_DOCUMENT_GROUPBOX;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown IMAGE_FIRST_LINE_NUMBER;
        private System.Windows.Forms.NumericUpDown IMAGE_STEP;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox IMAGE_SET_LINE_NUMBERS;
        private System.Windows.Forms.GroupBox IMAGE_DOCUMENT_OPTIONS_GROUPBOX;
        public OraoCodeEditor IMAGE_EXPORT_DOCUMENT;
        private System.Windows.Forms.GroupBox IMAGE_EXPORT_GROUP_BOX;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.CheckBox BASIC_YUSCII_CODE_TABLE_CHECKBOX;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown numericUpDown3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.SaveFileDialog SAVE_TAP_DIALOG;
        private System.Windows.Forms.CheckBox ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX;
        private System.Windows.Forms.GroupBox ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX;
        private System.Windows.Forms.SaveFileDialog SNIMI_DOKUMENT_DIJALOG;
        private System.Windows.Forms.ToolStripMenuItem Snimi_Finalni_Dokument_Opcija;
        private System.Windows.Forms.ToolStripMenuItem Snimi_Osnovni_Dokument_Opcija;
        private System.Windows.Forms.ToolStripMenuItem Učitaj_Osnovni_Dokument_Opcija;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem Izvezi_U_TAP_Dokument_Opcija;
        private System.Windows.Forms.ContextMenuStrip BASIC_MENI;
        private System.Windows.Forms.OpenFileDialog Učitaj_Dokument_Dijalog;
        private System.Windows.Forms.NumericUpDown Maksimalno_Karaktera_Osnovni_Dokument;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown Korak;
        private System.Windows.Forms.NumericUpDown Broj_Prve_Linije;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabPage tabPage5;
        private OraoCodeEditor Numerisani_Program;
        private System.Windows.Forms.TabPage tabPage4;
        private OraoCodeEditor Izvorni_Program;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabControl BASIC_TAB;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabControl GLAVNI_TAB;
        private System.Windows.Forms.CheckBox ASSEMBLER_SET_LINE_NUMBERS;
        private System.Windows.Forms.NumericUpDown ASSEMBLER_STEP;
        private System.Windows.Forms.NumericUpDown ASSEMBLER_FIRST_LINE_NUMBER;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem SAVE_TAP_DOCUMENT;
        private System.Windows.Forms.CheckBox IGNORE_WARNINGS;
        private System.Windows.Forms.SaveFileDialog SAVE_DIALOG;
        private System.Windows.Forms.OpenFileDialog LOAD_DIALOG;
        private System.Windows.Forms.ToolStripMenuItem LOAD_ASSEMBLER_DOCUMENT;
        private System.Windows.Forms.ContextMenuStrip ASSEMBLER_MENI;
        private System.Windows.Forms.ToolStripMenuItem SAVE_ASSEMBLER_DOCUMENT;
        private System.Windows.Forms.Button ASSEMBLER_UPDATE_BUTTON;
        private System.Windows.Forms.ToolStripMenuItem SAVE_EXPORT_DOCUMENT;
        private System.Windows.Forms.RadioButton ASSEMBLER_DISASSEMBLER_BUTTON;
        private System.Windows.Forms.RadioButton ASSEMBLER_BASIC_BUTTON;
        private System.Windows.Forms.RadioButton ASSEMBLER_HEXDUMP_BUTTON;
        private System.Windows.Forms.GroupBox ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX;
        public OraoCodeEditor ASSEMBLER_IMPORT_DOCUMENT;
        public System.Windows.Forms.TextBox ASSEMBLER_EXPORT_DOCUMENT;
        private System.Windows.Forms.GroupBox ASSEMBLER_EXPORT_GROUP_BOX;
        private System.Windows.Forms.GroupBox ASSEMBLER_GROUPBOX;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripMenuItem CREATE_WAV;
        private System.Windows.Forms.ToolStripMenuItem Kreiraj_WAV_Opcija;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator13;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator14;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator17;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator19;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem Učitaj_U_Emulator_Opcija;
        private ToolStripSeparator toolStripSeparator12;
        private ToolStripMenuItem Učitaj_i_Pokreni_u_Emulatoru_Opcija;
        private ToolStripSeparator toolStripSeparator15;
        private ToolStripMenuItem UPLOAD_TO_EMULATOR;
        private ToolStripSeparator toolStripSeparator16;
        private ToolStripMenuItem UPLOAD_IMAGE_TO_EMULATOR;
        private ToolStripSeparator toolStripSeparator18;
        private ToolStripMenuItem UPLOAD_SPRITE_TO_EMULATOR;
        private ToolStripSeparator toolStripSeparator20;
        private ToolStripMenuItem UPLOAD_FONT_TO_EMULATOR;
        private ToolStripSeparator toolStripSeparator21;
        private CheckBox Finalni_Dokument_Maksimalno_Karaktera_U_Liniji;
        private CheckBox Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji;
        private Label label21;
        private NumericUpDown Maksimalno_Karaktera_Finalni_Dokument;
    }
}