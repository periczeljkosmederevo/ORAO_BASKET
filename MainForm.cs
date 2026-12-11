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

using GOLD;
using ORAO_BASKET.EMULATOR.Controls;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Text;

namespace ORAO_BASKET
{

    /// <summary>
    /// Description of MainForm.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly OraoEmulatorControl _emulatorControl;

        //
        //
        //
        #region-   Global variables   -

        //
        //
        //
        #region-   ASSEMBLER AND BASIC   -
        //
        // Disassembled Line of Assembler Code Structure
        //
        public struct Disassembly
        {
            // Current Instruction Hexadecimal Memory ADDRESS
            public string Current_Instruction_Memory_ADDRESS;

            // Assembler Line Fields
            public string Label;
            public string Mnemonic;
            public string Operand;
            public string Comment;

            // Operand Memory ADDRESS Fields
            public string Operand_ADDRESS;
            public string Operand_ADDRESS_Value;
            public string Operand_ADDRESS_Value_Format;
            public string Operand_ADDRESS_LL_Byte;
            public string Operand_ADDRESS_HH_Byte;

            // Mnemonic ADDRESSing mode
            public string Mnemonic_ADDRESSing_Mode;

            // Hexadecimal Mnemonic Opcode
            public string Mnemonic_Opcode;

            // Number Of Instruction Bytes
            public string Number_Of_Bytes;

            // Next Instruction Hexadecimal Memory ADDRESS
            public string Next_Instruction_Memory_ADDRESS;

            // Assembler Code Syntax Check Flag
            public string Syntax_Ok;
        }

        //
        // Disassembled and syntax checked
        // assembler program code table
        //
        Disassembly[] DASM;

        //
        // DASM with instruction hexadecimal memory ADDRESS set
        // and final syntax and semantic check
        //
        Disassembly[] NEW_DASM;

        //
        // Main program start and end ADDRESS
        //
        string Start;
        string End;

        //
        // Computer RAM capacity
        //
        int RAM = 65535;

        //
        // Assembler text box
        //
        // Contains Assembler program
        // source code
        //
        TextBox ASSEMBLER = new TextBox();

        //
        // Disassembler text box
        //
        // Contains disassembled and
        // syntax checked assembler program code
        //
        TextBox DISASSEMBLER = new TextBox();

        //
        // BASIC text box
        //
        // Contains disassembled and
        // syntax checked assembler program code
        // represented as series of
        // hexadecimal instruction bytes
        // converted to BASIC program
        //
        TextBox BASIC = new TextBox();

        //
        // HEXDUMP text box
        //
        // Contains disassembled and
        // syntax checked assembler program code
        // represented as series of
        // hexadecimal instruction bytes
        //
        TextBox HEXDUMP = new TextBox();

        //
        // Direktorijum izvršne verzije programa
        //
        string Osnovni_Folder = Directory.GetCurrentDirectory();

        //
        // BASIC Syntax check
        //
        GOLD.Parser Basic_Parser = new Parser();
        #endregion

        //
        //
        //
        #region-   IMAGE IMPORTER   -
        //
        // Contains imported image code
        //
        string Image_Code;

        //
        // Background color of selected image
        //
        // Converted image size depends on
        // selected back color
        //
        string Image_Back_Color;

        //
        // Image type
        //
        // Black and White monochrome raster image
        // one byte per pixel
        // max size 255 x 255 pixels
        //
        // Sprite image
        // same as above
        // max size 16 x 16 pixels
        //
        string Bit_Numbering;

        //
        // Selected image conversion method
        //
        // Line array
        // Convert image to array of decimal numbers
        // each representing line length,
        // number of successive pixels that have same collor.
        //
        // Byte array
        // Convert image to byte array.
        // Each byte represents eight bit long
        // line of black and white pixels
        // 
        //
        string Image_Conversion_Method;

        //
        // Compresion is possible only
        // for BASIC export document
        //
        string Use_Image_Compression;

        //
        // Compression methods
        //
        // Conversion methods has two compresson algorithms
        //
        // First replaces same byte values with
        // -count of bytes, byte value
        //
        // This method is comonly used for importing image
        // trough BASIC program, when converting to line array
        //
        // Second counts only $FF and $00 byte values
        // and replace them with
        // byte value, count of bytes
        //
        // Used when importing image directly to memory,
        // trough ASSEMBLER TAP document,
        // when converting to byte array
        //
        //
        string Compression_Method;

        //
        // Start memory ADDRESS for importing image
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
        // Sprite bit table
        //
        int[,] Sprite_Bits = new int[16, 16];


        //
        // Sprite bit table copy
        //
        int[,] Sprite_Bits_S = new int[16, 16];
        int[,] Sprite_Bits_E = new int[16, 16];

        //
        // Start memory ADDRESS for SPRITE image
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
        // Letter bit table
        //
        int[,] Letter_Bits = new int[8, 8];


        //
        // Letter bit table copy
        //
        int[,] Letter_Bits_S = new int[8, 8];
        int[,] Letter_Bits_E = new int[8, 8];

        //
        // Font bitmaps
        //
        Bitmap Font_Preview;

        //
        // Font bit table
        //
        int[,] Font_Bits = new int[8, 256];
        //
        // Free letter position
        //
        int Font_Letter_Counter;

        //
        // Start memory ADDRESS
        //
        string FONT_Start_Address;

        //
        // Type of export document
        //
        string FONT_Export_Document;

        //
        // Font character set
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
            // The InitializeComponent() call
            // is required for Windows Forms designer support.
            //
            InitializeComponent();

            Program_Initialization();

