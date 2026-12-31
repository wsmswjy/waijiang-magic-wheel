using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PenRadial
{
    // Loads the bundled OFL fonts without installing them globally. Controls use
    // FontFamily objects from the private collection; GDI is also told about the
    // same files so native controls (TextBox / ComboBox / ListBox) can render them.
    public static class SkinFonts
    {
        const uint FR_PRIVATE = 0x10;
        const uint FR_NOT_ENUM = 0x20;
        const string FallbackFamily = "Microsoft YaHei UI";

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern int AddFontResourceEx(string file, uint flags, IntPtr pdv);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool RemoveFontResourceEx(string file, uint flags, IntPtr pdv);

        static PrivateFontCollection collection;
        static FontFamily notoSans;
        static FontFamily notoSerif;
        static FontFamily wenKai;
        static readonly List<string> registered = new List<string>();
        static bool initTried;

        public static string[] GetFontChoiceNames()
        {
            return new string[]
            {
                L10n.T("font.auto"),
                L10n.T("font.sans"),
                L10n.T("font.wenkai"),
                L10n.T("font.serif")
            };
        }
        static readonly string[] FontChoiceIds = { "auto", "sans", "wenkai", "serif" };

        public static string NormalizeFontId(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                string value = id.Trim();
                for (int i = 0; i < FontChoiceIds.Length; i++)
                {
                    if (string.Equals(FontChoiceIds[i], value, StringComparison.OrdinalIgnoreCase))
                        return FontChoiceIds[i];
                }
            }
            return "auto";
        }

        public static int FontIndexOf(string id)
        {
            string value = NormalizeFontId(id);
            for (int i = 0; i < FontChoiceIds.Length; i++)
            {
                if (FontChoiceIds[i] == value) return i;
            }
            return 0;
        }

        public static string FontIdAt(int index)
        {
            if (index < 0 || index >= FontChoiceIds.Length) return "auto";
            return FontChoiceIds[index];
        }

        public static bool Ready
        {
            get { return collection != null && (notoSans != null || notoSerif != null || wenKai != null); }
        }

        public static string Status
        {
            get
            {
                if (!Ready) return L10n.T("font.statusSystem");
                string loaded = (notoSans != null ? L10n.T("font.shortSans") : "") +
                                (wenKai != null ? L10n.T("font.shortWenkai") : "") +
                                (notoSerif != null ? L10n.T("font.shortSerif") : "");
                return L10n.F("font.statusLoaded", loaded);
            }
        }

        public static void Initialize()
        {
            if (initTried) return;
            initTried = true;
            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts");
                if (!Directory.Exists(dir)) return;
                collection = new PrivateFontCollection();
                notoSans = LoadFontPair(dir, "NotoSansSC-Regular.ttf", "NotoSansSC-Bold.ttf");
                notoSerif = LoadFontPair(dir, "NotoSerifSC-Regular.ttf", "NotoSerifSC-Bold.ttf");
                // Prefer the official WenKai file; Google Fonts' TC build is a
                // reasonable fallback when the large release download is unavailable.
                wenKai = LoadFont(Path.Combine(dir, "LXGWWenKai-Regular.ttf"));
                if (wenKai == null) wenKai = LoadFont(Path.Combine(dir, "LXGWWenKaiTC-Regular.ttf"));
                if (!Ready)
                {
                    collection.Dispose();
                    collection = null;
                }
            }
            catch
            {
                try { if (collection != null) collection.Dispose(); } catch { }
                collection = null;
                notoSans = null;
                notoSerif = null;
                wenKai = null;
            }
        }

        static FontFamily LoadFont(string path)
        {
            if (collection == null || string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
            try
            {
                int before = collection.Families.Length;
                if (AddFontResourceEx(path, FR_PRIVATE | FR_NOT_ENUM, IntPtr.Zero) != 0) registered.Add(path);
                collection.AddFontFile(path);
                if (collection.Families.Length <= before) return null;
                return collection.Families[collection.Families.Length - 1];
            }
            catch
            {
                return null;
            }
        }

        static FontFamily LoadFontPair(string dir, string regularFile, string boldFile)
        {
            FontFamily fam = LoadFont(Path.Combine(dir, regularFile));
            if (fam == null) return null;
            string boldPath = Path.Combine(dir, boldFile);
            if (!File.Exists(boldPath)) return fam;
            try
            {
                if (AddFontResourceEx(boldPath, FR_PRIVATE | FR_NOT_ENUM, IntPtr.Zero) != 0) registered.Add(boldPath);
                collection.AddFontFile(boldPath);
            }
            catch { }
            return fam;
        }

        public static FontFamily FamilyForSkin(string skinId)
        {
            if (!Ready) return null;
            string id = (skinId ?? "").ToLowerInvariant();
            if (id == "sketch") return wenKai ?? notoSans;
            if (id == "gold") return notoSerif ?? notoSans;
            return notoSans ?? notoSerif ?? wenKai;
        }

        public static FontFamily FamilyForChoice(string skinId, string fontId)
        {
            if (!Ready) return null;
            string id = NormalizeFontId(fontId);
            FontFamily chosen = null;
            if (id == "sans") chosen = notoSans;
            else if (id == "wenkai") chosen = wenKai;
            else if (id == "serif") chosen = notoSerif;
            if (chosen != null) return chosen;
            return FamilyForSkin(skinId);
        }

        public static Font Create(string skinId, float size, FontStyle style, string fallbackFamily)
        {
            return Create(skinId, "auto", size, style, fallbackFamily);
        }

        public static Font Create(string skinId, string fontId, float size, FontStyle style, string fallbackFamily)
        {
            FontFamily fam = FamilyForChoice(skinId, fontId);
            if (fam != null)
            {
                try { return new Font(fam, size, style); }
                catch { }
            }
            try { return new Font(fallbackFamily, size, style); }
            catch { return SystemFonts.DefaultFont; }
        }

        public static Font ReplaceFont(Font original, string skinId)
        {
            return ReplaceFont(original, skinId, "auto", original == null ? 0f : original.Size);
        }

        public static Font ReplaceFont(Font original, string skinId, float size)
        {
            return ReplaceFont(original, skinId, "auto", size);
        }

        public static Font ReplaceFont(Font original, string skinId, string fontId, float size)
        {
            if (original == null) return null;
            FontFamily fam = FamilyForChoice(skinId, fontId);
            if (fam != null)
            {
                try { return new Font(fam, size, original.Style, original.Unit); }
                catch { }
            }
            return original;
        }

        public static void ApplyToForm(Form form, string skinId)
        {
            ApplyToForm(form, skinId, "auto");
        }

        public static void ApplyToForm(Form form, string skinId, string fontId)
        {
            if (form == null || !Ready) return;
            form.SuspendLayout();
            try
            {
                form.Font = ReplaceFont(form.Font, skinId, fontId, form.Font.Size);
                ApplyToChildren(form, skinId, fontId);
            }
            finally
            {
                form.ResumeLayout(false);
            }
        }

        static void ApplyToChildren(Control parent, string skinId, string fontId)
        {
            foreach (Control c in parent.Controls)
            {
                Font f = c.Font;
                float size = f.Size;
                Label label = c as Label;
                if (label != null && string.Equals(label.Tag as string, "sub", StringComparison.OrdinalIgnoreCase))
                    size = Math.Min(size, 8f);
                Font replacement = ReplaceFont(f, skinId, fontId, size);
                if (replacement != null) c.Font = replacement;
                ApplyToChildren(c, skinId, fontId);
            }
        }

        public static void Shutdown()
        {
            try
            {
                if (collection != null)
                {
                    collection.Dispose();
                    collection = null;
                }
                foreach (string path in registered)
                {
                    try { RemoveFontResourceEx(path, FR_PRIVATE | FR_NOT_ENUM, IntPtr.Zero); } catch { }
                }
                registered.Clear();
            }
            catch { }
        }
    }
}
