using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PenRadial
{
    // 显示每个圆盘扇区当前的 CSP 绑定，并允许解除圆盘侧的绑定。
    // 只读写 PenRadial 的圆盘配置，不会修改 CSP 工作区。
    public class CspBindingManagerDialog : Form
    {
        SettingsForm owner;
        ListBox list;
        Label info;

        class Entry
        {
            public int ProfileIndex;
            public string ProfileName;
            public int ItemIndex;
            public string Text;

            public override string ToString()
            {
                return Text;
            }
        }

        public CspBindingManagerDialog(SettingsForm owner)
        {
            this.owner = owner;
            Text = L10n.T("binding.title");
            ClientSize = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            Label lbl = new Label();
            lbl.Text = L10n.T("binding.header");
            lbl.SetBounds(20, 12, 720, 22);
            Controls.Add(lbl);

            list = SkinFields.MakeListBox(this, 20, 40, 720, 330);
            list.SelectionMode = SelectionMode.MultiExtended;
            list.HorizontalScrollbar = true;

            info = new Label();
            info.SetBounds(20, 378, 720, 22);
            info.ForeColor = Color.DimGray;
            Controls.Add(info);

            Button refreshBtn = new SkinButton();
            refreshBtn.Text = L10n.T("common.refresh");
            refreshBtn.SetBounds(20, 410, 80, 32);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button unbindBtn = new SkinButton();
            unbindBtn.Text = L10n.T("binding.btnUnbind");
            unbindBtn.SetBounds(110, 410, 240, 32);
            unbindBtn.Click += delegate { UnbindSelected(); };
            Controls.Add(unbindBtn);

            Button closeBtn = new SkinButton();
            closeBtn.Text = L10n.T("common.close");
            closeBtn.SetBounds(660, 410, 80, 32);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);

            Label note = new Label();
            note.Text = L10n.T("binding.note");
            note.ForeColor = Color.DimGray;
            note.SetBounds(20, 454, 720, 22);
            Controls.Add(note);

            TutorialService.Attach(lbl, "binding");
            TutorialService.Attach(list, "binding");
            TutorialService.Attach(info, "binding");
            TutorialService.Attach(refreshBtn, "binding");
            TutorialService.Attach(unbindBtn, "binding");
            TutorialService.Attach(closeBtn, "binding");
            TutorialService.Attach(note, "binding");

            ReloadList();
            SkinManager.ApplyToForm(this);
        }

        void ReloadList()
        {
            List<Profile> profiles = owner.GetWorkingProfilesForDialog();
            string err;
            List<CspFunction> funcs = owner.BuildAllFunctions(out err);
            int profileCount = 0;
            int sectorCount = 0;

            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                for (int pi = 0; pi < profiles.Count; pi++)
                {
                    Profile p = profiles[pi];
                    if (p == null) continue;
                    profileCount++;
                    string diskName = string.IsNullOrEmpty(p.Name) ? L10n.T("common.unnamed") : p.Name;
                    int count = p.Items == null ? 0 : Math.Min(8, p.Items.Count);
                    for (int ii = 0; ii < count; ii++)
                    {
                        Item it = p.Items[ii];
                        if (it == null) continue;

                        string label = string.IsNullOrEmpty(it.Label) ? L10n.T("common.noLabel") : it.Label;
                        string binding = BindingText(funcs, it);
                        string shortcut = ShortcutText(it.CspShortcut);
                        string text = L10n.F("binding.rowFormat", diskName, ii + 1, label, binding);
                        if (shortcut.Length > 0) text += L10n.F("binding.rowShortcut", shortcut);
                        if (!string.IsNullOrEmpty(it.CspCommand) && !string.IsNullOrEmpty(it.Label))
                        {
                            CspFunction labelFunc = FindFunctionByLabel(funcs, it.Label);
                            if (labelFunc != null && !SameBinding(labelFunc, it))
                                text += L10n.F("binding.rowLabelMismatch", L10n.CommandName(labelFunc));
                        }

                        Entry e = new Entry();
                        e.ProfileIndex = pi;
                        e.ProfileName = p.Name ?? "";
                        e.ItemIndex = ii;
                        e.Text = text;
                        list.Items.Add(e);
                        sectorCount++;
                    }
                }
            }
            finally
            {
                list.EndUpdate();
            }
            info.Text = L10n.F("binding.countInfo", profileCount, sectorCount);
        }

        static string BindingText(List<CspFunction> funcs, Item it)
        {
            if (it == null || string.IsNullOrEmpty(it.CspCommand)) return L10n.T("common.unbound");
            if (funcs != null)
            {
                bool isTool = string.Equals(it.CspType, "tool", StringComparison.OrdinalIgnoreCase);
                foreach (CspFunction f in funcs)
                {
                    if (f == null) continue;
                    bool hit;
                    if (isTool)
                    {
                        hit = string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase) &&
                              string.Equals(f.ToolUuid, it.CspCommand, StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        hit = !string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase) &&
                              string.Equals(f.Command, it.CspCommand, StringComparison.OrdinalIgnoreCase);
                    }
                    if (hit && !string.IsNullOrEmpty(f.Name)) return L10n.CommandName(f);
                }
            }
            return it.CspCommand;
        }

        static bool SameBinding(CspFunction f, Item it)
        {
            if (f == null || it == null) return false;
            if (string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase))
                return string.Equals(it.CspType, "tool", StringComparison.OrdinalIgnoreCase) &&
                       string.Equals(f.ToolUuid, it.CspCommand, StringComparison.OrdinalIgnoreCase);
            return !string.Equals(it.CspType, "tool", StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(f.Command, it.CspCommand, StringComparison.OrdinalIgnoreCase);
        }

        static bool SameFunction(CspFunction a, CspFunction b)
        {
            if (a == null || b == null) return false;
            if (string.Equals(a.Kind, "tool", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(b.Kind, "tool", StringComparison.OrdinalIgnoreCase))
                return string.Equals(a.Kind, "tool", StringComparison.OrdinalIgnoreCase) &&
                       string.Equals(b.Kind, "tool", StringComparison.OrdinalIgnoreCase) &&
                       string.Equals(a.ToolUuid, b.ToolUuid, StringComparison.OrdinalIgnoreCase);
            return string.Equals(a.Command, b.Command, StringComparison.OrdinalIgnoreCase);
        }

        static CspFunction FindFunctionByLabel(List<CspFunction> funcs, string label)
        {
            if (funcs == null) return null;
            string norm = CspFunctionCatalog.Norm(label);
            if (norm.Length == 0) return null;
            CspFunction found = null;
            foreach (CspFunction f in funcs)
            {
                if (f == null) continue;
                bool hit = false;
                if (f.Aliases != null)
                {
                    foreach (string a in f.Aliases)
                    {
                        if (CspFunctionCatalog.Norm(a) == norm) { hit = true; break; }
                    }
                }
                if (!hit)
                {
                    List<string> locNames = L10n.AllLocalizedNames(f);
                    for (int li = 0; li < locNames.Count; li++)
                    {
                        if (CspFunctionCatalog.Norm(locNames[li]) == norm) { hit = true; break; }
                    }
                }
                if (!hit) continue;
                if (found == null) found = f;
                else if (!SameFunction(found, f)) return null;
            }
            return found;
        }

        static string ShortcutText(string cspShortcut)
        {
            if (string.IsNullOrEmpty(cspShortcut)) return "";
            string[] parts = cspShortcut.Split('|');
            if (parts.Length < 2) return cspShortcut;
            int mod;
            if (!int.TryParse(parts[1], out mod)) return cspShortcut;
            string text = CspWorkspace.ComboText(parts[0], mod);
            return string.IsNullOrEmpty(text) ? cspShortcut : text;
        }

        static Profile FindProfile(List<Profile> profiles, Entry e)
        {
            if (profiles == null) return null;
            // 保存后 working 会被整体刷新，因此按“位置 + 名称”重新定位，不持有旧 Item 引用。
            if (e.ProfileIndex >= 0 && e.ProfileIndex < profiles.Count)
            {
                Profile p = profiles[e.ProfileIndex];
                if (p != null && string.Equals(p.Name ?? "", e.ProfileName ?? "", StringComparison.Ordinal)) return p;
            }
            Profile found = null;
            foreach (Profile p in profiles)
            {
                if (p == null) continue;
                if (!string.Equals(p.Name ?? "", e.ProfileName ?? "", StringComparison.Ordinal)) continue;
                if (found != null) return null; // 同名圆盘无法唯一确定
                found = p;
            }
            return found;
        }

        void UnbindSelected()
        {
            List<Entry> selected = new List<Entry>();
            foreach (object o in list.SelectedItems)
            {
                Entry e = o as Entry;
                if (e != null) selected.Add(e);
            }
            if (selected.Count == 0)
            {
                MessageBox.Show(L10n.T("binding.selectFirst"), L10n.T("binding.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string confirm = L10n.F("binding.confirm", selected.Count);
            if (MessageBox.Show(confirm, L10n.T("binding.title"), MessageBoxButtons.OKCancel, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.OK)
                return;

            List<Profile> profiles = owner.GetWorkingProfilesForDialog();
            int done = 0;
            int notFound = 0;
            foreach (Entry e in selected)
            {
                Profile p = FindProfile(profiles, e);
                if (p == null || p.Items == null || e.ItemIndex < 0 || e.ItemIndex >= p.Items.Count)
                {
                    notFound++;
                    continue;
                }
                Item it = p.Items[e.ItemIndex];
                if (it == null)
                {
                    notFound++;
                    continue;
                }
                it.CspCommand = "";
                it.CspType = "";
                it.CspShortcut = "";
                done++;
            }

            string err = "";
            bool saved = true;
            if (done > 0) saved = owner.SaveWorkingConfig(out err);
            ReloadList();

            if (done == 0)
            {
                MessageBox.Show(L10n.T("binding.noneFound"), L10n.T("binding.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!saved)
            {
                MessageBox.Show(L10n.F("binding.saveFailed", done, err), L10n.T("binding.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string msg = L10n.F("binding.done", done);
            if (notFound > 0) msg += L10n.F("binding.notFoundExtra", notFound);
            MessageBox.Show(msg, L10n.T("binding.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
