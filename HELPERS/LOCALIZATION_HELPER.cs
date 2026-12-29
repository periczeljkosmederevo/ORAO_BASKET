/******************************************************************************
 * Class name    : LOCALIZATION_HELPER                                        *
 * Class ver.    : 1.0                                                        *
 * Created by    : MS Visual Studio 2026                                      *
 * Code author   : Perić Željko with Gemini AI                                *
 * Code language : C#                                                         *
 * Date created  : 27.12.2026                                                 *
 * Time created  : 19:58                                                      *
 *                                                                            *
 *                                                                            *
 * Class Description :                                                        *
 * Pomoćna statička klasa za učitavanje prevoda iz JSON paketa,               *
 * promenu jezika interfejsa i čuvanje podešavanja jezika.                    *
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
 * Date   : 29.12.2026
 * Faza 1 optimizacije: FrozenDictionary
 * sa volatile referencom za bezbedno
 * čitanje prevoda iz više niti; dodato
 * Debug.WriteLine logovanje u catch
 * blokovima. (Napomena: DataAnnotations
 * i Reflection su zadržani jer ih koristi
 * metoda GetFieldLabel.)
 ************************************
 * Author : Perić Željko with Gemini AI
 * Date   : 27.12.2026
 * Dodato zaglavlje i izvršena revizija
 * komentara na srpskoj latinici.
 ************************************/

using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace ORAO_BASKET.HELPERS
{
    public static class LOCALIZATION_HELPER
    {
        private static volatile FrozenDictionary<string, string> _translations = FrozenDictionary<string, string>.Empty;

        public static string CurrentLanguage { get; private set; } = "en";

        public static event Action? LanguageChanged;

        private static string TranslationsDirectory =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Translations");

        private static string LanguageConfigPath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "language.cfg");

        public static void Initialize(string langCode = "en")
        {
            string normalized = NormalizeLangCode(langCode);
            string filePath = Path.Combine(TranslationsDirectory, $"{normalized}.json");

            if (!File.Exists(filePath) && !string.Equals(normalized, "en", StringComparison.OrdinalIgnoreCase))
            {
                normalized = "en";
                filePath = Path.Combine(TranslationsDirectory, "en.json");
            }

            if (File.Exists(filePath))
            {
                string jsonContent = File.ReadAllText(filePath);
                var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);
                _translations = loaded != null ? loaded.ToFrozenDictionary() : FrozenDictionary<string, string>.Empty;
                CurrentLanguage = normalized;
            }
            else
            {
                _translations = FrozenDictionary<string, string>.Empty;
                CurrentLanguage = normalized;
            }
        }

        public static string ResolveInitialLanguage()
        {
            try
            {
                if (File.Exists(LanguageConfigPath))
                {
                    string saved = NormalizeLangCode(File.ReadAllText(LanguageConfigPath).Trim());
                    if (File.Exists(Path.Combine(TranslationsDirectory, $"{saved}.json")))
                        return saved;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOCALIZATION] Greška čitanja language.cfg: {ex.Message}");
            }

            CultureInfo uiCulture = CultureInfo.CurrentUICulture;
            string[] exactCandidates =
            [
                uiCulture.Name,
                uiCulture.Parent?.Name ?? string.Empty,
                uiCulture.TwoLetterISOLanguageName
            ];

            foreach (string candidate in exactCandidates)
            {
                if (string.IsNullOrWhiteSpace(candidate))
                    continue;

                string clean = candidate.Trim().ToLowerInvariant();
                if (File.Exists(Path.Combine(TranslationsDirectory, $"{clean}.json")))
                    return clean;
            }

            return "en";
        }

        public static void SetLanguage(string langCode, bool persist = true)
        {
            Initialize(langCode);

            if (persist)
            {
                try
                {
                    File.WriteAllText(LanguageConfigPath, CurrentLanguage);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[LOCALIZATION] Greška upisa language.cfg: {ex.Message}");
                }
            }

            LanguageChanged?.Invoke();
        }

        public static IReadOnlyList<(string Code, string DisplayName)> GetAvailableLanguages()
        {
            var list = new List<(string Code, string DisplayName)>();
            if (!Directory.Exists(TranslationsDirectory))
                return list;

            foreach (string file in Directory.GetFiles(TranslationsDirectory, "*.json").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string code = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
                string displayName = code;
                try
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file));
                    if (dict != null && dict.TryGetValue("_languageName", out string? name) && !string.IsNullOrWhiteSpace(name))
                    {
                        displayName = name;
                    }
                    else
                    {
                        displayName = CultureInfo.GetCultureInfo(code).NativeName;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[LOCALIZATION] Greška čitanja prevoda '{file}': {ex.Message}");
                    displayName = code;
                }

                list.Add((code, displayName));
            }

            return list;
        }

        public static string GetString(string key)
        {
            if (_translations.TryGetValue(key, out string? value))
            {
                return value;
            }

            return key;
        }

        public static string GetString(string key, string fallbackOrArg)
        {
            if (_translations.TryGetValue(key, out string? value))
            {
                if (value.Contains("{0}"))
                {
                    try
                    {
                        return string.Format(value, fallbackOrArg ?? string.Empty);
                    }
                    catch (FormatException)
                    {
                        return value;
                    }
                }
                return value;
            }

            return !string.IsNullOrEmpty(fallbackOrArg) ? fallbackOrArg : key;
        }

        public static string GetString(string key, params object[] args)
        {
            return Format(key, args);
        }

        public static string Format(string key, params object[] args)
        {
            if (_translations.TryGetValue(key, out string? value))
            {
                if (args == null || args.Length == 0)
                    return value;

                try
                {
                    return string.Format(value, args);
                }
                catch (FormatException)
                {
                    return value;
                }
            }

            return key;
        }

        public static bool HasKey(string key)
        {
            return _translations.ContainsKey(key);
        }

        public static void SetTranslations(Dictionary<string, string> translations)
        {
            _translations = translations != null ? translations.ToFrozenDictionary() : FrozenDictionary<string, string>.Empty;
        }

        public static string GetFieldLabel(Type modelType, string propertyName, string key)
        {
            // 1. Proveri prevod u JSON-u
            string translation = GetString(key);
            if (translation != key)
            {
                return translation;
            }

            // 2. Pročitaj [Display(Name)] preko refleksije
            PropertyInfo? propInfo = modelType.GetProperty(propertyName);
            DisplayAttribute? displayAttr = propInfo?.GetCustomAttribute<DisplayAttribute>();

            if (displayAttr != null && !string.IsNullOrEmpty(displayAttr.Name))
            {
                return displayAttr.Name;
            }

            // 3. Fallback
            return propertyName;
        }

        private static string NormalizeLangCode(string? langCode)
        {
            if (string.IsNullOrWhiteSpace(langCode))
                return "en";

            string clean = langCode.Trim().ToLowerInvariant();
            if (File.Exists(Path.Combine(TranslationsDirectory, $"{clean}.json")))
                return clean;

            int dash = clean.IndexOf('-');
            if (dash > 0)
                clean = clean[..dash];

            return string.IsNullOrWhiteSpace(clean) ? "en" : clean;
        }
    }
}