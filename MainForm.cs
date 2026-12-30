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
/*****************************************
 * List Of Revisions                     *
 *****************************************
 * Major version 1.0 revision            *
 * Author : Perić Željko                 *
 * Date   : 11.12.2026                   *     
 * Updated to .NET 10                    *
 * Implemented OraoEmulatorControl       *
 * for ORAO emulator integration.        *
 * New version 2.0                       *
 *****************************************
 * Revizija komentara                    *
 * Author : Perić Željko with Gemini AI  *
 * Date   : 27.12.2026                   *
 * Svi komentari revidirani              *
 * na srpsku latinicu.                   *
 *****************************************/

using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.AUDIO;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.CORE.EDITOR;
using ORAO_BASKET.EMULATOR.Controls;
using ORAO_BASKET.HELPERS;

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
        private volatile bool _liveAsmUseYuscii;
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
        // Laki tekstualni bafer u memoriji (umesto skrivenih WinForms TextBox kontrola)
        //
        private sealed class TextBuffer
        {
            private string[] _lines = [];

            public string[] Lines
            {
                get => _lines;
                set => _lines = value ?? [];
            }

            public string Text
            {
                get => string.Join(Environment.NewLine, _lines);
                set => _lines = string.IsNullOrEmpty(value)
                    ? []
                    : value.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
            }

            public void Clear() => _lines = [];
        }

        //
        // Tekstualno polje asemblera
        //
        // Sadrži izvorni kod
        // asemblerskog programa
        //
        readonly TextBuffer ASSEMBLER = new TextBuffer();

        //
        // Tekstualno polje disasemblera
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        //
        readonly TextBuffer DISASSEMBLER = new TextBuffer();

        //
        // Tekstualno polje za BASIC
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        // predstavljen kao niz
        // heksadecimalnih bajtova instrukcija
        // konvertovanih u BASIC program
        //
        readonly TextBuffer BASIC = new TextBuffer();

        //
        // Tekstualno polje za heksadecimalni izvod (HEXDUMP)
        //
        // Sadrži disasemblirani i
        // sintaksno provereni asemblerski programski kod
        // predstavljen kao niz
        // heksadecimalnih bajtova instrukcija
        //
        readonly TextBuffer HEXDUMP = new TextBuffer();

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

        #region-   CONSTRUCTOR   -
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

            _liveAsmUseYuscii = ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked;
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.CheckedChanged += (_, _) =>
            {
                _liveAsmUseYuscii = ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked;
            };
            ASSEMBLER_IMPORT_DOCUMENT.ConfigureOraoAssembler(
                syntaxValidator: null,
                liveAnalyzer: (text, token) => ASSEMBLER_LIVE_ANALYZER.Analyze(text, _liveAsmUseYuscii, ignoreWarnings: false, token));
            ConfigureExportCodeEditor(IMAGE_EXPORT_DOCUMENT, IMAGE_ASSEMBLER_BUTTON.Checked, IMAGE_BASIC_BUTTON.Checked);
            ConfigureExportCodeEditor(SPRITE_EXPORT_DOCUMENT, SPRITE_ASSEMBLER_BUTTON.Checked, SPRITE_BASIC_BUTTON.Checked);
            ConfigureExportCodeEditor(FONT_EXPORT_DOCUMENT, FONT_ASSEMBLER_BUTTON.Checked, FONT_BASIC_BUTTON.Checked);
            ConfigureExportCodeEditor(ASSEMBLER_EXPORT_DOCUMENT, false, ASSEMBLER_BASIC_BUTTON.Checked);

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

        #endregion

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
            else if (IMAGE_CONVERSION_METHOD_LINE_ARRAY.Checked)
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
        #region-   EMULATOR   -
        private void UploadActiveTabToEmulator(bool autoStart, bool enterBasic = false)
        {
            switch (GLAVNI_TAB.SelectedIndex)
            {
                case 0: // MOS_6502 ASEMBLER
                    RunAssemblerInEmulator(autoStart, enterBasic);
                    break;

                case 2: // UVOZ SLIKE
                    if (!IMAGE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(IMAGE_EXPORT_DOCUMENT.Text))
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
                    if (!SPRITE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(SPRITE_EXPORT_DOCUMENT.Text))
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
                    if (!FONT_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(FONT_EXPORT_DOCUMENT.Text))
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

            string yusciiText = YUSCII_HELPER.ConvertToYuscii(basicText);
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

                if (string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text) && !BASIC_UPDATE())
                    return;
                if (string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text))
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

            string yusciiText = YUSCII_HELPER.ConvertToYuscii(Numerisani_Program.Text);

            GLAVNI_TAB.SelectedIndex = 5;
            EMULATOR_CONTROL.RunBasicCode(yusciiText, coldReset: true, autoStart: autoStart);
        }
        #endregion

        //
        //
        //
        #region-   SET BASIC PROGRAM LINE NUMBERS   -
        bool SET_BASIC_PROGRAM_LINE_NUMBERS(int firstLine, int step)
        {
            var numerator = new BASIC_LINE_NUMERATOR();
            BasicNumberingResult result = numerator.Numeriši_Sa_Proverom(
                BASIC.Lines,
                firstLine,
                step,
                stripEmptyLines: false,
                checkDuplicateLabels: false,
                maxLineNumber: 63999);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage,
                                result.ErrorTitle,
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return false;
            }

            BASIC.Clear();
            BASIC.Lines = result.Lines;

            return true;
        }
        #endregion

        //
        //
        //
        #region-   GLAVNI TAB EVENTS   -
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

                if (string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text) && !BASIC_UPDATE())
                    return;
                if (string.IsNullOrWhiteSpace(ASSEMBLER_EXPORT_DOCUMENT.Text))
                    return;

                if (ASSEMBLER_EXPORT_DOCUMENT.Text.Length > RAM)
                {
                    MessageBox.Show(
                        $"BASIC program je veći od dostupne RAM memorije računara ORAO ({ASSEMBLER_EXPORT_DOCUMENT.Text.Length} > {RAM} znakova).\n\nZa velike asemblerske programe koristite izvoz preko DISASSEMBLER ili HEX DUMP opcije.",
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                SaveBasicTextAsWav(ASSEMBLER_EXPORT_DOCUMENT.Text, "Select BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                if (!HEXDUMP_UPDATE() || HEXDUMP.Lines.Length == 0)
                    return;

                if (HEXDUMP.Lines.Length > RAM)
                {
                    MessageBox.Show(
                        $"Program je veći od dostupne RAM memorije računara ORAO ({HEXDUMP.Lines.Length} > {RAM} bajtova).",
                        LOCALIZATION_HELPER.GetString("mf.caption.error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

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
            if (!IMAGE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(IMAGE_EXPORT_DOCUMENT.Text))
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

                SaveBasicTextAsWav(IMAGE_EXPORT_DOCUMENT.Text, "Select IMAGE BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                SaveHexdumpAsWav(HEXDUMP.Lines, "Select IMAGE ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void ExportSpriteTabToWav()
        {
            if (!SPRITE_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(SPRITE_EXPORT_DOCUMENT.Text))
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

                SaveBasicTextAsWav(SPRITE_EXPORT_DOCUMENT.Text, "Select SPRITE BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
            }
            else
            {
                SaveHexdumpAsWav(HEXDUMP.Lines, "Select SPRITE ASSEMBLER WAV document", "assembler.wav", "ORAO ASSEMBLER WAV|*.assembler.wav|WAV audio|*.wav|All files|*.*");
            }
        }

        private void ExportFontTabToWav()
        {
            if (!FONT_BASIC_BUTTON.Checked || string.IsNullOrWhiteSpace(FONT_EXPORT_DOCUMENT.Text))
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

                SaveBasicTextAsWav(FONT_EXPORT_DOCUMENT.Text, "Select FONT BASIC WAV document", "basic.wav", "ORAO BASIC WAV|*.basic.wav|WAV audio|*.wav|All files|*.*");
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

            SaveWavDocument(title, defaultExt, filter, (progName, filePath) =>
                ORAO_WAV_EXPORTER.ExportBasicToWav(basicText, progName, filePath));
        }

        private void SaveHexdumpAsWav(string[] hexdumpLines, string title, string defaultExt, string filter)
        {
            if (hexdumpLines == null || hexdumpLines.Length == 0)
                return;

            SaveWavDocument(title, defaultExt, filter, (progName, filePath) =>
                ORAO_WAV_EXPORTER.ExportAssemblerToWav(hexdumpLines, progName, filePath));
        }

        private static void SaveWavDocument(string title, string defaultExt, string filter, Action<string, string> exportAction)
        {
            string wavDir = Path.Combine(Directory.GetCurrentDirectory(), "ORAO WAV");
            using var dlg = new SaveFileDialog
            {
                InitialDirectory = Directory.Exists(wavDir) ? wavDir : Directory.GetCurrentDirectory(),
                FileName = "PROGRAM",
                DefaultExt = defaultExt,
                Filter = filter,
                Title = title,
                SupportMultiDottedExtensions = true,
                RestoreDirectory = true
            };

            string? outputPath = DOCUMENT_EXPORT_HELPER.ShowValidatedSaveDialog(
                dlg,
                defaultExt,
                isTapeProgram: true);

            if (outputPath == null)
                return;

            (_, string progName) = DOCUMENT_EXPORT_HELPER.SplitFolderAndBaseName(outputPath);
            exportAction(progName, outputPath);

            MessageBox.Show(
                LOCALIZATION_HELPER.GetString("mf.msg.wav_created", outputPath),
                LOCALIZATION_HELPER.GetString("mf.caption.wav_exporter"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        #endregion


        #region-   SHARED EXPORT EDITOR HELPERS   -
        private static void ConfigureExportCodeEditor(OraoCodeEditor editor, bool isAssembler, bool isBasic)
        {
            editor.EnableLiveSyntaxCheck = isBasic;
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
        #endregion

        #region-   ASSEMBLER SYNTAX VALIDATION   -
        private Dictionary<int, string> ValidateOraoAssemblerSyntax(string sourceText)
        {
            bool useYuscii = ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked;
            var snapshot = ASSEMBLER_LIVE_ANALYZER.Analyze(sourceText, useYuscii, ignoreWarnings: false);
            return snapshot.Errors;
        }
        #endregion

        #region-   HELP (F10)   -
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
        #endregion

    }
}