/******************************************************************************
 * Class name    : ASSEMBLER TAP                                              *
 * Class ver.    : 1.0                                                        *
 * Created by    : SharpDevelop                                               *
 * Code author   : Perić Željko                                               *
 * Code language : C#                                                         *
 * Date created  : 28.7.2018                                                  *
 * Time created  : 15:29                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description : Kreira TAP dokument iz objektnog koda dobijenog        *
 *                     direktnim  disasembliranjem izvornog assembler         *
 *                     programa u hexdump dokument.                           *
 *                                                                            *
 *                                                                            *
 *                                                                            *
 *                                                       All the best,        *
 *                                                       Author               *
 *                                                                            *
 ******************************************************************************/
/************************************************************************
 * Program License :                                                    *
 *                                                                      *
 * Copyright  28.7.2018  , Perić Željko                                 *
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
 * 27.12.2026 - Revizija komentara  *
 *   (bez izmene programskog koda;  *
 *   repozitorijum koristi CC0 1.0) *
 ************************************/

namespace ORAO_BASKET.CORE.ASSEMBLER
{
    /// <summary>
    /// Kreira TAP dokument iz objektnog koda dobijenog
    /// direktnim disasembliranjem izvornog assembler
    /// programa u hexdump dokument.
    /// </summary>
    public class ASSEMBLER_TAP
    {
        public string TAP(string[] HEXDUMP, string Naziv_Programa)
        {

            //
            // Unicode mapa karaktera kodne strane Windows-1251 (ćirilica)
            //
            #region
            char[] page_1251 = new char[256] {
                '\x0000','\x0001','\x0002','\x0003','\x0004','\x0005','\x0006','\x0007','\x0008','\x0009','\x000A','\x000B','\x000C','\x000D','\x000E','\x000F',
                '\x0010','\x0011','\x0012','\x0013','\x0014','\x0015','\x0016','\x0017','\x0018','\x0019','\x001A','\x001B','\x001C','\x001D','\x001E','\x001F',
                '\x0020','\x0021','\x0022','\x0023','\x0024','\x0025','\x0026','\x0027','\x0028','\x0029','\x002A','\x002B','\x002C','\x002D','\x002E','\x002F',
                '\x0030','\x0031','\x0032','\x0033','\x0034','\x0035','\x0036','\x0037','\x0038','\x0039','\x003A','\x003B','\x003C','\x003D','\x003E','\x003F',
                '\x0040','\x0041','\x0042','\x0043','\x0044','\x0045','\x0046','\x0047','\x0048','\x0049','\x004A','\x004B','\x004C','\x004D','\x004E','\x004F',
                '\x0050','\x0051','\x0052','\x0053','\x0054','\x0055','\x0056','\x0057','\x0058','\x0059','\x005A','\x005B','\x005C','\x005D','\x005E','\x005F',
                '\x0060','\x0061','\x0062','\x0063','\x0064','\x0065','\x0066','\x0067','\x0068','\x0069','\x006A','\x006B','\x006C','\x006D','\x006E','\x006F',
                '\x0070','\x0071','\x0072','\x0073','\x0074','\x0075','\x0076','\x0077','\x0078','\x0079','\x007A','\x007B','\x007C','\x007D','\x007E','\x007F',
                '\x0402','\x0403','\x201A','\x0453','\x201E','\x2026','\x2020','\x2021','\x20AC','\x2030','\x0409','\x2039','\x040A','\x040C','\x040B','\x040F',
                '\x0452','\x2018','\x2019','\x201C','\x201D','\x2022','\x2013','\x2014','\x0098','\x2122','\x0459','\x203A','\x045A','\x045C','\x045B','\x045F',
                '\x00A0','\x040E','\x045E','\x0408','\x00A4','\x0490','\x00A6','\x00A7','\x0401','\x00A9','\x0404','\x00AB','\x00AC','\x00AD','\x00AE','\x0407',
                '\x00B0','\x00B1','\x0406','\x0456','\x0491','\x00B5','\x00B6','\x00B7','\x0451','\x2116','\x0454','\x00BB','\x0458','\x0405','\x0455','\x0457',
                '\x0410','\x0411','\x0412','\x0413','\x0414','\x0415','\x0416','\x0417','\x0418','\x0419','\x041A','\x041B','\x041C','\x041D','\x041E','\x041F',
                '\x0420','\x0421','\x0422','\x0423','\x0424','\x0425','\x0426','\x0427','\x0428','\x0429','\x042A','\x042B','\x042C','\x042D','\x042E','\x042F',
                '\x0430','\x0431','\x0432','\x0433','\x0434','\x0435','\x0436','\x0437','\x0438','\x0439','\x043A','\x043B','\x043C','\x043D','\x043E','\x043F',
                '\x0440','\x0441','\x0442','\x0443','\x0444','\x0445','\x0446','\x0447','\x0448','\x0449','\x044A','\x044B','\x044C','\x044D','\x044E','\x044F',
            };
            #endregion

            //
            // Memorija, početna i krajnja adresa, broj bajtova
            //
            #region
            //
            // Memorija računara ORAO ima kapacitet 65536 bajtova (64 KB)
            // Adresni prostor je od 0000 do FFFF heksadecimalno
            // Napomena: niz ispod alocira 65535 elemenata (indeksi 0..65534)
            //
            // Nulti blok 		od 0000 do 03FF
            // BASIC RAM 		od 0400 do 5FFF
            // Video RAM 		od 6000 do 7FFF
            // Sistemske lok.	od 8000 do 9FFF
            // Ekstenzija   	od A000 do AFFF
            // DOS          	od B000 do BFFF
            // BASIC ROM    	od C000 do DFFF
            // Sistemski ROM 	od E000 do FFFF
            //
            string[] MEMORIJA_RAČUNARA = new string[65535];

            //
            // Prva memorijska adresa objektnog koda
            //
            string prva_adresa = HEXDUMP[0].Substring(0, 4);
            int start = Convert.ToInt32(prva_adresa, 16);

            string hh = prva_adresa.Substring(0, 2);
            string ll = prva_adresa.Substring(2, 2);

            int HH = Convert.ToInt32(hh, 16);
            int LL = Convert.ToInt32(ll, 16);

            //
            // Poslednja memorijska adresa objektnog koda
            //
            string poslednja_adresa = HEXDUMP[HEXDUMP.Length - 1].Substring(0, 4);
            int kraj = Convert.ToInt32(poslednja_adresa, 16) + 1;

            //
            // Broj bajtova objektnog koda
            //
            int bb = kraj - start;
            string BB = bb.ToString("X4");

            //
            // HH i LL bajt heksadecimalne vrednosti ukupnog broja bajtova
            //
            string BH = BB.Substring(0, 2);
            string BL = BB.Substring(2, 2);

            int bh = Convert.ToInt32(BH, 16);
            int bl = Convert.ToInt32(BL, 16);


            //
            // Popuni MEMORIJU RAČUNARA heksadecimalnim bajtovima objektnog koda
            // (adresa se konvertuje iz heksadecimalnog u decimalni indeks niza)
            //
            foreach (var element in HEXDUMP)
            {
                int adresa = Convert.ToInt32(element.Substring(0, 4), 16);
                string kod = element.Substring(5, 2);

                MEMORIJA_RAČUNARA[adresa] = kod;
            }
            #endregion

            //
            // Kreiraj zaglavlje
            //
            #region
            string ZAGLAVLJE = string.Empty;

            string zaglavlje_H = string.Empty;
            zaglavlje_H += page_1251[104];  // 'h'
            zaglavlje_H += page_1251[1];    // 'SOH'
            zaglavlje_H += page_1251[0];    // 'NUL'

            string zaglavlje_N = string.Empty;
            foreach (var e in Naziv_Programa)
            {
                zaglavlje_N += page_1251[(int)e];
            }


            string zaglavlje_A = string.Empty;
            zaglavlje_A += page_1251[79];   // 'O' - tip programa
            zaglavlje_A += page_1251[LL];   // LL bajt početne adrese
            zaglavlje_A += page_1251[HH];   // HH bajt početne adrese
            zaglavlje_A += page_1251[bl];   // LL bajt ukupnog broja bajtova
            zaglavlje_A += page_1251[bh];   // HH bajt ukupnog broja bajtova

            // Popuna zaglavlja (razmaci i NUL bajtovi)
            string prva_linija = string.Empty;

            prva_linija += page_1251[0];        // 'NUL'
            prva_linija += page_1251[0];
            prva_linija += page_1251[0];
            prva_linija += page_1251[32];       // ' ', razmaknica
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];
            prva_linija += page_1251[32];

