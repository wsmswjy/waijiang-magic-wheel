using System;
using System.Collections.Generic;
using System.Text;

namespace PenRadial
{
    // 只读检查圆盘扇区快捷键、圆盘热键与当前 CSP 工作区快捷键之间的冲突。
    // 本类只读取 CSP 工作区，不会写入配置或 CSP 工作区。
    public static class CspConflictChecker
    {
        private sealed class Sector
        {
            public string ProfileName;
            public int SectorIndex;
            public string Label;
            public Item Item;
            public string Combo;
            public string Identity;
            public string CspKey;
            public int CspMod;
        }

        private sealed class Group
        {
            public string Key;
            public string DisplayCombo;
            public List<Sector> Sectors = new List<Sector>();
        }

        private sealed class ComboTargets
        {
            public List<CspWorkspace.Row> Menus = new List<CspWorkspace.Row>();
            public List<CspWorkspace.ToolRow> Tools = new List<CspWorkspace.ToolRow>();

            public bool IsAmbiguous
            {
                get { return Menus.Count > 1 || Tools.Count > 1 || (Menus.Count > 0 && Tools.Count > 0); }
            }

            public bool IsUnique
            {
                get { return !IsAmbiguous && (Menus.Count == 1 || Tools.Count == 1); }
            }
        }

        private static readonly string[] ReservedCombos = new string[]
        {
            "Ctrl+Alt+DEL", "Alt+F4", "Alt+Tab", "Ctrl+Shift+Esc",
            "Win+L", "Win+D", "Win+E", "Win+R", "Win+Tab"
        };

