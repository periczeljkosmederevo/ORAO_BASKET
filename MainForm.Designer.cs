/******************************************************************************
 * Program name  : ORAO BASKET                                                *
 * Program ver.  : 1.0                                                        *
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
 ************************************/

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
			if (disposing) {
				if (components != null) {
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ToolStripMenuItem FONT_I_O_ERASE_ALL_LETTERS;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.ASSEMBLER_MENI = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SAVE_ASSEMBLER_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.LOAD_ASSEMBLER_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.EXPORT_MENI = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SAVE_EXPORT_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.SAVE_TAP_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.CREATE_WAV = new System.Windows.Forms.ToolStripMenuItem();
            this.LOAD_DIALOG = new System.Windows.Forms.OpenFileDialog();
            this.SAVE_DIALOG = new System.Windows.Forms.SaveFileDialog();
            this.BASIC_MENI = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Izvezi_U_TAP_Dokument_Opcija = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.Kreiraj_WAV_Opcija = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator13 = new System.Windows.Forms.ToolStripSeparator();
            this.Učitaj_Osnovni_Dokument_Opcija = new System.Windows.Forms.ToolStripMenuItem();
            this.Snimi_Osnovni_Dokument_Opcija = new System.Windows.Forms.ToolStripMenuItem();
            this.Snimi_Finalni_Dokument_Opcija = new System.Windows.Forms.ToolStripMenuItem();
            this.Učitaj_Dokument_Dijalog = new System.Windows.Forms.OpenFileDialog();
            this.SNIMI_DOKUMENT_DIJALOG = new System.Windows.Forms.SaveFileDialog();
            this.SAVE_TAP_DIALOG = new System.Windows.Forms.SaveFileDialog();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
            this.IMAGE_EXPORT_MENU = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.IMAGE_SAVE_EXPORT_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.IMAGE_SAVE_TAP_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.IMAGE_LOAD_DIALOG = new System.Windows.Forms.OpenFileDialog();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.IMAGE_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_BIT_NUMBERING_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_LSB_0 = new System.Windows.Forms.RadioButton();
            this.IMAGE_MSB_0 = new System.Windows.Forms.RadioButton();
            this.IMAGE_BACKGROUND_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_BACKGORUND_WHITE_BUTTON = new System.Windows.Forms.RadioButton();
            this.IMAGE_BACKGROUND_BLACK_BUTTON = new System.Windows.Forms.RadioButton();
            this.COMPRESSION_METHOD_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.ASSEMBLER_COMPRESION_METHOD = new System.Windows.Forms.RadioButton();
            this.IMAGE_COMPRESSION = new System.Windows.Forms.CheckBox();
            this.BASIC_COMPRESSION_METHOD = new System.Windows.Forms.RadioButton();
            this.CONVERSION_METHOD_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY = new System.Windows.Forms.RadioButton();
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY = new System.Windows.Forms.RadioButton();
            this.IMAGE_PICTUREBOX = new System.Windows.Forms.PictureBox();
            this.LOAD_IMAGE_BUTTON = new System.Windows.Forms.Button();
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS = new System.Windows.Forms.TextBox();
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.IMAGE_SET_LINE_NUMBERS = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.IMAGE_STEP = new System.Windows.Forms.NumericUpDown();
            this.IMAGE_FIRST_LINE_NUMBER = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_ASSEMBLER_BUTTON = new System.Windows.Forms.RadioButton();
            this.IMAGE_HEXDUMP_BUTTON = new System.Windows.Forms.RadioButton();
            this.IMAGE_BASIC_BUTTON = new System.Windows.Forms.RadioButton();
            this.IMAGE_UPDATE_BUTTON = new System.Windows.Forms.Button();
            this.IMAGE_EXPORT_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.IMAGE_EXPORT_DOCUMENT = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.BASIC_TAB = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.Provera_Sintakse_Brojač_1 = new System.Windows.Forms.ProgressBar();
            this.Labela_Provera_Sintakse_1 = new System.Windows.Forms.Label();
            this.Izvorni_Program = new System.Windows.Forms.TextBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.Numerisani_Program = new System.Windows.Forms.TextBox();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.Provera_Sintakse_Brojač = new System.Windows.Forms.ProgressBar();
            this.Labela_Provera_Sintakse = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.Ukloni_REM_Komentare = new System.Windows.Forms.CheckBox();
            this.Ukloni_Space_Karaktere = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.Proveri_Sintaksu_Finalnog_Dokumenta = new System.Windows.Forms.CheckBox();
            this.Proveri_Sintaksu_Osnovnog_Dokumenta = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Maksimalno_Karaktera = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Numeriši_Linije = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.Korak = new System.Windows.Forms.NumericUpDown();
            this.Broj_Prve_Linije = new System.Windows.Forms.NumericUpDown();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.ASSEMBLER_SET_LINE_NUMBERS = new System.Windows.Forms.CheckBox();
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.IGNORE_WARNINGS = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ASSEMBLER_STEP = new System.Windows.Forms.NumericUpDown();
            this.ASSEMBLER_FIRST_LINE_NUMBER = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.ASSEMBLER_HEXDUMP_BUTTON = new System.Windows.Forms.RadioButton();
            this.ASSEMBLER_BASIC_BUTTON = new System.Windows.Forms.RadioButton();
            this.ASSEMBLER_DISASSEMBLER_BUTTON = new System.Windows.Forms.RadioButton();
            this.ASSEMBLER_UPDATE_BUTTON = new System.Windows.Forms.Button();
            this.ASSEMBLER_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.ASSEMBLER_IMPORT_DOCUMENT = new System.Windows.Forms.TextBox();
            this.ASSEMBLER_EXPORT_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.ASSEMBLER_EXPORT_DOCUMENT = new System.Windows.Forms.TextBox();
            this.GLAVNI_TAB = new System.Windows.Forms.TabControl();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.SPRITE_PREVIEW_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.SPRITE_PREVIEW_IMAGE = new System.Windows.Forms.PictureBox();
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.SPRITE_SET_LINE_NUMBERS = new System.Windows.Forms.CheckBox();
            this.label15 = new System.Windows.Forms.Label();
            this.SPRITE_STEP = new System.Windows.Forms.NumericUpDown();
            this.SPRITE_FIRST_LINE_NUMBER = new System.Windows.Forms.NumericUpDown();
            this.label16 = new System.Windows.Forms.Label();
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.SPRITE_ASSEMBLER_BUTTON = new System.Windows.Forms.RadioButton();
            this.SPRITE_HEXDUMP_BUTTON = new System.Windows.Forms.RadioButton();
            this.SPRITE_BASIC_BUTTON = new System.Windows.Forms.RadioButton();
            this.SPRITE_UPDATE_BUTTON = new System.Windows.Forms.Button();
            this.SPRITE_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.SPRITE = new System.Windows.Forms.Panel();
            this.SPRITE_DRAWING_OPTIONS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SPRITE_Point = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_Line = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_Rectangle = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_Filled_Rectangle = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_Fill_Area = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_Rubber = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.SPRITE_Inverse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.SPRITE_SAVE = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_LOAD = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.SPRITE_SAVE_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_LOAD_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_EXPORT_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.SPRITE_EXPORT_DOCUMENT = new System.Windows.Forms.TextBox();
            this.SPRITE_EXPORT_MENU = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SPRITE_SAVE_EXPORT_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.SPRITE_SAVE_TAP_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator17 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.FONT_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.FONT_I_O = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.FONT_I_O_LOAD_LETTER = new System.Windows.Forms.ToolStripMenuItem();
            this.FONT_I_O_ERASE_LETTER = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.FONT_I_O_SAVE = new System.Windows.Forms.ToolStripMenuItem();
            this.FONT_I_O_LOAD = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.FONT_I_O_SAVE_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.FONT_I_O_LOAD_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.FONT_LETTERS = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.FONT_UPPER_CASE = new System.Windows.Forms.RadioButton();
            this.FONT_SPECIAL_CHAR = new System.Windows.Forms.RadioButton();
            this.FONT_LOWER_CASE = new System.Windows.Forms.RadioButton();
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS = new System.Windows.Forms.TextBox();
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS = new System.Windows.Forms.NumericUpDown();
            this.label18 = new System.Windows.Forms.Label();
            this.FONT_SET_LINE_NUMBERS = new System.Windows.Forms.CheckBox();
            this.label19 = new System.Windows.Forms.Label();
            this.FONT_STEP = new System.Windows.Forms.NumericUpDown();
            this.FONT_FIRST_LINE_NUMBER = new System.Windows.Forms.NumericUpDown();
            this.label20 = new System.Windows.Forms.Label();
            this.FONT_EXPORT_DOCUMENT_GROUPBOX = new System.Windows.Forms.GroupBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.Font_Button = new System.Windows.Forms.RadioButton();
            this.Letter_Button = new System.Windows.Forms.RadioButton();
            this.FONT_ASSEMBLER_BUTTON = new System.Windows.Forms.RadioButton();
            this.FONT_HEXDUMP_BUTTON = new System.Windows.Forms.RadioButton();
            this.FONT_BASIC_BUTTON = new System.Windows.Forms.RadioButton();
            this.FONT_UPDATE_BUTTON = new System.Windows.Forms.Button();
            this.LETTER_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LETTER_PREVIEW_IMAGE = new System.Windows.Forms.PictureBox();
            this.LETTER = new System.Windows.Forms.Panel();
            this.LETTER_DRAWING_OPTIONS = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.LETTER_Point = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Line = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Rectangle = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Filled_Rectangle = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Fill_Area = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Ruber = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.LETTER_Inverse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.LETTER_Save = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_Load = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.LETTER_SAVE_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.LETTER_LOAD_IMAGE = new System.Windows.Forms.ToolStripMenuItem();
            this.FONT_EXPORT_GROUP_BOX = new System.Windows.Forms.GroupBox();
            this.FONT_EXPORT_DOCUMENT = new System.Windows.Forms.TextBox();
            this.FONT_EXPORT_MENU = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.FONT_SAVE_EXPORT_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.FONT_SAVE_TAP_DOCUMENT = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator19 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            FONT_I_O_ERASE_ALL_LETTERS = new System.Windows.Forms.ToolStripMenuItem();
            this.ASSEMBLER_MENI.SuspendLayout();
            this.EXPORT_MENI.SuspendLayout();
            this.BASIC_MENI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).BeginInit();
            this.IMAGE_EXPORT_MENU.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.IMAGE_GROUPBOX.SuspendLayout();
            this.IMAGE_BIT_NUMBERING_GROUPBOX.SuspendLayout();
            this.IMAGE_BACKGROUND_GROUPBOX.SuspendLayout();
            this.COMPRESSION_METHOD_GROUPBOX.SuspendLayout();
            this.CONVERSION_METHOD_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_PICTUREBOX)).BeginInit();
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_STEP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_FIRST_LINE_NUMBER)).BeginInit();
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            this.IMAGE_EXPORT_GROUP_BOX.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.BASIC_TAB.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Maksimalno_Karaktera)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Korak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Broj_Prve_Linije)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ASSEMBLER_STEP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ASSEMBLER_FIRST_LINE_NUMBER)).BeginInit();
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            this.ASSEMBLER_GROUPBOX.SuspendLayout();
            this.ASSEMBLER_EXPORT_GROUP_BOX.SuspendLayout();
            this.GLAVNI_TAB.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.SPRITE_PREVIEW_GROUP_BOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_PREVIEW_IMAGE)).BeginInit();
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_STEP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_FIRST_LINE_NUMBER)).BeginInit();
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            this.SPRITE_GROUP_BOX.SuspendLayout();
            this.SPRITE_DRAWING_OPTIONS.SuspendLayout();
            this.SPRITE_EXPORT_GROUP_BOX.SuspendLayout();
            this.SPRITE_EXPORT_MENU.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.FONT_GROUP_BOX.SuspendLayout();
            this.FONT_I_O.SuspendLayout();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_LETTERS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_ASSEMBLER_DECIMAL_ADDRESS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_STEP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_FIRST_LINE_NUMBER)).BeginInit();
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.LETTER_GROUP_BOX.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LETTER_PREVIEW_IMAGE)).BeginInit();
            this.LETTER_DRAWING_OPTIONS.SuspendLayout();
            this.FONT_EXPORT_GROUP_BOX.SuspendLayout();
            this.FONT_EXPORT_MENU.SuspendLayout();
            this.SuspendLayout();
            // 
            // FONT_I_O_ERASE_ALL_LETTERS
            // 
            FONT_I_O_ERASE_ALL_LETTERS.Name = "FONT_I_O_ERASE_ALL_LETTERS";
            FONT_I_O_ERASE_ALL_LETTERS.Size = new System.Drawing.Size(267, 26);
            FONT_I_O_ERASE_ALL_LETTERS.Text = "Erase all letters";
            FONT_I_O_ERASE_ALL_LETTERS.Click += new System.EventHandler(this.FONT_I_O_ERASE_ALL_LETTERSClick);
            // 
            // ASSEMBLER_MENI
            // 
            this.ASSEMBLER_MENI.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_MENI.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SAVE_ASSEMBLER_DOCUMENT,
            this.LOAD_ASSEMBLER_DOCUMENT});
            this.ASSEMBLER_MENI.Name = "EXPORT_MENI";
            this.ASSEMBLER_MENI.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.ASSEMBLER_MENI.Size = new System.Drawing.Size(356, 56);
            // 
            // SAVE_ASSEMBLER_DOCUMENT
            // 
            this.SAVE_ASSEMBLER_DOCUMENT.Name = "SAVE_ASSEMBLER_DOCUMENT";
            this.SAVE_ASSEMBLER_DOCUMENT.Size = new System.Drawing.Size(355, 26);
            this.SAVE_ASSEMBLER_DOCUMENT.Text = "Export to text document";
            this.SAVE_ASSEMBLER_DOCUMENT.Click += new System.EventHandler(this.SAVE_ASSEMBLER_DOCUMENTClick);
            // 
            // LOAD_ASSEMBLER_DOCUMENT
            // 
            this.LOAD_ASSEMBLER_DOCUMENT.Name = "LOAD_ASSEMBLER_DOCUMENT";
            this.LOAD_ASSEMBLER_DOCUMENT.Size = new System.Drawing.Size(355, 26);
            this.LOAD_ASSEMBLER_DOCUMENT.Text = "Import from text document";
            this.LOAD_ASSEMBLER_DOCUMENT.Click += new System.EventHandler(this.LOAD_ASSEMBLER_DOCUMENTClick);
            // 
            // EXPORT_MENI
            // 
            this.EXPORT_MENI.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.EXPORT_MENI.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SAVE_EXPORT_DOCUMENT,
            this.SAVE_TAP_DOCUMENT,
            this.toolStripSeparator11,
            this.CREATE_WAV});
            this.EXPORT_MENI.Name = "EXPORT_MENI";
            this.EXPORT_MENI.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.EXPORT_MENI.Size = new System.Drawing.Size(433, 88);
            // 
            // SAVE_EXPORT_DOCUMENT
            // 
            this.SAVE_EXPORT_DOCUMENT.Name = "SAVE_EXPORT_DOCUMENT";
            this.SAVE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(432, 26);
            this.SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            this.SAVE_EXPORT_DOCUMENT.Click += new System.EventHandler(this.SAVE_EXPORT_DOCUMENTClick);
            // 
            // SAVE_TAP_DOCUMENT
            // 
            this.SAVE_TAP_DOCUMENT.Name = "SAVE_TAP_DOCUMENT";
            this.SAVE_TAP_DOCUMENT.Size = new System.Drawing.Size(432, 26);
            this.SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";
            this.SAVE_TAP_DOCUMENT.Click += new System.EventHandler(this.SAVE_TAP_DOCUMENTClick);
            // 
            // toolStripSeparator11
            // 
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new System.Drawing.Size(429, 6);
            // 
            // CREATE_WAV
            // 
            this.CREATE_WAV.Name = "CREATE_WAV";
            this.CREATE_WAV.Size = new System.Drawing.Size(432, 26);
            this.CREATE_WAV.Text = "Create WAV";
            this.CREATE_WAV.Click += new System.EventHandler(this.CREATE_WAV_ARCHIVE_Click);
            // 
            // LOAD_DIALOG
            // 
            this.LOAD_DIALOG.DefaultExt = "txt";
            this.LOAD_DIALOG.FileName = "Select document";
            this.LOAD_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            this.LOAD_DIALOG.InitialDirectory = "My documents";
            this.LOAD_DIALOG.RestoreDirectory = true;
            this.LOAD_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // SAVE_DIALOG
            // 
            this.SAVE_DIALOG.DefaultExt = "txt";
            this.SAVE_DIALOG.FileName = "Select  document";
            this.SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            this.SAVE_DIALOG.InitialDirectory = "My documents";
            this.SAVE_DIALOG.RestoreDirectory = true;
            this.SAVE_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // BASIC_MENI
            // 
            this.BASIC_MENI.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.BASIC_MENI.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Izvezi_U_TAP_Dokument_Opcija,
            this.toolStripSeparator4,
            this.Kreiraj_WAV_Opcija,
            this.toolStripSeparator13,
            this.Učitaj_Osnovni_Dokument_Opcija,
            this.Snimi_Osnovni_Dokument_Opcija,
            this.Snimi_Finalni_Dokument_Opcija});
            this.BASIC_MENI.Name = "Osnovni_Dokument_Meni";
            this.BASIC_MENI.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.BASIC_MENI.ShowImageMargin = false;
            this.BASIC_MENI.Size = new System.Drawing.Size(309, 146);
            // 
            // Izvezi_U_TAP_Dokument_Opcija
            // 
            this.Izvezi_U_TAP_Dokument_Opcija.Name = "Izvezi_U_TAP_Dokument_Opcija";
            this.Izvezi_U_TAP_Dokument_Opcija.Size = new System.Drawing.Size(308, 26);
            this.Izvezi_U_TAP_Dokument_Opcija.Text = "Izvezi u TAP dokument";
            this.Izvezi_U_TAP_Dokument_Opcija.ToolTipText = " \r\n   PRVO POKREĆE OPCIJU ZA SNIMANJE OBA DOKUMENTA,   \r\n   A ZATIM I KONVERZIJU " +
    "FINALNOG BASIC PROGRAMA         \r\n   U  TAP DOKUMENT.\r\n\r\n";
            this.Izvezi_U_TAP_Dokument_Opcija.Visible = false;
            this.Izvezi_U_TAP_Dokument_Opcija.Click += new System.EventHandler(this.Izvezi_U_TAP_Dokument_OpcijaClick);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(305, 6);
            this.toolStripSeparator4.Visible = false;
            // 
            // Kreiraj_WAV_Opcija
            // 
            this.Kreiraj_WAV_Opcija.Name = "Kreiraj_WAV_Opcija";
            this.Kreiraj_WAV_Opcija.Size = new System.Drawing.Size(308, 26);
            this.Kreiraj_WAV_Opcija.Text = "Kreiraj WAV";
            this.Kreiraj_WAV_Opcija.Visible = false;
            this.Kreiraj_WAV_Opcija.Click += new System.EventHandler(this.CREATE_WAV_ARCHIVE_Click);
            // 
            // toolStripSeparator13
            // 
            this.toolStripSeparator13.Name = "toolStripSeparator13";
            this.toolStripSeparator13.Size = new System.Drawing.Size(305, 6);
            this.toolStripSeparator13.Visible = false;
            // 
            // Učitaj_Osnovni_Dokument_Opcija
            // 
            this.Učitaj_Osnovni_Dokument_Opcija.Name = "Učitaj_Osnovni_Dokument_Opcija";
            this.Učitaj_Osnovni_Dokument_Opcija.Size = new System.Drawing.Size(308, 26);
            this.Učitaj_Osnovni_Dokument_Opcija.Text = "Učitaj osnovni dokument";
            this.Učitaj_Osnovni_Dokument_Opcija.Click += new System.EventHandler(this.Učitaj_Osnovni_Dokument_OpcijaClick);
            // 
            // Snimi_Osnovni_Dokument_Opcija
            // 
            this.Snimi_Osnovni_Dokument_Opcija.Name = "Snimi_Osnovni_Dokument_Opcija";
            this.Snimi_Osnovni_Dokument_Opcija.Size = new System.Drawing.Size(308, 26);
            this.Snimi_Osnovni_Dokument_Opcija.Text = "Snimi osnovni dokument";
            this.Snimi_Osnovni_Dokument_Opcija.Click += new System.EventHandler(this.Snimi_Osnovni_Dokument_OpcijaClick);
            // 
            // Snimi_Finalni_Dokument_Opcija
            // 
            this.Snimi_Finalni_Dokument_Opcija.Name = "Snimi_Finalni_Dokument_Opcija";
            this.Snimi_Finalni_Dokument_Opcija.Size = new System.Drawing.Size(308, 26);
            this.Snimi_Finalni_Dokument_Opcija.Text = "Snimi finalni dokument";
            this.Snimi_Finalni_Dokument_Opcija.Visible = false;
            this.Snimi_Finalni_Dokument_Opcija.Click += new System.EventHandler(this.Snimi_Numerisani_Dokument_OpcijaClick);
            // 
            // Učitaj_Dokument_Dijalog
            // 
            this.Učitaj_Dokument_Dijalog.DefaultExt = "txt";
            this.Učitaj_Dokument_Dijalog.FileName = "Novi dokument";
            this.Učitaj_Dokument_Dijalog.Filter = "Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            this.Učitaj_Dokument_Dijalog.InitialDirectory = "My documents";
            this.Učitaj_Dokument_Dijalog.RestoreDirectory = true;
            this.Učitaj_Dokument_Dijalog.SupportMultiDottedExtensions = true;
            // 
            // SNIMI_DOKUMENT_DIJALOG
            // 
            this.SNIMI_DOKUMENT_DIJALOG.DefaultExt = "txt";
            this.SNIMI_DOKUMENT_DIJALOG.FileName = "Novi dokument";
            this.SNIMI_DOKUMENT_DIJALOG.Filter = "Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            this.SNIMI_DOKUMENT_DIJALOG.InitialDirectory = "My documents";
            this.SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;
            this.SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
            // 
            // SAVE_TAP_DIALOG
            // 
            this.SAVE_TAP_DIALOG.DefaultExt = "tap";
            this.SAVE_TAP_DIALOG.FileName = "Select  document";
            this.SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            this.SAVE_TAP_DIALOG.InitialDirectory = "My documents";
            this.SAVE_TAP_DIALOG.RestoreDirectory = true;
            this.SAVE_TAP_DIALOG.SupportMultiDottedExtensions = true;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(6, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(186, 26);
            this.label6.TabIndex = 1;
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label7.Location = new System.Drawing.Point(6, 67);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(186, 26);
            this.label7.TabIndex = 3;
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown1.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDown1.Location = new System.Drawing.Point(198, 35);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(77, 29);
            this.numericUpDown1.TabIndex = 0;
            this.numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDown1.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown2.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDown2.Location = new System.Drawing.Point(198, 67);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.numericUpDown2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(77, 29);
            this.numericUpDown2.TabIndex = 2;
            this.numericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDown2.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label8.Location = new System.Drawing.Point(6, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(232, 26);
            this.label8.TabIndex = 1;
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numericUpDown3
            // 
            this.numericUpDown3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numericUpDown3.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericUpDown3.Location = new System.Drawing.Point(244, 35);
            this.numericUpDown3.Maximum = new decimal(new int[] {
            72,
            0,
            0,
            0});
            this.numericUpDown3.Name = "numericUpDown3";
            this.numericUpDown3.Size = new System.Drawing.Size(77, 29);
            this.numericUpDown3.TabIndex = 0;
            this.numericUpDown3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDown3.Value = new decimal(new int[] {
            72,
            0,
            0,
            0});
            // 
            // IMAGE_EXPORT_MENU
            // 
            this.IMAGE_EXPORT_MENU.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_EXPORT_MENU.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.IMAGE_SAVE_EXPORT_DOCUMENT,
            this.IMAGE_SAVE_TAP_DOCUMENT,
            this.toolStripSeparator14,
            this.toolStripMenuItem2});
            this.IMAGE_EXPORT_MENU.Name = "EXPORT_MENI";
            this.IMAGE_EXPORT_MENU.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.IMAGE_EXPORT_MENU.Size = new System.Drawing.Size(389, 88);
            // 
            // IMAGE_SAVE_EXPORT_DOCUMENT
            // 
            this.IMAGE_SAVE_EXPORT_DOCUMENT.Name = "IMAGE_SAVE_EXPORT_DOCUMENT";
            this.IMAGE_SAVE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.IMAGE_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            this.IMAGE_SAVE_EXPORT_DOCUMENT.Click += new System.EventHandler(this.IMAGE_SAVE_EXPORT_DOCUMENTClick);
            // 
            // IMAGE_SAVE_TAP_DOCUMENT
            // 
            this.IMAGE_SAVE_TAP_DOCUMENT.Name = "IMAGE_SAVE_TAP_DOCUMENT";
            this.IMAGE_SAVE_TAP_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.IMAGE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            this.IMAGE_SAVE_TAP_DOCUMENT.Click += new System.EventHandler(this.IMAGE_SAVE_TAP_DOCUMENTClick);
            // 
            // toolStripSeparator14
            // 
            this.toolStripSeparator14.Name = "toolStripSeparator14";
            this.toolStripSeparator14.Size = new System.Drawing.Size(385, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(388, 26);
            this.toolStripMenuItem2.Text = "Create WAV";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.CREATE_WAV_ARCHIVE_Click);
            // 
            // IMAGE_LOAD_DIALOG
            // 
            this.IMAGE_LOAD_DIALOG.DefaultExt = "bmp";
            this.IMAGE_LOAD_DIALOG.FileName = "Select image";
            this.IMAGE_LOAD_DIALOG.Filter = "Monochrome bitmap images|*.bmp|All files|*.*";
            this.IMAGE_LOAD_DIALOG.InitialDirectory = "ORAO IMAGES";
            this.IMAGE_LOAD_DIALOG.SupportMultiDottedExtensions = true;
            this.IMAGE_LOAD_DIALOG.Title = "Select monochrome image";
            // 
            // tabPage6
            // 
            this.tabPage6.BackColor = System.Drawing.Color.White;
            this.tabPage6.Controls.Add(this.IMAGE_GROUPBOX);
            this.tabPage6.Controls.Add(this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX);
            this.tabPage6.Controls.Add(this.IMAGE_EXPORT_DOCUMENT_GROUPBOX);
            this.tabPage6.Controls.Add(this.IMAGE_EXPORT_GROUP_BOX);
            this.tabPage6.Location = new System.Drawing.Point(4, 4);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(1006, 703);
            this.tabPage6.TabIndex = 2;
            this.tabPage6.Text = "IMAGE IMPORTER";
            // 
            // IMAGE_GROUPBOX
            // 
            this.IMAGE_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.IMAGE_GROUPBOX.Controls.Add(this.IMAGE_BIT_NUMBERING_GROUPBOX);
            this.IMAGE_GROUPBOX.Controls.Add(this.IMAGE_BACKGROUND_GROUPBOX);
            this.IMAGE_GROUPBOX.Controls.Add(this.COMPRESSION_METHOD_GROUPBOX);
            this.IMAGE_GROUPBOX.Controls.Add(this.CONVERSION_METHOD_GROUPBOX);
            this.IMAGE_GROUPBOX.Controls.Add(this.IMAGE_PICTUREBOX);
            this.IMAGE_GROUPBOX.Controls.Add(this.LOAD_IMAGE_BUTTON);
            this.IMAGE_GROUPBOX.Location = new System.Drawing.Point(478, 6);
            this.IMAGE_GROUPBOX.MinimumSize = new System.Drawing.Size(313, 691);
            this.IMAGE_GROUPBOX.Name = "IMAGE_GROUPBOX";
            this.IMAGE_GROUPBOX.Size = new System.Drawing.Size(315, 691);
            this.IMAGE_GROUPBOX.TabIndex = 11;
            this.IMAGE_GROUPBOX.TabStop = false;
            this.IMAGE_GROUPBOX.Text = "IMAGE";
            // 
            // IMAGE_BIT_NUMBERING_GROUPBOX
            // 
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Controls.Add(this.IMAGE_LSB_0);
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Controls.Add(this.IMAGE_MSB_0);
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Location = new System.Drawing.Point(31, 416);
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Name = "IMAGE_BIT_NUMBERING_GROUPBOX";
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Size = new System.Drawing.Size(255, 81);
            this.IMAGE_BIT_NUMBERING_GROUPBOX.TabIndex = 8;
            this.IMAGE_BIT_NUMBERING_GROUPBOX.TabStop = false;
            this.IMAGE_BIT_NUMBERING_GROUPBOX.Text = "Bit numbering";
            // 
            // IMAGE_LSB_0
            // 
            this.IMAGE_LSB_0.Location = new System.Drawing.Point(19, 48);
            this.IMAGE_LSB_0.Name = "IMAGE_LSB_0";
            this.IMAGE_LSB_0.Size = new System.Drawing.Size(214, 24);
            this.IMAGE_LSB_0.TabIndex = 1;
            this.IMAGE_LSB_0.Text = "LSBo - sprite";
            this.IMAGE_LSB_0.UseVisualStyleBackColor = true;
            // 
            // IMAGE_MSB_0
            // 
            this.IMAGE_MSB_0.Checked = true;
            this.IMAGE_MSB_0.Location = new System.Drawing.Point(19, 22);
            this.IMAGE_MSB_0.Name = "IMAGE_MSB_0";
            this.IMAGE_MSB_0.Size = new System.Drawing.Size(230, 24);
            this.IMAGE_MSB_0.TabIndex = 0;
            this.IMAGE_MSB_0.TabStop = true;
            this.IMAGE_MSB_0.Text = "MSBo - raster,font";
            this.IMAGE_MSB_0.UseVisualStyleBackColor = true;
            this.IMAGE_MSB_0.CheckedChanged += new System.EventHandler(this.IMAGE_MSB_0CheckedChanged);
            // 
            // IMAGE_BACKGROUND_GROUPBOX
            // 
            this.IMAGE_BACKGROUND_GROUPBOX.Controls.Add(this.IMAGE_BACKGORUND_WHITE_BUTTON);
            this.IMAGE_BACKGROUND_GROUPBOX.Controls.Add(this.IMAGE_BACKGROUND_BLACK_BUTTON);
            this.IMAGE_BACKGROUND_GROUPBOX.Enabled = false;
            this.IMAGE_BACKGROUND_GROUPBOX.Location = new System.Drawing.Point(31, 608);
            this.IMAGE_BACKGROUND_GROUPBOX.Name = "IMAGE_BACKGROUND_GROUPBOX";
            this.IMAGE_BACKGROUND_GROUPBOX.Size = new System.Drawing.Size(254, 75);
            this.IMAGE_BACKGROUND_GROUPBOX.TabIndex = 2;
            this.IMAGE_BACKGROUND_GROUPBOX.TabStop = false;
            this.IMAGE_BACKGROUND_GROUPBOX.Text = "Image background";
            // 
            // IMAGE_BACKGORUND_WHITE_BUTTON
            // 
            this.IMAGE_BACKGORUND_WHITE_BUTTON.Checked = true;
            this.IMAGE_BACKGORUND_WHITE_BUTTON.Location = new System.Drawing.Point(27, 45);
            this.IMAGE_BACKGORUND_WHITE_BUTTON.Name = "IMAGE_BACKGORUND_WHITE_BUTTON";
            this.IMAGE_BACKGORUND_WHITE_BUTTON.Size = new System.Drawing.Size(189, 24);
            this.IMAGE_BACKGORUND_WHITE_BUTTON.TabIndex = 1;
            this.IMAGE_BACKGORUND_WHITE_BUTTON.TabStop = true;
            this.IMAGE_BACKGORUND_WHITE_BUTTON.Text = "white";
            this.IMAGE_BACKGORUND_WHITE_BUTTON.UseVisualStyleBackColor = true;
            // 
            // IMAGE_BACKGROUND_BLACK_BUTTON
            // 
            this.IMAGE_BACKGROUND_BLACK_BUTTON.Location = new System.Drawing.Point(27, 20);
            this.IMAGE_BACKGROUND_BLACK_BUTTON.Name = "IMAGE_BACKGROUND_BLACK_BUTTON";
            this.IMAGE_BACKGROUND_BLACK_BUTTON.Size = new System.Drawing.Size(189, 24);
            this.IMAGE_BACKGROUND_BLACK_BUTTON.TabIndex = 0;
            this.IMAGE_BACKGROUND_BLACK_BUTTON.Text = "black";
            this.IMAGE_BACKGROUND_BLACK_BUTTON.UseVisualStyleBackColor = true;
            this.IMAGE_BACKGROUND_BLACK_BUTTON.CheckedChanged += new System.EventHandler(this.IMAGE_BACKGROUND_BLACK_BUTTONCheckedChanged);
            // 
            // COMPRESSION_METHOD_GROUPBOX
            // 
            this.COMPRESSION_METHOD_GROUPBOX.Controls.Add(this.ASSEMBLER_COMPRESION_METHOD);
            this.COMPRESSION_METHOD_GROUPBOX.Controls.Add(this.IMAGE_COMPRESSION);
            this.COMPRESSION_METHOD_GROUPBOX.Controls.Add(this.BASIC_COMPRESSION_METHOD);
            this.COMPRESSION_METHOD_GROUPBOX.Location = new System.Drawing.Point(30, 503);
            this.COMPRESSION_METHOD_GROUPBOX.Name = "COMPRESSION_METHOD_GROUPBOX";
            this.COMPRESSION_METHOD_GROUPBOX.Size = new System.Drawing.Size(255, 92);
            this.COMPRESSION_METHOD_GROUPBOX.TabIndex = 2;
            this.COMPRESSION_METHOD_GROUPBOX.TabStop = false;
            this.COMPRESSION_METHOD_GROUPBOX.Text = "Compression method";
            // 
            // ASSEMBLER_COMPRESION_METHOD
            // 
            this.ASSEMBLER_COMPRESION_METHOD.Location = new System.Drawing.Point(25, 43);
            this.ASSEMBLER_COMPRESION_METHOD.Name = "ASSEMBLER_COMPRESION_METHOD";
            this.ASSEMBLER_COMPRESION_METHOD.Size = new System.Drawing.Size(189, 24);
            this.ASSEMBLER_COMPRESION_METHOD.TabIndex = 3;
            this.ASSEMBLER_COMPRESION_METHOD.Text = "assembler";
            this.ASSEMBLER_COMPRESION_METHOD.UseVisualStyleBackColor = true;
            // 
            // IMAGE_COMPRESSION
            // 
            this.IMAGE_COMPRESSION.Location = new System.Drawing.Point(25, 66);
            this.IMAGE_COMPRESSION.Name = "IMAGE_COMPRESSION";
            this.IMAGE_COMPRESSION.Size = new System.Drawing.Size(198, 24);
            this.IMAGE_COMPRESSION.TabIndex = 1;
            this.IMAGE_COMPRESSION.Text = "use compression";
            this.IMAGE_COMPRESSION.UseVisualStyleBackColor = true;
            this.IMAGE_COMPRESSION.CheckedChanged += new System.EventHandler(this.IMAGE_COMPRESSIONCheckedChanged);
            // 
            // BASIC_COMPRESSION_METHOD
            // 
            this.BASIC_COMPRESSION_METHOD.Checked = true;
            this.BASIC_COMPRESSION_METHOD.Location = new System.Drawing.Point(25, 20);
            this.BASIC_COMPRESSION_METHOD.Name = "BASIC_COMPRESSION_METHOD";
            this.BASIC_COMPRESSION_METHOD.Size = new System.Drawing.Size(189, 24);
            this.BASIC_COMPRESSION_METHOD.TabIndex = 2;
            this.BASIC_COMPRESSION_METHOD.TabStop = true;
            this.BASIC_COMPRESSION_METHOD.Text = "basic";
            this.BASIC_COMPRESSION_METHOD.UseVisualStyleBackColor = true;
            this.BASIC_COMPRESSION_METHOD.CheckedChanged += new System.EventHandler(this.BASIC_COMPRESSION_METHODCheckedChanged);
            // 
            // CONVERSION_METHOD_GROUPBOX
            // 
            this.CONVERSION_METHOD_GROUPBOX.Controls.Add(this.IMAGE_CONVERSION_METHOD_LINE_ARRAY);
            this.CONVERSION_METHOD_GROUPBOX.Controls.Add(this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY);
            this.CONVERSION_METHOD_GROUPBOX.Location = new System.Drawing.Point(31, 329);
            this.CONVERSION_METHOD_GROUPBOX.Name = "CONVERSION_METHOD_GROUPBOX";
            this.CONVERSION_METHOD_GROUPBOX.Size = new System.Drawing.Size(255, 74);
            this.CONVERSION_METHOD_GROUPBOX.TabIndex = 7;
            this.CONVERSION_METHOD_GROUPBOX.TabStop = false;
            this.CONVERSION_METHOD_GROUPBOX.Text = "Conversion method";
            // 
            // IMAGE_CONVERSION_METHOD_LINE_ARRAY
            // 
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.Location = new System.Drawing.Point(19, 45);
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.Name = "IMAGE_CONVERSION_METHOD_LINE_ARRAY";
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.Size = new System.Drawing.Size(189, 24);
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.TabIndex = 1;
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.Text = "line array";
            this.IMAGE_CONVERSION_METHOD_LINE_ARRAY.UseVisualStyleBackColor = true;
            // 
            // IMAGE_CONVERSION_METHOD_BYTE_ARRAY
            // 
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked = true;
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Location = new System.Drawing.Point(19, 19);
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Name = "IMAGE_CONVERSION_METHOD_BYTE_ARRAY";
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Size = new System.Drawing.Size(189, 24);
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.TabIndex = 0;
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.TabStop = true;
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Text = "byte array";
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.UseVisualStyleBackColor = true;
            this.IMAGE_CONVERSION_METHOD_BYTE_ARRAY.CheckedChanged += new System.EventHandler(this.IMAGE_CONVERSION_METHOD_BYTE_ARRAYCheckedChanged);
            // 
            // IMAGE_PICTUREBOX
            // 
            this.IMAGE_PICTUREBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.IMAGE_PICTUREBOX.BackColor = System.Drawing.Color.White;
            this.IMAGE_PICTUREBOX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IMAGE_PICTUREBOX.Image = ((System.Drawing.Image)(resources.GetObject("IMAGE_PICTUREBOX.Image")));
            this.IMAGE_PICTUREBOX.Location = new System.Drawing.Point(29, 28);
            this.IMAGE_PICTUREBOX.MaximumSize = new System.Drawing.Size(255, 255);
            this.IMAGE_PICTUREBOX.MinimumSize = new System.Drawing.Size(255, 255);
            this.IMAGE_PICTUREBOX.Name = "IMAGE_PICTUREBOX";
            this.IMAGE_PICTUREBOX.Size = new System.Drawing.Size(255, 255);
            this.IMAGE_PICTUREBOX.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.IMAGE_PICTUREBOX.TabIndex = 0;
            this.IMAGE_PICTUREBOX.TabStop = false;
            // 
            // LOAD_IMAGE_BUTTON
            // 
            this.LOAD_IMAGE_BUTTON.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.LOAD_IMAGE_BUTTON.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.LOAD_IMAGE_BUTTON.Location = new System.Drawing.Point(30, 289);
            this.LOAD_IMAGE_BUTTON.Name = "LOAD_IMAGE_BUTTON";
            this.LOAD_IMAGE_BUTTON.Size = new System.Drawing.Size(255, 27);
            this.LOAD_IMAGE_BUTTON.TabIndex = 1;
            this.LOAD_IMAGE_BUTTON.Text = "LOAD IMAGE";
            this.LOAD_IMAGE_BUTTON.UseVisualStyleBackColor = true;
            this.LOAD_IMAGE_BUTTON.Click += new System.EventHandler(this.LOAD_IMAGE_BUTTONClick);
            // 
            // IMAGE_DOCUMENT_OPTIONS_GROUPBOX
            // 
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label12);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label11);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IMAGE_SET_LINE_NUMBERS);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label9);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IMAGE_STEP);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IMAGE_FIRST_LINE_NUMBER);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label10);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Location = new System.Drawing.Point(797, 193);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.MinimumSize = new System.Drawing.Size(201, 503);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Name = "IMAGE_DOCUMENT_OPTIONS_GROUPBOX";
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Size = new System.Drawing.Size(201, 503);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 10;
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // label12
            // 
            this.label12.Enabled = false;
            this.label12.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label12.Location = new System.Drawing.Point(6, 366);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(194, 85);
            this.label12.TabIndex = 17;
            this.label12.Text = "ASSEMBLER first line decimal ADDRESS value";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new System.Drawing.Point(65, 331);
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS";
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new System.Drawing.Size(90, 26);
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IMAGE_HEXDUMP_HEXADECIMAL_ADDRESSKeyPress);
            // 
            // IMAGE_ASSEMBLER_DECIMAL_ADDRESS
            // 
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Location = new System.Drawing.Point(65, 454);
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Name = "IMAGE_ASSEMBLER_DECIMAL_ADDRESS";
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Size = new System.Drawing.Size(108, 26);
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] {
            24576,
            0,
            0,
            0});
            this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += new System.EventHandler(this.IMAGE_HEXDUMP_DECIMAL_ADDRESSValueChanged);
            // 
            // label11
            // 
            this.label11.Enabled = false;
            this.label11.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label11.Location = new System.Drawing.Point(6, 246);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(194, 85);
            this.label11.TabIndex = 15;
            this.label11.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IMAGE_SET_LINE_NUMBERS
            // 
            this.IMAGE_SET_LINE_NUMBERS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_SET_LINE_NUMBERS.Location = new System.Drawing.Point(16, 28);
            this.IMAGE_SET_LINE_NUMBERS.Name = "IMAGE_SET_LINE_NUMBERS";
            this.IMAGE_SET_LINE_NUMBERS.Size = new System.Drawing.Size(167, 44);
            this.IMAGE_SET_LINE_NUMBERS.TabIndex = 13;
            this.IMAGE_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            this.IMAGE_SET_LINE_NUMBERS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.IMAGE_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            this.IMAGE_SET_LINE_NUMBERS.CheckedChanged += new System.EventHandler(this.IMAGE_SET_LINE_NUMBERSCheckedChanged);
            // 
            // label9
            // 
            this.label9.Enabled = false;
            this.label9.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(62, 167);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 22);
            this.label9.TabIndex = 6;
            this.label9.Text = "Step";
            // 
            // IMAGE_STEP
            // 
            this.IMAGE_STEP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IMAGE_STEP.Enabled = false;
            this.IMAGE_STEP.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_STEP.Location = new System.Drawing.Point(96, 192);
            this.IMAGE_STEP.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.IMAGE_STEP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.IMAGE_STEP.Name = "IMAGE_STEP";
            this.IMAGE_STEP.Size = new System.Drawing.Size(77, 26);
            this.IMAGE_STEP.TabIndex = 4;
            this.IMAGE_STEP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.IMAGE_STEP.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.IMAGE_STEP.ValueChanged += new System.EventHandler(this.IMAGE_STEPValueChanged);
            // 
            // IMAGE_FIRST_LINE_NUMBER
            // 
            this.IMAGE_FIRST_LINE_NUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IMAGE_FIRST_LINE_NUMBER.Enabled = false;
            this.IMAGE_FIRST_LINE_NUMBER.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_FIRST_LINE_NUMBER.Location = new System.Drawing.Point(96, 122);
            this.IMAGE_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.IMAGE_FIRST_LINE_NUMBER.Name = "IMAGE_FIRST_LINE_NUMBER";
            this.IMAGE_FIRST_LINE_NUMBER.Size = new System.Drawing.Size(77, 26);
            this.IMAGE_FIRST_LINE_NUMBER.TabIndex = 3;
            this.IMAGE_FIRST_LINE_NUMBER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.IMAGE_FIRST_LINE_NUMBER.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.IMAGE_FIRST_LINE_NUMBER.ValueChanged += new System.EventHandler(this.IMAGE_FIRST_LINE_NUMBERValueChanged);
            // 
            // label10
            // 
            this.label10.Enabled = false;
            this.label10.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label10.Location = new System.Drawing.Point(62, 75);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(121, 44);
            this.label10.TabIndex = 5;
            this.label10.Text = "First line number";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IMAGE_EXPORT_DOCUMENT_GROUPBOX
            // 
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.IMAGE_ASSEMBLER_BUTTON);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.IMAGE_HEXDUMP_BUTTON);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.IMAGE_BASIC_BUTTON);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.IMAGE_UPDATE_BUTTON);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Location = new System.Drawing.Point(797, 6);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new System.Drawing.Size(201, 180);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Name = "IMAGE_EXPORT_DOCUMENT_GROUPBOX";
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Size = new System.Drawing.Size(201, 180);
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 9;
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // IMAGE_ASSEMBLER_BUTTON
            // 
            this.IMAGE_ASSEMBLER_BUTTON.Location = new System.Drawing.Point(16, 54);
            this.IMAGE_ASSEMBLER_BUTTON.Name = "IMAGE_ASSEMBLER_BUTTON";
            this.IMAGE_ASSEMBLER_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.IMAGE_ASSEMBLER_BUTTON.TabIndex = 1;
            this.IMAGE_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            this.IMAGE_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            this.IMAGE_ASSEMBLER_BUTTON.CheckedChanged += new System.EventHandler(this.IMAGE_ASSEMBLER_BUTTONCheckedChanged);
            // 
            // IMAGE_HEXDUMP_BUTTON
            // 
            this.IMAGE_HEXDUMP_BUTTON.Location = new System.Drawing.Point(16, 80);
            this.IMAGE_HEXDUMP_BUTTON.Name = "IMAGE_HEXDUMP_BUTTON";
            this.IMAGE_HEXDUMP_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.IMAGE_HEXDUMP_BUTTON.TabIndex = 0;
            this.IMAGE_HEXDUMP_BUTTON.Text = "HEX DUMP";
            this.IMAGE_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            this.IMAGE_HEXDUMP_BUTTON.CheckedChanged += new System.EventHandler(this.IMAGE_HEXDUMP_BUTTONCheckedChanged);
            // 
            // IMAGE_BASIC_BUTTON
            // 
            this.IMAGE_BASIC_BUTTON.Checked = true;
            this.IMAGE_BASIC_BUTTON.Location = new System.Drawing.Point(16, 28);
            this.IMAGE_BASIC_BUTTON.Name = "IMAGE_BASIC_BUTTON";
            this.IMAGE_BASIC_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.IMAGE_BASIC_BUTTON.TabIndex = 0;
            this.IMAGE_BASIC_BUTTON.TabStop = true;
            this.IMAGE_BASIC_BUTTON.Text = "BASIC";
            this.IMAGE_BASIC_BUTTON.UseVisualStyleBackColor = true;
            this.IMAGE_BASIC_BUTTON.CheckedChanged += new System.EventHandler(this.IMAGE_BASIC_BUTTONCheckedChanged);
            // 
            // IMAGE_UPDATE_BUTTON
            // 
            this.IMAGE_UPDATE_BUTTON.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IMAGE_UPDATE_BUTTON.Location = new System.Drawing.Point(16, 119);
            this.IMAGE_UPDATE_BUTTON.Name = "IMAGE_UPDATE_BUTTON";
            this.IMAGE_UPDATE_BUTTON.Size = new System.Drawing.Size(177, 50);
            this.IMAGE_UPDATE_BUTTON.TabIndex = 0;
            this.IMAGE_UPDATE_BUTTON.TabStop = false;
            this.IMAGE_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            this.IMAGE_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            this.IMAGE_UPDATE_BUTTON.Click += new System.EventHandler(this.IMAGE_UPDATE_BUTTONClick);
            // 
            // IMAGE_EXPORT_GROUP_BOX
            // 
            this.IMAGE_EXPORT_GROUP_BOX.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.IMAGE_EXPORT_GROUP_BOX.Controls.Add(this.IMAGE_EXPORT_DOCUMENT);
            this.IMAGE_EXPORT_GROUP_BOX.Location = new System.Drawing.Point(8, 6);
            this.IMAGE_EXPORT_GROUP_BOX.MinimumSize = new System.Drawing.Size(464, 691);
            this.IMAGE_EXPORT_GROUP_BOX.Name = "IMAGE_EXPORT_GROUP_BOX";
            this.IMAGE_EXPORT_GROUP_BOX.Size = new System.Drawing.Size(464, 691);
            this.IMAGE_EXPORT_GROUP_BOX.TabIndex = 5;
            this.IMAGE_EXPORT_GROUP_BOX.TabStop = false;
            this.IMAGE_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // IMAGE_EXPORT_DOCUMENT
            // 
            this.IMAGE_EXPORT_DOCUMENT.AcceptsReturn = true;
            this.IMAGE_EXPORT_DOCUMENT.AcceptsTab = true;
            this.IMAGE_EXPORT_DOCUMENT.BackColor = System.Drawing.Color.White;
            this.IMAGE_EXPORT_DOCUMENT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.IMAGE_EXPORT_DOCUMENT.ContextMenuStrip = this.IMAGE_EXPORT_MENU;
            this.IMAGE_EXPORT_DOCUMENT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IMAGE_EXPORT_DOCUMENT.Location = new System.Drawing.Point(3, 25);
            this.IMAGE_EXPORT_DOCUMENT.MaxLength = 65536;
            this.IMAGE_EXPORT_DOCUMENT.Multiline = true;
            this.IMAGE_EXPORT_DOCUMENT.Name = "IMAGE_EXPORT_DOCUMENT";
            this.IMAGE_EXPORT_DOCUMENT.ReadOnly = true;
            this.IMAGE_EXPORT_DOCUMENT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.IMAGE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(458, 663);
            this.IMAGE_EXPORT_DOCUMENT.TabIndex = 0;
            this.IMAGE_EXPORT_DOCUMENT.TabStop = false;
            this.IMAGE_EXPORT_DOCUMENT.Text = resources.GetString("IMAGE_EXPORT_DOCUMENT.Text");
            this.IMAGE_EXPORT_DOCUMENT.WordWrap = false;
            this.IMAGE_EXPORT_DOCUMENT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.IMAGE_EXPORT_DOCUMENTKeyDown);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.BASIC_TAB);
            this.tabPage2.Location = new System.Drawing.Point(4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1006, 711);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = " BASIC ";
            // 
            // BASIC_TAB
            // 
            this.BASIC_TAB.Controls.Add(this.tabPage3);
            this.BASIC_TAB.Controls.Add(this.tabPage4);
            this.BASIC_TAB.Controls.Add(this.tabPage5);
            this.BASIC_TAB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BASIC_TAB.HotTrack = true;
            this.BASIC_TAB.Location = new System.Drawing.Point(3, 3);
            this.BASIC_TAB.Name = "BASIC_TAB";
            this.BASIC_TAB.SelectedIndex = 0;
            this.BASIC_TAB.Size = new System.Drawing.Size(1000, 705);
            this.BASIC_TAB.TabIndex = 1;
            this.BASIC_TAB.SelectedIndexChanged += new System.EventHandler(this.BASIC_TABSelectedIndexChanged);
            this.BASIC_TAB.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.BASIC_TABSelecting);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.Provera_Sintakse_Brojač_1);
            this.tabPage3.Controls.Add(this.Labela_Provera_Sintakse_1);
            this.tabPage3.Controls.Add(this.Izvorni_Program);
            this.tabPage3.Location = new System.Drawing.Point(4, 30);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(992, 671);
            this.tabPage3.TabIndex = 1;
            this.tabPage3.Text = " Pregled osnovnog dokumenta ";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // Provera_Sintakse_Brojač_1
            // 
            this.Provera_Sintakse_Brojač_1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Provera_Sintakse_Brojač_1.Location = new System.Drawing.Point(326, 329);
            this.Provera_Sintakse_Brojač_1.Name = "Provera_Sintakse_Brojač_1";
            this.Provera_Sintakse_Brojač_1.Size = new System.Drawing.Size(339, 23);
            this.Provera_Sintakse_Brojač_1.Step = 1;
            this.Provera_Sintakse_Brojač_1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.Provera_Sintakse_Brojač_1.TabIndex = 11;
            this.Provera_Sintakse_Brojač_1.Visible = false;
            // 
            // Labela_Provera_Sintakse_1
            // 
            this.Labela_Provera_Sintakse_1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Labela_Provera_Sintakse_1.BackColor = System.Drawing.Color.White;
            this.Labela_Provera_Sintakse_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Labela_Provera_Sintakse_1.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.Labela_Provera_Sintakse_1.Location = new System.Drawing.Point(312, 304);
            this.Labela_Provera_Sintakse_1.Name = "Labela_Provera_Sintakse_1";
            this.Labela_Provera_Sintakse_1.Size = new System.Drawing.Size(368, 62);
            this.Labela_Provera_Sintakse_1.TabIndex = 12;
            this.Labela_Provera_Sintakse_1.Text = "Provera Sintakse";
            this.Labela_Provera_Sintakse_1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Labela_Provera_Sintakse_1.Visible = false;
            // 
            // Izvorni_Program
            // 
            this.Izvorni_Program.AcceptsTab = true;
            this.Izvorni_Program.AllowDrop = true;
            this.Izvorni_Program.ContextMenuStrip = this.BASIC_MENI;
            this.Izvorni_Program.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Izvorni_Program.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Izvorni_Program.Location = new System.Drawing.Point(3, 3);
            this.Izvorni_Program.Multiline = true;
            this.Izvorni_Program.Name = "Izvorni_Program";
            this.Izvorni_Program.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Izvorni_Program.Size = new System.Drawing.Size(986, 665);
            this.Izvorni_Program.TabIndex = 0;
            this.Izvorni_Program.Text = "        REM  Osnovni dokument\r\n        CLS\r\n        I=0\r\n:L1:    PRINT I;\".\"\r\n   " +
    "     I=I+1\r\n        IF I<10 THEN :L1:\r\n        END";
            this.Izvorni_Program.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Osnovni_DokumentKeyDown);
            this.Izvorni_Program.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Osnovni_DokumentKeyPress);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.Numerisani_Program);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(992, 679);
            this.tabPage4.TabIndex = 2;
            this.tabPage4.Text = " Pregled finalnog dokumenta ";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // Numerisani_Program
            // 
            this.Numerisani_Program.AcceptsTab = true;
            this.Numerisani_Program.BackColor = System.Drawing.Color.White;
            this.Numerisani_Program.ContextMenuStrip = this.BASIC_MENI;
            this.Numerisani_Program.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Numerisani_Program.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Numerisani_Program.Location = new System.Drawing.Point(3, 3);
            this.Numerisani_Program.Multiline = true;
            this.Numerisani_Program.Name = "Numerisani_Program";
            this.Numerisani_Program.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Numerisani_Program.Size = new System.Drawing.Size(986, 673);
            this.Numerisani_Program.TabIndex = 1;
            this.Numerisani_Program.Text = "10 REM  Obrađeni dokument\r\n20 CLS\r\n30 I=0\r\n40 PRINT I;\".\"\r\n50 I=I+1\r\n60 IF I=10 T" +
    "HEN 40\r\n70 END";
            this.Numerisani_Program.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Numerisani_ProgramKeyDown);
            this.Numerisani_Program.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Numerisani_ProgramKeyPress);
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.Provera_Sintakse_Brojač);
            this.tabPage5.Controls.Add(this.Labela_Provera_Sintakse);
            this.tabPage5.Controls.Add(this.groupBox6);
            this.tabPage5.Controls.Add(this.groupBox4);
            this.tabPage5.Controls.Add(this.groupBox3);
            this.tabPage5.Controls.Add(this.groupBox2);
            this.tabPage5.Controls.Add(this.groupBox1);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(992, 679);
            this.tabPage5.TabIndex = 3;
            this.tabPage5.Text = " Opcije ";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // Provera_Sintakse_Brojač
            // 
            this.Provera_Sintakse_Brojač.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Provera_Sintakse_Brojač.Location = new System.Drawing.Point(326, 333);
            this.Provera_Sintakse_Brojač.Name = "Provera_Sintakse_Brojač";
            this.Provera_Sintakse_Brojač.Size = new System.Drawing.Size(339, 23);
            this.Provera_Sintakse_Brojač.Step = 1;
            this.Provera_Sintakse_Brojač.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.Provera_Sintakse_Brojač.TabIndex = 9;
            this.Provera_Sintakse_Brojač.Visible = false;
            // 
            // Labela_Provera_Sintakse
            // 
            this.Labela_Provera_Sintakse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Labela_Provera_Sintakse.BackColor = System.Drawing.Color.White;
            this.Labela_Provera_Sintakse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Labela_Provera_Sintakse.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.Labela_Provera_Sintakse.Location = new System.Drawing.Point(312, 308);
            this.Labela_Provera_Sintakse.Name = "Labela_Provera_Sintakse";
            this.Labela_Provera_Sintakse.Size = new System.Drawing.Size(368, 62);
            this.Labela_Provera_Sintakse.TabIndex = 10;
            this.Labela_Provera_Sintakse.Text = "Provera Sintakse";
            this.Labela_Provera_Sintakse.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Labela_Provera_Sintakse.Visible = false;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.Ukloni_REM_Komentare);
            this.groupBox6.Controls.Add(this.Ukloni_Space_Karaktere);
            this.groupBox6.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox6.Location = new System.Drawing.Point(302, 179);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(333, 108);
            this.groupBox6.TabIndex = 8;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Kompresija programskog koda";
            // 
            // Ukloni_REM_Komentare
            // 
            this.Ukloni_REM_Komentare.Location = new System.Drawing.Point(12, 64);
            this.Ukloni_REM_Komentare.Name = "Ukloni_REM_Komentare";
            this.Ukloni_REM_Komentare.Size = new System.Drawing.Size(303, 30);
            this.Ukloni_REM_Komentare.TabIndex = 8;
            this.Ukloni_REM_Komentare.Text = "Zameni REM komentare \':\'";
            this.Ukloni_REM_Komentare.UseVisualStyleBackColor = true;
            // 
            // Ukloni_Space_Karaktere
            // 
            this.Ukloni_Space_Karaktere.Location = new System.Drawing.Point(12, 28);
            this.Ukloni_Space_Karaktere.Name = "Ukloni_Space_Karaktere";
            this.Ukloni_Space_Karaktere.Size = new System.Drawing.Size(309, 30);
            this.Ukloni_Space_Karaktere.TabIndex = 2;
            this.Ukloni_Space_Karaktere.Text = "Ukloni \'space\' karaktere";
            this.Ukloni_Space_Karaktere.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.Proveri_Sintaksu_Finalnog_Dokumenta);
            this.groupBox4.Controls.Add(this.Proveri_Sintaksu_Osnovnog_Dokumenta);
            this.groupBox4.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox4.Location = new System.Drawing.Point(6, 179);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(290, 108);
            this.groupBox4.TabIndex = 7;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Provera BASIC sintakse";
            // 
            // Proveri_Sintaksu_Finalnog_Dokumenta
            // 
            this.Proveri_Sintaksu_Finalnog_Dokumenta.Checked = true;
            this.Proveri_Sintaksu_Finalnog_Dokumenta.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Proveri_Sintaksu_Finalnog_Dokumenta.Location = new System.Drawing.Point(38, 64);
            this.Proveri_Sintaksu_Finalnog_Dokumenta.Name = "Proveri_Sintaksu_Finalnog_Dokumenta";
            this.Proveri_Sintaksu_Finalnog_Dokumenta.Size = new System.Drawing.Size(237, 30);
            this.Proveri_Sintaksu_Finalnog_Dokumenta.TabIndex = 8;
            this.Proveri_Sintaksu_Finalnog_Dokumenta.Text = "Finalni dokument";
            this.Proveri_Sintaksu_Finalnog_Dokumenta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Proveri_Sintaksu_Finalnog_Dokumenta.UseVisualStyleBackColor = true;
            // 
            // Proveri_Sintaksu_Osnovnog_Dokumenta
            // 
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.Location = new System.Drawing.Point(38, 28);
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.Name = "Proveri_Sintaksu_Osnovnog_Dokumenta";
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.Size = new System.Drawing.Size(237, 30);
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.TabIndex = 2;
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.Text = "Osnovni dokument";
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Proveri_Sintaksu_Osnovnog_Dokumenta.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.BASIC_YUSCII_CODE_TABLE_CHECKBOX);
            this.groupBox3.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(641, 23);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(345, 108);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Kodna strana finalnog dokumenta";
            // 
            // BASIC_YUSCII_CODE_TABLE_CHECKBOX
            // 
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked = true;
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.CheckState = System.Windows.Forms.CheckState.Checked;
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.Location = new System.Drawing.Point(137, 41);
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.Name = "BASIC_YUSCII_CODE_TABLE_CHECKBOX";
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.Size = new System.Drawing.Size(202, 52);
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.TabIndex = 2;
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.Text = "YUSCII windows-1251";
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.BASIC_YUSCII_CODE_TABLE_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.Maksimalno_Karaktera);
            this.groupBox2.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(302, 23);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(333, 108);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Provera dužine linija";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(6, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(232, 26);
            this.label5.TabIndex = 1;
            this.label5.Text = "Maksimalno karaktera";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Maksimalno_Karaktera
            // 
            this.Maksimalno_Karaktera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Maksimalno_Karaktera.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Maksimalno_Karaktera.Location = new System.Drawing.Point(244, 35);
            this.Maksimalno_Karaktera.Maximum = new decimal(new int[] {
            72,
            0,
            0,
            0});
            this.Maksimalno_Karaktera.Name = "Maksimalno_Karaktera";
            this.Maksimalno_Karaktera.Size = new System.Drawing.Size(77, 29);
            this.Maksimalno_Karaktera.TabIndex = 0;
            this.Maksimalno_Karaktera.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Maksimalno_Karaktera.Value = new decimal(new int[] {
            72,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Numeriši_Linije);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.Korak);
            this.groupBox1.Controls.Add(this.Broj_Prve_Linije);
            this.groupBox1.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(6, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(290, 150);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Opcije numeracije linija";
            // 
            // Numeriši_Linije
            // 
            this.Numeriši_Linije.Checked = true;
            this.Numeriši_Linije.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Numeriši_Linije.Location = new System.Drawing.Point(32, 34);
            this.Numeriši_Linije.Name = "Numeriši_Linije";
            this.Numeriši_Linije.Size = new System.Drawing.Size(237, 30);
            this.Numeriši_Linije.TabIndex = 4;
            this.Numeriši_Linije.Text = "Numeriši linije";
            this.Numeriši_Linije.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Numeriši_Linije.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(11, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 26);
            this.label3.TabIndex = 1;
            this.label3.Text = "Broj prve linije";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(11, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(186, 26);
            this.label4.TabIndex = 3;
            this.label4.Text = "Korak";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Korak
            // 
            this.Korak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Korak.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Korak.Location = new System.Drawing.Point(203, 104);
            this.Korak.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.Korak.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.Korak.Name = "Korak";
            this.Korak.Size = new System.Drawing.Size(77, 29);
            this.Korak.TabIndex = 2;
            this.Korak.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Korak.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // Broj_Prve_Linije
            // 
            this.Broj_Prve_Linije.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Broj_Prve_Linije.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Broj_Prve_Linije.Location = new System.Drawing.Point(203, 72);
            this.Broj_Prve_Linije.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.Broj_Prve_Linije.Name = "Broj_Prve_Linije";
            this.Broj_Prve_Linije.Size = new System.Drawing.Size(77, 29);
            this.Broj_Prve_Linije.TabIndex = 0;
            this.Broj_Prve_Linije.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Broj_Prve_Linije.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX);
            this.tabPage1.Controls.Add(this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX);
            this.tabPage1.Controls.Add(this.ASSEMBLER_GROUPBOX);
            this.tabPage1.Controls.Add(this.ASSEMBLER_EXPORT_GROUP_BOX);
            this.tabPage1.Location = new System.Drawing.Point(4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1006, 703);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = " MOS_6502 ASSEMBLER ";
            // 
            // ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX
            // 
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.ASSEMBLER_SET_LINE_NUMBERS);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.IGNORE_WARNINGS);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label2);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.ASSEMBLER_STEP);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.ASSEMBLER_FIRST_LINE_NUMBER);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label1);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Location = new System.Drawing.Point(797, 192);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Name = "ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX";
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Size = new System.Drawing.Size(203, 505);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 8;
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // ASSEMBLER_SET_LINE_NUMBERS
            // 
            this.ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
            this.ASSEMBLER_SET_LINE_NUMBERS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_SET_LINE_NUMBERS.Location = new System.Drawing.Point(16, 162);
            this.ASSEMBLER_SET_LINE_NUMBERS.Name = "ASSEMBLER_SET_LINE_NUMBERS";
            this.ASSEMBLER_SET_LINE_NUMBERS.Size = new System.Drawing.Size(167, 44);
            this.ASSEMBLER_SET_LINE_NUMBERS.TabIndex = 13;
            this.ASSEMBLER_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            this.ASSEMBLER_SET_LINE_NUMBERS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ASSEMBLER_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            this.ASSEMBLER_SET_LINE_NUMBERS.CheckedChanged += new System.EventHandler(this.ASSEMBLER_SET_LINE_NUMBERSCheckedChanged);
            // 
            // ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX
            // 
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked = true;
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Location = new System.Drawing.Point(16, 62);
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Name = "ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX";
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Size = new System.Drawing.Size(167, 44);
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.TabIndex = 12;
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Text = "Use YUSCII code table";
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.UseVisualStyleBackColor = true;
            this.ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.CheckedChanged += new System.EventHandler(this.YUSCII_CODE_TABLE_CHECKBOXCheckedChanged);
            // 
            // IGNORE_WARNINGS
            // 
            this.IGNORE_WARNINGS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IGNORE_WARNINGS.Location = new System.Drawing.Point(16, 112);
            this.IGNORE_WARNINGS.Name = "IGNORE_WARNINGS";
            this.IGNORE_WARNINGS.Size = new System.Drawing.Size(167, 44);
            this.IGNORE_WARNINGS.TabIndex = 11;
            this.IGNORE_WARNINGS.Text = "   Ignore    Warnings";
            this.IGNORE_WARNINGS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.IGNORE_WARNINGS.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.Enabled = false;
            this.label2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(72, 317);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 22);
            this.label2.TabIndex = 6;
            this.label2.Text = "Step";
            // 
            // ASSEMBLER_STEP
            // 
            this.ASSEMBLER_STEP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ASSEMBLER_STEP.Enabled = false;
            this.ASSEMBLER_STEP.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_STEP.Location = new System.Drawing.Point(106, 342);
            this.ASSEMBLER_STEP.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.ASSEMBLER_STEP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ASSEMBLER_STEP.Name = "ASSEMBLER_STEP";
            this.ASSEMBLER_STEP.Size = new System.Drawing.Size(77, 26);
            this.ASSEMBLER_STEP.TabIndex = 4;
            this.ASSEMBLER_STEP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ASSEMBLER_STEP.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ASSEMBLER_STEP.ValueChanged += new System.EventHandler(this.STEPValueChanged);
            // 
            // ASSEMBLER_FIRST_LINE_NUMBER
            // 
            this.ASSEMBLER_FIRST_LINE_NUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
            this.ASSEMBLER_FIRST_LINE_NUMBER.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_FIRST_LINE_NUMBER.Location = new System.Drawing.Point(106, 272);
            this.ASSEMBLER_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.ASSEMBLER_FIRST_LINE_NUMBER.Name = "ASSEMBLER_FIRST_LINE_NUMBER";
            this.ASSEMBLER_FIRST_LINE_NUMBER.Size = new System.Drawing.Size(77, 26);
            this.ASSEMBLER_FIRST_LINE_NUMBER.TabIndex = 3;
            this.ASSEMBLER_FIRST_LINE_NUMBER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.ASSEMBLER_FIRST_LINE_NUMBER.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.ASSEMBLER_FIRST_LINE_NUMBER.ValueChanged += new System.EventHandler(this.FIRST_LINE_NUMBERValueChanged);
            // 
            // label1
            // 
            this.label1.Enabled = false;
            this.label1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(72, 225);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 44);
            this.label1.TabIndex = 5;
            this.label1.Text = "First line number";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX
            // 
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.ASSEMBLER_HEXDUMP_BUTTON);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.ASSEMBLER_BASIC_BUTTON);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.ASSEMBLER_DISASSEMBLER_BUTTON);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.ASSEMBLER_UPDATE_BUTTON);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Location = new System.Drawing.Point(797, 6);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Name = "ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX";
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Size = new System.Drawing.Size(201, 180);
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 7;
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // ASSEMBLER_HEXDUMP_BUTTON
            // 
            this.ASSEMBLER_HEXDUMP_BUTTON.Location = new System.Drawing.Point(16, 54);
            this.ASSEMBLER_HEXDUMP_BUTTON.Name = "ASSEMBLER_HEXDUMP_BUTTON";
            this.ASSEMBLER_HEXDUMP_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.ASSEMBLER_HEXDUMP_BUTTON.TabIndex = 0;
            this.ASSEMBLER_HEXDUMP_BUTTON.Text = "HEX DUMP";
            this.ASSEMBLER_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            this.ASSEMBLER_HEXDUMP_BUTTON.CheckedChanged += new System.EventHandler(this.HEXDUMP_BUTTONCheckedChanged);
            // 
            // ASSEMBLER_BASIC_BUTTON
            // 
            this.ASSEMBLER_BASIC_BUTTON.Location = new System.Drawing.Point(16, 81);
            this.ASSEMBLER_BASIC_BUTTON.Name = "ASSEMBLER_BASIC_BUTTON";
            this.ASSEMBLER_BASIC_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.ASSEMBLER_BASIC_BUTTON.TabIndex = 0;
            this.ASSEMBLER_BASIC_BUTTON.Text = "BASIC";
            this.ASSEMBLER_BASIC_BUTTON.UseVisualStyleBackColor = true;
            this.ASSEMBLER_BASIC_BUTTON.CheckedChanged += new System.EventHandler(this.BASIC_BUTTONCheckedChanged);
            // 
            // ASSEMBLER_DISASSEMBLER_BUTTON
            // 
            this.ASSEMBLER_DISASSEMBLER_BUTTON.Checked = true;
            this.ASSEMBLER_DISASSEMBLER_BUTTON.Location = new System.Drawing.Point(16, 28);
            this.ASSEMBLER_DISASSEMBLER_BUTTON.Name = "ASSEMBLER_DISASSEMBLER_BUTTON";
            this.ASSEMBLER_DISASSEMBLER_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.ASSEMBLER_DISASSEMBLER_BUTTON.TabIndex = 0;
            this.ASSEMBLER_DISASSEMBLER_BUTTON.TabStop = true;
            this.ASSEMBLER_DISASSEMBLER_BUTTON.Text = "DISASSEMBLER";
            this.ASSEMBLER_DISASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            this.ASSEMBLER_DISASSEMBLER_BUTTON.CheckedChanged += new System.EventHandler(this.DISASSEMBLER_BUTTONCheckedChanged);
            // 
            // ASSEMBLER_UPDATE_BUTTON
            // 
            this.ASSEMBLER_UPDATE_BUTTON.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ASSEMBLER_UPDATE_BUTTON.Location = new System.Drawing.Point(16, 119);
            this.ASSEMBLER_UPDATE_BUTTON.Name = "ASSEMBLER_UPDATE_BUTTON";
            this.ASSEMBLER_UPDATE_BUTTON.Size = new System.Drawing.Size(177, 50);
            this.ASSEMBLER_UPDATE_BUTTON.TabIndex = 0;
            this.ASSEMBLER_UPDATE_BUTTON.TabStop = false;
            this.ASSEMBLER_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            this.ASSEMBLER_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            this.ASSEMBLER_UPDATE_BUTTON.Click += new System.EventHandler(this.UPDATE_BUTTONClick);
            // 
            // ASSEMBLER_GROUPBOX
            // 
            this.ASSEMBLER_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ASSEMBLER_GROUPBOX.Controls.Add(this.ASSEMBLER_IMPORT_DOCUMENT);
            this.ASSEMBLER_GROUPBOX.Location = new System.Drawing.Point(387, 6);
            this.ASSEMBLER_GROUPBOX.Name = "ASSEMBLER_GROUPBOX";
            this.ASSEMBLER_GROUPBOX.Size = new System.Drawing.Size(404, 691);
            this.ASSEMBLER_GROUPBOX.TabIndex = 3;
            this.ASSEMBLER_GROUPBOX.TabStop = false;
            this.ASSEMBLER_GROUPBOX.Text = "ASSEMBLER";
            // 
            // ASSEMBLER_IMPORT_DOCUMENT
            // 
            this.ASSEMBLER_IMPORT_DOCUMENT.AcceptsReturn = true;
            this.ASSEMBLER_IMPORT_DOCUMENT.AcceptsTab = true;
            this.ASSEMBLER_IMPORT_DOCUMENT.BackColor = System.Drawing.Color.White;
            this.ASSEMBLER_IMPORT_DOCUMENT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ASSEMBLER_IMPORT_DOCUMENT.ContextMenuStrip = this.ASSEMBLER_MENI;
            this.ASSEMBLER_IMPORT_DOCUMENT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ASSEMBLER_IMPORT_DOCUMENT.Location = new System.Drawing.Point(3, 25);
            this.ASSEMBLER_IMPORT_DOCUMENT.MaxLength = 65536;
            this.ASSEMBLER_IMPORT_DOCUMENT.Multiline = true;
            this.ASSEMBLER_IMPORT_DOCUMENT.Name = "ASSEMBLER_IMPORT_DOCUMENT";
            this.ASSEMBLER_IMPORT_DOCUMENT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.ASSEMBLER_IMPORT_DOCUMENT.Size = new System.Drawing.Size(398, 663);
            this.ASSEMBLER_IMPORT_DOCUMENT.TabIndex = 3;
            this.ASSEMBLER_IMPORT_DOCUMENT.Text = resources.GetString("ASSEMBLER_IMPORT_DOCUMENT.Text");
            this.ASSEMBLER_IMPORT_DOCUMENT.WordWrap = false;
            this.ASSEMBLER_IMPORT_DOCUMENT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ASSEMBLERKeyDown);
            this.ASSEMBLER_IMPORT_DOCUMENT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ASSEMBLERKeyPress);
            // 
            // ASSEMBLER_EXPORT_GROUP_BOX
            // 
            this.ASSEMBLER_EXPORT_GROUP_BOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.ASSEMBLER_EXPORT_GROUP_BOX.Controls.Add(this.ASSEMBLER_EXPORT_DOCUMENT);
            this.ASSEMBLER_EXPORT_GROUP_BOX.Location = new System.Drawing.Point(6, 6);
            this.ASSEMBLER_EXPORT_GROUP_BOX.Name = "ASSEMBLER_EXPORT_GROUP_BOX";
            this.ASSEMBLER_EXPORT_GROUP_BOX.Size = new System.Drawing.Size(375, 691);
            this.ASSEMBLER_EXPORT_GROUP_BOX.TabIndex = 4;
            this.ASSEMBLER_EXPORT_GROUP_BOX.TabStop = false;
            this.ASSEMBLER_EXPORT_GROUP_BOX.Text = "DISASSEMBLER";
            // 
            // ASSEMBLER_EXPORT_DOCUMENT
            // 
            this.ASSEMBLER_EXPORT_DOCUMENT.AcceptsReturn = true;
            this.ASSEMBLER_EXPORT_DOCUMENT.AcceptsTab = true;
            this.ASSEMBLER_EXPORT_DOCUMENT.BackColor = System.Drawing.Color.White;
            this.ASSEMBLER_EXPORT_DOCUMENT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ASSEMBLER_EXPORT_DOCUMENT.ContextMenuStrip = this.EXPORT_MENI;
            this.ASSEMBLER_EXPORT_DOCUMENT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ASSEMBLER_EXPORT_DOCUMENT.Location = new System.Drawing.Point(3, 25);
            this.ASSEMBLER_EXPORT_DOCUMENT.MaxLength = 65536;
            this.ASSEMBLER_EXPORT_DOCUMENT.Multiline = true;
            this.ASSEMBLER_EXPORT_DOCUMENT.Name = "ASSEMBLER_EXPORT_DOCUMENT";
            this.ASSEMBLER_EXPORT_DOCUMENT.ReadOnly = true;
            this.ASSEMBLER_EXPORT_DOCUMENT.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ASSEMBLER_EXPORT_DOCUMENT.Size = new System.Drawing.Size(369, 663);
            this.ASSEMBLER_EXPORT_DOCUMENT.TabIndex = 0;
            this.ASSEMBLER_EXPORT_DOCUMENT.TabStop = false;
            this.ASSEMBLER_EXPORT_DOCUMENT.Text = resources.GetString("ASSEMBLER_EXPORT_DOCUMENT.Text");
            this.ASSEMBLER_EXPORT_DOCUMENT.WordWrap = false;
            this.ASSEMBLER_EXPORT_DOCUMENT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ASSEMBLER_EXPORT_DOCUMENTKeyDown);
            // 
            // GLAVNI_TAB
            // 
            this.GLAVNI_TAB.Alignment = System.Windows.Forms.TabAlignment.Bottom;
            this.GLAVNI_TAB.Controls.Add(this.tabPage1);
            this.GLAVNI_TAB.Controls.Add(this.tabPage2);
            this.GLAVNI_TAB.Controls.Add(this.tabPage6);
            this.GLAVNI_TAB.Controls.Add(this.tabPage7);
            this.GLAVNI_TAB.Controls.Add(this.tabPage8);
            this.GLAVNI_TAB.Controls.Add(this.tabPage9);
            this.GLAVNI_TAB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GLAVNI_TAB.Location = new System.Drawing.Point(0, 0);
            this.GLAVNI_TAB.Name = "GLAVNI_TAB";
            this.GLAVNI_TAB.SelectedIndex = 0;
            this.GLAVNI_TAB.Size = new System.Drawing.Size(1014, 737);
            this.GLAVNI_TAB.TabIndex = 0;
            this.GLAVNI_TAB.SelectedIndexChanged += new System.EventHandler(this.GLAVNI_TABSelectedIndexChanged);
            this.GLAVNI_TAB.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.GLAVNI_TABSelecting);
            // 
            // tabPage7
            // 
            this.tabPage7.BackColor = System.Drawing.Color.White;
            this.tabPage7.Controls.Add(this.SPRITE_PREVIEW_GROUP_BOX);
            this.tabPage7.Controls.Add(this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX);
            this.tabPage7.Controls.Add(this.SPRITE_EXPORT_DOCUMENT_GROUPBOX);
            this.tabPage7.Controls.Add(this.SPRITE_GROUP_BOX);
            this.tabPage7.Controls.Add(this.SPRITE_EXPORT_GROUP_BOX);
            this.tabPage7.Location = new System.Drawing.Point(4, 4);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(1006, 703);
            this.tabPage7.TabIndex = 3;
            this.tabPage7.Text = "SPRITE DESIGNER";
            // 
            // SPRITE_PREVIEW_GROUP_BOX
            // 
            this.SPRITE_PREVIEW_GROUP_BOX.BackColor = System.Drawing.Color.White;
            this.SPRITE_PREVIEW_GROUP_BOX.Controls.Add(this.SPRITE_PREVIEW_IMAGE);
            this.SPRITE_PREVIEW_GROUP_BOX.Location = new System.Drawing.Point(212, 533);
            this.SPRITE_PREVIEW_GROUP_BOX.Name = "SPRITE_PREVIEW_GROUP_BOX";
            this.SPRITE_PREVIEW_GROUP_BOX.Size = new System.Drawing.Size(153, 164);
            this.SPRITE_PREVIEW_GROUP_BOX.TabIndex = 12;
            this.SPRITE_PREVIEW_GROUP_BOX.TabStop = false;
            this.SPRITE_PREVIEW_GROUP_BOX.Text = "SPRITE PREVIEW";
            // 
            // SPRITE_PREVIEW_IMAGE
            // 
            this.SPRITE_PREVIEW_IMAGE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SPRITE_PREVIEW_IMAGE.Location = new System.Drawing.Point(60, 66);
            this.SPRITE_PREVIEW_IMAGE.MaximumSize = new System.Drawing.Size(32, 32);
            this.SPRITE_PREVIEW_IMAGE.MinimumSize = new System.Drawing.Size(32, 32);
            this.SPRITE_PREVIEW_IMAGE.Name = "SPRITE_PREVIEW_IMAGE";
            this.SPRITE_PREVIEW_IMAGE.Size = new System.Drawing.Size(32, 32);
            this.SPRITE_PREVIEW_IMAGE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.SPRITE_PREVIEW_IMAGE.TabIndex = 0;
            this.SPRITE_PREVIEW_IMAGE.TabStop = false;
            // 
            // SPRITE_DOCUMENT_OPTIONS_GROUPBOX
            // 
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label13);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label14);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.SPRITE_SET_LINE_NUMBERS);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label15);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.SPRITE_STEP);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.SPRITE_FIRST_LINE_NUMBER);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label16);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Location = new System.Drawing.Point(371, 533);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.MinimumSize = new System.Drawing.Size(631, 164);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Name = "SPRITE_DOCUMENT_OPTIONS_GROUPBOX";
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Size = new System.Drawing.Size(631, 164);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 11;
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new System.Drawing.Point(517, 37);
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS";
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new System.Drawing.Size(90, 26);
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress);
            // 
            // label13
            // 
            this.label13.Enabled = false;
            this.label13.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label13.Location = new System.Drawing.Point(252, 106);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(259, 54);
            this.label13.TabIndex = 17;
            this.label13.Text = "ASSEMBLER first line decimal ADDRESS value";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SPRITE_ASSEMBLER_DECIMAL_ADDRESS
            // 
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Location = new System.Drawing.Point(517, 118);
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Name = "SPRITE_ASSEMBLER_DECIMAL_ADDRESS";
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Size = new System.Drawing.Size(108, 26);
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] {
            24576,
            0,
            0,
            0});
            this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += new System.EventHandler(this.SPRITE_ASSEMBLER_DECIMAL_ADDRESSValueChanged);
            // 
            // label14
            // 
            this.label14.Enabled = false;
            this.label14.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label14.Location = new System.Drawing.Point(252, 21);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(259, 60);
            this.label14.TabIndex = 15;
            this.label14.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SPRITE_SET_LINE_NUMBERS
            // 
            this.SPRITE_SET_LINE_NUMBERS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_SET_LINE_NUMBERS.Location = new System.Drawing.Point(16, 28);
            this.SPRITE_SET_LINE_NUMBERS.Name = "SPRITE_SET_LINE_NUMBERS";
            this.SPRITE_SET_LINE_NUMBERS.Size = new System.Drawing.Size(167, 44);
            this.SPRITE_SET_LINE_NUMBERS.TabIndex = 13;
            this.SPRITE_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            this.SPRITE_SET_LINE_NUMBERS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.SPRITE_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            this.SPRITE_SET_LINE_NUMBERS.CheckedChanged += new System.EventHandler(this.SPRITE_SET_LINE_NUMBERSCheckedChanged);
            // 
            // label15
            // 
            this.label15.Enabled = false;
            this.label15.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label15.Location = new System.Drawing.Point(84, 132);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 22);
            this.label15.TabIndex = 6;
            this.label15.Text = "Step";
            // 
            // SPRITE_STEP
            // 
            this.SPRITE_STEP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SPRITE_STEP.Enabled = false;
            this.SPRITE_STEP.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_STEP.Location = new System.Drawing.Point(143, 128);
            this.SPRITE_STEP.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.SPRITE_STEP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.SPRITE_STEP.Name = "SPRITE_STEP";
            this.SPRITE_STEP.Size = new System.Drawing.Size(77, 26);
            this.SPRITE_STEP.TabIndex = 4;
            this.SPRITE_STEP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.SPRITE_STEP.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.SPRITE_STEP.ValueChanged += new System.EventHandler(this.SPRITE_STEPValueChanged);
            // 
            // SPRITE_FIRST_LINE_NUMBER
            // 
            this.SPRITE_FIRST_LINE_NUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.SPRITE_FIRST_LINE_NUMBER.Enabled = false;
            this.SPRITE_FIRST_LINE_NUMBER.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_FIRST_LINE_NUMBER.Location = new System.Drawing.Point(143, 86);
            this.SPRITE_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.SPRITE_FIRST_LINE_NUMBER.Name = "SPRITE_FIRST_LINE_NUMBER";
            this.SPRITE_FIRST_LINE_NUMBER.Size = new System.Drawing.Size(77, 26);
            this.SPRITE_FIRST_LINE_NUMBER.TabIndex = 3;
            this.SPRITE_FIRST_LINE_NUMBER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.SPRITE_FIRST_LINE_NUMBER.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.SPRITE_FIRST_LINE_NUMBER.ValueChanged += new System.EventHandler(this.SPRITE_FIRST_LINE_NUMBERValueChanged);
            // 
            // label16
            // 
            this.label16.Enabled = false;
            this.label16.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label16.Location = new System.Drawing.Point(17, 75);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(121, 44);
            this.label16.TabIndex = 5;
            this.label16.Text = "First line number";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SPRITE_EXPORT_DOCUMENT_GROUPBOX
            // 
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.SPRITE_ASSEMBLER_BUTTON);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.SPRITE_HEXDUMP_BUTTON);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.SPRITE_BASIC_BUTTON);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.SPRITE_UPDATE_BUTTON);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Location = new System.Drawing.Point(5, 533);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new System.Drawing.Size(201, 163);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Name = "SPRITE_EXPORT_DOCUMENT_GROUPBOX";
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Size = new System.Drawing.Size(201, 163);
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 10;
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // SPRITE_ASSEMBLER_BUTTON
            // 
            this.SPRITE_ASSEMBLER_BUTTON.Location = new System.Drawing.Point(16, 47);
            this.SPRITE_ASSEMBLER_BUTTON.Name = "SPRITE_ASSEMBLER_BUTTON";
            this.SPRITE_ASSEMBLER_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.SPRITE_ASSEMBLER_BUTTON.TabIndex = 1;
            this.SPRITE_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            this.SPRITE_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            this.SPRITE_ASSEMBLER_BUTTON.CheckedChanged += new System.EventHandler(this.SPRITE_ASSEMBLER_BUTTONCheckedChanged);
            // 
            // SPRITE_HEXDUMP_BUTTON
            // 
            this.SPRITE_HEXDUMP_BUTTON.Location = new System.Drawing.Point(16, 73);
            this.SPRITE_HEXDUMP_BUTTON.Name = "SPRITE_HEXDUMP_BUTTON";
            this.SPRITE_HEXDUMP_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.SPRITE_HEXDUMP_BUTTON.TabIndex = 0;
            this.SPRITE_HEXDUMP_BUTTON.Text = "HEX DUMP";
            this.SPRITE_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            this.SPRITE_HEXDUMP_BUTTON.CheckedChanged += new System.EventHandler(this.SPRITE_HEXDUMP_BUTTONCheckedChanged);
            // 
            // SPRITE_BASIC_BUTTON
            // 
            this.SPRITE_BASIC_BUTTON.Checked = true;
            this.SPRITE_BASIC_BUTTON.Location = new System.Drawing.Point(16, 21);
            this.SPRITE_BASIC_BUTTON.Name = "SPRITE_BASIC_BUTTON";
            this.SPRITE_BASIC_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.SPRITE_BASIC_BUTTON.TabIndex = 0;
            this.SPRITE_BASIC_BUTTON.TabStop = true;
            this.SPRITE_BASIC_BUTTON.Text = "BASIC";
            this.SPRITE_BASIC_BUTTON.UseVisualStyleBackColor = true;
            this.SPRITE_BASIC_BUTTON.CheckedChanged += new System.EventHandler(this.SPRITE_BASIC_BUTTONCheckedChanged);
            // 
            // SPRITE_UPDATE_BUTTON
            // 
            this.SPRITE_UPDATE_BUTTON.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_UPDATE_BUTTON.Location = new System.Drawing.Point(12, 104);
            this.SPRITE_UPDATE_BUTTON.Name = "SPRITE_UPDATE_BUTTON";
            this.SPRITE_UPDATE_BUTTON.Size = new System.Drawing.Size(177, 50);
            this.SPRITE_UPDATE_BUTTON.TabIndex = 0;
            this.SPRITE_UPDATE_BUTTON.TabStop = false;
            this.SPRITE_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            this.SPRITE_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            this.SPRITE_UPDATE_BUTTON.Click += new System.EventHandler(this.SPRITE_UPDATE_BUTTONClick);
            // 
            // SPRITE_GROUP_BOX
            // 
            this.SPRITE_GROUP_BOX.Controls.Add(this.SPRITE);
            this.SPRITE_GROUP_BOX.Location = new System.Drawing.Point(8, 7);
            this.SPRITE_GROUP_BOX.Name = "SPRITE_GROUP_BOX";
            this.SPRITE_GROUP_BOX.Size = new System.Drawing.Size(515, 520);
            this.SPRITE_GROUP_BOX.TabIndex = 7;
            this.SPRITE_GROUP_BOX.TabStop = false;
            this.SPRITE_GROUP_BOX.Text = "SPRITE";
            // 
            // SPRITE
            // 
            this.SPRITE.BackColor = System.Drawing.Color.White;
            this.SPRITE.ContextMenuStrip = this.SPRITE_DRAWING_OPTIONS;
            this.SPRITE.Location = new System.Drawing.Point(20, 28);
            this.SPRITE.Name = "SPRITE";
            this.SPRITE.Size = new System.Drawing.Size(481, 481);
            this.SPRITE.TabIndex = 0;
            this.SPRITE.Paint += new System.Windows.Forms.PaintEventHandler(this.SPRITEPaint);
            this.SPRITE.MouseDown += new System.Windows.Forms.MouseEventHandler(this.SPRITEMouseDown);
            this.SPRITE.MouseMove += new System.Windows.Forms.MouseEventHandler(this.SPRITEMouseMove);
            this.SPRITE.MouseUp += new System.Windows.Forms.MouseEventHandler(this.SPRITEMouseUp);
            // 
            // SPRITE_DRAWING_OPTIONS
            // 
            this.SPRITE_DRAWING_OPTIONS.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_DRAWING_OPTIONS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SPRITE_Point,
            this.SPRITE_Line,
            this.SPRITE_Rectangle,
            this.SPRITE_Filled_Rectangle,
            this.SPRITE_Fill_Area,
            this.SPRITE_Rubber,
            this.toolStripSeparator1,
            this.SPRITE_Inverse,
            this.toolStripSeparator3,
            this.SPRITE_SAVE,
            this.SPRITE_LOAD,
            this.toolStripSeparator5,
            this.SPRITE_SAVE_IMAGE,
            this.SPRITE_LOAD_IMAGE});
            this.SPRITE_DRAWING_OPTIONS.Name = "EXPORT_MENI";
            this.SPRITE_DRAWING_OPTIONS.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.SPRITE_DRAWING_OPTIONS.ShowCheckMargin = true;
            this.SPRITE_DRAWING_OPTIONS.ShowImageMargin = false;
            this.SPRITE_DRAWING_OPTIONS.Size = new System.Drawing.Size(257, 308);
            this.SPRITE_DRAWING_OPTIONS.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.SPRITE_DRAWING_OPTIONSItemClicked);
            // 
            // SPRITE_Point
            // 
            this.SPRITE_Point.Checked = true;
            this.SPRITE_Point.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SPRITE_Point.Name = "SPRITE_Point";
            this.SPRITE_Point.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Point.Text = "Point";
            // 
            // SPRITE_Line
            // 
            this.SPRITE_Line.Name = "SPRITE_Line";
            this.SPRITE_Line.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Line.Text = "Line";
            // 
            // SPRITE_Rectangle
            // 
            this.SPRITE_Rectangle.Name = "SPRITE_Rectangle";
            this.SPRITE_Rectangle.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Rectangle.Text = "Rectangle";
            // 
            // SPRITE_Filled_Rectangle
            // 
            this.SPRITE_Filled_Rectangle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.SPRITE_Filled_Rectangle.Name = "SPRITE_Filled_Rectangle";
            this.SPRITE_Filled_Rectangle.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Filled_Rectangle.Text = "Filled Rectangle";
            this.SPRITE_Filled_Rectangle.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            // 
            // SPRITE_Fill_Area
            // 
            this.SPRITE_Fill_Area.Name = "SPRITE_Fill_Area";
            this.SPRITE_Fill_Area.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Fill_Area.Text = "Fill Area";
            // 
            // SPRITE_Rubber
            // 
            this.SPRITE_Rubber.Name = "SPRITE_Rubber";
            this.SPRITE_Rubber.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Rubber.Text = "Rubber";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(253, 6);
            // 
            // SPRITE_Inverse
            // 
            this.SPRITE_Inverse.CheckOnClick = true;
            this.SPRITE_Inverse.Name = "SPRITE_Inverse";
            this.SPRITE_Inverse.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_Inverse.Text = "Inverse";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(253, 6);
            // 
            // SPRITE_SAVE
            // 
            this.SPRITE_SAVE.Name = "SPRITE_SAVE";
            this.SPRITE_SAVE.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_SAVE.Text = "Save sprite";
            this.SPRITE_SAVE.Click += new System.EventHandler(this.SPRITE_SAVEClick);
            // 
            // SPRITE_LOAD
            // 
            this.SPRITE_LOAD.Name = "SPRITE_LOAD";
            this.SPRITE_LOAD.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_LOAD.Text = "Load sprite";
            this.SPRITE_LOAD.Click += new System.EventHandler(this.SPRITE_LOADClick);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(253, 6);
            // 
            // SPRITE_SAVE_IMAGE
            // 
            this.SPRITE_SAVE_IMAGE.Name = "SPRITE_SAVE_IMAGE";
            this.SPRITE_SAVE_IMAGE.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_SAVE_IMAGE.Text = "Save image";
            this.SPRITE_SAVE_IMAGE.Click += new System.EventHandler(this.SPRITE_SAVE_IMAGEClick);
            // 
            // SPRITE_LOAD_IMAGE
            // 
            this.SPRITE_LOAD_IMAGE.Name = "SPRITE_LOAD_IMAGE";
            this.SPRITE_LOAD_IMAGE.Size = new System.Drawing.Size(256, 26);
            this.SPRITE_LOAD_IMAGE.Text = "Load image";
            this.SPRITE_LOAD_IMAGE.Click += new System.EventHandler(this.SPRITE_LOAD_IMAGEClick);
            // 
            // SPRITE_EXPORT_GROUP_BOX
            // 
            this.SPRITE_EXPORT_GROUP_BOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SPRITE_EXPORT_GROUP_BOX.Controls.Add(this.SPRITE_EXPORT_DOCUMENT);
            this.SPRITE_EXPORT_GROUP_BOX.Location = new System.Drawing.Point(529, 7);
            this.SPRITE_EXPORT_GROUP_BOX.Name = "SPRITE_EXPORT_GROUP_BOX";
            this.SPRITE_EXPORT_GROUP_BOX.Size = new System.Drawing.Size(473, 520);
            this.SPRITE_EXPORT_GROUP_BOX.TabIndex = 6;
            this.SPRITE_EXPORT_GROUP_BOX.TabStop = false;
            this.SPRITE_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // SPRITE_EXPORT_DOCUMENT
            // 
            this.SPRITE_EXPORT_DOCUMENT.AcceptsReturn = true;
            this.SPRITE_EXPORT_DOCUMENT.AcceptsTab = true;
            this.SPRITE_EXPORT_DOCUMENT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SPRITE_EXPORT_DOCUMENT.BackColor = System.Drawing.Color.White;
            this.SPRITE_EXPORT_DOCUMENT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.SPRITE_EXPORT_DOCUMENT.ContextMenuStrip = this.SPRITE_EXPORT_MENU;
            this.SPRITE_EXPORT_DOCUMENT.Location = new System.Drawing.Point(3, 26);
            this.SPRITE_EXPORT_DOCUMENT.MaxLength = 65536;
            this.SPRITE_EXPORT_DOCUMENT.Multiline = true;
            this.SPRITE_EXPORT_DOCUMENT.Name = "SPRITE_EXPORT_DOCUMENT";
            this.SPRITE_EXPORT_DOCUMENT.ReadOnly = true;
            this.SPRITE_EXPORT_DOCUMENT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.SPRITE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(467, 488);
            this.SPRITE_EXPORT_DOCUMENT.TabIndex = 0;
            this.SPRITE_EXPORT_DOCUMENT.TabStop = false;
            this.SPRITE_EXPORT_DOCUMENT.Text = resources.GetString("SPRITE_EXPORT_DOCUMENT.Text");
            this.SPRITE_EXPORT_DOCUMENT.WordWrap = false;
            this.SPRITE_EXPORT_DOCUMENT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SPRITE_EXPORT_DOCUMENTKeyDown);
            // 
            // SPRITE_EXPORT_MENU
            // 
            this.SPRITE_EXPORT_MENU.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SPRITE_EXPORT_MENU.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SPRITE_SAVE_EXPORT_DOCUMENT,
            this.SPRITE_SAVE_TAP_DOCUMENT,
            this.toolStripSeparator17,
            this.toolStripMenuItem3});
            this.SPRITE_EXPORT_MENU.Name = "EXPORT_MENI";
            this.SPRITE_EXPORT_MENU.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.SPRITE_EXPORT_MENU.Size = new System.Drawing.Size(389, 88);
            // 
            // SPRITE_SAVE_EXPORT_DOCUMENT
            // 
            this.SPRITE_SAVE_EXPORT_DOCUMENT.Name = "SPRITE_SAVE_EXPORT_DOCUMENT";
            this.SPRITE_SAVE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.SPRITE_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            this.SPRITE_SAVE_EXPORT_DOCUMENT.Click += new System.EventHandler(this.SPRITE_SAVE_EXPORT_DOCUMENTClick);
            // 
            // SPRITE_SAVE_TAP_DOCUMENT
            // 
            this.SPRITE_SAVE_TAP_DOCUMENT.Name = "SPRITE_SAVE_TAP_DOCUMENT";
            this.SPRITE_SAVE_TAP_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.SPRITE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            this.SPRITE_SAVE_TAP_DOCUMENT.Click += new System.EventHandler(this.SPRITE_SAVE_TAP_DOCUMENTClick);
            // 
            // toolStripSeparator17
            // 
            this.toolStripSeparator17.Name = "toolStripSeparator17";
            this.toolStripSeparator17.Size = new System.Drawing.Size(385, 6);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(388, 26);
            this.toolStripMenuItem3.Text = "Create WAV";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.CREATE_WAV_ARCHIVE_Click);
            // 
            // tabPage8
            // 
            this.tabPage8.BackColor = System.Drawing.Color.White;
            this.tabPage8.Controls.Add(this.FONT_GROUP_BOX);
            this.tabPage8.Controls.Add(this.FONT_DOCUMENT_OPTIONS_GROUPBOX);
            this.tabPage8.Controls.Add(this.FONT_EXPORT_DOCUMENT_GROUPBOX);
            this.tabPage8.Controls.Add(this.LETTER_GROUP_BOX);
            this.tabPage8.Controls.Add(this.FONT_EXPORT_GROUP_BOX);
            this.tabPage8.Location = new System.Drawing.Point(4, 4);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(1006, 711);
            this.tabPage8.TabIndex = 4;
            this.tabPage8.Text = "FONT DESIGNER";
            // 
            // FONT_GROUP_BOX
            // 
            this.FONT_GROUP_BOX.ContextMenuStrip = this.FONT_I_O;
            this.FONT_GROUP_BOX.Controls.Add(this.groupBox7);
            this.FONT_GROUP_BOX.Controls.Add(this.groupBox5);
            this.FONT_GROUP_BOX.Location = new System.Drawing.Point(8, 408);
            this.FONT_GROUP_BOX.Name = "FONT_GROUP_BOX";
            this.FONT_GROUP_BOX.Size = new System.Drawing.Size(648, 163);
            this.FONT_GROUP_BOX.TabIndex = 14;
            this.FONT_GROUP_BOX.TabStop = false;
            this.FONT_GROUP_BOX.Text = "FONT DESIGNER";
            // 
            // FONT_I_O
            // 
            this.FONT_I_O.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_I_O.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FONT_I_O_LOAD_LETTER,
            this.FONT_I_O_ERASE_LETTER,
            this.toolStripSeparator8,
            FONT_I_O_ERASE_ALL_LETTERS,
            this.toolStripSeparator10,
            this.FONT_I_O_SAVE,
            this.FONT_I_O_LOAD,
            this.toolStripSeparator9,
            this.FONT_I_O_SAVE_IMAGE,
            this.FONT_I_O_LOAD_IMAGE});
            this.FONT_I_O.Name = "EXPORT_MENI";
            this.FONT_I_O.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.FONT_I_O.Size = new System.Drawing.Size(268, 204);
            // 
            // FONT_I_O_LOAD_LETTER
            // 
            this.FONT_I_O_LOAD_LETTER.Name = "FONT_I_O_LOAD_LETTER";
            this.FONT_I_O_LOAD_LETTER.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_LOAD_LETTER.Text = "Load letter";
            this.FONT_I_O_LOAD_LETTER.Click += new System.EventHandler(this.FONT_I_O_LOAD_LETTERClick);
            // 
            // FONT_I_O_ERASE_LETTER
            // 
            this.FONT_I_O_ERASE_LETTER.Name = "FONT_I_O_ERASE_LETTER";
            this.FONT_I_O_ERASE_LETTER.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_ERASE_LETTER.Text = "Erase letter";
            this.FONT_I_O_ERASE_LETTER.Click += new System.EventHandler(this.FONT_I_O_ERASE_LETTERClick);
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(264, 6);
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(264, 6);
            // 
            // FONT_I_O_SAVE
            // 
            this.FONT_I_O_SAVE.Name = "FONT_I_O_SAVE";
            this.FONT_I_O_SAVE.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_SAVE.Text = "Save font";
            this.FONT_I_O_SAVE.Click += new System.EventHandler(this.FONT_I_O_SAVEClick);
            // 
            // FONT_I_O_LOAD
            // 
            this.FONT_I_O_LOAD.Name = "FONT_I_O_LOAD";
            this.FONT_I_O_LOAD.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_LOAD.Text = "Load font";
            this.FONT_I_O_LOAD.Click += new System.EventHandler(this.FONT_I_O_LOADClick);
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(264, 6);
            // 
            // FONT_I_O_SAVE_IMAGE
            // 
            this.FONT_I_O_SAVE_IMAGE.Name = "FONT_I_O_SAVE_IMAGE";
            this.FONT_I_O_SAVE_IMAGE.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_SAVE_IMAGE.Text = "Save font image";
            this.FONT_I_O_SAVE_IMAGE.Click += new System.EventHandler(this.FONT_I_O_SAVE_IMAGEClick);
            // 
            // FONT_I_O_LOAD_IMAGE
            // 
            this.FONT_I_O_LOAD_IMAGE.Name = "FONT_I_O_LOAD_IMAGE";
            this.FONT_I_O_LOAD_IMAGE.Size = new System.Drawing.Size(267, 26);
            this.FONT_I_O_LOAD_IMAGE.Text = "Load font image";
            this.FONT_I_O_LOAD_IMAGE.Click += new System.EventHandler(this.FONT_I_O_LOAD_IMAGEClick);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.FONT_LETTERS);
            this.groupBox7.Controls.Add(this.pictureBox1);
            this.groupBox7.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox7.Location = new System.Drawing.Point(6, 28);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(617, 59);
            this.groupBox7.TabIndex = 18;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Font characters";
            // 
            // FONT_LETTERS
            // 
            this.FONT_LETTERS.BackColor = System.Drawing.Color.Black;
            this.FONT_LETTERS.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.FONT_LETTERS.Location = new System.Drawing.Point(61, 27);
            this.FONT_LETTERS.Name = "FONT_LETTERS";
            this.FONT_LETTERS.Size = new System.Drawing.Size(512, 16);
            this.FONT_LETTERS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.FONT_LETTERS.TabIndex = 4;
            this.FONT_LETTERS.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(54, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(526, 24);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.FONT_UPPER_CASE);
            this.groupBox5.Controls.Add(this.FONT_SPECIAL_CHAR);
            this.groupBox5.Controls.Add(this.FONT_LOWER_CASE);
            this.groupBox5.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox5.Location = new System.Drawing.Point(6, 93);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(635, 58);
            this.groupBox5.TabIndex = 17;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Export font to ORAO character set";
            // 
            // FONT_UPPER_CASE
            // 
            this.FONT_UPPER_CASE.Checked = true;
            this.FONT_UPPER_CASE.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_UPPER_CASE.Location = new System.Drawing.Point(213, 25);
            this.FONT_UPPER_CASE.Name = "FONT_UPPER_CASE";
            this.FONT_UPPER_CASE.Size = new System.Drawing.Size(207, 24);
            this.FONT_UPPER_CASE.TabIndex = 14;
            this.FONT_UPPER_CASE.TabStop = true;
            this.FONT_UPPER_CASE.Text = "Upper case letters";
            this.FONT_UPPER_CASE.UseVisualStyleBackColor = true;
            this.FONT_UPPER_CASE.CheckedChanged += new System.EventHandler(this.FONT_UPPER_CASECheckedChanged);
            // 
            // FONT_SPECIAL_CHAR
            // 
            this.FONT_SPECIAL_CHAR.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_SPECIAL_CHAR.Location = new System.Drawing.Point(6, 25);
            this.FONT_SPECIAL_CHAR.Name = "FONT_SPECIAL_CHAR";
            this.FONT_SPECIAL_CHAR.Size = new System.Drawing.Size(201, 24);
            this.FONT_SPECIAL_CHAR.TabIndex = 16;
            this.FONT_SPECIAL_CHAR.Text = "Special charaters";
            this.FONT_SPECIAL_CHAR.UseVisualStyleBackColor = true;
            this.FONT_SPECIAL_CHAR.CheckedChanged += new System.EventHandler(this.FONT_SPECIAL_CHARCheckedChanged);
            // 
            // FONT_LOWER_CASE
            // 
            this.FONT_LOWER_CASE.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_LOWER_CASE.Location = new System.Drawing.Point(426, 25);
            this.FONT_LOWER_CASE.Name = "FONT_LOWER_CASE";
            this.FONT_LOWER_CASE.Size = new System.Drawing.Size(208, 24);
            this.FONT_LOWER_CASE.TabIndex = 15;
            this.FONT_LOWER_CASE.Text = "Lower case letters";
            this.FONT_LOWER_CASE.UseVisualStyleBackColor = true;
            this.FONT_LOWER_CASE.CheckedChanged += new System.EventHandler(this.FONT_LOWER_CASECheckedChanged);
            // 
            // FONT_DOCUMENT_OPTIONS_GROUPBOX
            // 
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label17);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.FONT_ASSEMBLER_DECIMAL_ADDRESS);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label18);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.FONT_SET_LINE_NUMBERS);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label19);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.FONT_STEP);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.FONT_FIRST_LINE_NUMBER);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Controls.Add(this.label20);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Location = new System.Drawing.Point(6, 577);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Name = "FONT_DOCUMENT_OPTIONS_GROUPBOX";
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Size = new System.Drawing.Size(992, 120);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.TabIndex = 15;
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.TabStop = false;
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.Text = "DOCUMENT OPTIONS";
            // 
            // label17
            // 
            this.label17.Enabled = false;
            this.label17.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label17.Location = new System.Drawing.Point(678, 27);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(194, 85);
            this.label17.TabIndex = 17;
            this.label17.Text = "ASSEMBLER first line decimal ADDRESS value";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FONT_ASSEMBLER_HEXADECIMAL_ADDRESS
            // 
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Enabled = false;
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Location = new System.Drawing.Point(582, 57);
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.MaxLength = 4;
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Name = "FONT_ASSEMBLER_HEXADECIMAL_ADDRESS";
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Size = new System.Drawing.Size(90, 26);
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.TabIndex = 16;
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text = "6000";
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FONT_ASSEMBLER_HEXADECIMAL_ADDRESSKeyPress);
            // 
            // FONT_ASSEMBLER_DECIMAL_ADDRESS
            // 
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Enabled = false;
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Location = new System.Drawing.Point(877, 58);
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Name = "FONT_ASSEMBLER_DECIMAL_ADDRESS";
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Size = new System.Drawing.Size(108, 26);
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.TabIndex = 14;
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.Value = new decimal(new int[] {
            24576,
            0,
            0,
            0});
            this.FONT_ASSEMBLER_DECIMAL_ADDRESS.ValueChanged += new System.EventHandler(this.FONT_ASSEMBLER_DECIMAL_ADDRESSValueChanged);
            // 
            // label18
            // 
            this.label18.Enabled = false;
            this.label18.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label18.Location = new System.Drawing.Point(382, 27);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(194, 85);
            this.label18.TabIndex = 15;
            this.label18.Text = "ASSEMBLER first line hexadecimal ADDRESS value";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FONT_SET_LINE_NUMBERS
            // 
            this.FONT_SET_LINE_NUMBERS.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_SET_LINE_NUMBERS.Location = new System.Drawing.Point(11, 29);
            this.FONT_SET_LINE_NUMBERS.Name = "FONT_SET_LINE_NUMBERS";
            this.FONT_SET_LINE_NUMBERS.Size = new System.Drawing.Size(144, 83);
            this.FONT_SET_LINE_NUMBERS.TabIndex = 13;
            this.FONT_SET_LINE_NUMBERS.Text = "Set BASIC  line numbers";
            this.FONT_SET_LINE_NUMBERS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.FONT_SET_LINE_NUMBERS.UseVisualStyleBackColor = true;
            this.FONT_SET_LINE_NUMBERS.CheckedChanged += new System.EventHandler(this.FONT_SET_LINE_NUMBERSCheckedChanged);
            // 
            // label19
            // 
            this.label19.Enabled = false;
            this.label19.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label19.Location = new System.Drawing.Point(286, 51);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(53, 22);
            this.label19.TabIndex = 6;
            this.label19.Text = "Step";
            // 
            // FONT_STEP
            // 
            this.FONT_STEP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.FONT_STEP.Enabled = false;
            this.FONT_STEP.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_STEP.Location = new System.Drawing.Point(286, 86);
            this.FONT_STEP.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.FONT_STEP.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FONT_STEP.Name = "FONT_STEP";
            this.FONT_STEP.Size = new System.Drawing.Size(77, 26);
            this.FONT_STEP.TabIndex = 4;
            this.FONT_STEP.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.FONT_STEP.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.FONT_STEP.ValueChanged += new System.EventHandler(this.FONT_STEPValueChanged);
            // 
            // FONT_FIRST_LINE_NUMBER
            // 
            this.FONT_FIRST_LINE_NUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.FONT_FIRST_LINE_NUMBER.Enabled = false;
            this.FONT_FIRST_LINE_NUMBER.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_FIRST_LINE_NUMBER.Location = new System.Drawing.Point(161, 86);
            this.FONT_FIRST_LINE_NUMBER.Maximum = new decimal(new int[] {
            63999,
            0,
            0,
            0});
            this.FONT_FIRST_LINE_NUMBER.Name = "FONT_FIRST_LINE_NUMBER";
            this.FONT_FIRST_LINE_NUMBER.Size = new System.Drawing.Size(77, 26);
            this.FONT_FIRST_LINE_NUMBER.TabIndex = 3;
            this.FONT_FIRST_LINE_NUMBER.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.FONT_FIRST_LINE_NUMBER.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.FONT_FIRST_LINE_NUMBER.ValueChanged += new System.EventHandler(this.FONT_FIRST_LINE_NUMBERValueChanged);
            // 
            // label20
            // 
            this.label20.Enabled = false;
            this.label20.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label20.Location = new System.Drawing.Point(159, 29);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(121, 44);
            this.label20.TabIndex = 5;
            this.label20.Text = "First line number";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FONT_EXPORT_DOCUMENT_GROUPBOX
            // 
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.groupBox8);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.FONT_ASSEMBLER_BUTTON);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.FONT_HEXDUMP_BUTTON);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.FONT_BASIC_BUTTON);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Controls.Add(this.FONT_UPDATE_BUTTON);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Location = new System.Drawing.Point(665, 408);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.MinimumSize = new System.Drawing.Size(201, 163);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Name = "FONT_EXPORT_DOCUMENT_GROUPBOX";
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Size = new System.Drawing.Size(335, 163);
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.TabIndex = 14;
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.TabStop = false;
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.Text = "EXPORT DOCUMENT";
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.Font_Button);
            this.groupBox8.Controls.Add(this.Letter_Button);
            this.groupBox8.Location = new System.Drawing.Point(198, 13);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(130, 142);
            this.groupBox8.TabIndex = 2;
            this.groupBox8.TabStop = false;
            // 
            // Font_Button
            // 
            this.Font_Button.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Font_Button.Location = new System.Drawing.Point(13, 83);
            this.Font_Button.Name = "Font_Button";
            this.Font_Button.Size = new System.Drawing.Size(104, 51);
            this.Font_Button.TabIndex = 19;
            this.Font_Button.Text = "Export Font";
            this.Font_Button.UseVisualStyleBackColor = true;
            // 
            // Letter_Button
            // 
            this.Letter_Button.Checked = true;
            this.Letter_Button.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Letter_Button.Location = new System.Drawing.Point(13, 22);
            this.Letter_Button.Name = "Letter_Button";
            this.Letter_Button.Size = new System.Drawing.Size(104, 55);
            this.Letter_Button.TabIndex = 18;
            this.Letter_Button.TabStop = true;
            this.Letter_Button.Text = "Export Letter";
            this.Letter_Button.UseVisualStyleBackColor = true;
            this.Letter_Button.CheckedChanged += new System.EventHandler(this.Letter_ButtonCheckedChanged);
            // 
            // FONT_ASSEMBLER_BUTTON
            // 
            this.FONT_ASSEMBLER_BUTTON.Location = new System.Drawing.Point(16, 47);
            this.FONT_ASSEMBLER_BUTTON.Name = "FONT_ASSEMBLER_BUTTON";
            this.FONT_ASSEMBLER_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.FONT_ASSEMBLER_BUTTON.TabIndex = 1;
            this.FONT_ASSEMBLER_BUTTON.Text = "ASSEMBLER";
            this.FONT_ASSEMBLER_BUTTON.UseVisualStyleBackColor = true;
            this.FONT_ASSEMBLER_BUTTON.CheckedChanged += new System.EventHandler(this.FONT_ASSEMBLER_BUTTONCheckedChanged);
            // 
            // FONT_HEXDUMP_BUTTON
            // 
            this.FONT_HEXDUMP_BUTTON.Location = new System.Drawing.Point(16, 73);
            this.FONT_HEXDUMP_BUTTON.Name = "FONT_HEXDUMP_BUTTON";
            this.FONT_HEXDUMP_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.FONT_HEXDUMP_BUTTON.TabIndex = 0;
            this.FONT_HEXDUMP_BUTTON.Text = "HEX DUMP";
            this.FONT_HEXDUMP_BUTTON.UseVisualStyleBackColor = true;
            this.FONT_HEXDUMP_BUTTON.CheckedChanged += new System.EventHandler(this.FONT_HEXDUMP_BUTTONCheckedChanged);
            // 
            // FONT_BASIC_BUTTON
            // 
            this.FONT_BASIC_BUTTON.Checked = true;
            this.FONT_BASIC_BUTTON.Location = new System.Drawing.Point(16, 21);
            this.FONT_BASIC_BUTTON.Name = "FONT_BASIC_BUTTON";
            this.FONT_BASIC_BUTTON.Size = new System.Drawing.Size(167, 22);
            this.FONT_BASIC_BUTTON.TabIndex = 0;
            this.FONT_BASIC_BUTTON.TabStop = true;
            this.FONT_BASIC_BUTTON.Text = "BASIC";
            this.FONT_BASIC_BUTTON.UseVisualStyleBackColor = true;
            this.FONT_BASIC_BUTTON.CheckedChanged += new System.EventHandler(this.FONT_BASIC_BUTTONCheckedChanged);
            // 
            // FONT_UPDATE_BUTTON
            // 
            this.FONT_UPDATE_BUTTON.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_UPDATE_BUTTON.Location = new System.Drawing.Point(12, 104);
            this.FONT_UPDATE_BUTTON.Name = "FONT_UPDATE_BUTTON";
            this.FONT_UPDATE_BUTTON.Size = new System.Drawing.Size(177, 50);
            this.FONT_UPDATE_BUTTON.TabIndex = 0;
            this.FONT_UPDATE_BUTTON.TabStop = false;
            this.FONT_UPDATE_BUTTON.Text = "UPDATE EXPORT DOCUMENT";
            this.FONT_UPDATE_BUTTON.UseVisualStyleBackColor = true;
            this.FONT_UPDATE_BUTTON.Click += new System.EventHandler(this.FONT_UPDATE_BUTTONClick);
            // 
            // LETTER_GROUP_BOX
            // 
            this.LETTER_GROUP_BOX.Controls.Add(this.panel1);
            this.LETTER_GROUP_BOX.Controls.Add(this.LETTER);
            this.LETTER_GROUP_BOX.Location = new System.Drawing.Point(8, 3);
            this.LETTER_GROUP_BOX.Name = "LETTER_GROUP_BOX";
            this.LETTER_GROUP_BOX.Size = new System.Drawing.Size(335, 399);
            this.LETTER_GROUP_BOX.TabIndex = 13;
            this.LETTER_GROUP_BOX.TabStop = false;
            this.LETTER_GROUP_BOX.Text = "LETTER DESIGNER";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.LETTER_PREVIEW_IMAGE);
            this.panel1.Location = new System.Drawing.Point(284, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(20, 20);
            this.panel1.TabIndex = 4;
            // 
            // LETTER_PREVIEW_IMAGE
            // 
            this.LETTER_PREVIEW_IMAGE.BackColor = System.Drawing.Color.Black;
            this.LETTER_PREVIEW_IMAGE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.LETTER_PREVIEW_IMAGE.Location = new System.Drawing.Point(2, 2);
            this.LETTER_PREVIEW_IMAGE.Name = "LETTER_PREVIEW_IMAGE";
            this.LETTER_PREVIEW_IMAGE.Size = new System.Drawing.Size(16, 16);
            this.LETTER_PREVIEW_IMAGE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.LETTER_PREVIEW_IMAGE.TabIndex = 3;
            this.LETTER_PREVIEW_IMAGE.TabStop = false;
            // 
            // LETTER
            // 
            this.LETTER.BackColor = System.Drawing.Color.White;
            this.LETTER.ContextMenuStrip = this.LETTER_DRAWING_OPTIONS;
            this.LETTER.Location = new System.Drawing.Point(20, 28);
            this.LETTER.Name = "LETTER";
            this.LETTER.Size = new System.Drawing.Size(241, 241);
            this.LETTER.TabIndex = 0;
            this.LETTER.Paint += new System.Windows.Forms.PaintEventHandler(this.LETTERPaint);
            this.LETTER.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LETTERMouseDown);
            this.LETTER.MouseMove += new System.Windows.Forms.MouseEventHandler(this.LETTERMouseMove);
            this.LETTER.MouseUp += new System.Windows.Forms.MouseEventHandler(this.LETTERMouseUp);
            // 
            // LETTER_DRAWING_OPTIONS
            // 
            this.LETTER_DRAWING_OPTIONS.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.LETTER_DRAWING_OPTIONS.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LETTER_Point,
            this.LETTER_Line,
            this.LETTER_Rectangle,
            this.LETTER_Filled_Rectangle,
            this.LETTER_Fill_Area,
            this.LETTER_Ruber,
            this.toolStripSeparator2,
            this.LETTER_Inverse,
            this.toolStripSeparator6,
            this.LETTER_Save,
            this.LETTER_Load,
            this.toolStripSeparator7,
            this.LETTER_SAVE_IMAGE,
            this.LETTER_LOAD_IMAGE});
            this.LETTER_DRAWING_OPTIONS.Name = "EXPORT_MENI";
            this.LETTER_DRAWING_OPTIONS.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.LETTER_DRAWING_OPTIONS.ShowCheckMargin = true;
            this.LETTER_DRAWING_OPTIONS.ShowImageMargin = false;
            this.LETTER_DRAWING_OPTIONS.Size = new System.Drawing.Size(268, 308);
            this.LETTER_DRAWING_OPTIONS.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.LETTER_DRAWING_OPTIONSItemClicked);
            // 
            // LETTER_Point
            // 
            this.LETTER_Point.Checked = true;
            this.LETTER_Point.CheckState = System.Windows.Forms.CheckState.Checked;
            this.LETTER_Point.Name = "LETTER_Point";
            this.LETTER_Point.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Point.Text = "Point";
            // 
            // LETTER_Line
            // 
            this.LETTER_Line.Name = "LETTER_Line";
            this.LETTER_Line.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Line.Text = "Line";
            // 
            // LETTER_Rectangle
            // 
            this.LETTER_Rectangle.Name = "LETTER_Rectangle";
            this.LETTER_Rectangle.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Rectangle.Text = "Rectangle";
            // 
            // LETTER_Filled_Rectangle
            // 
            this.LETTER_Filled_Rectangle.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.LETTER_Filled_Rectangle.Name = "LETTER_Filled_Rectangle";
            this.LETTER_Filled_Rectangle.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Filled_Rectangle.Text = "Filled Rectangle";
            this.LETTER_Filled_Rectangle.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            // 
            // LETTER_Fill_Area
            // 
            this.LETTER_Fill_Area.Name = "LETTER_Fill_Area";
            this.LETTER_Fill_Area.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Fill_Area.Text = "Fill Area";
            // 
            // LETTER_Ruber
            // 
            this.LETTER_Ruber.Name = "LETTER_Ruber";
            this.LETTER_Ruber.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Ruber.Text = "Rubber";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(264, 6);
            // 
            // LETTER_Inverse
            // 
            this.LETTER_Inverse.CheckOnClick = true;
            this.LETTER_Inverse.Name = "LETTER_Inverse";
            this.LETTER_Inverse.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Inverse.Text = "Inverse";
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(264, 6);
            // 
            // LETTER_Save
            // 
            this.LETTER_Save.Name = "LETTER_Save";
            this.LETTER_Save.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Save.Text = "Save letter";
            this.LETTER_Save.Click += new System.EventHandler(this.LETTER_SAVEClick);
            // 
            // LETTER_Load
            // 
            this.LETTER_Load.Name = "LETTER_Load";
            this.LETTER_Load.Size = new System.Drawing.Size(267, 26);
            this.LETTER_Load.Text = "Load letter";
            this.LETTER_Load.Click += new System.EventHandler(this.LETTER_LOADClick);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(264, 6);
            // 
            // LETTER_SAVE_IMAGE
            // 
            this.LETTER_SAVE_IMAGE.Name = "LETTER_SAVE_IMAGE";
            this.LETTER_SAVE_IMAGE.Size = new System.Drawing.Size(267, 26);
            this.LETTER_SAVE_IMAGE.Text = "Save letter image";
            this.LETTER_SAVE_IMAGE.Click += new System.EventHandler(this.LETTER_SAVE_IMAGEClick);
            // 
            // LETTER_LOAD_IMAGE
            // 
            this.LETTER_LOAD_IMAGE.Name = "LETTER_LOAD_IMAGE";
            this.LETTER_LOAD_IMAGE.Size = new System.Drawing.Size(267, 26);
            this.LETTER_LOAD_IMAGE.Text = "Load letter image";
            this.LETTER_LOAD_IMAGE.Click += new System.EventHandler(this.LETTER_LOAD_IMAGEClick);
            // 
            // FONT_EXPORT_GROUP_BOX
            // 
            this.FONT_EXPORT_GROUP_BOX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FONT_EXPORT_GROUP_BOX.Controls.Add(this.FONT_EXPORT_DOCUMENT);
            this.FONT_EXPORT_GROUP_BOX.Location = new System.Drawing.Point(349, 3);
            this.FONT_EXPORT_GROUP_BOX.Name = "FONT_EXPORT_GROUP_BOX";
            this.FONT_EXPORT_GROUP_BOX.Size = new System.Drawing.Size(651, 399);
            this.FONT_EXPORT_GROUP_BOX.TabIndex = 12;
            this.FONT_EXPORT_GROUP_BOX.TabStop = false;
            this.FONT_EXPORT_GROUP_BOX.Text = "BASIC";
            // 
            // FONT_EXPORT_DOCUMENT
            // 
            this.FONT_EXPORT_DOCUMENT.AcceptsReturn = true;
            this.FONT_EXPORT_DOCUMENT.AcceptsTab = true;
            this.FONT_EXPORT_DOCUMENT.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FONT_EXPORT_DOCUMENT.BackColor = System.Drawing.Color.White;
            this.FONT_EXPORT_DOCUMENT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FONT_EXPORT_DOCUMENT.ContextMenuStrip = this.FONT_EXPORT_MENU;
            this.FONT_EXPORT_DOCUMENT.Location = new System.Drawing.Point(3, 26);
            this.FONT_EXPORT_DOCUMENT.MaxLength = 65536;
            this.FONT_EXPORT_DOCUMENT.Multiline = true;
            this.FONT_EXPORT_DOCUMENT.Name = "FONT_EXPORT_DOCUMENT";
            this.FONT_EXPORT_DOCUMENT.ReadOnly = true;
            this.FONT_EXPORT_DOCUMENT.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.FONT_EXPORT_DOCUMENT.Size = new System.Drawing.Size(645, 367);
            this.FONT_EXPORT_DOCUMENT.TabIndex = 0;
            this.FONT_EXPORT_DOCUMENT.TabStop = false;
            this.FONT_EXPORT_DOCUMENT.Text = resources.GetString("FONT_EXPORT_DOCUMENT.Text");
            this.FONT_EXPORT_DOCUMENT.WordWrap = false;
            this.FONT_EXPORT_DOCUMENT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FONT_EXPORT_DOCUMENTKeyDown);
            // 
            // FONT_EXPORT_MENU
            // 
            this.FONT_EXPORT_MENU.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FONT_EXPORT_MENU.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FONT_SAVE_EXPORT_DOCUMENT,
            this.FONT_SAVE_TAP_DOCUMENT,
            this.toolStripSeparator19,
            this.toolStripMenuItem4});
            this.FONT_EXPORT_MENU.Name = "EXPORT_MENI";
            this.FONT_EXPORT_MENU.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.FONT_EXPORT_MENU.Size = new System.Drawing.Size(389, 88);
            // 
            // FONT_SAVE_EXPORT_DOCUMENT
            // 
            this.FONT_SAVE_EXPORT_DOCUMENT.Name = "FONT_SAVE_EXPORT_DOCUMENT";
            this.FONT_SAVE_EXPORT_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.FONT_SAVE_EXPORT_DOCUMENT.Text = "Export to text document";
            this.FONT_SAVE_EXPORT_DOCUMENT.Click += new System.EventHandler(this.FONT_SAVE_EXPORT_DOCUMENTClick);
            // 
            // FONT_SAVE_TAP_DOCUMENT
            // 
            this.FONT_SAVE_TAP_DOCUMENT.Name = "FONT_SAVE_TAP_DOCUMENT";
            this.FONT_SAVE_TAP_DOCUMENT.Size = new System.Drawing.Size(388, 26);
            this.FONT_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";
            this.FONT_SAVE_TAP_DOCUMENT.Click += new System.EventHandler(this.FONT_SAVE_TAP_DOCUMENTClick);
            // 
            // toolStripSeparator19
            // 
            this.toolStripSeparator19.Name = "toolStripSeparator19";
            this.toolStripSeparator19.Size = new System.Drawing.Size(385, 6);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(388, 26);
            this.toolStripMenuItem4.Text = "Create WAV";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.CREATE_WAV_ARCHIVE_Click);
            // 
            // tabPage9
            // 
            this.tabPage9.Location = new System.Drawing.Point(4, 4);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage9.Size = new System.Drawing.Size(1006, 711);
            this.tabPage9.TabIndex = 5;
            this.tabPage9.Text = " ORAO EMULATOR ";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1014, 737);
            this.Controls.Add(this.GLAVNI_TAB);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Courier New", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "MainForm";
            this.Text = " ORAO  MOS 6502  ASSEMBLER";
            this.ASSEMBLER_MENI.ResumeLayout(false);
            this.EXPORT_MENI.ResumeLayout(false);
            this.BASIC_MENI.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).EndInit();
            this.IMAGE_EXPORT_MENU.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.IMAGE_GROUPBOX.ResumeLayout(false);
            this.IMAGE_BIT_NUMBERING_GROUPBOX.ResumeLayout(false);
            this.IMAGE_BACKGROUND_GROUPBOX.ResumeLayout(false);
            this.COMPRESSION_METHOD_GROUPBOX.ResumeLayout(false);
            this.CONVERSION_METHOD_GROUPBOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_PICTUREBOX)).EndInit();
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            this.IMAGE_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_ASSEMBLER_DECIMAL_ADDRESS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_STEP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IMAGE_FIRST_LINE_NUMBER)).EndInit();
            this.IMAGE_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            this.IMAGE_EXPORT_GROUP_BOX.ResumeLayout(false);
            this.IMAGE_EXPORT_GROUP_BOX.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.BASIC_TAB.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Maksimalno_Karaktera)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Korak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Broj_Prve_Linije)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ASSEMBLER_STEP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ASSEMBLER_FIRST_LINE_NUMBER)).EndInit();
            this.ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            this.ASSEMBLER_GROUPBOX.ResumeLayout(false);
            this.ASSEMBLER_GROUPBOX.PerformLayout();
            this.ASSEMBLER_EXPORT_GROUP_BOX.ResumeLayout(false);
            this.ASSEMBLER_EXPORT_GROUP_BOX.PerformLayout();
            this.GLAVNI_TAB.ResumeLayout(false);
            this.tabPage7.ResumeLayout(false);
            this.SPRITE_PREVIEW_GROUP_BOX.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_PREVIEW_IMAGE)).EndInit();
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            this.SPRITE_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_ASSEMBLER_DECIMAL_ADDRESS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_STEP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SPRITE_FIRST_LINE_NUMBER)).EndInit();
            this.SPRITE_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            this.SPRITE_GROUP_BOX.ResumeLayout(false);
            this.SPRITE_DRAWING_OPTIONS.ResumeLayout(false);
            this.SPRITE_EXPORT_GROUP_BOX.ResumeLayout(false);
            this.SPRITE_EXPORT_GROUP_BOX.PerformLayout();
            this.SPRITE_EXPORT_MENU.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.FONT_GROUP_BOX.ResumeLayout(false);
            this.FONT_I_O.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FONT_LETTERS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.ResumeLayout(false);
            this.FONT_DOCUMENT_OPTIONS_GROUPBOX.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_ASSEMBLER_DECIMAL_ADDRESS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_STEP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FONT_FIRST_LINE_NUMBER)).EndInit();
            this.FONT_EXPORT_DOCUMENT_GROUPBOX.ResumeLayout(false);
            this.groupBox8.ResumeLayout(false);
            this.LETTER_GROUP_BOX.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LETTER_PREVIEW_IMAGE)).EndInit();
            this.LETTER_DRAWING_OPTIONS.ResumeLayout(false);
            this.FONT_EXPORT_GROUP_BOX.ResumeLayout(false);
            this.FONT_EXPORT_GROUP_BOX.PerformLayout();
            this.FONT_EXPORT_MENU.ResumeLayout(false);
            this.ResumeLayout(false);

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
		public System.Windows.Forms.TextBox FONT_EXPORT_DOCUMENT;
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
		public System.Windows.Forms.TextBox SPRITE_EXPORT_DOCUMENT;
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
		public System.Windows.Forms.TextBox IMAGE_EXPORT_DOCUMENT;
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
		private System.Windows.Forms.NumericUpDown Maksimalno_Karaktera;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.NumericUpDown Korak;
		private System.Windows.Forms.NumericUpDown Broj_Prve_Linije;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.TabPage tabPage5;
		private System.Windows.Forms.TextBox Numerisani_Program;
		private System.Windows.Forms.TabPage tabPage4;
		private System.Windows.Forms.TextBox Izvorni_Program;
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
		public System.Windows.Forms.TextBox ASSEMBLER_IMPORT_DOCUMENT;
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
    }
}