            string druga_linija = string.Empty;
            druga_linija += page_1251[0];       // 'NUL'
            druga_linija += page_1251[0];
            druga_linija += page_1251[0];
            druga_linija += page_1251[0];
            druga_linija += prva_linija;

            string treća_linija = string.Empty;
            treća_linija += page_1251[0];       // 'NUL'
            treća_linija += page_1251[0];
            treća_linija += page_1251[0];
            treća_linija += page_1251[0];


            string t_linija = string.Empty;

            t_linija += prva_linija;
            for (int i = 0; i < 18; i++)
            {
                t_linija += druga_linija;
            }
            t_linija += treća_linija;

            // 256 sinhronizacionih bajtova (0xFF / 'я' u Windows-1251)
            string r_linija = string.Empty;
            for (int i = 0; i < 256; i++)
            {
                r_linija += page_1251[255];     // 'я' (0xFF)
            }

            //
            // Formiraj zaglavlje
            //
            ZAGLAVLJE += zaglavlje_H + zaglavlje_N + zaglavlje_A + t_linija + r_linija;
            #endregion

            //
            // Kreiraj prazan blok
            //
            #region
            string blok_H = string.Empty;
            // Zaglavlje bloka: DEL, 4x ESC, 'O' (tip programa)
            blok_H += page_1251[127];       // 'DEL'
            blok_H += page_1251[27];        // 'ESC'
            blok_H += page_1251[27];        // 'ESC'
            blok_H += page_1251[27];        // 'ESC'
            blok_H += page_1251[27];        // 'ESC'
            blok_H += page_1251[79];        // 'O'