        public static string Check(List<Profile> profiles, out int conflictCount)
        {
            conflictCount = 0;
            List<Sector> sectors = CollectSectors(profiles);

            string file = null;
            string wsName = null;
            string rowErr = "";
            string toolErr = "";
            List<CspWorkspace.Row> rows = new List<CspWorkspace.Row>();
            List<CspWorkspace.ToolRow> tools = new List<CspWorkspace.ToolRow>();
            try
            {
                rows = CspWorkspace.GetCurrentRows(null, out file, out wsName, out rowErr);
            }
            catch (Exception ex)
            {
                rows = new List<CspWorkspace.Row>();
                rowErr = ex.Message;
            }
            try
            {
                string toolFile = null;
                string toolWsName = null;
                tools = CspWorkspace.GetCurrentToolRows(null, out toolFile, out toolWsName, out toolErr);
            }
            catch (Exception ex)
            {
                tools = new List<CspWorkspace.ToolRow>();
                toolErr = ex.Message;
            }
            if (rows == null)
            {
                rows = new List<CspWorkspace.Row>();
                if (rowErr == null) rowErr = L10n.T("conflict.emptyRead");
            }
            if (tools == null)
            {
                tools = new List<CspWorkspace.ToolRow>();
                if (toolErr == null) toolErr = L10n.T("conflict.emptyRead");
            }
            if (rowErr == null) rowErr = "";
            if (toolErr == null) toolErr = "";

            List<CspFunction> funcs = BuildFunctions();
            Dictionary<string, string> reserved = BuildReservedMap();

            // 按解析后的 key + 修饰键归并扇区组合键。Win 等在 CSP 中无法转换的组合键
            // 也能通过宽松解析参与重复检查。
            Dictionary<string, Group> byIdentity = new Dictionary<string, Group>(StringComparer.OrdinalIgnoreCase);
            List<Group> identityGroups = new List<Group>();
            foreach (Sector s in sectors) AddToGroup(byIdentity, identityGroups, s.Identity, s);

            // 1. 扇区组合键重复。
            List<string> duplicateLines = new List<string>();
            foreach (Group g in identityGroups)
            {
                if (g.Sectors.Count <= 1) continue;
                duplicateLines.Add(L10n.F("conflict.dupCombo", g.DisplayCombo, DescribeSectors(g.Sectors)));
            }

            // 2. 扇区组合键与圆盘热键相同。
            List<string> hotkeyLines = new List<string>();
            Dictionary<string, List<Profile>> hotkeyMap = new Dictionary<string, List<Profile>>(StringComparer.OrdinalIgnoreCase);
            List<string> hotkeyOrder = new List<string>();
            if (profiles != null)
            {
                foreach (Profile p in profiles)
                {
                    if (p == null) continue;
                    string hotkey = p.Hotkey == null ? "" : p.Hotkey.Trim();
                    if (hotkey.Length == 0) continue;
                    string id = ComboIdentity(hotkey);
                    if (id.Length == 0) continue;
                    List<Profile> hp;
                    if (!hotkeyMap.TryGetValue(id, out hp))
                    {
                        hp = new List<Profile>();
                        hotkeyMap[id] = hp;
                        hotkeyOrder.Add(id);
                    }
                    hp.Add(p);
                }
            }
            foreach (string id in hotkeyOrder)
            {
                Group sg;
                if (!byIdentity.TryGetValue(id, out sg)) continue;
                List<Profile> hp = hotkeyMap[id];
                string hotkeyText = hp[0].Hotkey == null ? "" : hp[0].Hotkey.Trim();
                hotkeyLines.Add(L10n.F("conflict.hotkeyMatch", hotkeyText, DescribeSectors(sg.Sectors), DescribeProfiles(hp)));
            }

            // 3. 组合键无法转换为 CSP 快捷键。
            List<string> parseLines = new List<string>();
            foreach (Group g in identityGroups)
            {
                if (reserved.ContainsKey(g.Key)) continue;
                List<Sector> bad = new List<Sector>();
                foreach (Sector s in g.Sectors)
                {
                    if (s.CspKey == null) bad.Add(s);
                }
                if (bad.Count == 0) continue;
                parseLines.Add(L10n.F("conflict.badParse", bad[0].Combo, DescribeSectors(bad)));
            }

            // CSP 菜单快捷键和工具单键归并，供第 4、5、7 条检查复用。
            Dictionary<string, Group> byCsp = new Dictionary<string, Group>(StringComparer.OrdinalIgnoreCase);
            List<Group> cspGroups = new List<Group>();
            foreach (Sector s in sectors)
            {
                if (s.CspKey == null) continue;
                AddToGroup(byCsp, cspGroups, CspSignature(s.CspKey, s.CspMod), s);
            }

            Dictionary<string, ComboTargets> targets = new Dictionary<string, ComboTargets>(StringComparer.OrdinalIgnoreCase);

            // 4. CSP 对应多义。
            List<string> ambiguityLines = new List<string>();
            foreach (Group g in cspGroups)
            {
                Sector first = g.Sectors[0];
                ComboTargets t = ResolveTargets(rows, tools, first.CspKey, first.CspMod);
                targets[g.Key] = t;
                if (!t.IsAmbiguous) continue;
                ambiguityLines.Add(L10n.F("conflict.cspAmbiguous", g.DisplayCombo, DescribeTargets(funcs, t), DescribeSectors(g.Sectors)));
            }

            // 5. 已绑定扇区与快捷键在 CSP 里唯一对应的功能不一致。
            List<string> mismatchLines = new List<string>();
            Dictionary<string, Group> byMismatch = new Dictionary<string, Group>(StringComparer.OrdinalIgnoreCase);
            List<Group> mismatchGroups = new List<Group>();
            foreach (Sector s in sectors)
            {
                if (s.CspKey == null) continue;
                string sig = CspSignature(s.CspKey, s.CspMod);
                ComboTargets t;
                if (!targets.TryGetValue(sig, out t)) continue;
                if (!t.IsUnique) continue;
                if (!IsBound(s.Item)) continue;
                if (BindingMatches(s.Item, t)) continue;
                string bindingType = (s.Item.CspType == null ? "" : s.Item.CspType).ToUpperInvariant();
                string bindingCommand = (s.Item.CspCommand == null ? "" : s.Item.CspCommand).ToUpperInvariant();
                string mkey = sig + "\u0001" + bindingType + "\u0001" + bindingCommand;
                AddToGroup(byMismatch, mismatchGroups, mkey, s);
            }
            foreach (Group g in mismatchGroups)
            {
                Sector first = g.Sectors[0];
                ComboTargets t = targets[CspSignature(first.CspKey, first.CspMod)];
                mismatchLines.Add(L10n.F("conflict.cspMismatch", DescribeSectors(g.Sectors), BindingDisplayName(funcs, first.Item), g.DisplayCombo, UniqueTargetDisplayName(funcs, t)));
            }

            // 6. 系统常用保留键。
            List<string> reservedLines = new List<string>();
            foreach (Group g in identityGroups)
            {
                string reservedName;
                if (!reserved.TryGetValue(g.Key, out reservedName)) continue;
                reservedLines.Add(L10n.F("conflict.reserved", g.DisplayCombo, reservedName, DescribeSectors(g.Sectors)));
            }

            List<string> conflictLines = new List<string>();
            conflictLines.AddRange(duplicateLines);
            conflictLines.AddRange(hotkeyLines);
            conflictLines.AddRange(parseLines);
            conflictLines.AddRange(ambiguityLines);
            conflictLines.AddRange(mismatchLines);
            conflictLines.AddRange(reservedLines);
            conflictCount = conflictLines.Count;

            if (conflictCount == 0) return L10n.T("conflict.none");

            StringBuilder sb = new StringBuilder();
            sb.Append(L10n.F("conflict.foundHeader", conflictCount));
            foreach (string line in conflictLines) sb.Append("\n" + line);

            // 7. 未绑定但快捷键唯一对应 CSP 功能的扇区：只作为提示，不计入冲突数。
            int hintSectorCount = 0;
            List<string> hintExamples = new List<string>();
            foreach (Group g in cspGroups)
            {
                ComboTargets t;
                if (!targets.TryGetValue(g.Key, out t)) continue;
                if (!t.IsUnique) continue;
                foreach (Sector s in g.Sectors)
                {
                    if (IsBound(s.Item)) continue;
                    hintSectorCount++;
                    if (hintExamples.Count < 5)
                        hintExamples.Add(DescribeSector(s) + " → " + UniqueTargetDisplayName(funcs, t) + "（" + s.Combo + "）");
                }
            }
            if (hintSectorCount > 0)
            {
                sb.Append(L10n.F("conflict.unboundHint", hintSectorCount));
                if (hintExamples.Count > 0)
                {
                    sb.Append(L10n.F("conflict.unboundHintExamples", string.Join(L10n.T("common.listSep"), hintExamples.ToArray())));
                    if (hintSectorCount > hintExamples.Count) sb.Append(L10n.T("conflict.unboundHintEtc"));
                }
                sb.Append("。");
            }

            string readProblem = "";
            if (rowErr.Trim().Length > 0) readProblem = rowErr.Trim();
            if (toolErr.Trim().Length > 0 && toolErr.Trim() != readProblem)
            {
                if (readProblem.Length > 0) readProblem += "；";
                readProblem += toolErr.Trim();
            }
            if (readProblem.Length > 0)
            {
                sb.Append(L10n.F("conflict.readProblem", ToSingleLine(readProblem)));
            }

            AppendFreeExamples(sb, profiles);
            return sb.ToString();
        }

