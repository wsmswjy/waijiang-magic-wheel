using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace PenRadial
{
    public static class Logger
    {
        static readonly object gate = new object();
        public static string PathFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PenRadial.log");
        public static void Write(string msg)
        {
            try { lock (gate) { File.AppendAllText(PathFile, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + Environment.NewLine, new UTF8Encoding(false)); } } catch { }
        }
    }

    public class Item
    {
        public string Label { get; set; }
        public string Combo { get; set; }
        public string CspCommand { get; set; }
        public string CspType { get; set; }
        public string CspShortcut { get; set; }

        public Item() { Label = ""; Combo = ""; CspCommand = ""; CspType = ""; CspShortcut = ""; }
        public Item(string label, string combo) { Label = label; Combo = combo; CspCommand = ""; CspType = ""; CspShortcut = ""; }

        [ScriptIgnore]
        public bool IsValid
        {
            get { int m, v; return ComboParser.Parse(Combo, out m, out v); }
        }
    }

    public class Profile
    {
        public string Name { get; set; }
        public string Hotkey { get; set; }
        public List<Item> Items { get; set; }

        public Profile()
        {
            Name = "";
            Hotkey = "";
            Items = new List<Item>();
            for (int i = 0; i < 8; i++) Items.Add(new Item("", ""));
        }

        public Profile Clone()
        {
            Profile p = new Profile();
            p.Name = Name;
            p.Hotkey = Hotkey;
            p.Items = new List<Item>();
            for (int i = 0; i < 8; i++)
            {
                Item src = Items[i];
                Item dst = new Item(src.Label, src.Combo);
                dst.CspCommand = src.CspCommand;
                dst.CspType = src.CspType;
                dst.CspShortcut = src.CspShortcut;
                p.Items.Add(dst);
            }
            return p;
        }
    }

    public static class ComboParser
    {
        internal static readonly Dictionary<string, int> VkMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"Enter",0x0D},{"Return",0x0D},{"Space",0x20},{"Tab",0x09},{"Esc",0x1B},{"Escape",0x1B},
            {"Backspace",0x08},{"Delete",0x2E},{"Insert",0x2D},{"Home",0x24},{"End",0x23},
            {"PageUp",0x21},{"PageDown",0x22},{"Left",0x25},{"Up",0x26},{"Right",0x27},{"Down",0x28},
            {"PrintScreen",0x2C},{"Pause",0x13},{"CapsLock",0x14},
            {"Minus",0xBD},{"Equal",0xBB},{"Comma",0xBC},{"Period",0xBE},{"Slash",0xBF},{"Backslash",0xDC},
            {"Semicolon",0xBA},{"Quote",0xDE},{"LBracket",0xDB},{"RBracket",0xDD},{"Backquote",0xC0}
        };

        public static bool TryVk(string key, out int vk)
        {
            vk = 0;
            if (string.IsNullOrEmpty(key)) return false;
            if (key.Length == 1)
            {
                char ch = char.ToUpperInvariant(key[0]);
                if (ch >= 'A' && ch <= 'Z') { vk = 0x41 + (ch - 'A'); return true; }
                if (ch >= '0' && ch <= '9') { vk = 0x30 + (ch - '0'); return true; }
            }
            if (key.Length >= 2 && (key[0] == 'F' || key[0] == 'f'))
            {
                int n;
                if (int.TryParse(key.Substring(1), out n) && n >= 1 && n <= 24) { vk = 0x6F + n; return true; }
            }
            return VkMap.TryGetValue(key, out vk);
        }

        public static bool Parse(string combo, out int mods, out int vk)
        {
            mods = 0; vk = 0;
            if (string.IsNullOrEmpty(combo)) return false;
            string baseKey = null;
            string[] parts = combo.Split('+');
            foreach (string raw in parts)
            {
                string p = raw.Trim();
                if (p.Length == 0) continue;
                if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || p.Equals("Control", StringComparison.OrdinalIgnoreCase)) mods |= 2;
                else if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase)) mods |= 1;
                else if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase)) mods |= 4;
                else if (p.Equals("Win", StringComparison.OrdinalIgnoreCase) || p.Equals("Windows", StringComparison.OrdinalIgnoreCase)) mods |= 8;
                else baseKey = p;
            }
            if (baseKey == null) return false;
            if (!TryVk(baseKey, out vk)) return false;
            return true;
        }

        public static string VkName(int vk)
        {
            if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
            if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
            if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            foreach (KeyValuePair<string, int> kv in VkMap)
            {
                if (kv.Value == vk) return kv.Key;
            }
            return "0x" + vk.ToString("X2");
        }
    }

    public class Config
    {
        public List<string> Apps { get; set; }
        public bool LightTheme { get; set; }
        public string Skin { get; set; }
        public string Font { get; set; }
        public string Language { get; set; }
        public bool TutorialSeen { get; set; }
        public bool ToggleMode { get; set; }
        public bool ReleaseApply { get; set; }
        public int Radius { get; set; }
        public double Opacity { get; set; }
        public List<Profile> Profiles { get; set; }
        public List<ConfigPreset> Presets { get; set; }
        public int ActivePreset { get; set; }

        public Config()
        {
            Apps = new List<string>();
            LightTheme = true;
            Skin = "light";
            Font = "auto";
            Language = "";
            ReleaseApply = true;
            Radius = 170;
            Opacity = 0.93;
            Profiles = new List<Profile>();
            Presets = new List<ConfigPreset>();
            ActivePreset = 0;
        }

        public static Profile CreateDefaultProfile()
        {
            Profile p = new Profile();
            p.Name = L10n.T("default.profileName");
            p.Hotkey = "Ctrl+Alt+Space";
            p.Items[0] = new Item(L10n.T("default.flipH"), "Ctrl+Alt+Shift+F9");
            p.Items[1] = new Item(L10n.T("default.redo"), "Ctrl+Shift+Z");
            p.Items[2] = new Item(L10n.T("default.save"), "Ctrl+S");
            p.Items[3] = new Item(L10n.T("default.enter"), "Enter");
            p.Items[4] = new Item(L10n.T("default.delete"), "Delete");
            p.Items[5] = new Item(L10n.T("default.space"), "Space");
            p.Items[6] = new Item("Tab", "Tab");
            p.Items[7] = new Item("Esc", "Esc");
            return p;
        }

        static void NormalizeProfileList(List<Profile> list)
        {
            if (list.Count == 0) list.Add(CreateDefaultProfile());
            foreach (Profile p in list)
            {
                if (p.Items == null) p.Items = new List<Item>();
                while (p.Items.Count < 8) p.Items.Add(new Item("", ""));
                if (p.Items.Count > 8) p.Items.RemoveRange(8, p.Items.Count - 8);
            }
        }

        public void Normalize()
        {
            string skin = SkinManager.NormalizeId(Skin, LightTheme);
            Skin = skin;
            Font = SkinFonts.NormalizeFontId(Font);
            Language = L10n.NormalizeCode(Language);
            LightTheme = !SkinManager.Get(skin).IsDark;
            if (Profiles == null) Profiles = new List<Profile>();
            if (Presets == null) Presets = new List<ConfigPreset>();

            if (Presets.Count == 0)
            {
                NormalizeProfileList(Profiles);
                ConfigPreset def = new ConfigPreset();
                def.Name = L10n.T("preset.defaultName");
                def.Profiles = new List<Profile>();
                foreach (Profile p in Profiles) def.Profiles.Add(p.Clone());
                Presets.Add(def);
                ActivePreset = 0;
            }
            else
            {
                if (ActivePreset < 0 || ActivePreset >= Presets.Count) ActivePreset = 0;
                for (int i = 0; i < Presets.Count; i++)
                {
                    if (Presets[i] == null) Presets[i] = new ConfigPreset();
                    if (string.IsNullOrEmpty(Presets[i].Name)) Presets[i].Name = L10n.F("preset.numberedName", i + 1);
                    if (Presets[i].Profiles == null) Presets[i].Profiles = new List<Profile>();
                    NormalizeProfileList(Presets[i].Profiles);
                }
                Profiles = new List<Profile>();
                foreach (Profile p in Presets[ActivePreset].Profiles) Profiles.Add(p.Clone());
            }
        }

        public bool SwitchPreset(int index)
        {
            Normalize();
            if (index < 0 || index >= Presets.Count) return false;
            if (ActivePreset >= 0 && ActivePreset < Presets.Count)
            {
                Presets[ActivePreset].Profiles = new List<Profile>();
                foreach (Profile p in Profiles) Presets[ActivePreset].Profiles.Add(p.Clone());
            }
            ActivePreset = index;
            Profiles = new List<Profile>();
            foreach (Profile p in Presets[ActivePreset].Profiles) Profiles.Add(p.Clone());
            Normalize();
            return true;
        }

        static JavaScriptSerializer Ser = CreateSerializer();
        static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = int.MaxValue;
            return s;
        }

        public static Config Load(string jsonPath, string iniPath)
        {
            Config c = null;
            if (File.Exists(jsonPath))
            {
                try { c = Ser.Deserialize<Config>(File.ReadAllText(jsonPath, Encoding.UTF8)); }
                catch { c = null; }
            }
            if (c == null && File.Exists(iniPath))
            {
                c = MigrateIni(iniPath);
            }
            if (c == null)
            {
                c = new Config();
                c.Profiles.Add(CreateDefaultProfile());
            }
            c.Normalize();
            try { c.Save(jsonPath); } catch { }
            return c;
        }

        static Config MigrateIni(string iniPath)
        {
            Config c = new Config();
            Profile p = new Profile();
            p.Name = L10n.T("default.profileName");
            p.Hotkey = "Ctrl+Alt+Space";
            foreach (string raw in File.ReadAllLines(iniPath, Encoding.UTF8))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1).Trim();
                if (key.Equals("Hotkey", StringComparison.OrdinalIgnoreCase)) p.Hotkey = val;
                else if (key.Equals("Apps", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (string part in val.Split(','))
                    {
                        string a = part.Trim();
                        if (a.Length > 0) c.Apps.Add(a);
                    }
                }
                else if (key.Equals("Radius", StringComparison.OrdinalIgnoreCase))
                {
                    int r; if (int.TryParse(val, out r) && r >= 90 && r <= 420) c.Radius = r;
                }
                else if (key.Equals("Opacity", StringComparison.OrdinalIgnoreCase))
                {
                    double o; if (double.TryParse(val, out o) && o >= 0.3 && o <= 1.0) c.Opacity = o;
                }
                else if (key.Equals("Mode", StringComparison.OrdinalIgnoreCase))
                {
                    c.ToggleMode = val.Equals("toggle", StringComparison.OrdinalIgnoreCase);
                }
                else if (key.Equals("Theme", StringComparison.OrdinalIgnoreCase))
                {
                    c.LightTheme = val.Equals("light", StringComparison.OrdinalIgnoreCase);
                }
                else if (key.Equals("ReleaseApply", StringComparison.OrdinalIgnoreCase))
                {
                    c.ReleaseApply = !(val == "0" || val.Equals("false", StringComparison.OrdinalIgnoreCase));
                }
                else if (key.StartsWith("Item", StringComparison.OrdinalIgnoreCase))
                {
                    int idx;
                    if (!int.TryParse(key.Substring(4), out idx)) continue;
                    if (idx < 1 || idx > 8) continue;
                    string label = val;
                    string combo = "";
                    int bar = val.IndexOf('|');
                    if (bar >= 0) { label = val.Substring(0, bar).Trim(); combo = val.Substring(bar + 1).Trim(); }
                    p.Items[idx - 1] = new Item(label, combo);
                }
            }
            c.Profiles.Add(p);
            try { File.Copy(iniPath, iniPath + ".bak", true); } catch { }
            return c;
        }

        public void Save(string jsonPath)
        {
            string json = Ser.Serialize(this);
            File.WriteAllText(jsonPath, json, new UTF8Encoding(false));
        }
    }

    public static class KeySender
    {
        [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        const uint KEYUP = 2;

        static void Down(byte vk) { keybd_event(vk, 0, 0, UIntPtr.Zero); }
        static void Up(byte vk) { keybd_event(vk, 0, KEYUP, UIntPtr.Zero); }

        public static void Send(int mods, int vk)
        {
            if ((mods & 2) != 0) Down(0x11);
            if ((mods & 1) != 0) Down(0x12);
            if ((mods & 4) != 0) Down(0x10);
            if ((mods & 8) != 0) Down(0x5B);
            Thread.Sleep(20);
            Down((byte)vk);
            Thread.Sleep(15);
            Up((byte)vk);
            Thread.Sleep(20);
            if ((mods & 8) != 0) Up(0x5B);
            if ((mods & 4) != 0) Up(0x10);
            if ((mods & 1) != 0) Up(0x12);
            if ((mods & 2) != 0) Up(0x11);
        }

        static bool IsDown(int vk) { return (HotkeyWindow.GetAsyncKeyState(vk) & 0x8000) != 0; }

        public static void SendRespectHeld(int mods, int vk)
        {
            List<int> pressed = new List<int>();
            if ((mods & 2) != 0 && !IsDown(0x11)) { Down(0x11); pressed.Add(0x11); }
            if ((mods & 1) != 0 && !IsDown(0x12)) { Down(0x12); pressed.Add(0x12); }
            if ((mods & 4) != 0 && !IsDown(0x10)) { Down(0x10); pressed.Add(0x10); }
            if ((mods & 8) != 0 && !IsDown(0x5B)) { Down(0x5B); pressed.Add(0x5B); }
            if (pressed.Count > 0) Thread.Sleep(20);
            Down((byte)vk);
            Thread.Sleep(15);
            Up((byte)vk);
            Thread.Sleep(20);
            for (int i = pressed.Count - 1; i >= 0; i--) Up((byte)pressed[i]);
        }
    }

    public class HotkeyWindow : NativeWindow
    {
        public event Action Pressed;
        int id;
        public bool Ok = true;
        public int Mods;
        public int Vk;

        public HotkeyWindow(int id, int mods, int vk)
        {
            this.id = id;
            this.Mods = mods;
            this.Vk = vk;
            CreateHandle(new CreateParams());
            if (!RegisterHotKey(Handle, id, (uint)mods, (uint)vk)) Ok = false;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && m.WParam.ToInt32() == id)
            {
                Action h = Pressed;
                if (h != null) h();
                return;
            }
            base.WndProc(ref m);
        }

        public void DisposeHotkey()
        {
            try { UnregisterHotKey(Handle, id); } catch { }
            DestroyHandle();
        }

        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int vKey);
    }

    public class KeyRingHook
    {
        const int WH_KEYBOARD_LL = 13;
        const int WM_KEYDOWN = 0x0100;
        const int WM_SYSKEYDOWN = 0x0104;
        const int WM_KEYUP = 0x0101;
        const int WM_SYSKEYUP = 0x0105;
        const uint LLKHF_INJECTED = 0x10;

        [StructLayout(LayoutKind.Sequential)]
        struct KBDLLHOOKSTRUCT { public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo; }

        delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string lpModuleName);

        public static readonly int[] Keys = { 0x57, 0x45, 0x44, 0x43, 0x58, 0x5A, 0x41, 0x51 };
        HookProc proc;
        IntPtr hook;
        public Action<int> OnDirection;
        // 当前圆盘是用这个键唤出的。若它恰好也是八个方向键之一（例如 Q），
        // 它只负责开关圆盘，不能再被方向钩子吞掉，否则按键松开时异步键态
        // 会残留为“按下”，导致圆盘不自动收起、其他圆盘热键也被挡住。
        public int HotkeyVk;

        public bool Installed { get { return hook != IntPtr.Zero; } }

        public void Install()
        {
            if (hook != IntPtr.Zero) return;
            proc = HookCallback;
            hook = SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(null), 0);
            Logger.Write("ring hook install ok=" + (hook != IntPtr.Zero) + " err=" + Marshal.GetLastWin32Error());
        }

        public void Uninstall()
        {
            if (hook != IntPtr.Zero) { UnhookWindowsHookEx(hook); hook = IntPtr.Zero; }
        }

        IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN || msg == WM_KEYUP || msg == WM_SYSKEYUP)
                {
                    KBDLLHOOKSTRUCT k = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                    if ((k.flags & LLKHF_INJECTED) == 0)
                    {
                        int idx = -1;
                        for (int i = 0; i < Keys.Length; i++) { if (Keys[i] == (int)k.vkCode) { idx = i; break; } }
                        if (idx >= 0)
                        {
                            if (HotkeyVk != 0 && (int)k.vkCode == HotkeyVk)
                                return CallNextHookEx(hook, nCode, wParam, lParam);
                            bool ctrl = (HotkeyWindow.GetAsyncKeyState(0x11) & 0x8000) != 0;
                            bool alt = (HotkeyWindow.GetAsyncKeyState(0x12) & 0x8000) != 0;
                            bool win = (HotkeyWindow.GetAsyncKeyState(0x5B) & 0x8000) != 0 || (HotkeyWindow.GetAsyncKeyState(0x5C) & 0x8000) != 0;
                            if (!ctrl && !alt && !win)
                            {
                                if (msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN)
                                {
                                    Action<int> h = OnDirection;
                                    if (h != null) h(idx);
                                    return (IntPtr)1;
                                }
                                // 不吞掉方向键的松开事件，否则 GetAsyncKeyState 会一直
                                // 报告按键处于按下状态，圆盘热键的状态轮询会卡住。
                            }
                        }
                    }
                }
            }
            return CallNextHookEx(hook, nCode, wParam, lParam);
        }
    }

    public class RadialForm : Form
    {
        Config cfg;
        Profile profile;
        int active = -1;
        int radius = 170;

        Color Bg = Color.FromArgb(30, 30, 38);
        Color SectorColor = Color.FromArgb(58, 58, 72);
        Color ActiveColor = Color.FromArgb(238, 138, 66);
        Color TextColor = Color.FromArgb(238, 238, 244);
        Color DimColor = Color.FromArgb(150, 150, 162);
        Color RingColor = Color.FromArgb(20, 20, 26);
        Color CenterColor = Color.FromArgb(22, 22, 28);
        Color SepColor = Color.FromArgb(18, 18, 24);
        Color ActiveTextColor = Color.FromArgb(30, 22, 16);
        Color ActiveSubColor = Color.FromArgb(80, 50, 30);

        public RadialForm(Config c)
        {
            cfg = c;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            DoubleBuffered = true;
            BackColor = Bg;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        }

        public void UpdateConfig(Config c) { cfg = c; }
        public void SetProfile(Profile p) { profile = p; }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000;
                cp.ExStyle |= 0x00000080;
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0021) { m.Result = (IntPtr)3; return; }
            base.WndProc(ref m);
        }

        public void ShowAt(Point p)
        {
            if (profile == null || profile.Items == null || profile.Items.Count < 8) return;
            radius = cfg.Radius;
            SkinPalette sp = SkinManager.Get(cfg.Skin);
            Bg = sp.Bg;
            SectorColor = sp.Card2;
            ActiveColor = sp.Accent;
            TextColor = sp.Text;
            DimColor = sp.Sub;
            RingColor = sp.Border;
            CenterColor = sp.Card;
            SepColor = sp.Border;
            ActiveTextColor = sp.OnAccent;
            ActiveSubColor = sp.OnAccent;
            int size = radius * 2;
            int x = p.X - radius;
            int y = p.Y - radius;
            try
            {
                Rectangle wa = Screen.FromPoint(p).Bounds;
                if (x < wa.Left) x = wa.Left;
                if (y < wa.Top) y = wa.Top;
                if (x + size > wa.Right) x = wa.Right - size;
                if (y + size > wa.Bottom) y = wa.Bottom - size;
            }
            catch { }
            Bounds = new Rectangle(x, y, size, size);
            Opacity = cfg.Opacity;
            using (GraphicsPath gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, size - 1, size - 1);
                Region = new Region(gp);
            }
            active = -1;
            Invalidate();
            Show();
            BringToFront();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Bg);

            int cx = radius;
            int cy = radius;
            int box = radius * 2 - 4;
            float sweep = 45f;

            for (int i = 0; i < 8; i++)
            {
                float start = -90f + i * 45f - 22.5f;
                using (SolidBrush b = new SolidBrush(i == active ? ActiveColor : SectorColor))
                {
                    g.FillPie(b, 2, 2, box, box, start, sweep);
                }
            }

            using (Pen sep = new Pen(SepColor, 2f))
            {
                for (int i = 0; i < 8; i++)
                {
                    double a = (-90.0 + i * 45.0 + 22.5) * Math.PI / 180.0;
                    float x2 = cx + (float)(Math.Cos(a) * (radius - 4));
                    float y2 = cy + (float)(Math.Sin(a) * (radius - 4));
                    g.DrawLine(sep, cx, cy, x2, y2);
                }
            }

            using (SolidBrush centerBrush = new SolidBrush(CenterColor))
            {
                g.FillEllipse(centerBrush, cx - 54, cy - 54, 108, 108);
            }
            using (Pen ring = new Pen(RingColor, 2f))
            {
                g.DrawEllipse(ring, cx - 54, cy - 54, 108, 108);
            }

            using (Font fName = SkinFonts.Create(cfg.Skin, cfg.Font, 11f, FontStyle.Bold, "Microsoft YaHei UI"))
            using (Font fKey = new Font("Consolas", 9f, FontStyle.Regular))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < 8; i++)
                {
                    double a = (-90.0 + i * 45.0) * Math.PI / 180.0;
                    float lx = cx + (float)(Math.Cos(a) * radius * 0.63);
                    float ly = cy + (float)(Math.Sin(a) * radius * 0.63);
                    Item it = profile.Items[i];
                    string label = string.IsNullOrEmpty(it.Label) ? "-" : it.Label;
                    string keyText = it.IsValid ? it.Combo : L10n.T("radial.notSet");

                    bool act = (i == active);
                    using (SolidBrush tb = new SolidBrush(act ? ActiveTextColor : TextColor))
                    {
                        g.DrawString(label, fName, tb, lx, ly - 10, sf);
                    }
                    using (SolidBrush kb = new SolidBrush(act ? ActiveSubColor : DimColor))
                    {
                        g.DrawString(keyText, fKey, kb, lx, ly + 13, sf);
                    }
                }

                using (SolidBrush hint = new SolidBrush(DimColor))
                using (Font fHint = SkinFonts.Create(cfg.Skin, cfg.Font, 9f, FontStyle.Regular, "Microsoft YaHei UI"))
                using (Font fHintSmall = SkinFonts.Create(cfg.Skin, cfg.Font, 7.5f, FontStyle.Regular, "Microsoft YaHei UI"))
                {
                    g.DrawString(L10n.T("radial.releaseToRun"), fHint, hint, cx, cy - 8, sf);
                    g.DrawString(L10n.T("radial.clickCenterCancel"), fHintSmall, hint, cx, cy + 12, sf);
                }
            }
        }

        public int ActiveIndex { get { return active; } }

        public void UpdateActiveFromCursor()
        {
            if (!Visible) return;
            Point p = PointToClient(Cursor.Position);
            UpdateActive(p);
        }

        void UpdateActive(Point p)
        {
            int dx = p.X - radius;
            int dy = p.Y - radius;
            double dist = Math.Sqrt((double)dx * dx + (double)dy * dy);
            int idx = -1;
            if (dist > 52)
            {
                double ang = Math.Atan2(dy, dx) * 180.0 / Math.PI;
                double fromTop = (ang + 90.0 + 360.0) % 360.0;
                idx = (int)Math.Floor((fromTop + 22.5) / 45.0) % 8;
            }
            if (idx != active) { active = idx; Invalidate(); }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            UpdateActive(e.Location);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            UpdateActive(e.Location);
            if (active < 0) { HideMenu(); return; }
            ExecuteActive();
        }

        public void HideMenu()
        {
            active = -1;
            Hide();
        }

        public void ExecuteSector(int idx)
        {
            if (idx >= 0 && profile != null && profile.Items != null && idx < profile.Items.Count)
            {
                Item it = profile.Items[idx];
                int m, v;
                if (ComboParser.Parse(it.Combo, out m, out v)) KeySender.Send(m, v);
            }
            HideMenu();
        }

        public void ExecuteActive()
        {
            ExecuteSector(active);
        }
    }

    public static class StartupMgr
    {
        public static string LnkPath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "PenRadial.lnk"); }
        }

        public static void Set(bool on)
        {
            string lnk = LnkPath;
            if (!on)
            {
                try { if (File.Exists(lnk)) File.Delete(lnk); } catch { }
                return;
            }
            try
            {
                string exe = Application.ExecutablePath;
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                Type st = sc.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { exe });
                st.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { "--tray" });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(exe) });
                st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { L10n.T("startup.shortcutDesc") });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            }
            catch { }
        }
    }

    public static class CspWorkspace
    {
        public class Row
        {
            public long Id;
            public string Type;
            public string Command;
            public string Key;
            public int Mod;
        }

        public class AutoAction
        {
            public string Uuid;
            public string Name;
            public string File;
        }

        public class ToolRow
        {
            public long Id;
            public string Key;
            public string Uuid;
        }

        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_open_v2(byte[] filename, out IntPtr db, int flags, IntPtr vfs);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int nByte, out IntPtr stmt, IntPtr tail);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_step(IntPtr stmt);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr sqlite3_column_text(IntPtr stmt, int col);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_column_bytes(IntPtr stmt, int col);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern long sqlite3_column_int64(IntPtr stmt, int col);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_close(IntPtr db);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int sqlite3_exec(IntPtr db, byte[] sql, IntPtr cb, IntPtr arg, out IntPtr errmsg);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr sqlite3_errmsg(IntPtr db);
        [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void sqlite3_free(IntPtr p);

        static byte[] Z(string s) { return Encoding.UTF8.GetBytes(s + "\0"); }

        static string Text(IntPtr stmt, int col)
        {
            IntPtr p = sqlite3_column_text(stmt, col);
            int n = sqlite3_column_bytes(stmt, col);
            if (p == IntPtr.Zero || n <= 0) return "";
            byte[] b = new byte[n];
            Marshal.Copy(p, b, 0, n);
            return Encoding.UTF8.GetString(b);
        }

        static string Err(IntPtr db) { try { return Marshal.PtrToStringAnsi(sqlite3_errmsg(db)); } catch { return ""; } }

        public static string WorkSpaceDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CELSYSUserData", "CELSYS", "CLIPStudioPaintVer1_5_0", "WorkSpace"); }
        }

        static bool GetCurrent(string dir, out string file, out string name)
        {
            file = null; name = null;
            string info = Path.Combine(dir, "workspacelistinfo.spwi");
            if (!File.Exists(info)) return false;
            IntPtr db;
            if (sqlite3_open_v2(Z(info), out db, 1, IntPtr.Zero) != 0) return false;
            try
            {
                IntPtr st;
                if (sqlite3_prepare_v2(db, Z("select workspacecurrentfilename, workspacecurrentname from workspacecurrent limit 1"), -1, out st, IntPtr.Zero) == 0)
                {
                    try
                    {
                        if (sqlite3_step(st) == 100)
                        {
                            file = Text(st, 0);
                            name = Text(st, 1);
                        }
                    }
                    finally { sqlite3_finalize(st); }
                }
            }
            finally { sqlite3_close(db); }
            return !string.IsNullOrEmpty(file);
        }

        static List<Row> ReadRows(string path, out string err)
        {
            return ReadRows(path, out err, "workspaceshortcutmenu");
        }

        static List<Row> ReadRows(string path, out string err, string table)
        {
            err = "";
            List<Row> list = new List<Row>();
            IntPtr db;
            if (sqlite3_open_v2(Z(path), out db, 1, IntPtr.Zero) != 0) { err = L10n.T("ws.cantOpenFile"); return list; }
            try
            {
                IntPtr st;
                if (sqlite3_prepare_v2(db, Z("select _PW_ID, menucommandtype, menucommand, shortcut, modifier from " + table), -1, out st, IntPtr.Zero) != 0)
                {
                    err = Err(db);
                    return list;
                }
                try
                {
                    while (sqlite3_step(st) == 100)
                    {
                        Row r = new Row();
                        r.Id = sqlite3_column_int64(st, 0);
                        r.Type = Text(st, 1);
                        r.Command = Text(st, 2);
                        r.Key = Text(st, 3);
                        r.Mod = (int)sqlite3_column_int64(st, 4);
                        list.Add(r);
                    }
                }
                finally { sqlite3_finalize(st); }
            }
            finally { sqlite3_close(db); }
            return list;
        }

        static List<ToolRow> ReadToolRows(string path, out string err)
        {
            err = "";
            List<ToolRow> list = new List<ToolRow>();
            IntPtr db;
            if (sqlite3_open_v2(Z(path), out db, 1, IntPtr.Zero) != 0) { err = L10n.T("ws.cantOpenFile"); return list; }
            try
            {
                IntPtr st;
                if (sqlite3_prepare_v2(db, Z("select _PW_ID, shortcut, hex(uuid) from workspaceshortcuttool"), -1, out st, IntPtr.Zero) != 0)
                {
                    err = Err(db);
                    return list;
                }
                try
                {
                    while (sqlite3_step(st) == 100)
                    {
                        ToolRow r = new ToolRow();
                        r.Id = sqlite3_column_int64(st, 0);
                        r.Key = Text(st, 1);
                        r.Uuid = Text(st, 2);
                        list.Add(r);
                    }
                }
                finally { sqlite3_finalize(st); }
            }
            finally { sqlite3_close(db); }
            return list;
        }

        // CSP 工具面板（default.tgm）当前的一级工具组，按面板顺序读取。
        // 手动刷新时会重新执行；在 CSP 里新增工具组后不需要重开圆盘。
        public static List<CspFunction> GetPaletteTools(out string err)
        {
            err = "";
            List<CspFunction> list = new List<CspFunction>();
            try
            {
                string toolDir = Path.Combine(Path.GetDirectoryName(WorkSpaceDir), "Tool");
                string palettePath = Path.Combine(toolDir, "default.tgm");
                string toolsPath = Path.Combine(toolDir, "EditImageTool.todb");
                if (!File.Exists(palettePath))
                {
                    err = L10n.T("ws.noTgm");
                    return list;
                }

                Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (File.Exists(toolsPath))
                {
                    IntPtr toolDb;
                    if (sqlite3_open_v2(Z(toolsPath), out toolDb, 1, IntPtr.Zero) == 0)
                    {
                        try
                        {
                            IntPtr st;
                            if (sqlite3_prepare_v2(toolDb, Z("select upper(hex(NodeUuid)), NodeName from Node"), -1, out st, IntPtr.Zero) == 0)
                            {
                                try
                                {
                                    while (sqlite3_step(st) == 100)
                                    {
                                        string uuid = Text(st, 0).ToUpperInvariant();
                                        string name = Text(st, 1);
                                        if (uuid.Length > 0 && name.Length > 0 && !names.ContainsKey(uuid))
                                            names[uuid] = name;
                                    }
                                }
                                finally { sqlite3_finalize(st); }
                            }
                        }
                        finally { sqlite3_close(toolDb); }
                    }
                }

                IntPtr db;
                if (sqlite3_open_v2(Z(palettePath), out db, 1, IntPtr.Zero) != 0)
                {
                    err = L10n.T("ws.cantOpenTgm");
                    return list;
                }
                try
                {
                    IntPtr st;
                    if (sqlite3_prepare_v2(db, Z("select upper(hex(toolgroupvariantnodeuuid)) from toolgroup order by _PW_ID"), -1, out st, IntPtr.Zero) != 0)
                    {
                        err = L10n.F("ws.readTgmFailed", Err(db));
                        return list;
                    }
                    try
                    {
                        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        while (sqlite3_step(st) == 100)
                        {
                            string uuid = Text(st, 0).ToUpperInvariant();
                            if (uuid.Length != 32 || !seen.Add(uuid)) continue;
                            string name;
                            if (!names.TryGetValue(uuid, out name) || string.IsNullOrEmpty(name))
                                name = L10n.F("ws.toolFallbackName", uuid.Substring(0, 8));
                            CspFunction f = new CspFunction();
                            f.Kind = "tool";
                            f.ToolUuid = uuid;
                            f.Name = name;
                            f.Category = "工具";
                            f.Aliases = new string[] { name, uuid, uuid.Substring(0, 8) };
                            list.Add(f);
                        }
                    }
                    finally { sqlite3_finalize(st); }
                }
                finally { sqlite3_close(db); }
                if (list.Count == 0) err = L10n.T("ws.noPaletteTools");
            }
            catch (Exception ex) { err = L10n.F("ws.readTgmFailed", ex.Message); }
            return list;
        }

        static bool Exec(string path, string sql, out string err)
        {
            err = "";
            IntPtr db;
            if (sqlite3_open_v2(Z(path), out db, 2, IntPtr.Zero) != 0) { err = L10n.T("ws.cantOpenFile"); return false; }
            try
            {
                IntPtr em;
                int rc = sqlite3_exec(db, Z(sql), IntPtr.Zero, IntPtr.Zero, out em);
                if (em != IntPtr.Zero)
                {
                    err = Marshal.PtrToStringAnsi(em);
                    sqlite3_free(em);
                }
                return rc == 0;
            }
            finally { sqlite3_close(db); }
        }

        static string Esc(string s) { return (s == null ? "" : s).Replace("'", "''"); }

        // Convert our combo text (Ctrl+Alt+Shift+F10 etc.) to CSP's "KEY" + modifier bits (Alt=1, Shift=2, Ctrl=4).
        public static string KeyForCombo(string combo, out int cspMods)
        {
            cspMods = 0;
            int mods, vk;
            if (!ComboParser.Parse(combo, out mods, out vk)) return null;
            if ((mods & 8) != 0) return null;
            if ((mods & 1) != 0) cspMods |= 1;
            if ((mods & 4) != 0) cspMods |= 2;
            if ((mods & 2) != 0) cspMods |= 4;
            if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();
            if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
            if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            switch (vk)
            {
                case 0x0D: return "ENTER";
                case 0x20: return "SPACE";
                case 0x09: return "TAB";
                case 0x1B: return "ESC";
                case 0x08: return "BACKSPACE";
                case 0x2E: return "DELETE";
                case 0x24: return "HOME";
                case 0x23: return "END";
                case 0x21: return "PAGEUP";
                case 0x22: return "PAGEDOWN";
                case 0x25: return "LEFT";
                case 0x26: return "UP";
                case 0x27: return "RIGHT";
                case 0x28: return "DOWN";
                case 0x2D: return "INSERT";
                case 0xBD: return "-";
                case 0xBB: return "=";
                case 0xBC: return ",";
                case 0xBE: return ".";
                case 0xBF: return "/";
                case 0xDC: return "\\";
                case 0xBA: return ";";
                case 0xDE: return "'";
                case 0xDB: return "[";
                case 0xDD: return "]";
                case 0xC0: return "`";
                case 0x6A: return "NUM*";
                case 0x6B: return "NUM+";
                case 0x6D: return "NUM-";
                case 0x6E: return "NUM.";
                case 0x6F: return "NUM/";
                default: return null;
            }
        }

        public static bool IsCspRunning()
        {
            try { return Process.GetProcessesByName("CLIPStudioPaint").Length > 0; }
            catch { return false; }
        }

        // Writes wheel sector shortcuts into the current CSP workspace.
        // workDir == null/empty means use the real CELSYSUserData path (for tests pass a temp dir).
        public static bool Sync(Config cfg, string workDir, out string message)
        {
            message = "";
            if (string.IsNullOrEmpty(workDir)) workDir = WorkSpaceDir;
            string file, name;
            if (!GetCurrent(workDir, out file, out name))
            {
                message = L10n.T("ws.noWorkspaceSpwi");
                return false;
            }
            string main = Path.Combine(workDir, file);
            if (!File.Exists(main))
            {
                message = L10n.F("ws.noWorkspaceFile", main);
                return false;
            }
            // CSP 把当前会话的改动保存在 Modified 副本里；主文件可能是较早的
            // 已登记版本。读取时优先用 Modified，否则刚新增的工具/快捷键会漏掉。
            string statePath = CurrentWorkspacePath(workDir, file);
            string err;
            List<Row> rows = ReadRows(statePath, out err);
            if (rows.Count == 0)
            {
                message = L10n.F("ws.readWsFailed", err);
                return false;
            }
            List<ToolRow> toolRows = ReadToolRows(statePath, out err);

            int bound = 0, updated = 0, skipped = 0;
            List<string> notes = new List<string>();
            HashSet<string> usedCommands = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // First: auto-bind sectors that don't yet know their CSP command, by matching the current combo
            foreach (Profile p in cfg.Profiles)
            {
                foreach (Item it in p.Items)
                {
                    if (string.IsNullOrEmpty(it.Combo)) continue;
                    if (!string.IsNullOrEmpty(it.CspCommand)) continue;
                    int m;
                    string key = KeyForCombo(it.Combo, out m);
                    if (key == null) { skipped++; continue; }
                    Row first = null;
                    bool ambiguous = false;
                    foreach (Row r in rows)
                    {
                        if (r.Mod == m && r.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
                        {
                            if (first == null) first = r;
                            else if (!(r.Command == first.Command && r.Type == first.Type)) { ambiguous = true; break; }
                        }
                    }
                    ToolRow toolFirst = null;
                    bool toolAmbiguous = false;
                    if (m == 0)
                    {
                        foreach (ToolRow t in toolRows)
                        {
                            if (string.IsNullOrEmpty(t.Key) || t.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                            if (!t.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                            if (toolFirst == null) toolFirst = t;
                            else if (!t.Uuid.Equals(toolFirst.Uuid, StringComparison.OrdinalIgnoreCase)) { toolAmbiguous = true; break; }
                        }
                    }
                    if (first != null && toolFirst != null) ambiguous = true;
                    if (ambiguous || toolAmbiguous)
                    {
                        skipped++;
                        notes.Add(L10n.F("ws.syncMultiMatch", p.Name, it.Label));
                        continue;
                    }
                    if (first == null && toolFirst == null)
                    {
                        skipped++;
                        continue;
                    }
                    if (first != null)
                    {
                        it.CspCommand = first.Command;
                        it.CspType = first.Type;
                        it.CspShortcut = first.Key + "|" + first.Mod;
                    }
                    else
                    {
                        it.CspCommand = toolFirst.Uuid;
                        it.CspType = "tool";
                        it.CspShortcut = key + "|0";
                    }
                    bound++;
                }
            }

            // Second: build update list for bound sectors whose combo differs from CspShortcut
            List<Item> changedItems = new List<Item>();
            List<Row> targets = new List<Row>();
            List<string> newKeys = new List<string>();
            List<int> newMods = new List<int>();
            List<Item> changedToolItems = new List<Item>();
            List<string> toolChangeKeys = new List<string>();
            List<string> toolChangeUuids = new List<string>();
            HashSet<string> seenCmds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Profile p in cfg.Profiles)
            {
                foreach (Item it in p.Items)
                {
                    if (string.IsNullOrEmpty(it.CspCommand) || string.IsNullOrEmpty(it.Combo)) continue;
                    int m;
                    string key = KeyForCombo(it.Combo, out m);
                    if (key == null)
                    {
                        notes.Add(L10n.F("ws.syncBadCombo", it.Label, it.Combo));
                        skipped++;
                        continue;
                    }
                    if (it.CspType == "tool")
                    {
                        if (m != 0)
                        {
                            notes.Add(L10n.F("ws.syncToolSingleKey", it.Label));
                            skipped++;
                            continue;
                        }
                        ToolRow tr = null;
                        foreach (ToolRow t in toolRows)
                        {
                            if (t.Uuid.Equals(it.CspCommand, StringComparison.OrdinalIgnoreCase)) { tr = t; break; }
                        }
                        if (tr == null)
                        {
                            notes.Add(L10n.F("ws.syncToolNotFound", it.CspCommand, it.Label));
                            skipped++;
                            continue;
                        }
                        string currentToolSig = (string.IsNullOrEmpty(tr.Key) || tr.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) ? "" : tr.Key + "|0";
                        string newToolSig = key + "|0";
                        if (currentToolSig == newToolSig) { it.CspShortcut = newToolSig; continue; }
                        if (!seenCmds.Add("tool:" + it.CspCommand))
                        {
                            notes.Add(L10n.T("ws.syncToolMultiBound"));
                            skipped++;
                            continue;
                        }
                        changedToolItems.Add(it);
                        toolChangeKeys.Add(key);
                        toolChangeUuids.Add(it.CspCommand);
                        updated++;
                        continue;
                    }
                    string sig = key + "|" + m;
                    if (it.CspShortcut == sig) continue;
                    string cmdSig = it.CspType + ":" + it.CspCommand;
                    if (!seenCmds.Add(cmdSig))
                    {
                        notes.Add(L10n.F("ws.syncCmdMultiBound", it.CspCommand));
                        skipped++;
                        continue;
                    }
                    Row target = null;
                    if (!string.IsNullOrEmpty(it.CspShortcut))
                    {
                        string[] parts = it.CspShortcut.Split('|');
                        int om;
                        if (parts.Length == 2 && int.TryParse(parts[1], out om))
                        {
                            foreach (Row r in rows)
                            {
                                if (r.Command == it.CspCommand && r.Type == it.CspType && r.Mod == om && r.Key.Equals(parts[0], StringComparison.OrdinalIgnoreCase)) { target = r; break; }
                            }
                        }
                    }
                    if (target == null)
                    {
                        foreach (Row r in rows)
                        {
                            if (r.Command == it.CspCommand && (string.IsNullOrEmpty(it.CspType) || r.Type == it.CspType)) { target = r; break; }
                        }
                    }
                    if (target == null)
                    {
                        notes.Add(L10n.F("ws.syncCmdNotFound", it.CspCommand, it.Label));
                        skipped++;
                        continue;
                    }
                    changedItems.Add(it);
                    targets.Add(target);
                    newKeys.Add(key);
                    newMods.Add(m);
                    updated++;
                }
            }

            if (updated > 0)
            {
                // Backup before modifying
                try
                {
                    string bdir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "歪的魔幻轮盘", "CspBackup");
                    Directory.CreateDirectory(bdir);
                    string ts = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
                    File.Copy(main, Path.Combine(bdir, Path.GetFileName(main) + "." + ts + ".bak"), true);
                    string modBak = Path.Combine(workDir, "Modified", file);
                    if (File.Exists(modBak)) File.Copy(modBak, Path.Combine(bdir, "Modified_" + Path.GetFileName(modBak) + "." + ts + ".bak"), true);
                    string activeBak = ActiveShortcutPathFor(workDir);
                    if (!string.IsNullOrEmpty(activeBak) && File.Exists(activeBak))
                        File.Copy(activeBak, Path.Combine(bdir, "default.khc." + ts + ".bak"), true);
                }
                catch { }

                string script = "BEGIN;\n";
                for (int i = 0; i < targets.Count; i++)
                {
                    Row t = targets[i];
                    script += "UPDATE workspaceshortcutmenu SET shortcut='" + Esc(newKeys[i]) + "', modifier=" + newMods[i] +
                              " WHERE menucommand='" + Esc(t.Command) + "' AND menucommandtype='" + Esc(t.Type) +
                              "' AND shortcut='" + Esc(t.Key) + "' AND modifier=" + t.Mod + ";\n";
                }
                for (int i = 0; i < changedToolItems.Count; i++)
                {
                    script += "UPDATE workspaceshortcuttool SET shortcut='" + Esc(toolChangeKeys[i]) +
                              "' WHERE hex(uuid)='" + Esc(toolChangeUuids[i].ToUpperInvariant()) + "';\n";
                }
                script += "COMMIT;";

                string e1;
                if (!Exec(main, script, out e1))
                {
                    message = L10n.F("ws.writeWsFailed", e1, main);
                    return false;
                }
                string modPath = Path.Combine(workDir, "Modified", file);
                if (File.Exists(modPath))
                {
                    string e2;
                    if (!Exec(modPath, script, out e2))
                    {
                        message = L10n.F("ws.writeModFailed", e2);
                        return false;
                    }
                }
                // CSP 启动读取的当前快捷键文件也要同步写，否则只写工作区时
                // 还得在 CSP 里手动“重新读取工作区”才会生效。
                string activePath = ActiveShortcutPathFor(workDir);
                if (targets.Count > 0 && !string.IsNullOrEmpty(activePath) && File.Exists(activePath))
                {
                    for (int i = 0; i < targets.Count; i++)
                    {
                        string eActive;
                        Row t = targets[i];
                        if (!ApplySetOneFile(activePath, t.Command, t.Type, newKeys[i], newMods[i], out eActive, "shortcutmenu"))
                        {
                            message = L10n.F("ws.writeKhcFailed", eActive);
                            return false;
                        }
                    }
                }
                for (int i = 0; i < changedItems.Count; i++) changedItems[i].CspShortcut = newKeys[i] + "|" + newMods[i];
                for (int i = 0; i < changedToolItems.Count; i++) changedToolItems[i].CspShortcut = toolChangeKeys[i] + "|0";
            }

            System.Text.StringBuilder sb = new StringBuilder();
            if (updated > 0)
                sb.Append(L10n.F("ws.syncUpdated", name, updated));
            else
                sb.Append(L10n.F("ws.syncUpToDate", name));
            if (bound > 0) sb.Append(L10n.F("ws.syncBoundCount", bound));
            if (skipped > 0) sb.Append(L10n.F("ws.syncSkippedCount", skipped));
            foreach (string n in notes) sb.Append("\n· " + n);
            sb.Append(L10n.T("ws.syncReopenNote"));
            message = sb.ToString();
            return true;
        }

        static string ResolveDir(string workDir) { return string.IsNullOrEmpty(workDir) ? WorkSpaceDir : workDir; }

        static int FindBytes(byte[] data, byte[] pat, int start)
        {
            for (int i = start; i <= data.Length - pat.Length; i++)
            {
                int j = 0;
                while (j < pat.Length && data[i + j] == pat[j]) j++;
                if (j == pat.Length) return i;
            }
            return -1;
        }

        static List<int> FindAll(byte[] data, byte[] pat)
        {
            List<int> list = new List<int>();
            int pos = 0;
            while (true)
            {
                int i = FindBytes(data, pat, pos);
                if (i < 0) break;
                list.Add(i);
                pos = i + 1;
            }
            return list;
        }

        public static List<AutoAction> ListAutoActions(string workDir, out string err)
        {
            err = "";
            List<AutoAction> list = new List<AutoAction>();
            try
            {
                string dir = ResolveDir(workDir);
                string actionDir = Path.Combine(Path.GetDirectoryName(dir), "Action");
                if (!Directory.Exists(actionDir)) { err = L10n.T("ws.noAutoActionDir"); return list; }
                string[] files = Directory.GetFiles(actionDir, "user_*.laf");
                Array.Sort(files);
                byte[] nameKey = Encoding.ASCII.GetBytes("actionName\x06\x01");
                byte[] uuidKey = Encoding.ASCII.GetBytes("actionUuid\x06\x01");
                foreach (string p in files)
                {
                    byte[] data;
                    try { data = File.ReadAllBytes(p); } catch { continue; }
                    List<int> ups = FindAll(data, uuidKey);
                    List<int> nps = FindAll(data, nameKey);
                    bool[] used = new bool[nps.Count];
                    foreach (int upos in ups)
                    {
                        int best = -1, bestDist = int.MaxValue;
                        for (int i = 0; i < nps.Count; i++)
                        {
                            if (used[i]) continue;
                            int d = Math.Abs(nps[i] - upos);
                            if (d < bestDist) { bestDist = d; best = i; }
                        }
                        if (best < 0 || bestDist > 1000) continue;
                        int up = upos + uuidKey.Length;
                        if (up >= data.Length) continue;
                        int ulen = data[up];
                        if (ulen <= 0 || ulen >= 0x80 || up + 1 + ulen > data.Length) continue;
                        string uuid = Encoding.ASCII.GetString(data, up + 1, ulen);
                        int np = nps[best] + nameKey.Length;
                        if (np >= data.Length) continue;
                        int nlen = data[np];
                        if (nlen <= 0 || nlen >= 0x80 || np + 1 + nlen > data.Length) continue;
                        string name = Encoding.UTF8.GetString(data, np + 1, nlen);
                        used[best] = true;
                        AutoAction a = new AutoAction();
                        a.Uuid = uuid;
                        a.Name = name;
                        a.File = Path.GetFileName(p);
                        list.Add(a);
                    }
                }
            }
            catch (Exception ex) { err = ex.Message; }
            return list;
        }

        public static List<Row> GetCurrentRows(string workDir, out string file, out string name, out string err)
        {
            err = "";
            string dir = ResolveDir(workDir);
            if (!GetCurrent(dir, out file, out name)) { err = L10n.T("ws.noCurrentWs"); return new List<Row>(); }
            return ReadRows(CurrentWorkspacePath(dir, file), out err);
        }

        public static List<ToolRow> GetCurrentToolRows(string workDir, out string file, out string name, out string err)
        {
            err = "";
            string dir = ResolveDir(workDir);
            if (!GetCurrent(dir, out file, out name)) { err = L10n.T("ws.noCurrentWs"); return new List<ToolRow>(); }
            return ReadToolRows(CurrentWorkspacePath(dir, file), out err);
        }

        static string CurrentWorkspacePath(string dir, string file)
        {
            string modified = Path.Combine(dir, "Modified", file);
            return File.Exists(modified) ? modified : Path.Combine(dir, file);
        }

        public static string ComboText(string key, int mod)
        {
            if (string.IsNullOrEmpty(key) || key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return "";
            string s = "";
            if ((mod & 4) != 0) s += "Ctrl+";
            if ((mod & 1) != 0) s += "Alt+";
            if ((mod & 2) != 0) s += "Shift+";
            return s + key;
        }

        public static bool FindFreeCombo(List<Profile> profiles, HashSet<string> extraUsed, string workDir, out string combo, out string key, out int mod)
        {
            combo = null; key = null; mod = 0;
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string file, name, err;
            List<Row> rows = GetCurrentRows(workDir, out file, out name, out err);
            foreach (Row r in rows)
            {
                if (!string.IsNullOrEmpty(r.Key) && !r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    used.Add(r.Key.ToUpperInvariant() + "|" + r.Mod);
            }
            if (profiles != null)
            {
                foreach (Profile p in profiles)
                {
                    string k; int m;
                    k = KeyForCombo(p.Hotkey, out m);
                    if (k != null) used.Add(k.ToUpperInvariant() + "|" + m);
                    if (p.Items == null) continue;
                    foreach (Item it in p.Items)
                    {
                        if (string.IsNullOrEmpty(it.Combo)) continue;
                        k = KeyForCombo(it.Combo, out m);
                        if (k != null) used.Add(k.ToUpperInvariant() + "|" + m);
                    }
                }
            }
            if (extraUsed != null) foreach (string s in extraUsed) used.Add(s.ToUpperInvariant());
            string[] prefixes = { "Ctrl+Alt+Shift+", "Ctrl+Alt+", "Ctrl+Shift+", "Alt+Shift+" };
            foreach (string pre in prefixes)
            {
                for (char c = 'A'; c <= 'Z'; c++)
                {
                    string cand = pre + c;
                    string ck; int cm;
                    ck = KeyForCombo(cand, out cm);
                    if (ck == null) continue;
                    if (used.Contains(ck.ToUpperInvariant() + "|" + cm)) continue;
                    combo = cand; key = ck; mod = cm; return true;
                }
                for (char c = '0'; c <= '9'; c++)
                {
                    string cand = pre + c;
                    string ck; int cm;
                    ck = KeyForCombo(cand, out cm);
                    if (ck == null) continue;
                    if (used.Contains(ck.ToUpperInvariant() + "|" + cm)) continue;
                    combo = cand; key = ck; mod = cm; return true;
                }
                for (int f = 1; f <= 12; f++)
                {
                    string cand = pre + "F" + f;
                    string ck; int cm;
                    ck = KeyForCombo(cand, out cm);
                    if (ck == null) continue;
                    if (used.Contains(ck.ToUpperInvariant() + "|" + cm)) continue;
                    combo = cand; key = ck; mod = cm; return true;
                }
            }
            return false;
        }

        // CSP 的工具快捷键只能是单键。自动挑键时只考虑字母键盘右半边：
        // Y U I O P / H J K L / N M，避免左半边单键容易误触。
        // 这些键都被占用时返回 false，不回退到左半边或数字。
        public static bool IsRightHandToolKey(string key)
        {
            if (string.IsNullOrEmpty(key) || key.Length != 1) return false;
            return "YUIOPHJKLNM".IndexOf(char.ToUpperInvariant(key[0])) >= 0;
        }

        public static bool FindFreeToolKey(List<Profile> profiles, HashSet<string> extraUsed, string workDir, out string key)
        {
            key = null;
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string file, name, err;
            List<Row> rows = GetCurrentRows(workDir, out file, out name, out err);
            foreach (Row r in rows)
            {
                if (r.Mod == 0 && !string.IsNullOrEmpty(r.Key) && !r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    used.Add(r.Key.ToUpperInvariant());
            }
            List<ToolRow> tools = GetCurrentToolRows(workDir, out file, out name, out err);
            foreach (ToolRow t in tools)
            {
                if (!string.IsNullOrEmpty(t.Key) && !t.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    used.Add(t.Key.ToUpperInvariant());
            }
            if (profiles != null)
            {
                foreach (Profile p in profiles)
                {
                    string k; int m;
                    k = KeyForCombo(p.Hotkey, out m);
                    if (k != null && m == 0) used.Add(k.ToUpperInvariant());
                    if (p.Items == null) continue;
                    foreach (Item it in p.Items)
                    {
                        if (string.IsNullOrEmpty(it.Combo)) continue;
                        k = KeyForCombo(it.Combo, out m);
                        if (k != null && m == 0) used.Add(k.ToUpperInvariant());
                    }
                }
            }
            if (extraUsed != null) foreach (string s in extraUsed) used.Add(s.ToUpperInvariant());
            string letters = "YUIOPHJKLNM";
            for (int i = 0; i < letters.Length; i++)
            {
                string cand = letters[i].ToString();
                if (used.Contains(cand)) continue;
                key = cand;
                return true;
            }
            return false;
        }

        public class ToolKeyChoice
        {
            public string Key;
            public List<string> OwnerUuids = new List<string>();
            public List<string> OwnerNames = new List<string>();
            public bool IsFree { get { return OwnerUuids.Count == 0; } }
            public string OwnerText { get { return string.Join("、", OwnerNames.ToArray()); } }
        }

        // 右侧单键自动挑键：先用完全空闲的；都被占用时，返回占用这个键的
        // CSP 工具（圆盘正在用的键不算，不能和圆盘抢）。调用方负责在替换前确认。
        public static ToolKeyChoice FindRightHandToolKeyChoice(List<Profile> profiles, HashSet<string> extraUsed, string workDir, out string err)
        {
            err = "";
            string file, name, rowErr;
            List<ToolRow> tools = GetCurrentToolRows(workDir, out file, out name, out err);
            if (tools.Count == 0 && !string.IsNullOrEmpty(err)) return null;
            List<Row> rows = GetCurrentRows(workDir, out file, out name, out rowErr);
            if (rows.Count == 0 && !string.IsNullOrEmpty(rowErr)) { err = rowErr; return null; }

            HashSet<string> blocked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (extraUsed != null) foreach (string s in extraUsed) blocked.Add(s.ToUpperInvariant());
            if (profiles != null)
            {
                foreach (Profile p in profiles)
                {
                    string k; int m;
                    k = KeyForCombo(p.Hotkey, out m);
                    if (k != null && m == 0) blocked.Add(k.ToUpperInvariant());
                    if (p.Items == null) continue;
                    foreach (Item it in p.Items)
                    {
                        if (string.IsNullOrEmpty(it.Combo)) continue;
                        k = KeyForCombo(it.Combo, out m);
                        if (k != null && m == 0) blocked.Add(k.ToUpperInvariant());
                    }
                }
            }

            // 无修饰键的菜单快捷键也占着这个键；这里不抢菜单命令，只考虑工具快捷键的冲突。
            HashSet<string> menuSingle = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Row r in rows)
            {
                if (r.Mod == 0 && !string.IsNullOrEmpty(r.Key) && !r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase))
                    menuSingle.Add(r.Key.ToUpperInvariant());
            }
            Dictionary<string, List<string>> owners = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (ToolRow t in tools)
            {
                if (string.IsNullOrEmpty(t.Key) || t.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                List<string> uuids;
                if (!owners.TryGetValue(t.Key.ToUpperInvariant(), out uuids)) { uuids = new List<string>(); owners[t.Key.ToUpperInvariant()] = uuids; }
                if (!uuids.Contains(t.Uuid)) uuids.Add(t.Uuid);
            }

            Dictionary<string, string> names = ReadToolNodeNames(out err);
            string funcErr;
            foreach (CspFunction f in CspFunctionCatalog.Build(out funcErr))
                if (f.Kind == "tool" && !string.IsNullOrEmpty(f.ToolUuid)) names[f.ToolUuid.ToUpperInvariant()] = f.Name;

            ToolKeyChoice best = null;
            foreach (char ch in "YUIOPHJKLNM")
            {
                string k = ch.ToString();
                if (blocked.Contains(k) || menuSingle.Contains(k)) continue;
                ToolKeyChoice c = new ToolKeyChoice();
                c.Key = k;
                List<string> uuids;
                if (owners.TryGetValue(k, out uuids))
                {
                    foreach (string u in uuids)
                    {
                        c.OwnerUuids.Add(u);
                        string n;
                        if (!names.TryGetValue(u, out n) || string.IsNullOrEmpty(n)) n = u;
                        c.OwnerNames.Add(n);
                    }
                }
                if (c.IsFree) return c;
                if (best == null || c.OwnerUuids.Count < best.OwnerUuids.Count) best = c;
            }
            return best;
        }

        static Dictionary<string, string> ReadToolNodeNames(out string err)
        {
            err = "";
            Dictionary<string, string> names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                string toolsPath = Path.Combine(Path.GetDirectoryName(WorkSpaceDir), "Tool", "EditImageTool.todb");
                if (!File.Exists(toolsPath)) { err = L10n.T("ws.noToolDb"); return names; }
                IntPtr db;
                if (sqlite3_open_v2(Z(toolsPath), out db, 1, IntPtr.Zero) != 0) { err = L10n.T("ws.cantOpenToolDb"); return names; }
                try
                {
                    IntPtr st;
                    if (sqlite3_prepare_v2(db, Z("select upper(hex(NodeUuid)), NodeName from Node"), -1, out st, IntPtr.Zero) != 0)
                    {
                        err = Err(db);
                        return names;
                    }
                    try
                    {
                        while (sqlite3_step(st) == 100)
                        {
                            string uuid = Text(st, 0).ToUpperInvariant();
                            string n = Text(st, 1);
                            if (uuid.Length > 0 && n.Length > 0 && !names.ContainsKey(uuid)) names[uuid] = n;
                        }
                    }
                    finally { sqlite3_finalize(st); }
                }
                finally { sqlite3_close(db); }
            }
            catch (Exception ex) { err = ex.Message; }
            return names;
        }

        static bool BackupWorkspace(string workDir, string file)
        {
            try
            {
                string bdir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "歪的魔幻轮盘", "CspBackup");
                Directory.CreateDirectory(bdir);
                string ts = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
                string main = Path.Combine(workDir, file);
                if (File.Exists(main)) File.Copy(main, Path.Combine(bdir, file + "." + ts + ".bak"), true);
                string mod = Path.Combine(workDir, "Modified", file);
                if (File.Exists(mod)) File.Copy(mod, Path.Combine(bdir, "Modified_" + file + "." + ts + ".bak"), true);
                string active = ActiveShortcutPathFor(workDir);
                if (!string.IsNullOrEmpty(active) && File.Exists(active))
                    File.Copy(active, Path.Combine(bdir, "default.khc." + ts + ".bak"), true);
                return true;
            }
            catch { return false; }
        }

        static string ActiveShortcutPathFor(string workDir)
        {
            string dir = ResolveDir(workDir).TrimEnd('\\', '/');
            DirectoryInfo parent = Directory.GetParent(dir);
            if (parent == null) return null;
            return Path.Combine(parent.FullName, "Shortcut", "default.khc");
        }

        // Create one backup before a batch of automatic shortcut writes.
        public static bool BackupNow(string workDir, out string message)
        {
            message = "";
            string dir = ResolveDir(workDir);
            string file, name;
            if (!GetCurrent(dir, out file, out name)) { message = L10n.T("ws.noCurrentWs"); return false; }
            if (!BackupWorkspace(dir, file)) { message = L10n.T("ws.backupFailed"); return false; }
            message = L10n.F("ws.backupOk", name);
            return true;
        }

        static bool ApplySetOneFile(string path, string command, string type, string key, int mod, out string err)
        {
            return ApplySetOneFile(path, command, type, key, mod, out err, "workspaceshortcutmenu");
        }

        static bool ApplySetOneFile(string path, string command, string type, string key, int mod, out string err, string table)
        {
            err = "";
            List<Row> rows = ReadRows(path, out err, table);
            if (rows.Count == 0) return err == "";
            Row target = null;
            foreach (Row r in rows)
            {
                if (r.Command == command && (string.IsNullOrEmpty(type) || r.Type == type))
                {
                    if (target == null) target = r;
                    if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) { target = r; break; }
                }
            }
            string sql;
            if (target == null)
            {
                string ty = string.IsNullOrEmpty(type) ? "advancedcommand" : type;
                sql = "INSERT INTO " + table + " (menucommandtype, menucommand, shortcut, modifier) VALUES ('" + Esc(ty) + "','" + Esc(command) + "','" + Esc(key) + "'," + mod + ");";
            }
            else
            {
                sql = "UPDATE " + table + " SET shortcut='" + Esc(key) + "', modifier=" + mod + " WHERE menucommand='" + Esc(command) + "' AND menucommandtype='" + Esc(target.Type) + "' AND shortcut='" + Esc(target.Key) + "' AND modifier=" + target.Mod + ";";
            }
            return Exec(path, "BEGIN;\n" + sql + "\nCOMMIT;", out err);
        }

        static bool ApplyToolKeyOneFile(string path, string uuid, string key, bool requireRow, out string err)
        {
            err = "";
            List<ToolRow> rows = ReadToolRows(path, out err);
            if (rows.Count == 0 && err != "") return false;
            bool found = false;
            foreach (ToolRow r in rows)
            {
                if (string.Equals(r.Uuid, uuid, StringComparison.OrdinalIgnoreCase)) { found = true; break; }
            }
            if (!found)
            {
                if (requireRow) { err = L10n.T("ws.toolNotInWs"); return false; }
                return true;
            }
            string sql = "BEGIN;\nUPDATE workspaceshortcuttool SET shortcut='" + Esc(key) + "' WHERE hex(uuid)='" + Esc(uuid.ToUpperInvariant()) + "';\nCOMMIT;";
            return Exec(path, sql, out err);
        }

        public static bool SetToolShortcut(string uuid, string key, string workDir, out string message)
        {
            return SetToolShortcut(uuid, key, workDir, true, out message);
        }

        public static bool SetToolShortcut(string uuid, string key, string workDir, bool backup, out string message)
        {
            message = "";
            string dir = ResolveDir(workDir);
            string file, name;
            if (!GetCurrent(dir, out file, out name)) { message = L10n.T("ws.noCurrentWs"); return false; }
            if (string.IsNullOrEmpty(uuid)) { message = L10n.T("ws.toolIdEmpty"); return false; }
            if (string.IsNullOrEmpty(key)) { message = L10n.T("ws.toolKeyEmpty"); return false; }
            key = key.ToUpperInvariant();
            string main = Path.Combine(dir, file);
            if (!File.Exists(main)) { message = L10n.F("ws.noWorkspaceFile", main); return false; }
            string statePath = CurrentWorkspacePath(dir, file);
            if (backup) BackupWorkspace(dir, file);
            string e;
            if (!ApplyToolKeyOneFile(statePath, uuid, key, true, out e)) { message = L10n.F("ws.writeToolFailed", e); return false; }
            if (!string.Equals(statePath, main, StringComparison.OrdinalIgnoreCase))
            {
                // 主文件里没有的新工具不会在旧基线上有行；能找到就同步更新，找不到不影响已经生效的 Modified 状态。
                if (!ApplyToolKeyOneFile(main, uuid, key, false, out e)) { message = L10n.F("ws.writeToolMainFailed", e); return false; }
            }
            message = L10n.F("ws.writeToolOk", key);
            return true;
        }

        // 替换工具快捷键时，清掉旧工具占用的同一个单键（写 NULL）。
        static bool ApplyReplaceToolOneFile(string path, string newUuid, string key, List<string> ownerUuids, bool requireNewRow, out string err)
        {
            err = "";
            List<ToolRow> rows = ReadToolRows(path, out err);
            if (rows.Count == 0 && err != "") return false;
            bool foundNew = false;
            foreach (ToolRow r in rows)
                if (string.Equals(r.Uuid, newUuid, StringComparison.OrdinalIgnoreCase)) { foundNew = true; break; }
            if (!foundNew && requireNewRow) { err = L10n.T("ws.toolNotInWs"); return false; }
            StringBuilder sql = new StringBuilder("BEGIN;\n");
            sql.Append("UPDATE workspaceshortcuttool SET shortcut='").Append(Esc(key)).Append("' WHERE hex(uuid)='")
               .Append(Esc(newUuid.ToUpperInvariant())).Append("';\n");
            if (ownerUuids != null)
            {
                foreach (string owner in ownerUuids)
                {
                    if (string.Equals(owner, newUuid, StringComparison.OrdinalIgnoreCase)) continue;
                    sql.Append("UPDATE workspaceshortcuttool SET shortcut='NULL' WHERE hex(uuid)='")
                       .Append(Esc(owner.ToUpperInvariant())).Append("';\n");
                }
            }
            sql.Append("COMMIT;");
            return Exec(path, sql.ToString(), out err);
        }

        public static bool ReplaceToolShortcut(string uuid, string key, List<string> ownerUuids, string workDir, out string message)
        {
            message = "";
            string dir = ResolveDir(workDir);
            string file, name;
            if (!GetCurrent(dir, out file, out name)) { message = L10n.T("ws.noCurrentWs"); return false; }
            if (string.IsNullOrEmpty(uuid)) { message = L10n.T("ws.toolIdEmpty"); return false; }
            if (string.IsNullOrEmpty(key)) { message = L10n.T("ws.toolKeyEmpty"); return false; }
            key = key.ToUpperInvariant();
            string main = Path.Combine(dir, file);
            if (!File.Exists(main)) { message = L10n.F("ws.noWorkspaceFile", main); return false; }
            string statePath = CurrentWorkspacePath(dir, file);
            string e;
            if (!ApplyReplaceToolOneFile(statePath, uuid, key, ownerUuids, true, out e)) { message = L10n.F("ws.replaceToolFailed", e); return false; }
            if (!string.Equals(statePath, main, StringComparison.OrdinalIgnoreCase))
            {
                if (!ApplyReplaceToolOneFile(main, uuid, key, ownerUuids, false, out e)) { message = L10n.F("ws.replaceToolMainFailed", e); return false; }
            }
            message = L10n.F("ws.replaceToolOk", key);
            return true;
        }

        public static bool ClearToolShortcut(string uuid, string workDir, out string message)
        {
            message = "";
            string dir = ResolveDir(workDir);
            string file, name;
            if (!GetCurrent(dir, out file, out name)) { message = L10n.T("ws.noCurrentWs"); return false; }
            if (string.IsNullOrEmpty(uuid)) { message = L10n.T("ws.toolIdEmpty"); return false; }
            string main = Path.Combine(dir, file);
            if (!File.Exists(main)) { message = L10n.F("ws.noWorkspaceFile", main); return false; }
            string statePath = CurrentWorkspacePath(dir, file);
            string e;
            if (!ApplyToolKeyOneFile(statePath, uuid, "NULL", true, out e)) { message = L10n.F("ws.clearToolFailed", e); return false; }
            if (!string.Equals(statePath, main, StringComparison.OrdinalIgnoreCase))
            {
                if (!ApplyToolKeyOneFile(main, uuid, "NULL", false, out e)) { message = L10n.F("ws.clearToolMainFailed", e); return false; }
            }
            message = L10n.T("ws.clearToolOk");
            return true;
        }

        public static bool SetCommandShortcut(string command, string type, string combo, string workDir, out string message)
        {
            return SetCommandShortcut(command, type, combo, workDir, true, out message);
        }

        public static bool SetCommandShortcut(string command, string type, string combo, string workDir, bool backup, out string message)
        {
            message = "";
            string dir = ResolveDir(workDir);
            string file, name;
            if (!GetCurrent(dir, out file, out name))
            {
                message = L10n.T("ws.noCurrentWs");
                return false;
            }
            int mod; string key = KeyForCombo(combo, out mod);
            if (key == null) { message = L10n.F("ws.comboBadFormat", combo); return false; }
            string main = Path.Combine(dir, file);
            if (!File.Exists(main)) { message = L10n.F("ws.noWorkspaceFile", main); return false; }
            if (backup) BackupWorkspace(dir, file);
            string e;
            if (!ApplySetOneFile(main, command, type, key, mod, out e)) { message = L10n.F("ws.writeWsFailed", e, main); return false; }
            string modPath = Path.Combine(dir, "Modified", file);
            if (File.Exists(modPath))
            {
                if (!ApplySetOneFile(modPath, command, type, key, mod, out e)) { message = L10n.F("ws.writeModFailed", e); return false; }
            }
            // CSP 启动时还会读取 Shortcut\default.khc（当前快捷键设置）。
            // 只写工作区的话，要等用户在 CSP 里手动“重新读取工作区”才会同步到这个文件。
            // 同时写入它，重启 CSP 就能直接生效。
            string activePath = ActiveShortcutPathFor(dir);
            if (!string.IsNullOrEmpty(activePath) && File.Exists(activePath))
            {
                if (!ApplySetOneFile(activePath, command, type, key, mod, out e, "shortcutmenu"))
                {
                    message = L10n.F("ws.writeKhcFailed", e);
                    return false;
                }
            }
            message = L10n.F("ws.writeCmdOk", name, combo);
            return true;
        }
    }

    public class CspFunction
    {
        public string Kind;      // menu / tool / auto
        public string Name;
        public string Command;   // menu command id or auto action uuid
        public string Type;
        public string ToolUuid;
        public string Category;  // CSP 快捷键设置里的分类路径，多级用 / 分隔
        public string[] Aliases;
    }

    public static class CspFunctionCatalog
    {
        public const string Data = @"filenew|advancedcommand|新建|新建,新建文件,新建画布,新画布,新規,新规
fileopen|advancedcommand|打開|开启,打开,打开文件,打开画布,打開
fileclose|advancedcommand|關閉|关闭,关闭文件,关闭画布,關閉
filesave|advancedcommand|保存|保存,保存文件,保存画布,儲存
filesaveas|advancedcommand|另存新檔|另存为,另存新文件,另存新档,另存新檔
fileprint|advancedcommand|印刷|印刷,打印,打印文件
applicationpreference|advancedcommand|環境設定|偏好设置,环境设定,环境设置,環境設定,设定,设置,首选项
applicationshortcutsetting|advancedcommand|捷徑鍵設定|快捷方式设置,快捷键,快捷键設定,快捷键设定,快捷键设置,捷径键设定,捷徑鍵設定
applicationmodifykeysetting|advancedcommand|設定修飾鍵|修饰键,修饰键设置,設定修飾鍵,设定修饰键
applicationquit|advancedcommand|結束CLIPSTUDIOPAINT|关闭程序,結束,結束CLIPSTUDIOPAINT,结束,结束CLIPSTUDIOPAINT,结束程序,退出,退出程序
undo|basiccommand|撤銷|复原,復原,撤銷,撤销,还原
redo|basiccommand|重做|恢复,重做,重做一步,重复,重複
cut|basiccommand|剪下|剪下,剪切,裁切
copy|basiccommand|複製|复制,拷贝,複製
paste|basiccommand|貼上|粘贴,貼上,贴上,贴入
editpasteatshownposition|advancedcommand|貼上至顯示位置|原位粘贴,粘贴到显示位置,粘贴至显示位置,貼上至顯示位置,贴上至显示位置
clear|basiccommand|刪除|删除,刪除,清除,清除选区内容
editclearoutofselectarea|advancedcommand|刪除選擇範圍外|删除选区外,删除选择范围外,刪除選擇範圍外,清除选区外
editpaint|advancedcommand|填充|填充,填充前景色,填满
filterhsv|advancedcommand|色相・彩度・明度|色相/彩度/明度,色相/饱和度/明度,色相・彩度・明度,色相饱和度明度,色調補償,色調補償/色相・彩度・明度,色调补偿,色调补偿/色相・彩度・明度
filterinvert|advancedcommand|色調反轉|反相,色調反轉,色调反转,负片
transformstretch|advancedcommand|放大・縮小・旋轉|变形,变形/放大・缩小・旋转,变换,放大・縮小・旋轉,放大・缩小・旋转,放大缩小旋转,缩放旋转,自由变换,變形,變形/放大・縮小・旋轉
transformfree|advancedcommand|自由變形|自由变形,自由變形
layernew|advancedcommand|新點陣圖層|新图层,新建图层,新建点阵图层,新点阵图层,新點陣圖層
layerfoldernewandinsert|advancedcommand|建立資料夾並插入圖層|建立資料夾並插入圖層,建立资料夹并插入图层,新建文件夹并插入图层
layercancelfolder|advancedcommand|解除圖層資料夾|取消图层文件夹,解除图层资料夹,解除圖層資料夾,解除文件夹
layerchangebelowclip|advancedcommand|用下一圖層剪裁|剪贴到下一图层,用下一图层剪裁,用下一圖層剪裁,設定圖層,設定圖層/用下一圖層剪裁,设定图层,设定图层/用下一图层剪裁,设置图层
layermergelowerlayer|advancedcommand|與下一圖層組合|与下一图层组合,与下层合并,向下合并,與下一圖層組合
layermergeselectedlayer|advancedcommand|組合選擇的圖層|合并所选图层,合并选择的图层,組合選擇的圖層,组合选择的图层
layermergevisiblelayer|advancedcommand|組合顯示圖層|合并可见图层,合并显示图层,組合顯示圖層,组合显示图层
layerselectupperlayer|advancedcommand|上一圖層|上一图层,上一圖層,設為編輯對象/上一圖層,设为编辑对象/上一图层,选择上一图层
layerselectlowerlayer|advancedcommand|下一圖層|下一图层,下一圖層,选择下一图层
selectall|basiccommand|全部選擇|全选,全部选择,全部選擇,选择全部
selectdeselect|advancedcommand|解除選擇|取消选区,取消选择,解除选择,解除選擇
selectreselect|advancedcommand|再選擇|再选择,再選擇,重新选择,重选
selectinvert|advancedcommand|反轉選擇範圍|反向选择,反轉選擇範圍,反转选区,反转选择范围,反选
viewrotateleft|advancedcommand|左旋轉|向左旋转,左旋轉,左旋转,旋轉・反轉/左旋轉,旋转・反转/左旋转,旋转画布向左
viewrotateright|advancedcommand|右旋轉|右旋轉,右旋转,向右旋转,旋转画布向右
viewzoomout|advancedcommand|縮小|縮小,缩小,缩小显示,缩小画面,视图缩小
viewpixelsize|advancedcommand|100%|100%,像素大小,原始大小,实际大小
viewwholesize|advancedcommand|整體顯示|整体显示,整页显示,整體顯示,适合屏幕,适合窗口
viewreset|advancedcommand|重置顯示位置|重置显示,重置显示位置,重置视图,重置顯示位置
viewrulerbar|advancedcommand|尺標|尺标,尺標,尺规,显示标尺,标尺
viewsnapruler|advancedcommand|對齊到尺規|对齐到尺规,对齐到标尺,對齊到尺規
viewsnapspecialruler|advancedcommand|對齊到特殊尺規|对齐到特殊尺规,對齊到特殊尺規
viewsnapgrid|advancedcommand|對齊到柵格|对齐到栅格,对齐到网格,對齊到柵格
viewtogglespecialrulersnap|advancedcommand|切換要對齊的特殊尺規|切换特殊尺规对齐,切换要对齐的特殊尺规,切換要對齊的特殊尺規
helponlinehowto|advancedcommand|使用方法講座|使用指南,使用方法講座,使用方法讲座,帮助,教程
viewzoomin|advancedcommand|放大|放大,放大显示,放大画面,视图放大
animationplaystop|advancedcommand|播放/停止|停止,动画播放停止,播放,播放/停止,播放停止,播放或停止
animationenableonionskin|advancedcommand|开关洋葱皮|开关洋葱皮,开关洋蔥皮,显示洋葱皮,洋葱皮开关,洋葱皮显示,開關洋蔥皮,隐藏洋葱皮
animationonionskinsettings|advancedcommand|洋葱皮设置|洋葱皮喜好设置,洋葱皮设定,洋葱皮设置,洋蔥皮設定,洋蔥皮设定
applicationscreeneyecolorpicker|advancedcommand|屏幕取色|从屏幕取色,从画面取色,屏幕取色,屏幕取色器,屏幕吸色,屏幕颜色拾取,画面取色,画面吸色
viewreversehorz|advancedcommand|左右反转|左右反轉,左右反转,左右镜像,检视左右反转,水平翻轉,水平翻转,水平翻转显示,水平镜像,镜像翻转
viewreversevert|advancedcommand|上下反转|上下反轉,上下反转,上下镜像,垂直翻轉,垂直翻转,垂直镜像
pagenext|advancedcommand|下一画布|下一张,下一张画布,下一画布,下一畫布
pageprevious|advancedcommand|上一画布|上一张,上一张画布,上一画布,上一畫布
===TOOLS===
5285BB0E0B114DB0A03C11728CA55DEF|吸管|取色,取色工具,吸管,吸管工具,吸色,吸色工具,颜色吸管,颜色拾取
6617F3029B124F159A3E6E28E3A14D45|選擇範圍|范围选择,选区选择,选择范围,選擇範圍
D9DD066E90D94E51A09871C666666098|自動選擇|自动选择,自動選擇,魔棒,魔法棒
6A6B33E53D5B49269B660555ACD5E2C7|操作（物件）|对象操作,操作(物件),操作物件,操作（物件）,物件操作
189FE21482584E399C12620EA1317B1C|操作（選擇圖層）|操作(选择图层),操作选择图层,操作（选择图层）,操作（選擇圖層）,选择图层操作
B1AA6E0E768E48F5B0C5FB2E9EE0FC3E|移動（手掌）|平移工具,手形工具,手掌工具,抓手,抓手工具,移动(手掌),移动（手掌）,移動（手掌）
E4B66D39D92E4161A76026500C4A847E|移動（旋轉）|旋转移动,移动（旋转）,移動（旋轉）
798F5A1149F1487AB88F0508F8937798|線修正|線修正,线修正,线修饰,线条修正
C0806278160A4D2DBA495F28CE3D3243|橡皮擦|擦除工具,橡皮,橡皮擦
D4AF2A8DB2534FBF9A11EF388919E28C|沾水筆|筆,沾水筆,沾水笔,鋼筆,钢笔,pen,ペン
F3FC6F07CCF04F9AA9A3F50C895A7727|草稿|草稿,素描,sketch,pencil,スケッチ
1EA9B367321D4644BB8C9137F367F537|毛筆|毛筆,毛笔,画笔,筆刷,笔刷,brush,ブラシ
742D1BFD590B4907B9CF581BD2AE949D|噴槍|噴槍,喷枪,airbrush,エアブラシ
4BEC420BDA6047559E215105102A65E5|裝飾|裝飾,装饰,修饰,decoration,デコレーション
E004376567414DC4AF06AF978ADE8272|色彩混合|色彩混合,混色,blend,色混ぜ
3F96398CB6A845FC9DBDABF12B31B9E5|歪斜|歪斜,液化,液化工具,扭曲,liquify,ゆがみ
43A9A440C69E451883DAB9A391AF4C67|填充工具|填充工具,填充（工具）,填色工具,油漆桶,fill tool,fill,塗りつぶし
A2320B43DFFC47C3A406C873F8983FB7|漸層|漸層,渐变,gradient,グラデーション
1072BFE5AFD9472794B24E40055E3233|移動圖層|移動圖層,移动图层,操作（移動圖層）,move layer,レイヤー移動
B45A4EB443F74D9A8BD330418749AEDB|透光桌|透光桌,透光台,操作（透光桌）,light table,ライトテーブル
C4A2410140034E61A4E553593A510280|編輯時間軸|編輯時間軸,编辑时间轴,操作（編輯時間軸）,時間軸,edit timeline,タイムライン編集
1FB6468C8E49460495D90456A87F06AA|圖形|圖形,图形,figure,図形
1AA81FB72AF34A7DA48C633D3F674347|文字|文字,文本,text,テキスト
65E2B935D455486EA028CFB7063E97BB|尺規|尺規,尺子,尺規工具,ruler,定規
CABE8DA6AD1C4B36BC22E6987C531548|縮放|縮放,缩放,移動（放大）,放大縮小,zoom,ズーム
83720AF19F47431DA7060142B6A30CCF|漫畫格邊框|漫畫格邊框,漫画格边框,分格邊框,分格边框,漫畫格,漫画格,frame border,コマ枠
EC4FD422C6624AD5BDF56A09A5F0C031|對白框|對白框,对白框,漫畫對白框,漫画对白框,气球,氣球,气泡,氣泡,balloon,吹き出し";

        public static string Norm(string s)
        {
            if (s == null) return "";
            StringBuilder b = new StringBuilder();
            foreach (char ch in s)
            {
                if (char.IsWhiteSpace(ch)) continue;
                if (ch == '・' || ch == '·' || ch == '/' || ch == '／' || ch == '【' || ch == '】') continue;
                char c = ch;
                if (c == '（') c = '(';
                else if (c == '）') c = ')';
                b.Append(char.ToLowerInvariant(c));
            }
            return b.ToString();
        }

        public static List<CspFunction> Build(out string err)
        {
            err = "";
            List<CspFunction> list = new List<CspFunction>();
            try
            {
                // 完整的 CSP 快捷键菜单命令目录。每行：
                // 命令ID|basiccommand或advancedcommand|分类路径|中文名|别名
                HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string raw in CspMenuCatalog.Data.Replace("\r", "").Split('\n'))
                {
                    string line = raw.Trim();
                    if (line.Length == 0) continue;
                    string[] p = line.Split('|');
                    if (p.Length < 5) continue;
                    CspFunction f = new CspFunction();
                    f.Kind = "menu";
                    f.Command = p[0].Trim();
                    f.Type = p[1].Trim();
                    f.Category = p[2].Trim();
                    f.Name = p[3].Trim();
                    f.Aliases = p[4].Split(',');
                    if (f.Command.Length == 0 || f.Name.Length == 0 || !seen.Add(f.Command)) continue;
                    list.Add(f);
                }

                // 内置表保证常用工具始终在；再合并 CSP 工具面板当前的一级工具组。
                // 这样在 CSP 里新增工具组后，点刷新就能读到。
                bool tool = false;
                HashSet<string> seenTools = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string raw in Data.Replace("\r", "").Split('\n'))
                {
                    string line = raw.Trim();
                    if (line.Length == 0) continue;
                    if (line == "===TOOLS===") { tool = true; continue; }
                    if (!tool) continue;
                    string[] p = line.Split('|');
                    if (p.Length < 3) continue;
                    CspFunction f = new CspFunction();
                    f.Kind = "tool";
                    f.ToolUuid = p[0];
                    f.Name = p[1];
                    f.Category = "工具";
                    f.Aliases = p[2].Split(',');
                    if (!seenTools.Add(f.ToolUuid)) continue;
                    list.Add(f);
                }
                string toolErr;
                foreach (CspFunction tf in CspWorkspace.GetPaletteTools(out toolErr))
                {
                    if (seenTools.Add(tf.ToolUuid)) list.Add(tf);
                }
                if (!string.IsNullOrEmpty(toolErr)) err = toolErr;
            }
            catch (Exception ex) { err = ex.Message; }
            return list;
        }
    }

    public class SettingsForm : Form
    {
        TrayApp app;
        Config cfg;
        string jsonPath, iniPath;

        List<ConfigPreset> workingPresets = new List<ConfigPreset>();
        int activePresetIndex = 0;
        List<Profile> working = new List<Profile>();
        int current = 0;
        Label presetLabel, pkgHintLabel;
        ComboBox presetCombo;
        Button presetNewBtn, presetRenBtn, presetDelBtn, exportPkgBtn, importPkgBtn;
        bool loading = false;

        ListBox profileList;
        TextBox nameBox, hotkeyBox;
        TextBox[] labelBoxes = new TextBox[8];
        TextBox[] comboBoxes = new TextBox[8];
        Button[] recButtons = new Button[8];
        Button[] clearButtons = new Button[8];
        Panel[] rowPanels = new Panel[8];
        ComboBox appCombo, modeCombo, themeCombo, fontCombo, langCombo;
        ListBox appList;
        SkinTrackBar radiusBar, opacityBar;
        Label radiusVal, opacityVal;
        CheckBox startupChk;
        PictureBox skinHeader;
        TextBox recordingTarget;
        Button recordingButton;
        int dragProfileIndex = -1;
        bool showingFirstRun;
        bool langUserSelected;
        Control buttonParent;

        TabPage pageDisc, pageGlobal, pageCspTools;
        Label leftLabel, hintLabel, nameLabel, hkLabel;
        Button newBtn, dupBtn, delBtn, recHkBtn;
        Label appLabel, modeLabel, themeLabel, skinHint, fontLabel, fontHint, rLabel, oLabel, langLabel, langHint;
        Button addAppBtn, delAppBtn, cspBtn, aaBtn, acBtn;
        Label cspNote, aaNote, acNote;
        Label cspToolsTitle, bindingNote, conflictNote, backupNote, cspToolsFooter;
        Button bindingBtn, conflictBtn, backupBtn;
        Button saveBtn, previewBtn, quitBtn, closeBtn, tutorialBtn;
        Label hoverHint;
        Label githubLabel;
        LinkLabel wheelUpdateLink, githubHomeLink, feedbackMailLink;
        const string WheelGithubUrl = "https://github.com/wsmswjy/waijiang-magic-wheel";
        const string AuthorGithubUrl = "https://github.com/wsmswjy";
        const string FeedbackEmail = "wsmswjy@qq.com";

        static void OpenExternalUrl(string url)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(url);
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }

        public SettingsForm(TrayApp owner, Config c, string json, string ini)
        {
            app = owner;
            cfg = c;
            jsonPath = json;
            iniPath = ini;
            buttonParent = this;

            Text = L10n.T("app.name");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(900, 790);
            KeyPreview = true;

            skinHeader = new PictureBox();
            skinHeader.SetBounds(0, 0, 900, 160);
            skinHeader.SizeMode = PictureBoxSizeMode.StretchImage;
            skinHeader.TabStop = false;
            Controls.Add(skinHeader);

            SkinTabControl tabs = new SkinTabControl();
            tabs.SetBounds(20, 168, 860, 560);
            Controls.Add(tabs);

            pageDisc = new TabPage(L10n.T("tab.wheel"));
            pageDisc.BackColor = Color.White;
            tabs.TabPages.Add(pageDisc);

            pageGlobal = new TabPage(L10n.T("tab.global"));
            pageGlobal.BackColor = Color.White;
            tabs.TabPages.Add(pageGlobal);

            pageCspTools = new TabPage(L10n.T("tab.cspTools"));
            pageCspTools.BackColor = Color.White;
            tabs.TabPages.Add(pageCspTools);

            buttonParent = pageDisc;
            presetLabel = new Label();
            presetLabel.Text = L10n.T("preset.label");
            presetLabel.SetBounds(10, 6, 240, 18);
            pageDisc.Controls.Add(presetLabel);

            presetCombo = SkinFields.MakeComboBox(pageDisc, 10, 26, 240, 26);
            presetCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            presetCombo.SelectedIndexChanged += OnPresetSelected;

            presetNewBtn = MakeButton(L10n.T("preset.btnNew"), 10, 56, 74, 24);
            presetNewBtn.Click += delegate { AddPreset(); };
            presetRenBtn = MakeButton(L10n.T("preset.btnRename"), 90, 56, 78, 24);
            presetRenBtn.Click += delegate { RenamePreset(); };
            presetDelBtn = MakeButton(L10n.T("preset.btnDelete"), 174, 56, 76, 24);
            presetDelBtn.Click += delegate { DeletePreset(); };

            leftLabel = new Label();
            leftLabel.Text = L10n.T("wheel.listTitle");
            leftLabel.SetBounds(10, 88, 240, 18);
            pageDisc.Controls.Add(leftLabel);

            profileList = SkinFields.MakeListBox(pageDisc, 10, 108, 240, 294);
            profileList.AllowDrop = true;
            profileList.SelectedIndexChanged += OnProfileSelected;
            profileList.MouseDown += OnProfileListMouseDown;
            profileList.MouseMove += OnProfileListMouseMove;
            profileList.MouseUp += OnProfileListMouseUp;
            profileList.DragEnter += OnProfileListDragEnter;
            profileList.DragDrop += OnProfileListDragDrop;

            buttonParent = pageDisc;
            newBtn = MakeButton(L10n.T("wheel.btnNew"), 10, 410, 74, 28);
            newBtn.Click += delegate { AddProfile(); };
            dupBtn = MakeButton(L10n.T("wheel.btnDup"), 90, 410, 78, 28);
            dupBtn.Click += delegate { DuplicateProfile(); };
            delBtn = MakeButton(L10n.T("wheel.btnDel"), 174, 410, 76, 28);
            delBtn.Click += delegate { DeleteProfile(); };

            hintLabel = new Label();
            hintLabel.Text = L10n.T("wheel.hint");
            hintLabel.ForeColor = Color.DimGray;
            hintLabel.SetBounds(10, 446, 260, 68);
            pageDisc.Controls.Add(hintLabel);

            nameLabel = new Label();
            nameLabel.Text = L10n.T("wheel.name");
            nameLabel.SetBounds(274, 8, 66, 20);
            pageDisc.Controls.Add(nameLabel);

            nameBox = SkinFields.MakeTextBox(pageDisc, 344, 6, 240, 26);

            hkLabel = new Label();
            hkLabel.Text = L10n.T("wheel.hotkey");
            hkLabel.SetBounds(274, 44, 66, 20);
            pageDisc.Controls.Add(hkLabel);

            hotkeyBox = SkinFields.MakeTextBox(pageDisc, 344, 42, 240, 26);
            hotkeyBox.ReadOnly = true;

            recHkBtn = MakeButton(L10n.T("wheel.btnRecHotkey"), 592, 40, 140, 28);
            recHkBtn.Click += delegate { StartRecording(hotkeyBox, recHkBtn); };

            for (int i = 0; i < 8; i++)
            {
                int y = 80 + i * 38;
                int idx = i;

                Panel row = new SkinCardPanel();
                row.SetBounds(274, y, 520, 34);
                row.AllowDrop = true;
                row.Tag = i;
                pageDisc.Controls.Add(row);
                rowPanels[i] = row;

                Label handle = new Label();
                handle.Text = "≡";
                handle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
                handle.ForeColor = Color.DimGray;
                handle.SetBounds(2, 6, 20, 20);
                handle.Cursor = Cursors.SizeAll;
                handle.MouseDown += delegate { StartRowDrag(idx); };
                row.Controls.Add(handle);

                Label num = new Label();
                num.Text = (i + 1).ToString();
                num.SetBounds(26, 8, 20, 18);
                row.Controls.Add(num);

                TextBox lb = SkinFields.MakeTextBox(row, 48, 3, 130, 26);
                labelBoxes[i] = lb;
                lb.Click += delegate { OpenEmptySectorPicker(idx); };

                TextBox cb = SkinFields.MakeTextBox(row, 184, 3, 162, 26);
                cb.ReadOnly = true;
                comboBoxes[i] = cb;

                Button rb = MakeButton(L10n.T("wheel.btnRec"), 352, 2, 92, 26);
                rb.Click += delegate { StartRecording(comboBoxes[idx], recButtons[idx]); };
                row.Controls.Add(rb);
                recButtons[i] = rb;

                Button clr = MakeButton(L10n.T("wheel.btnClear"), 448, 2, 66, 26);
                clr.Click += delegate { comboBoxes[idx].Text = ""; };
                row.Controls.Add(clr);
                clearButtons[i] = clr;

                WireDrag(row, i);
                WireDrag(handle, i);
                WireDrag(num, i);
                WireDrag(lb, i);
                WireDrag(cb, i);
                WireDrag(rb, i);
                WireDrag(clr, i);
                TutorialService.Attach(row, "reorder");
                TutorialService.Attach(handle, "reorder");
                TutorialService.Attach(num, "reorder");
                TutorialService.Attach(lb, "sectorLabel");
                TutorialService.Attach(cb, "sectorCombo");
                TutorialService.Attach(rb, "sectorCombo");
                TutorialService.Attach(clr, "sectorCombo");
            }

            exportPkgBtn = MakeButton(L10n.T("pkg.btnExport"), 274, 410, 176, 28);
            exportPkgBtn.Click += delegate { ExportConfigPackage(); };
            importPkgBtn = MakeButton(L10n.T("pkg.btnImport"), 458, 410, 176, 28);
            importPkgBtn.Click += delegate { ImportConfigPackage(); };
            pkgHintLabel = new Label();
            pkgHintLabel.Text = L10n.T("pkg.hint");
            pkgHintLabel.ForeColor = Color.DimGray;
            pkgHintLabel.SetBounds(274, 446, 540, 68);
            pageDisc.Controls.Add(pkgHintLabel);

            buttonParent = pageGlobal;

            appLabel = new Label();
            appLabel.Text = L10n.T("global.whitelistTitle");
            appLabel.SetBounds(10, 10, 340, 20);
            pageGlobal.Controls.Add(appLabel);

            appCombo = SkinFields.MakeComboBox(pageGlobal, 10, 32, 204, 26);
            appCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            addAppBtn = MakeButton(L10n.T("global.btnAdd"), 220, 30, 68, 26);
            addAppBtn.Click += delegate
            {
                if (appCombo.SelectedItem == null) return;
                string name = appCombo.SelectedItem.ToString();
                if (name.Length == 0) return;
                foreach (object o in appList.Items)
                {
                    if (string.Equals(o.ToString(), name, StringComparison.OrdinalIgnoreCase)) return;
                }
                appList.Items.Add(name);
            };
            delAppBtn = MakeButton(L10n.T("global.btnDel"), 292, 30, 68, 26);
            delAppBtn.Click += delegate { if (appList.SelectedIndex >= 0) appList.Items.RemoveAt(appList.SelectedIndex); };

            appList = SkinFields.MakeListBox(pageGlobal, 10, 64, 340, 150);

            modeLabel = new Label();
            modeLabel.Text = L10n.T("global.mode");
            modeLabel.SetBounds(368, 10, 74, 20);
            pageGlobal.Controls.Add(modeLabel);
            modeCombo = SkinFields.MakeComboBox(pageGlobal, 446, 8, 260, 26);
            modeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            modeCombo.Items.Add(L10n.T("global.modeHold"));
            modeCombo.Items.Add(L10n.T("global.modeToggle"));

            themeLabel = new Label();
            themeLabel.Text = L10n.T("global.skin");
            themeLabel.SetBounds(368, 46, 74, 20);
            pageGlobal.Controls.Add(themeLabel);
            themeCombo = SkinFields.MakeComboBox(pageGlobal, 446, 44, 175, 26);
            themeCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (SkinPalette sp in SkinManager.All) themeCombo.Items.Add(sp.Name);
            skinHint = new Label();
            skinHint.Text = L10n.T("global.applyAfterSave");
            skinHint.ForeColor = Color.DimGray;
            skinHint.SetBounds(628, 48, 180, 20);
            pageGlobal.Controls.Add(skinHint);

            fontLabel = new Label();
            fontLabel.Text = L10n.T("global.font");
            fontLabel.SetBounds(368, 82, 74, 20);
            pageGlobal.Controls.Add(fontLabel);
            fontCombo = SkinFields.MakeComboBox(pageGlobal, 446, 80, 175, 26);
            fontCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string fontName in SkinFonts.GetFontChoiceNames()) fontCombo.Items.Add(fontName);
            fontHint = new Label();
            fontHint.Text = L10n.T("global.applyAfterSave");
            fontHint.ForeColor = Color.DimGray;
            fontHint.SetBounds(628, 84, 180, 20);
            pageGlobal.Controls.Add(fontHint);

            rLabel = new Label();
            rLabel.Text = L10n.T("global.radius");
            rLabel.SetBounds(368, 118, 74, 20);
            pageGlobal.Controls.Add(rLabel);
            radiusBar = new SkinTrackBar();
            radiusBar.Minimum = 100;
            radiusBar.Maximum = 300;
            radiusBar.TickFrequency = 20;
            radiusBar.SetBounds(446, 110, 220, 34);
            radiusBar.Scroll += delegate { radiusVal.Text = radiusBar.Value.ToString(); };
            pageGlobal.Controls.Add(radiusBar);
            radiusVal = new Label();
            radiusVal.SetBounds(672, 118, 50, 20);
            pageGlobal.Controls.Add(radiusVal);

            oLabel = new Label();
            oLabel.Text = L10n.T("global.opacity");
            oLabel.SetBounds(368, 154, 74, 20);
            pageGlobal.Controls.Add(oLabel);
            opacityBar = new SkinTrackBar();
            opacityBar.Minimum = 40;
            opacityBar.Maximum = 100;
            opacityBar.TickFrequency = 10;
            opacityBar.SetBounds(446, 146, 220, 34);
            opacityBar.Scroll += delegate { opacityVal.Text = opacityBar.Value + "%"; };
            pageGlobal.Controls.Add(opacityBar);
            opacityVal = new Label();
            opacityVal.SetBounds(672, 154, 60, 20);
            pageGlobal.Controls.Add(opacityVal);

            langLabel = new Label();
            langLabel.Text = L10n.T("global.language");
            langLabel.SetBounds(368, 192, 74, 20);
            pageGlobal.Controls.Add(langLabel);
            langCombo = SkinFields.MakeComboBox(pageGlobal, 446, 188, 175, 26);
            langCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int li = 0; li < L10n.SupportedLanguages.Length; li++)
                langCombo.Items.Add(L10n.SupportedLanguages[li]);
            langCombo.SelectedIndexChanged += delegate
            {
                if (loading || langCombo.SelectedIndex < 0) return;
                langUserSelected = true;
                L10n.SetLanguage(L10n.CodeAtIndex(langCombo.SelectedIndex));
            };
            langHint = new Label();
            langHint.Text = L10n.T("global.langApplyHint");
            langHint.ForeColor = Color.DimGray;
            langHint.SetBounds(628, 192, 200, 20);
            pageGlobal.Controls.Add(langHint);

            startupChk = new SkinCheckBox();
            startupChk.Text = L10n.T("global.startup");
            startupChk.SetBounds(10, 236, 420, 24);
            pageGlobal.Controls.Add(startupChk);

            cspBtn = MakeButton(L10n.T("global.btnSyncCsp"), 10, 276, 260, 30);
            cspBtn.Tag = "primary";
            cspBtn.Click += delegate { SaveAndSyncCsp(); };
            cspNote = new Label();
            cspNote.Text = L10n.T("global.syncCspNote");
            cspNote.ForeColor = Color.DimGray;
            cspNote.SetBounds(10, 310, 560, 44);
            pageGlobal.Controls.Add(cspNote);

            aaBtn = MakeButton(L10n.T("global.btnCspLib"), 10, 366, 250, 30);
            aaBtn.Tag = "primary";
            aaBtn.Click += delegate
            {
                int keepProfile = current;
                using (CspFunctionLibraryDialog d = new CspFunctionLibraryDialog(this)) { d.ShowDialog(this); }
                RestoreProfileAfterDialog(keepProfile);
            };
            aaNote = new Label();
            aaNote.Text = L10n.T("global.cspLibNote");
            aaNote.ForeColor = Color.DimGray;
            aaNote.SetBounds(10, 402, 340, 82);
            pageGlobal.Controls.Add(aaNote);

            acBtn = MakeButton(L10n.T("global.btnAutoComplete"), 368, 366, 260, 30);
            acBtn.Click += delegate { AutoCompleteSectorShortcuts(); };
            acNote = new Label();
            acNote.Text = L10n.T("global.autoCompleteNote");
            acNote.ForeColor = Color.DimGray;
            acNote.SetBounds(368, 402, 440, 82);
            pageGlobal.Controls.Add(acNote);

            FlowLayoutPanel githubBar = new FlowLayoutPanel();
            githubBar.FlowDirection = FlowDirection.LeftToRight;
            githubBar.WrapContents = true;
            githubBar.BackColor = Color.Transparent;
            githubBar.SetBounds(10, 486, 820, 47);
            githubLabel = new Label();
            githubLabel.AutoSize = true;
            githubLabel.ForeColor = Color.DimGray;
            githubLabel.Margin = new Padding(0, 3, 6, 0);
            githubLabel.Text = L10n.T("global.githubHint");
            wheelUpdateLink = new LinkLabel();
            wheelUpdateLink.AutoSize = true;
            wheelUpdateLink.Margin = new Padding(0, 3, 14, 0);
            wheelUpdateLink.Text = L10n.T("global.linkWheelUpdates");
            wheelUpdateLink.LinkClicked += delegate { OpenExternalUrl(WheelGithubUrl); };
            githubHomeLink = new LinkLabel();
            githubHomeLink.AutoSize = true;
            githubHomeLink.Margin = new Padding(0, 3, 0, 0);
            githubHomeLink.Text = L10n.T("global.linkAuthorGithub");
            githubHomeLink.LinkClicked += delegate { OpenExternalUrl(AuthorGithubUrl); };
            feedbackMailLink = new LinkLabel();
            feedbackMailLink.AutoSize = true;
            feedbackMailLink.Margin = new Padding(14, 3, 0, 0);
            feedbackMailLink.Text = L10n.T("global.linkFeedbackEmail");
            feedbackMailLink.LinkClicked += delegate { OpenExternalUrl("mailto:" + FeedbackEmail); };
            githubBar.Controls.Add(githubLabel);
            githubBar.Controls.Add(wheelUpdateLink);
            githubBar.Controls.Add(githubHomeLink);
            githubBar.Controls.Add(feedbackMailLink);
            pageGlobal.Controls.Add(githubBar);

            buttonParent = pageCspTools;
            cspToolsTitle = new Label();
            cspToolsTitle.Text = L10n.T("csptools.title");
            cspToolsTitle.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            cspToolsTitle.SetBounds(10, 14, 400, 24);
            pageCspTools.Controls.Add(cspToolsTitle);

            bindingBtn = MakeButton(L10n.T("csptools.btnBinding"), 10, 50, 250, 30);
            bindingBtn.Click += delegate
            {
                using (CspBindingManagerDialog d = new CspBindingManagerDialog(this)) { d.ShowDialog(this); }
            };
            bindingNote = new Label();
            bindingNote.Text = L10n.T("csptools.bindingNote");
            bindingNote.ForeColor = Color.DimGray;
            bindingNote.SetBounds(10, 84, 760, 24);
            pageCspTools.Controls.Add(bindingNote);

            conflictBtn = MakeButton(L10n.T("csptools.btnConflict"), 10, 114, 250, 30);
            conflictBtn.Click += delegate { CheckShortcutConflicts(); };
            conflictNote = new Label();
            conflictNote.Text = L10n.T("csptools.conflictNote");
            conflictNote.ForeColor = Color.DimGray;
            conflictNote.SetBounds(10, 148, 760, 24);
            pageCspTools.Controls.Add(conflictNote);

            backupBtn = MakeButton(L10n.T("csptools.btnBackup"), 10, 178, 250, 30);
            backupBtn.Click += delegate
            {
                using (CspBackupDialog d = new CspBackupDialog(this)) { d.ShowDialog(this); }
            };
            backupNote = new Label();
            backupNote.Text = L10n.T("csptools.backupNote");
            backupNote.ForeColor = Color.DimGray;
            backupNote.SetBounds(10, 212, 760, 48);
            pageCspTools.Controls.Add(backupNote);

            cspToolsFooter = new Label();
            cspToolsFooter.Text = L10n.T("csptools.footer");
            cspToolsFooter.ForeColor = Color.DimGray;
            cspToolsFooter.SetBounds(10, 274, 780, 44);
            pageCspTools.Controls.Add(cspToolsFooter);

            buttonParent = this;
            tutorialBtn = MakeButton(L10n.T("bottom.btnTutorial"), 306, 742, 132, 30);
            tutorialBtn.Click += delegate { TutorialService.ShowIndex(this, null); };
            saveBtn = MakeButton(L10n.T("bottom.btnSave"), 444, 742, 132, 30);
            saveBtn.Tag = "primary";
            saveBtn.Click += delegate { SaveAndApply(); };
            previewBtn = MakeButton(L10n.T("bottom.btnPreview"), 582, 742, 102, 30);
            previewBtn.Click += delegate { PreviewCurrent(); };
            quitBtn = MakeButton(L10n.T("bottom.btnQuit"), 690, 742, 92, 30);
            quitBtn.Click += delegate { app.ExitApp(); };
            closeBtn = MakeButton(L10n.T("bottom.btnClose"), 788, 742, 92, 30);
            closeBtn.Click += delegate { L10n.ApplyConfigured(cfg.Language, true); Hide(); };
            hoverHint = new Label();
            hoverHint.Text = L10n.T("bottom.hoverHint");
            hoverHint.ForeColor = Color.DimGray;
            hoverHint.SetBounds(12, 748, 290, 20);
            Controls.Add(hoverHint);

            TutorialService.Attach(profileList, "profiles");
            TutorialService.Attach(newBtn, "profiles");
            TutorialService.Attach(dupBtn, "profiles");
            TutorialService.Attach(delBtn, "profiles");
            TutorialService.Attach(leftLabel, "profiles");
            TutorialService.Attach(nameBox, "profiles");
            TutorialService.Attach(hotkeyBox, "hotkey");
            TutorialService.Attach(recHkBtn, "hotkey");
            TutorialService.Attach(hintLabel, "wheel");
            TutorialService.Attach(nameLabel, "profiles");
            TutorialService.Attach(hkLabel, "hotkey");
            TutorialService.Attach(appLabel, "whitelist");
            TutorialService.Attach(appCombo, "whitelist");
            TutorialService.Attach(addAppBtn, "whitelist");
            TutorialService.Attach(delAppBtn, "whitelist");
            TutorialService.Attach(appList, "whitelist");
            TutorialService.Attach(modeLabel, "mode");
            TutorialService.Attach(modeCombo, "mode");
            TutorialService.Attach(themeLabel, "skin");
            TutorialService.Attach(themeCombo, "skin");
            TutorialService.Attach(skinHint, "skin");
            TutorialService.Attach(fontLabel, "font");
            TutorialService.Attach(fontCombo, "font");
            TutorialService.Attach(fontHint, "font");
            TutorialService.Attach(rLabel, "sliders");
            TutorialService.Attach(radiusBar, "sliders");
            TutorialService.Attach(oLabel, "sliders");
            TutorialService.Attach(opacityBar, "sliders");
            TutorialService.Attach(langLabel, "language");
            TutorialService.Attach(langCombo, "language");
            TutorialService.Attach(langHint, "language");
            TutorialService.Attach(startupChk, "startup");
            TutorialService.Attach(cspBtn, "cspSync");
            TutorialService.Attach(cspNote, "cspSync");
            TutorialService.Attach(aaBtn, "cspLibrary");
            TutorialService.Attach(aaNote, "cspLibrary");
            TutorialService.Attach(acBtn, "autoComplete");
            TutorialService.Attach(acNote, "autoComplete");
            TutorialService.Attach(bindingBtn, "binding");
            TutorialService.Attach(bindingNote, "binding");
            TutorialService.Attach(conflictBtn, "conflict");
            TutorialService.Attach(conflictNote, "conflict");
            TutorialService.Attach(backupBtn, "backup");
            TutorialService.Attach(backupNote, "backup");
            TutorialService.Attach(cspToolsTitle, "binding");
            TutorialService.Attach(cspToolsFooter, "cspLibrary");
            TutorialService.Attach(saveBtn, "save");
            TutorialService.Attach(previewBtn, "preview");
            TutorialService.Attach(quitBtn, "exit");
            TutorialService.Attach(closeBtn, "exit");
            TutorialService.Attach(tutorialBtn, "tutorial");
            TutorialService.Attach(hoverHint, "tutorial");

            L10n.LanguageChanged += OnLanguageChanged;
            FormClosed += delegate { L10n.LanguageChanged -= OnLanguageChanged; };

            ReloadFromConfig();
            Logger.Write("SettingsForm ctor handle=0x" + Handle.ToInt64().ToString("X"));
        }

        Button MakeButton(string text, int x, int y, int w, int h)
        {
            SkinButton b = new SkinButton();
            b.Text = text;
            b.SetBounds(x, y, w, h);
            buttonParent.Controls.Add(b);
            return b;
        }

        void WireDrag(Control c, int index)
        {
            c.AllowDrop = true;
            c.DragEnter += delegate(object s, DragEventArgs e)
            {
                if (e.Data.GetDataPresent(DataFormats.Text)) e.Effect = DragDropEffects.Move;
            };
            c.DragDrop += delegate(object s, DragEventArgs e)
            {
                if (!e.Data.GetDataPresent(DataFormats.Text)) return;
                int src;
                if (!int.TryParse((string)e.Data.GetData(DataFormats.Text), out src)) return;
                if (src == index) return;
                Commit();
                List<Item> items = working[current].Items;
                Item tmp = items[src];
                items.RemoveAt(src);
                items.Insert(index, tmp);
                LoadRows();
                e.Effect = DragDropEffects.Move;
            };
        }

        void StartRowDrag(int index)
        {
            DoDragDrop(index.ToString(), DragDropEffects.Move);
        }

        Point dragStart;

        void OnProfileListMouseDown(object sender, MouseEventArgs e)
        {
            dragStart = e.Location;
            dragProfileIndex = profileList.IndexFromPoint(e.Location);
        }

        void OnProfileListMouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (dragProfileIndex < 0) return;
            int dx = e.X - dragStart.X;
            int dy = e.Y - dragStart.Y;
            if (dx * dx + dy * dy < 64) return;
            DoDragDrop(dragProfileIndex.ToString(), DragDropEffects.Move);
            dragProfileIndex = -1;
        }

        void OnProfileListMouseUp(object sender, MouseEventArgs e)
        {
            dragProfileIndex = -1;
            if (loading) return;
            if (profileList.SelectedIndex >= 0 && profileList.SelectedIndex != current)
            {
                Commit();
                current = profileList.SelectedIndex;
                LoadProfile(current);
            }
        }

        void OnProfileListDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text)) e.Effect = DragDropEffects.Move;
        }

        void OnProfileListDragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.Text)) return;
            int src;
            if (!int.TryParse((string)e.Data.GetData(DataFormats.Text), out src)) return;
            if (src < 0 || src >= working.Count) return;
            Point p = profileList.PointToClient(new Point(e.X, e.Y));
            int dst = profileList.IndexFromPoint(p);
            if (dst < 0) dst = working.Count - 1;
            Commit();
            if (src != dst)
            {
                Profile moved = working[src];
                working.RemoveAt(src);
                working.Insert(dst, moved);
            }
            current = dst;
            RefreshProfileList();
            LoadProfile(current);
            e.Effect = DragDropEffects.Move;
        }

        void OnProfileSelected(object sender, EventArgs e)
        {
            try
            {
                Logger.Write("selected idx=" + profileList.SelectedIndex + " current=" + current + " loading=" + loading + " working=" + working.Count);
                if (loading) return;
                if (profileList.SelectedIndex < 0) return;
                int idx = profileList.SelectedIndex;
                if (idx == current)
                {
                    Commit();
                    LoadProfile(idx);
                    return;
                }
                Commit();
                current = idx;
                LoadProfile(idx);
            }
            catch (Exception ex) { Logger.Write("selected EXCEPTION: " + ex); throw; }
        }

        public void ReloadFromConfig()
        {
            cfg = app.CurrentConfig;
            cfg.Normalize();
            workingPresets = new List<ConfigPreset>();
            foreach (ConfigPreset cp in cfg.Presets) workingPresets.Add(cp.Clone());
            activePresetIndex = (cfg.ActivePreset >= 0 && cfg.ActivePreset < workingPresets.Count) ? cfg.ActivePreset : 0;
            working = new List<Profile>();
            foreach (Profile p in workingPresets[activePresetIndex].Profiles) working.Add(p.Clone());
            current = 0;

            loading = true;
            RefreshPresetCombo();
            modeCombo.SelectedIndex = cfg.ToggleMode ? 1 : 0;
            themeCombo.SelectedIndex = SkinManager.IndexOf(cfg.Skin);
            fontCombo.SelectedIndex = SkinFonts.FontIndexOf(cfg.Font);
            langUserSelected = !string.IsNullOrEmpty(cfg.Language);
            if (langCombo != null) langCombo.SelectedIndex = L10n.CurrentIndex;
            radiusBar.Value = Math.Max(100, Math.Min(300, cfg.Radius));
            opacityBar.Value = (int)Math.Max(40, Math.Min(100, Math.Round(cfg.Opacity * 100)));
            radiusVal.Text = radiusBar.Value.ToString();
            opacityVal.Text = opacityBar.Value + "%";
            appList.Items.Clear();
            foreach (string a in cfg.Apps) appList.Items.Add(a);
            startupChk.Checked = File.Exists(StartupMgr.LnkPath);
            loading = false;

            FillAppCombo();
            RefreshProfileList();
            LoadProfile(0);
            ApplySkinToSettings();
        }

        public void MaybeShowFirstRunTutorial()
        {
            if (cfg == null || cfg.TutorialSeen) return;
            cfg.TutorialSeen = true;
            try { cfg.Save(jsonPath); } catch { }
            if (showingFirstRun) return;
            showingFirstRun = true;
            try
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    showingFirstRun = false;
                    bool openFull = false;
                    try { openFull = TutorialService.ShowFirstRun(this); } catch { }
                    if (openFull)
                    {
                        try { TutorialService.ShowIndex(this, "pinCloseCsp"); } catch { }
                    }
                });
            }
            catch { showingFirstRun = false; }
        }

        void ApplySkinToSettings()
        {
            SkinManager.SetCurrent(cfg.Skin);
            SkinManager.SetFont(cfg.Font);
            SkinManager.ApplyToForm(this);
            if (skinHeader != null)
            {
                skinHeader.Image = SkinManager.LoadHeader(SkinManager.CurrentId);
                skinHeader.BackColor = SkinManager.Current.Bg;
                skinHeader.Invalidate();
            }
        }

        void OnLanguageChanged(object sender, EventArgs e)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke((MethodInvoker)delegate { ApplyLanguageToUi(); }); }
                catch { }
                return;
            }
            ApplyLanguageToUi();
        }

        public void ApplyLanguageToUi()
        {
            bool prevLoading = loading;
            loading = true;
            try
            {
                Text = L10n.T("app.name");
                if (pageDisc != null) pageDisc.Text = L10n.T("tab.wheel");
                if (pageGlobal != null) pageGlobal.Text = L10n.T("tab.global");
                if (pageCspTools != null) pageCspTools.Text = L10n.T("tab.cspTools");

                if (presetLabel != null) presetLabel.Text = L10n.T("preset.label");
                if (presetNewBtn != null) presetNewBtn.Text = L10n.T("preset.btnNew");
                if (presetRenBtn != null) presetRenBtn.Text = L10n.T("preset.btnRename");
                if (presetDelBtn != null) presetDelBtn.Text = L10n.T("preset.btnDelete");
                if (exportPkgBtn != null) exportPkgBtn.Text = L10n.T("pkg.btnExport");
                if (importPkgBtn != null) importPkgBtn.Text = L10n.T("pkg.btnImport");
                if (pkgHintLabel != null) pkgHintLabel.Text = L10n.T("pkg.hint");
                if (leftLabel != null) leftLabel.Text = L10n.T("wheel.listTitle");
                if (newBtn != null) newBtn.Text = L10n.T("wheel.btnNew");
                if (dupBtn != null) dupBtn.Text = L10n.T("wheel.btnDup");
                if (delBtn != null) delBtn.Text = L10n.T("wheel.btnDel");
                if (hintLabel != null) hintLabel.Text = L10n.T("wheel.hint");
                if (nameLabel != null) nameLabel.Text = L10n.T("wheel.name");
                if (hkLabel != null) hkLabel.Text = L10n.T("wheel.hotkey");
                if (recHkBtn != null) recHkBtn.Text = (recordingButton == recHkBtn) ? L10n.T("wheel.btnRecording") : L10n.T("wheel.btnRecHotkey");
                for (int i = 0; i < 8; i++)
                {
                    if (recButtons[i] != null) recButtons[i].Text = (recordingButton == recButtons[i]) ? L10n.T("wheel.btnRecording") : L10n.T("wheel.btnRec");
                    if (clearButtons[i] != null) clearButtons[i].Text = L10n.T("wheel.btnClear");
                }

                if (appLabel != null) appLabel.Text = L10n.T("global.whitelistTitle");
                if (addAppBtn != null) addAppBtn.Text = L10n.T("global.btnAdd");
                if (delAppBtn != null) delAppBtn.Text = L10n.T("global.btnDel");
                if (modeLabel != null) modeLabel.Text = L10n.T("global.mode");
                if (modeCombo != null)
                {
                    int mi = modeCombo.SelectedIndex;
                    modeCombo.Items.Clear();
                    modeCombo.Items.Add(L10n.T("global.modeHold"));
                    modeCombo.Items.Add(L10n.T("global.modeToggle"));
                    modeCombo.SelectedIndex = (mi >= 0 && mi < modeCombo.Items.Count) ? mi : 0;
                }
                if (themeLabel != null) themeLabel.Text = L10n.T("global.skin");
                if (themeCombo != null)
                {
                    int si = themeCombo.SelectedIndex;
                    themeCombo.Items.Clear();
                    foreach (SkinPalette sp in SkinManager.All) themeCombo.Items.Add(sp.Name);
                    themeCombo.SelectedIndex = (si >= 0 && si < themeCombo.Items.Count) ? si : 0;
                }
                if (skinHint != null) skinHint.Text = L10n.T("global.applyAfterSave");
                if (fontLabel != null) fontLabel.Text = L10n.T("global.font");
                if (fontCombo != null)
                {
                    int fi = fontCombo.SelectedIndex;
                    fontCombo.Items.Clear();
                    foreach (string fn in SkinFonts.GetFontChoiceNames()) fontCombo.Items.Add(fn);
                    fontCombo.SelectedIndex = (fi >= 0 && fi < fontCombo.Items.Count) ? fi : 0;
                }
                if (fontHint != null) fontHint.Text = L10n.T("global.applyAfterSave");
                if (rLabel != null) rLabel.Text = L10n.T("global.radius");
                if (oLabel != null) oLabel.Text = L10n.T("global.opacity");
                if (langLabel != null) langLabel.Text = L10n.T("global.language");
                if (langCombo != null) langCombo.SelectedIndex = L10n.CurrentIndex;
                if (langHint != null) langHint.Text = L10n.T("global.langApplyHint");
                if (startupChk != null) startupChk.Text = L10n.T("global.startup");
                if (cspBtn != null) cspBtn.Text = L10n.T("global.btnSyncCsp");
                if (cspNote != null) cspNote.Text = L10n.T("global.syncCspNote");
                if (aaBtn != null) aaBtn.Text = L10n.T("global.btnCspLib");
                if (aaNote != null) aaNote.Text = L10n.T("global.cspLibNote");
                if (acBtn != null) acBtn.Text = L10n.T("global.btnAutoComplete");
                if (acNote != null) acNote.Text = L10n.T("global.autoCompleteNote");
                if (githubLabel != null) githubLabel.Text = L10n.T("global.githubHint");
                if (wheelUpdateLink != null) wheelUpdateLink.Text = L10n.T("global.linkWheelUpdates");
                if (githubHomeLink != null) githubHomeLink.Text = L10n.T("global.linkAuthorGithub");
                if (feedbackMailLink != null) feedbackMailLink.Text = L10n.T("global.linkFeedbackEmail");

                if (cspToolsTitle != null) cspToolsTitle.Text = L10n.T("csptools.title");
                if (bindingBtn != null) bindingBtn.Text = L10n.T("csptools.btnBinding");
                if (bindingNote != null) bindingNote.Text = L10n.T("csptools.bindingNote");
                if (conflictBtn != null) conflictBtn.Text = L10n.T("csptools.btnConflict");
                if (conflictNote != null) conflictNote.Text = L10n.T("csptools.conflictNote");
                if (backupBtn != null) backupBtn.Text = L10n.T("csptools.btnBackup");
                if (backupNote != null) backupNote.Text = L10n.T("csptools.backupNote");
                if (cspToolsFooter != null) cspToolsFooter.Text = L10n.T("csptools.footer");

                if (saveBtn != null) saveBtn.Text = L10n.T("bottom.btnSave");
                if (previewBtn != null) previewBtn.Text = L10n.T("bottom.btnPreview");
                if (quitBtn != null) quitBtn.Text = L10n.T("bottom.btnQuit");
                if (closeBtn != null) closeBtn.Text = L10n.T("bottom.btnClose");
                if (tutorialBtn != null) tutorialBtn.Text = L10n.T("bottom.btnTutorial");
                if (hoverHint != null) hoverHint.Text = L10n.T("bottom.hoverHint");

                TutorialService.RefreshTooltips();
                Invalidate(true);
            }
            finally
            {
                loading = prevLoading;
            }
        }

        void FillAppCombo()
        {
            appCombo.Items.Clear();
            SortedSet<string> names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.MainWindowHandle != IntPtr.Zero && p.MainWindowTitle.Length > 0)
                        {
                            names.Add(p.ProcessName);
                        }
                    }
                    catch { }
                }
            }
            catch { }
            foreach (string n in names) appCombo.Items.Add(n);
            if (appCombo.Items.Count > 0) appCombo.SelectedIndex = 0;
        }

        void RefreshProfileList()
        {
            loading = true;
            profileList.Items.Clear();
            foreach (Profile p in working) profileList.Items.Add(string.IsNullOrEmpty(p.Name) ? L10n.T("common.unnamed") : p.Name);
            if (working.Count > 0)
            {
                current = Math.Max(0, Math.Min(current, working.Count - 1));
                profileList.SelectedIndex = current;
            }
            loading = false;
        }

        void LoadProfile(int idx)
        {
            Logger.Write("LoadProfile " + idx + " count=" + working.Count + " items=" + ((idx >= 0 && idx < working.Count) ? working[idx].Items.Count : -1));
            if (idx < 0 || idx >= working.Count) return;
            current = idx;
            loading = true;
            try
            {
                Profile p = working[idx];
                Logger.Write("LoadProfile p.Name=[" + p.Name + "]");
                nameBox.Text = p.Name;
                hotkeyBox.Text = p.Hotkey;
                LoadRows();
                Logger.Write("LoadProfile after nameBox=[" + nameBox.Text + "] form=0x" + ((FindForm() != null) ? FindForm().Handle.ToInt64() : 0).ToString("X") + " nameHwnd=0x" + nameBox.Handle.ToInt64().ToString("X"));
            }
            finally { loading = false; }
        }

        void LoadRows()
        {
            Profile p = working[current];
            for (int i = 0; i < 8; i++)
            {
                labelBoxes[i].Text = p.Items[i].Label;
                comboBoxes[i].Text = p.Items[i].Combo;
            }
        }

        void Commit()
        {
            if (working.Count == 0) return;
            Profile p = working[current];
            p.Name = nameBox.Text.Trim();
            p.Hotkey = hotkeyBox.Text.Trim();
            for (int i = 0; i < 8; i++)
            {
                p.Items[i].Label = labelBoxes[i].Text.Trim();
                p.Items[i].Combo = comboBoxes[i].Text.Trim();
            }
        }

        void AddProfile()
        {
            Commit();
            Profile p = new Profile();
            p.Name = L10n.F("wheel.newProfileName", working.Count + 1);
            working.Add(p);
            current = working.Count - 1;
            RefreshProfileList();
            LoadProfile(current);
        }

        void DuplicateProfile()
        {
            Commit();
            Profile p = working[current].Clone();
            p.Name = L10n.F("wheel.dupProfileName", p.Name);
            p.Hotkey = "";
            working.Insert(current + 1, p);
            current = current + 1;
            RefreshProfileList();
            LoadProfile(current);
        }

        void DeleteProfile()
        {
            Commit();
            if (working.Count <= 1) return;
            working.RemoveAt(current);
            current = Math.Min(current, working.Count - 1);
            RefreshProfileList();
            LoadProfile(current);
        }

        void StartRecording(TextBox target, Button btn)
        {
            if (recordingButton != null) recordingButton.Text = (recordingButton == recHkBtn) ? L10n.T("wheel.btnRecHotkey") : L10n.T("wheel.btnRec");
            recordingTarget = target;
            recordingButton = btn;
            btn.Text = L10n.T("wheel.btnRecording");
            Focus();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (recordingTarget != null)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    FinishRecording();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
                if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.Menu || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.LWin || e.KeyCode == Keys.RWin)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
                string combo = BuildCombo(e);
                int m, v;
                if (ComboParser.Parse(combo, out m, out v))
                {
                    int ridx = ComboIndex(recordingTarget);
                    string oldCombo = recordingTarget.Text;
                    string oldLabel = ridx >= 0 ? labelBoxes[ridx].Text : "";
                    string oldCmd = "", oldType = "", oldShort = "";
                    if (ridx >= 0)
                    {
                        Commit();
                        Item oldIt = working[current].Items[ridx];
                        oldCmd = oldIt.CspCommand;
                        oldType = oldIt.CspType;
                        oldShort = oldIt.CspShortcut;
                    }
                    recordingTarget.Text = combo;
                    if (ridx >= 0 && !HandleRecordedSectorCombo(ridx, combo))
                    {
                        if (ridx >= 0)
                        {
                            Item oldIt = working[current].Items[ridx];
                            oldIt.CspCommand = oldCmd;
                            oldIt.CspType = oldType;
                            oldIt.CspShortcut = oldShort;
                            labelBoxes[ridx].Text = oldLabel;
                        }
                        recordingTarget.Text = oldCombo;
                        FinishRecording();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        return;
                    }
                    TryAutoFillLabelForRecording(recordingTarget);
                    FinishRecording();
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        int ComboIndex(TextBox target)
        {
            for (int i = 0; i < comboBoxes.Length; i++)
            {
                if (object.ReferenceEquals(comboBoxes[i], target)) return i;
            }
            return -1;
        }

        string BindingNameForItem(Item it)
        {
            string err;
            List<CspFunction> funcs = BuildAllFunctions(out err);
            string kind = it.CspType == "tool" ? "tool" : "menu";
            string name = KnownFunctionName(funcs, kind, it.CspCommand);
            return string.IsNullOrEmpty(name) ? it.CspCommand : name;
        }

        // Called while recording a sector combo. If this sector is already bound to a CPS
        // function and the new combo maps to a different function, ask what the user wants.
        // Returns false if the user cancelled and the old combo should be restored.
        bool HandleRecordedSectorCombo(int idx, string newCombo)
        {
            if (working.Count == 0 || current < 0 || current >= working.Count) return true;
            Item it = working[current].Items[idx];
            if (!string.IsNullOrEmpty(it.CspCommand))
            {
                ComboFunctionMatch match = FindComboFunction(newCombo);
                if (match != null)
                {
                    bool same;
                    if (it.CspType == "tool")
                        same = match.Kind == "tool" && string.Equals(match.ToolUuid, it.CspCommand, StringComparison.OrdinalIgnoreCase);
                    else
                        same = match.Kind != "tool" && string.Equals(match.Command, it.CspCommand, StringComparison.OrdinalIgnoreCase);
                    if (!same)
                    {
                        string oldName = BindingNameForItem(it);
                        string newName = string.IsNullOrEmpty(match.Name) ? (match.Kind == "tool" ? match.ToolUuid : match.Command) : match.Name;
                        DialogResult r = MessageBox.Show(
                            L10n.F("msg.rebindPrompt", newCombo, newName, oldName),
                            L10n.T("app.name"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (r == DialogResult.Cancel) return false;
                        if (r == DialogResult.Yes)
                        {
                            it.CspCommand = match.Kind == "tool" ? match.ToolUuid : match.Command;
                            it.CspType = match.Type;
                            it.CspShortcut = match.Key + "|" + match.Mod;
                            if (!string.IsNullOrEmpty(match.Name)) labelBoxes[idx].Text = match.Name;
                        }
                    }
                }
            }
            return CheckWheelComboConflict(idx, newCombo);
        }

        bool CheckWheelComboConflict(int idx, string combo)
        {
            int mods;
            string key = CspWorkspace.KeyForCombo(combo, out mods);
            if (key == null) return true;
            List<string> conflicts = new List<string>();
            for (int pi = 0; pi < working.Count; pi++)
            {
                Profile p = working[pi];
                string k; int m;
                k = CspWorkspace.KeyForCombo(p.Hotkey, out m);
                if (k != null && m == mods && k.Equals(key, StringComparison.OrdinalIgnoreCase))
                    conflicts.Add(L10n.F("msg.conflictHotkeyItem", p.Hotkey, p.Name));
                for (int i = 0; i < p.Items.Count; i++)
                {
                    if (pi == current && i == idx) continue;
                    Item other = p.Items[i];
                    if (string.IsNullOrEmpty(other.Combo)) continue;
                    k = CspWorkspace.KeyForCombo(other.Combo, out m);
                    if (k != null && m == mods && k.Equals(key, StringComparison.OrdinalIgnoreCase))
                        conflicts.Add(L10n.F("msg.conflictSectorItem", p.Name, i + 1, string.IsNullOrEmpty(other.Label) ? L10n.T("common.noLabelPlain") : other.Label));
                }
            }
            if (conflicts.Count == 0) return true;

            Item it = working[current].Items[idx];
            string suggestion = null;
            if (it.CspType == "tool")
            {
                string fk;
                if (CspWorkspace.FindFreeToolKey(working, new HashSet<string>(), null, out fk)) suggestion = fk;
            }
            else
            {
                string fc, fk; int fm;
                if (CspWorkspace.FindFreeCombo(working, new HashSet<string>(), null, out fc, out fk, out fm)) suggestion = fc;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(L10n.F("msg.conflictHeader", combo));
            foreach (string c in conflicts) sb.Append("· " + c + "\n");
            if (!string.IsNullOrEmpty(suggestion))
            {
                sb.Append(L10n.F("msg.conflictSuggest", suggestion));
                DialogResult r = MessageBox.Show(sb.ToString(), L10n.T("app.name"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (r == DialogResult.Cancel) return false;
                if (r == DialogResult.Yes) comboBoxes[idx].Text = suggestion;
                return true;
            }
            sb.Append(L10n.T("msg.conflictNoSuggest"));
            if (MessageBox.Show(sb.ToString(), L10n.T("app.name"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return false;
            return true;
        }

        void TryAutoFillLabelForRecording(TextBox target)
        {
            int idx = ComboIndex(target);
            if (idx < 0) return;
            if (labelBoxes[idx] == null || !string.IsNullOrEmpty(labelBoxes[idx].Text.Trim())) return;
            ComboFunctionMatch match = FindComboFunction(target.Text);
            if (match != null && !string.IsNullOrEmpty(match.Name)) labelBoxes[idx].Text = match.Name;
        }

        void FinishRecording()
        {
            if (recordingButton != null) recordingButton.Text = (recordingButton == recHkBtn) ? L10n.T("wheel.btnRecHotkey") : L10n.T("wheel.btnRec");
            recordingTarget = null;
            recordingButton = null;
            Focus();
        }

        string BuildCombo(KeyEventArgs e)
        {
            string s = "";
            Keys mods = Control.ModifierKeys;
            if ((mods & Keys.Control) != 0) s += "Ctrl+";
            if ((mods & Keys.Alt) != 0) s += "Alt+";
            if ((mods & Keys.Shift) != 0) s += "Shift+";
            if ((Control.ModifierKeys & Keys.LWin) != 0 || (Control.ModifierKeys & Keys.RWin) != 0) s += "Win+";
            int vk = (int)e.KeyCode;
            if (vk == 0) return "";
            return s + ComboParser.VkName(vk);
        }

        Profile BuildProfileFromUi()
        {
            Profile p = new Profile();
            p.Name = nameBox.Text.Trim();
            p.Hotkey = hotkeyBox.Text.Trim();
            for (int i = 0; i < 8; i++)
            {
                p.Items[i].Label = labelBoxes[i].Text.Trim();
                p.Items[i].Combo = comboBoxes[i].Text.Trim();
            }
            return p;
        }

        void PreviewCurrent()
        {
            Commit();
            Profile p = BuildProfileFromUi();
            app.PreviewProfile(p);
        }

        bool BuildConfig(out Config c)
        {
            return BuildConfig(out c, true);
        }

        bool BuildConfig(out Config c, bool commitFirst)
        {
            c = null;
            if (commitFirst) Commit();
            HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Profile p in working)
            {
                int m, v;
                if (!ComboParser.Parse(p.Hotkey, out m, out v))
                {
                    MessageBox.Show(L10n.F("msg.profileNoHotkey", string.IsNullOrEmpty(p.Name) ? L10n.T("common.unnamed") : p.Name), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                string sig = m + ":" + v;
                if (used.Contains(sig))
                {
                    MessageBox.Show(L10n.F("msg.hotkeyDuplicate", p.Hotkey), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                used.Add(sig);
            }

            c = new Config();
            c.Apps = new List<string>();
            foreach (object o in appList.Items) c.Apps.Add(o.ToString());
            c.ToggleMode = modeCombo.SelectedIndex == 1;
            int skinIndex = themeCombo.SelectedIndex;
            if (skinIndex < 0) skinIndex = 0;
            c.Skin = SkinManager.IdAt(skinIndex);
            c.Font = SkinFonts.FontIdAt(fontCombo.SelectedIndex);
            c.Language = (langUserSelected && langCombo != null && langCombo.SelectedIndex >= 0)
                ? L10n.CodeAtIndex(langCombo.SelectedIndex)
                : L10n.NormalizeCode(cfg.Language);
            c.TutorialSeen = cfg.TutorialSeen;
            c.LightTheme = !SkinManager.Get(c.Skin).IsDark;
            c.ReleaseApply = true;
            c.Radius = radiusBar.Value;
            c.Opacity = opacityBar.Value / 100.0;
            SyncWorkingToActivePreset(false);
            c.Presets = new List<ConfigPreset>();
            foreach (ConfigPreset cp in workingPresets) c.Presets.Add(cp.Clone());
            c.ActivePreset = (activePresetIndex >= 0 && activePresetIndex < c.Presets.Count) ? activePresetIndex : 0;
            c.Profiles = new List<Profile>();
            foreach (Profile p in working) c.Profiles.Add(p.Clone());
            c.Normalize();
            return true;
        }

        void RefreshPresetCombo()
        {
            if (presetCombo == null) return;
            bool prev = loading;
            loading = true;
            try
            {
                presetCombo.Items.Clear();
                foreach (ConfigPreset cp in workingPresets)
                    presetCombo.Items.Add(cp.Name);
                if (activePresetIndex >= 0 && activePresetIndex < presetCombo.Items.Count)
                    presetCombo.SelectedIndex = activePresetIndex;
            }
            finally
            {
                loading = prev;
            }
        }

        void SyncWorkingToActivePreset(bool commitFirst)
        {
            if (commitFirst) Commit();
            if (workingPresets == null || workingPresets.Count == 0) return;
            if (activePresetIndex < 0 || activePresetIndex >= workingPresets.Count) activePresetIndex = 0;
            List<Profile> copy = new List<Profile>();
            foreach (Profile p in working) copy.Add(p.Clone());
            workingPresets[activePresetIndex].Profiles = copy;
        }

        void SavePresetsQuick()
        {
            Config c;
            if (!BuildConfig(out c, false)) return;
            try { c.Save(jsonPath); }
            catch { return; }
            app.ApplyConfig(c);
        }

        void OnPresetSelected(object sender, EventArgs e)
        {
            if (loading || presetCombo == null) return;
            int idx = presetCombo.SelectedIndex;
            if (idx < 0 || idx >= workingPresets.Count || idx == activePresetIndex) return;
            SyncWorkingToActivePreset(true);
            activePresetIndex = idx;
            working = new List<Profile>();
            foreach (Profile p in workingPresets[activePresetIndex].Profiles) working.Add(p.Clone());
            current = 0;
            RefreshProfileList();
            LoadProfile(0);
            SavePresetsQuick();
        }

        void AddPreset()
        {
            string defName = L10n.F("preset.numberedName", workingPresets.Count + 1);
            string name = PresetPackageManager.PromptText(this, L10n.T("preset.promptNewTitle"), L10n.T("preset.promptNewMsg"), defName);
            if (string.IsNullOrEmpty(name)) return;
            SyncWorkingToActivePreset(true);
            ConfigPreset cp = new ConfigPreset();
            cp.Name = name;
            cp.Profiles = new List<Profile>();
            cp.Profiles.Add(Config.CreateDefaultProfile());
            workingPresets.Add(cp);
            activePresetIndex = workingPresets.Count - 1;
            working = new List<Profile>();
            foreach (Profile p in cp.Profiles) working.Add(p.Clone());
            current = 0;
            RefreshPresetCombo();
            RefreshProfileList();
            LoadProfile(0);
            SavePresetsQuick();
        }

        void RenamePreset()
        {
            if (activePresetIndex < 0 || activePresetIndex >= workingPresets.Count) return;
            string name = PresetPackageManager.PromptText(this, L10n.T("preset.promptRenameTitle"), L10n.T("preset.promptRenameMsg"), workingPresets[activePresetIndex].Name);
            if (string.IsNullOrEmpty(name)) return;
            workingPresets[activePresetIndex].Name = name;
            RefreshPresetCombo();
            SavePresetsQuick();
        }

        void DeletePreset()
        {
            if (workingPresets.Count <= 1)
            {
                MessageBox.Show(this, L10n.T("preset.cannotDeleteLast"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ConfigPreset cur = workingPresets[activePresetIndex];
            int wheelCount = cur.Profiles != null ? cur.Profiles.Count : 0;
            if (MessageBox.Show(this, L10n.F("preset.confirmDelete", cur.Name, wheelCount), L10n.T("app.name"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            workingPresets.RemoveAt(activePresetIndex);
            if (activePresetIndex >= workingPresets.Count) activePresetIndex = workingPresets.Count - 1;
            working = new List<Profile>();
            foreach (Profile p in workingPresets[activePresetIndex].Profiles) working.Add(p.Clone());
            current = 0;
            RefreshPresetCombo();
            RefreshProfileList();
            LoadProfile(0);
            SavePresetsQuick();
        }

        void ExportConfigPackage()
        {
            Config c;
            if (!BuildConfig(out c)) return;
            PresetPackageManager.ExportInteractive(this, c);
        }

        void ImportConfigPackage()
        {
            Config currentCfg;
            if (!BuildConfig(out currentCfg))
            {
                currentCfg = cfg;
            }
            Config imported = PresetPackageManager.ImportInteractive(this, currentCfg);
            if (imported == null) return;
            try { imported.Save(jsonPath); }
            catch (Exception ex)
            {
                MessageBox.Show(this, L10n.F("msg.saveFailed", ex.Message), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            app.ApplyConfig(imported);
            SkinManager.SetCurrent(imported.Skin);
            SkinManager.SetFont(imported.Font);
            SkinManager.ApplyToForm(this);
            if (skinHeader != null)
            {
                skinHeader.Image = SkinManager.LoadHeader(SkinManager.CurrentId);
                skinHeader.BackColor = SkinManager.Current.Bg;
            }
        }

        void SaveAndApply()
        {
            Config c;
            if (!BuildConfig(out c)) return;
            try { c.Save(jsonPath); }
            catch (Exception ex)
            {
                MessageBox.Show(L10n.F("common.saveFailed", ex.Message), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            app.ApplyConfig(c);
            StartupMgr.Set(startupChk.Checked);
            MessageBox.Show(L10n.T("msg.saveSuccess"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void SaveAndSyncCsp()
        {
            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show(L10n.T("msg.syncCspRunning"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Config c;
            if (!BuildConfig(out c)) return;
            string msg;
            if (!CspWorkspace.Sync(c, null, out msg))
            {
                MessageBox.Show(msg, L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try { c.Save(jsonPath); }
            catch (Exception ex)
            {
                MessageBox.Show(L10n.F("msg.syncSaveWheelFailed", ex.Message), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            app.ApplyConfig(c);
            StartupMgr.Set(startupChk.Checked);
            MessageBox.Show(msg, L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        class AutoPlanItem
        {
            public Profile Profile;
            public Item Item;
            public string FunctionName;
            public string Kind;
            public string Command;
            public string Type;
            public string ToolUuid;
            public string NewCombo;
            public string NewKey;
            public int NewMod;
            public string NewLabel;
            public bool Generate;
            public List<string> ReplaceOwnerUuids = new List<string>();
            public string ReplaceOwnerText = "";
        }

        static bool MenuComboUsed(List<CspWorkspace.Row> rows, string key, int mod)
        {
            if (string.IsNullOrEmpty(key)) return true;
            foreach (CspWorkspace.Row r in rows)
            {
                if (r.Mod != mod) continue;
                if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                if (r.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static bool ToolKeyUsed(List<CspWorkspace.Row> rows, List<CspWorkspace.ToolRow> tools, string key)
        {
            if (string.IsNullOrEmpty(key)) return true;
            foreach (CspWorkspace.ToolRow t in tools)
            {
                if (!string.IsNullOrEmpty(t.Key) && !t.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase) && t.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) return true;
            }
            foreach (CspWorkspace.Row r in rows)
            {
                if (r.Mod != 0) continue;
                if (!string.IsNullOrEmpty(r.Key) && !r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase) && r.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static CspWorkspace.Row FirstMenuShortcut(List<CspWorkspace.Row> rows, string command)
        {
            CspWorkspace.Row best = null;
            foreach (CspWorkspace.Row r in rows)
            {
                if (!string.Equals(r.Command, command, StringComparison.OrdinalIgnoreCase)) continue;
                if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                if (best == null || r.Id < best.Id) best = r;
            }
            return best;
        }

        static CspWorkspace.ToolRow FindToolByUuid(List<CspWorkspace.ToolRow> rows, string uuid)
        {
            if (string.IsNullOrEmpty(uuid)) return null;
            foreach (CspWorkspace.ToolRow r in rows)
                if (r.Uuid.Equals(uuid, StringComparison.OrdinalIgnoreCase)) return r;
            return null;
        }

        static string ToolKey(CspWorkspace.ToolRow r)
        {
            if (r == null || string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return "";
            return r.Key;
        }

        static CspFunction PickFunction(Dictionary<string, List<CspFunction>> map, string label)
        {
            string k = CspFunctionCatalog.Norm(label);
            if (k.Length == 0 || !map.ContainsKey(k)) return null;
            CspFunction first = null;
            foreach (CspFunction f in map[k])
            {
                if (first == null) first = f;
                else if (!string.Equals(first.Kind, f.Kind, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(first.Command, f.Command, StringComparison.OrdinalIgnoreCase) ||
                         !string.Equals(first.ToolUuid, f.ToolUuid, StringComparison.OrdinalIgnoreCase))
                    return null;
            }
            return first;
        }

        static string KnownFunctionName(List<CspFunction> funcs, string kind, string id)
        {
            bool tool = kind == "tool";
            foreach (CspFunction f in funcs)
            {
                if (tool)
                {
                    if (f.Kind == "tool" && string.Equals(f.ToolUuid, id, StringComparison.OrdinalIgnoreCase)) return L10n.CommandName(f);
                }
                else
                {
                    if (f.Kind != "tool" && string.Equals(f.Command, id, StringComparison.OrdinalIgnoreCase)) return L10n.CommandName(f);
                }
            }
            return null;
        }

        public List<CspFunction> BuildAllFunctions(out string err)
        {
            List<CspFunction> funcs = CspFunctionCatalog.Build(out err);
            List<CspWorkspace.AutoAction> actions = CspWorkspace.ListAutoActions(null, out err);
            foreach (CspWorkspace.AutoAction a in actions)
            {
                CspFunction f = new CspFunction();
                f.Kind = "auto";
                f.Name = a.Name;
                f.Command = a.Uuid;
                f.Type = "advancedcommand";
                f.Category = "自动动作";
                f.Aliases = new string[] { a.Name };
                funcs.Add(f);
            }
            return funcs;
        }

        class ComboFunctionMatch
        {
            public string Name;
            public string Kind;
            public string Command;
            public string Type;
            public string ToolUuid;
            public string Key;
            public int Mod;
        }

        // Reverse lookup: which CSP menu command or tool uses this combo?
        ComboFunctionMatch FindComboFunction(string combo)
        {
            if (string.IsNullOrEmpty(combo)) return null;
            int m;
            string key = CspWorkspace.KeyForCombo(combo, out m);
            if (key == null) return null;
            string file, wsName, err;
            List<CspWorkspace.Row> rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out err);
            List<CspWorkspace.ToolRow> tools = CspWorkspace.GetCurrentToolRows(null, out file, out wsName, out err);

            CspWorkspace.Row matchedMenu = null;
            bool menuAmbig = false;
            foreach (CspWorkspace.Row r in rows)
            {
                if (r.Mod != m) continue;
                if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                if (!r.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                if (matchedMenu == null) matchedMenu = r;
                else if (!(matchedMenu.Command == r.Command && matchedMenu.Type == r.Type)) { menuAmbig = true; break; }
            }
            CspWorkspace.ToolRow matchedTool = null;
            bool toolAmbig = false;
            if (m == 0)
            {
                foreach (CspWorkspace.ToolRow t in tools)
                {
                    if (string.IsNullOrEmpty(t.Key) || t.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                    if (!t.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) continue;
                    if (matchedTool == null) matchedTool = t;
                    else if (!matchedTool.Uuid.Equals(t.Uuid, StringComparison.OrdinalIgnoreCase)) { toolAmbig = true; break; }
                }
            }
            if (menuAmbig || toolAmbig) return null;
            if ((matchedMenu == null) == (matchedTool == null)) return null;

            ComboFunctionMatch cm = new ComboFunctionMatch();
            cm.Key = key;
            cm.Mod = m;
            List<CspFunction> funcs = BuildAllFunctions(out err);
            if (matchedMenu != null)
            {
                cm.Kind = "menu";
                cm.Command = matchedMenu.Command;
                cm.Type = matchedMenu.Type;
                cm.Name = KnownFunctionName(funcs, "menu", matchedMenu.Command);
            }
            else
            {
                cm.Kind = "tool";
                cm.ToolUuid = matchedTool.Uuid;
                cm.Type = "tool";
                cm.Name = KnownFunctionName(funcs, "tool", matchedTool.Uuid);
            }
            return cm;
        }

        static string CommandDisplayName(List<CspFunction> funcs, string command)
        {
            foreach (CspFunction f in funcs)
                if (f.Kind != "tool" && string.Equals(f.Command, command, StringComparison.OrdinalIgnoreCase)) return L10n.CommandName(f);
            return command;
        }

        static string ToolDisplayName(List<CspFunction> funcs, string uuid)
        {
            foreach (CspFunction f in funcs)
                if (f.Kind == "tool" && string.Equals(f.ToolUuid, uuid, StringComparison.OrdinalIgnoreCase)) return L10n.CommandName(f);
            return uuid;
        }

        void AutoCompleteSectorShortcuts()
        {
            Commit();
            List<Profile> profiles = working;
            string file, wsName, err;
            List<CspWorkspace.Row> rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out err);
            if (rows.Count == 0)
            {
                MessageBox.Show(L10n.F("msg.autoReadWsFailed", err), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<CspWorkspace.ToolRow> tools = CspWorkspace.GetCurrentToolRows(null, out file, out wsName, out err);

            List<CspFunction> funcs = BuildAllFunctions(out err);
            Dictionary<string, List<CspFunction>> aliasMap = new Dictionary<string, List<CspFunction>>();
            foreach (CspFunction f in funcs)
            {
                if (f.Aliases != null)
                {
                    foreach (string a in f.Aliases)
                    {
                        string k = CspFunctionCatalog.Norm(a);
                        if (k.Length == 0) continue;
                        List<CspFunction> l;
                        if (!aliasMap.TryGetValue(k, out l)) { l = new List<CspFunction>(); aliasMap[k] = l; }
                        l.Add(f);
                    }
                }
                List<string> locNames = L10n.AllLocalizedNames(f);
                for (int li = 0; li < locNames.Count; li++)
                {
                    string k = CspFunctionCatalog.Norm(locNames[li]);
                    if (k.Length == 0) continue;
                    List<CspFunction> l;
                    if (!aliasMap.TryGetValue(k, out l)) { l = new List<CspFunction>(); aliasMap[k] = l; }
                    if (!l.Contains(f)) l.Add(f);
                }
            }

            HashSet<string> extraMenu = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> extraTool = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> plannedFunctions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<AutoPlanItem> plan = new List<AutoPlanItem>();
            List<string> unmatched = new List<string>();
            int unmatchedCount = 0;

            foreach (Profile p in profiles)
            {
                if (p.Items == null) continue;
                for (int i = 0; i < p.Items.Count; i++)
                {
                    Item it = p.Items[i];
                    if (!string.IsNullOrEmpty(it.CspCommand)) continue;
                    if (string.IsNullOrEmpty(it.Label) && string.IsNullOrEmpty(it.Combo)) continue;
                    bool handled = false;

                    // 1) Resolve the sector label to a CSP function (auto action, menu command or tool).
                    if (!string.IsNullOrEmpty(it.Label))
                    {
                        CspFunction f = PickFunction(aliasMap, it.Label);
                        if (f != null)
                        {
                            string funcSig = f.Kind + ":" + (f.Kind == "tool" ? f.ToolUuid : f.Command);
                            CspWorkspace.Row menuRow = null;
                            CspWorkspace.ToolRow toolRow = null;
                            string currentKey = "";
                            int currentMod = 0;
                            string currentType = f.Type;
                            if (f.Kind == "tool")
                            {
                                toolRow = FindToolByUuid(tools, f.ToolUuid);
                                currentKey = ToolKey(toolRow);
                                currentMod = 0;
                            }
                            else
                            {
                                menuRow = FirstMenuShortcut(rows, f.Command);
                                if (menuRow != null) { currentKey = menuRow.Key; currentMod = menuRow.Mod; currentType = menuRow.Type; }
                            }

                            if (plannedFunctions.Contains(funcSig))
                            {
                                if (unmatchedCount < 30) unmatched.Add(L10n.F("msg.autoDupFunc", p.Name, i + 1, it.Label));
                                unmatchedCount++;
                                handled = true;
                            }
                            else if (!string.IsNullOrEmpty(currentKey))
                            {
                                // Function already has a CSP shortcut: bind the wheel sector to it.
                                AutoPlanItem pi = new AutoPlanItem();
                                pi.Profile = p; pi.Item = it; pi.FunctionName = L10n.CommandName(f); pi.Kind = f.Kind;
                                pi.Command = f.Command; pi.Type = f.Kind == "tool" ? "tool" : currentType; pi.ToolUuid = f.ToolUuid;
                                pi.NewKey = currentKey; pi.NewMod = currentMod;
                                pi.NewCombo = f.Kind == "tool" ? currentKey : CspWorkspace.ComboText(currentKey, currentMod);
                                pi.Generate = false;
                                plan.Add(pi);
                                plannedFunctions.Add(funcSig);
                                handled = true;
                            }
                            else
                            {
                                // Function has no CSP shortcut. Reuse the sector's own combo if it is free,
                                // otherwise generate a new free one and write it into CSP.
                                AutoPlanItem pi = new AutoPlanItem();
                                pi.Profile = p; pi.Item = it; pi.FunctionName = L10n.CommandName(f); pi.Kind = f.Kind;
                                pi.Command = f.Command; pi.Type = f.Kind == "tool" ? "tool" : currentType; pi.ToolUuid = f.ToolUuid;
                                pi.Generate = true;
                                bool ok = false;

                                if (f.Kind == "tool")
                                {
                                    string k; int m;
                                    k = CspWorkspace.KeyForCombo(it.Combo, out m);
                                    if (!string.IsNullOrEmpty(it.Combo) && k != null && m == 0 && CspWorkspace.IsRightHandToolKey(k) && !ToolKeyUsed(rows, tools, k) && !extraTool.Contains(k))
                                    {
                                        pi.NewKey = k; pi.NewMod = 0; pi.NewCombo = k; ok = true;
                                    }
                                    if (!ok)
                                    {
                                        string choiceErr;
                                        CspWorkspace.ToolKeyChoice choice = CspWorkspace.FindRightHandToolKeyChoice(profiles, extraTool, null, out choiceErr);
                                        if (choice != null)
                                        {
                                            pi.NewKey = choice.Key; pi.NewMod = 0; pi.NewCombo = choice.Key; ok = true;
                                            if (!choice.IsFree)
                                            {
                                                pi.ReplaceOwnerUuids = new List<string>(choice.OwnerUuids);
                                                pi.ReplaceOwnerText = choice.OwnerText;
                                                // 本次计划里原功能的快捷键已经决定让出去，后续规划不能再把它当成可用快捷键。
                                                foreach (string ownerUuid in choice.OwnerUuids)
                                                    foreach (CspWorkspace.ToolRow t in tools)
                                                        if (string.Equals(t.Uuid, ownerUuid, StringComparison.OrdinalIgnoreCase)) t.Key = "NULL";
                                            }
                                        }
                                    }
                                    if (ok) extraTool.Add(pi.NewKey);
                                }
                                else
                                {
                                    string k; int m;
                                    k = CspWorkspace.KeyForCombo(it.Combo, out m);
                                    if (!string.IsNullOrEmpty(it.Combo) && k != null && !MenuComboUsed(rows, k, m) && !extraMenu.Contains(k + "|" + m) && (m != 0 || !ToolKeyUsed(rows, tools, k)))
                                    {
                                        pi.NewKey = k; pi.NewMod = m; pi.NewCombo = CspWorkspace.ComboText(k, m); ok = true;
                                    }
                                    if (!ok)
                                    {
                                        string combo, nk; int nm;
                                        if (CspWorkspace.FindFreeCombo(profiles, extraMenu, null, out combo, out nk, out nm))
                                        {
                                            pi.NewKey = nk; pi.NewMod = nm; pi.NewCombo = combo; ok = true;
                                        }
                                    }
                                    if (ok) extraMenu.Add(pi.NewKey + "|" + pi.NewMod);
                                }

                                if (ok)
                                {
                                    plan.Add(pi);
                                    plannedFunctions.Add(funcSig);
                                    handled = true;
                                }
                                else
                                {
                                    if (unmatchedCount < 30)
                                    {
                                        if (f.Kind == "tool")
                                            unmatched.Add(L10n.F("msg.autoNoRightKey", p.Name, i + 1, it.Label));
                                        else
                                            unmatched.Add(L10n.F("msg.autoNoFreeKey", p.Name, i + 1, it.Label));
                                    }
                                    unmatchedCount++;
                                    handled = true;
                                }
                            }
                        }
                    }

                    // 2) The label was empty or did not resolve. If the sector already has a combo,
                    //    reverse-lookup the CSP function that owns that shortcut, and fill in the name.
                    if (!handled && !string.IsNullOrEmpty(it.Combo))
                    {
                        ComboFunctionMatch match = FindComboFunction(it.Combo);
                        if (match != null)
                        {
                            string funcSig = match.Kind + ":" + (match.Kind == "tool" ? match.ToolUuid : match.Command);
                            if (!plannedFunctions.Contains(funcSig))
                            {
                                AutoPlanItem pi = new AutoPlanItem();
                                pi.Profile = p; pi.Item = it; pi.NewKey = match.Key; pi.NewMod = match.Mod; pi.NewCombo = it.Combo; pi.Generate = false;
                                pi.Kind = match.Kind; pi.Command = match.Command; pi.Type = match.Type; pi.ToolUuid = match.ToolUuid;
                                pi.FunctionName = string.IsNullOrEmpty(match.Name) ? (match.Kind == "tool" ? match.ToolUuid : match.Command) : match.Name;
                                if (string.IsNullOrEmpty(it.Label) && !string.IsNullOrEmpty(match.Name)) pi.NewLabel = match.Name;
                                plan.Add(pi);
                                plannedFunctions.Add(funcSig);
                                handled = true;
                            }
                        }
                    }

                    if (!handled)
                    {
                        if (unmatchedCount < 30)
                            unmatched.Add(L10n.F("msg.autoUnmatchedItem", p.Name, i + 1, string.IsNullOrEmpty(it.Label) ? L10n.T("common.noLabel") : it.Label));
                        unmatchedCount++;
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            if (plan.Count == 0)
                sb.Append(L10n.T("msg.autoNone"));
            else
            {
                sb.Append(L10n.F("msg.autoPlanHeader", plan.Count));
                foreach (AutoPlanItem pi in plan)
                {
                    sb.Append("· " + pi.Profile.Name + " / " + (string.IsNullOrEmpty(pi.Item.Label) ? L10n.T("common.noLabel") : pi.Item.Label) + " → " + pi.FunctionName);
                    if (pi.Generate)
                    {
                        sb.Append(L10n.F("msg.autoPlanItemGen", pi.NewCombo));
                        if (pi.ReplaceOwnerUuids.Count > 0) sb.Append(L10n.F("msg.autoPlanItemGenReplace", pi.ReplaceOwnerText, pi.NewKey));
                        sb.Append(L10n.T("msg.autoPlanItemClose"));
                    }
                    else sb.Append(L10n.F("msg.autoPlanItemUse", pi.NewCombo));
                    sb.Append("\n");
                }
            }
            if (unmatchedCount > 0)
            {
                sb.Append(L10n.F("msg.autoUnmatchedSummary", unmatchedCount, string.Join(L10n.T("common.listSep"), unmatched.GetRange(0, Math.Min(5, unmatched.Count)).ToArray())));
            }

            bool needWrite = false;
            foreach (AutoPlanItem pi in plan) if (pi.Generate) { needWrite = true; break; }
            if (needWrite && CspWorkspace.IsCspRunning())
            {
                MessageBox.Show(sb.ToString() + L10n.T("msg.autoCspRunning"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (plan.Count == 0)
            {
                MessageBox.Show(sb.ToString(), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool anyReplace = false;
            foreach (AutoPlanItem pi in plan) if (pi.ReplaceOwnerUuids.Count > 0) { anyReplace = true; break; }
            string confirm = sb.ToString() + (anyReplace ? L10n.T("msg.autoReplaceNotice") : "") +
                             (anyReplace ? L10n.T("msg.autoConfirmReplace") : L10n.T("msg.autoConfirmNormal"));
            if (needWrite) confirm += L10n.T("msg.autoConfirmCloseCsp");
            if (MessageBox.Show(confirm, L10n.T("app.name"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (needWrite)
            {
                string backupMsg;
                if (!CspWorkspace.BackupNow(null, out backupMsg))
                {
                    MessageBox.Show(L10n.F("msg.autoBackupFailed", backupMsg), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int applied = 0;
            int generated = 0;
            List<string> errors = new List<string>();
            foreach (AutoPlanItem pi in plan)
            {
                if (pi.Generate)
                {
                    string msg;
                    if (pi.Kind == "tool")
                    {
                        if (pi.ReplaceOwnerUuids.Count > 0)
                        {
                            if (!CspWorkspace.ReplaceToolShortcut(pi.ToolUuid, pi.NewKey, pi.ReplaceOwnerUuids, null, out msg)) { errors.Add(pi.FunctionName + "：" + msg); continue; }
                        }
                        else if (!CspWorkspace.SetToolShortcut(pi.ToolUuid, pi.NewKey, null, false, out msg)) { errors.Add(pi.FunctionName + "：" + msg); continue; }
                    }
                    else
                    {
                        if (!CspWorkspace.SetCommandShortcut(pi.Command, pi.Type, pi.NewCombo, null, false, out msg)) { errors.Add(pi.FunctionName + "：" + msg); continue; }
                    }
                    generated++;
                }
                pi.Item.Combo = pi.NewCombo;
                if (pi.Kind == "tool")
                {
                    pi.Item.CspCommand = pi.ToolUuid;
                    pi.Item.CspType = "tool";
                }
                else
                {
                    pi.Item.CspCommand = pi.Command;
                    pi.Item.CspType = pi.Type;
                }
                pi.Item.CspShortcut = pi.NewKey + "|" + pi.NewMod;
                if (!string.IsNullOrEmpty(pi.NewLabel) && string.IsNullOrEmpty(pi.Item.Label)) pi.Item.Label = pi.NewLabel;
                applied++;
            }

            if (applied > 0)
            {
                string saveErr;
                if (!SaveWorkingConfig(out saveErr)) errors.Add(L10n.F("msg.autoSaveFailed", saveErr));
            }

            StringBuilder done = new StringBuilder();
            done.Append(L10n.F("msg.autoDoneBase", applied));
            if (generated > 0) done.Append(L10n.F("msg.autoDoneGen", generated));
            done.Append(L10n.T("msg.autoDoneEnd"));
            if (applied > 0 && generated > 0) done.Append(L10n.T("msg.autoDoneReopen"));
            if (errors.Count > 0) done.Append(L10n.F("msg.autoDoneErrors", errors.Count, string.Join("\n· ", errors.ToArray())));
            MessageBox.Show(done.ToString(), L10n.T("app.name"), MessageBoxButtons.OK, errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        void OpenEmptySectorPicker(int idx)
        {
            if (loading) return;
            Commit();
            if (working.Count == 0 || current < 0 || current >= working.Count) return;
            Item it = working[current].Items[idx];
            if (!string.IsNullOrEmpty(it.Label) || !string.IsNullOrEmpty(it.Combo) || !string.IsNullOrEmpty(it.CspCommand)) return;
            int keepProfile = current;
            using (CspFunctionLibraryDialog d = new CspFunctionLibraryDialog(this, keepProfile, idx))
            {
                d.ShowDialog(this);
            }
            RestoreProfileAfterDialog(keepProfile);
        }

        void RestoreProfileAfterDialog(int keepProfile)
        {
            if (keepProfile < 0 || keepProfile >= working.Count) keepProfile = current;
            if (keepProfile < 0 || keepProfile >= working.Count) return;
            current = keepProfile;
            RefreshProfileList();
            LoadProfile(keepProfile);
        }

        void CheckShortcutConflicts()
        {
            Commit();
            int count;
            string report = CspConflictChecker.Check(working, out count);
            MessageBox.Show(report, L10n.T("msg.conflictTitle"), MessageBoxButtons.OK,
                count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        public List<Profile> GetWorkingProfilesForDialog()
        {
            Commit();
            return working;
        }

        public bool SaveWorkingConfig(out string error)
        {
            error = "";
            Config c;
            if (!BuildConfig(out c, false)) { error = L10n.T("msg.validationFailed"); return false; }
            try { c.Save(jsonPath); }
            catch (Exception ex) { error = ex.Message; return false; }
            app.ApplyConfig(c);
            StartupMgr.Set(startupChk.Checked);
            return true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!app.Exiting)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            base.OnFormClosing(e);
        }
    }

    public class AutoActionDialog : Form
    {
        SettingsForm owner;
        ListBox list;
        CheckBox wheelChk;
        Label info;

        class Entry
        {
            public CspWorkspace.AutoAction Action;
            public string Shortcut;
            public string Wheel;
            public override string ToString()
            {
                return L10n.F("aa.itemFormat", Action.Name, string.IsNullOrEmpty(Shortcut) ? L10n.T("common.notSet") : Shortcut) +
                       (string.IsNullOrEmpty(Wheel) ? "" : L10n.F("aa.itemWheel", Wheel));
            }
        }

        public AutoActionDialog(SettingsForm owner)
        {
            this.owner = owner;
            Text = L10n.T("aa.title");
            ClientSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            Label lbl = new Label();
            lbl.Text = L10n.T("aa.prompt");
            lbl.SetBounds(20, 12, 720, 22);
            Controls.Add(lbl);

            list = new ListBox();
            list.SetBounds(20, 40, 720, 330);
            list.SelectionMode = SelectionMode.MultiExtended;
            list.HorizontalScrollbar = true;
            list.IntegralHeight = false;
            Controls.Add(list);

            wheelChk = new CheckBox();
            wheelChk.Text = L10n.T("aa.putInWheel");
            wheelChk.Checked = true;
            wheelChk.SetBounds(20, 380, 500, 24);
            Controls.Add(wheelChk);

            info = new Label();
            info.SetBounds(20, 410, 720, 42);
            info.ForeColor = Color.DimGray;
            Controls.Add(info);

            Button applyBtn = new Button();
            applyBtn.Text = L10n.T("aa.btnApply");
            applyBtn.SetBounds(20, 468, 200, 32);
            applyBtn.Click += delegate { ApplySelected(); };
            Controls.Add(applyBtn);

            Button refreshBtn = new Button();
            refreshBtn.Text = L10n.T("common.refresh");
            refreshBtn.SetBounds(230, 468, 80, 32);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button closeBtn = new Button();
            closeBtn.Text = L10n.T("common.close");
            closeBtn.SetBounds(660, 468, 80, 32);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);

            ReloadList();
        }

        void ReloadList()
        {
            list.Items.Clear();
            string err;
            List<CspWorkspace.AutoAction> acts = CspWorkspace.ListAutoActions(null, out err);
            string file, wsName, err2;
            List<CspWorkspace.Row> rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out err2);
            Dictionary<string, string> shortcutMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (CspWorkspace.Row r in rows)
            {
                if (string.IsNullOrEmpty(r.Command)) continue;
                if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                if (!shortcutMap.ContainsKey(r.Command)) shortcutMap[r.Command] = CspWorkspace.ComboText(r.Key, r.Mod);
            }
            List<Profile> profiles = owner.GetWorkingProfilesForDialog();
            List<Entry> entries = new List<Entry>();
            foreach (CspWorkspace.AutoAction a in acts)
            {
                Entry e = new Entry();
                e.Action = a;
                string sc;
                shortcutMap.TryGetValue(a.Uuid, out sc);
                e.Shortcut = sc ?? "";
                foreach (Profile p in profiles)
                {
                    foreach (Item it in p.Items)
                    {
                        if (it.CspCommand == a.Uuid) { e.Wheel = p.Name + " / " + it.Label; break; }
                    }
                    if (!string.IsNullOrEmpty(e.Wheel)) break;
                }
                entries.Add(e);
            }
            entries.Sort(delegate(Entry x, Entry y)
            {
                int a1 = string.IsNullOrEmpty(x.Shortcut) ? 0 : 1;
                int a2 = string.IsNullOrEmpty(y.Shortcut) ? 0 : 1;
                if (a1 != a2) return a1 - a2;
                return string.Compare(x.Action.Name, y.Action.Name, StringComparison.CurrentCulture);
            });
            foreach (Entry e in entries) list.Items.Add(e);
            info.Text = L10n.F("aa.info", wsName, file, acts.Count);
        }

        void ApplySelected()
        {
            if (list.SelectedItems.Count == 0)
            {
                MessageBox.Show(L10n.T("aa.selectFirst"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show(L10n.T("aa.cspRunning"), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<Profile> profiles = owner.GetWorkingProfilesForDialog();
            HashSet<string> extra = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> lines = new List<string>();
            int done = 0;
            foreach (object o in list.SelectedItems)
            {
                Entry e = o as Entry;
                if (e == null) continue;
                string combo, key;
                int mod;
                if (!CspWorkspace.FindFreeCombo(profiles, extra, null, out combo, out key, out mod))
                {
                    lines.Add(L10n.F("aa.noFreeCombo", e.Action.Name));
                    continue;
                }
                string msg;
                if (!CspWorkspace.SetCommandShortcut(e.Action.Uuid, "advancedcommand", combo, null, out msg))
                {
                    lines.Add(e.Action.Name + "：" + msg);
                    continue;
                }
                extra.Add(key.ToUpperInvariant() + "|" + mod);
                bool inWheel = false;
                foreach (Profile p in profiles)
                {
                    foreach (Item it in p.Items)
                    {
                        if (it.CspCommand == e.Action.Uuid)
                        {
                            it.Combo = combo;
                            it.CspShortcut = key + "|" + mod;
                            inWheel = true;
                        }
                    }
                }
                if (!inWheel && wheelChk.Checked)
                {
                    foreach (Profile p in profiles)
                    {
                        foreach (Item it in p.Items)
                        {
                            if (string.IsNullOrEmpty(it.Label) && string.IsNullOrEmpty(it.Combo))
                            {
                                it.Label = e.Action.Name;
                                it.Combo = combo;
                                it.CspCommand = e.Action.Uuid;
                                it.CspType = "advancedcommand";
                                it.CspShortcut = key + "|" + mod;
                                inWheel = true;
                                break;
                            }
                        }
                        if (inWheel) break;
                    }
                }
                lines.Add(e.Action.Name + " → " + combo + (inWheel ? L10n.T("aa.inWheel") : L10n.T("aa.cspOnly")));
                done++;
            }
            if (done > 0)
            {
                string err;
                if (!owner.SaveWorkingConfig(out err)) lines.Add(L10n.F("aa.saveFailed", err));
            }
            MessageBox.Show(L10n.F("aa.done", done, string.Join("\n", lines.ToArray())), L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            ReloadList();
        }
    }

    public class TrayApp : ApplicationContext
    {
        Config cfg;
        RadialForm form;
        SettingsForm settings;
        List<HotkeyWindow> hks = new List<HotkeyWindow>();
        System.Windows.Forms.Timer poll;
        NotifyIcon tray;
        bool exiting;
        int active = -1;
        bool hotkeyActive;
        int activeMods, activeVk, pressTick;
        KeyRingHook ringHook = new KeyRingHook();
        string jsonPath, iniPath;

        public bool Exiting { get { return exiting; } }
        public Config CurrentConfig { get { return cfg; } }

        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);

        string ForegroundApp()
        {
            try
            {
                uint fpid;
                GetWindowThreadProcessId(GetForegroundWindow(), out fpid);
                using (Process p = Process.GetProcessById((int)fpid))
                    return p.ProcessName;
            }
            catch { return ""; }
        }

        public TrayApp(bool openSettings, EventWaitHandle showEvent)
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            jsonPath = Path.Combine(dir, "PenRadial.json");
            iniPath = Path.Combine(dir, "PenRadial.ini");
            L10n.Initialize("");
            cfg = Config.Load(jsonPath, iniPath);
            L10n.Initialize(cfg.Language);

            ringHook.OnDirection = delegate(int idx) { HandleRingKey(idx); };
            form = new RadialForm(cfg);
            BuildTray();
            RebuildHotkeys();

            settings = new SettingsForm(this, cfg, jsonPath, iniPath);
            IntPtr unused = settings.Handle;

            poll = new System.Windows.Forms.Timer();
            poll.Interval = 25;
            poll.Tick += OnPoll;
            poll.Start();

            if (showEvent != null)
            {
                Thread waiter = new Thread(delegate()
                {
                    while (true)
                    {
                        try { if (!showEvent.WaitOne(1000)) continue; }
                        catch { return; }
                        try { settings.BeginInvoke((MethodInvoker)delegate { ShowSettings(); }); }
                        catch { }
                    }
                });
                waiter.IsBackground = true;
                waiter.Start();
            }

            if (openSettings) ShowSettings();
        }

        public void ShowSettings()
        {
            settings.ReloadFromConfig();
            if (!settings.Visible) settings.Show();
            if (settings.WindowState == FormWindowState.Minimized) settings.WindowState = FormWindowState.Normal;
            settings.Activate();
            settings.MaybeShowFirstRunTutorial();
        }

        public void PreviewProfile(Profile p)
        {
            form.SetProfile(p);
            form.ShowAt(Cursor.Position);
        }

        public void ShowRadialNow()
        {
            if (cfg.Profiles.Count == 0) return;
            form.SetProfile(cfg.Profiles[0]);
            form.ShowAt(Cursor.Position);
        }

        ToolStripItem miSettings, miShow, miReload, miFolder, miWheelUpdates, miAuthorGithub, miExit;
        ToolStripMenuItem miSwitchPreset;

        void BuildTray()
        {
            tray = new NotifyIcon();
            tray.Icon = SystemIcons.Application;
            tray.Visible = true;
            ContextMenuStrip menu = new ContextMenuStrip();
            miSettings = menu.Items.Add("", null, delegate { ShowSettings(); });
            miShow = menu.Items.Add("", null, delegate { ShowRadialNow(); });
            miSwitchPreset = new ToolStripMenuItem("");
            menu.Items.Add(miSwitchPreset);
            miReload = menu.Items.Add("", null, delegate { ReloadFromDisk(); });
            miFolder = menu.Items.Add("", null, delegate { try { Process.Start("explorer.exe", "/select,\"" + jsonPath + "\""); } catch { } });
            menu.Items.Add(new ToolStripSeparator());
            miWheelUpdates = menu.Items.Add("", null, delegate { try { ProcessStartInfo psi = new ProcessStartInfo("https://github.com/wsmswjy/waijiang-magic-wheel"); psi.UseShellExecute = true; Process.Start(psi); } catch { } });
            miAuthorGithub = menu.Items.Add("", null, delegate { try { ProcessStartInfo psi = new ProcessStartInfo("https://github.com/wsmswjy"); psi.UseShellExecute = true; Process.Start(psi); } catch { } });
            menu.Items.Add(new ToolStripSeparator());
            miExit = menu.Items.Add("", null, delegate { ExitApp(); });
            tray.ContextMenuStrip = menu;
            tray.DoubleClick += delegate { ShowRadialNow(); };
            RefreshTrayLanguage();
            L10n.LanguageChanged += OnTrayLanguageChanged;
        }

        void OnTrayLanguageChanged(object sender, EventArgs e)
        {
            if (settings != null && !settings.IsDisposed && settings.InvokeRequired)
            {
                try { settings.BeginInvoke((MethodInvoker)delegate { RefreshTrayLanguage(); }); }
                catch { }
                return;
            }
            RefreshTrayLanguage();
        }

        void RefreshTrayLanguage()
        {
            if (tray != null)
            {
                string t = L10n.T("app.name");
                if (t.Length > 63) t = t.Substring(0, 63);
                tray.Text = t;
            }
            if (miSettings != null) miSettings.Text = L10n.T("tray.settings");
            if (miShow != null) miShow.Text = L10n.T("tray.showAtCursor");
            if (miSwitchPreset != null)
            {
                miSwitchPreset.Text = L10n.T("preset.trayMenu");
                RebuildPresetMenu();
            }
            if (miReload != null) miReload.Text = L10n.T("tray.reloadConfig");
            if (miFolder != null) miFolder.Text = L10n.T("tray.openConfigFolder");
            if (miWheelUpdates != null) miWheelUpdates.Text = L10n.T("tray.wheelUpdates");
            if (miAuthorGithub != null) miAuthorGithub.Text = L10n.T("tray.authorGithub");
            if (miExit != null) miExit.Text = L10n.T("tray.exit");
            if (form != null && !form.IsDisposed) form.Invalidate();
        }

        void ReloadFromDisk()
        {
            ApplyConfig(Config.Load(jsonPath, iniPath));
        }

        void RebuildPresetMenu()
        {
            if (miSwitchPreset == null || cfg == null) return;
            cfg.Normalize();
            miSwitchPreset.DropDownItems.Clear();
            for (int i = 0; i < cfg.Presets.Count; i++)
            {
                int idx = i;
                ToolStripMenuItem item = new ToolStripMenuItem(cfg.Presets[i].Name);
                item.Checked = (i == cfg.ActivePreset);
                item.Click += delegate { SwitchPresetImmediate(idx); };
                miSwitchPreset.DropDownItems.Add(item);
            }
        }

        void SwitchPresetImmediate(int idx)
        {
            if (cfg == null) return;
            if (!cfg.SwitchPreset(idx)) return;
            try { cfg.Save(jsonPath); } catch { }
            ApplyConfig(cfg);
        }

        public void ApplyConfig(Config c)
        {
            cfg = c;
            cfg.Normalize();
            L10n.ApplyConfigured(cfg.Language, true);
            RebuildHotkeys();
            RebuildPresetMenu();
            form.UpdateConfig(cfg);
            if (settings != null) settings.ReloadFromConfig();
        }

        void RebuildHotkeys()
        {
            foreach (HotkeyWindow h in hks) { try { h.DisposeHotkey(); } catch { } }
            hks.Clear();
            List<string> failed = new List<string>();
            for (int i = 0; i < cfg.Profiles.Count; i++)
            {
                Profile p = cfg.Profiles[i];
                int m, v;
                if (!ComboParser.Parse(p.Hotkey, out m, out v)) continue;
                int idx = i;
                 HotkeyWindow hk = new HotkeyWindow(i + 1, m, v);
                hk.Pressed += delegate { OnHotkey(idx, m, v); };
                hks.Add(hk);
                if (!hk.Ok) failed.Add(p.Hotkey);
                if (v == 0xC0)
                {
                    int alias = -1;
                    if (m == 0) alias = 4;
                    else if (m == 4) alias = 0;
                    if (alias >= 0)
                    {
                        HotkeyWindow hk2 = new HotkeyWindow(1000 + i, alias, 0xC0);
                        hk2.Pressed += delegate { OnHotkey(idx, alias, 0xC0); };
                        hks.Add(hk2);
                    }
                }
            }
            if (failed.Count > 0 && tray != null)
            {
                tray.ShowBalloonTip(4000, L10n.T("app.name"), L10n.F("tray.hotkeyFailed", string.Join(L10n.T("common.listSep"), failed.ToArray())), ToolTipIcon.Warning);
            }
        }

        void OnHotkey(int i, int mods, int vk)
        {
            if (cfg.Profiles.Count == 0) return;
            if (cfg.Apps.Count > 0)
            {
                string fg = ForegroundApp();
                bool allowed = string.Equals(fg, Process.GetCurrentProcess().ProcessName, StringComparison.OrdinalIgnoreCase);
                if (!allowed)
                {
                    foreach (string a in cfg.Apps)
                    {
                        string an = a.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? a.Substring(0, a.Length - 4) : a;
                        if (an.Equals(fg, StringComparison.OrdinalIgnoreCase)) { allowed = true; break; }
                    }
                }
                if (!allowed)
                {
                    // RegisterHotKey already consumed the key. Replay it so typing
                    // in non-whitelisted apps is not broken by a wheel hotkey.
                    ReplayHotkey(mods, vk);
                    return;
                }
            }
            if (hotkeyActive) return;
            hotkeyActive = true;
            if (form.Visible)
            {
                if (active == i && cfg.ToggleMode) { form.HideMenu(); active = -1; return; }
                if (active == i) return;
                form.HideMenu();
            }
            active = i;
            activeMods = mods;
            activeVk = vk;
            pressTick = Environment.TickCount;
            form.SetProfile(cfg.Profiles[i]);
            form.ShowAt(Cursor.Position);
            EnsureRingHook(true);
        }

        void HandleRingKey(int idx)
        {
            try
            {
                form.BeginInvoke((MethodInvoker)delegate { ExecuteSectorIndex(idx); });
            }
            catch { }
        }

        void ExecuteSectorIndex(int idx)
        {
            Logger.Write("ring key idx=" + idx + " active=" + active + " visible=" + form.Visible);
            if (active < 0 || active >= cfg.Profiles.Count) return;
            if (!form.Visible) return;
            form.ExecuteSector(idx);
            EnsureRingHook(false);
        }

        void EnsureRingHook(bool on)
        {
            if (on)
            {
                ringHook.HotkeyVk = active >= 0 ? activeVk : 0;
                if (!ringHook.Installed) ringHook.Install();
            }
            else
            {
                ringHook.HotkeyVk = 0;
                if (ringHook.Installed) ringHook.Uninstall();
            }
        }

        bool Down(int vk) { return (HotkeyWindow.GetAsyncKeyState(vk) & 0x8000) != 0; }

        bool HotkeyDown()
        {
            if (active < 0 || activeVk == 0) return false;
            if ((activeMods & 2) != 0 && !Down(0x11)) return false;
            if ((activeMods & 1) != 0 && !Down(0x12)) return false;
            if ((activeMods & 4) != 0 && !Down(0x10)) return false;
            if ((activeMods & 8) != 0 && !Down(0x5B)) return false;
            if (!Down(activeVk)) return false;
            return true;
        }

        void OnPoll(object sender, EventArgs e)
        {
            EnsureRingHook(form.Visible);
            bool down = HotkeyDown();
            if (hotkeyActive && !down)
            {
                hotkeyActive = false;
                if (cfg.ToggleMode) return;
                if (form.Visible)
                {
                    if (form.ActiveIndex >= 0)
                    {
                        form.ExecuteActive();
                    }
                    else
                    {
                        int elapsed = unchecked(Environment.TickCount - pressTick);
                        form.HideMenu();
                        if (elapsed >= 0 && elapsed < 200)
                        {
                            ReplayHotkey(activeMods, activeVk);
                        }
                    }
                }
                return;
            }
            if (!form.Visible) return;
            form.UpdateActiveFromCursor();
            if (Down(0x1B)) form.HideMenu();
        }

        void ReplayHotkey(int mods, int vk)
        {
            if (vk == 0) return;
            EnsureRingHook(false);
            Logger.Write("replay hotkey mods=" + mods + " vk=" + vk);
            foreach (HotkeyWindow h in hks) { try { h.DisposeHotkey(); } catch { } }
            hks.Clear();
            try
            {
                KeySender.SendRespectHeld(mods, vk);
            }
            finally
            {
                RebuildHotkeys();
            }
        }

        public void ExitApp()
        {
            exiting = true;
            try { poll.Stop(); } catch { }
            try { ringHook.Uninstall(); } catch { }
            foreach (HotkeyWindow h in hks) { try { h.DisposeHotkey(); } catch { } }
            try { form.HideMenu(); form.Dispose(); } catch { }
            try { settings.Dispose(); } catch { }
            L10n.LanguageChanged -= OnTrayLanguageChanged;
            if (tray != null) { tray.Visible = false; tray.Dispose(); }
            ExitThread();
        }
    }

    static class Program
    {
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            bool trayMode = false;
            foreach (string a in args)
            {
                if (string.Equals(a, "--tray", StringComparison.OrdinalIgnoreCase)) trayMode = true;
            }

            bool createdNew;
            Mutex mutex = new Mutex(true, "WaijiangMagicWheel_SingleInstance", out createdNew);
            if (!createdNew)
            {
                try
                {
                    EventWaitHandle ev;
                    if (EventWaitHandle.TryOpenExisting("WaijiangMagicWheel_ShowEvent", out ev)) ev.Set();
                }
                catch { }
                GC.KeepAlive(mutex);
                return;
            }

            EventWaitHandle showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "WaijiangMagicWheel_ShowEvent");

            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            SkinFonts.Initialize();
            TutorialService.Initialize();
            try
            {
                Application.Run(new TrayApp(!trayMode, showEvent));
            }
            finally
            {
                SkinFonts.Shutdown();
                GC.KeepAlive(mutex);
            }
        }
    }
}
