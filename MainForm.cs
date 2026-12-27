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
 * Revizija komentara
 * Author : Perić Željko with Gemini AI
 * Date   : 27.12.2026
 * Svi komentari revidirani na srpsku latinicu.
 ************************************/

using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.AUDIO;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.CONVERTERS.FONT;
using ORAO_BASKET.CORE.CONVERTERS.IMAGE;
using ORAO_BASKET.CORE.CONVERTERS.SPRITES;
using ORAO_BASKET.CORE.EDITOR;
using ORAO_BASKET.EMULATOR.Controls;
using ORAO_BASKET.HELPERS;
using System.Drawing.Imaging;
using System.Text;

namespace ORAO_BASKET
{

    /// <summary>
    /// Glavna forma aplikacije ORAO BASKET.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly OraoEmulatorControl EMULATOR_CONTROL;

        //
        //
        //
        #region-   Global variables   -

        //
        //
        //
        #region-   ASSEMBLER AND BASIC   -
        //
        // Struktura disasemblirane linije asemblerskog koda
        //
        public struct Disassembly
        {
            // Heksadecimalna memorijska adresa tekuće instrukcije
            public string Current_Instruction_Memory_ADDRESS;

            // Polja linije asemblerskog koda
            public string Label;
            public string Mnemonic;
            public string Operand;
            public string Comment;

            // Polja memorijske adrese operanda
            public string Operand_ADDRESS;
            public string Operand_ADDRESS_Value;
            public string Operand_ADDRESS_Value_Format;
            public string Operand_ADDRESS_LL_Byte;
            public string Operand_ADDRESS_HH_Byte;

            // Način adresiranja mnemonika
            public string Mnemonic_ADDRESSing_Mode;

            // Heksadecimalni opkod mnemonika
            public string Mnemonic_Opcode;

            // Broj bajtova instrukcije
            public string Number_Of_Bytes;

            // Heksadecimalna memorijska adresa sledeće instrukcije
            public string Next_Instruction_Memory_ADDRESS;

            // Zastavica rezultata provere sintakse asemblerskog koda
            public string Syntax_Ok;
        }

        //
        // Disasemblirana i sintaksno proverena
        // tabela asemblerskog programskog koda
        //
        Disassembly[] DASM;

        //
        // DASM sa postavljenim heksadecimalnim memorijskim adresama instrukcija
        // i završnom sintaksnom i semantičkom proverom
        //
        Disassembly[] NEW_DASM;

        //
        // Početna i krajnja adresa glavnog programa
        //
        string Start;
        string End;

        //
        // Kapacitet adresnog prostora računara u bajtovima
        //
        int RAM = 65536;

        //
        // Tekstualno polje asemblera
        //
        // Sadrži izvorni kod
        // asemblerskog programa
        //
        TextBox ASSEMBLER = new TextBox();

        //
        // Tekstualno polje disasemblera
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        //
        TextBox DISASSEMBLER = new TextBox();

        //
        // Tekstualno polje za BASIC
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        // predstavljen kao niz
        // heksadecimalnih bajtova instrukcija
        // konvertovanih u BASIC program
        //
        TextBox BASIC = new TextBox();

        //
        // Tekstualno polje za heksadecimalni izvod (HEXDUMP)
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        // predstavljen kao niz
        // heksadecimalnih bajtova instrukcija
        //
        TextBox HEXDUMP = new TextBox();

        //
        // Direktorijum izvršne verzije programa
        //
        string Osnovni_Folder = Directory.GetCurrentDirectory();

        //
        // Provera sintakse za BASIC
        //
        readonly ORAO_BASIC_PARSER Basic_Parser = new();
        #endregion

        //
        //
        //
        #region-   IMAGE IMPORTER   -
        //
        // Sadrži kod uvezene slike
        //
        string Image_Code;

        //
        // Boja pozadine izabrane slike
        //
        // Veličina konvertovane slike zavisi od
        // izabrane boje pozadine
        //
        string Image_Back_Color;

        //
        // Tip slike
        //
        // Crno-bela monohromatska rasterska slika
        // jedan bajt po pikselu
        // maksimalna veličina 255 x 255 piksela
        //
        // Slika sprajta
        // isto kao gore
        // maksimalna veličina 16 x 16 piksela
        //
        string Bit_Numbering;

        //
        // Izabrani metod konverzije slike
        //
        // Niz linija
        // Konvertuj sliku u niz decimalnih brojeva
        // gde svaki predstavlja dužinu linije,
        // odnosno broj uzastopnih piksela iste boje.
        //
        // Niz bajtova
        // Konvertuj sliku u niz bajtova.
        // Svaki bajt predstavlja osmopikselni niz
        // crno-belih piksela
        // 
        //
        string Image_Conversion_Method;

        //
        // Kompresija je moguća samo
        // za izvoz u BASIC dokument
        //
        string Use_Image_Compression;

        //
        // Metodi kompresije
        //
        // Metodi konverzije koriste dva algoritma kompresije
        //
        // Prvi zamenjuje iste vrednosti bajtova sa
        // -broj bajtova, vrednost bajta
        //
        // Ovaj metod se najčešće koristi za uvoz slike
        // kroz BASIC program, pri konverziji u niz linija
        //
        // Drugi broji samo vrednosti $FF i $00
        // i zamenjuje ih sa
        // vrednost bajta, broj bajtova
        //
        // Koristi se pri uvozu slike direktno u memoriju,
        // kroz ASSEMBLER TAP dokument,
        // pri konverziji u niz bajtova
        //
        //
        string Compression_Method;

        //
        // Početna memorijska adresa za uvoz slike
        //
        string Image_Start_Address;

        #endregion

        //
        //
        //
        #region-   SPRITE DESIGNER   -
        Bitmap Sprite_Preview;

        Graphics Sprite_Table;

        Pen Sprite_Pencil;
        Brush Sprite_Brush;
        Brush Sprite_Edges;
        Brush Sprite_Rubber;

        Color Sprite_Pencil_Rubber;

        int Sprite_Table_Height;
        int Sprite_Table_Width;

        int Sprite_start_X;
        int Sprite_start_Y;

        int Sprite_end_X;
        int Sprite_end_Y;

        int Sprite_delta;
        int Sprite_delta_X;
        int Sprite_delta_Y;

        string Sprite_Drawing_Option;

        //
        // Tabela bitova sprajta
        //
        int[,] Sprite_Bits = new int[16, 16];


        //
        // Kopija tabele bitova sprajta
        //
        int[,] Sprite_Bits_S = new int[16, 16];
        int[,] Sprite_Bits_E = new int[16, 16];

        //
        // Početna memorijska adresa za sliku sprajta
        //
        string SPRITE_Start_Address;

        #endregion

        //
        //
        //
        #region-   FONT DESIGNER   -
        Bitmap Letter_Preview;

        Graphics Letter_Table;

        Pen Letter_Pencil;
        Brush Letter_Brush;
        Brush Letter_Edges;
        Brush Letter_Rubber;

        Color Letter_Pencil_Rubber;

        int Letter_Table_Height;
        int Letter_Table_Width;

        int Letter_start_X;
        int Letter_start_Y;

        int Letter_end_X;
        int Letter_end_Y;

        int Letter_delta;
        int Letter_delta_X;
        int Letter_delta_Y;

        string Letter_Drawing_Option;

        //
        // Tabela bitova znaka
        //
        int[,] Letter_Bits = new int[8, 8];


        //
        // Kopija tabele bitova znaka
        //
        int[,] Letter_Bits_S = new int[8, 8];
        int[,] Letter_Bits_E = new int[8, 8];

        //
        // Bitmape fonta
        //
        Bitmap Font_Preview;

        //
        // Tabela bitova fonta
        //
        int[,] Font_Bits = new int[8, 256];
        //
        // Slobodna pozicija znaka
        //
        int Font_Letter_Counter;

        //
        // Početna memorijska adresa
        //
        string FONT_Start_Address;

        //
        // Tip izvoznog dokumenta
        //
        string FONT_Export_Document;

        //
        // Skup znakova fonta
        //
        string FONT_Character_Set;

        #endregion
        #endregion

        //
        //
        //
        public MainForm()
        {
            //
            // Poziv InitializeComponent()
            // je neophodan za podršku Windows Forms dizajnera.
            //
            InitializeComponent();

            Izvorni_Program.EnableLiveSyntaxCheck = Proveri_Sintaksu_Osnovnog_Dokumenta.Checked;
            Numerisani_Program.EnableLiveSyntaxCheck = Proveri_Sintaksu_Finalnog_Dokumenta.Checked;

            Izvorni_Program.ParseMode = BasicParseMode.OsnovniDokument;
            Izvorni_Program.TreatLongLineAsWarning = true;
            Izvorni_Program.EnableLineLengthCheck = Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
            Izvorni_Program.MaxLineLength = (int)Maksimalno_Karaktera_Osnovni_Dokument.Value;

            Numerisani_Program.ParseMode = BasicParseMode.FinalniDokument;
            Numerisani_Program.TreatLongLineAsWarning = false;
            Numerisani_Program.EnableLineLengthCheck = Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
            Numerisani_Program.MaxLineLength = (int)Maksimalno_Karaktera_Finalni_Dokument.Value;

            Maksimalno_Karaktera_Osnovni_Dokument.Enabled = Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
            Maksimalno_Karaktera_Finalni_Dokument.Enabled = Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;

            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.CheckedChanged += (_, _) =>
            {
                Maksimalno_Karaktera_Osnovni_Dokument.Enabled = Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
                Izvorni_Program.EnableLineLengthCheck = Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
            };
            Maksimalno_Karaktera_Osnovni_Dokument.ValueChanged += (_, _) =>
            {
                Izvorni_Program.MaxLineLength = (int)Maksimalno_Karaktera_Osnovni_Dokument.Value;
            };
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.CheckedChanged += (_, _) =>
            {
                Maksimalno_Karaktera_Finalni_Dokument.Enabled = Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
                Numerisani_Program.EnableLineLengthCheck = Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Checked;
            };
            Maksimalno_Karaktera_Finalni_Dokument.ValueChanged += (_, _) =>
            {
                Numerisani_Program.MaxLineLength = (int)Maksimalno_Karaktera_Finalni_Dokument.Value;
            };

            ASSEMBLER_IMPORT_DOCUMENT.ConfigureOraoAssembler(ValidateOraoAssemblerSyntax);
            ConfigureExportCodeEditor(IMAGE_EXPORT_DOCUMENT, IMAGE_ASSEMBLER_BUTTON.Checked, IMAGE_BASIC_BUTTON.Checked);
            ConfigureExportCodeEditor(SPRITE_EXPORT_DOCUMENT, SPRITE_ASSEMBLER_BUTTON.Checked, SPRITE_BASIC_BUTTON.Checked);
            ConfigureExportCodeEditor(FONT_EXPORT_DOCUMENT, FONT_ASSEMBLER_BUTTON.Checked, FONT_BASIC_BUTTON.Checked);

            Program_Initialization();

            EMULATOR_CONTROL = new OraoEmulatorControl
            {
                Dock = DockStyle.Fill
            };
            EMULATOR_CONTROL.SetPaused(true);
            tabPage9.Controls.Add(EMULATOR_CONTROL);
            this.Deactivate += (s, e) => EMULATOR_CONTROL.ClearPressedKeys();
            ApplyMainFormLocalization();
            LOCALIZATION_HELPER.LanguageChanged += OnMainFormLanguageChanged;
            this.FormClosed += (_, _) => LOCALIZATION_HELPER.LanguageChanged -= OnMainFormLanguageChanged;
        }

        //
        // Inicijalizacija
        //
        #region-   Global Variable Initialization   -
        void Program_Initialization()
        {
            //
            // Postavi početni znak u tekstualnom polju asemblera
            //
            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
            ASSEMBLER_IMPORT_DOCUMENT.Select();


            #region-   Image Importer   -
            //
            //
            //
            Image_Code = string.Empty;

            //
            //
            //
            if (IMAGE_MSB_0.Checked)
                Bit_Numbering = "RASTER IMAGE";
            else if (IMAGE_LSB_0.Checked)
                Bit_Numbering = "SPRITE IMAGE";

            //
            //
            //
            Image_Conversion_Method = string.Empty;

            if (IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked)
                Image_Conversion_Method = "BYTE ARRAY";
            else if (IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Checked)
                Image_Conversion_Method = "LINE ARRAY";


            //
            //
            //
            Use_Image_Compression = string.Empty;

            if (IMAGE_COMPRESSION.Checked)
                Use_Image_Compression = "YES";
            else
                Use_Image_Compression = "NO";

            //
            //
            //
            Compression_Method = string.Empty;

            if (BASIC_COMPRESSION_METHOD.Checked)
                Compression_Method = "BASIC";
            else
                Compression_Method = "ASSEMBLER";

            Image_Back_Color = string.Empty;

            if (IMAGE_BACKGORUND_WHITE_BUTTON.Checked)
                Image_Back_Color = "WHITE";
            else
                Image_Back_Color = "BLACK";

            //
            //
            //
            Image_Start_Address = IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Text;

            //
            // Ažuriraj izvozni dokument slike
            //
            UPDATE_IMAGE_EXPORT_DOCUMENT();
            #endregion

            //
            // Sprajt
            //
            Sprite_Preview = new Bitmap(16, 16);

            Initialize_Sprite();
            UPDATE_SPRITE_EXPORT_DOCUMENT();
            UPDATE_SPRITE_PREVIEW_IMAGE();

            //
            // Font
            //
            Letter_Preview = new Bitmap(8, 8);
            Font_Preview = new Bitmap(8, 256);

            //
            //
            //
            FONT_Export_Document = "Letter";
            FONT_Character_Set = "Upper case";

            Initialize_Letter();
            Initialize_Font();
            UPDATE_FONT_EXPORT_DOCUMENT();

        }
        #endregion

