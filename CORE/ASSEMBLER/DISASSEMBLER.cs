/******************************************************************************
 * Class name    : DISASSEMBLER                                               *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 1.7.2018                                                   *
 * Time created  : 9:02                                                       *
 *                                                                            *
 *                                                                            *
 * Class Description : Ova klasa služi za disasembliranje i sintaksnu         *
 *                     proveru jedne linije asemblerskog koda.                *
 *                                                                            *
 *                     Checks :                                               *
 *                     - Missing label start and end ':' characters           *
 *                     - Missing label name, empty label ::                   *
 *                     - Missing ADDRESS value '"' character                  *
 *                     - Missing brackets '(' & ')' character                 *
 *                     - Mnemonic syntax check                                *
 *                     - Operand  syntax                                      *
 *                     - Operand ADDRESSing mode check                        *
 *                     - Operand ADDRESS value check                          *
 *                                                                            *
 *                     After syntax check, returns disassembled line of       *
 *                     assembler program code as Dissasembly structure :      *
 *                                                                            *
 *                                                                            *
 * 			Disassembled Line of Assembler Code Structure                     *
 *                                                                            *
 *			public struct Disassembly                                         *
 *			{                                                                 *
 *				// Current Line ADDRESS Bytes                                 *
 *				public string Current_Instruction_Memory_ADDRESS;             *
 *                                                                            *
 *				// Assembler Line fields                                      *
 *				public string Label;                                          *
 *				public string Mnemonic;                                       *
 *				public string Operand;                                        *
 *				public string Comment;                                        *
 *                                                                            *
 *				// Operand ADDRESS                                            *
 *				public string Operand_ADDRESS;                                *
 *				public string Operand_ADDRESS_Value;                          *
 *				public string Operand_ADDRESS_Value_Format;                   *
 *				public string Operand_ADDRESS_LL_Byte;                        *
 *				public string Operand_ADDRESS_HH_Byte;                        *
 *                                                                            *
 *				// ADDRESSing mode                                            *
 *				public string Mnemonic_ADDRESSing_Mode;                       *
 *                                                                            *
 *				// Opcode                                                     *
 *				public string Mnemonic_Opcode;                                *
 *                                                                            *
 *				// Number Of Instruction Bytes                                *
 *				public string Number_Of_Bytes;                                *
 *                                                                            *
 *				// Next Instruction Hexadecimal Memory ADDRESS                *
 *				public string Next_Instruction_Memory_ADDRESS;                *
 *                                                                            *
 *				// Assembler Code Syntax Check Flag                           *
 *				public string Syntax_Ok;                                      *
 *			}                                                                 *
 *                                                                            * 
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  1.7.2018  , Perić Željko                                  *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to its main purpose, this program is licensed              *
 * under the terms of 'Free Software' license agreement.                *
 *                                                                      *
 * If You do not know what those terms apply to                         *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by its author        *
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
 * 29.12.2026 - Faza 2 optimizacije *
 *   (Perić Željko with Gemini AI): *
 *   Uklonjena refleksija           *
 *   (GetMethod/Invoke) pri traženju*
 *   opcode-a; uveden direktan      *
 *   switch u metodi GetOpcode().   *
 ************************************
 * 27.12.2026 - Revizija komentara  *
 *   na srpskoj latinici            *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/


namespace ORAO_BASKET.CORE.ASSEMBLER
{
    /// <summary>
    /// Disasemblira i proverava sintaksu jedne linije
    /// asemblerskog programskog koda i vraća rezultat kao strukturu.
    /// </summary>
    public class DISASSEMBLER
    {

        #region-   Global variable declaration   -

        #region-   Mnemonic tables   -

        // Tabela svih mnemonika
        string [] Mnemonics = new string[56]{
            "ADC","AND","ASL","BCC","BCS","BEQ","BIT","BMI",
            "BNE","BPL","BRK","BVC","BVS","CLC","CLD","CLI",
            "CLV","CMP","CPX","CPY","DEC","DEX","DEY","EOR",
            "INC","INX","INY","JMP","JSR","LDA","LDX","LDY",
            "LSR","NOP","ORA","PHA","PHP","PLA","PLP","ROL",
            "ROR","RTI","RTS","SBC","SEC","SED","SEI","STA",
            "STX","STY","TAX","TAY","TSX","TXA","TXS","TYA"
        };

        //
        // Tabele mnemonika po načinu adresiranja
        //
        string [] ADDRESS_Mode_Implied = new string[25]{
            "BRK","CLC","CLD","CLI","CLV","DEX","DEY","INX",
            "INY","NOP","PHA","PHP","PLA","PLP","RTI","RTS",
            "SEC","SED","SEI","TAX","TAY","TSX","TXA","TXS",
            "TYA"
        };

        string [] ADDRESS_Mode_Relative = new string[8]{
            "BCC","BCS","BEQ","BMI","BNE","BPL","BVC","BVS"
        };

        string [] ADDRESS_Mode_Accumulator = new string[4]{
            "ASL","LSR","ROL","ROR"
        };

        string [] ADDRESS_Mode_Immediate = new string[11]{
            "ADC","AND","CMP","CPX","CPY","EOR","LDA","LDX",
            "LDY","ORA","SBC"
        };

        string [] ADDRESS_Mode_Absolute = new string[23]{
            "ADC","AND","ASL","BIT","CMP","CPX","CPY","DEC",
            "EOR","INC","JMP","JSR","LDA","LDX","LDY","LSR",
            "ORA","ROL","ROR","SBC","STA","STX","STY"
        };

        string [] ADDRESS_Mode_Absolute_X = new string[15]{
            "ADC","AND","ASL","CMP","DEC","EOR","INC","LDA",
            "LDY","LSR","ORA","ROL","ROR","SBC","STA"
        };

        string [] ADDRESS_Mode_Absolute_Y = new string[9]{
            "ADC","AND","CMP","EOR","LDA","LDX","ORA","SBC",
            "STA"
        };

        string [] ADDRESS_Mode_Zeropage = new string[21]{
            "ADC","AND","ASL","BIT","CMP","CPX","CPY","DEC",
            "EOR","INC","LDA","LDX","LDY","LSR","ORA","ROL",
            "ROR","SBC","STA","STX","STY"
        };

        string [] ADDRESS_Mode_Zeropage_X = new string[16]{
            "ADC","AND","ASL","CMP","DEC","EOR","INC","LDA",
            "LDY","LSR","ORA","ROL","ROR","SBC","STA","STY"
        };

        string [] ADDRESS_Mode_Zeropage_Y = new string[2]{
            "LDX","STX"
        };

        string [] ADDRESS_Mode_Indirect = new string[1]{
            "JMP"
        };


        string [] ADDRESS_Mode_Indirect_X = new string[8]{
            "ADC","AND","CMP","EOR","LDA","ORA","SBC","STA"
        };

        string [] ADDRESS_Mode_Indirect_Y = new string[8]{
            "ADC","AND","CMP","EOR","LDA","ORA","SBC","STA"
        };

        #endregion

        #endregion

        #region-   SYNTAX CHECK   -

        public MainForm.Disassembly Code_Syntax(string Code)
        {

            // Disasemblirana linija asemblerskog koda
            MainForm.Disassembly DASM = new MainForm.Disassembly();


            // Postavi početne DASM vrednosti

            #region
            DASM.Current_Instruction_Memory_ADDRESS = string.Empty;

            DASM.Label = string.Empty;
            DASM.Mnemonic = string.Empty;
            DASM.Operand = string.Empty;
            DASM.Comment = string.Empty;

            DASM.Operand_ADDRESS = string.Empty;
            DASM.Operand_ADDRESS_Value = string.Empty;
            DASM.Operand_ADDRESS_Value_Format = string.Empty;
            DASM.Operand_ADDRESS_LL_Byte = string.Empty;
            DASM.Operand_ADDRESS_HH_Byte = string.Empty;

            DASM.Mnemonic_ADDRESSing_Mode = string.Empty;

            DASM.Mnemonic_Opcode = string.Empty;

            DASM.Number_Of_Bytes = string.Empty;

            DASM.Next_Instruction_Memory_ADDRESS = string.Empty;

            DASM.Syntax_Ok = " Syntax OK";
            #endregion

            //
            // Sintaksna provera nedostajućih karaktera
            //
            #region
            // Proveri da li nedostaje ':' kod labele
            if (Code.Contains(":"))
            {
                // Traži nedostajuće ':' kod labele
                int c = 0;
                foreach (var element in Code)
                {
                    if (element == '"' || element == ';')
                        break;
                    if (element == ':')
                        c++;
                }
                if (c % 2 != 0)
                {
                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Missing Label ' : ' Character.   ";

                    return DASM;
                }
            }

            // Proveri da li nedostaje '"' kod vrednosti adrese
            if (Code.Contains('"'.ToString()))
            {
                // Traži nedostajuće '"' kod vrednosti adrese
                int c = 0;
                foreach (var element in Code)
                {
                    if (element == ';')
                        break;
                    if (element == '"')
                        c++;
                }
                if (c == 1)
                {
                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Missing ' " +
                        '"' +
                        " ' Character.   ";

                    return DASM;
                }
            }

            // Proveri da li nedostaju '(' ili ')'
            if (Code.Contains('(') || Code.Contains(')'))
            {
                // Traži karakter '('
                int c = 0;
                foreach (var element in Code)
                {
                    if (element == '"' || element == ';')
                        break;
                    if (element == '(')
                        c++;
                }
                // Traži karakter ')'
                foreach (var element in Code)
                {
                    if (element == '"' || element == ';')
                        break;
                    if (element == ')')
                        c--;
                }
                if (c != 0)
                {
                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Missing Bracket ( ) Character.   ";

                    return DASM;
                }
            }
            #endregion

            //
            // Izdvoj komentar, labelu, mnemonik i adresu operanda
            //
            #region
            //
            // Izdvoj komentar
            //

            // Ukloni razmake sa početka i kraja linije
            Code = Code.Trim();

            // Ako linija nije prazna i sadrži komentar
            if (Code != string.Empty && Code.Contains(";"))
            {
                DASM.Comment = Get_Comment(Code);

                // Ukloni komentar iz linije
                Code = Code.Replace(DASM.Comment, string.Empty);
            }

            //
            // Izdvoj labelu
            //

            // Ukloni razmake sa početka i kraja linije
            Code = Code.Trim();

            // Ako linija nije prazna i sadrži labelu
            if (Code != string.Empty && Code.StartsWith(":"))
            {
                DASM.Label = Get_Label(Code);

                if (DASM.Label != string.Empty)
                    Code = Code.Replace(DASM.Label, string.Empty);

                if (Code == string.Empty && !(DASM.Label.StartsWith(":DATA") ||
                                           DASM.Label.StartsWith(":END DATA")))
                {
                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Label Syntax Error.   \n\n" +
                        " Only :DATA: and :END DATA: labels " +
                        "are allowed to point to empty line.   ";

                    return DASM;
                }
                if (DASM.Label.Length == 2)
                {
                    // Proveri praznu labelu

                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Missing Label Name Error.   :???: \n\n" +
                        " Minimum Length Of Label Name Is One Character.   \n\n";

                    return DASM;
                }
            }

            //
            // Izdvoj mnemonik
            //

            // Ukloni razmake sa početka i kraja linije
            Code = Code.Trim();

            // Ako linija nije prazna i počinje mnemonikom
            if (Code != string.Empty && Code.Length > 2 &&
               Mnemonics.Contains(Code.Substring(0, 3)))
            {
                DASM.Mnemonic = Get_Mnemonic(Code);

                if (DASM.Mnemonic != string.Empty)
                    Code = Code.Remove(0, 3);
            }

            //
            // Izdvoj operand
            //

            // Ukloni razmake sa početka i kraja linije
            Code = Code.Trim();

            if (Code != string.Empty)
            {
                DASM.Operand = Get_Operand(Code);

                if (DASM.Operand != string.Empty)
                    Code = Code.Replace(DASM.Operand, string.Empty);

            }

            //
            // Izdvoj adresu operanda
            //
            DASM.Operand = DASM.Operand.Trim();

            if (DASM.Operand != string.Empty)
            {
                DASM.Operand_ADDRESS = Get_Operand_ADDRESS(DASM.Operand);


                if (DASM.Operand_ADDRESS.Contains("Error"))
                {
                    DASM.Syntax_Ok = DASM.Operand_ADDRESS;

                    return DASM;
                }
            }

            #endregion

            //
            // Sintaksna provera operanda
            //
            #region

            //
            // Proveri sintaksu operanda
            //
            if ((DASM.Label == ":START ADDRESS:" ||
                DASM.Label.StartsWith(":DATA") ||
                DASM.Label.StartsWith(":END DATA")) && DASM.Mnemonic != string.Empty)
            {
                // Vrati rezultat
                DASM.Syntax_Ok =
                    " Syntax Error.   \n\n" +
                    " Mnemonic can't be placed in line starting with   \n" +
                    " labels :START ADDRESS: , :DATA: and :END DATA:   \n\n";

                return DASM;
            }
            else if (DASM.Mnemonic != string.Empty && DASM.Operand != string.Empty)
            {
                string operand = DASM.Operand;

                if (DASM.Operand_ADDRESS != string.Empty)
                    operand = operand.Replace(DASM.Operand_ADDRESS, string.Empty);

                operand = operand.Replace(" ", string.Empty);

                //
                // Dozvoljena sintaksa operanda
                //
                if (operand != string.Empty &&
                   operand != "A" &&
                   operand != "#" &&
                   operand != "(,X)" &&
                   operand != "(),Y" &&
                   operand != "()" &&
                   operand != ",X" &&
                   operand != ",Y")
                {

                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Operand Syntax Error.   \n\n" +
                        " Unrecognizable Operand Format.   \n\n" +
                        " Possible Operand Formats :   \n\n" +
                        " ADDRESS mode   Operand format   \n\n" +
                        "  Relative          $HHLL     \n" +
                        "  Accumulator       A         \n" +
                        "  Absolute          $HHLL     \n" +
                        "  Absolute X        $HHLL,X   \n" +
                        "  Absolute Y        $HHLL,Y   \n" +
                        "  Implied           null      \n" +
                        "  Immediate         #$BB      \n" +
                        "  Indirect          ($HHLL)   \n" +
                        "  Indirect X        ($LL,X)   \n" +
                        "  Indirect Y        ($LL),Y   \n" +
                        "  Zero page         $LL       \n" +
                        "  Zero page X       $LL,X     \n" +
                        "  Zero page Y       $LL,Y     \n\n";

                    return DASM;
                }
            }
            else if (DASM.Mnemonic == string.Empty && DASM.Operand != string.Empty)
            {
                string operand = DASM.Operand;

                if (DASM.Operand_ADDRESS != string.Empty)
                    operand = operand.Replace(DASM.Operand_ADDRESS, string.Empty);

                operand = operand.Replace(" ", string.Empty);

                if (operand != string.Empty)
                {
                    // Vrati rezultat
                    DASM.Syntax_Ok =
                        " Syntax Error.   \n\n" +
                        " Unrecognizable Sequence Of Characters Inside Line.   \n\n" +
                        " " + operand.ToString().Trim() + " ???   \n\n";

                    return DASM;
                }
            }

            #endregion

            //
            // Izdvoj operand ADDRESS Value,
            // heksadecimalni format adrese operanda,
            // i HH i LL bajt adrese operanda
            //
            #region

            //
            // Izdvoj adresu operanda value
            //
            DASM.Operand_ADDRESS = DASM.Operand_ADDRESS.Trim();

            if (DASM.Operand_ADDRESS != string.Empty)
            {
                DASM.Operand_ADDRESS_Value =
                    Get_Operand_ADDRESS_Value(DASM.Operand_ADDRESS,
                                             DASM.Mnemonic,
                                             DASM.Label);

                if (DASM.Operand_ADDRESS_Value.Contains("Error"))
                {
                    DASM.Syntax_Ok = DASM.Operand_ADDRESS_Value;

                    return DASM;
                }
            }

            //
            // Izdvoj operand ADDRESS Value Hexadecimal Format
            //
            //
            // $LL   vrednost < 256 ($FF+1)
            //
            // $HHLL vrednost > 255 ($FF)
            //
            // Ako je način adresiranja neposredan ('#')
            //
            // $LL vrednost < 256 ($FF+1)
            //
            // Ako je način adresiranja implicitan
            //
            // prazan string
            //
            // Ako je operand akumulator AC (jednobajtna instrukcija)
            //
            // A
            //
            // Svaki drugi format je greška
            //

            //
            // Proveri vrednost adrese
            //
            // value = null, implicitno adresiranje
            //
            // value = 'A', operand je akumulator AC
            //
            // 0 <= vrednost <= FFFF heksadecimalno
            //
            // 0 <= vrednost <= 65535 decimalno
            // 
            // Svaka druga vrednost je greška
            //

            if (DASM.Operand_ADDRESS_Value != string.Empty)
            {
                DASM.Operand_ADDRESS_Value_Format =
                    Get_Operand_ADDRESS_Value_Format(DASM.Operand_ADDRESS, DASM.Operand_ADDRESS_Value);

                if (DASM.Operand_ADDRESS_Value_Format.Contains("Error"))
                {
                    DASM.Syntax_Ok = DASM.Operand_ADDRESS_Value_Format;

                    return DASM;
                }
            }

            //
            // Izdvoj HH i LL bajt adrese
            //
            if (!ADDRESS_Mode_Relative.Contains(DASM.Mnemonic) && DASM.Operand_ADDRESS_Value != string.Empty && DASM.Operand_ADDRESS_Value[0] != ':')
            {
                DASM.Operand_ADDRESS_LL_Byte = Get_Operand_ADDRESS_LL_Byte(DASM.Operand_ADDRESS_Value_Format, DASM.Operand_ADDRESS_Value);

                DASM.Operand_ADDRESS_HH_Byte = Get_Operand_ADDRESS_HH_Byte(DASM.Operand_ADDRESS_Value_Format, DASM.Operand_ADDRESS_Value);
            }


            #endregion

            //
            // Odredi način adresiranja, broj bajtova i opkod
            //
            #region

            if (DASM.Mnemonic != string.Empty)
            {
                //
                // Proveri mnemonik u odnosu na način adresiranja
                //

                DASM.Mnemonic_ADDRESSing_Mode =
                    Check_Mnemonic_vs_ADDRESS_Mode(DASM.Label,
                                                  DASM.Mnemonic,
                                                  DASM.Operand,
                                                  DASM.Operand_ADDRESS,
                                                  DASM.Operand_ADDRESS_Value_Format);

                if (DASM.Mnemonic_ADDRESSing_Mode.Contains("Error"))
                {
                    DASM.Syntax_Ok = DASM.Mnemonic_ADDRESSing_Mode;

                    return DASM;
                }
                else
                {

                    #region-   Get number of Bytes   -

                    switch (DASM.Mnemonic_ADDRESSing_Mode)
                    {
                        case "Relative":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "Accumulator":
                            DASM.Number_Of_Bytes = "1";
                            break;
                        case "Absolute":
                            DASM.Number_Of_Bytes = "3";
                            break;
                        case "Absolute,X":
                            DASM.Number_Of_Bytes = "3";
                            break;
                        case "Absolute,Y":
                            DASM.Number_Of_Bytes = "3";
                            break;
                        case "Implied":
                            DASM.Number_Of_Bytes = "1";
                            break;
                        case "Immediate":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "Indirect":
                            DASM.Number_Of_Bytes = "3";
                            break;
                        case "(Indirect,X)":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "(Indirect),Y":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "Zeropage":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "Zeropage,X":
                            DASM.Number_Of_Bytes = "2";
                            break;
                        case "Zeropage,Y":
                            DASM.Number_Of_Bytes = "2";
                            break;
                    }
                    #endregion


                    #region-   Get Opcode   -

                    DASM.Mnemonic_Opcode = GetOpcode(DASM.Mnemonic, DASM.Mnemonic_ADDRESSing_Mode);

                    #endregion
                }
            }
            else
            {
                //
                // Odredi broj bajtova za DATA linije
                //
                if (DASM.Label == string.Empty || DASM.Label != ":START ADDRESS:")
                {
                    string ADDRESS_value = DASM.Operand_ADDRESS_Value;

                    string nb = (ADDRESS_value.Length/2).ToString();

                    DASM.Number_Of_Bytes = nb;
                }
            }

            #endregion

            // Vrati rezultat DASM value
            return DASM;
        }

        #endregion

        #region-   Get Comment, Label, Mnemonic, Operand and ADDRESS  -

        string Get_Comment(string Code)
        {
            string comment = string.Empty;

            // Pronađi tačku-zarez (';') u liniji
            while (Code[0] != ';')
            {
                Code = Code.Remove(0, 1);
            }

            comment = Code;

            return comment;
        }

        string Get_Label(string Code)
        {
            string label = string.Empty;

            string c = string.Empty;

            c = Code;

            // Izdvoj i ukloni labelu sa početka stringa c
            label = string.Empty;
            label += c[0].ToString();
            c = c.Remove(0, 1);
            while (c[0] != ':')
            {
                label += c[0].ToString();
                c = c.Remove(0, 1);
            }
            label += c[0].ToString();
            c = c.Remove(0, 1);
            c = c.Trim();

            return label;
        }

        string Get_Mnemonic(string Code)
        {
            string mnemonic = string.Empty;

            mnemonic = Code.Substring(0, 3);

            return mnemonic;
        }

        string Get_Operand(string Code)
        {
            string operand = string.Empty;

            operand = Code;

            return operand;
        }

        string Get_Operand_ADDRESS(string Operand)
        {
            // Prvi karakter adrese operanda
            char [] first_char = new char[5]{'A',':','$','%','"'};

            // Heksadecimalni karakteri adrese
            const string hexadecimal_char = "0123456789ABCDEF";

            // Decimalni karakteri adrese
            const string integer_char = "0123456789";

            string ADDRESS = string.Empty;

            string o = string.Empty;

            o = Operand;

            while (o.Length > 0 && (!first_char.Contains(o[0])))
            {
                o = o.Remove(0, 1);
            }

            // Proveri prvi karakter operanda
            if (o.Length > 0 && first_char.Contains(o[0]))
            {

                // Ako je način adresiranja implicitan single byte instruction
                // Operand je akumulator
                if (o[0] == 'A' && o.Length == 1)
                {
                    ADDRESS += o[0];
                }
                // Ako je adresa operanda labela
                else if (o[0] == ':')
                {
                    // Izdvoj i ukloni labelu sa početka stringa o
                    ADDRESS += o[0];
                    o = o.Remove(0, 1);
                    while (o.Contains(':'.ToString()))
                    {
                        ADDRESS += o[0];
                        o = o.Remove(0, 1);
                    }
                }
                // Ako je adresa operanda tekstualna vrednost
                else if (o[0] == '"')
                {
                    // Izdvoj i ukloni tekstualnu vrednost sa početka stringa o
                    ADDRESS += o[0];
                    o = o.Remove(0, 1);
                    while (o.Contains('"'.ToString()))
                    {
                        ADDRESS += o[0];
                        o = o.Remove(0, 1);
                    }
                }
                // Ako je adresa operanda heksadecimalna vrednost
                else if (o[0] == '$')
                {
                    // Izdvoj i ukloni heksadecimalnu vrednost sa početka stringa o
                    ADDRESS += o[0];
                    o = o.Remove(0, 1);
                    while (o.Length > 0 && hexadecimal_char.Contains(o[0]))
                    {
                        ADDRESS += o[0];
                        o = o.Remove(0, 1);
                    }
                }
                // Ako je adresa operanda celobrojna vrednost
                else if (o[0] == '%')
                {
                    // Izdvoj i ukloni celobrojnu vrednost sa početka stringa o
                    ADDRESS += o[0];
                    o = o.Remove(0, 1);
                    while (o.Length > 0 && integer_char.Contains(o[0]))
                    {
                        ADDRESS += o[0];
                        o = o.Remove(0, 1);
                    }
                }
            }

            return ADDRESS;
        }

        string Get_Operand_ADDRESS_Value(string Operand_ADDRESS, string Mnemonic, string Label)
        {
            string ADDRESS_value = string.Empty;

            string oa = string.Empty;

            oa = Operand_ADDRESS;

            if (oa[0] == 'A')
            {
                // Postavi vrednost adrese
                ADDRESS_value += oa[0];

                if (Mnemonic == string.Empty)
                    ADDRESS_value =
                        " Syntax Error.   \n\n" +
                        " Unrecognizable Sequence Of Characters Inside Line.   \n\n" +
                        " " + oa[0] + " ??";
            }
            else if (oa[0] == ':')
            {
                // Postavi vrednost adrese
                ADDRESS_value += oa[0];
                oa = oa.Remove(0, 1);
                while (oa.Contains(':'.ToString()))
                {
                    ADDRESS_value += oa[0];
                    oa = oa.Remove(0, 1);
                }

                if (Mnemonic == string.Empty)
                    ADDRESS_value = "   Label Memory ADDRESS Pointer Error.   \n\n" +
                        "   " + ADDRESS_value + " ??   \n\n" +
                        "   Label Can Be Used As Memory ADDRESS Pointer   \n\n" +
                        "   Only Inside Mnemonic Operand.   ";
                if (ADDRESS_value.Length == 2)
                {
                    // Prazna labela

                    // Vrati rezultat
                    ADDRESS_value =
                        " Missing Label Name Error.   :???: \n\n" +
                        " Minimum Length Of Label Name Is One Character.   \n\n";
                }
            }
            else if (oa[0] == '$' && oa.Length > 1)
            {
                // Postavi vrednost adrese
                oa = oa.Remove(0, 1);
                if (Label == ":START ADDRESS:" && oa.Length < 5)
                {
                    ADDRESS_value = oa;
                    while (ADDRESS_value.Length < 4)
                    {
                        ADDRESS_value = ADDRESS_value.Insert(0, "0");
                    }
                }
                else if (oa.Length == 2)
                    ADDRESS_value = oa;

                else if (Mnemonic != string.Empty && oa.Length == 4)
                    ADDRESS_value = oa;

                else
                    ADDRESS_value = "   Value Error   ";

            }
            else if (oa[0] == '%' && oa.Length > 1)
            {
                // Postavi heksadecimalni format adrese
                oa = oa.Remove(0, 1);
                if (Label == ":START ADDRESS:" && int.Parse(oa) < 65536)
                    ADDRESS_value = int.Parse(oa).ToString("X4");
                else
                {
                    if (int.Parse(oa) > 255 && int.Parse(oa) < 65536)
                        oa = int.Parse(oa).ToString("X4");
                    else
                        oa = int.Parse(oa).ToString("X2");

                    // Proveri i postavi vrednost adrese
                    if (Mnemonic == string.Empty && oa.Length == 2)
                        ADDRESS_value = oa;
                    else if (Mnemonic != string.Empty)
                        ADDRESS_value = oa;
                    else
                        ADDRESS_value = "   Value Error   ";
                }
            }
            else if (oa[0] == '"')
            {
                // Postavi heksadecimalni format adrese
                if (oa.Length == 3 && Label != ":START ADDRESS:")
                {
                    int v = (int)oa[1];
                    if (v < 256)
                        ADDRESS_value = v.ToString("X2");
                    else if (Mnemonic != string.Empty)
                    {
                        ADDRESS_value = "   Operand ADDRESS Value Error.   \n\n" +
                            "   Operand ADDRESS Contains Illegal Characters   \n\n" +
                            "   " + oa[1] + " ??   \n\n" +
                            "   Check Code Page Settings.   ";

                        return ADDRESS_value;
                    }
                    else
                    {
                        ADDRESS_value = "   Data Block Value Error.   \n\n" +
                            "   Data Block Contains Illegal Characters   \n\n" +
                            "   " + oa[1] + " ??   \n\n" +
                            "   Check Code Page Settings.   ";

                        return ADDRESS_value;
                    }
                }
                else if (Label != ":START ADDRESS:" && Mnemonic == string.Empty && oa.Length > 3)
                {
                    oa = oa.Remove(0, 1);
                    oa = oa.Remove(oa.Length - 1, 1);
                    while (oa.Length > 0)
                    {
                        int v = (int)oa[0];
                        if (v < 256)
                        {
                            ADDRESS_value += ((int)oa[0]).ToString("X2");
                            oa = oa.Remove(0, 1);
                        }
                        else
                        {
                            ADDRESS_value = "   Data Block Value Error.   \n\n" +
                                "   Data Block Contains Illegal Characters   \n\n" +
                                "   " + oa[0] + " ??   \n\n" +
                                "   Check Code Page Settings.   ";

                            return ADDRESS_value;
                        }
                    }
                }
                else
                    ADDRESS_value = "   Value Error   ";
            }
            else
                ADDRESS_value = "   Value Error   ";

            return ADDRESS_value;
        }

        string Get_Operand_ADDRESS_Value_Format(string Operand_ADDRESS, string Operand_ADDRESS_Value)
        {
            string ADDRESS_value_format = string.Empty;

            string oav = string.Empty;

            oav = Operand_ADDRESS_Value;

            if (oav == "A")
            {
                // Postavi format vrednosti adrese
                ADDRESS_value_format = "A";
            }
            else if (oav[0] == ':')
            {
                // Postavi format vrednosti adrese
                ADDRESS_value_format = "$HHLL";
            }
            else if (oav.Length == 2)
            {
                // Postavi format vrednosti adrese
                ADDRESS_value_format = "$LL";
            }
            else if (oav.Length == 4 && Operand_ADDRESS[0] != '"')
            {
                // Postavi format vrednosti adrese
                ADDRESS_value_format = "$HHLL";
            }
            else
                ADDRESS_value_format = "String Value";

            return ADDRESS_value_format;
        }

        string Get_Operand_ADDRESS_LL_Byte(string Operand_ADDRESS_Value_Format, string Operand_ADDRESS_Value)
        {
            string LL_byte = string.Empty;

            string oavf = Operand_ADDRESS_Value_Format;
            string oav  = Operand_ADDRESS_Value;

            if (oavf == "$LL")
                LL_byte = oav;
            else if (oavf == "$HHLL")
                LL_byte = oav.Substring(2);

            return LL_byte;
        }

        string Get_Operand_ADDRESS_HH_Byte(string Operand_ADDRESS_Value_Format, string Operand_ADDRESS_Value)
        {
            string HH_byte = string.Empty;

            string oavf = Operand_ADDRESS_Value_Format;
            string oav  = Operand_ADDRESS_Value;

            if (oavf == "$LL")
                HH_byte = string.Empty;
            else if (oavf == "$HHLL")
                HH_byte = oav.Substring(0, 2);

            return HH_byte;
        }

        #endregion

        #region-   Check Mnemonic VS ADDRESS Mode   -

        /* ADDRESS Mode		Operand				Mnemonic
		 * 
		 * Relative			$HHLL		Branching Mnemonics Exclusive
		 * Accumulator		A
		 * Absolute			$HHLL
		 * Absolute,X		$HHLL,X
		 * Absolute,Y		$HHLL,Y
		 * Implied
		 * Immediate		#$BB
		 * Indirect			($HHLL)
		 * (Indirect,X)		($LL,X)
		 * (Indirect),Y		($LL),Y
		 * Zeropage			$LL
		 * Zeropage,X		$LL,X
		 * Zeropage,Y		$LL,Y
		 * 
		 */


        string Check_Mnemonic_vs_ADDRESS_Mode(string Label,
                                             string Mnemonic,
                                             string Operand,
                                             string Operand_ADDRESS,
                                             string Operand_ADDRESS_Value_Format)
        {
            string ADDRESS_Mode = string.Empty;
            //
            // Ako mnemonik postoji
            //
            if (Mnemonic != string.Empty)
            {
                if (Operand_ADDRESS != string.Empty)
                {
                    Operand = Operand.Replace(Operand_ADDRESS, string.Empty);

                    Operand = Operand.Replace(" ", string.Empty);
                }

                if (Operand == string.Empty &&
                   ADDRESS_Mode_Relative.Contains(Mnemonic) &&
                   Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    ADDRESS_Mode = "Relative";
                }
                else if (Operand == string.Empty &&
                        ADDRESS_Mode_Accumulator.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "A")
                {
                    ADDRESS_Mode = "Accumulator";
                }
                else if (Operand == string.Empty &&
                        ADDRESS_Mode_Absolute.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    ADDRESS_Mode = "Absolute";
                }
                else if (Operand == ",X" &&
                        ADDRESS_Mode_Absolute_X.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    ADDRESS_Mode = "Absolute,X";
                }
                else if (Operand == ",Y" &&
                        ADDRESS_Mode_Absolute_Y.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    ADDRESS_Mode = "Absolute,Y";
                }
                else if (Operand == string.Empty &&
                        ADDRESS_Mode_Implied.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == string.Empty)
                {
                    ADDRESS_Mode = "Implied";
                }
                else if (Operand == "#" &&
                        ADDRESS_Mode_Immediate.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "Immediate";
                }
                else if (Operand == "()" &&
                        ADDRESS_Mode_Indirect.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$HHLL")
                {
                    ADDRESS_Mode = "Indirect";
                }
                else if (Operand == "(,X)" &&
                        ADDRESS_Mode_Indirect_X.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "(Indirect,X)";
                }
                else if (Operand == "(),Y" &&
                        ADDRESS_Mode_Indirect_Y.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "(Indirect),Y";
                }
                else if (Operand == string.Empty &&
                        ADDRESS_Mode_Zeropage.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "Zeropage";
                }
                else if (Operand == ",X" &&
                        ADDRESS_Mode_Zeropage_X.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "Zeropage,X";
                }
                else if (Operand == ",Y" &&
                        ADDRESS_Mode_Zeropage_Y.Contains(Mnemonic) &&
                        Operand_ADDRESS_Value_Format == "$LL")
                {
                    ADDRESS_Mode = "Zeropage,Y";
                }
                else
                {
                    ADDRESS_Mode = "   Logical Error !   \n\n" +
                        "   Mnemonic vs ADDRESS Mode Check.   \n\n" +
                        "   Impossible ADDRESSing Mode For Selected Mnemonic.   \n\n" +
                        "   Check Operand Format.   \n\n" +
                        "   Check ADDRESS Value Format.   \n\n" +
                        "   Check ADDRESS Value.   \n\n";
                    ADDRESS_Mode += "   Possible ADDRESSing Modes for " + Mnemonic + " mnemonic   \n\n";
                    ADDRESS_Mode += Get_ADDRESSing_Mode(Mnemonic);
                }
            }

            return ADDRESS_Mode;
        }


        #endregion

        #region-   Get Opcode   -

        /*
		 * string Mnemonic(string ADDRESS_Mode)
		 * {
		 *		string Opcode = string.Empty;
		 *		switch (ADDRESS_Mode)
		 *		{
		 *			case "Relative":  	 Opcode = "";
		 *			break;
		 *			case "Accumulator":  Opcode = "";
		 *			break;
		 *			case "Absolute": 	 Opcode = "";
		 *			break;
		 *			case "Absolute,X": 	 Opcode = "";
		 *			break;
		 *			case "Absolute,Y": 	 Opcode = "";
		 *			break;
		 *			case "Implied": 	 Opcode = "";
		 *			break;
		 *			case "Immediate": 	 Opcode = "";
		 *			break;
		 *			case "Indirect": 	 Opcode = "";
		 *			break;
		 *			case "(Indirect,X)": Opcode = "";
		 *			break;
		 *			case "(Indirect),Y": Opcode = "";
		 *			break;
		 *			case "Zeropage": 	 Opcode = "";
		 *			break;
		 *			case "Zeropage,X": 	 Opcode = "";
		 *			break;
		 *			case "Zeropage,Y": 	 Opcode = "";
		 *			break;
		 *		}
		 *		return Opcode;
		 * 	}
		 *
		 */


        private string GetOpcode(string mnemonic, string addressMode) => mnemonic switch
        {
            "ADC" => ADC(addressMode),
            "AND" => AND(addressMode),
            "ASL" => ASL(addressMode),
            "BCC" => BCC(addressMode),
            "BCS" => BCS(addressMode),
            "BEQ" => BEQ(addressMode),
            "BIT" => BIT(addressMode),
            "BMI" => BMI(addressMode),
            "BNE" => BNE(addressMode),
            "BPL" => BPL(addressMode),
            "BRK" => BRK(addressMode),
            "BVC" => BVC(addressMode),
            "BVS" => BVS(addressMode),
            "CLC" => CLC(addressMode),
            "CLD" => CLD(addressMode),
            "CLI" => CLI(addressMode),
            "CLV" => CLV(addressMode),
            "CMP" => CMP(addressMode),
            "CPX" => CPX(addressMode),
            "CPY" => CPY(addressMode),
            "DEC" => DEC(addressMode),
            "DEX" => DEX(addressMode),
            "DEY" => DEY(addressMode),
            "EOR" => EOR(addressMode),
            "INC" => INC(addressMode),
            "INX" => INX(addressMode),
            "INY" => INY(addressMode),
            "JMP" => JMP(addressMode),
            "JSR" => JSR(addressMode),
            "LDA" => LDA(addressMode),
            "LDX" => LDX(addressMode),
            "LDY" => LDY(addressMode),
            "LSR" => LSR(addressMode),
            "NOP" => NOP(addressMode),
            "ORA" => ORA(addressMode),
            "PHA" => PHA(addressMode),
            "PHP" => PHP(addressMode),
            "PLA" => PLA(addressMode),
            "PLP" => PLP(addressMode),
            "ROL" => ROL(addressMode),
            "ROR" => ROR(addressMode),
            "RTI" => RTI(addressMode),
            "RTS" => RTS(addressMode),
            "SBC" => SBC(addressMode),
            "SEC" => SEC(addressMode),
            "SED" => SED(addressMode),
            "SEI" => SEI(addressMode),
            "STA" => STA(addressMode),
            "STX" => STX(addressMode),
            "STY" => STY(addressMode),
            "TAX" => TAX(addressMode),
            "TAY" => TAY(addressMode),
            "TSX" => TSX(addressMode),
            "TXA" => TXA(addressMode),
            "TXS" => TXS(addressMode),
            "TYA" => TYA(addressMode),
            _ => string.Empty
        };

        public string ADC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "69";
                    break;
                case "Zeropage":
                    Opcode = "65";
                    break;
                case "Zeropage,X":
                    Opcode = "75";
                    break;
                case "Absolute":
                    Opcode = "6D";
                    break;
                case "Absolute,X":
                    Opcode = "7D";
                    break;
                case "Absolute,Y":
                    Opcode = "79";
                    break;
                case "(Indirect,X)":
                    Opcode = "61";
                    break;
                case "(Indirect),Y":
                    Opcode = "71";
                    break;
            }

            return Opcode;
        }

        public string AND(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "29";
                    break;
                case "Zeropage":
                    Opcode = "25";
                    break;
                case "Zeropage,X":
                    Opcode = "35";
                    break;
                case "Absolute":
                    Opcode = "2D";
                    break;
                case "Absolute,X":
                    Opcode = "3D";
                    break;
                case "Absolute,Y":
                    Opcode = "39";
                    break;
                case "(Indirect,X)":
                    Opcode = "21";
                    break;
                case "(Indirect),Y":
                    Opcode = "31";
                    break;

            }
            return Opcode;
        }

        public string ASL(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Accumulator":
                    Opcode = "0A";
                    break;
                case "Zeropage":
                    Opcode = "06";
                    break;
                case "Zeropage,X":
                    Opcode = "16";
                    break;
                case "Absolute":
                    Opcode = "0E";
                    break;
                case "Absolute,X":
                    Opcode = "1E";
                    break;
            }
            return Opcode;
        }

        public string BCC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "90";
                    break;
            }
            return Opcode;
        }

        public string BCS(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "B0";
                    break;
            }
            return Opcode;
        }

        public string BEQ(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "F0";
                    break;
            }
            return Opcode;
        }

        public string BIT(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "24";
                    break;
                case "Absolute":
                    Opcode = "2C";
                    break;
            }
            return Opcode;
        }

        public string BMI(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "30";
                    break;
            }
            return Opcode;
        }

        public string BNE(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "D0";
                    break;
            }
            return Opcode;
        }

        public string BPL(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "10";
                    break;
            }
            return Opcode;
        }

        public string BRK(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "00";
                    break;
            }
            return Opcode;
        }

        public string BVC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "50";
                    break;
            }
            return Opcode;
        }

        public string BVS(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Relative":
                    Opcode = "70";
                    break;
            }
            return Opcode;
        }

        public string CLC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "18";
                    break;
            }
            return Opcode;
        }

        public string CLD(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "D8";
                    break;
            }
            return Opcode;
        }

        public string CLI(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "58";
                    break;
            }
            return Opcode;
        }

        public string CLV(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "B8";
                    break;
            }
            return Opcode;
        }

        public string CMP(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "C9";
                    break;
                case "Zeropage":
                    Opcode = "C5";
                    break;
                case "Zeropage,X":
                    Opcode = "D5";
                    break;
                case "Absolute":
                    Opcode = "CD";
                    break;
                case "Absolute,X":
                    Opcode = "DD";
                    break;
                case "Absolute,Y":
                    Opcode = "D9";
                    break;
                case "(Indirect,X)":
                    Opcode = "C1";
                    break;
                case "(Indirect),Y":
                    Opcode = "D1";
                    break;
            }
            return Opcode;
        }

        public string CPX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "E0";
                    break;
                case "Zeropage":
                    Opcode = "E4";
                    break;
                case "Absolute":
                    Opcode = "EC";
                    break;
            }
            return Opcode;
        }

        public string CPY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "C0";
                    break;
                case "Zeropage":
                    Opcode = "C4";
                    break;
                case "Absolute":
                    Opcode = "CC";
                    break;
            }
            return Opcode;
        }

        public string DEC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "C6";
                    break;
                case "Zeropage,X":
                    Opcode = "D6";
                    break;
                case "Absolute":
                    Opcode = "CE";
                    break;
                case "Absolute,X":
                    Opcode = "DE";
                    break;
            }
            return Opcode;
        }

        public string DEX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "CA";
                    break;
            }
            return Opcode;
        }

        public string DEY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;
            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "88";
                    break;
            }
            return Opcode;
        }

        public string EOR(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "49";
                    break;
                case "Zeropage":
                    Opcode = "45";
                    break;
                case "Zeropage,X":
                    Opcode = "55";
                    break;
                case "Absolute":
                    Opcode = "4D";
                    break;
                case "Absolute,X":
                    Opcode = "5D";
                    break;
                case "Absolute,Y":
                    Opcode = "59";
                    break;
                case "(Indirect,X)":
                    Opcode = "41";
                    break;
                case "(Indirect),Y":
                    Opcode = "51";
                    break;
            }

            return Opcode;
        }

        public string INC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "E6";
                    break;
                case "Zeropage,X":
                    Opcode = "F6";
                    break;
                case "Absolute":
                    Opcode = "EE";
                    break;
                case "Absolute,X":
                    Opcode = "FE";
                    break;
            }

            return Opcode;
        }

        public string INX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "E8";
                    break;
            }

            return Opcode;
        }

        public string INY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "C8";
                    break;
            }

            return Opcode;
        }

        public string JMP(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Absolute":
                    Opcode = "4C";
                    break;
                case "Indirect":
                    Opcode = "6C";
                    break;
            }

            return Opcode;
        }

        public string JSR(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Absolute":
                    Opcode = "20";
                    break;
            }

            return Opcode;
        }

        public string LDA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "A9";
                    break;
                case "Zeropage":
                    Opcode = "A5";
                    break;
                case "Zeropage,X":
                    Opcode = "B5";
                    break;
                case "Absolute":
                    Opcode = "AD";
                    break;
                case "Absolute,X":
                    Opcode = "BD";
                    break;
                case "Absolute,Y":
                    Opcode = "B9";
                    break;
                case "(Indirect,X)":
                    Opcode = "A1";
                    break;
                case "(Indirect),Y":
                    Opcode = "B1";
                    break;
            }

            return Opcode;
        }

        public string LDX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "A2";
                    break;
                case "Zeropage":
                    Opcode = "A6";
                    break;
                case "Zeropage,Y":
                    Opcode = "B6";
                    break;
                case "Absolute":
                    Opcode = "AE";
                    break;
                case "Absolute,Y":
                    Opcode = "BE";
                    break;
            }

            return Opcode;
        }

        public string LDY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "A0";
                    break;
                case "Zeropage":
                    Opcode = "A4";
                    break;
                case "Zeropage,X":
                    Opcode = "B4";
                    break;
                case "Absolute":
                    Opcode = "AC";
                    break;
                case "Absolute,X":
                    Opcode = "BC";
                    break;
            }

            return Opcode;
        }

        public string LSR(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Accumulator":
                    Opcode = "4A";
                    break;
                case "Zeropage":
                    Opcode = "46";
                    break;
                case "Zeropage,X":
                    Opcode = "56";
                    break;
                case "Absolute":
                    Opcode = "4E";
                    break;
                case "Absolute,X":
                    Opcode = "5E";
                    break;
            }

            return Opcode;
        }

        public string NOP(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "EA";
                    break;
            }

            return Opcode;
        }

        public string ORA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "09";
                    break;
                case "Zeropage":
                    Opcode = "05";
                    break;
                case "Zeropage,X":
                    Opcode = "15";
                    break;
                case "Absolute":
                    Opcode = "0D";
                    break;
                case "Absolute,X":
                    Opcode = "1D";
                    break;
                case "Absolute,Y":
                    Opcode = "19";
                    break;
                case "(Indirect,X)":
                    Opcode = "01";
                    break;
                case "(Indirect),Y":
                    Opcode = "11";
                    break;
            }

            return Opcode;
        }

        public string PHA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "48";
                    break;
            }

            return Opcode;
        }

        public string PHP(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "08";
                    break;
            }

            return Opcode;
        }

        public string PLA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "68";
                    break;
            }

            return Opcode;
        }

        public string PLP(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "28";
                    break;
            }

            return Opcode;
        }

        public string ROL(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Accumulator":
                    Opcode = "2A";
                    break;
                case "Zeropage":
                    Opcode = "26";
                    break;
                case "Zeropage,X":
                    Opcode = "36";
                    break;
                case "Absolute":
                    Opcode = "2E";
                    break;
                case "Absolute,X":
                    Opcode = "3E";
                    break;
            }

            return Opcode;
        }

        public string ROR(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Accumulator":
                    Opcode = "6A";
                    break;
                case "Zeropage":
                    Opcode = "66";
                    break;
                case "Zeropage,X":
                    Opcode = "76";
                    break;
                case "Absolute":
                    Opcode = "6E";
                    break;
                case "Absolute,X":
                    Opcode = "7E";
                    break;
            }

            return Opcode;
        }

        public string RTI(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "40";
                    break;
            }

            return Opcode;
        }

        public string RTS(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "60";
                    break;
            }

            return Opcode;
        }

        public string SBC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Immediate":
                    Opcode = "E9";
                    break;
                case "Zeropage":
                    Opcode = "E5";
                    break;
                case "Zeropage,X":
                    Opcode = "F5";
                    break;
                case "Absolute":
                    Opcode = "ED";
                    break;
                case "Absolute,X":
                    Opcode = "FD";
                    break;
                case "Absolute,Y":
                    Opcode = "F9";
                    break;
                case "(Indirect,X)":
                    Opcode = "E1";
                    break;
                case "(Indirect),Y":
                    Opcode = "F1";
                    break;
            }

            return Opcode;
        }

        public string SEC(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "38";
                    break;
            }

            return Opcode;
        }

        public string SED(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "F8";
                    break;
            }

            return Opcode;
        }

        public string SEI(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "78";
                    break;
            }

            return Opcode;
        }

        public string STA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "85";
                    break;
                case "Zeropage,X":
                    Opcode = "95";
                    break;
                case "Absolute":
                    Opcode = "8D";
                    break;
                case "Absolute,X":
                    Opcode = "9D";
                    break;
                case "Absolute,Y":
                    Opcode = "99";
                    break;
                case "(Indirect,X)":
                    Opcode = "81";
                    break;
                case "(Indirect),Y":
                    Opcode = "91";
                    break;
            }

            return Opcode;
        }

        public string STX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "86";
                    break;
                case "Zeropage,Y":
                    Opcode = "96";
                    break;
                case "Absolute":
                    Opcode = "8E";
                    break;
            }

            return Opcode;
        }

        public string STY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Zeropage":
                    Opcode = "84";
                    break;
                case "Zeropage,X":
                    Opcode = "94";
                    break;
                case "Absolute":
                    Opcode = "8C";
                    break;
            }

            return Opcode;
        }

        public string TAX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "AA";
                    break;
            }

            return Opcode;
        }

        public string TAY(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "A8";
                    break;
            }

            return Opcode;
        }

        public string TSX(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "BA";
                    break;
            }

            return Opcode;
        }

        public string TXA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "8A";
                    break;
            }

            return Opcode;
        }

        public string TXS(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "9A";
                    break;
            }

            return Opcode;
        }

        public string TYA(string ADDRESS_Mode)
        {
            string Opcode = string.Empty;

            switch (ADDRESS_Mode)
            {
                case "Implied":
                    Opcode = "98";
                    break;
            }

            return Opcode;
        }

        #endregion

        #region-   Get ADDRESSing Mode   -
        string Get_ADDRESSing_Mode(string Mnemonic)
        {
            string ADDRESSing_mode = string.Empty;

            ADDRESSing_mode += "   ADDRESS mode   Mnemonic   Operand/ADDRESS   \n\n";

            if (ADDRESS_Mode_Relative.Contains(Mnemonic))
                ADDRESSing_mode += "    Relative       " + Mnemonic + "         $HHLL  " + "\n";
            if (ADDRESS_Mode_Accumulator.Contains(Mnemonic))
                ADDRESSing_mode += "    Accumulator    " + Mnemonic + "         A      " + "\n";
            if (ADDRESS_Mode_Absolute.Contains(Mnemonic))
                ADDRESSing_mode += "    Absolute       " + Mnemonic + "         $HHLL  " + "\n";
            if (ADDRESS_Mode_Absolute_X.Contains(Mnemonic))
                ADDRESSing_mode += "    Absolute X     " + Mnemonic + "         $HHLL,X" + "\n";
            if (ADDRESS_Mode_Absolute_Y.Contains(Mnemonic))
                ADDRESSing_mode += "    Absolute Y     " + Mnemonic + "         $HHLL,Y" + "\n";
            if (ADDRESS_Mode_Implied.Contains(Mnemonic))
                ADDRESSing_mode += "    Implied        " + Mnemonic + "         null   " + "\n";
            if (ADDRESS_Mode_Immediate.Contains(Mnemonic))
                ADDRESSing_mode += "    Immediate      " + Mnemonic + "         #$BB   " + "\n";
            if (ADDRESS_Mode_Indirect.Contains(Mnemonic))
                ADDRESSing_mode += "    Indirect       " + Mnemonic + "         ($HHLL)" + "\n";
            if (ADDRESS_Mode_Indirect_X.Contains(Mnemonic))
                ADDRESSing_mode += "    Indirect X     " + Mnemonic + "         ($LL,X)" + "\n";
            if (ADDRESS_Mode_Indirect_Y.Contains(Mnemonic))
                ADDRESSing_mode += "    Indirect Y     " + Mnemonic + "         ($LL),Y" + "\n";
            if (ADDRESS_Mode_Zeropage.Contains(Mnemonic))
                ADDRESSing_mode += "    Zeropage       " + Mnemonic + "         $LL    " + "\n";
            if (ADDRESS_Mode_Zeropage_X.Contains(Mnemonic))
                ADDRESSing_mode += "    Zeropage X     " + Mnemonic + "         $LL,X  " + "\n";
            if (ADDRESS_Mode_Zeropage_Y.Contains(Mnemonic))
                ADDRESSing_mode += "    Zeropage Y     " + Mnemonic + "         $LL,Y  " + "\n";

            ADDRESSing_mode += "\n\n";

            return ADDRESSing_mode;
        }
        #endregion
    }
}