        private static List<Sector> CollectSectors(List<Profile> profiles)
        {
            List<Sector> list = new List<Sector>();
            if (profiles == null) return list;
            for (int pi = 0; pi < profiles.Count; pi++)
            {
                Profile p = profiles[pi];
                if (p == null || p.Items == null) continue;
                for (int ii = 0; ii < p.Items.Count; ii++)
                {
                    Item it = p.Items[ii];
                    if (it == null) continue;
                    string combo = it.Combo == null ? "" : it.Combo.Trim();
                    if (combo.Length == 0) continue;

                    Sector s = new Sector();
                    s.ProfileName = p.Name;
                    s.SectorIndex = ii;
                    s.Label = it.Label;
                    s.Item = it;
                    s.Combo = combo;
                    s.Identity = ComboIdentity(combo);
                    int cspMod;
                    s.CspKey = CspWorkspace.KeyForCombo(combo, out cspMod);
                    s.CspMod = cspMod;
                    list.Add(s);
                }
            }
            return list;
        }

        // 比 ComboParser.Parse 更宽松：额外接受 Del 作为 Delete，并保留 Win 修饰键。
        private static bool ParseLoose(string combo, out int mods, out string keyName)
        {
            mods = 0;
            keyName = null;
            if (string.IsNullOrEmpty(combo)) return false;
            string baseKey = null;
            string[] parts = combo.Split('+');
            foreach (string raw in parts)
            {
                string p = raw.Trim();
                if (p.Length == 0) continue;
                if (p.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) ||
                    p.Equals("Control", StringComparison.OrdinalIgnoreCase)) mods |= 2;
                else if (p.Equals("Alt", StringComparison.OrdinalIgnoreCase)) mods |= 1;
                else if (p.Equals("Shift", StringComparison.OrdinalIgnoreCase)) mods |= 4;
                else if (p.Equals("Win", StringComparison.OrdinalIgnoreCase) ||
                         p.Equals("Windows", StringComparison.OrdinalIgnoreCase)) mods |= 8;
                else baseKey = p;
            }
            if (baseKey == null) return false;
            string key = baseKey;
            if (key.Equals("Del", StringComparison.OrdinalIgnoreCase)) key = "Delete";
            int vk;
            if (!ComboParser.TryVk(key, out vk)) return false;
            keyName = ComboParser.VkName(vk).ToUpperInvariant();
            return true;
        }

