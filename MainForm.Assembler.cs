using ORAO_BASKET.CORE.ASSEMBLER;
using ORAO_BASKET.CORE.BASIC;
using ORAO_BASKET.HELPERS;
using System.Text;

namespace ORAO_BASKET;

public partial class MainForm
{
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
                l = YUSCII_HELPER.ConvertToYuscii(line);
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

            var numberedLines = new List<string>(BASIC.Lines.Length);

            n -= a1;
            foreach (var l in BASIC.Lines)
            {
                n += a1;
                if (n < 64000)
                {
                    numberedLines.Add(n.ToString() + " " + l);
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
            BASIC.Lines = numberedLines.ToArray();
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
        if (ASSEMBLER_DISASSEMBLER_BUTTON.Checked)
        {
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO DISASSEMBLER", "Select document", "disassembler.txt",
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.dasm"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_dasm"));
        }
        else if (ASSEMBLER_BASIC_BUTTON.Checked)
        {
            if (ASSEMBLER_SET_LINE_NUMBERS.Checked)
            {
                DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                    SAVE_DIALOG, "ORAO BASIC", "Select document", "basic.txt",
                    LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic"),
                    LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic"));
            }
            else
            {
                DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                    SAVE_DIALOG, "ORAO OSNOVNI", "Select document", "osnovni.txt",
                    LOCALIZATION_HELPER.GetString("mf.dlg.filter.basic_src"),
                    LOCALIZATION_HELPER.GetString("mf.dlg.title.save_basic_src"));
            }
        }
        else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
        {
            DOCUMENT_EXPORT_HELPER.ConfigureSaveDialog(
                SAVE_DIALOG, "ORAO HEXDUMP", "Select document", "hexdump.txt",
                LOCALIZATION_HELPER.GetString("mf.dlg.filter.hexdump"),
                LOCALIZATION_HELPER.GetString("mf.dlg.title.save_hexdump"));
        }

        if (SAVE_DIALOG.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllLines(SAVE_DIALOG.FileName, ASSEMBLER_EXPORT_DOCUMENT.Lines, DOCUMENT_EXPORT_HELPER.YusciiEncoding);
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
            Text = YUSCII_HELPER.ConvertFromYuscii(Text);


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
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            return;
        }

        DOCUMENT_EXPORT_HELPER.SaveTapWithDialog(
            SAVE_TAP_DIALOG,
            "assembler.tap",
            LOCALIZATION_HELPER.GetString("mf.asm.filter_tap"),
            LOCALIZATION_HELPER.GetString("mf.dlg.title.save_asm_tap"),
            ".assembler.tap",
            beforeCreate: null,
            programName => new ASSEMBLER_TAP().TAP(HEXDUMP.Lines, programName));
    }

    void CREATE_BASIC_TAP()
    {
        if (!ASSEMBLER_SET_LINE_NUMBERS.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.basic_lines_tap_req"),
                            LOCALIZATION_HELPER.GetString("mf.caption.error"),
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            return;
        }

        if (!ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Checked)
        {
            MessageBox.Show(LOCALIZATION_HELPER.GetString("mf.msg.yuscii_tap_req"),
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
            beforeCreate: null,
            programName => new BASIC_TAP().TAP(BASIC.Text, programName));
    }
    #endregion
    #endregion

}
