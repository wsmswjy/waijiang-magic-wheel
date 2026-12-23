using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PenRadial
{
    // Builds the rounded input controls used throughout the settings window and
    // its dialogs. The native TextBox/ComboBox/ListBox stays in place so existing
    // code keeps working; only its frame is drawn by a small rounded host.
    public static class SkinFields
    {
        public static TextBox MakeTextBox(Control parent, int x, int y, int w, int h)
        {
            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.None;
            tb.AutoSize = false;
            SkinBox box = new SkinBox(tb, 8, 1);
            box.SetBounds(x, y, w, h);
            parent.Controls.Add(box);
            box.Relayout();
            return tb;
        }

        public static ComboBox MakeComboBox(Control parent, int x, int y, int w, int h)
        {
            ComboBox combo = new ComboBox();
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            // Native ComboBox height is tied to its font/item height; give the
            // rounded frame one extra pixel so the inset native control fits.
            SkinBox box = new SkinBox(combo, 8, 1);
            box.SetBounds(x, y, w, h + 1);
            parent.Controls.Add(box);
            box.Relayout();

            SkinComboFace face = new SkinComboFace(combo);
            box.AttachOverlay(face);
            return combo;
        }

        public static ListBox MakeListBox(Control parent, int x, int y, int w, int h)
        {
            ListBox list = new ListBox();
            list.BorderStyle = BorderStyle.None;
            list.IntegralHeight = false;
            SkinBox box = new SkinBox(list, 10, 2);
            box.SetBounds(x, y, w, h);
            parent.Controls.Add(box);
            box.Relayout();
            return list;
        }
    }

    // A rounded frame that hosts exactly one native control. The outside corners
    // are painted with the parent's colour, so the result is a clean rounded card
    // on both light and dark skins.
    public class SkinBox : Panel
    {
        Control inner;
        Control overlay;
        bool layingOut;

        public int Radius { get; private set; }
        public int InnerPadding { get; private set; }
        public Control InnerControl { get { return inner; } }

        public SkinBox(Control innerControl, int radius, int padding)
        {
            if (innerControl == null) throw new ArgumentNullException("innerControl");
            inner = innerControl;
            Radius = Math.Max(2, radius);
            InnerPadding = Math.Max(0, padding);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;

            inner.Enter += delegate { Invalidate(); if (overlay != null) overlay.Invalidate(); };
            inner.Leave += delegate { Invalidate(); if (overlay != null) overlay.Invalidate(); };
            inner.EnabledChanged += delegate { Invalidate(); if (overlay != null) overlay.Invalidate(); };
            inner.GotFocus += delegate { Invalidate(); if (overlay != null) overlay.Invalidate(); };
            inner.LostFocus += delegate { Invalidate(); if (overlay != null) overlay.Invalidate(); };
            MouseDown += delegate
            {
                if (inner.CanFocus) inner.Focus();
            };
            Controls.Add(inner);
        }

        public void AttachOverlay(Control overlayControl)
        {
            if (overlayControl == null) return;
            overlay = overlayControl;
            overlay.TabStop = false;
            Controls.Add(overlay);
            overlay.BringToFront();
            Relayout();
        }

        public void ApplySkin(SkinPalette p)
        {
            BackColor = OutsideColor(p);
            Invalidate();
        }

        public void Relayout()
        {
            if (inner == null || Width <= 0 || Height <= 0) return;
            if (layingOut) return;
            layingOut = true;
            try
            {
                int w = Math.Max(1, Width - InnerPadding * 2);
                int h = Math.Max(1, Height - InnerPadding * 2);
                inner.SetBounds(InnerPadding, InnerPadding, w, h);
                ApplyRegion(inner);
                if (overlay != null)
                {
                    overlay.SetBounds(InnerPadding, InnerPadding, w, h);
                    ApplyRegion(overlay);
                    overlay.BringToFront();
                }
            }
            finally
            {
                layingOut = false;
            }
        }

        void ApplyRegion(Control c)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            int r = Math.Max(2, Radius - 2);
            using (GraphicsPath path = SkinManager.RoundedPath(new Rectangle(0, 0, c.Width, c.Height), r))
            {
                c.Region = new Region(path);
            }
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Relayout();
        }

        Color OutsideColor(SkinPalette p)
        {
            Control parent = Parent;
            if (parent is SkinCardPanel) return p.Card;
            if (parent is Panel && parent.Tag is int) return p.Card;
            if (parent is TabPage) return p.Bg;
            if (parent is Form) return p.Bg;
            if (parent != null) return parent.BackColor;
            return p.Bg;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Color outside = OutsideColor(p);
            Graphics g = e.Graphics;
            g.Clear(outside);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool disabled = inner == null || !inner.Enabled;
            bool readOnly = inner is TextBox && ((TextBox)inner).ReadOnly;
            Color fill = (disabled || readOnly) ? p.Card2 : p.Card;
            if (inner is ComboBox && disabled) fill = p.Card2;
            if (inner is ListBox && disabled) fill = p.Card2;

            bool focused = inner != null && inner.Focused && inner.Enabled;
            Color border = focused ? p.Accent : p.Border;

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = SkinManager.RoundedPath(r, Radius))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, focused ? 1.6f : 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(OutsideColor(SkinManager.Current));
        }
    }

    // A skin-drawn closed face for a ComboBox. The native ComboBox still owns
    // its drop-down list and keyboard behaviour; this layer just replaces the
    // square system chrome with a rounded, accent-aware face and chevron.
    public class SkinComboFace : Control
    {
        ComboBox combo;
        bool hover;

        public SkinComboFace(ComboBox owner)
        {
            if (owner == null) throw new ArgumentNullException("owner");
            combo = owner;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Cursor = Cursors.Default;
            combo.SelectedIndexChanged += delegate { Invalidate(); };
            combo.TextChanged += delegate { Invalidate(); };
            combo.DropDown += delegate { Invalidate(); };
            combo.DropDownClosed += delegate { Invalidate(); };
            combo.EnabledChanged += delegate { Invalidate(); };
            combo.Enter += delegate { Invalidate(); };
            combo.Leave += delegate { Invalidate(); };
            MouseEnter += delegate { hover = true; Invalidate(); };
            MouseLeave += delegate { hover = false; Invalidate(); };
            MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left || !combo.Enabled) return;
                bool wasOpen = combo.DroppedDown;
                combo.Focus();
                combo.DroppedDown = !wasOpen;
            };
        }

        string DisplayText()
        {
            if (combo.SelectedIndex >= 0 && combo.SelectedIndex < combo.Items.Count)
                return combo.Items[combo.SelectedIndex] == null ? "" : combo.Items[combo.SelectedIndex].ToString();
            return combo.Text ?? "";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(combo.Enabled ? p.Card : p.Card2);

            Color fg = combo.Enabled ? p.Text : p.Sub;
            Rectangle text = new Rectangle(9, 0, Math.Max(0, Width - 34), Height);
            TextRenderer.DrawText(g, DisplayText(), Font, text, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            Color arrow = combo.Enabled ? ((combo.Focused || combo.DroppedDown || hover) ? p.Accent : p.Sub) : p.Sub;
            int cx = Width - 16;
            int cy = Height / 2;
            using (Pen pen = new Pen(arrow, 1.7f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new Point[]
                {
                    new Point(cx - 4, cy - 2),
                    new Point(cx, cy + 2),
                    new Point(cx + 4, cy - 2)
                });
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(combo.Enabled ? SkinManager.Current.Card : SkinManager.Current.Card2);
        }
    }

    public class SkinCheckBox : CheckBox
    {
        const int BoxSize = 18;
        bool hover;

        public SkinCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            MouseEnter += delegate { hover = true; Invalidate(); };
            MouseLeave += delegate { hover = false; Invalidate(); };
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int y = (Height - BoxSize) / 2;
            if (y < 1) y = 1;
            Rectangle box = new Rectangle(2, y, BoxSize, BoxSize);
            Color fill;
            Color border;
            if (!Enabled)
            {
                fill = p.Card2;
                border = p.Border;
            }
            else if (CheckState == CheckState.Indeterminate)
            {
                fill = p.Card;
                border = p.Accent;
            }
            else if (Checked)
            {
                fill = p.Accent;
                border = p.Accent;
            }
            else
            {
                fill = p.Card;
                border = hover || Focused ? p.Accent : p.Border;
            }

            using (GraphicsPath path = SkinManager.RoundedPath(box, 5))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            if (Enabled && Checked && CheckState != CheckState.Indeterminate)
            {
                using (Pen check = new Pen(p.OnAccent, 2.1f))
                {
                    check.StartCap = LineCap.Round;
                    check.EndCap = LineCap.Round;
                    check.LineJoin = LineJoin.Round;
                    g.DrawLines(check, new Point[]
                    {
                        new Point(box.X + 5, box.Y + 9),
                        new Point(box.X + 8, box.Y + 12),
                        new Point(box.X + 13, box.Y + 6)
                    });
                }
            }
            else if (CheckState == CheckState.Indeterminate)
            {
                using (Pen dash = new Pen(p.Accent, 2f))
                {
                    dash.StartCap = LineCap.Round;
                    dash.EndCap = LineCap.Round;
                    g.DrawLine(dash, box.X + 5, box.Y + BoxSize / 2, box.Right - 5, box.Y + BoxSize / 2);
                }
            }

            Color fg = Enabled ? p.Text : p.Sub;
            Rectangle text = new Rectangle(BoxSize + 9, 0, Math.Max(0, Width - BoxSize - 9), Height);
            TextRenderer.DrawText(g, Text, Font, text, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            if (Focused)
            {
                Rectangle fr = new Rectangle(1, Math.Max(0, y - 2), BoxSize + 2, BoxSize + 4);
                ControlPaint.DrawFocusRectangle(g, fr);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(BackColor);
        }
    }

    // Empty-state card used by the backup list. It overlays the list while no
    // backups exist and uses the same rounded frame language as the list itself.
    public class SkinEmptyLabel : Label
    {
        public SkinEmptyLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Tag = "sub";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            SkinPalette p = SkinManager.Current;
            Control parent = Parent;
            Color outside = (parent is TabPage || parent is Form) ? p.Bg :
                            (parent != null ? parent.BackColor : p.Bg);
            Graphics g = e.Graphics;
            g.Clear(outside);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = SkinManager.RoundedPath(r, 10))
            using (SolidBrush brush = new SolidBrush(p.Card))
            using (Pen pen = new Pen(p.Border, 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, new Rectangle(20, 0, Math.Max(0, Width - 40), Height), p.Sub,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(BackColor);
        }
    }

    // Optional rounded card for grouped row backgrounds. Kept separate from
    // SkinBox so it can be used by layouts that want a subtle rounded row.
    public class SkinCardPanel : Panel
    {
        public int Radius { get; private set; }

        public SkinCardPanel()
        {
            Radius = 10;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = SystemColors.Control;
        }

        public void ApplySkin(SkinPalette p)
        {
            BackColor = p.Card;
            ApplyRegion();
            Invalidate();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            ApplyRegion();
        }

        void ApplyRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using (GraphicsPath path = SkinManager.RoundedPath(new Rectangle(0, 0, Width, Height), Radius))
            {
                Region old = Region;
                Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(BackColor);
        }
    }
}