            string blok_N = string.Empty;
            blok_N = Naziv_Programa;

            string blok_A = string.Empty;
            blok_A += page_1251[0];     // 'NUL'
            blok_A += page_1251[LL];    // LL bajt početne adrese
            blok_A += page_1251[HH];    // HH bajt početne adrese
            blok_A += page_1251[bl];    // LL bajt ukupnog broja bajtova
            blok_A += page_1251[bh];    // HH bajt ukupnog broja bajtova

            // Popuna praznog bloka (235 razmaka)
            string b_linija = string.Empty;
            for (int i = 0; i < 235; i++)
            {
                b_linija += page_1251[32]; // ' ', razmaknica
            }

            //
            // Formiraj blok
            //
            string BLOK = string.Empty;
            BLOK += blok_H + blok_N + blok_A + b_linija + r_linija;
            #endregion

            //
            // Kreiraj kod
            //
            #region
            string kod_H = string.Empty;
            kod_H += page_1251[127]; // 'DEL' - početak zaglavlja koda
            // Uvećanje LL i HH bajta dužine za 1 (prema ORAO TAP formatu)
            if (bl < 255)
                bl++;
            else
                bl = 0;

            if (bh < 255)
                bh++;
            else
                bh = 0;

            kod_H += page_1251[bl];
            kod_H += page_1251[bh];

            string kod_O = string.Empty;
            for (int i = start; i < kraj; i++)
            {
                kod_O += page_1251[Convert.ToInt32(MEMORIJA_RAČUNARA[i], 16)];
            }

            string KOD = string.Empty;
            KOD += kod_H + kod_O;
            #endregion

            //
            // Vrati TAP dokument
            //
            #region
            string TAP = string.Empty;

            TAP = ZAGLAVLJE + BLOK + KOD;
            return TAP;
            #endregion
        }
    }
}
