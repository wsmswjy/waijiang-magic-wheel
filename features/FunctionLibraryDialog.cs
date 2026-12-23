using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PenRadial
{
    // CSP 功能库：把 CSP 的自定义动作 / 工具 / 菜单命令手工放进圆盘。
    public class CspFunctionLibraryDialog : Form
    {
        SettingsForm owner;
        ComboBox typeFilter;
        ListBox list;
        CheckBox wheelChk;
        Label info;
        List<Entry> allEntries = new List<Entry>();
        int targetProfileIndex = -1;
        int targetItemIndex = -1;

        class Entry
        {
            public CspFunction Func;
            public bool HasShortcut;
            public string Shortcut;
            public string Key;
            public int Mod;
            public string Wheel;

            public override string ToString()
            {
                string sc = (HasShortcut && !string.IsNullOrEmpty(Shortcut)) ? Shortcut : "未设置";
                string wheel = string.IsNullOrEmpty(Wheel) ? "未绑定" : Wheel;
                return "[" + CspFunctionLibraryDialog.KindLabel(Func.Kind) + "] " + Func.Name +
                       "    快捷键: " + sc + "    圆盘: " + wheel;
            }
        }

        class ApplyInfo
        {
            public CspFunction Func;
            public string Wheel;
            public bool Bound;
            public bool HasShortcut;
            public string Key;
            public int Mod;
            public string ShortcutText;
        }

        public CspFunctionLibraryDialog(SettingsForm owner) : this(owner, -1, -1)
        {
        }

        public CspFunctionLibraryDialog(SettingsForm owner, int targetProfileIndex, int targetItemIndex)
        {
            this.owner = owner;
            this.targetProfileIndex = targetProfileIndex;
            this.targetItemIndex = targetItemIndex;
            bool targetMode = IsTargetMode();
            Text = targetMode ? "选择 CSP 功能（填入空扇区）" : "CSP 功能库";
            ClientSize = new Size(780, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            Label filterLabel = new Label();
            filterLabel.Text = "类型：";
            filterLabel.SetBounds(20, 14, 44, 22);
            Controls.Add(filterLabel);

            typeFilter = SkinFields.MakeComboBox(this, 66, 10, 170, 26);
            typeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            typeFilter.Items.Add("全部");
            typeFilter.Items.Add("自动动作");
            typeFilter.Items.Add("工具");
            typeFilter.Items.Add("菜单命令");
            typeFilter.SelectedIndex = 0;

            Label multiHint = new Label();
            multiHint.Text = targetMode ? "点选一个功能，再点「填入当前扇区」" : "可按住 Ctrl / Shift 多选";
            multiHint.ForeColor = Color.DimGray;
            multiHint.TextAlign = ContentAlignment.MiddleRight;
            multiHint.SetBounds(400, 14, 360, 22);
            Controls.Add(multiHint);

            info = new Label();
            info.SetBounds(20, 44, 740, targetMode ? 52 : 34);
            info.ForeColor = Color.DimGray;
            info.Text = "";
            Controls.Add(info);

            list = SkinFields.MakeListBox(this, 20, targetMode ? 100 : 82, 740, targetMode ? 318 : 336);
            list.SelectionMode = targetMode ? SelectionMode.One : SelectionMode.MultiExtended;
            list.HorizontalScrollbar = true;

            wheelChk = new SkinCheckBox();
            wheelChk.Text = targetMode ? "填入当前空扇区（固定目标）" : "同时放进圆盘（优先使用同名的未绑定扇区，否则用第一个空扇区）";
            wheelChk.Checked = true;
            wheelChk.Enabled = !targetMode;
            wheelChk.SetBounds(20, 428, 740, 24);
            Controls.Add(wheelChk);

            Button applyBtn = new SkinButton();
            applyBtn.Text = targetMode ? "填入当前扇区" : "应用所选功能";
            applyBtn.SetBounds(20, 464, 200, 34);
            applyBtn.Click += delegate { ApplySelected(); };
            Controls.Add(applyBtn);

            Button refreshBtn = new SkinButton();
            refreshBtn.Text = "刷新";
            refreshBtn.SetBounds(230, 464, 90, 34);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button closeBtn = new SkinButton();
            closeBtn.Text = "关闭";
            closeBtn.SetBounds(670, 464, 90, 34);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);

            Label footer = new Label();
            footer.Text = targetMode
                ? "填入当前空扇区：已有快捷键沿用，没有快捷键则生成（生成时先关闭 CSP）。"
                : "已有 CSP 快捷键的功能只放进圆盘，不改 CSP；没有快捷键时才生成新快捷键。";
            footer.ForeColor = Color.DimGray;
            footer.SetBounds(20, 508, 740, 22);
            Controls.Add(footer);

            typeFilter.SelectedIndexChanged += delegate { PopulateList(); };

            TutorialService.Attach(typeFilter, "cspLibrary");
            TutorialService.Attach(list, "cspLibrary");
            TutorialService.Attach(wheelChk, "cspLibrary");
            TutorialService.Attach(multiHint, "cspLibrary");
            TutorialService.Attach(applyBtn, "cspLibrary");
            TutorialService.Attach(refreshBtn, "cspLibrary");
            TutorialService.Attach(closeBtn, "cspLibrary");
            TutorialService.Attach(info, "cspLibrary");
            TutorialService.Attach(footer, "cspLibrary");
            TutorialService.Attach(filterLabel, "cspLibrary");

            ReloadList();
            SkinManager.ApplyToForm(this);
        }

        static string KindLabel(string kind)
        {
            if (string.Equals(kind, "auto", StringComparison.OrdinalIgnoreCase)) return "自动动作";
            if (string.Equals(kind, "tool", StringComparison.OrdinalIgnoreCase)) return "工具";
            if (string.Equals(kind, "menu", StringComparison.OrdinalIgnoreCase)) return "菜单命令";
            return string.IsNullOrEmpty(kind) ? "功能" : kind;
        }

        static int KindRank(string kind)
        {
            if (string.Equals(kind, "auto", StringComparison.OrdinalIgnoreCase)) return 0;
            if (string.Equals(kind, "tool", StringComparison.OrdinalIgnoreCase)) return 1;
            if (string.Equals(kind, "menu", StringComparison.OrdinalIgnoreCase)) return 2;
            return 3;
        }

        bool IsTargetMode()
        {
            return targetProfileIndex >= 0 && targetItemIndex >= 0;
        }

        static bool IsTool(CspFunction f)
        {
            return f != null && string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsEmptyItem(Item it)
        {
            return it != null &&
                   string.IsNullOrEmpty(it.Label) &&
                   string.IsNullOrEmpty(it.Combo) &&
                   string.IsNullOrEmpty(it.CspCommand);
        }

        bool TryGetTargetItem(List<Profile> profiles, out Item item)
        {
            item = null;
            if (!IsTargetMode() || profiles == null || targetProfileIndex >= profiles.Count) return false;
            Profile p = profiles[targetProfileIndex];
            if (p == null || p.Items == null || targetItemIndex >= p.Items.Count) return false;
            item = p.Items[targetItemIndex];
            return item != null;
        }

        static string ToolKeyText(CspWorkspace.ToolRow r)
        {
            if (r == null || string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return "";
            return r.Key;
        }

        static CspWorkspace.ToolRow FindToolRow(List<CspWorkspace.ToolRow> rows, string uuid)
        {
            if (rows == null || string.IsNullOrEmpty(uuid)) return null;
            foreach (CspWorkspace.ToolRow r in rows)
            {
                if (r == null) continue;
                if (string.Equals(r.Uuid, uuid, StringComparison.OrdinalIgnoreCase)) return r;
            }
            return null;
        }

        static CspWorkspace.Row FindMenuShortcut(List<CspWorkspace.Row> rows, string command)
        {
            if (rows == null || string.IsNullOrEmpty(command)) return null;
            CspWorkspace.Row best = null;
            foreach (CspWorkspace.Row r in rows)
            {
                if (r == null) continue;
                if (!string.Equals(r.Command, command, StringComparison.OrdinalIgnoreCase)) continue;
                if (string.IsNullOrEmpty(r.Key) || r.Key.Equals("NULL", StringComparison.OrdinalIgnoreCase)) continue;
                if (best == null || r.Id < best.Id) best = r;
            }
            return best;
        }

        static bool FindWheelBinding(List<Profile> profiles, CspFunction f, out string wheel)
        {
            wheel = "";
            if (profiles == null || f == null) return false;
            bool tool = IsTool(f);
            foreach (Profile p in profiles)
            {
                if (p == null || p.Items == null) continue;
                foreach (Item it in p.Items)
                {
                    if (it == null) continue;
                    bool bound;
                    if (tool)
                    {
                        bound = string.Equals(it.CspType, "tool", StringComparison.OrdinalIgnoreCase) &&
                                !string.IsNullOrEmpty(f.ToolUuid) &&
                                string.Equals(it.CspCommand, f.ToolUuid, StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        bound = !string.IsNullOrEmpty(f.Command) &&
                                string.Equals(it.CspCommand, f.Command, StringComparison.OrdinalIgnoreCase);
                    }
                    if (bound)
                    {
                        wheel = p.Name + " / " + it.Label;
                        return true;
                    }
                }
            }
            return false;
        }

        static bool FindAliasTarget(List<Profile> profiles, CspFunction f, out Profile foundProfile, out Item foundItem)
        {
            foundProfile = null;
            foundItem = null;
            if (profiles == null || f == null || f.Aliases == null) return false;
            HashSet<string> aliasNorms = new HashSet<string>(StringComparer.Ordinal);
            foreach (string a in f.Aliases)
            {
                string na = CspFunctionCatalog.Norm(a);
                if (na.Length > 0) aliasNorms.Add(na);
            }
            if (aliasNorms.Count == 0) return false;
            foreach (Profile p in profiles)
            {
                if (p == null || p.Items == null) continue;
                foreach (Item it in p.Items)
                {
                    if (it == null) continue;
                    if (!string.IsNullOrEmpty(it.CspCommand)) continue;
                    string nl = CspFunctionCatalog.Norm(it.Label);
                    if (nl.Length == 0) continue;
                    if (aliasNorms.Contains(nl))
                    {
                        foundProfile = p;
                        foundItem = it;
                        return true;
                    }
                }
            }
            return false;
        }

        static bool FindEmptyTarget(List<Profile> profiles, out Profile foundProfile, out Item foundItem)
        {
            foundProfile = null;
            foundItem = null;
            if (profiles == null) return false;
            foreach (Profile p in profiles)
            {
                if (p == null || p.Items == null) continue;
                foreach (Item it in p.Items)
                {
                    if (it == null) continue;
                    if (string.IsNullOrEmpty(it.Label) && string.IsNullOrEmpty(it.Combo) && string.IsNullOrEmpty(it.CspCommand))
                    {
                        foundProfile = p;
                        foundItem = it;
                        return true;
                    }
                }
            }
            return false;
        }

        static void BindSectorItem(Item it, CspFunction f, string key, int mod, string combo, bool fillLabel)
        {
            if (fillLabel) it.Label = f.Name;
            it.Combo = combo;
            it.CspCommand = IsTool(f) ? f.ToolUuid : f.Command;
            it.CspType = IsTool(f) ? "tool" : f.Type;
            it.CspShortcut = key + "|" + mod;
        }

        void ReloadList()
        {
            allEntries.Clear();

            string buildErr;
            List<CspFunction> funcs = owner.BuildAllFunctions(out buildErr);
            List<Profile> profiles = owner.GetWorkingProfilesForDialog();

            string file, wsName, rowsErr;
            List<CspWorkspace.Row> rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out rowsErr);

            string file2, wsName2, toolsErr;
            List<CspWorkspace.ToolRow> tools = CspWorkspace.GetCurrentToolRows(null, out file2, out wsName2, out toolsErr);

            int autoCount = 0, toolCount = 0, menuCount = 0;
            if (funcs != null)
            {
                foreach (CspFunction f in funcs)
                {
                    if (f == null) continue;
                    Entry e = new Entry();
                    e.Func = f;

                    if (IsTool(f))
                    {
                        CspWorkspace.ToolRow tr = FindToolRow(tools, f.ToolUuid);
                        string key = ToolKeyText(tr);
                        if (key.Length > 0)
                        {
                            e.HasShortcut = true;
                            e.Key = key;
                            e.Mod = 0;
                            e.Shortcut = key;
                        }
                    }
                    else
                    {
                        CspWorkspace.Row r = FindMenuShortcut(rows, f.Command);
                        if (r != null)
                        {
                            e.HasShortcut = true;
                            e.Key = r.Key;
                            e.Mod = r.Mod;
                            e.Shortcut = CspWorkspace.ComboText(r.Key, r.Mod);
                        }
                    }

                    string wheel;
                    if (FindWheelBinding(profiles, f, out wheel)) e.Wheel = wheel;

                    allEntries.Add(e);
                    if (string.Equals(f.Kind, "auto", StringComparison.OrdinalIgnoreCase)) autoCount++;
                    else if (string.Equals(f.Kind, "tool", StringComparison.OrdinalIgnoreCase)) toolCount++;
                    else if (string.Equals(f.Kind, "menu", StringComparison.OrdinalIgnoreCase)) menuCount++;
                }
            }

            allEntries.Sort(delegate(Entry a, Entry b)
            {
                int ka = KindRank(a.Func.Kind);
                int kb = KindRank(b.Func.Kind);
                if (ka != kb) return ka - kb;
                int c = string.Compare(a.Func.Name, b.Func.Name, StringComparison.CurrentCulture);
                if (c != 0) return c;
                c = string.Compare(CspFunctionCatalog.Norm(a.Func.Name), CspFunctionCatalog.Norm(b.Func.Name), StringComparison.Ordinal);
                if (c != 0) return c;
                return string.Compare(a.Func.Command, b.Func.Command, StringComparison.Ordinal);
            });

            PopulateList();

            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(wsName))
            {
                sb.Append("CSP 工作区：" + wsName + "（" + file + "）");
            }
            else
            {
                sb.Append("CSP 工作区：未读取到（" + (string.IsNullOrEmpty(rowsErr) ? "未知错误" : rowsErr) + "）");
            }
            sb.Append("    共 " + allEntries.Count + " 个功能（自动动作 " + autoCount + "、工具 " + toolCount + "、菜单命令 " + menuCount + "）");
            if (!string.IsNullOrEmpty(buildErr)) sb.Append("\n" + buildErr);
            if (!string.IsNullOrEmpty(rowsErr) && !string.IsNullOrEmpty(wsName)) sb.Append("\n" + rowsErr);
            if (!string.IsNullOrEmpty(toolsErr)) sb.Append("\n" + toolsErr);
            if (IsTargetMode())
            {
                Item targetItem;
                if (TryGetTargetItem(profiles, out targetItem))
                {
                    Profile targetProfile = profiles[targetProfileIndex];
                    sb.Append("\n将填入：" + (string.IsNullOrEmpty(targetProfile.Name) ? "(未命名)" : targetProfile.Name) +
                              " / 第 " + (targetItemIndex + 1) + " 扇区");
                }
                else
                {
                    sb.Append("\n目标扇区不存在，请关闭后重新点击空白扇区。");
                }
            }
            info.Text = sb.ToString();
        }

        string SelectedFilterKind()
        {
            if (typeFilter == null) return null;
            switch (typeFilter.SelectedIndex)
            {
                case 1: return "auto";
                case 2: return "tool";
                case 3: return "menu";
                default: return null;
            }
        }

        void PopulateList()
        {
            if (list == null) return;
            string kind = SelectedFilterKind();
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                foreach (Entry e in allEntries)
                {
                    if (kind != null && !string.Equals(e.Func.Kind, kind, StringComparison.OrdinalIgnoreCase)) continue;
                    list.Items.Add(e);
                }
            }
            finally
            {
                list.EndUpdate();
            }
        }

        void ApplySelected()
        {
            if (list.SelectedIndices.Count == 0)
            {
                MessageBox.Show("请先在列表里选中一个或多个功能。", "CSP 功能库", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<CspFunction> selected = new List<CspFunction>();
            foreach (int idx in list.SelectedIndices)
            {
                Entry e = list.Items[idx] as Entry;
                if (e != null && e.Func != null) selected.Add(e.Func);
            }
            if (selected.Count == 0) return;

            List<Profile> profiles = owner.GetWorkingProfilesForDialog();
            if (IsTargetMode())
            {
                Item targetItem;
                if (!TryGetTargetItem(profiles, out targetItem))
                {
                    MessageBox.Show("找不到要填入的扇区，请关闭后重新点击空白扇区。", "CSP 功能库",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsEmptyItem(targetItem))
                {
                    MessageBox.Show("这个扇区已经有内容了，请关闭后重新点击空白扇区。", "CSP 功能库",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string file, wsName, rowsErr;
            List<CspWorkspace.Row> rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out rowsErr);

            string file2, wsName2, toolsErr;
            List<CspWorkspace.ToolRow> tools = CspWorkspace.GetCurrentToolRows(null, out file2, out wsName2, out toolsErr);

            List<ApplyInfo> items = new List<ApplyInfo>();
            foreach (CspFunction f in selected)
            {
                ApplyInfo ai = new ApplyInfo();
                ai.Func = f;

                string wheel;
                if (FindWheelBinding(profiles, f, out wheel))
                {
                    ai.Bound = true;
                    ai.Wheel = wheel;
                }

                if (IsTool(f))
                {
                    CspWorkspace.ToolRow tr = FindToolRow(tools, f.ToolUuid);
                    string key = ToolKeyText(tr);
                    if (key.Length > 0)
                    {
                        ai.HasShortcut = true;
                        ai.Key = key;
                        ai.Mod = 0;
                        ai.ShortcutText = key;
                    }
                }
                else
                {
                    CspWorkspace.Row r = FindMenuShortcut(rows, f.Command);
                    if (r != null)
                    {
                        ai.HasShortcut = true;
                        ai.Key = r.Key;
                        ai.Mod = r.Mod;
                        ai.ShortcutText = CspWorkspace.ComboText(r.Key, r.Mod);
                    }
                }
                items.Add(ai);
            }

            // 任一选中的功能若当前没有 CSP 快捷键，且 CSP 正在运行，整批都不写。
            bool needWrite = false;
            foreach (ApplyInfo ai in items)
            {
                if (!ai.HasShortcut) { needWrite = true; break; }
            }
            if (needWrite && CspWorkspace.IsCspRunning())
            {
                MessageBox.Show("检测到 CLIP STUDIO PAINT 正在运行。\n所选功能中有还没有 CSP 快捷键的项目，需要先写入 CSP。\n请先在 CSP 里保存文件并关闭 CSP，然后再点「应用所选功能」。\n本次没有写入任何内容。",
                    "CSP 功能库", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (needWrite)
            {
                string backupMsg;
                if (!CspWorkspace.BackupNow(null, out backupMsg))
                {
                    MessageBox.Show("没有写入 CSP：创建备份失败，已取消本次操作。\n" + backupMsg,
                        "CSP 功能库", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            HashSet<string> extraMenu = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> extraTool = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> lines = new List<string>();
            int processed = 0, generated = 0, skipped = 0;
            bool hadError = false;

            foreach (ApplyInfo ai in items)
            {
                CspFunction f = ai.Func;

                if (ai.Bound && !IsTargetMode())
                {
                    lines.Add(f.Name + "：已绑定到圆盘（" + ai.Wheel + "），跳过");
                    skipped++;
                    continue;
                }

                Profile targetProfile = null;
                Item targetItem = null;
                bool fillLabel = false;
                if (IsTargetMode())
                {
                    TryGetTargetItem(profiles, out targetItem);
                    fillLabel = targetItem != null && string.IsNullOrEmpty(targetItem.Label);
                }
                else if (wheelChk.Checked)
                {
                    if (!FindAliasTarget(profiles, f, out targetProfile, out targetItem))
                    {
                        if (!FindEmptyTarget(profiles, out targetProfile, out targetItem))
                        {
                            lines.Add(f.Name + "：没有空扇区，已跳过（未写入 CSP）");
                            skipped++;
                            continue;
                        }
                        fillLabel = true;
                    }
                }

                if (ai.HasShortcut)
                {
                    if (targetItem == null)
                    {
                        lines.Add(f.Name + "：已有 CSP 快捷键 " + ai.ShortcutText + "，但未勾选“同时放进圆盘”，未占用圆盘");
                        skipped++;
                        continue;
                    }
                    string existingCombo = IsTool(f) ? ai.Key : ai.ShortcutText;
                    BindSectorItem(targetItem, f, ai.Key, ai.Mod, existingCombo, fillLabel);
                    processed++;
                    lines.Add(f.Name + " → " + existingCombo + "（已放进圆盘，沿用现有 CSP 快捷键）");
                    continue;
                }

                string combo;
                string key;
                int mod;
                string msg;

                if (IsTool(f))
                {
                    if (!CspWorkspace.FindFreeToolKey(profiles, extraTool, null, out key))
                    {
                        lines.Add(f.Name + "：没有空闲工具快捷键，已跳过");
                        hadError = true;
                        skipped++;
                        continue;
                    }
                    if (!CspWorkspace.SetToolShortcut(f.ToolUuid, key, null, false, out msg))
                    {
                        lines.Add(f.Name + "：" + msg);
                        hadError = true;
                        skipped++;
                        continue;
                    }
                    extraTool.Add(key.ToUpperInvariant());
                    combo = key;
                    mod = 0;
                }
                else
                {
                    if (!CspWorkspace.FindFreeCombo(profiles, extraMenu, null, out combo, out key, out mod))
                    {
                        lines.Add(f.Name + "：没有空闲组合键，已跳过");
                        hadError = true;
                        skipped++;
                        continue;
                    }
                    if (!CspWorkspace.SetCommandShortcut(f.Command, f.Type, combo, null, false, out msg))
                    {
                        lines.Add(f.Name + "：" + msg);
                        hadError = true;
                        skipped++;
                        continue;
                    }
                    extraMenu.Add(key.ToUpperInvariant() + "|" + mod);
                }

                generated++;
                processed++;
                if (targetItem != null)
                {
                    BindSectorItem(targetItem, f, key, mod, combo, fillLabel);
                    lines.Add(f.Name + " → " + combo + "（已写入 CSP 并放进圆盘）");
                }
                else
                {
                    lines.Add(f.Name + " → " + combo + "（已写入 CSP，未占用圆盘）");
                }
            }

            if (processed > 0)
            {
                string saveErr;
                if (!owner.SaveWorkingConfig(out saveErr))
                {
                    lines.Add("保存圆盘设置失败：" + saveErr);
                    hadError = true;
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("已处理 " + processed + " 个功能");
            if (generated > 0) sb.Append("，其中 " + generated + " 个生成了新的 CSP 快捷键");
            sb.Append("。");
            if (skipped > 0) sb.Append("跳过 " + skipped + " 个。");
            if (lines.Count > 0) sb.Append("\n\n" + string.Join("\n", lines.ToArray()));
            if (generated > 0) sb.Append("\n\n请重新打开 CSP（或重新读取工作区）使新快捷键生效。");
            MessageBox.Show(sb.ToString(), "CSP 功能库", MessageBoxButtons.OK,
                hadError ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            if (IsTargetMode() && processed > 0)
            {
                Close();
                return;
            }
            ReloadList();
        }
    }
}