        //
        //
        //
        #region-    MOS 6502 ASSEMBLER   -
        #region-   DISASSEMBLER   -
        bool GET_DASM()
        {
            //
            // Učitaj disasemblirani programski kod u DASM tabelu
            //

            // Dobij broj linija asemblerskog programskog koda
            int n = ASSEMBLER_IMPORT_DOCUMENT.Lines.Count();

            //
            // Tabela disasembliranog asemblerskog koda
            //
            DASM = new Disassembly[n];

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
            foreach (var line in ASSEMBLER_IMPORT_DOCUMENT.Lines)
            {
                string l = line;

                //
                // Primeni ORAO YUSCII kodnu tabelu
                // zamena karaktera
                //
                if (ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                {
                    l = line.
                        Replace("^", "`").
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");
                }

                DASM[n] = Check.Code_Syntax(l);

                if (DASM[n].Syntax_Ok != " Syntax OK")
                {
                    MessageBox.Show(DASM[n].Syntax_Ok, LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    //
                    // Postavi kursor na liniju sa greškom
                    //
                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(n) +
                        ASSEMBLER_IMPORT_DOCUMENT.Lines[n].Length;

                    ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                if (!IGNORE_WARNINGS.Checked)
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.no_asm_code"), LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
            }

            return DASM_OK;
        }

        bool LABEL_CHECK()
        {
            bool Label_Ok = true;

            int n = 0;
            int k = 0;

            //
            // Provera nedostajuće labele
            //
            #region

            foreach (var d in DASM)
            {
                Label_Ok = true;
                if (d.Operand_ADDRESS_Value != string.Empty && d.Operand_ADDRESS_Value[0] == ':')
                {
                    //
                    // Pronađi labelu na početku linije
                    //
                    Label_Ok = false;
                    foreach (var e in DASM)
                    {
                        if (e.Label == d.Operand_ADDRESS_Value)
                        {
                            Label_Ok = true;
                            break;
                        }
                    }
                }

                if (!Label_Ok)
                {
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.missing_label", d.Operand_ADDRESS_Value), LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(n) + ASSEMBLER_IMPORT_DOCUMENT.Lines[n].Length;
                    ASSEMBLER_IMPORT_DOCUMENT.Select();

                    return Label_Ok;
                }

                n++;
            }
            #endregion
            //
            // Provera neiskorišćene labele
            //
            #region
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
                    //
                    // Pronađi labelu u programskom kodu
                    //
                    Label_Ok = false;
                    foreach (var e in DASM)
                    {
                        if (e.Operand_ADDRESS_Value == d.Label)
                        {
                            Label_Ok = true;
                            break;
                        }
                    }
                }

                if (!Label_Ok && IGNORE_WARNINGS.Checked == false)
                {
                    DialogResult result =
                        MessageBox.Show( LOCALIZATION_HELPER.GetString("mf.msg.unused_label", d.Label),
                                        LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning );

                    if (result == DialogResult.No)
                    {
                        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                            ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(n);
                        ASSEMBLER_IMPORT_DOCUMENT.Select();

                        return Label_Ok;
                    }
                }

                n++;
            }
            #endregion
            //
            // Provera dupliranih labela
            //
            #region
            Label_Ok = true;
            n = 0;
            foreach (var d in DASM)
            {
                Label_Ok = true;
                if (d.Label != string.Empty)
                {
                    //
                    // Pronađi istu labelu u programskom kodu
                    //
                    k = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == d.Label)
                        {
                            if (e.Label == ":START ADDRESS:" && e.Operand_ADDRESS_Value == d.Operand_ADDRESS_Value)
                                k++;
                            else if (e.Label != ":START ADDRESS:")
                                k++;
                        }
                    }
                }

                if (k > 1)
                {
                    k--;
                    if (d.Label == ":START ADDRESS:")
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.same_start_addr", d.Label, d.Operand_ADDRESS_Value, k),
                                        LOCALIZATION_HELPER.GetString("mf.caption.logical_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                    else
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.dup_label", d.Label, k),
                                        LOCALIZATION_HELPER.GetString("mf.caption.logical_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(n);
                    ASSEMBLER_IMPORT_DOCUMENT.Select();

                    Label_Ok = false;
                    return Label_Ok;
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
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.missing_end_data", DASM[j - 1].Label, DASM[j - 1].Label.Remove(0, 1)),
                                        LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                            ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(j - 1);
                        ASSEMBLER_IMPORT_DOCUMENT.Select();

                        return Label_Ok;
                    }
                }
                else if (DASM[j].Label.StartsWith(":END DATA"))
                {
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.missing_data_label", DASM[j].Label, DASM[j].Label.Remove(1, 4)),
                                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(j);
                    ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.data_out_of_range", DASM[j].Operand_ADDRESS),
                                    LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(j);
                    ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.only_data_permitted"),
                                            LOCALIZATION_HELPER.GetString("mf.caption.syntax_error"),
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Warning);

                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(i);
                            ASSEMBLER_IMPORT_DOCUMENT.Select();

                            Label_Ok = false;

                            return Label_Ok;
                        }
                    }
                }
            }
            #endregion/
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
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.empty_data_block"),
                                            LOCALIZATION_HELPER.GetString("mf.caption.empty_data"),
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Warning);

                        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                            ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(j);
                        ASSEMBLER_IMPORT_DOCUMENT.Select();

                        return Label_Ok;
                    }
                }
            }
            #endregion/

            return Label_Ok;
        }

        bool GET_NEW_DASM()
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
            NEW_DASM = new Disassembly[BYTES + 1];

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
            Disassembly[] NDM = new Disassembly[n];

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
            NEW_DASM = new Disassembly[n];
            NEW_DASM = NDM;

            #endregion

            //
            // ZAMENI LABELE U OPERANDIMA BAJTOVIMA ADRESA
            //
            #region
            n = 0;
            foreach (var nd in NEW_DASM)
            {
                //
                // Pronađi labelu na početku linije
                //
                if (nd.Label != string.Empty &&
                   nd.Label != ":START ADDRESS:")
                {
                    //
                    // Proveri da li instrukcija sadrži
                    // labelu u polju memorijske adrese operanda
                    //
                    b = 0;
                    foreach (var e in NEW_DASM)
                    {
                        if (nd.Label == e.Operand_ADDRESS_Value)
                        {
                            //
                            // Zameni labelu adresom
                            //
                            NEW_DASM[b].Operand_ADDRESS_Value =
                                NEW_DASM[b].Operand_ADDRESS_Value.Replace(
                                    NEW_DASM[b].Operand_ADDRESS_Value,
                                    NEW_DASM[n].Current_Instruction_Memory_ADDRESS);
                            //
                            // Postavi bajtove HH i LL
                            //
                            if (e.Mnemonic_ADDRESSing_Mode != "Relative")
                            {
                                NEW_DASM[b].Operand_ADDRESS_HH_Byte =
                                    NEW_DASM[b].Operand_ADDRESS_Value.Substring(0, 2);
                                NEW_DASM[b].Operand_ADDRESS_LL_Byte =
                                    NEW_DASM[b].Operand_ADDRESS_Value.Substring(2);
                            }
                        }
                        b++;
                    }
                }
                n++;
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
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.same_line_addr", NEW_DASM[i].Current_Instruction_Memory_ADDRESS),
                                    LOCALIZATION_HELPER.GetString("mf.caption.addr_error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    return Syntax_Ok;
                }
            }
            foreach (var m in NEW_DASM)
            {
                if (!IGNORE_WARNINGS.Checked && Convert.ToInt32(m.Current_Instruction_Memory_ADDRESS, 16) < 1024)
                {
                    Syntax_Ok = false;
                    DialogResult result =
                        MessageBox.Show( LOCALIZATION_HELPER.GetString("mf.msg.small_line_addr", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                                        LOCALIZATION_HELPER.GetString("mf.caption.addr_warning"),
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning );

                    if (result == DialogResult.No)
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
                                ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                    ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(b) +
                                    ASSEMBLER_IMPORT_DOCUMENT.Lines[b].Length;

                                ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                            ASSEMBLER_IMPORT_DOCUMENT.Select();
                        }

                        return Syntax_Ok;
                    }
                }
                else if (!IGNORE_WARNINGS.Checked && Convert.ToInt32(m.Current_Instruction_Memory_ADDRESS, 16) > 24575)
                {
                    Syntax_Ok = false;
                    DialogResult result =
                        MessageBox.Show( LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_warn", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                                        LOCALIZATION_HELPER.GetString("mf.caption.addr_warning"),
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Warning );

                    if (result == DialogResult.No)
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
                                ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                    ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(b) +
                                    ASSEMBLER_IMPORT_DOCUMENT.Lines[b].Length;

                                ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                            ASSEMBLER_IMPORT_DOCUMENT.Select();
                        }

                        return Syntax_Ok;
                    }
                }
                else if (Convert.ToInt32(m.Next_Instruction_Memory_ADDRESS, 16) > RAM)
                {
                    Syntax_Ok = false;
                    DialogResult result =
                        MessageBox.Show( LOCALIZATION_HELPER.GetString("mf.msg.big_line_addr_err", m.Current_Instruction_Memory_ADDRESS, m.Label, m.Mnemonic, m.Operand),
                                        LOCALIZATION_HELPER.GetString("mf.caption.addr_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error );


                    b = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == ":START ADDRESS:" &&
                           Convert.ToInt32(e.Operand_ADDRESS_Value, 16) + BYTES > RAM)
                        {
                            //
                            // Postavi kursor na liniju sa greškom
                            //
                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(b) +
                                ASSEMBLER_IMPORT_DOCUMENT.Lines[b].Length;

                            ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                        ASSEMBLER_IMPORT_DOCUMENT.Select();
                    }

                    return Syntax_Ok;
                }
            }
            #endregion

            //
            // PROVERI POSTOJANJE MEMORIJSKE ADRESE INSTRUKCIJE
            //
            #region
            Syntax_Ok = true;
            foreach (var m in NEW_DASM)
            {
                if (m.Mnemonic != string.Empty && m.Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    Syntax_Ok = false;
                    foreach (var a in NEW_DASM)
                    {
                        if (a.Current_Instruction_Memory_ADDRESS == m.Operand_ADDRESS_Value)
                        {
                            Syntax_Ok = true;
                            break;
                        }
                    }

                    if (!Syntax_Ok && IGNORE_WARNINGS.Checked == false)
                    {
                        DialogResult result =
                            MessageBox.Show( LOCALIZATION_HELPER.GetString("mf.msg.op_addr_missing", m.Mnemonic, m.Operand),
                                            LOCALIZATION_HELPER.GetString("mf.caption.op_addr_warning"),
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Warning );

                        if (result == DialogResult.No)
                        {
                            b = 0;
                            foreach (var e in DASM)
                            {
                                if (e.Label == m.Label &&
                                   e.Mnemonic == m.Mnemonic &&
                                   e.Operand == m.Operand)
                                {
                                    //
                                    // Postavi kursor na liniju sa greškom
                                    //
                                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                        ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(b) +
                                        ASSEMBLER_IMPORT_DOCUMENT.Lines[b].Length;

                                    ASSEMBLER_IMPORT_DOCUMENT.Select();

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
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.branch_too_far", nd.Mnemonic, nd.Operand),
                                        LOCALIZATION_HELPER.GetString("mf.caption.op_addr_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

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
                                ASSEMBLER_IMPORT_DOCUMENT.SelectionStart =
                                    ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexFromLine(b) +
                                    ASSEMBLER_IMPORT_DOCUMENT.Lines[b].Length;

                                ASSEMBLER_IMPORT_DOCUMENT.Select();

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
        #endregion

        #region-   CREATE EXPORT DOCUMENTS   -
        void CREATE_DISASSEMBLER_DOCUMENT()
        {
            //
            // Obriši sadržaj tekstualnog polja disasemblera
            //
            DISASSEMBLER.Clear();

            //
            // Pomoćna tabela
            //
            string[] disassembler = new string[NEW_DASM.Length];

            int n = 0;
            foreach (var d in NEW_DASM)
            {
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
                                                    d.Operand_ADDRESS_LL_Byte
                                                   );
                }
                n++;
            }

            // Sortiraj disasemblirani kod po adresnim bajtovima linija
            Array.Sort(disassembler);

            //
            // Postavi tekst u polje disasemblera
            //
            DISASSEMBLER.Lines = disassembler;
        }

        void CREATE_BASIC_DOCUMENT()
        {
            //
            // Prvo kreiraj HEXDUMP dokument
            //
            CREATE_HEXDUMP_DOCUMENT();

            //
            // Obriši sadržaj tekstualnog polja BASIC
            //
            BASIC.Clear();

            //
            // RAZREŠAVANJE FOR NEXT PETLJE
            //

            // Broj FOR NEXT petlji
            int n = 1;

            int a1 = Convert.ToInt32( HEXDUMP.Lines[0].Substring( 0, 4 ), 16 );
            for (int i = 0; i < HEXDUMP.Lines.Length; i++)
            {
                int a2 = Convert.ToInt32( HEXDUMP.Lines[i].Substring( 0, 4 ), 16 );

                if ((a2 - a1) > 1)
                    n++;

                a1 = a2;
            }

            //
            // Dobij početnu i krajnju vrednost petlje
            //
            string[,] se = new string[n, 2];

            n = 0;

            a1 = Convert.ToInt32(HEXDUMP.Lines[0].Substring(0, 4), 16);

            se[n, 0] = a1.ToString();

            for (int i = 0; i < HEXDUMP.Lines.Length; i++)
            {
                int a2 = Convert.ToInt32( HEXDUMP.Lines[i].Substring( 0, 4 ), 16 );

                if ((a2 - a1) > 1)
                {
                    se[n, 1] = a1.ToString();
                    n++;
                    se[n, 0] = a2.ToString();
                }

                a1 = a2;
            }
            se[n, 1] = a1.ToString();
            n++;

            //
            // Programske linije BASIC FOR NEXT petlje
            //
            for (int i = 0; i < n; i++)
            {
                string bl0 = string.Empty;

                bl0 += "REM *********************\n";
                bl0 += "REM * Assembler program *\n";
                bl0 += "REM *********************";
                string bl1 = string.Empty;

                bl1 = "FOR I = " + se[i, 0] + " TO " + se[i, 1];

                string bl2 = string.Empty;

                bl2 = "READ X";

                string bl3 = string.Empty;

                bl3 = "POKE I,X";

                string bl4 = string.Empty;

                bl4 = "NEXT I";

                string bl = string.Empty;

                bl = bl0 + "\n" + bl1 + " \n" + bl2 + "\n" + bl3 + "\n" + bl4;

                BASIC.Text += bl + "\n";
            }
            n++;

            //
            // Postavi poziv potprograma ako postoji adresa :START:
            //
            if (Start != null && Start != string.Empty)
            {
                string bl0 = string.Empty;

                bl0 += "REM *********************\n";
                bl0 += "REM *   Start program   *\n";
                bl0 += "REM *********************";


                string bl1 = string.Empty;

                bl1 = "LNK ";

                bl1 += Convert.ToInt32(Start, 16).ToString();

                string bl2 = string.Empty;

                bl2 = "END";

                string bl3 = string.Empty;

                bl3 += "REM *********************\n";
                bl3 += "REM *        DATA       *\n";
                bl3 += "REM *********************";

                BASIC.Text += bl0 + "\n" + bl1 + "\n" + bl2 + "\n" + bl3 + "\n";


            }

            //
            // Dobij vrednosti DATA
            //
            string DATA = string.Empty;
            for (int i = 0; i < HEXDUMP.Lines.Length; i++)
            {
                if (i % 5 == 0)
                    DATA += "*";

                DATA += HEXDUMP.Lines[i].Substring(5, 2);
            }
            DATA = DATA.TrimStart('*');

            //
            // Programske linije BASIC DATA
            //
            string[] D = DATA.Split( '*' );

            foreach (var d in D)
            {

                string bl = string.Empty;

                bl = "DATA ";

                string b = d;
                while (b != string.Empty)
                {
                    bl += Convert.ToInt32(b.Substring(0, 2), 16).ToString();

                    bl += ",";

                    b = b.Remove(0, 2);
                }

                BASIC.Text += bl.TrimEnd(',') + "\n";
            }

            BASIC.Lines = BASIC.Text.Trim().Split('\n');

            if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
            {
                n = (int)ASSEMBLER_FIRST_LINE_NUMBER.Value;
                a1 = (int)ASSEMBLER_STEP.Value;

                TextBox B = new TextBox();

                n -= a1;
                foreach (var l in BASIC.Lines)
                {
                    n += a1;
                    if (n < 64000)
                    {
                        B.Text += n.ToString();
                        B.Text += " ";
                        B.Text += l;
                        B.Text += "\n";
                    }
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.line_num_error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        break;
                    }
                }

                BASIC.Clear();
                BASIC.Lines = B.Text.Trim().Split('\n');

                B.Dispose();
            }
        }

        void CREATE_HEXDUMP_DOCUMENT()
        {
            //
            // Obriši sadržaj tekstualnog polja HEXDUMP
            //
            HEXDUMP.Clear();

            //
            // Izračunaj ukupan broj bajtova instrukcija
            //
            int n = 0;
            foreach (var d in NEW_DASM)
            {
                n += int.Parse(d.Number_Of_Bytes);
            }
            // Pomoćna tabela
            //
            string[] hexdump = new string[n];

            n = 0;
            foreach (var d in NEW_DASM)
            {
                if (d.Mnemonic != string.Empty)
                {
                    hexdump[n] = d.Current_Instruction_Memory_ADDRESS + " " + d.Mnemonic_Opcode;
                    n++;

                    if (d.Operand_ADDRESS_LL_Byte != string.Empty)
                    {
                        int a1 = Convert.ToInt32( d.Current_Instruction_Memory_ADDRESS, 16 );
                        a1 = a1 + 1;

                        hexdump[n] = a1.ToString("X4") + " " + d.Operand_ADDRESS_LL_Byte;
                        n++;

                        if (d.Operand_ADDRESS_HH_Byte != string.Empty)
                        {
                            int a2 = Convert.ToInt32( d.Current_Instruction_Memory_ADDRESS, 16 );
                            a2 = a2 + 2;

                            hexdump[n] = a2.ToString("X4") + " " + d.Operand_ADDRESS_HH_Byte;
                            n++;
                        }
                    }
                }
                else if (d.Operand_ADDRESS_LL_Byte != string.Empty)
                {
                    hexdump[n] = d.Current_Instruction_Memory_ADDRESS + " " + d.Operand_ADDRESS_LL_Byte;
                    n++;
                }
            }

            // Sortiraj disasemblirani kod po adresnim bajtovima linija
            Array.Sort(hexdump);

            //
            // Postavi tekst u polje HEXDUMP
            //
            HEXDUMP.Lines = hexdump;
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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO DISASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "disassembler.txt";
                SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.dasm");
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_dasm");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (ASSEMBLER_BASIC_BUTTON.Checked)
            {
                if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "basic.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump");
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                File.WriteAllLines(SAVE_DIALOG.FileName, ASSEMBLER_EXPORT_DOCUMENT.Lines, YUSCII);
            }
        }

        void SAVE_ASSEMBLER_DOCUMENTClick(object sender, EventArgs e)
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
            SAVE_DIALOG.FileName = "Select document";
            SAVE_DIALOG.DefaultExt = "assembler.txt";
            SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_txt");
            SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK && ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                // Zameni YUSCII karaktere
                string Text = ASSEMBLER_IMPORT_DOCUMENT.Text.
                    Replace( "^", "`" ).
                    Replace( "Ć", "\\" ).
                    Replace( "ć", "|" ).
                    Replace( "Č", "[" ).
                    Replace( "č", "{" ).
                    Replace( "Đ", "]" ).
                    Replace( "đ", "}" ).
                    Replace( "Š", "^" ).
                    Replace( "š", "~" ).
                    Replace( "Ž", "_" ).
                    Replace( "ž", "\u007f" );

                File.WriteAllText(SAVE_DIALOG.FileName, Text, YUSCII);
            }
            else if (result == DialogResult.OK)
            {
                File.WriteAllLines(SAVE_DIALOG.FileName, ASSEMBLER_IMPORT_DOCUMENT.Lines, Encoding.UTF8);
            }
        }

        void LOAD_ASSEMBLER_DOCUMENTClick(object sender, EventArgs e)
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );


            LOAD_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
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
                Text = Text.
                    Replace("\\", "Ć").
                    Replace("|", "ć").
                    Replace("[", "Č").
                    Replace("{", "č").
                    Replace("]", "Đ").
                    Replace("}", "đ").
                    Replace("^", "Š").
                    Replace("`", "^").
                    Replace("~", "š").
                    Replace("_", "Ž").
                    Replace("\u007f", "ž");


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

                    if (HEXDUMP.Text != string.Empty && HEXDUMP.Lines.Length <= RAM)
                        CREATE_ASSEMBLER_TAP();
                }
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked && HEXDUMP.Lines.Length <= RAM)
            {
                bool OK = HEXDUMP_UPDATE();

                if (OK && HEXDUMP.Text != string.Empty)
                    CREATE_ASSEMBLER_TAP();
            }
            else if (ASSEMBLER_BASIC_BUTTON.Checked && BASIC.Text.Length <= RAM)
            {
                bool OK = BASIC_UPDATE();

                if (OK && BASIC.Text != string.Empty)
                    CREATE_BASIC_TAP();
            }
        }

        void CREATE_ASSEMBLER_TAP()
        {

            if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else
            {

                bool OK = false;


                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
                SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
                SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Putanja foldera
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // Naziv fajla
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Assembler_Program_Name = File_Name;

                        //
                        // Primeni ORAO YUSCII kodnu tabelu
                        // zamena karaktera
                        //
                        Assembler_Program_Name = Assembler_Program_Name.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Assembler_Program_Name.Length < 11)
                        {
                            // Dopuni naziv fajla do deset karaktera
                            while (Assembler_Program_Name.Length < 10)
                            {
                                Assembler_Program_Name += " ";
                            }

                            //
                            // Ako naziv fajla sadrži neki od znakova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // Zamena karaktera
                            //
                            File_Name = File_Name.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                            string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                            File_Path = Folder + File_Name + ".assembler.tap";

                            File.WriteAllText(File_Path, TAP, YUSCII);

                            OK = true;

                            SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
                    }
                }
            }
        }

        void CREATE_BASIC_TAP()
        {
            if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap");
                SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_bas_tap");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Putanja foldera
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // Naziv fajla
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Primeni ORAO YUSCII kodnu tabelu
                        // zamena karaktera
                        //
                        Basic_Program_Name = Basic_Program_Name.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Dopuni naziv fajla do deset karaktera
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // Ako naziv fajla sadrži neki od znakova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // Zamena karaktera
                            //
                            File_Name = File_Name.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            BASIC_TAP Create = new BASIC_TAP();

                            string TAP = Create.TAP( BASIC.Text, Basic_Program_Name );

                            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                            File_Path = Folder + File_Name + ".basic.tap";

                            File.WriteAllText(File_Path, TAP, YUSCII);

                            OK = true;

                            SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
                    }
                }
            }
        }
        #endregion
        #endregion

        //
        //
        //
        #region-   BASIC   -
        #region-   SET BASIC PROGRAM LINE NUMBERS   -
        bool Numeriši_Osnovni_Dokument()
        {
            bool OK = true;

            int n = (int)Broj_Prve_Linije.Value;
            int k = (int)Korak.Value;

            int l = 0;

            string[,] labela;

            int r = 0;

            int i = 0;
            int j = 0;

            TextBox Kopija_Izvornog_programa = new TextBox();


            // Ukloni blanko sa početka i kraja linije
            // Kopiraj Izvorni Program, bez praznih redova
            // Izbroj labele na početku reda
            foreach (var element in Izvorni_Program.Lines)
            {
                string linija = element.Trim();
                if (linija != string.Empty)
                {
                    Kopija_Izvornog_programa.Text += linija + "\n";
                    if (linija.StartsWith(":") &&
                       linija.Length > 1 &&
                       !linija.StartsWith("::") &&
                       linija.TrimStart(':').Contains(":"))
                    {
                        r++;
                    }
                }
            }

            Kopija_Izvornog_programa.Text =
                Kopija_Izvornog_programa.Text.TrimEnd('\n');

            l = Kopija_Izvornog_programa.Lines.Length;

            string[] kopija = Kopija_Izvornog_programa.Lines;

            Kopija_Izvornog_programa.Dispose();

            // Popiši labele na početku linija
            labela = new string[r, 3];
            r = 0;

            for (i = 0; i < l; i++)
            {
                if (kopija[i].StartsWith(":") &&
                   kopija[i].Length > 1 &&
                   !kopija[i].StartsWith("::") &&
                   kopija[i].TrimStart(':').Contains(":"))
                {
                    labela[r, 0] += kopija[i][0].ToString();
                    kopija[i] = kopija[i].Remove(0, 1);
                    while (kopija[i][0] != ':')
                    {
                        labela[r, 0] += kopija[i][0].ToString();
                        kopija[i] = kopija[i].Remove(0, 1);
                    }

                    labela[r, 0] += kopija[i][0].ToString();
                    kopija[i] = kopija[i].Remove(0, 1);
                    kopija[i] = kopija[i].TrimStart();

                    labela[r, 1] = (n + (i * k)).ToString();

                    labela[r, 2] = string.Empty;

                    r++;
                }
            }


            //
            // Proveri duplikate labela
            //
            OK = true;
            for (i = 0; i < r - 1; i++)
            {
                int c = 0;
                for (j = i + 1; j < r; j++)
                {
                    if (labela[i, 0] == labela[j, 0])
                    {
                        c = 1;
                        break;
                    }

                }

                if (c > 0)
                {
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.bas_dup_label", labela[i, 0]),
                                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                    OK = !OK;
                    return OK;
                }
            }


            //
            // Numeriši linije
            //
            for (i = 0; i < l; i++)
            {
                if (kopija[i] != string.Empty)
                {
                    int bl = n + (i * k);
                    if (bl < 64000)
                        kopija[i] = kopija[i].Insert(0, (n + (i * k)).ToString() + " ");
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                        OK = !OK;
                        return OK;
                    }
                }
            }

            //
            // Zameni labele u GOSUB, GOTO i THEN naredbama
            //
            // Proveri postojanje labele u programskom kodu
            //
            for (i = 0; i < l; i++)
            {
                if (kopija[i].Contains("GOSUB") ||
                   kopija[i].Contains("GOTO") ||
                   kopija[i].Contains("THEN"))
                {
                    for (j = 0; j < r; j++)
                    {
                        if (kopija[i].Contains(labela[j, 0]))
                        {
                            kopija[i] = kopija[i].Replace(labela[j, 0], labela[j, 1]);
                            labela[j, 2] = "ok";
                        }
                    }
                }
            }

            Numerisani_Program.Lines = kopija;

            //
            // Proveri postojanje neupotrebljene labele
            //
            for (j = 0; j < r; j++)
            {
                if (labela[j, 2] == string.Empty)
                {
                    MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.bas_unused_label", labela[j, 0]),
                                    LOCALIZATION_HELPER.GetString("mf.caption.warning"),
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                }
            }

            return OK;
        }

        bool Kopiraj_Osnovni_Dokument()
        {
            bool OK = true;

            // Kopiraj Izvorni Program, bez praznih redova
            TextBox Kopija_Izvornog_programa = new TextBox();
            foreach (var element in Izvorni_Program.Lines)
            {
                string linija = element.Trim();
                if (linija != string.Empty)
                {
                    Kopija_Izvornog_programa.Text += linija + "\n";
                }
            }

            Numerisani_Program.Lines = Kopija_Izvornog_programa.Lines;

            Kopija_Izvornog_programa.Dispose();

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
            string kopija = string.Empty;
            bool c = true;

            foreach (var n in Numerisani_Program.Text)
            {
                if (n == '"')
                    c = !c;

                if (c && n != ' ')
                    kopija += n;
                else if (!c)
                    kopija += n;
            }

            Numerisani_Program.Clear();

            Numerisani_Program.Text = kopija;
        }

        void Erase_REM()
        {
            string[] D = new string[1] { "REM" };

            string kopija = string.Empty;

            foreach (var l in Numerisani_Program.Lines)
            {
                string[] L = l.Split( D, StringSplitOptions.None );

                if (L.Length > 1)
                    kopija += L[0] + ":\n";
                else
                    kopija += l + "\n";
            }

            kopija = kopija.TrimEnd('\n');

            Numerisani_Program.Clear();

            Numerisani_Program.Lines = kopija.Split('\n');
        }
        #endregion

        #region -   I/O  methods  -
        void Učitaj_Osnovni_Dokument()
        {
            Učitaj_Dokument_Dijalog.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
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
            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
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
            Učitaj_Dokument_Dijalog.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
            Učitaj_Dokument_Dijalog.FileName = "";
            Učitaj_Dokument_Dijalog.DefaultExt = ".txt";
            Učitaj_Dokument_Dijalog.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_import_num");
            Učitaj_Dokument_Dijalog.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.bas_import_num");
            Učitaj_Dokument_Dijalog.Multiselect = false;
            Učitaj_Dokument_Dijalog.SupportMultiDottedExtensions = true;
            Učitaj_Dokument_Dijalog.RestoreDirectory = true;

            if (Učitaj_Dokument_Dijalog.ShowDialog() != DialogResult.OK)
                return;

            string[] rawLines = File.ReadAllLines(Učitaj_Dokument_Dijalog.FileName);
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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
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
                    TextBox Kopija_Dokumenta_YUSCII = new TextBox();
                    Kopija_Dokumenta_YUSCII.Text = Numerisani_Program.Text.
                        Replace("^", "`").
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    File.WriteAllLines(Putanja_Dokumenta, Kopija_Dokumenta_YUSCII.Lines, YUSCII);
                    Kopija_Dokumenta_YUSCII.Dispose();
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
                Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                /* YU ASCII za ORAO
				 * [ { ] } \ | ^ ~ _ 
				 * Č č Đ đ Ć ć Š š Ž ž
				 */
                TextBox Kopija_Dokumenta_YUSCII = new TextBox();
                Kopija_Dokumenta_YUSCII.Text = Numerisani_Program.Text.
                    Replace("^", "`").
                    Replace("Ć", "\\").
                    Replace("ć", "|").
                    Replace("Č", "[").
                    Replace("č", "{").
                    Replace("Đ", "]").
                    Replace("đ", "}").
                    Replace("Š", "^").
                    Replace("š", "~").
                    Replace("Ž", "_").
                    Replace("ž", "\u007f");

                //
                // Snimi osnovni i finalni basic dokument
                //
                #region
                SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TEMP";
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
                    File.WriteAllLines(Putanja_Dokumenta + ".basic.txt", Kopija_Dokumenta_YUSCII.Lines, YUSCII);
                }
                #endregion

                //
                // Kreiraj i snimi TAP dokument
                //
                #region
                SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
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

                        // Putanja fascikle
                        string[] ND = Putanja_Dokumenta.Split( '\\' );
                        string Fascikla = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Fascikla += ND[i] + "\\";
                        }

                        // Naziv dokumenta
                        string Naziv_Dokumenta = Putanja_Dokumenta.Replace( Fascikla, "" );
                        ND = Naziv_Dokumenta.Split('.');
                        Naziv_Dokumenta = ND[0];

                        string Naziv_Programa = Naziv_Dokumenta;

                        //
                        // Promeni slova
                        //
                        Naziv_Programa = Naziv_Programa.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Naziv_Programa.Length < 11)
                        {
                            // Dopuni naziv programa do deset karaktera
                            while (Naziv_Programa.Length < 10)
                            {
                                Naziv_Programa += " ";
                            }

                            //
                            // Ukoliko naziv dokumenta sadrži neko od slova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // izvrši zamenu
                            //
                            Naziv_Dokumenta = Naziv_Dokumenta.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            BASIC_TAP Create = new BASIC_TAP();

                            string TAP = Create.TAP( Kopija_Dokumenta_YUSCII.Text, Naziv_Programa );

                            Kopija_Dokumenta_YUSCII.Dispose();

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

                            if (Ukloni_Space_Karaktere.Checked)
                                Erase_Space_Characters();

                            if (Ukloni_REM_Komentare.Checked)
                                Erase_REM();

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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );
            if (IMAGE_BASIC_BUTTON.Checked)
            {
                if (IMAGE_SET_LINE_NUMBERS.Checked)
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "basic.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (IMAGE_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump");
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (IMAGE_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                UPDATE_IMAGE_EXPORT_DOCUMENT();

                File.WriteAllLines(SAVE_DIALOG.FileName, IMAGE_EXPORT_DOCUMENT.Lines, YUSCII);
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
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap");
                SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_bas_tap");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Putanja foldera
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // Naziv fajla
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Primeni ORAO YUSCII kodnu tabelu
                        // zamena karaktera
                        //
                        Basic_Program_Name = Basic_Program_Name.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Dopuni naziv fajla do deset karaktera
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // Ako naziv fajla sadrži neki od znakova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // Zamena karaktera
                            //
                            File_Name = File_Name.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            BASIC_TAP Create = new BASIC_TAP();

                            UPDATE_IMAGE_EXPORT_DOCUMENT();

                            string TAP = Create.TAP( BASIC.Text, Basic_Program_Name );

                            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                            File_Path = Folder + File_Name + ".basic.tap";

                            File.WriteAllText(File_Path, TAP, YUSCII);

                            OK = true;

                            SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
                    }
                }
            }
        }

        void SAVE_IMAGE_HEXDUMP_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
        }

        void SAVE_IMAGE_ASSEMBLER_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        UPDATE_IMAGE_EXPORT_DOCUMENT();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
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

            // Pretvori u sive tonove (0..255)
            float[,] gray = new float[newH, newW];
            for (int y = 0; y < newH; y++)
            {
                for (int x = 0; x < newW; x++)
                {
                    Color c = scaled.GetPixel(x, y);
                    gray[y, x] = 0.299f * c.R + 0.587f * c.G + 0.114f * c.B;
                }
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
                    SET_BASIC_PROGRAM_LINE_NUMBERS();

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
                int Converted_Image_Start_ADDRESS =
                    Convert.ToInt32( IMAGE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text, 16 );

                IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Value =
                    Converted_Image_Start_ADDRESS;

                Image_Start_Address = IMAGE_ASSEMBLER_DECIMAL_ADDRESS.Text;
            }

            UPDATE_IMAGE_EXPORT_DOCUMENT();
        }
        #endregion

        #region-   SET BASIC PROGRAM LINE NUMBERS   -
        bool SET_BASIC_PROGRAM_LINE_NUMBERS()
        {
            bool ok = true;

            int n = (int)IMAGE_FIRST_LINE_NUMBER.Value;
            int k = (int)IMAGE_STEP.Value;

            int l = BASIC.Lines.Length;

            string[] copy = new string[l];

            string[,] label;
            int r = 0;

            int i = 0;
            int j = 0;

            // Ukloni blanko sa početka i kraja linije
            // Izbroj labele na početku reda
            for (i = 0; i < l; i++)
            {
                copy[i] = BASIC.Lines[i].Trim();
                if (copy[i].StartsWith(":"))
                    r++;
            }

            // Popiši labele na početku linija
            label = new string[r, 3];
            r = 0;

            for (i = 0; i < l; i++)
            {
                if (copy[i].StartsWith(":"))
                {
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    while (copy[i][0] != ':')
                    {
                        label[r, 0] += copy[i][0].ToString();
                        copy[i] = copy[i].Remove(0, 1);
                    }
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    copy[i] = copy[i].TrimStart();

                    label[r, 1] = (n + (i * k)).ToString();

                    label[r, 2] = string.Empty;

                    r++;
                }
            }

            //
            // Numeriši linije
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i] != string.Empty)
                {
                    int bl = n + (i * k);
                    if (bl < 64000)
                        copy[i] = copy[i].Insert(0, (n + (i * k)).ToString() + " ");
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                        ok = false;
                        return ok;
                    }
                }
            }

            //
            // Zameni labele u GOSUB, GOTO i THEN naredbama
            //
            // Proveri postojanje labele u programskom kodu
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i].Contains("GOSUB") ||
                   copy[i].Contains("GOTO") ||
                   copy[i].Contains("THEN"))
                {
                    for (j = 0; j < r; j++)
                    {
                        if (copy[i].Contains(label[j, 0]))
                        {
                            copy[i] = copy[i].Replace(label[j, 0], label[j, 1]);
                            label[j, 2] = "ok";
                        }
                    }
                }
            }

            BASIC.Clear();
            BASIC.Lines = copy;

            return ok;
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

        //
        //
        //
        #region-   SPRITE DESIGNER   -
        void Initialize_Sprite()
        {
            Sprite_Table = SPRITE.CreateGraphics();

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
            Sprite_Table.Clear(Sprite_Pencil_Rubber);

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
            int s_X = Sprite_start_X;
            int s_Y = Sprite_start_Y;

            int e_X = Sprite_end_X;
            int e_Y = Sprite_end_Y;

            int c = 0;

            switch (Sprite_Drawing_Option)
            {
                case "Point":
                    Sprite_Bits_E[s_X, s_Y] = 0;
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 0;
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 0;
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 0;
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 0;
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 0;
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    for (int x = s_X; x <= e_X; x++)
                    {
                        Sprite_Bits_E[x, s_Y] = 0;
                        Sprite_Bits_E[x, e_Y] = 0;
                    }
                    for (int y = s_Y + 1; y <= e_Y - 1; y++)
                    {
                        Sprite_Bits_E[s_X, y] = 0;
                        Sprite_Bits_E[e_X, y] = 0;
                    }

                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    Sprite_Bits_E[s_X, s_Y] = 0;
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }

        void UPDATE_SPRITE_BITS_E()
        {
            int s_X = Sprite_start_X;
            int s_Y = Sprite_start_Y;

            int e_X = Sprite_end_X;
            int e_Y = Sprite_end_Y;

            int c = 0;

            switch (Sprite_Drawing_Option)
            {
                case "Point":
                    Sprite_Bits_E[s_X, s_Y] = 1;
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 1;
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 1;
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 1;
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 1;
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 1;
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits_E[s_X, s_Y] = 1;
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    for (int x = s_X; x <= e_X; x++)
                    {
                        Sprite_Bits_E[x, s_Y] = 1;
                        Sprite_Bits_E[x, e_Y] = 1;
                    }
                    for (int y = s_Y + 1; y <= e_Y - 1; y++)
                    {
                        Sprite_Bits_E[s_X, y] = 1;
                        Sprite_Bits_E[e_X, y] = 1;
                    }

                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = 1;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    int[,] Sprite_Copy = new int[18, 18];
                    for (int x = 0; x < 18; x++)
                    {
                        for (int y = 0; y < 18; y++)
                        {
                            Sprite_Copy[x, y] = -1;
                        }
                    }
                    for (int x = 0; x < 16; x++)
                    {
                        for (int y = 0; y < 16; y++)
                        {
                            if (Sprite_Bits_E[x, y] == -1)
                                Sprite_Copy[x + 1, y + 1] = 0;
                        }
                    }
                    bool fill = true;
                    Sprite_Copy[s_X + 1, s_Y + 1] = 1;
                    while (fill)
                    {
                        fill = false;
                        for (int x = 1; x < 17; x++)
                        {
                            for (int y = 1; y < 17; y++)
                            {
                                if (Sprite_Copy[x, y] == 1)
                                {
                                    if (Sprite_Copy[x + 1, y] == 0)
                                    {
                                        Sprite_Copy[x + 1, y] = 1;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x, y + 1] == 0)
                                    {
                                        Sprite_Copy[x, y + 1] = 1;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x - 1, y] == 0)
                                    {
                                        Sprite_Copy[x - 1, y] = 1;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x, y - 1] == 0)
                                    {
                                        Sprite_Copy[x, y - 1] = 1;
                                        fill = true;
                                    }
                                }
                            }
                        }
                    }
                    for (int x = 1; x < 17; x++)
                    {
                        for (int y = 1; y < 17; y++)
                        {
                            if (Sprite_Copy[x, y] != 0)
                                Sprite_Bits_E[x - 1, y - 1] = 1;
                            else
                                Sprite_Bits_E[x - 1, y - 1] = -1;
                        }
                    }
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits_E[s_X, s_Y] = -1;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }

        void UPDATE_SPRITE_BITS()
        {
            int s_X = Sprite_start_X;
            int s_Y = Sprite_start_Y;

            int e_X = Sprite_end_X;
            int e_Y = Sprite_end_Y;

            int c = 0;

            switch (Sprite_Drawing_Option)
            {
                case "Point":
                    Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 16 && e_X + 1 < 17 && s_X != e_X + 1)
                            {
                                Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    if (s_X == e_X && s_Y == e_Y)
                    {
                        Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                    }
                    else if (e_X - s_X <= 1 && e_Y - s_Y <= 1)
                    {
                        for (int x = s_X; x <= e_X; x++)
                        {
                            for (int y = s_Y; y <= e_Y; y++)
                            {
                                Sprite_Bits[x, y] = -Sprite_Bits[x, y];
                            }
                        }
                    }
                    else
                    {
                        for (int x = s_X; x <= e_X; x++)
                        {
                            Sprite_Bits[x, s_Y] = -Sprite_Bits[x, s_Y];
                            Sprite_Bits[x, e_Y] = -Sprite_Bits[x, e_Y];
                        }
                        for (int y = s_Y + 1; y <= e_Y - 1; y++)
                        {
                            Sprite_Bits[s_X, y] = -Sprite_Bits[s_X, y];
                            Sprite_Bits[e_X, y] = -Sprite_Bits[e_X, y];
                        }
                    }
                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    int collor = Sprite_Bits[s_X, s_Y];
                    int[,] Sprite_Copy = new int[18, 18];

                    for (int x = 0; x < 16; x++)
                    {
                        for (int y = 0; y < 16; y++)
                        {
                            Sprite_Copy[x + 1, y + 1] = Sprite_Bits[x, y];
                        }
                    }
                    bool fill = true;
                    Sprite_Copy[s_X + 1, s_Y + 1] = 0;
                    while (fill)
                    {
                        fill = false;
                        for (int x = 1; x < 17; x++)
                        {
                            for (int y = 1; y < 17; y++)
                            {
                                if (Sprite_Copy[x, y] == 0)
                                {
                                    if (Sprite_Copy[x + 1, y] == collor)
                                    {
                                        Sprite_Copy[x + 1, y] = 0;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x, y + 1] == collor)
                                    {
                                        Sprite_Copy[x, y + 1] = 0;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x - 1, y] == collor)
                                    {
                                        Sprite_Copy[x - 1, y] = 0;
                                        fill = true;
                                    }
                                    if (Sprite_Copy[x, y - 1] == collor)
                                    {
                                        Sprite_Copy[x, y - 1] = 0;
                                        fill = true;
                                    }
                                }
                            }
                        }
                    }
                    for (int x = 1; x < 17; x++)
                    {
                        for (int y = 1; y < 17; y++)
                        {
                            if (Sprite_Copy[x, y] == 0)
                                Sprite_Bits[x - 1, y - 1] = -collor;
                            else
                                Sprite_Bits[x - 1, y - 1] = Sprite_Copy[x, y];
                        }
                    }
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Sprite_Bits[s_X, s_Y] = -Sprite_Bits[s_X, s_Y];
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }


        void REDRAW_SPRITE()
        {
            //
            // Iscrtaj mrežu
            //
            int x = 0;
            int y = 0;

            for (x = 0; x <= Sprite_Table_Width; x += 30)
            {
                Sprite_Table.DrawLine(Sprite_Pencil, x, y, x, Sprite_Table_Height);
            }

            x = 0;
            y = 0;
            for (y = 0; y <= Sprite_Table_Height; y += 30)
            {
                Sprite_Table.DrawLine(Sprite_Pencil, x, y, Sprite_Table_Width, y);
            }

            //
            // Iscrtaj bitove sprajta
            //
            x = 0;
            y = 0;
            for (x = 0; x < 16; x++)
            {
                for (y = 0; y < 16; y++)
                {
                    if (Sprite_Bits[x, y] == 1)
                        Sprite_Table.FillRectangle(Sprite_Brush,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                    else if (Sprite_Bits[x, y] == -1)
                        Sprite_Table.FillRectangle(Sprite_Rubber,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                    else if (Sprite_Bits[x, y] == 0)
                        Sprite_Table.FillRectangle(Sprite_Edges,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                }
            }
        }

        void SPRITEPaint(object sender, PaintEventArgs e)
        {
            REDRAW_SPRITE();
        }

        void UPDATE_SPRITE_PREVIEW_IMAGE()
        {
            for (int x = 0; x < 16; x++)
            {
                for (int y = 0; y < 16; y++)
                {
                    if (Sprite_Bits[x, y] == 1)
                        Sprite_Preview.SetPixel(x, y, Color.White);
                    else if (Sprite_Bits[x, y] == -1)
                        Sprite_Preview.SetPixel(x, y, Color.Black);
                }
            }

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
                    SET_BASIC_PROGRAM_LINE_NUMBERS_SPRITE();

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
            string Sprite_Bytes = string.Empty;
            string Bits = string.Empty;

            int x = 0;
            int y = 0;

            for (y = 0; y < 16; y++)
            {
                Bits = string.Empty;
                for (x = 0; x < 8; x++)
                {
                    if (Sprite_Bits[x, y] == 1)
                        Bits += "1";
                    else
                        Bits += "0";
                }
                Sprite_Bytes += Convert.ToInt32(Bits, 2) + ",";

                Bits = string.Empty;
                for (x = 8; x < 16; x++)
                {
                    if (Sprite_Bits[x, y] == 1)
                        Bits += "1";
                    else
                        Bits += "0";
                }
                Sprite_Bytes += Convert.ToInt32(Bits, 2) + ",";
            }

            Sprite_Bytes = Sprite_Bytes.TrimEnd(',');

            return Sprite_Bytes;
        }
        #endregion

        #region-   SET BASIC PROGRAM LINE NUMBERS   -
        bool SET_BASIC_PROGRAM_LINE_NUMBERS_SPRITE()
        {
            bool ok = true;

            int n = (int)SPRITE_FIRST_LINE_NUMBER.Value;
            int k = (int)SPRITE_STEP.Value;

            int l = BASIC.Lines.Length;

            string[] copy = new string[l];

            string[,] label;
            int r = 0;

            int i = 0;
            int j = 0;

            // Ukloni blanko sa početka i kraja linije
            // Izbroj labele na početku reda
            for (i = 0; i < l; i++)
            {
                copy[i] = BASIC.Lines[i].Trim();
                if (copy[i].StartsWith(":"))
                    r++;
            }

            // Popiši labele na početku linija
            label = new string[r, 3];
            r = 0;

            for (i = 0; i < l; i++)
            {
                if (copy[i].StartsWith(":"))
                {
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    while (copy[i][0] != ':')
                    {
                        label[r, 0] += copy[i][0].ToString();
                        copy[i] = copy[i].Remove(0, 1);
                    }
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    copy[i] = copy[i].TrimStart();

                    label[r, 1] = (n + (i * k)).ToString();

                    label[r, 2] = string.Empty;

                    r++;
                }
            }

            //
            // Numeriši linije
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i] != string.Empty)
                {
                    int bl = n + (i * k);
                    if (bl < 64000)
                        copy[i] = copy[i].Insert(0, (n + (i * k)).ToString() + " ");
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                        ok = false;
                        return ok;
                    }
                }
            }

            //
            // Zameni labele u GOSUB, GOTO i THEN naredbama
            //
            // Proveri postojanje labele u programskom kodu
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i].Contains("GOSUB") ||
                   copy[i].Contains("GOTO") ||
                   copy[i].Contains("THEN"))
                {
                    for (j = 0; j < r; j++)
                    {
                        if (copy[i].Contains(label[j, 0]))
                        {
                            copy[i] = copy[i].Replace(label[j, 0], label[j, 1]);
                            label[j, 2] = "ok";
                        }
                    }
                }
            }

            BASIC.Clear();
            BASIC.Lines = copy;

            return ok;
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
                int Converted_SPRITE_Start_ADDRESS =
                    Convert.ToInt32( SPRITE_ASSEMBLER_HEXADECIMAL_ADDRESS.Text, 16 );

                SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Value =
                    Converted_SPRITE_Start_ADDRESS;

                SPRITE_Start_Address = SPRITE_ASSEMBLER_DECIMAL_ADDRESS.Text;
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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );
            if (SPRITE_BASIC_BUTTON.Checked)
            {
                if (SPRITE_SET_LINE_NUMBERS.Checked)
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "basic.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (SPRITE_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump");
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (SPRITE_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                UPDATE_SPRITE_EXPORT_DOCUMENT();

                File.WriteAllLines(SAVE_DIALOG.FileName, SPRITE_EXPORT_DOCUMENT.Lines, YUSCII);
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
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap");
                SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_bas_tap");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Putanja foldera
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // Naziv fajla
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Primeni ORAO YUSCII kodnu tabelu
                        // zamena karaktera
                        //
                        Basic_Program_Name = Basic_Program_Name.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Dopuni naziv fajla do deset karaktera
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // Ako naziv fajla sadrži neki od znakova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // Zamena karaktera
                            //
                            File_Name = File_Name.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            BASIC_TAP Create = new BASIC_TAP();

                            UPDATE_SPRITE_EXPORT_DOCUMENT();

                            string TAP = Create.TAP( BASIC.Text, Basic_Program_Name );

                            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                            File_Path = Folder + File_Name + ".basic.tap";

                            File.WriteAllText(File_Path, TAP, YUSCII);

                            OK = true;

                            SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
                    }
                }
            }
        }

        void SAVE_SPRITE_HEXDUMP_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
        }

        void SAVE_SPRITE_ASSEMBLER_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        UPDATE_SPRITE_EXPORT_DOCUMENT();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
        }

        void SAVE_SPRITE()
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO SPRITES";
            SAVE_DIALOG.FileName = "Select document";
            SAVE_DIALOG.DefaultExt = "basic.txt";
            SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.sprite");
            SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_sprite");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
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

                File.WriteAllText(SAVE_DIALOG.FileName, Sprite_Bytes, YUSCII);
            }

        }

        void LOAD_SPRITE()
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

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
                Bitmap Import = new Bitmap( LOAD_DIALOG.FileName );


                for (int x = 0; x < 16; x++)
                {
                    for (int y = 0; y < 16; y++)
                    {
                        if (Import.GetPixel(x, y).GetBrightness() == 1.0f)
                            Sprite_Bits[x, y] = 1;
                        else
                            Sprite_Bits[x, y] = -1;
                    }
                }

                REDRAW_SPRITE();
                UPDATE_SPRITE_PREVIEW_IMAGE();

                UPDATE_SPRITE_EXPORT_DOCUMENT();
            }
        }

        #endregion

        #endregion

        //
        //
        //
        #region-   FONT DESIGNER   -
        void Initialize_Letter()
        {
            Letter_Table = LETTER.CreateGraphics();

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
            Letter_Table.Clear(Letter_Pencil_Rubber);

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
            //
            // 
            //
            int x = 0;
            int y = 0;

            for (y = 0; y < 256; y++)
            {
                for (x = 0; x < 8; x++)
                {
                    if (Font_Bits[x, y] == 1)
                        Font_Preview.SetPixel(x, y, Color.White);
                    else
                        Font_Preview.SetPixel(x, y, Color.Black);
                }
            }

            Bitmap b = new Bitmap( 256, 8 );

            int i = 0;
            int j = 0;
            int n = 0;
            for (y = 0; y < 256; y++)
            {
                for (x = 0; x < 8; x++)
                {
                    if (Font_Bits[x, y] == 1)
                        b.SetPixel(i, j, Color.White);
                    else
                        b.SetPixel(i, j, Color.Black);

                    i++;
                }
                j++;
                i = n;
                if (j == 8)
                {
                    j = 0;
                    n = n + 8;
                    i = n;
                }
            }

            FONT_LETTERS.Image = b;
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
            int s_X = Letter_start_X;
            int s_Y = Letter_start_Y;

            int e_X = Letter_end_X;
            int e_Y = Letter_end_Y;

            int c = 0;

            switch (Letter_Drawing_Option)
            {
                case "Point":
                    Letter_Bits_E[s_X, s_Y] = 0;
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 0;
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 0;
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 0;
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 0;
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 0;
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    for (int x = s_X; x <= e_X; x++)
                    {
                        Letter_Bits_E[x, s_Y] = 0;
                        Letter_Bits_E[x, e_Y] = 0;
                    }
                    for (int y = s_Y + 1; y <= e_Y - 1; y++)
                    {
                        Letter_Bits_E[s_X, y] = 0;
                        Letter_Bits_E[e_X, y] = 0;
                    }

                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    Letter_Bits_E[s_X, s_Y] = 0;
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 0;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }

        void UPDATE_LETTER_BITS_E()
        {
            int s_X = Letter_start_X;
            int s_Y = Letter_start_Y;

            int e_X = Letter_end_X;
            int e_Y = Letter_end_Y;

            int c = 0;

            switch (Letter_Drawing_Option)
            {
                case "Point":
                    Letter_Bits_E[s_X, s_Y] = 1;
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 1;
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 1;
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 1;
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 1;
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 1;
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits_E[s_X, s_Y] = 1;
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    for (int x = s_X; x <= e_X; x++)
                    {
                        Letter_Bits_E[x, s_Y] = 1;
                        Letter_Bits_E[x, e_Y] = 1;
                    }
                    for (int y = s_Y + 1; y <= e_Y - 1; y++)
                    {
                        Letter_Bits_E[s_X, y] = 1;
                        Letter_Bits_E[e_X, y] = 1;
                    }

                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = 1;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    int[,] Letter_Copy = new int[10, 10];
                    for (int x = 0; x < 10; x++)
                    {
                        for (int y = 0; y < 10; y++)
                        {
                            Letter_Copy[x, y] = -1;
                        }
                    }
                    for (int x = 0; x < 8; x++)
                    {
                        for (int y = 0; y < 8; y++)
                        {
                            if (Letter_Bits_E[x, y] == -1)
                                Letter_Copy[x + 1, y + 1] = 0;
                        }
                    }
                    bool fill = true;
                    Letter_Copy[s_X + 1, s_Y + 1] = 1;
                    while (fill)
                    {
                        fill = false;
                        for (int x = 1; x < 9; x++)
                        {
                            for (int y = 1; y < 9; y++)
                            {
                                if (Letter_Copy[x, y] == 1)
                                {
                                    if (Letter_Copy[x + 1, y] == 0)
                                    {
                                        Letter_Copy[x + 1, y] = 1;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x, y + 1] == 0)
                                    {
                                        Letter_Copy[x, y + 1] = 1;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x - 1, y] == 0)
                                    {
                                        Letter_Copy[x - 1, y] = 1;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x, y - 1] == 0)
                                    {
                                        Letter_Copy[x, y - 1] = 1;
                                        fill = true;
                                    }
                                }
                            }
                        }
                    }
                    for (int x = 1; x < 9; x++)
                    {
                        for (int y = 1; y < 9; y++)
                        {
                            if (Letter_Copy[x, y] != 0)
                                Letter_Bits_E[x - 1, y - 1] = 1;
                            else
                                Letter_Bits_E[x - 1, y - 1] = -1;
                        }
                    }
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits_E[s_X, s_Y] = -1;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }

        void UPDATE_LETTER_BITS()
        {
            int s_X = Letter_start_X;
            int s_Y = Letter_start_Y;

            int e_X = Letter_end_X;
            int e_Y = Letter_end_Y;

            int c = 0;

            switch (Letter_Drawing_Option)
            {
                case "Point":
                    Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                    break;
                case "Line":
                    if (s_X == e_X)
                    {
                        if (s_Y > e_Y)
                        {
                            c = e_Y;
                            e_Y = s_Y;
                            s_Y = c;
                        }
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                            s_Y++;
                        }
                    }
                    else if (s_Y == e_Y)
                    {
                        if (s_X > e_X)
                        {
                            c = e_X;
                            e_X = s_X;
                            s_X = c;
                        }
                        while (s_X != e_X + 1)
                        {
                            Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                            s_X++;
                        }
                    }
                    else
                    {
                        if (s_X > e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                                s_X--;
                                s_Y--;
                            }
                        }
                        else if (s_X > e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X - 1 > -2 && s_X != e_X - 1)
                            {
                                Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                                s_X--;
                                s_Y++;
                            }
                        }
                        else if (s_X < e_X && s_Y > e_Y)
                        {
                            while (s_Y > -1 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                                s_X++;
                                s_Y--;
                            }
                        }
                        else if (s_X < e_X && s_Y < e_Y)
                        {
                            while (s_Y < 8 && e_X + 1 < 9 && s_X != e_X + 1)
                            {
                                Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                                s_X++;
                                s_Y++;
                            }
                        }
                    }
                    break;
                case "Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    if (s_X == e_X && s_Y == e_Y)
                    {
                        Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                    }
                    else if (e_X - s_X <= 1 && e_Y - s_Y <= 1)
                    {
                        for (int x = s_X; x <= e_X; x++)
                        {
                            for (int y = s_Y; y <= e_Y; y++)
                            {
                                Letter_Bits[x, y] = -Letter_Bits[x, y];
                            }
                        }
                    }
                    else
                    {
                        for (int x = s_X; x <= e_X; x++)
                        {
                            Letter_Bits[x, s_Y] = -Letter_Bits[x, s_Y];
                            Letter_Bits[x, e_Y] = -Letter_Bits[x, e_Y];
                        }
                        for (int y = s_Y + 1; y <= e_Y - 1; y++)
                        {
                            Letter_Bits[s_X, y] = -Letter_Bits[s_X, y];
                            Letter_Bits[e_X, y] = -Letter_Bits[e_X, y];
                        }
                    }
                    break;
                case "Filled Rectangle":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits[s_X, s_Y] = -Letter_Bits[s_X, s_Y];
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
                case "Fill Area":
                    int collor = Letter_Bits[s_X, s_Y];
                    int[,] Letter_Copy = new int[10, 10];

                    for (int x = 0; x < 8; x++)
                    {
                        for (int y = 0; y < 8; y++)
                        {
                            Letter_Copy[x + 1, y + 1] = Letter_Bits[x, y];
                        }
                    }
                    bool fill = true;
                    Letter_Copy[s_X + 1, s_Y + 1] = 0;
                    while (fill)
                    {
                        fill = false;
                        for (int x = 1; x < 9; x++)
                        {
                            for (int y = 1; y < 9; y++)
                            {
                                if (Letter_Copy[x, y] == 0)
                                {
                                    if (Letter_Copy[x + 1, y] == collor)
                                    {
                                        Letter_Copy[x + 1, y] = 0;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x, y + 1] == collor)
                                    {
                                        Letter_Copy[x, y + 1] = 0;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x - 1, y] == collor)
                                    {
                                        Letter_Copy[x - 1, y] = 0;
                                        fill = true;
                                    }
                                    if (Letter_Copy[x, y - 1] == collor)
                                    {
                                        Letter_Copy[x, y - 1] = 0;
                                        fill = true;
                                    }
                                }
                            }
                        }
                    }
                    for (int x = 1; x < 9; x++)
                    {
                        for (int y = 1; y < 9; y++)
                        {
                            if (Letter_Copy[x, y] == 0)
                                Letter_Bits[x - 1, y - 1] = -collor;
                            else
                                Letter_Bits[x - 1, y - 1] = Letter_Copy[x, y];
                        }
                    }
                    break;
                case "Rubber":
                    if (s_X > e_X)
                    {
                        c = e_X;
                        e_X = s_X;
                        s_X = c;
                    }
                    if (s_Y > e_Y)
                    {
                        c = e_Y;
                        e_Y = s_Y;
                        s_Y = c;
                    }
                    while (s_X != e_X + 1)
                    {
                        int y = s_Y;
                        while (s_Y != e_Y + 1)
                        {
                            Letter_Bits[s_X, s_Y] = -1;
                            s_Y++;
                        }
                        s_Y = y;
                        s_X++;
                    }
                    break;
            }
        }


        void REDRAW_LETTER()
        {
            //
            // Iscrtaj mrežu
            //
            int x = 0;
            int y = 0;

            for (x = 0; x <= Letter_Table_Width; x += 30)
            {
                Letter_Table.DrawLine(Letter_Pencil, x, y, x, Letter_Table_Height);
            }

            x = 0;
            y = 0;
            for (y = 0; y <= Letter_Table_Height; y += 30)
            {
                Letter_Table.DrawLine(Letter_Pencil, x, y, Letter_Table_Width, y);
            }

            //
            // Iscrtaj bitove fonta
            //
            x = 0;
            y = 0;
            for (x = 0; x < 8; x++)
            {
                for (y = 0; y < 8; y++)
                {
                    if (Letter_Bits[x, y] == 1)
                        Letter_Table.FillRectangle(Letter_Brush,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                    else if (Letter_Bits[x, y] == -1)
                        Letter_Table.FillRectangle(Letter_Rubber,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                    else if (Letter_Bits[x, y] == 0)
                        Letter_Table.FillRectangle(Letter_Edges,
                                                   x * 30 + 1,
                                                   y * 30 + 1,
                                                   29,
                                                   29);
                }
            }
        }

        void LETTERPaint(object sender, PaintEventArgs e)
        {
            REDRAW_LETTER();
        }

        void UPDATE_LETTER_PREVIEW_IMAGE()
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (Letter_Bits[x, y] == 1)
                        Letter_Preview.SetPixel(x, y, Color.White);
                    else
                        Letter_Preview.SetPixel(x, y, Color.Black);
                }
            }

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
                    SET_BASIC_PROGRAM_LINE_NUMBERS_FONT();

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
            string Font_Bytes = string.Empty;
            string Bits = string.Empty;

            int x = 0;
            int y = 0;

            //
            // Izračunaj bajt fonta iz bitova fonta
            // u obrnutom redosledu (ORAO numeracija bitova fonta)!
            //
            for (y = 0; y < 8; y++)
            {
                Bits = string.Empty;
                for (x = 0; x < 8; x++)
                {
                    if (Letter_Bits[x, y] == 1)
                        Bits = Bits.Insert(0, "1");
                    else
                        Bits = Bits.Insert(0, "0");
                    ;
                }
                Font_Bytes += Convert.ToInt32(Bits, 2) + ",";
            }

            Font_Bytes = Font_Bytes.TrimEnd(',');

            return Font_Bytes;
        }

        string COPY_FONT_BITS_TO_BYTES()
        {
            string Font_Bytes = string.Empty;

            string Bits = string.Empty;

            int x = 0;
            int y = 0;

            //
            // Izračunaj bajt fonta iz bitova fonta
            // u obrnutom redosledu (ORAO numeracija bitova fonta)!
            //
            for (y = 0; y < 256; y++)
            {
                Bits = string.Empty;

                for (x = 0; x < 8; x++)
                {
                    //
                    //	Veliko slovo
                    //
                    if (Font_Bits[x, y] == 1)
                        Bits = Bits.Insert(0, "1");
                    else
                        Bits = Bits.Insert(0, "0");

                }
                Font_Bytes += Convert.ToInt32(Bits, 2) + ",";
            }

            Font_Bytes = Font_Bytes.TrimEnd(',');

            return Font_Bytes;
        }
        #endregion

        #region-   SET BASIC PROGRAM LINE NUMBERS   -
        bool SET_BASIC_PROGRAM_LINE_NUMBERS_FONT()
        {
            bool ok = true;

            int n = (int)FONT_FIRST_LINE_NUMBER.Value;
            int k = (int)FONT_STEP.Value;

            int l = BASIC.Lines.Length;

            string[] copy = new string[l];

            string[,] label;
            int r = 0;

            int i = 0;
            int j = 0;

            // Ukloni blanko sa početka i kraja linije
            // Izbroj labele na početku reda
            for (i = 0; i < l; i++)
            {
                copy[i] = BASIC.Lines[i].Trim();
                if (copy[i].StartsWith(":"))
                    r++;
            }

            // Popiši labele na početku linija
            label = new string[r, 3];
            r = 0;

            for (i = 0; i < l; i++)
            {
                if (copy[i].StartsWith(":"))
                {
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    while (copy[i][0] != ':')
                    {
                        label[r, 0] += copy[i][0].ToString();
                        copy[i] = copy[i].Remove(0, 1);
                    }
                    label[r, 0] += copy[i][0].ToString();
                    copy[i] = copy[i].Remove(0, 1);
                    copy[i] = copy[i].TrimStart();

                    label[r, 1] = (n + (i * k)).ToString();

                    label[r, 2] = string.Empty;

                    r++;
                }
            }

            //
            // Numeriši linije
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i] != string.Empty)
                {
                    int bl = n + (i * k);
                    if (bl < 64000)
                        copy[i] = copy[i].Insert(0, (n + (i * k)).ToString() + " ");
                    else
                    {
                        MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.line_gt_63999"),
                                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);

                        ok = false;
                        return ok;
                    }
                }
            }

            //
            // Zameni labele u GOSUB, GOTO i THEN naredbama
            //
            // Proveri postojanje labele u programskom kodu
            //
            for (i = 0; i < l; i++)
            {
                if (copy[i].Contains("GOSUB") ||
                   copy[i].Contains("GOTO") ||
                   copy[i].Contains("THEN"))
                {
                    for (j = 0; j < r; j++)
                    {
                        if (copy[i].Contains(label[j, 0]))
                        {
                            copy[i] = copy[i].Replace(label[j, 0], label[j, 1]);
                            label[j, 2] = "ok";
                        }
                    }
                }
            }

            BASIC.Clear();
            BASIC.Lines = copy;

            return ok;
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
                int Converted_FONT_Start_ADDRESS =
                    Convert.ToInt32( FONT_ASSEMBLER_HEXADECIMAL_ADDRESS.Text, 16 );

                FONT_ASSEMBLER_DECIMAL_ADDRESS.Value =
                    Converted_FONT_Start_ADDRESS;

                FONT_Start_Address = FONT_ASSEMBLER_DECIMAL_ADDRESS.Text;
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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );
            if (FONT_BASIC_BUTTON.Checked)
            {
                if (FONT_SET_LINE_NUMBERS.Checked)
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "basic.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src");
                    SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src");
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (FONT_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump");
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (FONT_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                UPDATE_FONT_EXPORT_DOCUMENT();

                File.WriteAllLines(SAVE_DIALOG.FileName, FONT_EXPORT_DOCUMENT.Lines, YUSCII);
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
                MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                                LOCALIZATION_HELPER.GetString("mf.caption.error"),
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.bas_tap");
                SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_bas_tap");
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Putanja foldera
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // Naziv fajla
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Primeni ORAO YUSCII kodnu tabelu
                        // zamena karaktera
                        //
                        Basic_Program_Name = Basic_Program_Name.
                            Replace("Ć", "\\").
                            Replace("ć", "|").
                            Replace("Č", "[").
                            Replace("č", "{").
                            Replace("Đ", "]").
                            Replace("đ", "}").
                            Replace("Š", "^").
                            Replace("š", "~").
                            Replace("Ž", "_").
                            Replace("ž", "\u007f");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Dopuni naziv fajla do deset karaktera
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // Ako naziv fajla sadrži neki od znakova
                            // Š š Đ đ Č č Ć ć Ž ž
                            // Zamena karaktera
                            //
                            File_Name = File_Name.
                                Replace("Ć", "C").
                                Replace("ć", "c").
                                Replace("Č", "C").
                                Replace("č", "c").
                                Replace("Đ", "D").
                                Replace("đ", "d").
                                Replace("Š", "S").
                                Replace("š", "s").
                                Replace("Ž", "Z").
                                Replace("ž", "z");

                            BASIC_TAP Create = new BASIC_TAP();

                            UPDATE_FONT_EXPORT_DOCUMENT();

                            string TAP = Create.TAP( BASIC.Text, Basic_Program_Name );

                            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                            File_Path = Folder + File_Name + ".basic.tap";

                            File.WriteAllText(File_Path, TAP, YUSCII);

                            OK = true;

                            SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
                    }
                }
            }
        }

        void SAVE_FONT_HEXDUMP_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
        }

        void SAVE_FONT_ASSEMBLER_DOCUMENT()
        {
            bool OK = false;

            SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
            SAVE_TAP_DIALOG.FileName = "Select TAP document";
            SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");
            SAVE_TAP_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Putanja foldera
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // Naziv fajla
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Primeni ORAO YUSCII kodnu tabelu
                    // zamena karaktera
                    //
                    Assembler_Program_Name = Assembler_Program_Name.
                        Replace("Ć", "\\").
                        Replace("ć", "|").
                        Replace("Č", "[").
                        Replace("č", "{").
                        Replace("Đ", "]").
                        Replace("đ", "}").
                        Replace("Š", "^").
                        Replace("š", "~").
                        Replace("Ž", "_").
                        Replace("ž", "\u007f");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Dopuni naziv fajla do deset karaktera
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // Ako naziv fajla sadrži neki od znakova
                        // Š š Đ đ Č č Ć ć Ž ž
                        // Zamena karaktera
                        //
                        File_Name = File_Name.
                            Replace("Ć", "C").
                            Replace("ć", "c").
                            Replace("Č", "C").
                            Replace("č", "c").
                            Replace("Đ", "D").
                            Replace("đ", "d").
                            Replace("Š", "S").
                            Replace("š", "s").
                            Replace("Ž", "Z").
                            Replace("ž", "z");

                        ASSEMBLER_TAP Create = new ASSEMBLER_TAP();

                        UPDATE_FONT_EXPORT_DOCUMENT();

                        string TAP = Create.TAP( HEXDUMP.Lines, Assembler_Program_Name );

                        Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

                        File_Path = Folder + File_Name + ".assembler.tap";

                        File.WriteAllText(File_Path, TAP, YUSCII);

                        OK = true;

                        SAVE_TAP_DIALOG.FileName = "Select TAP document";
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
                    SAVE_TAP_DIALOG.FileName = "Select TAP document";
                }
            }
        }



        void SAVE_LETTER()
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO LETTERS";
            SAVE_DIALOG.FileName = "Select document";
            SAVE_DIALOG.DefaultExt = "letter.txt";
            SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.letter");
            SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_letter");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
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

                File.WriteAllText(SAVE_DIALOG.FileName, Letter_Bytes, YUSCII);
            }

        }

        void LOAD_LETTER()
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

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
                Bitmap Import = new Bitmap( LOAD_DIALOG.FileName );


                for (int x = 0; x < 8; x++)
                {
                    for (int y = 0; y < 8; y++)
                    {
                        if (Import.GetPixel(x, y).GetBrightness() == 1.0f)
                            Letter_Bits[x, y] = 1;
                        else
                            Letter_Bits[x, y] = -1;
                    }
                }

                UPDATE_LETTER_PREVIEW_IMAGE();

                REDRAW_LETTER();

                UPDATE_FONT_EXPORT_DOCUMENT();
            }
        }



        void FONT_I_O_LOAD_LETTERClick(object sender, EventArgs e)
        {
            if (Font_Letter_Counter < 32)
            {
                Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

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
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONTS";
            SAVE_DIALOG.FileName = "Select document";
            SAVE_DIALOG.DefaultExt = "font.txt";
            SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.dlg.filter.font");
            SAVE_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.dlg.title.save_font");
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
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

                File.WriteAllText(SAVE_DIALOG.FileName, Font_Bytes, YUSCII);
            }
        }

        void FONT_I_O_LOADClick(object sender, EventArgs e)
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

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
                Bitmap Import = new Bitmap( LOAD_DIALOG.FileName );

                int[] B = new int[256 * 8];
                int i = 0;
                for (int y = 0; y < 256; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        if (Import.GetPixel(x, y).GetBrightness() == 1.0f)
                            Font_Bits[x, y] = 1;
                        else
                            Font_Bits[x, y] = -1;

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

        //
        //
        //
        #region-   EMULATOR   -
        private void UploadActiveTabToEmulator(bool autoStart, bool enterBasic = false)
        {
            switch (GLAVNI_TAB.SelectedIndex)
            {
                case 0: // MOS_6502 ASEMBLER
                    RunAssemblerInEmulator(autoStart, enterBasic);
                    break;

                case 2: // UVOZ SLIKE
                    UPDATE_IMAGE_EXPORT_DOCUMENT();
                    if (IMAGE_BASIC_BUTTON.Checked)
                    {
                        UploadBasicFromExportBox(IMAGE_EXPORT_DOCUMENT.Text, IMAGE_SET_LINE_NUMBERS.Checked, autoStart);
                    }
                    else
                    {
                        UploadHexdumpToEmulator(execAddr: null, autoStart: false, enterBasic: false);
                    }
                    break;

                case 3: // DIZAJNER SPRAJTOVA
                    UPDATE_SPRITE_EXPORT_DOCUMENT();
                    if (SPRITE_BASIC_BUTTON.Checked)
                    {
                        UploadBasicFromExportBox(SPRITE_EXPORT_DOCUMENT.Text, SPRITE_SET_LINE_NUMBERS.Checked, autoStart);
                    }
                    else
                    {
                        UploadHexdumpToEmulator(execAddr: null, autoStart: false, enterBasic: false);
                    }
                    break;

                case 4: // DIZAJNER FONTA
                    UPDATE_FONT_EXPORT_DOCUMENT();
                    if (FONT_BASIC_BUTTON.Checked)
                    {
                        UploadBasicFromExportBox(FONT_EXPORT_DOCUMENT.Text, FONT_SET_LINE_NUMBERS.Checked, autoStart);
                    }
                    else
                    {
                        UploadHexdumpToEmulator(execAddr: null, autoStart: false, enterBasic: false);
                    }
                    break;
            }
        }

        private void UploadBasicFromExportBox(string basicText, bool lineNumbersSet, bool autoStart)
        {
            if (!lineNumbersSet)
            {
                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.emu_lines_req"),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(basicText))
                return;

            string yusciiText = ConvertToYuscii(basicText);
            GLAVNI_TAB.SelectedIndex = 5;
            EMULATOR_CONTROL.RunBasicCode(yusciiText, coldReset: true, autoStart: autoStart);
        }

        private void UploadHexdumpToEmulator(ushort? execAddr, bool autoStart, bool enterBasic)
        {
            if (HEXDUMP.Lines.Length == 0)
                return;

            var segments = new List<(ushort Address, byte[] Bytes)>();
            ushort segStart = 0;
            ushort prevAddr = 0;
            var segBytes = new List<byte>();

            foreach (string rawLine in HEXDUMP.Lines)
            {
                string line = rawLine.Trim();
                if (line.Length < 7)
                    continue;

                ushort addr = Convert.ToUInt16(line.Substring(0, 4), 16);
                byte val = Convert.ToByte(line.Substring(5, 2), 16);

                if (segBytes.Count == 0)
                {
                    segStart = addr;
                    segBytes.Add(val);
                }
                else if (addr == prevAddr + 1)
                {
                    segBytes.Add(val);
                }
                else
                {
                    segments.Add((segStart, segBytes.ToArray()));
                    segStart = addr;
                    segBytes.Clear();
                    segBytes.Add(val);
                }
                prevAddr = addr;
            }
            if (segBytes.Count > 0)
                segments.Add((segStart, segBytes.ToArray()));

            if (segments.Count == 0)
                return;

            ushort startAddress = execAddr ?? segments[0].Address;

            GLAVNI_TAB.SelectedIndex = 5;
            EMULATOR_CONTROL.RunMachineCode(segments, startAddress, coldReset: true, autoStart: autoStart, enterBasic: enterBasic);
        }

        private void RunAssemblerInEmulator(bool autoStart, bool enterBasic = false)
        {
            if (ASSEMBLER_BASIC_BUTTON.Checked)
            {
                if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        LOCALIZATION_HELPER.GetString("mf.msg.emu_lines_req"),
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (!BASIC_UPDATE() || string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text))
                    return;

                UploadBasicFromExportBox(ASSEMBLER_EXPORT_DOCUMENT.Text, ASSEMBLER_SET_LINE_NUMBERS.Checked, autoStart);
                return;
            }

            bool ok = ASSEMBLER_HEXDUMP_BUTTON.Checked
                ? HEXDUMP_UPDATE()
                : DISASSEMBLER_UPDATE();

            if (!ok)
                return;

            CREATE_HEXDUMP_DOCUMENT();

            ushort? execAddr = !string.IsNullOrEmpty(Start) && Start != "0"
                ? Convert.ToUInt16(Start, 16)
                : null;

            UploadHexdumpToEmulator(execAddr, autoStart: autoStart, enterBasic: enterBasic);
        }
        private void RunBasicInEmulator(bool autoStart)
        {
            if (BASIC_TAB.SelectedIndex == 0)
            {
                BASIC_TAB.SelectedIndex = 1; // automatski numeriše i proverava sintaksu
                if (BASIC_TAB.SelectedIndex != 1)
                    return;
            }

            if (string.IsNullOrWhiteSpace(Numerisani_Program.Text))
                return;

            string yusciiText = ConvertToYuscii(Numerisani_Program.Text);

            GLAVNI_TAB.SelectedIndex = 5;
            EMULATOR_CONTROL.RunBasicCode(yusciiText, coldReset: true, autoStart: autoStart);
        }

        private static string ConvertToYuscii(string text)
        {
            return text
                .Replace("^", "`")
                .Replace("Ć", "\\")
                .Replace("ć", "|")
                .Replace("Č", "[")
                .Replace("č", "{")
                .Replace("Đ", "]")
                .Replace("đ", "}")
                .Replace("Š", "^")
                .Replace("š", "~")
                .Replace("Ž", "_")
                .Replace("ž", "\u007f");
        }
        #endregion

        //
        //
        //
        #region-    GLAVNI TAB events   -
        void GLAVNI_TABSelecting(object sender, TabControlCancelEventArgs e)
        {
            if (GLAVNI_TAB.SelectedIndex == 0)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.assembler");
            }
            else if (GLAVNI_TAB.SelectedIndex == 1)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.basic");
            }
            else if (GLAVNI_TAB.SelectedIndex == 2)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.image");
            }
            else if (GLAVNI_TAB.SelectedIndex == 3)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.sprite");
            }
            else if (GLAVNI_TAB.SelectedIndex == 4)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.font");
            }
            else if (GLAVNI_TAB.SelectedIndex == 5)
            {
                this.Text = LOCALIZATION_HELPER.GetString("mf.win.emulator");
            }
        }

        void GLAVNI_TABSelectedIndexChanged(object sender, EventArgs e)
        {
            if (GLAVNI_TAB.SelectedIndex == 0)
            {
                ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                ASSEMBLER_IMPORT_DOCUMENT.Select();
            }
            if (GLAVNI_TAB.SelectedIndex == 1)
            {
                if (BASIC_TAB.SelectedIndex == 0)
                {
                    Izvorni_Program.SelectionStart = 0;
                    Izvorni_Program.Select();
                }
                else if (BASIC_TAB.SelectedIndex == 1)
                {
                    Numerisani_Program.SelectionStart = 0;
                    Numerisani_Program.Select();
                }
            }
            if (GLAVNI_TAB.SelectedIndex == 5)
            {
                EMULATOR_CONTROL.SetPaused(false);
                EMULATOR_CONTROL.FocusScreen();
            }
            else
            {
                EMULATOR_CONTROL.SetPaused(true);
            }
        }
        #endregion

        //
        //
        //
        #region-   CREATE WAV ARCHIVE   -
        private void CREATE_WAV_ARCHIVE_Click(object sender, EventArgs e)
        {
            try
            {
                if (sender == CREATE_WAV)
                {
                    ExportAssemblerTabToWav();
                }
                else if (sender == Kreiraj_WAV_Opcija)
                {
                    ExportBasicTabToWav();
                }
                else if (sender == toolStripMenuItem2)
                {
                    ExportImageTabToWav();
                }
                else if (sender == toolStripMenuItem3)
                {
                    ExportSpriteTabToWav();
                }
                else if (sender == toolStripMenuItem4)
                {
                    ExportFontTabToWav();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.wav_create_err", ex.Message),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ExportAssemblerTabToWav()
        {
            if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.yuscii_wav_req"),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (ASSEMBLER_BASIC_BUTTON.Checked)
            {
                if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_wav_req"),
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (!BASIC_UPDATE() || string.IsNullOrWhiteSpace(BASIC.Text))
                    return;

                SaveBasicTextAsWav(BASIC.Text, "Select BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                if (!HEXDUMP_UPDATE() || HEXDUMP.Lines.Length == 0)
                    return;

                SaveHexdumpAsWav(HEXDUMP.Lines, "Select ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void ExportBasicTabToWav()
        {
            if (!BASIC_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.yuscii_wav_req"),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Numeriši_Linije.Checked)
            {
                MessageBox.Show(
                    LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_wav_req"),
                    LOCALIZATION_HELPER.GetString("mf.caption.error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (!Numeriši_Osnovni_Dokument() || string.IsNullOrWhiteSpace(Numerisani_Program.Text))
                return;

            SaveBasicTextAsWav(Numerisani_Program.Text, "Izaberi BASIC WAV dokument", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
        }

        private void ExportImageTabToWav()
        {
            UPDATE_IMAGE_EXPORT_DOCUMENT();

            if (IMAGE_BASIC_BUTTON.Checked)
            {
                if (!IMAGE_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_wav_req"),
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SaveBasicTextAsWav(BASIC.Text, "Select IMAGE BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                SaveHexdumpAsWav(HEXDUMP.Lines, "Select IMAGE ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void ExportSpriteTabToWav()
        {
            UPDATE_SPRITE_EXPORT_DOCUMENT();

            if (SPRITE_BASIC_BUTTON.Checked)
            {
                if (!SPRITE_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_wav_req"),
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SaveBasicTextAsWav(BASIC.Text, "Select SPRITE BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                SaveHexdumpAsWav(HEXDUMP.Lines, "Select SPRITE ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void ExportFontTabToWav()
        {
            UPDATE_FONT_EXPORT_DOCUMENT();

            if (FONT_BASIC_BUTTON.Checked)
            {
                if (!FONT_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_wav_req"),
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                SaveBasicTextAsWav(BASIC.Text, "Select FONT BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                SaveHexdumpAsWav(HEXDUMP.Lines, "Select FONT ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void SaveBasicTextAsWav(string basicText, string title, string defaultExt, string filter)
        {
            if (string.IsNullOrWhiteSpace(basicText))
                return;

            using var dlg = new SaveFileDialog
            {
                InitialDirectory = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "ORAO WAV"))
                    ? Path.Combine(Directory.GetCurrentDirectory(), "ORAO WAV")
                    : Directory.GetCurrentDirectory(),
                FileName = "PROGRAM",
                DefaultExt = defaultExt,
                Filter = filter,
                Title = title,
                SupportMultiDottedExtensions = true,
                RestoreDirectory = true
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            string rawName = Path.GetFileName(dlg.FileName);
            int dotIdx = rawName.IndexOf('.');
            string progName = dotIdx > 0 ? rawName.Substring(0, dotIdx) : Path.GetFileNameWithoutExtension(dlg.FileName);

            ORAO_WAV_EXPORTER.ExportBasicToWav(basicText, progName, dlg.FileName);

            MessageBox.Show(
                LOCALIZATION_HELPER.GetString("mf.msg.wav_created", dlg.FileName),
                LOCALIZATION_HELPER.GetString("mf.caption.wav_exporter"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void SaveHexdumpAsWav(string[] hexdumpLines, string title, string defaultExt, string filter)
        {
            if (hexdumpLines == null || hexdumpLines.Length == 0)
                return;

            using var dlg = new SaveFileDialog
            {
                InitialDirectory = Directory.Exists(Path.Combine(Directory.GetCurrentDirectory(), "ORAO WAV"))
                    ? Path.Combine(Directory.GetCurrentDirectory(), "ORAO WAV")
                    : Directory.GetCurrentDirectory(),
                FileName = "PROGRAM",
                DefaultExt = defaultExt,
                Filter = filter,
                Title = title,
                SupportMultiDottedExtensions = true,
                RestoreDirectory = true
            };

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            string rawName = Path.GetFileName(dlg.FileName);
            int dotIdx = rawName.IndexOf('.');
            string progName = dotIdx > 0 ? rawName.Substring(0, dotIdx) : Path.GetFileNameWithoutExtension(dlg.FileName);

            ORAO_WAV_EXPORTER.ExportAssemblerToWav(hexdumpLines, progName, dlg.FileName);

            MessageBox.Show(
                LOCALIZATION_HELPER.GetString("mf.msg.wav_created", dlg.FileName),
                LOCALIZATION_HELPER.GetString("mf.caption.wav_exporter"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        #endregion


        private Dictionary<int, string> ValidateOraoAssemblerSyntax(string sourceText)
        {
            var errors = new Dictionary<int, string>();
            if (string.IsNullOrEmpty(sourceText))
                return errors;

            DISASSEMBLER check = new DISASSEMBLER();
            string[] lines = sourceText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                if (ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                {
                    line = line
                        .Replace("^", "`")
                        .Replace("Ć", "\\")
                        .Replace("ć", "|")
                        .Replace("Č", "[")
                        .Replace("č", "{")
                        .Replace("Đ", "]")
                        .Replace("đ", "}")
                        .Replace("Š", "^")
                        .Replace("š", "~")
                        .Replace("Ž", "_")
                        .Replace("ž", "\u007f");
                }

                string syntaxOk = check.Code_Syntax(line).Syntax_Ok;
                if (syntaxOk != " Syntax OK")
                {
                    errors[i] = syntaxOk.Trim();
                }
            }

            return errors;
        }


        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F10)
                return;

            string section = GLAVNI_TAB.SelectedIndex switch
            {
                0 => "assembler",
                1 => "basic",
                2 => "image-importer",
                3 => "sprite-designer",
                4 => "font-designer",
                5 => "emulator",
                _ => "intro"
            };

            string helpPath = Path.Combine(AppContext.BaseDirectory,
                                           "HELP",
                                           "ORAO BASKET — User Manual.html");

            if (!File.Exists(helpPath))
                return;

            string rawLang = LOCALIZATION_HELPER.CurrentLanguage ?? "en";

            string lang = rawLang.ToLowerInvariant() switch
            {
                "sr" => "sr-Latn",
                "sr-cyrl" => "sr-Cyrl",
                _ => rawLang.ToLowerInvariant()
            };

            string url = $"{new Uri(helpPath).AbsoluteUri}?lang={lang}#{section}";

            string redirect = Path.Combine(Path.GetTempPath(),
                                           "orao_help.html");

            File.WriteAllText(
                redirect,
                $"<meta http-equiv=\"refresh\" content=\"0;url={url}\">");

            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(redirect)
                {
                    UseShellExecute = true
                });

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

    }
}