/******************************************************************************
 * Class name    : MainForm.Localization                                      *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Parcijalna klasa glavne forme zadužena za primenu lokalizacije             *
 * korisničkog interfejsa na izabrani jezik u realnom vremenu.                *
 *                                                                            *
 *                                                     All the best,          *
 *                                                     Author                 *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright  27.12.2026, Perić Željko                                  *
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
 * Author : Perić Željko with Gemini AI
 * Date   : 27.12.2026
 * Dodato zaglavlje i izvršena revizija
 * komentara na srpskoj latinici.
 ************************************/

using ORAO_BASKET.HELPERS;

namespace ORAO_BASKET
{
    public partial class MainForm
    {
        private void OnMainFormLanguageChanged()
        {
            if (InvokeRequired)
            {
                BeginInvoke(ApplyMainFormLocalization);
                return;
            }
            ApplyMainFormLocalization();
        }

        private void ApplyMainFormLocalization()
        {
            // Kartice (jezičci)
            tabPage1.Text = LOCALIZATION_HELPER.GetString("mf.tab.assembler");
            tabPage2.Text = LOCALIZATION_HELPER.GetString("mf.tab.basic");
            tabPage3.Text = LOCALIZATION_HELPER.GetString("mf.tab.basic_source");
            tabPage4.Text = LOCALIZATION_HELPER.GetString("mf.tab.basic_final");
            tabPage5.Text = LOCALIZATION_HELPER.GetString("mf.tab.basic_options");
            tabPage6.Text = LOCALIZATION_HELPER.GetString("mf.tab.image");
            tabPage7.Text = LOCALIZATION_HELPER.GetString("mf.tab.sprite");
            tabPage8.Text = LOCALIZATION_HELPER.GetString("mf.tab.font");
            tabPage9.Text = LOCALIZATION_HELPER.GetString("mf.tab.emulator");

            // Kartica MOS_6502 ASEMBLER
            ASSEMBLER_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.asm.group");
            ASSEMBLER_DOCUMENT_OPTIONS_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.doc_options");
            ASSEMBLER_SET_LINE_NUMBERS.Text = LOCALIZATION_HELPER.GetString("mf.opt.set_basic_lines");
            ASSEMBLER_YUSCII_CODE_TABLE_CHECKBOX.Text = LOCALIZATION_HELPER.GetString("mf.asm.yuscii");
            IGNORE_WARNINGS.Text = LOCALIZATION_HELPER.GetString("mf.asm.ignore_warn");
            label1.Text = LOCALIZATION_HELPER.GetString("mf.opt.first_line");
            label2.Text = LOCALIZATION_HELPER.GetString("mf.opt.step");
            ASSEMBLER_EXPORT_DOCUMENT_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.export_doc");
            ASSEMBLER_HEXDUMP_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");
            ASSEMBLER_BASIC_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.basic");
            ASSEMBLER_DISASSEMBLER_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.disassembler");
            ASSEMBLER_UPDATE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.action.update_export");
            SAVE_ASSEMBLER_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_txt");
            LOAD_ASSEMBLER_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.import_txt");
            UPLOAD_TO_EMULATOR.Text = LOCALIZATION_HELPER.GetString("mf.action.upload_emu");
            SAVE_EXPORT_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_txt");
            SAVE_TAP_DOCUMENT.Text = ASSEMBLER_BASIC_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap")
                : LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap");
            CREATE_WAV.Text = LOCALIZATION_HELPER.GetString("mf.action.create_wav");
            if (ASSEMBLER_BASIC_BUTTON.Checked)
                ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.basic");
            else if (ASSEMBLER_HEXDUMP_BUTTON.Checked)
                ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");
            else
                ASSEMBLER_EXPORT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.btn.disassembler");
            LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_txt");
            SAVE_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_txt");
            SAVE_TAP_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.asm.filter_tap");

            // Kartica BASIC
            Učitaj_i_Pokreni_u_Emulatoru_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.upload_run");
            Učitaj_U_Emulator_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.upload");
            Izvezi_U_TAP_Dokument_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.export_tap");
            Kreiraj_WAV_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.action.create_wav");
            Učitaj_Osnovni_Dokument_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.load_src");
            Snimi_Osnovni_Dokument_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.save_src");
            Snimi_Finalni_Dokument_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.save_final");
            Uvezi_Finalni_Dokument_Opcija.Text = LOCALIZATION_HELPER.GetString("mf.bas.import_numbered");
            Učitaj_Dokument_Dijalog.Filter = LOCALIZATION_HELPER.GetString("mf.bas.filter_txt");
            SNIMI_DOKUMENT_DIJALOG.Filter = LOCALIZATION_HELPER.GetString("mf.bas.filter_txt");
            groupBox6.Text = LOCALIZATION_HELPER.GetString("mf.bas.compress_group");
            Ukloni_REM_Komentare.Text = LOCALIZATION_HELPER.GetString("mf.bas.replace_rem");
            Ukloni_Space_Karaktere.Text = LOCALIZATION_HELPER.GetString("mf.bas.remove_spaces");
            groupBox4.Text = LOCALIZATION_HELPER.GetString("mf.bas.syntax_group");
            Proveri_Sintaksu_Finalnog_Dokumenta.Text = LOCALIZATION_HELPER.GetString("mf.bas.final_doc");
            Proveri_Sintaksu_Osnovnog_Dokumenta.Text = LOCALIZATION_HELPER.GetString("mf.bas.source_doc");
            groupBox3.Text = LOCALIZATION_HELPER.GetString("mf.bas.codepage_group");
            BASIC_YUSCII_CODE_TABLE_CHECKBOX.Text = LOCALIZATION_HELPER.GetString("mf.bas.yuscii");
            groupBox2.Text = LOCALIZATION_HELPER.GetString("mf.bas.line_len_group");
            Osnovni_Dokument_Maksimalno_Karaktera_U_Liniji.Text = LOCALIZATION_HELPER.GetString("mf.bas.source_doc");
            label5.Text = LOCALIZATION_HELPER.GetString("mf.bas.max_chars");
            Finalni_Dokument_Maksimalno_Karaktera_U_Liniji.Text = LOCALIZATION_HELPER.GetString("mf.bas.final_doc");
            label21.Text = LOCALIZATION_HELPER.GetString("mf.bas.max_chars");
            groupBox1.Text = LOCALIZATION_HELPER.GetString("mf.bas.numbering_group");
            Numeriši_Linije.Text = LOCALIZATION_HELPER.GetString("mf.bas.renumber");
            label3.Text = LOCALIZATION_HELPER.GetString("mf.opt.first_line");
            label4.Text = LOCALIZATION_HELPER.GetString("mf.opt.step");

            // Kartica UVOZ SLIKE
            IMAGE_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.img.group");
            IMAGE_BIT_NUMBERING_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.img.bit_num");
            IMAGE_LSB_0.Text = LOCALIZATION_HELPER.GetString("mf.img.lsb0");
            IMAGE_MSB_0.Text = LOCALIZATION_HELPER.GetString("mf.img.msb0");
            IMAGE_BACKGROUND_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.img.bg");
            IMAGE_BACKGORUND_WHITE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.img.white");
            IMAGE_BACKGROUND_BLACK_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.img.black");
            COMPRESSION_METHOD_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.img.comp_group");
            ASSEMBLER_COMPRESION_METHOD.Text = LOCALIZATION_HELPER.GetString("mf.img.comp_asm");
            IMAGE_COMPRESSION.Text = LOCALIZATION_HELPER.GetString("mf.img.comp_use");
            BASIC_COMPRESSION_METHOD.Text = LOCALIZATION_HELPER.GetString("mf.img.comp_bas");
            CONVERSION_METHOD_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.img.conv_group");
            IMAGE_CONVERSION_METHOD_LINE_ARRAY.Text = LOCALIZATION_HELPER.GetString("mf.img.line_arr");
            IMAGE_CONVERSION_METHOD_BYTE_ARRAY.Text = LOCALIZATION_HELPER.GetString("mf.img.byte_arr");
            LOAD_IMAGE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.img.load_btn");
            IMAGE_DOCUMENT_OPTIONS_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.doc_options");
            label12.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_dec_addr");
            label11.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_hex_addr");
            IMAGE_SET_LINE_NUMBERS.Text = LOCALIZATION_HELPER.GetString("mf.opt.set_basic_lines");
            label9.Text = LOCALIZATION_HELPER.GetString("mf.opt.step");
            label10.Text = LOCALIZATION_HELPER.GetString("mf.opt.first_line");
            IMAGE_EXPORT_DOCUMENT_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.export_doc");
            IMAGE_ASSEMBLER_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.assembler");
            IMAGE_HEXDUMP_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");
            IMAGE_BASIC_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.basic");
            IMAGE_UPDATE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.action.update_export");
            IMAGE_EXPORT_GROUP_BOX.Text = IMAGE_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.btn.assembler")
                : (IMAGE_HEXDUMP_BUTTON.Checked
                    ? LOCALIZATION_HELPER.GetString("mf.btn.hexdump")
                    : LOCALIZATION_HELPER.GetString("mf.btn.basic"));
            UPLOAD_IMAGE_TO_EMULATOR.Text = LOCALIZATION_HELPER.GetString("mf.action.upload_emu");
            IMAGE_SAVE_EXPORT_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_txt");
            IMAGE_SAVE_TAP_DOCUMENT.Text = IMAGE_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap")
                : LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");
            toolStripMenuItem2.Text = LOCALIZATION_HELPER.GetString("mf.action.create_wav");
            IMAGE_LOAD_DIALOG.Filter = LOCALIZATION_HELPER.GetString("mf.img.dlg_filter");
            IMAGE_LOAD_DIALOG.Title = LOCALIZATION_HELPER.GetString("mf.img.dlg_title");

            // Kartica DIZAJNER SPRAJTOVA
            SPRITE_PREVIEW_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.spr.preview");
            SPRITE_DOCUMENT_OPTIONS_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.doc_options");
            label13.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_dec_addr");
            label14.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_hex_addr");
            SPRITE_SET_LINE_NUMBERS.Text = LOCALIZATION_HELPER.GetString("mf.opt.set_basic_lines");
            label15.Text = LOCALIZATION_HELPER.GetString("mf.opt.step");
            label16.Text = LOCALIZATION_HELPER.GetString("mf.opt.first_line");
            SPRITE_EXPORT_DOCUMENT_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.export_doc");
            SPRITE_ASSEMBLER_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.assembler");
            SPRITE_HEXDUMP_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");
            SPRITE_BASIC_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.basic");
            SPRITE_UPDATE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.action.update_export");
            SPRITE_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.spr.group");
            SPRITE_Point.Text = LOCALIZATION_HELPER.GetString("mf.draw.point");
            SPRITE_Line.Text = LOCALIZATION_HELPER.GetString("mf.draw.line");
            SPRITE_Rectangle.Text = LOCALIZATION_HELPER.GetString("mf.draw.rectangle");
            SPRITE_Filled_Rectangle.Text = LOCALIZATION_HELPER.GetString("mf.draw.filled_rect");
            SPRITE_Fill_Area.Text = LOCALIZATION_HELPER.GetString("mf.draw.fill_area");
            SPRITE_Rubber.Text = LOCALIZATION_HELPER.GetString("mf.draw.rubber");
            SPRITE_Inverse.Text = LOCALIZATION_HELPER.GetString("mf.draw.inverse");
            SPRITE_SAVE.Text = LOCALIZATION_HELPER.GetString("mf.spr.save");
            SPRITE_LOAD.Text = LOCALIZATION_HELPER.GetString("mf.spr.load");
            SPRITE_SAVE_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.spr.save_img");
            SPRITE_LOAD_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.spr.load_img");
            SPRITE_EXPORT_GROUP_BOX.Text = SPRITE_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.btn.assembler")
                : (SPRITE_HEXDUMP_BUTTON.Checked
                    ? LOCALIZATION_HELPER.GetString("mf.btn.hexdump")
                    : LOCALIZATION_HELPER.GetString("mf.btn.basic"));
            UPLOAD_SPRITE_TO_EMULATOR.Text = LOCALIZATION_HELPER.GetString("mf.action.upload_emu");
            SPRITE_SAVE_EXPORT_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_txt");
            SPRITE_SAVE_TAP_DOCUMENT.Text = SPRITE_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap")
                : LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");
            toolStripMenuItem3.Text = LOCALIZATION_HELPER.GetString("mf.action.create_wav");

            // Kartica DIZAJNER FONTA
            FONT_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.fnt.group");
            if (Controls.Find("FONT_I_O_ERASE_ALL_LETTERS", true).FirstOrDefault() is Control eraseAllLettersBtn)
                eraseAllLettersBtn.Text = LOCALIZATION_HELPER.GetString("mf.fnt.erase_all");
            FONT_I_O_LOAD_LETTER.Text = LOCALIZATION_HELPER.GetString("mf.fnt.load_letter");
            FONT_I_O_ERASE_LETTER.Text = LOCALIZATION_HELPER.GetString("mf.fnt.erase_letter");
            FONT_I_O_SAVE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.save");
            FONT_I_O_LOAD.Text = LOCALIZATION_HELPER.GetString("mf.fnt.load");
            FONT_I_O_SAVE_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.save_img");
            FONT_I_O_LOAD_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.load_img");
            groupBox7.Text = LOCALIZATION_HELPER.GetString("mf.fnt.chars_group");
            groupBox5.Text = LOCALIZATION_HELPER.GetString("mf.fnt.export_charset");
            FONT_UPPER_CASE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.upper");
            FONT_SPECIAL_CHAR.Text = LOCALIZATION_HELPER.GetString("mf.fnt.special");
            FONT_LOWER_CASE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.lower");
            FONT_DOCUMENT_OPTIONS_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.doc_options");
            label17.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_dec_addr");
            label18.Text = LOCALIZATION_HELPER.GetString("mf.opt.asm_hex_addr");
            FONT_SET_LINE_NUMBERS.Text = LOCALIZATION_HELPER.GetString("mf.opt.set_basic_lines");
            label19.Text = LOCALIZATION_HELPER.GetString("mf.opt.step");
            label20.Text = LOCALIZATION_HELPER.GetString("mf.opt.first_line");
            FONT_EXPORT_DOCUMENT_GROUPBOX.Text = LOCALIZATION_HELPER.GetString("mf.opt.export_doc");
            Font_Button.Text = LOCALIZATION_HELPER.GetString("mf.fnt.btn_export_font");
            Letter_Button.Text = LOCALIZATION_HELPER.GetString("mf.fnt.btn_export_letter");
            FONT_ASSEMBLER_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.assembler");
            FONT_HEXDUMP_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.hexdump");
            FONT_BASIC_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.btn.basic");
            FONT_UPDATE_BUTTON.Text = LOCALIZATION_HELPER.GetString("mf.action.update_export");
            LETTER_GROUP_BOX.Text = LOCALIZATION_HELPER.GetString("mf.fnt.letter_group");
            LETTER_Point.Text = LOCALIZATION_HELPER.GetString("mf.draw.point");
            LETTER_Line.Text = LOCALIZATION_HELPER.GetString("mf.draw.line");
            LETTER_Rectangle.Text = LOCALIZATION_HELPER.GetString("mf.draw.rectangle");
            LETTER_Filled_Rectangle.Text = LOCALIZATION_HELPER.GetString("mf.draw.filled_rect");
            LETTER_Fill_Area.Text = LOCALIZATION_HELPER.GetString("mf.draw.fill_area");
            LETTER_Ruber.Text = LOCALIZATION_HELPER.GetString("mf.draw.rubber");
            LETTER_Inverse.Text = LOCALIZATION_HELPER.GetString("mf.draw.inverse");
            LETTER_Save.Text = LOCALIZATION_HELPER.GetString("mf.fnt.letter_save");
            LETTER_Load.Text = LOCALIZATION_HELPER.GetString("mf.fnt.letter_load");
            LETTER_SAVE_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.letter_save_img");
            LETTER_LOAD_IMAGE.Text = LOCALIZATION_HELPER.GetString("mf.fnt.letter_load_img");
            FONT_EXPORT_GROUP_BOX.Text = FONT_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.btn.assembler")
                : (FONT_HEXDUMP_BUTTON.Checked
                    ? LOCALIZATION_HELPER.GetString("mf.btn.hexdump")
                    : LOCALIZATION_HELPER.GetString("mf.btn.basic"));
            UPLOAD_FONT_TO_EMULATOR.Text = LOCALIZATION_HELPER.GetString("mf.action.upload_emu");
            FONT_SAVE_EXPORT_DOCUMENT.Text = LOCALIZATION_HELPER.GetString("mf.action.export_txt");
            FONT_SAVE_TAP_DOCUMENT.Text = FONT_ASSEMBLER_BUTTON.Checked
                ? LOCALIZATION_HELPER.GetString("mf.action.export_asm_tap")
                : LOCALIZATION_HELPER.GetString("mf.action.export_bas_tap");
            toolStripMenuItem4.Text = LOCALIZATION_HELPER.GetString("mf.action.create_wav");
        }
    }
}