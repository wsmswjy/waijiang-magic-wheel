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
        ComboBox categoryFilter;
        TextBox searchBox;
        ListBox list;
        CheckBox wheelChk;
        Label info;
        List<Entry> allEntries = new List<Entry>();
        int targetProfileIndex = -1;
        int targetItemIndex = -1;

        class CategoryOption
        {
            public string Canonical;
            public string Display;
            public CategoryOption(string canonical, string display)
            {
                Canonical = canonical;
                Display = display;
            }
            public override string ToString()
            {
                return Display;
            }
        }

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
                string sc = (HasShortcut && !string.IsNullOrEmpty(Shortcut)) ? Shortcut : L10n.T("common.notSet");
                string wheel = string.IsNullOrEmpty(Wheel) ? L10n.T("common.unbound") : Wheel;
                string locCat = L10n.CommandCategory(Func);
                string category = string.IsNullOrEmpty(locCat)
                    ? KindLabel(Func.Kind)
                    : locCat.Replace(" / ", " › ").Replace("/", " › ");
                return L10n.F("lib.entryFormat", category, L10n.CommandName(Func), sc, wheel);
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
            Text = targetMode ? L10n.T("lib.titleTarget") : L10n.T("lib.titleNormal");
            ClientSize = new Size(820, 570);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            Label filterLabel = new Label();
            filterLabel.Text = L10n.T("lib.typeLabel");
            filterLabel.SetBounds(16, 14, 52, 22);
            Controls.Add(filterLabel);

            typeFilter = SkinFields.MakeComboBox(this, 70, 10, 134, 26);
            typeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            typeFilter.Items.Add(L10n.T("lib.typeAll"));
            typeFilter.Items.Add(L10n.T("lib.typeAuto"));
            typeFilter.Items.Add(L10n.T("lib.typeTool"));
            typeFilter.Items.Add(L10n.T("lib.typeMenu"));
            typeFilter.SelectedIndex = 0;

            Label categoryLabel = new Label();
            categoryLabel.Text = L10n.T("lib.catLabel");
            categoryLabel.SetBounds(212, 14, 72, 22);
            Controls.Add(categoryLabel);

            categoryFilter = SkinFields.MakeComboBox(this, 286, 10, 250, 26);
            categoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryFilter.Items.Add(new CategoryOption("", L10n.T("lib.catAll")));
            categoryFilter.SelectedIndex = 0;

            Label searchLabel = new Label();
            searchLabel.Text = L10n.T("lib.searchLabel");
            searchLabel.SetBounds(544, 14, 74, 22);
            Controls.Add(searchLabel);

            searchBox = SkinFields.MakeTextBox(this, 620, 10, 180, 26);
            searchBox.Text = "";

            Label multiHint = new Label();
            multiHint.Text = targetMode ? L10n.T("lib.hintTarget") : L10n.T("lib.hintMulti");
            multiHint.ForeColor = Color.DimGray;
            multiHint.TextAlign = ContentAlignment.MiddleRight;
            multiHint.SetBounds(400, 14, 360, 22);
            multiHint.Visible = false;
            Controls.Add(multiHint);

            info = new Label();
            info.SetBounds(20, 44, 780, targetMode ? 52 : 34);
            info.ForeColor = Color.DimGray;
            info.Text = "";
            Controls.Add(info);

            list = SkinFields.MakeListBox(this, 20, targetMode ? 100 : 82, 780, targetMode ? 318 : 336);
            list.SelectionMode = targetMode ? SelectionMode.One : SelectionMode.MultiExtended;
            list.HorizontalScrollbar = true;

            wheelChk = new SkinCheckBox();
            wheelChk.Text = targetMode ? L10n.T("lib.wheelChkTarget") : L10n.T("lib.wheelChkNormal");
            wheelChk.Checked = true;
            wheelChk.Enabled = !targetMode;
            wheelChk.SetBounds(20, 428, 780, 24);
            Controls.Add(wheelChk);

            Button applyBtn = new SkinButton();
            applyBtn.Text = targetMode ? L10n.T("lib.btnTarget") : L10n.T("lib.btnApply");
            applyBtn.Tag = "primary";
            applyBtn.SetBounds(20, 464, 225, 34);
            applyBtn.Click += delegate { ApplySelected(); };
            Controls.Add(applyBtn);

            Button refreshBtn = new SkinButton();
            refreshBtn.Text = L10n.T("lib.btnRefreshTools");
            refreshBtn.SetBounds(255, 464, 175, 34);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button closeBtn = new SkinButton();
            closeBtn.Text = L10n.T("common.close");
            closeBtn.SetBounds(710, 464, 90, 34);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);

            Label footer = new Label();
            footer.Text = targetMode ? L10n.T("lib.footerTarget") : L10n.T("lib.footerNormal");
            footer.ForeColor = Color.DimGray;
            footer.SetBounds(20, 504, 780, 54);
            Controls.Add(footer);

            typeFilter.SelectedIndexChanged += delegate
            {
                if ((typeFilter.SelectedIndex == 1 || typeFilter.SelectedIndex == 2) && categoryFilter.SelectedIndex != 0)
                    categoryFilter.SelectedIndex = 0;
                PopulateList();
            };
            categoryFilter.SelectedIndexChanged += delegate { PopulateList(); };
            searchBox.TextChanged += delegate { PopulateList(); };

            TutorialService.Attach(typeFilter, "cspLibrary");
            TutorialService.Attach(categoryFilter, "cspLibrary");
            TutorialService.Attach(searchBox, "cspLibrary");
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
            if (string.Equals(kind, "auto", StringComparison.OrdinalIgnoreCase)) return L10n.T("lib.typeAuto");
            if (string.Equals(kind, "tool", StringComparison.OrdinalIgnoreCase)) return L10n.T("lib.typeTool");
            if (string.Equals(kind, "menu", StringComparison.OrdinalIgnoreCase)) return L10n.T("lib.typeMenu");
            return string.IsNullOrEmpty(kind) ? L10n.T("lib.typeFunc") : kind;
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
            if (fillLabel) it.Label = L10n.CommandName(f);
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
                int c = string.Compare(a.Func.Category ?? "", b.Func.Category ?? "", StringComparison.CurrentCulture);
                if (c != 0) return c;
                c = string.Compare(a.Func.Name, b.Func.Name, StringComparison.CurrentCulture);
                if (c != 0) return c;
                c = string.Compare(CspFunctionCatalog.Norm(a.Func.Name), CspFunctionCatalog.Norm(b.Func.Name), StringComparison.Ordinal);
                if (c != 0) return c;
                return string.Compare(a.Func.Command, b.Func.Command, StringComparison.Ordinal);
            });

            RebuildCategoryFilter();
            PopulateList();

            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrEmpty(wsName))
            {
                sb.Append(L10n.F("lib.wsFound", wsName, file));
            }
            else
            {
                sb.Append(L10n.F("lib.wsNotFound", string.IsNullOrEmpty(rowsErr) ? L10n.T("lib.unknownErr") : rowsErr));
            }
            sb.Append(L10n.F("lib.countSummary", allEntries.Count, autoCount, toolCount, menuCount));
            if (!string.IsNullOrEmpty(buildErr)) sb.Append("\n" + buildErr);
            if (!string.IsNullOrEmpty(rowsErr) && !string.IsNullOrEmpty(wsName)) sb.Append("\n" + rowsErr);
            if (!string.IsNullOrEmpty(toolsErr)) sb.Append("\n" + toolsErr);
            if (IsTargetMode())
            {
                Item targetItem;
                if (TryGetTargetItem(profiles, out targetItem))
                {
                    Profile targetProfile = profiles[targetProfileIndex];
                    sb.Append(L10n.F("lib.targetInfo", string.IsNullOrEmpty(targetProfile.Name) ? L10n.T("common.unnamed") : targetProfile.Name, targetItemIndex + 1));
                }
                else
                {
                    sb.Append(L10n.T("lib.targetMissing"));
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

        string SelectedCategoryPath()
        {
            if (categoryFilter == null || categoryFilter.SelectedIndex <= 0) return "";
            CategoryOption opt = categoryFilter.SelectedItem as CategoryOption;
            if (opt != null) return opt.Canonical ?? "";
            return "";
        }

        void RebuildCategoryFilter()
        {
            if (categoryFilter == null) return;
            string previous = SelectedCategoryPath();
            SortedSet<string> paths = new SortedSet<string>(StringComparer.CurrentCulture);
            foreach (Entry e in allEntries)
            {
                if (e == null || e.Func == null) continue;
                if (!string.Equals(e.Func.Kind, "menu", StringComparison.OrdinalIgnoreCase)) continue;
                string category = e.Func.Category;
                if (string.IsNullOrEmpty(category)) continue;
                string[] parts = category.Split('/');
                string path = "";
                foreach (string part in parts)
                {
                    if (string.IsNullOrEmpty(part)) continue;
                    path = path.Length == 0 ? part : path + "/" + part;
                    paths.Add(path);
                }
            }

            categoryFilter.BeginUpdate();
            try
            {
                categoryFilter.Items.Clear();
                categoryFilter.Items.Add(new CategoryOption("", L10n.T("lib.catAll")));
                foreach (string path in paths)
                {
                    string displayPath = L10n.CategoryPathDisplay(path.Replace("/", " / "));
                    categoryFilter.Items.Add(new CategoryOption(path, displayPath));
                }
            }
            finally
            {
                categoryFilter.EndUpdate();
            }

            int selected = 0;
            if (!string.IsNullOrEmpty(previous))
            {
                for (int i = 0; i < categoryFilter.Items.Count; i++)
                {
                    CategoryOption opt = categoryFilter.Items[i] as CategoryOption;
                    if (opt != null && string.Equals(opt.Canonical, previous, StringComparison.Ordinal))
                    {
                        selected = i;
                        break;
                    }
                }
            }
            categoryFilter.SelectedIndex = selected;
        }

        static bool TextContains(string source, string query)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(query)) return false;
            if (source.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0) return true;
            string normalizedSource = CspFunctionCatalog.Norm(source);
            string normalizedQuery = CspFunctionCatalog.Norm(query);
            return normalizedQuery.Length > 0 &&
                   normalizedSource.IndexOf(normalizedQuery, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        bool MatchesSearch(Entry e, string query)
        {
            CspFunction f = e.Func;
            if (TextContains(f.Name, query) || TextContains(L10n.CommandName(f), query) ||
                TextContains(f.Category, query) || TextContains(L10n.CommandCategory(f), query) ||
                TextContains(f.Command, query)) return true;
            if (f.Aliases != null)
            {
                foreach (string alias in f.Aliases)
                {
                    if (TextContains(alias, query)) return true;
                }
            }
            List<string> locNames = L10n.AllLocalizedNames(f);
            for (int i = 0; i < locNames.Count; i++)
            {
                if (TextContains(locNames[i], query)) return true;
            }
            return false;
        }

        void PopulateList()
        {
            if (list == null) return;
            string kind = SelectedFilterKind();
            string category = SelectedCategoryPath();
            string query = searchBox == null ? "" : (searchBox.Text ?? "").Trim();
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                foreach (Entry e in allEntries)
                {
                    if (kind != null && !string.Equals(e.Func.Kind, kind, StringComparison.OrdinalIgnoreCase)) continue;
                    if (category.Length > 0)
                    {
                        if (!string.Equals(e.Func.Kind, "menu", StringComparison.OrdinalIgnoreCase)) continue;
                        string current = e.Func.Category ?? "";
                        if (!string.Equals(current, category, StringComparison.Ordinal) &&
                            !current.StartsWith(category + "/", StringComparison.Ordinal)) continue;
                    }
                    if (query.Length > 0 && !MatchesSearch(e, query)) continue;
                    list.Items.Add(e);
                }
                if (list.Items.Count > 0) list.TopIndex = 0;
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
                MessageBox.Show(L10n.T("lib.selectFirst"), L10n.T("lib.titleNormal"), MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    MessageBox.Show(L10n.T("lib.targetMissingMsg"), L10n.T("lib.titleNormal"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsEmptyItem(targetItem))
                {
                    MessageBox.Show(L10n.T("lib.targetNotEmptyMsg"), L10n.T("lib.titleNormal"),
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
                MessageBox.Show(L10n.T("lib.cspRunning"),
                    L10n.T("lib.titleNormal"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (needWrite)
            {
                string backupMsg;
                if (!CspWorkspace.BackupNow(null, out backupMsg))
                {
                    MessageBox.Show(L10n.F("lib.backupFailed", backupMsg),
                        L10n.T("lib.titleNormal"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    lines.Add(L10n.F("lib.alreadyBound", L10n.CommandName(f), ai.Wheel));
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
                            lines.Add(L10n.F("lib.noEmptySector", L10n.CommandName(f)));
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
                        lines.Add(L10n.F("lib.hasShortcutNotAdded", L10n.CommandName(f), ai.ShortcutText));
                        skipped++;
                        continue;
                    }
                    string existingCombo = IsTool(f) ? ai.Key : ai.ShortcutText;
                    BindSectorItem(targetItem, f, ai.Key, ai.Mod, existingCombo, fillLabel);
                    processed++;
                    lines.Add(L10n.F("lib.reusedShortcut", L10n.CommandName(f), existingCombo));
                    continue;
                }

                string combo;
                string key;
                int mod;
                string msg;

                if (IsTool(f))
                {
                    // CSP 的工具快捷键只能单键；自动挑键只用字母键盘右半边。
                    // 右侧键已被别的工具占用时，先问清楚要替换谁。
                    string choiceErr;
                    CspWorkspace.ToolKeyChoice choice = CspWorkspace.FindRightHandToolKeyChoice(profiles, extraTool, null, out choiceErr);
                    if (choice == null)
                    {
                        lines.Add(L10n.F("lib.noRightKey", L10n.CommandName(f)));
                        hadError = true;
                        skipped++;
                        continue;
                    }
                    key = choice.Key;
                    if (!choice.IsFree)
                    {
                        string prompt = L10n.F("lib.replaceToolPrompt", choice.Key, choice.OwnerText, L10n.CommandName(f));
                        if (MessageBox.Show(prompt, L10n.T("lib.replaceToolTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        {
                            lines.Add(L10n.F("lib.replaceToolSkipped", L10n.CommandName(f), choice.Key, choice.OwnerText));
                            skipped++;
                            continue;
                        }
                    }
                    if (!choice.IsFree)
                    {
                        if (!CspWorkspace.ReplaceToolShortcut(f.ToolUuid, key, choice.OwnerUuids, null, out msg))
                        {
                            lines.Add(f.Name + "：" + msg);
                            hadError = true;
                            skipped++;
                            continue;
                        }
                        lines.Add(L10n.F("lib.replaceToolDone", key, choice.OwnerText, L10n.CommandName(f)));
                    }
                    else
                    {
                        if (!CspWorkspace.SetToolShortcut(f.ToolUuid, key, null, false, out msg))
                        {
                            lines.Add(f.Name + "：" + msg);
                            hadError = true;
                            skipped++;
                            continue;
                        }
                    }
                    extraTool.Add(key.ToUpperInvariant());
                    combo = key;
                    mod = 0;
                }
                else
                {
                    if (!CspWorkspace.FindFreeCombo(profiles, extraMenu, null, out combo, out key, out mod))
                    {
                        lines.Add(L10n.F("lib.noFreeCombo", L10n.CommandName(f)));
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
                    lines.Add(L10n.F("lib.writtenAndBound", L10n.CommandName(f), combo));
                }
                else
                {
                    lines.Add(L10n.F("lib.writtenOnly", L10n.CommandName(f), combo));
                }
            }

            if (processed > 0)
            {
                string saveErr;
                if (!owner.SaveWorkingConfig(out saveErr))
                {
                    lines.Add(L10n.F("lib.saveFailed", saveErr));
                    hadError = true;
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(L10n.F("lib.doneBase", processed));
            if (generated > 0) sb.Append(L10n.F("lib.doneGen", generated));
            sb.Append("。");
            if (skipped > 0) sb.Append(L10n.F("lib.doneSkip", skipped));
            if (lines.Count > 0) sb.Append("\n\n" + string.Join("\n", lines.ToArray()));
            if (generated > 0) sb.Append(L10n.T("lib.doneReopen"));
            MessageBox.Show(sb.ToString(), L10n.T("lib.titleNormal"), MessageBoxButtons.OK,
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
