using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace PenRadial
{
    public sealed class LanguageOption
    {
        public readonly string Code;
        public readonly string NativeName;

        public LanguageOption(string code, string nativeName)
        {
            Code = code;
            NativeName = nativeName;
        }

        public override string ToString()
        {
            return NativeName;
        }
    }

    public static class L10n
    {
        public const string LangZhCN = "zh-CN";
        public const string LangJa = "ja";
        public const string LangEn = "en";
        public const string LangFr = "fr";

        // Strict required display order: Simplified Chinese -> Japanese -> English -> French
        public static readonly LanguageOption[] SupportedLanguages = new LanguageOption[]
        {
            new LanguageOption(LangZhCN, "简体中文"),
            new LanguageOption(LangJa, "日本語"),
            new LanguageOption(LangEn, "English"),
            new LanguageOption(LangFr, "Français")
        };

        static readonly Dictionary<string, Dictionary<string, string>> uiCache =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        static readonly Dictionary<string, Dictionary<string, string>> cspCache =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        static string currentCode = LangZhCN;
        static string configuredCode = "";

        public static event EventHandler LanguageChanged;

        public static string CurrentCode
        {
            get { return currentCode; }
        }

        public static string ConfiguredCode
        {
            get { return configuredCode; }
        }

        public static int CurrentIndex
        {
            get { return IndexOfCode(currentCode); }
        }

        public static int IndexOfCode(string code)
        {
            string norm = NormalizeCode(code);
            for (int i = 0; i < SupportedLanguages.Length; i++)
            {
                if (string.Equals(SupportedLanguages[i].Code, norm, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return 0;
        }

        public static string CodeAtIndex(int index)
        {
            if (index >= 0 && index < SupportedLanguages.Length)
                return SupportedLanguages[index].Code;
            return LangZhCN;
        }

        public static string NormalizeCode(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Trim().ToLowerInvariant().Replace('_', '-');
            if (s.Length == 0 || s == "auto" || s == "system") return "";
            if (s == "zh" || s.StartsWith("zh-")) return LangZhCN;
            if (s == "ja" || s.StartsWith("ja-") || s == "jp" || s.StartsWith("jp-")) return LangJa;
            if (s == "fr" || s.StartsWith("fr-")) return LangFr;
            if (s == "en" || s.StartsWith("en-")) return LangEn;
            return "";
        }

        public static string ResolveCultureName(string cultureName)
        {
            if (string.IsNullOrEmpty(cultureName)) return LangZhCN;
            string s = cultureName.Trim().ToLowerInvariant().Replace('_', '-');
            if (s == "zh" || s.StartsWith("zh-")) return LangZhCN;
            if (s == "ja" || s.StartsWith("ja-")) return LangJa;
            if (s == "fr" || s.StartsWith("fr-")) return LangFr;
            if (s == "en" || s.StartsWith("en-")) return LangEn;
            // Chinese priority / fallback for all other languages
            return LangZhCN;
        }

        public static string DetectSystemLanguage()
        {
            try
            {
                CultureInfo ui = CultureInfo.CurrentUICulture;
                if (ui != null && !string.IsNullOrEmpty(ui.Name))
                    return ResolveCultureName(ui.Name);
            }
            catch { }
            try
            {
                CultureInfo inst = CultureInfo.InstalledUICulture;
                if (inst != null && !string.IsNullOrEmpty(inst.Name))
                    return ResolveCultureName(inst.Name);
            }
            catch { }
            return LangZhCN;
        }

        public static void Initialize(string savedLanguage)
        {
            configuredCode = NormalizeCode(savedLanguage);
            string target = string.IsNullOrEmpty(configuredCode) ? DetectSystemLanguage() : configuredCode;
            SetActiveCode(target, false);
        }

        public static void ApplyConfigured(string savedLanguage, bool notify)
        {
            configuredCode = NormalizeCode(savedLanguage);
            string target = string.IsNullOrEmpty(configuredCode) ? DetectSystemLanguage() : configuredCode;
            SetActiveCode(target, notify);
        }

        public static void SetLanguage(string code)
        {
            string norm = NormalizeCode(code);
            if (string.IsNullOrEmpty(norm)) norm = DetectSystemLanguage();
            SetActiveCode(norm, true);
        }

        static void SetActiveCode(string code, bool notify)
        {
            string prev = currentCode;
            currentCode = string.IsNullOrEmpty(code) ? LangZhCN : code;
            EnsureUiLoaded(currentCode);
            EnsureCspLoaded(currentCode);
            if (notify && !string.Equals(prev, currentCode, StringComparison.OrdinalIgnoreCase))
            {
                EventHandler handler = LanguageChanged;
                if (handler != null) handler(null, EventArgs.Empty);
            }
        }

        static Dictionary<string, string> EnsureUiLoaded(string code)
        {
            Dictionary<string, string> dict;
            if (uiCache.TryGetValue(code, out dict)) return dict;

            if (string.Equals(code, LangJa, StringComparison.OrdinalIgnoreCase))
                dict = LocaleData.BuildUiJa();
            else if (string.Equals(code, LangEn, StringComparison.OrdinalIgnoreCase))
                dict = LocaleData.BuildUiEn();
            else if (string.Equals(code, LangFr, StringComparison.OrdinalIgnoreCase))
                dict = LocaleData.BuildUiFr();
            else
                dict = LocaleData.BuildUiZhCN();

            TryOverlayJson(dict, "ui." + code + ".json");
            uiCache[code] = dict;
            return dict;
        }

        static Dictionary<string, string> EnsureCspLoaded(string code)
        {
            Dictionary<string, string> dict;
            if (cspCache.TryGetValue(code, out dict)) return dict;

            if (string.Equals(code, LangJa, StringComparison.OrdinalIgnoreCase))
                dict = CspMenuLocalization.BuildJa();
            else if (string.Equals(code, LangEn, StringComparison.OrdinalIgnoreCase))
                dict = CspMenuLocalization.BuildEn();
            else if (string.Equals(code, LangFr, StringComparison.OrdinalIgnoreCase))
                dict = CspMenuLocalization.BuildFr();
            else
                dict = CspMenuLocalization.BuildZhCN();

            TryOverlayJson(dict, "csp-commands." + code + ".json");
            cspCache[code] = dict;
            return dict;
        }

        static void TryOverlayJson(Dictionary<string, string> target, string fileName)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                if (string.IsNullOrEmpty(baseDir)) return;
                string path = Path.Combine(Path.Combine(baseDir, "i18n"), fileName);
                if (!File.Exists(path)) return;
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (string.IsNullOrEmpty(json)) return;
                JavaScriptSerializer ser = new JavaScriptSerializer();
                ser.MaxJsonLength = 32 * 1024 * 1024;
                Dictionary<string, object> raw = ser.Deserialize<Dictionary<string, object>>(json);
                if (raw == null) return;
                foreach (KeyValuePair<string, object> kv in raw)
                {
                    if (kv.Value != null) target[kv.Key] = kv.Value.ToString();
                }
            }
            catch { }
        }

        public static string T(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            Dictionary<string, string> dict = EnsureUiLoaded(currentCode);
            string val;
            if (dict.TryGetValue(key, out val)) return val;
            Dictionary<string, string> fallback = EnsureUiLoaded(LangZhCN);
            if (fallback.TryGetValue(key, out val)) return val;
            return key;
        }

        public static string F(string key, params object[] args)
        {
            string fmt = T(key);
            if (args == null || args.Length == 0) return fmt;
            try
            {
                return string.Format(CultureInfo.InvariantCulture, fmt, args);
            }
            catch
            {
                return fmt;
            }
        }

        public static string CspText(string key, string fallback)
        {
            if (string.IsNullOrEmpty(key)) return fallback ?? "";
            Dictionary<string, string> dict = EnsureCspLoaded(currentCode);
            string val;
            if (dict.TryGetValue(key, out val) && !string.IsNullOrEmpty(val)) return val;
            Dictionary<string, string> zh = EnsureCspLoaded(LangZhCN);
            if (zh.TryGetValue(key, out val) && !string.IsNullOrEmpty(val)) return val;
            return fallback ?? "";
        }

        public static string CommandName(CspFunction f)
        {
            if (f == null) return "";
            if (string.Equals(f.Kind, "menu", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.Command))
                return CspText("cmd." + f.Command + ".name", f.Name);
            if (string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.ToolUuid))
                return CspText("tool." + f.ToolUuid + ".name", f.Name);
            return f.Name ?? "";
        }

        public static string CommandCategory(CspFunction f)
        {
            if (f == null) return "";
            if (string.Equals(f.Kind, "menu", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.Command))
                return CspText("cmd." + f.Command + ".category", CategoryPathDisplay(f.Category));
            if (string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase))
                return T("lib.typeTool");
            if (string.Equals(f.Kind, "auto", StringComparison.OrdinalIgnoreCase))
                return T("lib.typeAuto");
            return CategoryPathDisplay(f.Category);
        }

        public static string CategoryPathDisplay(string canonicalPath)
        {
            if (string.IsNullOrEmpty(canonicalPath)) return "";
            string[] parts = canonicalPath.Split(new string[] { " / " }, StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++)
            {
                string seg = parts[i].Trim();
                parts[i] = CspText("cat." + seg, seg);
            }
            return string.Join(" / ", parts);
        }

        public static List<string> AllLocalizedNames(CspFunction f)
        {
            List<string> list = new List<string>();
            if (f == null) return list;
            string key = null;
            if (string.Equals(f.Kind, "menu", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.Command))
                key = "cmd." + f.Command + ".name";
            else if (string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.ToolUuid))
                key = "tool." + f.ToolUuid + ".name";

            if (!string.IsNullOrEmpty(f.Name)) list.Add(f.Name);
            if (key != null)
            {
                for (int i = 0; i < SupportedLanguages.Length; i++)
                {
                    Dictionary<string, string> d = EnsureCspLoaded(SupportedLanguages[i].Code);
                    string v;
                    if (d.TryGetValue(key, out v) && !string.IsNullOrEmpty(v))
                        list.Add(v);
                }
            }
            return list;
        }

        public static string KindDisplay(string kind)
        {
            if (string.Equals(kind, "tool", StringComparison.OrdinalIgnoreCase)) return T("lib.typeTool");
            if (string.Equals(kind, "auto", StringComparison.OrdinalIgnoreCase)) return T("lib.typeAuto");
            if (string.Equals(kind, "menu", StringComparison.OrdinalIgnoreCase)) return T("lib.typeMenu");
            return T("lib.typeFunc");
        }

        public static string DefaultProfileName(int number)
        {
            return F("wheel.newProfileName", number);
        }
    }
}