        private static string ComboIdentity(string combo)
        {
            if (combo == null) return "";
            string t = combo.Trim();
            if (t.Length == 0) return "";
            int mods;
            string key;
            if (ParseLoose(t, out mods, out key)) return mods.ToString() + "|" + key;

            StringBuilder b = new StringBuilder();
            foreach (char ch in t)
            {
                if (!char.IsWhiteSpace(ch)) b.Append(ch);
            }
            return "raw:" + b.ToString().ToUpperInvariant();
        }

        private static Dictionary<string, string> BuildReservedMap()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (string combo in ReservedCombos)
            {
                string id = ComboIdentity(combo);
                if (id.Length > 0) map[id] = combo;
            }
            return map;
        }

        private static List<CspFunction> BuildFunctions()
        {
            List<CspFunction> funcs = new List<CspFunction>();
            string err;
            try
            {
                List<CspFunction> built = CspFunctionCatalog.Build(out err);
                if (built != null) funcs = built;
            }
            catch { }
            try
            {
                List<CspWorkspace.AutoAction> actions = CspWorkspace.ListAutoActions(null, out err);
                if (actions != null)
                {
                    foreach (CspWorkspace.AutoAction a in actions)
                    {
                        if (a == null) continue;
                        CspFunction f = new CspFunction();
                        f.Kind = "auto";
                        f.Name = a.Name;
                        f.Command = a.Uuid;
                        f.Type = "advancedcommand";
                        f.Aliases = new string[] { a.Name == null ? "" : a.Name };
                        funcs.Add(f);
                    }
                }
            }
            catch { }
            return funcs;
        }

        private static void AddToGroup(Dictionary<string, Group> map, List<Group> ordered, string key, Sector sector)
        {
            Group g;
            if (!map.TryGetValue(key, out g))
            {
                g = new Group();
                g.Key = key;
                g.DisplayCombo = sector.Combo;
                map[key] = g;
                ordered.Add(g);
            }
            g.Sectors.Add(sector);
        }

        private static string CspSignature(string key, int mod)
        {
            return key.ToUpperInvariant() + "|" + mod;
        }

        private static bool KeyEquals(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            if (a.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return false;
            if (b.Equals("NULL", StringComparison.OrdinalIgnoreCase)) return false;
            return a.Equals(b, StringComparison.OrdinalIgnoreCase);
        }

        private static bool EqId(string a, string b)
        {
            return string.Equals(a == null ? "" : a, b == null ? "" : b, StringComparison.OrdinalIgnoreCase);
        }

        private static bool ContainsMenu(List<CspWorkspace.Row> list, CspWorkspace.Row row)
        {
            foreach (CspWorkspace.Row r in list)
            {
                if (EqId(r.Command, row.Command) && EqId(r.Type, row.Type)) return true;
            }
            return false;
        }

        private static bool ContainsTool(List<CspWorkspace.ToolRow> list, CspWorkspace.ToolRow row)
        {
            foreach (CspWorkspace.ToolRow t in list)
            {
                if (EqId(t.Uuid, row.Uuid)) return true;
            }
            return false;
        }

        private static ComboTargets ResolveTargets(List<CspWorkspace.Row> rows, List<CspWorkspace.ToolRow> tools, string key, int mod)
        {
            ComboTargets t = new ComboTargets();
            if (rows != null)
            {
                foreach (CspWorkspace.Row r in rows)
                {
                    if (r == null) continue;
                    if (string.IsNullOrEmpty(r.Command)) continue;
                    if (r.Mod != mod) continue;
                    if (!KeyEquals(r.Key, key)) continue;
                    if (!ContainsMenu(t.Menus, r)) t.Menus.Add(r);
                }
            }
            // 工具快捷键只能是单个按键，对应 mod == 0。
            if (mod == 0 && tools != null)
            {
                foreach (CspWorkspace.ToolRow tr in tools)
                {
                    if (tr == null) continue;
                    if (string.IsNullOrEmpty(tr.Uuid)) continue;
                    if (!KeyEquals(tr.Key, key)) continue;
                    if (!ContainsTool(t.Tools, tr)) t.Tools.Add(tr);
                }
            }
            return t;
        }

        private static bool IsBound(Item it)
        {
            if (it == null) return false;
            return !string.IsNullOrWhiteSpace(it.CspType) || !string.IsNullOrWhiteSpace(it.CspCommand);
        }

        private static bool BindingMatches(Item it, ComboTargets t)
        {
            if (it == null || t == null) return false;
            if (t.Menus.Count == 1 && t.Tools.Count == 0)
            {
                CspWorkspace.Row r = t.Menus[0];
                return EqId(it.CspType, r.Type) && EqId(it.CspCommand, r.Command);
            }
            if (t.Tools.Count == 1 && t.Menus.Count == 0)
            {
                CspWorkspace.ToolRow tr = t.Tools[0];
                return EqId(it.CspType, "tool") && EqId(it.CspCommand, tr.Uuid);
            }
            return false;
        }

        private static string MenuFunctionName(List<CspFunction> funcs, string command, string type)
        {
            if (funcs == null || string.IsNullOrEmpty(command)) return null;
            string fallback = null;
            foreach (CspFunction f in funcs)
            {
                if (f == null || f.Kind == "tool") continue;
                if (!string.Equals(f.Command, command, StringComparison.OrdinalIgnoreCase)) continue;
                if (string.IsNullOrWhiteSpace(f.Name)) continue;
                if (string.IsNullOrEmpty(type) || string.Equals(f.Type, type, StringComparison.OrdinalIgnoreCase)) return f.Name;
                if (fallback == null) fallback = f.Name;
            }
            return fallback;
        }

        private static string ToolFunctionName(List<CspFunction> funcs, string uuid)
        {
            if (funcs == null || string.IsNullOrEmpty(uuid)) return null;
            foreach (CspFunction f in funcs)
            {
                if (f == null || f.Kind != "tool") continue;
                if (!string.Equals(f.ToolUuid, uuid, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.IsNullOrWhiteSpace(f.Name)) return L10n.CommandName(f);
            }
            return null;
        }

        private static string NameOrId(string name, string id)
        {
            if (!string.IsNullOrWhiteSpace(name)) return name;
            if (!string.IsNullOrWhiteSpace(id)) return id;
            return L10n.T("common.noLabel");
        }

        private static string MenuDisplayName(List<CspFunction> funcs, CspWorkspace.Row row)
        {
            if (row == null) return L10n.T("common.noLabel");
            return NameOrId(MenuFunctionName(funcs, row.Command, row.Type), row.Command);
        }

        private static string ToolDisplayName(List<CspFunction> funcs, CspWorkspace.ToolRow row)
        {
            if (row == null) return L10n.T("common.noLabel");
            return NameOrId(ToolFunctionName(funcs, row.Uuid), row.Uuid);
        }

        private static string BindingDisplayName(List<CspFunction> funcs, Item it)
        {
            if (it == null) return L10n.T("common.noLabel");
            string type = it.CspType == null ? "" : it.CspType;
            string id = it.CspCommand == null ? "" : it.CspCommand;
            if (string.Equals(type, "tool", StringComparison.OrdinalIgnoreCase))
                return NameOrId(ToolFunctionName(funcs, id), id);
            return NameOrId(MenuFunctionName(funcs, id, type), id);
        }

        private static string UniqueTargetDisplayName(List<CspFunction> funcs, ComboTargets t)
        {
            if (t == null) return L10n.T("common.noLabel");
            if (t.Menus.Count == 1 && t.Tools.Count == 0) return MenuDisplayName(funcs, t.Menus[0]);
            if (t.Tools.Count == 1 && t.Menus.Count == 0) return ToolDisplayName(funcs, t.Tools[0]);
            return L10n.T("common.noLabel");
        }

        private static string DescribeTargets(List<CspFunction> funcs, ComboTargets t)
        {
            List<string> parts = new List<string>();
            if (t.Menus != null)
            {
                foreach (CspWorkspace.Row r in t.Menus) parts.Add(L10n.F("conflict.targetMenu", MenuDisplayName(funcs, r)));
            }
            if (t.Tools != null)
            {
                foreach (CspWorkspace.ToolRow tr in t.Tools) parts.Add(L10n.F("conflict.targetTool", ToolDisplayName(funcs, tr)));
            }
            return JoinLimited(parts, 8);
        }

        private static string DescribeSector(Sector s)
        {
            string profileName = string.IsNullOrWhiteSpace(s.ProfileName) ? L10n.T("common.unnamedWheel") : s.ProfileName.Trim();
            string label = string.IsNullOrWhiteSpace(s.Label) ? L10n.T("common.noLabel") : s.Label.Trim();
            return L10n.F("conflict.sectorDesc", profileName, s.SectorIndex + 1, label);
        }

        private static string DescribeSectors(List<Sector> list)
        {
            if (list == null || list.Count == 0) return "";
            List<string> parts = new List<string>();
            int max = 12;
            for (int i = 0; i < list.Count && i < max; i++) parts.Add(DescribeSector(list[i]));
            string text = string.Join("、", parts.ToArray());
            if (list.Count > max) text += L10n.F("conflict.moreSectors", list.Count);
            return text;
        }

        private static string DescribeProfiles(List<Profile> list)
        {
            if (list == null || list.Count == 0) return "";
            List<string> names = new List<string>();
            foreach (Profile p in list)
            {
                if (p == null) continue;
                string name = string.IsNullOrWhiteSpace(p.Name) ? L10n.T("common.unnamedWheel") : p.Name.Trim();
                if (!names.Contains(name)) names.Add(name);
            }
            return JoinLimited(names, 8);
        }

        private static string JoinLimited(List<string> items, int max)
        {
            if (items == null || items.Count == 0) return "";
            StringBuilder sb = new StringBuilder();
            int n = Math.Min(items.Count, max);
            for (int i = 0; i < n; i++)
            {
                if (i > 0) sb.Append(L10n.T("common.listSep"));
                sb.Append(items[i]);
            }
            if (items.Count > n) sb.Append(L10n.F("conflict.moreItems", items.Count));
            return sb.ToString();
        }

        private static string ToSingleLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            StringBuilder sb = new StringBuilder();
            foreach (char ch in text)
            {
                if (ch == '\r' || ch == '\n') sb.Append(' ');
                else sb.Append(ch);
            }
            return sb.ToString();
        }

        private static void AppendFreeExamples(StringBuilder sb, List<Profile> profiles)
        {
            string menuCombo = null;
            string menuKey = null;
            string toolKey = null;
            int menuMod = 0;
            bool hasMenu = false;
            bool hasTool = false;
            try
            {
                hasMenu = CspWorkspace.FindFreeCombo(profiles, new HashSet<string>(), null, out menuCombo, out menuKey, out menuMod);
            }
            catch { hasMenu = false; }
            try
            {
                hasTool = CspWorkspace.FindFreeToolKey(profiles, new HashSet<string>(), null, out toolKey);
            }
            catch { hasTool = false; }

            if (hasMenu || hasTool)
            {
                sb.Append(L10n.T("conflict.freeExamples"));
                if (hasMenu) sb.Append(L10n.F("conflict.freeMenu", menuCombo));
                if (hasMenu && hasTool) sb.Append(L10n.T("common.semiSep"));
                if (hasTool) sb.Append(L10n.F("conflict.freeTool", toolKey));
                sb.Append("。");
            }
            else
            {
                sb.Append(L10n.T("conflict.noFreeExamples"));
            }
        }
    }
}
