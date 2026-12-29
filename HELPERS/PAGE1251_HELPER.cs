/******************************************************************************
 * Class name    : PAGE1251_HELPER                                            *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 29.12.2026                                                 *
 * Time created  : 16:45                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Globalna statička tabela karaktera kodne strane Windows-1251 (bajt 0-255   *
 * u Unicode char), namenjena generisanju ORAO TAP dokumenata.                *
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
 ************************************/

namespace ORAO_BASKET.HELPERS
{
    /// <summary>
    /// Zajednička Windows-1251 mapa (0-255 -> Unicode char) za generisanje ORAO TAP fajlova.
    /// </summary>
    public static class PAGE1251_HELPER
    {
        //
        // Unicode mapa karaktera kodne strane Windows-1251 (ćirilica)
        //
        public static readonly char[] Page1251 = new char[256] {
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

        /// <summary>
        /// Blok od 256 bajtova 0xFF (sinhronizacioni niz između TAP blokova).
        /// </summary>
        public static readonly string SyncLine256 = new(Page1251[255], 256);
    }
}
