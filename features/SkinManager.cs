using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PenRadial
{
    public sealed class SkinPalette
    {
        public string Id;
        public string Name { get { return L10n.T("skin." + Id + ".name"); } }
        public string Description { get { return L10n.T("skin." + Id + ".desc"); } }
        public bool IsDark;
        public Color Bg;
        public Color Card;
        public Color Card2;
        public Color Text;
        public Color Sub;
        public Color Accent;
        public Color Accent2;
        public Color Border;
        public Color OnAccent;
    }

    public static class SkinManager
    {
        static readonly List<SkinPalette> Skins = BuildSkins();
        static readonly Dictionary<string, Image> Headers = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);
        static string currentId = "light";
        static string currentFontId = "auto";

        static Color Hex(string s)
        {
            return Color.FromArgb(
                Convert.ToInt32(s.Substring(1, 2), 16),
                Convert.ToInt32(s.Substring(3, 2), 16),
                Convert.ToInt32(s.Substring(5, 2), 16));
        }

        static SkinPalette Build(string id, bool dark,
            string bg, string card, string card2, string text, string sub,
            string accent, string accent2, string border, string onAccent)
        {
            SkinPalette p = new SkinPalette();
            p.Id = id; p.IsDark = dark;
            p.Bg = Hex(bg); p.Card = Hex(card); p.Card2 = Hex(card2);
            p.Text = Hex(text); p.Sub = Hex(sub);
            p.Accent = Hex(accent); p.Accent2 = Hex(accent2);
            p.Border = Hex(border); p.OnAccent = Hex(onAccent);
            return p;
        }

        static List<SkinPalette> BuildSkins()
        {
            List<SkinPalette> list = new List<SkinPalette>();
            list.Add(Build("light", false,
                "#F4F8FD", "#FFFFFF", "#E8F1FC", "#1F2A37", "#64748B",
                "#3B82F6", "#6ED0F5", "#D5E2F1", "#FFFFFF"));
            list.Add(Build("dark", true,
                "#0A0F1D", "#111A2C", "#17243B", "#EAF2FF", "#94A7C6",
                "#5EE7FF", "#A78BFA", "#24324C", "#04131A"));
            list.Add(Build("sketch", false,
                "#F7F0E3", "#FFFCF5", "#F1E5D1", "#3F3A33", "#7D7265",
                "#E07A56", "#84A086", "#E2D4BF", "#FFFFFF"));
            list.Add(Build("gold", true,
                "#0A0A0D", "#141419", "#1C1B21", "#F3EEE5", "#A69E8F",
                "#C8A96A", "#8D7B52", "#2B2930", "#14110B"));
            return list;
        }

        public static IList<SkinPalette> All { get { return Skins; } }

        public static string CurrentId { get { return currentId; } }

        public static string CurrentFontId { get { return currentFontId; } }

        public static SkinPalette Current { get { return Get(currentId); } }

        public static void SetCurrent(string id)
        {
            currentId = NormalizeId(id, true);
        }

        public static void SetFont(string id)
        {
            currentFontId = SkinFonts.NormalizeFontId(id);
        }

        public static SkinPalette Get(string id)
        {
            string norm = NormalizeId(id, true);
            foreach (SkinPalette p in Skins)
            {
                if (string.Equals(p.Id, norm, StringComparison.OrdinalIgnoreCase)) return p;
            }
            return Skins[0];
        }

        public static int IndexOf(string id)
        {
            string norm = NormalizeId(id, true);
            for (int i = 0; i < Skins.Count; i++)
            {
                if (string.Equals(Skins[i].Id, norm, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return 0;
        }

        public static string IdAt(int index)
        {
            if (index < 0 || index >= Skins.Count) return Skins[0].Id;
            return Skins[index].Id;
        }

        public static string NormalizeId(string id, bool legacyLight)
        {
            if (!string.IsNullOrEmpty(id))
            {
                foreach (SkinPalette p in Skins)
                {
                    if (string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase)) return p.Id;
                }
            }
            return legacyLight ? "light" : "dark";
        }

        public static bool IsPrimaryButtonText(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            text = text.Trim();
            if (text == L10n.T("bottom.btnSave") ||
                text == L10n.T("global.btnSyncCsp") ||
                text == L10n.T("global.btnCspLib") ||
                text == L10n.T("lib.btnApply") ||
                text == L10n.T("lib.btnTarget") ||
                text == L10n.T("backup.btnRestore") ||
                text == L10n.T("backup.btnRestoreLatest"))
                return true;
            return false;
        }

        public static Image LoadHeader(string id)
        {
            string sid = NormalizeId(id, true);
            Image cached;
            if (Headers.TryGetValue(sid, out cached)) return cached;
            string path = Path.Combine(Application.StartupPath, "skins", "header-" + sid + ".png");
            if (!File.Exists(path)) return null;
            try
            {
                using (FileStream fs = File.OpenRead(path))
                using (Image src = Image.FromStream(fs))
                {
                    Bitmap copy = new Bitmap(src);
                    Headers[sid] = copy;
                    return copy;
                }
            }
            catch
            {
                return null;
            }
        }

        public static void ApplyToForm(Form form)
        {
            if (form == null) return;
            SkinPalette p = Current;
            form.SuspendLayout();
            try
            {
                form.BackColor = p.Bg;
                form.ForeColor = p.Text;
                foreach (Control c in form.Controls)
                {
                    ApplyControl(c, p);
                }
                SkinFonts.ApplyToForm(form, currentId, currentFontId);
            }
            finally
            {
                form.ResumeLayout(false);
            }
            TryApplyTitleBar(form, p);
            form.Invalidate(true);
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        static void TryApplyTitleBar(Form form, SkinPalette p)
        {
            try
            {
                int dark = p.IsDark ? 1 : 0;
                int hr = DwmSetWindowAttribute(form.Handle, 20, ref dark, 4);
                if (hr != 0) DwmSetWindowAttribute(form.Handle, 19, ref dark, 4);
            }
            catch { }
        }

        static void ComboDrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo == null) return;
            SkinPalette p = SkinManager.Current;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color fill = selected ? p.Accent : p.Card;
            Color fg = selected ? p.OnAccent : p.Text;
            using (SolidBrush b = new SolidBrush(fill))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            string text = "";
            if (e.Index >= 0 && e.Index < combo.Items.Count) text = combo.Items[e.Index].ToString();
            else text = combo.Text;
            TextRenderer.DrawText(e.Graphics, text, combo.Font, e.Bounds, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
            {
                Rectangle r = e.Bounds;
                r.Inflate(-2, -2);
                ControlPaint.DrawFocusRectangle(e.Graphics, r);
            }
        }

        static void ApplyControl(Control c, SkinPalette p)
        {
            if (c == null) return;

            SkinButton sb = c as SkinButton;
            SkinBox field = c as SkinBox;
            if (field != null)
            {
                field.ApplySkin(p);
            }
            else if (c is SkinComboFace)
            {
                c.Invalidate();
            }
            else if (c is SkinEmptyLabel)
            {
                c.ForeColor = p.Sub;
                c.BackColor = (c.Parent is TabPage || c.Parent is Form) ? p.Bg :
                              (c.Parent != null ? c.Parent.BackColor : p.Bg);
                c.Invalidate();
            }
            else if (c is SkinCheckBox)
            {
                c.BackColor = c.Parent != null ? c.Parent.BackColor : p.Bg;
                c.ForeColor = p.Text;
                c.Invalidate();
            }
            else if (c is SkinCardPanel)
            {
                ((SkinCardPanel)c).ApplySkin(p);
                c.ForeColor = p.Text;
            }
            else if (sb != null)
            {
                sb.BackColor = p.Bg;
                sb.ForeColor = p.Text;
                sb.Invalidate();
            }
            else if (c is SkinTrackBar)
            {
                c.BackColor = p.Bg;
                c.ForeColor = p.Text;
                c.Invalidate();
            }
            else if (c is Button)
            {
                StyleButton((Button)c, p);
            }
            else if (c is RadioButton)
            {
                c.ForeColor = p.Text;
                c.BackColor = Color.Transparent;
            }
            else if (c is LinkLabel)
            {
                LinkLabel ll = (LinkLabel)c;
                ll.LinkColor = p.Accent;
                ll.ActiveLinkColor = p.Accent;
                ll.VisitedLinkColor = p.Accent;
                ll.ForeColor = p.Accent;
                ll.BackColor = Color.Transparent;
            }
            else if (c is Label)
            {
                Label label = (Label)c;
                string role = label.Tag as string;
                if (role != "sub" && role != "text")
                {
                    Color fc = label.ForeColor;
                    bool isDim = (fc.R == fc.G && fc.G == fc.B && fc.R > 70 && fc.R < 190);
                    role = isDim ? "sub" : "text";
                    label.Tag = role;
                }
                label.ForeColor = (role == "sub") ? p.Sub : p.Text;
                label.BackColor = (label.BorderStyle != BorderStyle.None) ? p.Card : Color.Transparent;
            }
            else if (c is TextBox)
            {
                TextBox tb = (TextBox)c;
                if (tb.Parent is SkinBox) tb.BorderStyle = BorderStyle.None;
                tb.BackColor = tb.ReadOnly ? p.Card2 : p.Card;
                tb.ForeColor = p.Text;
            }
            else if (c is ComboBox)
            {
                ComboBox combo = (ComboBox)c;
                if (!(combo.Tag is string) || (string)combo.Tag != "skincombo")
                {
                    combo.DrawMode = DrawMode.OwnerDrawFixed;
                    combo.DrawItem += ComboDrawItem;
                    combo.Tag = "skincombo";
                }
                combo.FlatStyle = FlatStyle.Flat;
                combo.ItemHeight = Math.Max(combo.ItemHeight, 18);
                combo.BackColor = p.Card;
                combo.ForeColor = p.Text;
            }
            else if (c is ListBox)
            {
                ListBox lb = (ListBox)c;
                if (lb.Parent is SkinBox)
                {
                    lb.BorderStyle = BorderStyle.None;
                    lb.IntegralHeight = false;
                }
                lb.BackColor = p.Card;
                lb.ForeColor = p.Text;
            }
            else if (c is CheckBox || c is RadioButton)
            {
                c.BackColor = c.Parent != null ? c.Parent.BackColor : p.Bg;
                c.ForeColor = p.Text;
            }
            else if (c is TabControl)
            {
                c.BackColor = p.Bg;
                c.ForeColor = p.Text;
                SkinTabControl stc = c as SkinTabControl;
                if (stc != null) stc.ApplySkin();
            }
            else if (c is Panel)
            {
                c.BackColor = (c.Tag is int) ? p.Card : p.Bg;
                c.ForeColor = p.Text;
            }
            else if (c is GroupBox)
            {
                c.BackColor = p.Bg;
                c.ForeColor = p.Text;
            }
            else if (c is TrackBar)
            {
                c.BackColor = p.Bg;
                c.ForeColor = p.Text;
            }
            else if (c is PictureBox)
            {
                c.BackColor = p.Bg;
            }
            else
            {
                c.ForeColor = p.Text;
            }

            foreach (Control child in c.Controls)
            {
                ApplyControl(child, p);
            }
        }

        static void StyleButton(Button b, SkinPalette p)
        {
            string role = b.Tag as string;
            if (role != "primary" && role != "secondary")
            {
                role = IsPrimaryButtonText(b.Text) ? "primary" : "secondary";
                b.Tag = role;
            }
            bool primary = role == "primary";
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = primary ? p.Accent : p.Border;
            b.BackColor = primary ? p.Accent : p.Card2;
            b.ForeColor = primary ? p.OnAccent : p.Text;
        }

        public static Color Blend(Color a, Color b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            int r = (int)Math.Round(a.R + (b.R - a.R) * t);
            int g = (int)Math.Round(a.G + (b.G - a.G) * t);
            int bl = (int)Math.Round(a.B + (b.B - a.B) * t);
            return Color.FromArgb(255, r, g, bl);
        }

        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Max(1, radius * 2);
            if (r.Width < d) d = Math.Max(1, r.Width);
            if (r.Height < d) d = Math.Max(1, r.Height);
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class SkinButton : Button
    {
        bool hover;
        bool down;

        public SkinButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { down = true; Invalidate(); base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { down = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            SkinPalette p = SkinManager.Current;
            bool primary = SkinManager.IsPrimaryButtonText(Text);
            Color fill = primary ? p.Accent : p.Card2;
            Color fg = primary ? p.OnAccent : p.Text;
            Color border = primary ? p.Accent : p.Border;
            if (!Enabled)
            {
                fill = p.Card;
                fg = p.Sub;
                border = p.Border;
            }
            else
            {
                if (hover) fill = SkinManager.Blend(fill, primary ? Color.White : p.Accent, primary ? 0.12f : 0.10f);
                if (down) fill = SkinManager.Blend(fill, Color.Black, 0.12f);
            }
            Color parent = Parent != null ? Parent.BackColor : p.Bg;
            pevent.Graphics.Clear(parent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = ClientRectangle;
            r.Width -= 1;
            r.Height -= 1;
            using (GraphicsPath path = SkinManager.RoundedPath(r, Math.Min(14, Math.Min(r.Width, r.Height) / 2)))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen pen = new Pen(border, 1f))
            {
                pevent.Graphics.FillPath(b, path);
                pevent.Graphics.DrawPath(pen, path);
            }
            TextRenderer.DrawText(pevent.Graphics, Text, Font, ClientRectangle, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            if (Focused)
            {
                Rectangle fr = r;
                fr.Inflate(-4, -4);
                ControlPaint.DrawFocusRectangle(pevent.Graphics, fr);
            }
        }
    }

    public class SkinTrackBar : Control
    {
        int minimum = 0;
        int maximum = 100;
        int value = 0;
        int tickFrequency = 10;

        public event EventHandler Scroll;

        public SkinTrackBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = true;
        }

        public int Minimum
        {
            get { return minimum; }
            set
            {
                minimum = value;
                if (maximum < minimum) maximum = minimum;
                if (this.value < minimum) SetValue(minimum, false);
                Invalidate();
            }
        }

        public int Maximum
        {
            get { return maximum; }
            set
            {
                maximum = value;
                if (minimum > maximum) minimum = maximum;
                if (this.value > maximum) SetValue(maximum, false);
                Invalidate();
            }
        }

        public int TickFrequency
        {
            get { return tickFrequency; }
            set { tickFrequency = Math.Max(1, value); Invalidate(); }
        }

        public int Value
        {
            get { return value; }
            set { SetValue(value, true); }
        }

        void SetValue(int v, bool notify)
        {
            v = Math.Max(minimum, Math.Min(maximum, v));
            if (v == value) return;
            value = v;
            Invalidate();
            if (notify && Scroll != null) Scroll(this, EventArgs.Empty);
        }

        int Pad { get { return 10; } }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SkinManager.Current.Bg);
            int cy = Height / 2;
            int x0 = Pad;
            int x1 = Width - Pad;
            using (Pen track = new Pen(p.Card2, 6f))
            {
                track.StartCap = LineCap.Round;
                track.EndCap = LineCap.Round;
                g.DrawLine(track, x0, cy, x1, cy);
            }
            double frac = (maximum == minimum) ? 0.0 : (double)(value - minimum) / (double)(maximum - minimum);
            int tx = x0 + (int)Math.Round((x1 - x0) * frac);
            using (Pen fill = new Pen(p.Accent, 6f))
            {
                fill.StartCap = LineCap.Round;
                fill.EndCap = LineCap.Round;
                g.DrawLine(fill, x0, cy, tx, cy);
            }
            using (SolidBrush thumb = new SolidBrush(p.Card))
            using (Pen edge = new Pen(p.Accent, 2f))
            {
                g.FillEllipse(thumb, tx - 7, cy - 7, 14, 14);
                g.DrawEllipse(edge, tx - 7, cy - 7, 14, 14);
            }
            if (!string.IsNullOrEmpty(Text))
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, p.Sub,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Capture = true;
                SetFromX(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left && Capture) SetFromX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            Capture = false;
        }

        void SetFromX(int x)
        {
            int x0 = Pad;
            int x1 = Width - Pad;
            double frac = (double)(x - x0) / (double)Math.Max(1, x1 - x0);
            frac = Math.Max(0.0, Math.Min(1.0, frac));
            int v = minimum + (int)Math.Round((maximum - minimum) * frac);
            Value = v;
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Right || keyData == Keys.Up || keyData == Keys.Down) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int step = Math.Max(1, tickFrequency);
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) { Value = value - step; e.Handled = true; }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) { Value = value + step; e.Handled = true; }
            else if (e.KeyCode == Keys.Home) { Value = minimum; e.Handled = true; }
            else if (e.KeyCode == Keys.End) { Value = maximum; e.Handled = true; }
        }
    }

    public class SkinTabControl : TabControl
    {
        public SkinTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(124, 32);
            Padding = new Point(12, 4);
            Appearance = TabAppearance.FlatButtons;
        }

        public void ApplySkin()
        {
            SkinPalette p = SkinManager.Current;
            BackColor = p.Bg;
            ForeColor = p.Text;
            Invalidate();
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Graphics g = e.Graphics;
            g.Clear(p.Bg);
            base.OnPaint(e);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int header = DisplayRectangle.Top;
            if (header < 4) header = ItemSize.Height + Padding.Y * 2;
            using (SolidBrush bg = new SolidBrush(p.Bg))
            {
                g.FillRectangle(bg, 0, 0, Width, header);
            }

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                Rectangle pill = new Rectangle(r.X + 3, r.Y + Math.Max(1, (r.Height - 26) / 2), r.Width - 6, Math.Min(26, r.Height - 2));
                bool selected = (i == SelectedIndex);
                Color fill = selected ? p.Accent : p.Card2;
                Color fg = selected ? p.OnAccent : p.Sub;
                using (GraphicsPath path = SkinManager.RoundedPath(pill, 12))
                using (SolidBrush b = new SolidBrush(fill))
                using (Pen pen = new Pen(selected ? p.Accent : p.Border, 1f))
                {
                    g.FillPath(b, path);
                    g.DrawPath(pen, path);
                }
                if (selected)
                {
                    using (Font f = new Font(Font, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(g, TabPages[i].Text, f, pill, fg,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    }
                }
                else
                {
                    TextRenderer.DrawText(g, TabPages[i].Text, Font, pill, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }

            using (Pen line = new Pen(p.Border, 1f))
            {
                g.DrawLine(line, 0, header - 1, Width, header - 1);
                Rectangle dr = DisplayRectangle;
                using (GraphicsPath frame = SkinManager.RoundedPath(
                    new Rectangle(dr.X - 1, dr.Y - 1, dr.Width + 1, dr.Height + 1), 14))
                {
                    g.DrawPath(line, frame);
                }
            }
        }
    }
}
