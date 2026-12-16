using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace ORAO_BASKET.HELPERS
{
    public static class LOCALIZATION_HELPER
    {
        private static Dictionary<string, string> _translations = new();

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
                _translations = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent) ?? new();
                CurrentLanguage = normalized;
            }
            else
            {
                _translations = new();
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
            catch
            {
                // Ignoriši grešku čitanja konfiguracije jezika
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
                catch
                {
                    // Ignoriši grešku upisa konfiguracije jezika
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
                catch
                {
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
            _translations = translations ?? new();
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