            _emulatorControl = new OraoEmulatorControl
            {
                Dock = DockStyle.Fill
            };
            _emulatorControl.SetPaused(true);
            tabPage9.Controls.Add(_emulatorControl);
            this.Deactivate += (s, e) => _emulatorControl.ClearPressedKeys();
        }

        //
        // Initialize
        //
        #region-   Global Variable Initialization   -
        void Program_Initialization()
        {
            //
            // Set start character at Assembler text box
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
            // Update image export document
            //
            UPDATE_IMAGE_EXPORT_DOCUMENT();
            #endregion

            //
            // Load ORAO BASIC grammar file
            //
            Basic_Parser.LoadTables("ORAO BASIC.egt");

            //
            // Sprite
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
            // Get disassembled program code into DASM table
            //

            // Get Number Of Assembler Program Code Lines
            int n = ASSEMBLER_IMPORT_DOCUMENT.Lines.Count();

            //
            // Disassembled assembler code table
            //
            DASM = new Disassembly[n];

            //
            // Set initial values to DASM table
            //
            #region
            n = 0;
            foreach (var element in DASM)
            {
                // Set DASM initial values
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
            // GET DISASSEMBLED ASSEMBLER PROGRAM CODE
            //

            // Syntax check
            DISASSEMBLER Check = new DISASSEMBLER();

            n = 0;
            foreach (var line in ASSEMBLER_IMPORT_DOCUMENT.Lines)
            {
                string l = line;

                //
                // Set ORAO YUSCII code page
                // characters replacement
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
                        Replace("ž", "");
                }

                DASM[n] = Check.Code_Syntax(l);

                if (DASM[n].Syntax_Ok != " Syntax OK")
                {
                    MessageBox.Show(DASM[n].Syntax_Ok, " Syntax Error !",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    //
                    // Set cursor position to line with error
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
            // Check number of Bytes
            // if number of bytes is zero
            // there is no program code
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
                    MessageBox.Show(" THERE IS NO SINGLE BYTE OF ASSEMBLER PROGRAM CODE !   ", " Warning !",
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
            // Missing LABEL check
            //
            #region

            foreach (var d in DASM)
            {
                Label_Ok = true;
                if (d.Operand_ADDRESS_Value != string.Empty && d.Operand_ADDRESS_Value[0] == ':')
                {
                    //
                    // Find LABEL at the begining of line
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
                    MessageBox.Show("   Missing LABEL error.   \n\n   Label reference " +
                                    d.Operand_ADDRESS_Value + " is missing.   ", " Syntax Error !",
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
            // Unused LABEL check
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
                    // Find LABEL at program code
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
                        MessageBox.Show( "   Unused LABEL warning.   \n\n" +
                                        "   Label " + d.Label +
                                        " is not referenced anywhere in program.   \n\n" +
                                        "   To ignore warning click YES.   \n\n" +
                                        "   To correct error click NO.   \n\n",
                                        " Warning !",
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
            // Duplicate LABEL check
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
                    // Find same LABEL at program code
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
                        MessageBox.Show("   Same :START ADDRESS: VALUE error.   \n\n" +
                                        "   Label " + d.Label + " " + d.Operand_ADDRESS_Value +
                                        " has " + k + " duplicate inside program code.   \n\n",
                                        " Logical Error !",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);
                    else
                        MessageBox.Show("   Duplicate LABEL error.   \n\n" +
                                        "   Label " + d.Label +
                                        " has " + k + " duplicate inside program code.   \n\n",
                                        " Logical Error !",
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
            // Missing :DATA: => :END DATA: LABEL relation check
            //
            #region
            Label_Ok = true;

            for (int j = 0; j < DASM.Count(); j++)
            {
                Label_Ok = true;
                if (DASM[j].Label.StartsWith(":DATA"))
                {
                    //
                    // Find :END DATA: LABEL at program code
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
                        MessageBox.Show("   Missing :END DATA: LABEL error.   \n\n" +
                                        "   Label " + DASM[j - 1].Label + " has no coresponding   \n\n" +
                                        "   :END " + DASM[j - 1].Label.Remove(0, 1) + " label anywhere in program.   ",
                                        " Syntax Error !",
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
                    MessageBox.Show("   Missing :DATA: LABEL error.   \n\n   " +
                                    "   Label " + DASM[j].Label + " has no coresponding   \n\n" +
                                    DASM[j].Label.Remove(1, 4) + " label anywhere in program.   ",
                                    " Syntax Error !",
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
            // Data block out of :DATA: => :END DATA: label range
            //
            #region
            Label_Ok = true;

            for (int j = 0; j < DASM.Count(); j++)
            {
                Label_Ok = true;
                if (DASM[j].Label.StartsWith(":DATA"))
                {
                    //
                    // Find :END DATA: LABEL at program code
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
                    MessageBox.Show("   Data block out of :DATA: => :END DATA: label range error.   \n\n   " +
                                    "Data block " + DASM[j].Operand_ADDRESS +
                                    " is out of :DATA: => :END DATA: label range. ",
                                    " Syntax Error !",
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
            // Not permitted content inside :DATA: => :END DATA: label range
            //
            #region
            Label_Ok = true;

            for (int j = 0; j < DASM.Count(); j++)
            {
                Label_Ok = true;
                if (DASM[j].Label.StartsWith(":DATA"))
                {
                    //
                    // Find :END DATA: LABEL at program code
                    // and check is there unallowed content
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
                            MessageBox.Show("   Only DATA are permitted inside " +
                                            ":DATA: => :END DATA: label range error.   \n\n   ",
                                            " Syntax Error !",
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
            // No data in :DATA: => :END DATA: label range
            //
            #region
            Label_Ok = true;

            for (int j = 0; j < DASM.Count(); j++)
            {
                if (DASM[j].Label.StartsWith(":DATA"))
                {
                    Label_Ok = false;

                    //
                    // Find :END DATA: LABEL at program code
                    // and check is there any data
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
                        MessageBox.Show("   There is no any data inside " +
                                            ":DATA: => :END DATA: label range.   \n\n   ",
                                            " Empty Data Block Error !",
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
            // Get total number of instruction bytes
            //
            int BYTES = 0;
            foreach (var d in DASM)
            {
                if (d.Number_Of_Bytes != string.Empty)
                    BYTES += int.Parse(d.Number_Of_Bytes);
            }

            //
            // NEW DASM
            //
            NEW_DASM = new Disassembly[BYTES + 1];

            //
            // Set initial values to NEW DASM table
            //
            #region
            n = 0;
            foreach (var element in NEW_DASM)
            {
                // Set NEW DASM initial values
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
            // COPY AND SET INSTRUCTION HEXADECIMAL MEMORY ADDRESS
            // ( PROGRAM LINE ADDRESS )
            //
            #region
            n = 0;
            b = 0;

            Start = "0";
            End = "0";

            // Initial,
            // current and next instruction hexadecimal memory ADDRESS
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
                        // Set current instruction memory ADDRESS
                        //
                        NEW_DASM[n].Current_Instruction_Memory_ADDRESS = d.Operand_ADDRESS_Value;
                    }

                    if (d.Number_Of_Bytes != string.Empty && d.Number_Of_Bytes != "0")
                    {
                        if (d.Operand_ADDRESS_Value_Format == "String Value")
                        {
                            //
                            // Set :DATA: Label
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
                            // Set :END DATA: Label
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
                        // Set :DATA: Label
                        //
                        NEW_DASM[n].Label = d.Label;
                    }
                    else if (NEW_DASM[n].Label == string.Empty &&
                            d.Label != string.Empty && d.Label.StartsWith(":END DATA"))
                    {
                        //
                        // Set :END DATA: Label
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
            // REMOVE EMPTY LINES
            //
            #region

            //
            // Get number of non empty lines
            //
            n = 0;
            foreach (var e in NEW_DASM)
            {
                if (e.Label + e.Mnemonic + e.Operand != string.Empty)
                    n++;
            }

            //
            // Copy NEW DASM table with no empty lines to NDM
            //
            Disassembly[] NDM = new Disassembly[n];

            //
            // Set initial values to NDM table
            //
            #region
            n = 0;
            foreach (var element in NDM)
            {
                // Set NEW DASM initial values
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
            // Copy NDM back to NEW DASM
            //
            NEW_DASM = new Disassembly[n];
            NEW_DASM = NDM;

            #endregion

            //
            // REPLACE LABELS AT OPERANDS WITH ADDRESS BYTES
            //
            #region
            n = 0;
            foreach (var nd in NEW_DASM)
            {
                //
                // Find LABEL at the begining of line
                //
                if (nd.Label != string.Empty &&
                   nd.Label != ":START ADDRESS:")
                {
                    //
                    // Check instruction for
                    // LABEL at mnemonic operand memory ADDRESS field
                    //
                    b = 0;
                    foreach (var e in NEW_DASM)
                    {
                        if (nd.Label == e.Operand_ADDRESS_Value)
                        {
                            //
                            // Replace LABEL with ADDRESS
                            //
                            NEW_DASM[b].Operand_ADDRESS_Value =
                                NEW_DASM[b].Operand_ADDRESS_Value.Replace(
                                    NEW_DASM[b].Operand_ADDRESS_Value,
                                    NEW_DASM[n].Current_Instruction_Memory_ADDRESS);
                            //
                            // Set HH LL bytes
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
            // CHECK PROGRAM LINE ADDRESS VALUES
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
                    MessageBox.Show("   Same Program Line ADDRESS Error.   \n\n" +
                                    "   ADDRESS : $" + NEW_DASM[i].Current_Instruction_Memory_ADDRESS + "   \n\n" +
                                    "   There are same program line ADDRESS values.   \n\n" +
                                    "   Check :START ADDRESS: $HHLL values and   \n\n" +
                                    "   number of total instruction bytes   \n\n" +
                                    "   between :START ADDRESS: labels   \n\n" +
                                    "   for program line ADDRESS overlap.   ",
                                    " Program Line ADDRESS Value Error !",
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
                        MessageBox.Show( "   Too Small Program Line ADDRESS Warning.   \n\n" +
                                        "   ADDRESS : $" + m.Current_Instruction_Memory_ADDRESS +
                                        " " + m.Label + " " + m.Mnemonic + " " + m.Operand + "   \n\n" +
                                        "   Program line ADDRESS value is less than $0400.   \n\n" +
                                        "   BASIC RAM ADDRESS space is from $0400 to $5FFF" +
                                        "   Check :START ADDRESS: $HHLL values.   \n\n" +
                                        "   To ignore warning click YES.   \n\n" +
                                        "   To correct error click NO.   \n\n",
                                        " Program Line ADDRESS Value Warning !",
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
                                // Set cursor position to line with error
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
                            // Set cursor position to first line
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
                        MessageBox.Show( "   Too Big Program Line ADDRESS Warning.   \n\n" +
                                        "   ADDRESS : $" + m.Current_Instruction_Memory_ADDRESS +
                                        " " + m.Label + " " + m.Mnemonic + " " + m.Operand + "   \n\n" +
                                        "   Program line ADDRESS value is greater than $5FFF.   \n\n" +
                                        "   BASIC RAM ADDRESS space is from $0400 to $5FFF   \n\n" +
                                        "   Check :START ADDRESS: $HHLL values,   \n\n" +
                                        "   and number of total instruction bytes.   \n\n" +
                                        "   To ignore warning click YES.   \n\n" +
                                        "   To correct error click NO.   \n\n",
                                        " Program Line ADDRESS Value Warning !",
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
                                // Set cursor position to line with error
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
                            // Set cursor position to first line
                            //
                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                            ASSEMBLER_IMPORT_DOCUMENT.Select();
                        }

                        return Syntax_Ok;
                    }
                }
                else if (Convert.ToInt32(m.Current_Instruction_Memory_ADDRESS, 16) > RAM)
                {
                    Syntax_Ok = false;
                    DialogResult result =
                        MessageBox.Show( "   Too Big Program Line ADDRESS Error.   \n\n" +
                                        "   ADDRESS : $" + m.Current_Instruction_Memory_ADDRESS +
                                        " " + m.Label + " " + m.Mnemonic + " " + m.Operand + "   \n\n" +
                                        "   Program line ADDRESS value is greater than $FFFF.   \n\n" +
                                        "   ORAO ADDRESS space is from $0000 to $FFFF   \n\n" +
                                        "   Check :START ADDRESS: $HHLL values,   \n\n" +
                                        "   and number of total instruction bytes.   \n\n",
                                        " Program Line ADDRESS Value Error !",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error );


                    b = 0;
                    foreach (var e in DASM)
                    {
                        if (e.Label == ":START ADDRESS:" &&
                           Convert.ToInt32(e.Operand_ADDRESS_Value, 16) + BYTES > RAM)
                        {
                            //
                            // Set cursor position to line with error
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
                        // Set cursor position to first line
                        //
                        ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = 0;
                        ASSEMBLER_IMPORT_DOCUMENT.Select();
                    }

                    return Syntax_Ok;
                }
            }
            #endregion

            //
            // CHECK EXISTANCE OF INSTRUCTION MEMORY ADDRESS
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
                            MessageBox.Show( "   Instruction ADDRESS do not exists in program code.   \n\n" +
                                            "   Check : " + m.Mnemonic + " " +
                                            m.Operand + " : line.   \n\n" +
                                            "   To ignore warning click YES.   \n\n" +
                                            "   To correct error click NO.   \n\n",
                                            " Operand ADDRESS Value Warning !",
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
                                    // Set cursor position to line with error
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
            // RECALCULATE BRANCHING RELATIVE ADDRESS BYTES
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
                    // Check distance of jump ADDRESS
                    //
                    if (Math.Abs(bb - ba) > 127)
                    {
                        Syntax_Ok = false;
                        MessageBox.Show("   Branching instruction relative ADDRESS is larger than 127.   \n\n" +
                                        "   Jump ADDRESS too far.   \n\n" +
                                        "   Check   " +
                                        nd.Mnemonic + " " +
                                        nd.Operand + " line. ",
                                        " Operand ADDRESS Value Error !",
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
                                // Set cursor position to line with error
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
            // Clear DISASSEMBLER text box
            //
            DISASSEMBLER.Clear();

            //
            // Helper table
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

            // Sort disassembled code by ADDRESS line bytes
            Array.Sort(disassembler);

            //
            // Set DISASSEMBLE text box text value
            //
            DISASSEMBLER.Lines = disassembler;
        }

        void CREATE_BASIC_DOCUMENT()
        {
            //
            // First create HEXDUMP document
            //
            CREATE_HEXDUMP_DOCUMENT();

            //
            // Clear BASIC text box
            //
            BASIC.Clear();

            //
            // FOR NEXT LOOP RESOLVE
            //

            // How many FOR NEXT loops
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
            // Get loop START and END value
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
            // BASIC FOR NEXT LOOP program lines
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
            // Set call function if :START: ADDRESS exists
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
            // Get DATA values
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
            // BASIC DATA program lines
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
                        MessageBox.Show("   Line number is greater than 63999.   \n\n" +
                                        "   Check first line number and step value.   \n\n",
                                        " Basic Line Number Error !",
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
            // Clear HEXDUMP text box
            //
            HEXDUMP.Clear();

            //
            // Get total number of instruction bytes
            //
            int n = 0;
            foreach (var d in NEW_DASM)
            {
                n += int.Parse(d.Number_Of_Bytes);
            }
            // Helper table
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

            // Sort disassembled code by ADDRESS line bytes
            Array.Sort(hexdump);

            //
            // Set HEXDUMP text box text value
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
            // Implement TextBoxKeyDown

            //
            // this event occurs when control has focus and
            // the user presses and releases a key
            //

            if (ASSEMBLER_IMPORT_DOCUMENT.Text != "")
            {
                int First_Char_Index = ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = ASSEMBLER_IMPORT_DOCUMENT.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line =
                    First_Char_Index + ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Length;

                int Current_Line_Length =
                    (ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Replace( "\t", "        " )).Length;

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
                else if (
                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart == End_Of_Current_Line &&
                    (e.KeyChar == (char)Keys.Return ||
                     e.KeyChar == (char)Keys.Enter)
                )
                {
                    if (ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Trim() != string.Empty)
                    {
                        // Check sintax
                        DISASSEMBLER Check = new DISASSEMBLER();

                        string Line = ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index];

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
                        //
                        if (ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                        {
                            Line = Line.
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
                                Replace("ž", "");
                        }

                        string Syntax_Ok = Check.Code_Syntax( Line ).Syntax_Ok;

                        if (Syntax_Ok != " Syntax OK")
                        {
                            MessageBox.Show(Syntax_Ok, " Syntax Error !",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);

                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = End_Of_Current_Line;

                            e.Handled = true;
                        }
                    }
                }
                else if (
                    ASSEMBLER_IMPORT_DOCUMENT.SelectionStart != End_Of_Current_Line &&
                    (e.KeyChar == (char)Keys.Return ||
                     e.KeyChar == (char)Keys.Enter)
                )
                {

                    e.Handled = true;

                }
            }
        }

        void ASSEMBLERKeyDown(object sender, KeyEventArgs e)
        {
            // Implement TextBoxKeyDown

            //
            // this event occurs when control has focus and
            // the user presses a key
            //
            if (ASSEMBLER_IMPORT_DOCUMENT.Text != "")
            {
                int First_Char_Index = ASSEMBLER_IMPORT_DOCUMENT.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = ASSEMBLER_IMPORT_DOCUMENT.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line = First_Char_Index + ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Length;


                if (
                    (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) ||
                    (e.KeyCode == Keys.Left && ASSEMBLER_IMPORT_DOCUMENT.SelectionStart == First_Char_Index) ||
                    (e.KeyCode == Keys.Right && ASSEMBLER_IMPORT_DOCUMENT.SelectionStart == End_Of_Current_Line)
                )
                {
                    if (ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index].Trim() != string.Empty)
                    {
                        // Check sintax
                        DISASSEMBLER Check = new DISASSEMBLER();

                        string Line = ASSEMBLER_IMPORT_DOCUMENT.Lines[Current_Line_Index];

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
                        //
                        if (ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                        {
                            Line = Line.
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
                                Replace("ž", "");
                        }

                        string Syntax_Ok = Check.Code_Syntax( Line ).Syntax_Ok;

                        if (Syntax_Ok != " Syntax OK")
                        {
                            MessageBox.Show(Syntax_Ok, " Syntax Error !",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);

                            ASSEMBLER_IMPORT_DOCUMENT.SelectionStart = End_Of_Current_Line;

                            e.Handled = true;
                        }
                    }
                }
                else if (e.Control && e.KeyCode == Keys.A)
                {
                    ASSEMBLER_IMPORT_DOCUMENT.SelectAll();
                }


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
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "BASIC PROGRAM";

                SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";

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
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "HEX DUMP";

                SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "DISASSEMBLER";

                SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

                ASSEMBLER_SET_LINE_NUMBERS.Enabled = false;
                label1.Enabled = false;
                ASSEMBLER_FIRST_LINE_NUMBER.Enabled = false;
                label2.Enabled = false;
                ASSEMBLER_STEP.Enabled = false;

                DISASSEMBLER_UPDATE();
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
            {
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "HEX DUMP";

                SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "BASIC PROGRAM";

                SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";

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
                ASSEMBLER_EXPORT_GROUP_BOX.Text = "DISASSEMBLER";

                SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                SAVE_DIALOG.Filter = "Disassembler documents|*.disassembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Disassembled program code";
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
                    SAVE_DIALOG.Filter = "Basic documents|*.basic.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = "Basic source documents|*.osnovni.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic source program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = "Hexdump documents|*.hexdump.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Hex dump program code";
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
            SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            SAVE_DIALOG.Title = "Select document to save Assembler program code";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            DialogResult result = SAVE_DIALOG.ShowDialog();

            if (result == DialogResult.OK && ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                // Replace YUSCII characters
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
                    Replace( "ž", "" );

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
            LOAD_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All files|*.*";
            LOAD_DIALOG.Title = "Select text document with Assembler program code";
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            LOAD_DIALOG.RestoreDirectory = true;
            LOAD_DIALOG.Multiselect = false;

            DialogResult result = LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK && ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
            {
                string Text = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                // Replace YUSCII characters
                Text = Text.
                    Replace("`", "^").
                    Replace("\\", "Ć").
                    Replace("|", "ć").
                    Replace("[", "Č").
                    Replace("{", "č").
                    Replace("]", "Đ").
                    Replace("}", "đ").
                    Replace("^", "Š").
                    Replace("~", "š").
                    Replace("_", "Ž").
                    Replace("", "ž");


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

                    if (HEXDUMP.Text != string.Empty && HEXDUMP.Lines.Length < RAM)
                        CREATE_ASSEMBLER_TAP();
                }
            }
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked && HEXDUMP.Lines.Length < RAM)
            {
                bool OK = HEXDUMP_UPDATE();

                if (OK && HEXDUMP.Text != string.Empty)
                    CREATE_ASSEMBLER_TAP();
            }
            else if (ASSEMBLER_BASIC_BUTTON.Checked && BASIC.Text.Length < RAM)
            {
                bool OK = BASIC_UPDATE();

                if (OK && BASIC.Text != string.Empty)
                    CREATE_BASIC_TAP();
            }
        }

        void CREATE_ASSEMBLER_TAP()
        {

            if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                MessageBox.Show(" YUSCII code table must be applied   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else
            {

                bool OK = false;


                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_TAP_DIALOG.DefaultExt = "assembler.tap";
                SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
                SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Folder path
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // File Name
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Assembler_Program_Name = File_Name;

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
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
                            Replace("ž", "");

                        if (Assembler_Program_Name.Length < 11)
                        {
                            // Increase length of file name up to ten letters
                            while (Assembler_Program_Name.Length < 10)
                            {
                                Assembler_Program_Name += " ";
                            }

                            //
                            // If File Name contains any of
                            // Š š Đ đ Č č Ć ć Ž ž characters
                            // Characters replacement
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
                            MessageBox.Show(" Max length of TAP file name is ten characters.",
                                            " Error !",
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
                MessageBox.Show(" Basic line numbers must be set   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
                MessageBox.Show(" YUSCII code table must be applied   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = "Basic TAP documents|*.basic.tap|Text documents|*.txt|All documents|*.*";
                SAVE_TAP_DIALOG.Title = "Select TAP document to save BASIC program";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Folder path
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // File Name
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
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
                            Replace("ž", "");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Increase length of file name up to ten letters
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // If File Name contains any of
                            // Š š Đ đ Č č Ć ć Ž ž characters
                            // Characters replacement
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
                            MessageBox.Show(" Max length of TAP file name is ten characters.",
                                            " Error !",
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
            // Proveri duplicate labela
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
                    MessageBox.Show("   Pronađen je duplikat labele.   \n\n" +
                                    "   Labela " + labela[i, 0] +
                                    " ima duplikat u programskom kodu.   \n\n",
                                    " Greška !",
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
                        MessageBox.Show("   Broj linije je veći od 63999.   \n\n" +
                                        "   Proveri vrednosti broja prve linije i koraka.   \n\n",
                                        " Greška !",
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
            // Proveri postojanje ne upotrebljene labele
            //
            for (j = 0; j < r; j++)
            {
                if (labela[j, 2] == string.Empty)
                {
                    MessageBox.Show("   Labela " + labela[j, 0] + " nije upotrebljena.   \n\n",
                                    " Upozorenje !",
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

        #region-   Check line length   -
        bool Proveri_Dužinu_Reda()
        {
            bool OK = true;

            string[] kopija = Numerisani_Program.Lines;

            int l = kopija.Length;

            int m = (int)Maksimalno_Karaktera.Value;

            for (int i = 0; i < l; i++)
            {
                if (kopija[i].Length > m)
                {
                    kopija[i] = kopija[i].Insert(0, "...DUŽINA...");

                    OK = !OK;

                    break;
                }
            }

            if (!OK)
            {
                MessageBox.Show(" Neki redovi imaju više od " + m + " karaktera.",
                                " Greška - Prevelika dužina reda",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }

            Numerisani_Program.Lines = kopija;

            return OK;
        }
        #endregion

        #region-   Syntax check   -
        //
        // Sintaksna provera se zasniva na gramatičkim pravilima za
        // ORAO BASIC verzija 103, definisanim pomoću programskog paketa
        // GOLD Parser Builder 5.2 koji je napisao Devin Cook
        // ( http://www.goldparser.org/ ) i .Net Gold Engine.dll istog autora
        // za potrebe analize programskog koda na osnovu definisanih gramatičkih
        // pravila.
        //
        // Gramatička pravila su proširena u onom delu koji se odnosi na
        // pravila ORAO BASIC tekst procesora, koji se koristi za unos
        // ORAO BASIC programskog koda.
        //
        bool Proveri_Sintaksu_Izvornog_Dokumenta()
        {
            bool OK = true;

            //
            //
            //
            string Program_Code = Izvorni_Program.Text + "\r\n";

            Basic_Parser.Open(ref Program_Code);

            ParseMessage Syntax_Ok = ParseMessage.TokenRead;

            while (Syntax_Ok != ParseMessage.Accept &&
                  !(Syntax_Ok.ToString().Contains("Error")))
            {
                Syntax_Ok = Basic_Parser.Parse();
            }

            if (Syntax_Ok != ParseMessage.Accept)
            {
                int s = Basic_Parser.CurrentPosition().Line;
                int e = Basic_Parser.CurrentPosition().Column;
                int f = Izvorni_Program.GetFirstCharIndexFromLine( s );
                int k = (int)Korak.Value;

                Izvorni_Program.Select(f + e, 1);

                MessageBox.Show(" Sintaksna greška u programskoj liniji " + (s + 1).ToString() + ". ",
                                " Sintaksna greška !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                OK = false;
            }
            //
            //
            //

            return OK;
        }

        bool Proveri_Sintaksu_Numerisanog_Dokumenta()
        {
            //
            //
            //
            Provera_Sintakse_Brojač.Minimum = 0;
            Provera_Sintakse_Brojač.Maximum = Numerisani_Program.Lines.Length + 1;
            Provera_Sintakse_Brojač.Value = 0;

            Provera_Sintakse_Brojač_1.Minimum = 0;
            Provera_Sintakse_Brojač_1.Maximum = Numerisani_Program.Lines.Length + 1;
            Provera_Sintakse_Brojač_1.Value = 0;

            Labela_Provera_Sintakse.Visible = true;
            Provera_Sintakse_Brojač.Visible = true;

            Labela_Provera_Sintakse.BringToFront();
            Provera_Sintakse_Brojač.BringToFront();

            Labela_Provera_Sintakse_1.Visible = true;
            Provera_Sintakse_Brojač_1.Visible = true;

            Labela_Provera_Sintakse_1.BringToFront();
            Provera_Sintakse_Brojač_1.BringToFront();

            Refresh();

            //
            //
            //

            bool OK = true;

            //
            //
            //
            string Program_Code = Numerisani_Program.Text + "\r\n";

            Basic_Parser.Open(ref Program_Code);

            ParseMessage Syntax_Ok = ParseMessage.TokenRead;

            while (Syntax_Ok != ParseMessage.Accept &&
                  !(Syntax_Ok.ToString().Contains("Error")))
            {
                Syntax_Ok = Basic_Parser.Parse();

                Provera_Sintakse_Brojač.Value = Basic_Parser.CurrentPosition().Line;

                Provera_Sintakse_Brojač_1.Value = Basic_Parser.CurrentPosition().Line;
            }

            if (Syntax_Ok != ParseMessage.Accept)
            {
                int s = Basic_Parser.CurrentPosition().Line;
                int e = Basic_Parser.CurrentPosition().Column;
                int f = Numerisani_Program.GetFirstCharIndexFromLine( s );
                int j = (int)Broj_Prve_Linije.Value;
                int k = (int)Korak.Value;

                Numerisani_Program.Select(f + e, 1);

                MessageBox.Show(" Sintaksna greška u programskoj liniji " + (j + s * k).ToString() + ". ",
                                " Sintaksna greška !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                OK = false;
            }

            //
            //
            //
            Labela_Provera_Sintakse.Visible = false;
            Provera_Sintakse_Brojač.Visible = false;

            Labela_Provera_Sintakse_1.Visible = false;
            Provera_Sintakse_Brojač_1.Visible = false;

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
            Učitaj_Dokument_Dijalog.Filter = "Osnovni dokumenti|*.osnovni.txt|Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            Učitaj_Dokument_Dijalog.Title = " Izaberite dokument sa izvornim BASIC programskim kodom   ";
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
            SNIMI_DOKUMENT_DIJALOG.Filter = "Osnovni dokumenti|*.osnovni.txt|Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            SNIMI_DOKUMENT_DIJALOG.Title = " Izaberite dokument za snimanje izvornog BASIC programskog koda   ";
            SNIMI_DOKUMENT_DIJALOG.SupportMultiDottedExtensions = true;
            SNIMI_DOKUMENT_DIJALOG.RestoreDirectory = true;

            DialogResult OK = SNIMI_DOKUMENT_DIJALOG.ShowDialog();

            if (OK == DialogResult.OK)
            {
                string Putanja_Dokumenta = SNIMI_DOKUMENT_DIJALOG.FileName;

                File.WriteAllLines(Putanja_Dokumenta, Izvorni_Program.Lines);
            }
        }

        void Snimi_Numerisani_Dokument()
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO BASIC";
            SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite dokument";
            SNIMI_DOKUMENT_DIJALOG.DefaultExt = ".basic.txt";
            SNIMI_DOKUMENT_DIJALOG.Filter = "Basic dokumenti|*.basic.txt|Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
            SNIMI_DOKUMENT_DIJALOG.Title = " Izaberite dokument za snimanje numerisanog BASIC programskog koda   ";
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
                        Replace("ž", "");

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
                    Replace("ž", "");

                //
                // Snimi osnovni i finalni basic dokument
                //
                #region
                SNIMI_DOKUMENT_DIJALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TEMP";
                SNIMI_DOKUMENT_DIJALOG.FileName = " Izaberite naziv novih dokumenta";
                SNIMI_DOKUMENT_DIJALOG.DefaultExt = "txt";
                SNIMI_DOKUMENT_DIJALOG.Filter = "Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
                SNIMI_DOKUMENT_DIJALOG.Title = " Snimanje osnovnog i finalnog basic dokumenta u odabranu fasciklu   ";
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
                SNIMI_DOKUMENT_DIJALOG.Filter = "Basic tap|*.basic.tap|Tekstualni dokumenti|*.txt|Svi dokumenti|*.*";
                SNIMI_DOKUMENT_DIJALOG.Title = " Snimanje TAP dokumenta u odabranu fasciklu   ";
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
                            Replace("ž", "");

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
                            MessageBox.Show(" Maksimalna dužina naziva programa je deset slova.",
                                            " Greška !",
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
                MessageBox.Show(" YUSCII kodna strana mora biti selektovana   \n" +
                                " pre konverzije u TAP dokument.   \n\n" +
                                " Proverite na tabu Opcije.   \n\n",
                                " Greška !",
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
            if (Izvorni_Program.Text != "")
            {
                int First_Char_Index = Izvorni_Program.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = Izvorni_Program.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line = First_Char_Index + Izvorni_Program.Lines[Current_Line_Index].Length;
                if (Proveri_Sintaksu_Osnovnog_Dokumenta.Checked)
                {
                    if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) ||
                       (e.KeyCode == Keys.Left && Izvorni_Program.SelectionStart == First_Char_Index) ||
                       (e.KeyCode == Keys.Right && Izvorni_Program.SelectionStart == End_Of_Current_Line)
                      )
                    {
                        if (Izvorni_Program.Lines[Current_Line_Index].Trim() != string.Empty)
                        {
                            //
                            // Check syntax
                            //
                            string Line = Izvorni_Program.Lines[Current_Line_Index] + "\r\n";

                            Basic_Parser.Open(ref Line);

                            ParseMessage Syntax_Ok = ParseMessage.TokenRead;

                            while (Syntax_Ok != ParseMessage.Accept && !(Syntax_Ok.ToString().Contains("Error")))
                            {
                                Syntax_Ok = Basic_Parser.Parse();
                            }

                            if (Syntax_Ok != ParseMessage.Accept)
                            {
                                int l = Current_Line_Index;
                                int c = Basic_Parser.CurrentPosition().Column;
                                int f = Izvorni_Program.GetFirstCharIndexFromLine( l );

                                Izvorni_Program.Select(f + c, 1);

                                MessageBox.Show(" Sintaksna greška u programskoj liniji " + (l + 1).ToString() + ". ",
                                                " Sintaksna greška !",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);

                                e.Handled = true;
                            }
                            //
                            //
                            //
                        }
                    }
                }
                else if (e.Control && e.KeyCode == Keys.A)
                {
                    Izvorni_Program.SelectAll();
                }

            }
        }

        void Osnovni_DokumentKeyPress(object sender, KeyPressEventArgs e)
        {
            if (Izvorni_Program.Text != "")
            {
                int First_Char_Index = Izvorni_Program.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = Izvorni_Program.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line =
                    First_Char_Index + Izvorni_Program.Lines[Current_Line_Index].Length;

                int Current_Line_Length =
                    (Izvorni_Program.Lines[Current_Line_Index].Replace( "\t", "        " )).Length;

                if (e.KeyChar == (char)Keys.Tab)
                {
                    Current_Line_Length += 8;

                    if (Current_Line_Length > (int)Maksimalno_Karaktera.Value)
                        e.Handled = true;
                }
                else if (
                    Current_Line_Length == (int)Maksimalno_Karaktera.Value &&
                    e.KeyChar != (char)Keys.Back &&
                    e.KeyChar != (char)Keys.Enter &&
                    e.KeyChar != (char)Keys.Return
                )
                {
                    e.Handled = true;
                }
                if (Proveri_Sintaksu_Osnovnog_Dokumenta.Checked)
                {
                    if (Izvorni_Program.SelectionStart == End_Of_Current_Line &&
                       (e.KeyChar == (char)Keys.Return ||
                        e.KeyChar == (char)Keys.Enter)
                      )
                    {
                        if (Izvorni_Program.Lines[Current_Line_Index].Trim() != string.Empty)
                        {
                            //
                            // Check syntax
                            //
                            string Line = Izvorni_Program.Lines[Current_Line_Index] + "\r\n";

                            Basic_Parser.Open(ref Line);

                            ParseMessage Syntax_Ok = ParseMessage.TokenRead;

                            while (Syntax_Ok != ParseMessage.Accept && !(Syntax_Ok.ToString().Contains("Error")))
                            {
                                Syntax_Ok = Basic_Parser.Parse();
                            }

                            if (Syntax_Ok != ParseMessage.Accept)
                            {
                                int l = Current_Line_Index;
                                int c = Basic_Parser.CurrentPosition().Column;
                                int f = Izvorni_Program.GetFirstCharIndexFromLine( l );

                                Izvorni_Program.Select(f + c, 1);

                                MessageBox.Show(" Sintaksna greška u programskoj liniji " + (l + 1).ToString() + ". ",
                                                " Sintaksna greška !",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);

                                e.Handled = true;
                            }
                            //
                            //
                            //
                        }
                    }
                }
            }
        }
        #endregion

        #region-   Finalni dokument events   -
        void Numerisani_ProgramKeyDown(object sender, KeyEventArgs e)
        {
            if (Numerisani_Program.Text != "")
            {
                int First_Char_Index = Numerisani_Program.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = Numerisani_Program.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line = First_Char_Index + Numerisani_Program.Lines[Current_Line_Index].Length;

                if (Proveri_Sintaksu_Finalnog_Dokumenta.Checked &&
                   (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) ||
                   (e.KeyCode == Keys.Left && Numerisani_Program.SelectionStart == First_Char_Index) ||
                   (e.KeyCode == Keys.Right && Numerisani_Program.SelectionStart == End_Of_Current_Line)
                  )
                {
                    if (Numerisani_Program.Lines[Current_Line_Index].Trim() != string.Empty)
                    {
                        //
                        // Check syntax
                        //
                        string Line = Numerisani_Program.Lines[Current_Line_Index] + "\r\n";

                        Basic_Parser.Open(ref Line);

                        ParseMessage Syntax_Ok = ParseMessage.TokenRead;

                        while (Syntax_Ok != ParseMessage.Accept && !(Syntax_Ok.ToString().Contains("Error")))
                        {
                            Syntax_Ok = Basic_Parser.Parse();
                        }

                        if (Syntax_Ok != ParseMessage.Accept)
                        {
                            int l = Current_Line_Index;
                            int c = Basic_Parser.CurrentPosition().Column;
                            int f = Numerisani_Program.GetFirstCharIndexFromLine( l );
                            int j = (int)Broj_Prve_Linije.Value;
                            int k = (int)Korak.Value;


                            Numerisani_Program.Select(f + c, 1);

                            MessageBox.Show(" Sintaksna greška u programskoj liniji " + (j + l * k).ToString() + ". ",
                                            " Sintaksna greška !",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);

                            e.Handled = true;
                        }
                        //
                        //
                        //
                    }
                }
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                Izvorni_Program.SelectAll();
            }

        }

        void Numerisani_ProgramKeyPress(object sender, KeyPressEventArgs e)
        {
            if (Numerisani_Program.Text != "")
            {
                int First_Char_Index = Numerisani_Program.GetFirstCharIndexOfCurrentLine();
                int Current_Line_Index = Numerisani_Program.GetLineFromCharIndex( First_Char_Index );

                int End_Of_Current_Line =
                    First_Char_Index + Numerisani_Program.Lines[Current_Line_Index].Length;

                int Current_Line_Length =
                    (Numerisani_Program.Lines[Current_Line_Index].Replace( "\t", "        " )).Length;

                if (e.KeyChar == (char)Keys.Tab)
                {
                    Current_Line_Length += 8;

                    if (Current_Line_Length > (int)Maksimalno_Karaktera.Value)
                        e.Handled = true;
                }
                else if (
                    Current_Line_Length == (int)Maksimalno_Karaktera.Value &&
                    e.KeyChar != (char)Keys.Back &&
                    e.KeyChar != (char)Keys.Enter &&
                    e.KeyChar != (char)Keys.Return
                )
                {
                    e.Handled = true;
                }
                else if (Proveri_Sintaksu_Finalnog_Dokumenta.Checked &&
                        Numerisani_Program.SelectionStart == End_Of_Current_Line &&
                        (e.KeyChar == (char)Keys.Return ||
                         e.KeyChar == (char)Keys.Enter)
                       )
                {
                    if (Numerisani_Program.Lines[Current_Line_Index].Trim() != string.Empty)
                    {
                        //
                        // Check syntax
                        //
                        string Line = Numerisani_Program.Lines[Current_Line_Index] + "\r\n";

                        Basic_Parser.Open(ref Line);

                        ParseMessage Syntax_Ok = ParseMessage.TokenRead;

                        while (Syntax_Ok != ParseMessage.Accept && !(Syntax_Ok.ToString().Contains("Error")))
                        {
                            Syntax_Ok = Basic_Parser.Parse();
                        }

                        if (Syntax_Ok != ParseMessage.Accept)
                        {
                            int l = Current_Line_Index;
                            int c = Basic_Parser.CurrentPosition().Column;
                            int f = Numerisani_Program.GetFirstCharIndexFromLine( l );
                            int j = (int)Broj_Prve_Linije.Value;
                            int k = (int)Korak.Value;


                            Numerisani_Program.Select(f + c, 1);

                            MessageBox.Show(" Sintaksna greška u programskoj liniji " + (j + l * k).ToString() + ". ",
                                            " Sintaksna greška !",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);

                            e.Handled = true;
                        }
                        //
                        //
                        //
                    }
                }
            }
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
                                MessageBox.Show("Programski kod je kraći za " +
                                                B.ToString() + " bajtova.   \n",
                                                " Obaveštenje o stepenu kompresije programskog koda ",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);
                        }
                        OK = Proveri_Dužinu_Reda();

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

                Numerisani_Program.Select();
                Numerisani_Program.ScrollToCaret();
            }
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
            IMAGE_LOAD_DIALOG.FileName = "Select document";
            IMAGE_LOAD_DIALOG.DefaultExt = "bmp";
            IMAGE_LOAD_DIALOG.Filter = "Monochrome bitmap images|*.bmp|All files|*.*";
            IMAGE_LOAD_DIALOG.Title = "Select monochrome image";
            IMAGE_LOAD_DIALOG.SupportMultiDottedExtensions = true;
            IMAGE_LOAD_DIALOG.RestoreDirectory = true;
            IMAGE_LOAD_DIALOG.Multiselect = false;



            DialogResult result = IMAGE_LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                Bitmap ORG = new Bitmap( IMAGE_LOAD_DIALOG.FileName );

                if (ORG.PixelFormat != PixelFormat.Format1bppIndexed)
                    MessageBox.Show("Selected image is not in correct format.   \n\n" +
                                    "Check image collor format.   \n\n" +
                                    "Only black and white monochrome images,   \n\n" +
                                    "one bit per pixel, 1bpp image pixel format.   \n\n",
                                    "Image format error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                else if (ORG.Width > 255 || ORG.Height > 255)
                    MessageBox.Show("Selected image is not in correct format.   \n\n" +
                                    "Check image width and height.   \n\n" +
                                    "Raster image max size 255 x 255 pixels   \n\n" +
                                    "Sprite image exact size 16 x 16 pixels   \n\n" +
                                    "Font image exact size 8 x 8 pixels   \n\n",
                                    "Image format error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                else
                {
                    IMAGE_PICTUREBOX.Image = ORG;

                    Refresh();

                    UPDATE_IMAGE_EXPORT_DOCUMENT();
                }
            }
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
                    SAVE_DIALOG.Filter = "Basic documents|*.basic.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = "Basic source documents|*.osnovni.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic source program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (IMAGE_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = "Hexdump documents|*.hexdump.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Hex dump program code";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (IMAGE_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Assembler program code";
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
                MessageBox.Show(" Basic line numbers must be set   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = "Basic TAP documents|*.basic.tap|Text documents|*.txt|All documents|*.*";
                SAVE_TAP_DIALOG.Title = "Select TAP document to save BASIC program";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Folder path
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // File Name
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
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
                            Replace("ž", "");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Increase length of file name up to ten letters
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // If File Name contains any of
                            // Š š Đ đ Č č Ć ć Ž ž characters
                            // Characters replacement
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
                            MessageBox.Show(" Max length of TAP file name is ten characters.",
                                            " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
                IMAGE_EXPORT_GROUP_BOX.Text = "HEX DUMP";

                IMAGE_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";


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
                IMAGE_EXPORT_GROUP_BOX.Text = "ASSEMBLER PROGRAM";

                IMAGE_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                IMAGE_EXPORT_GROUP_BOX.Text = "BASIC PROGRAM";

                IMAGE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";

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

        void UPDATE_IMAGE_EXPORT_DOCUMENT()
        {
            //
            // Convert image to object code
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
            // Create Hexdump document
            //
            HEXDUMP.Clear();

            IMAGE_TO_HEXDUMP hd = new IMAGE_TO_HEXDUMP();

            HEXDUMP.Lines = hd.Convert_TO_HEXDUMP(Image_Code,
                                                   Image_Start_Address,
                                                   Use_Image_Compression).Split('\n');
            ;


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

                IMAGE_EXPORT_DOCUMENT.Lines = BASIC.Lines;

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
                        MessageBox.Show("   Program Line Number Greater Than 63999.   \n\n" +
                                        "   Check first line number and step value inside options.   \n\n",
                                        " Error !",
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
            // Clear Sprite
            //
            Sprite_Table.Clear(Sprite_Pencil_Rubber);

            //
            // Initialize Sprite Bits
            //
            int x = 0;
            int y = 0;
            for (x = 0; x < 16; x++)
            {
                for (y = 0; y < 16; y++)
                {
                    //
                    // -1 empty cell  bit = 0
                    //  1 filled cell bit = 1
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
            // Initialize Sprite Bits copy
            //
            x = 0;
            y = 0;
            for (x = 0; x < 16; x++)
            {
                for (y = 0; y < 16; y++)
                {
                    //
                    // -1 empty cell  bit = 0
                    //  1 filled cell bit = 1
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
            if (
                e.ClickedItem.Text == "Point" ||
                e.ClickedItem.Text == "Line" ||
                e.ClickedItem.Text == "Rectangle" ||
                e.ClickedItem.Text == "Filled Rectangle" ||
                e.ClickedItem.Text == "Fill Area" ||
                e.ClickedItem.Text == "Rubber"
            )
            {
                switch (Sprite_Drawing_Option)
                {
                    case "Point":
                        SPRITE_Point.Checked = false;
                        break;
                    case "Line":
                        SPRITE_Line.Checked = false;
                        break;
                    case "Rectangle":
                        SPRITE_Rectangle.Checked = false;
                        break;
                    case "Filled Rectangle":
                        SPRITE_Filled_Rectangle.Checked = false;
                        break;
                    case "Fill Area":
                        SPRITE_Fill_Area.Checked = false;
                        break;
                    case "Rubber":
                        SPRITE_Rubber.Checked = false;
                        break;
                }
                switch (e.ClickedItem.Text)
                {
                    case "Point":
                        Sprite_Drawing_Option = "Point";
                        SPRITE_Point.Checked = true;
                        break;
                    case "Line":
                        Sprite_Drawing_Option = "Line";
                        SPRITE_Line.Checked = true;
                        break;
                    case "Rectangle":
                        Sprite_Drawing_Option = "Rectangle";
                        SPRITE_Rectangle.Checked = true;
                        break;
                    case "Filled Rectangle":
                        Sprite_Drawing_Option = "Filled Rectangle";
                        SPRITE_Filled_Rectangle.Checked = true;
                        break;
                    case "Fill Area":
                        Sprite_Drawing_Option = "Fill Area";
                        SPRITE_Fill_Area.Checked = true;
                        break;
                    case "Rubber":
                        Sprite_Drawing_Option = "Rubber";
                        SPRITE_Rubber.Checked = true;
                        break;
                }
            }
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
            // Draw grid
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
            // Draw Sprite Bits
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
                SPRITE_EXPORT_GROUP_BOX.Text = "HEX DUMP";

                SPRITE_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";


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
                SPRITE_EXPORT_GROUP_BOX.Text = "ASSEMBLER PROGRAM";

                SPRITE_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                SPRITE_EXPORT_GROUP_BOX.Text = "BASIC PROGRAM";

                SPRITE_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";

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
            //
            // Copy SPRITE bits to Sprite Byte Array,
            //
            string Sprite_Bytes = string.Empty;

            Sprite_Bytes = COPY_SPRITE_BITS_TO_BYTES();

            //
            // Update export document
            //

            //
            // Create Hexdump document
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
                        MessageBox.Show("   Program Line Number Greater Than 63999.   \n\n" +
                                        "   Check first line number and step value inside options.   \n\n",
                                        " Error !",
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
                    SAVE_DIALOG.Filter = "Basic documents|*.basic.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = "Basic source documents|*.osnovni.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic source program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (SPRITE_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = "Hexdump documents|*.hexdump.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Hex dump program code";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (SPRITE_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Assembler program code";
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
                MessageBox.Show(" Basic line numbers must be set   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = "Basic TAP documents|*.basic.tap|Text documents|*.txt|All documents|*.*";
                SAVE_TAP_DIALOG.Title = "Select TAP document to save BASIC program";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Folder path
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // File Name
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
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
                            Replace("ž", "");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Increase length of file name up to ten letters
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // If File Name contains any of
                            // Š š Đ đ Č č Ć ć Ž ž characters
                            // Characters replacement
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
                            MessageBox.Show(" Max length of TAP file name is ten characters.",
                                            " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
            SAVE_DIALOG.Filter = "Sprite documents|*.sprite.txt|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save Sprite object code";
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
            LOAD_DIALOG.Filter = "Sprite documents|*.sprite.txt|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select document to load Sprite object code";
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            LOAD_DIALOG.RestoreDirectory = true;

            DialogResult result = LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                string Sprite_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                //
                // Sprite bytes to bits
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
            SAVE_DIALOG.Filter = "Sprite image documents|*.sprite.bmp|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save Sprite image";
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
            LOAD_DIALOG.Filter = "Sprite image documents|*.sprite.bmp|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select Sprite image to load";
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
            // Clear Letter
            //
            Letter_Table.Clear(Letter_Pencil_Rubber);

            //
            // Initialize Letter Bits
            //
            int x = 0;
            int y = 0;
            for (x = 0; x < 8; x++)
            {
                for (y = 0; y < 8; y++)
                {
                    //
                    // -1 empty cell  bit = 0
                    //  1 filled cell bit = 1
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
            // Initialize Letter Bits copy
            //
            x = 0;
            y = 0;
            for (x = 0; x < 8; x++)
            {
                for (y = 0; y < 8; y++)
                {
                    //
                    // -1 empty cell  bit = 0
                    //  1 filled cell bit = 1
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
            // Initialize Font Bits
            //
            int x = 0;
            int y = 0;
            for (y = 0; y < 256; y++)
            {
                for (x = 0; x < 8; x++)
                {
                    //
                    // -1 empty cell  bit = 0
                    //  1 filled cell bit = 1
                    //
                    Font_Bits[x, y] = -1;
                }
            }

            REDRAW_FONT_BITS();

            //
            // Font letter counter
            //
            // Free letter position inside
            // font table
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
            if (
                e.ClickedItem.Text == "Point" ||
                e.ClickedItem.Text == "Line" ||
                e.ClickedItem.Text == "Rectangle" ||
                e.ClickedItem.Text == "Filled Rectangle" ||
                e.ClickedItem.Text == "Fill Area" ||
                e.ClickedItem.Text == "Rubber"
            )
            {
                switch (Letter_Drawing_Option)
                {
                    case "Point":
                        LETTER_Point.Checked = false;
                        break;
                    case "Line":
                        LETTER_Line.Checked = false;
                        break;
                    case "Rectangle":
                        LETTER_Rectangle.Checked = false;
                        break;
                    case "Filled Rectangle":
                        LETTER_Filled_Rectangle.Checked = false;
                        break;
                    case "Fill Area":
                        LETTER_Fill_Area.Checked = false;
                        break;
                    case "Rubber":
                        LETTER_Ruber.Checked = false;
                        break;
                }
                switch (e.ClickedItem.Text)
                {
                    case "Point":
                        Letter_Drawing_Option = "Point";
                        LETTER_Point.Checked = true;
                        break;
                    case "Line":
                        Letter_Drawing_Option = "Line";
                        LETTER_Line.Checked = true;
                        break;
                    case "Rectangle":
                        Letter_Drawing_Option = "Rectangle";
                        LETTER_Rectangle.Checked = true;
                        break;
                    case "Filled Rectangle":
                        Letter_Drawing_Option = "Filled Rectangle";
                        LETTER_Filled_Rectangle.Checked = true;
                        break;
                    case "Fill Area":
                        Letter_Drawing_Option = "Fill Area";
                        LETTER_Fill_Area.Checked = true;
                        break;
                    case "Rubber":
                        Letter_Drawing_Option = "Rubber";
                        LETTER_Ruber.Checked = true;
                        break;
                }
            }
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
            // Draw grid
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
            // Draw Font Bits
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
                FONT_EXPORT_GROUP_BOX.Text = "HEX DUMP";

                FONT_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";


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
                FONT_EXPORT_GROUP_BOX.Text = "ASSEMBLER PROGRAM";

                FONT_SAVE_TAP_DOCUMENT.Text = "Export to assembler TAP document";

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
                FONT_EXPORT_GROUP_BOX.Text = "BASIC PROGRAM";

                FONT_SAVE_TAP_DOCUMENT.Text = "Export to basic TAP document";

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
            //
            // Copy FONT bits to Font Byte Array,
            //
            string Font_Bytes = string.Empty;

            if (FONT_Export_Document == "Letter")
                Font_Bytes = COPY_LETTER_BITS_TO_BYTES();
            else
                Font_Bytes = COPY_FONT_BITS_TO_BYTES();
            //
            // Update export document
            //

            //
            // Create Hexdump document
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
            // Get font byte from font bits
            // in reverse order , ORAO font bit numbering !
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
            // Get font byte from font bits
            // in reverse order , ORAO font bit numbering !
            //
            for (y = 0; y < 256; y++)
            {
                Bits = string.Empty;

                for (x = 0; x < 8; x++)
                {
                    //
                    //	Upper case letter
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
                        MessageBox.Show("   Program Line Number Greater Than 63999.   \n\n" +
                                        "   Check first line number and step value inside options.   \n\n",
                                        " Error !",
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
                    SAVE_DIALOG.Filter = "Basic documents|*.basic.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
                else
                {
                    SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO OSNOVNI";
                    SAVE_DIALOG.FileName = "Select document";
                    SAVE_DIALOG.DefaultExt = "osnovni.txt";
                    SAVE_DIALOG.Filter = "Basic source documents|*.osnovni.txt|Text documents|*.txt|All documents|*.*";
                    SAVE_DIALOG.Title = "Select document to save Basic source program code";
                    SAVE_DIALOG.SupportMultiDottedExtensions = true;
                    SAVE_DIALOG.RestoreDirectory = true;
                }
            }
            else if (FONT_HEXDUMP_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO HEXDUMP";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "hexdump.txt";
                SAVE_DIALOG.Filter = "Hexdump documents|*.hexdump.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Hex dump program code";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;
            }
            else if (FONT_ASSEMBLER_BUTTON.Checked)
            {
                SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO ASSEMBLER";
                SAVE_DIALOG.FileName = "Select document";
                SAVE_DIALOG.DefaultExt = "assembler.txt";
                SAVE_DIALOG.Filter = "Assembler documents|*.assembler.txt|Text documents|*.txt|All documents|*.*";
                SAVE_DIALOG.Title = "Select document to save Assembler program code";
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
                MessageBox.Show(" Basic line numbers must be set   \n" +
                                " before exporting to TAP document.   ",
                                " Error !",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            else
            {

                bool OK = false;

                SAVE_TAP_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO TAP";
                SAVE_TAP_DIALOG.FileName = "Select TAP document";
                SAVE_DIALOG.DefaultExt = "basic.tap";
                SAVE_TAP_DIALOG.Filter = "Basic TAP documents|*.basic.tap|Text documents|*.txt|All documents|*.*";
                SAVE_TAP_DIALOG.Title = "Select TAP document to save BASIC program";
                SAVE_DIALOG.SupportMultiDottedExtensions = true;
                SAVE_DIALOG.RestoreDirectory = true;

                while (!OK)
                {
                    DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        string File_Path = SAVE_TAP_DIALOG.FileName;

                        // Folder path
                        string[] ND = File_Path.Split( '\\' );
                        string Folder = string.Empty;
                        for (int i = 0; i < ND.Length - 1; i++)
                        {
                            Folder += ND[i] + "\\";
                        }

                        // File Name
                        string File_Name = File_Path.Replace( Folder, "" );
                        ND = File_Name.Split('.');
                        File_Name = ND[0];

                        string Basic_Program_Name = File_Name;

                        //
                        // Set ORAO YUSCII code page
                        // characters replacement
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
                            Replace("ž", "");

                        if (Basic_Program_Name.Length < 11)
                        {
                            // Increase length of file name up to ten letters
                            while (Basic_Program_Name.Length < 10)
                            {
                                Basic_Program_Name += " ";
                            }

                            //
                            // If File Name contains any of
                            // Š š Đ đ Č č Ć ć Ž ž characters
                            // Characters replacement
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
                            MessageBox.Show(" Max length of TAP file name is ten characters.",
                                            " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
            SAVE_TAP_DIALOG.Filter = "Assembler TAP documents|*.assembler.tap|Text documents|*.txt|All documents|*.*";
            SAVE_TAP_DIALOG.Title = "Select TAP document to save ASSEMBLER program";
            SAVE_DIALOG.SupportMultiDottedExtensions = true;
            SAVE_DIALOG.RestoreDirectory = true;

            while (!OK)
            {
                DialogResult result = SAVE_TAP_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string File_Path = SAVE_TAP_DIALOG.FileName;

                    // Folder path
                    string[] ND = File_Path.Split( '\\' );
                    string Folder = string.Empty;
                    for (int i = 0; i < ND.Length - 1; i++)
                    {
                        Folder += ND[i] + "\\";
                    }

                    // File Name
                    string File_Name = File_Path.Replace( Folder, "" );
                    ND = File_Name.Split('.');
                    File_Name = ND[0];

                    string Assembler_Program_Name = File_Name;

                    //
                    // Set ORAO YUSCII code page
                    // characters replacement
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
                        Replace("ž", "");

                    if (Assembler_Program_Name.Length < 11)
                    {
                        // Increase length of file name up to ten letters
                        while (Assembler_Program_Name.Length < 10)
                        {
                            Assembler_Program_Name += " ";
                        }

                        //
                        // If File Name contains any of
                        // Š š Đ đ Č č Ć ć Ž ž characters
                        // Characters replacement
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
                        MessageBox.Show(" Max length of TAP file name is ten characters.",
                                        " Error !",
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
            SAVE_DIALOG.Filter = "Letter documents|*.letter.txt|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save letter object code";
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
            LOAD_DIALOG.Filter = "Letter documents|*.letter.txt|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select document to load letter object code";
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            LOAD_DIALOG.RestoreDirectory = true;

            DialogResult result = LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                string Letter_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                //
                // Letter bytes to bits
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
            SAVE_DIALOG.Filter = "Letter image documents|*.letter.bmp|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save letter image";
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
            LOAD_DIALOG.Filter = "Letter image documents|*.letter.bmp|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select letter image to load";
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
                LOAD_DIALOG.Filter = "Letter documents|*.letter.txt|Text documents|*.txt|All documents|*.*";
                LOAD_DIALOG.Title = "Select document to load letter object code";
                LOAD_DIALOG.SupportMultiDottedExtensions = true;
                LOAD_DIALOG.RestoreDirectory = true;

                DialogResult result = LOAD_DIALOG.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string Letter_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                    //
                    // Letter bytes to Font bits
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
                MessageBox.Show(" ORAO character set limit is 32 characters.   \n\n\n",
                                " Warning !", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                // Erase Font bits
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
                MessageBox.Show(" \n\n\n There is no any letter to erase.   \n\n\n",
                                " Warning !", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show(" \n\n\n There is no any letter to erase.   \n\n\n",
                                " Warning !", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        void FONT_I_O_SAVEClick(object sender, EventArgs e)
        {
            Encoding YUSCII = Encoding.GetEncoding( "windows-1251" );

            SAVE_DIALOG.InitialDirectory = Directory.GetCurrentDirectory() + "\\ORAO FONTS";
            SAVE_DIALOG.FileName = "Select document";
            SAVE_DIALOG.DefaultExt = "font.txt";
            SAVE_DIALOG.Filter = "Font documents|*.font.txt|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save font object code";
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
            LOAD_DIALOG.Filter = "Font documents|*.font.txt|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select document to load font object code";
            LOAD_DIALOG.SupportMultiDottedExtensions = true;
            LOAD_DIALOG.RestoreDirectory = true;

            DialogResult result = LOAD_DIALOG.ShowDialog();

            if (result == DialogResult.OK)
            {
                string Font_Bytes = File.ReadAllText( LOAD_DIALOG.FileName, YUSCII );

                //
                // Font bytes to bits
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
            SAVE_DIALOG.Filter = "Font image documents|*.font.bmp|Text documents|*.txt|All documents|*.*";
            SAVE_DIALOG.Title = "Select document to save font image";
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
            LOAD_DIALOG.Filter = "Font image documents|*.font.bmp|Text documents|*.txt|All documents|*.*";
            LOAD_DIALOG.Title = "Select font image to load";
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
                case 0: // MOS_6502 ASSEMBLER
                    RunAssemblerInEmulator(autoStart, enterBasic);
                    break;

                case 2: // IMAGE IMPORTER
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

                case 3: // SPRITE DESIGNER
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

                case 4: // FONT DESIGNER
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
                    " Basic line numbers must be set   \n" +
                    " before sending program to emulator.   ",
                    " Error !",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(basicText))
                return;

            string yusciiText = ConvertToYuscii(basicText);
            GLAVNI_TAB.SelectedIndex = 5;
            _emulatorControl.RunBasicCode(yusciiText, coldReset: true, autoStart: autoStart);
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
            _emulatorControl.RunMachineCode(segments, startAddress, coldReset: true, autoStart: autoStart, enterBasic: enterBasic);
        }

        private void RunAssemblerInEmulator(bool autoStart, bool enterBasic = false)
        {
            if (ASSEMBLER_BASIC_BUTTON.Checked)
            {
                if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
                {
                    MessageBox.Show(
                        " Basic line numbers must be set   \n" +
                        " before sending program to emulator.   ",
                        " Error !",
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
            _emulatorControl.RunBasicCode(yusciiText, coldReset: true, autoStart: autoStart);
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
                .Replace("ž", "");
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
                this.Text = " ORAO   MOS   6502   ASSEMBLER";
            }
            else if (GLAVNI_TAB.SelectedIndex == 1)
            {
                this.Text = " ORAO   BASIC   TEXT   EDITOR";
            }
            else if (GLAVNI_TAB.SelectedIndex == 2)
            {
                this.Text = " ORAO   IMAGE   TO   CODE";
            }
            else if (GLAVNI_TAB.SelectedIndex == 3)
            {
                this.Text = " ORAO   SPRITE   DESIGNER";
            }
            else if (GLAVNI_TAB.SelectedIndex == 4)
            {
                this.Text = " ORAO   FONT   DESIGNER";
            }
            else if (GLAVNI_TAB.SelectedIndex == 5)
            {
                this.Text = " ORAO   EMULATOR";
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
                _emulatorControl.SetPaused(false);
                _emulatorControl.FocusScreen();
            }
            else
            {
                _emulatorControl.SetPaused(true);
            }
        }
        #endregion

        //
        //
        //
        #region-   CREATE WAV ARCHIVE   -
        private void CREATE_WAV_ARCHIVE_Click(object sender, EventArgs e)
        {
            Start_Orao_Wav_Creator();
        }

        void Start_Orao_Wav_Creator()
        {
            Process Emulator = new Process();
            Emulator.StartInfo.UseShellExecute = true;
            Emulator.StartInfo.FileName = "OraoWavCreator.exe";
            Emulator.StartInfo.WorkingDirectory = Directory.GetCurrentDirectory() + "\\EXTERNAL TOOLS";
            Emulator.Start();
        }
        #endregion
    }
}