using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace PenRadial
{
    public class ConfigPreset
    {
        public string Name { get; set; }
        public List<Profile> Profiles { get; set; }

        public ConfigPreset()
        {
            Name = "";
            Profiles = new List<Profile>();
        }

        public ConfigPreset Clone()
        {
            ConfigPreset cp = new ConfigPreset();
            cp.Name = Name ?? "";
            cp.Profiles = new List<Profile>();
            if (Profiles != null)
            {
                foreach (Profile p in Profiles)
                {
                    cp.Profiles.Add(p != null ? p.Clone() : new Profile());
                }
            }
            return cp;
        }
    }

    public class PackageGlobalSettings
    {
        public List<string> Apps { get; set; }
        public bool LightTheme { get; set; }
        public string Skin { get; set; }
        public string Font { get; set; }
        public string Language { get; set; }
        public bool ToggleMode { get; set; }
        public bool ReleaseApply { get; set; }
        public int Radius { get; set; }
        public double Opacity { get; set; }

        public PackageGlobalSettings()
        {
            Apps = new List<string>();
            LightTheme = true;
            Skin = "light";
            Font = "auto";
            Language = "";
            ReleaseApply = true;
            Radius = 170;
            Opacity = 0.93;
        }

        public static PackageGlobalSettings FromConfig(Config c)
        {
            PackageGlobalSettings g = new PackageGlobalSettings();
            if (c == null) return g;
            g.Apps = c.Apps != null ? new List<string>(c.Apps) : new List<string>();
            g.LightTheme = c.LightTheme;
            g.Skin = c.Skin ?? "light";
            g.Font = c.Font ?? "auto";
            g.Language = c.Language ?? "";
            g.ToggleMode = c.ToggleMode;
            g.ReleaseApply = c.ReleaseApply;
            g.Radius = c.Radius;
            g.Opacity = c.Opacity;
            return g;
        }

        public void ApplyToConfig(Config c)
        {
            if (c == null) return;
            c.Apps = Apps != null ? new List<string>(Apps) : new List<string>();
            c.LightTheme = LightTheme;
            c.Skin = Skin ?? "light";
            c.Font = Font ?? "auto";
            c.Language = Language ?? "";
            c.ToggleMode = ToggleMode;
            c.ReleaseApply = ReleaseApply;
            if (Radius >= 90 && Radius <= 420) c.Radius = Radius;
            if (Opacity >= 0.3 && Opacity <= 1.0) c.Opacity = Opacity;
        }
    }

    public class WheelPackage
    {
        public const string FormatId = "WaijiangMagicWheel.Package";
        public string Format { get; set; }
        public int Version { get; set; }
        public string ExportedAt { get; set; }
        public string Scope { get; set; }
        public int ActivePreset { get; set; }
        public List<ConfigPreset> Presets { get; set; }
        public bool IncludeGlobalSettings { get; set; }
        public PackageGlobalSettings Global { get; set; }

        public WheelPackage()
        {
            Format = FormatId;
            Version = 1;
            ExportedAt = "";
            Scope = "all";
            ActivePreset = 0;
            Presets = new List<ConfigPreset>();
            IncludeGlobalSettings = true;
            Global = new PackageGlobalSettings();
        }
    }

    public static class PresetPackageManager
    {
        static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser;
        }

        public static string PromptText(IWin32Window owner, string title, string message, string initialValue)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = title;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(400, 146);

                Label lbl = new Label();
                lbl.Text = message;
                lbl.SetBounds(16, 14, 368, 36);
                dlg.Controls.Add(lbl);

                TextBox tb = SkinFields.MakeTextBox(dlg, 16, 56, 368, 28);
                tb.Text = initialValue ?? "";
                tb.SelectAll();

                Button okBtn = new SkinButton();
                okBtn.Text = L10n.T("common.ok");
                okBtn.Tag = "primary";
                okBtn.SetBounds(212, 100, 82, 30);
                okBtn.DialogResult = DialogResult.OK;
                dlg.Controls.Add(okBtn);

                Button cancelBtn = new SkinButton();
                cancelBtn.Text = L10n.T("common.cancel");
                cancelBtn.SetBounds(302, 100, 82, 30);
                cancelBtn.DialogResult = DialogResult.Cancel;
                dlg.Controls.Add(cancelBtn);

                dlg.AcceptButton = okBtn;
                dlg.CancelButton = cancelBtn;
                SkinManager.ApplyToForm(dlg);

                if (dlg.ShowDialog(owner) == DialogResult.OK)
                {
                    return tb.Text.Trim();
                }
                return null;
            }
        }

        public static int CountWheels(List<ConfigPreset> presets)
        {
            int n = 0;
            if (presets == null) return 0;
            foreach (ConfigPreset cp in presets)
            {
                if (cp != null && cp.Profiles != null) n += cp.Profiles.Count;
            }
            return n;
        }

        public static int CountCspBindings(List<ConfigPreset> presets)
        {
            int n = 0;
            if (presets == null) return 0;
            foreach (ConfigPreset cp in presets)
            {
                if (cp == null || cp.Profiles == null) continue;
                foreach (Profile p in cp.Profiles)
                {
                    if (p == null || p.Items == null) continue;
                    foreach (Item it in p.Items)
                    {
                        if (it != null && !string.IsNullOrEmpty(it.CspCommand)) n++;
                    }
                }
            }
            return n;
        }

        public static void ExportInteractive(IWin32Window owner, Config cfg)
        {
            if (cfg == null) return;
            cfg.Normalize();

            int totalPresets = cfg.Presets.Count;
            int totalWheels = CountWheels(cfg.Presets);
            ConfigPreset curPreset = cfg.Presets[cfg.ActivePreset];
            int curWheels = curPreset.Profiles != null ? curPreset.Profiles.Count : 0;

            bool exportAll = true;
            bool includeGlobal = true;

            using (Form dlg = new Form())
            {
                dlg.Text = L10n.T("pkg.exportTitle");
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.ClientSize = new Size(500, 210);

                RadioButton rbAll = new RadioButton();
                rbAll.Text = L10n.F("pkg.exportScopeAll", totalPresets, totalWheels);
                rbAll.Checked = true;
                rbAll.SetBounds(18, 18, 464, 24);
                dlg.Controls.Add(rbAll);

                RadioButton rbCur = new RadioButton();
                rbCur.Text = L10n.F("pkg.exportScopeCurrent", curPreset.Name, curWheels);
                rbCur.SetBounds(18, 48, 464, 24);
                dlg.Controls.Add(rbCur);

                SkinCheckBox chkGlobal = new SkinCheckBox();
                chkGlobal.Text = L10n.T("pkg.exportIncludeGlobal");
                chkGlobal.Checked = true;
                chkGlobal.SetBounds(18, 86, 464, 42);
                dlg.Controls.Add(chkGlobal);

                rbAll.CheckedChanged += delegate
                {
                    if (rbAll.Checked) chkGlobal.Checked = true;
                };
                rbCur.CheckedChanged += delegate
                {
                    if (rbCur.Checked) chkGlobal.Checked = false;
                };

                Button okBtn = new SkinButton();
                okBtn.Text = L10n.T("pkg.exportBtnOk");
                okBtn.Tag = "primary";
                okBtn.SetBounds(252, 156, 134, 32);
                okBtn.DialogResult = DialogResult.OK;
                dlg.Controls.Add(okBtn);

                Button cancelBtn = new SkinButton();
                cancelBtn.Text = L10n.T("common.cancel");
                cancelBtn.SetBounds(394, 156, 88, 32);
                cancelBtn.DialogResult = DialogResult.Cancel;
                dlg.Controls.Add(cancelBtn);

                dlg.AcceptButton = okBtn;
                dlg.CancelButton = cancelBtn;
                SkinManager.ApplyToForm(dlg);

                if (dlg.ShowDialog(owner) != DialogResult.OK) return;
                exportAll = rbAll.Checked;
                includeGlobal = chkGlobal.Checked;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = L10n.T("pkg.exportTitle");
                sfd.Filter = L10n.T("pkg.fileFilter");
                sfd.DefaultExt = "wheelpkg";
                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmm");
                sfd.FileName = (exportAll ? "WaijiangMagicWheel_All_" : "WaijiangMagicWheel_Preset_") + stamp + ".wheelpkg";
                if (sfd.ShowDialog(owner) != DialogResult.OK) return;

                try
                {
                    WheelPackage pkg = new WheelPackage();
                    pkg.ExportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    pkg.Scope = exportAll ? "all" : "preset";
                    pkg.IncludeGlobalSettings = includeGlobal;
                    pkg.Global = includeGlobal ? PackageGlobalSettings.FromConfig(cfg) : null;
                    pkg.Presets = new List<ConfigPreset>();

                    if (exportAll)
                    {
                        foreach (ConfigPreset cp in cfg.Presets) pkg.Presets.Add(cp.Clone());
                        pkg.ActivePreset = cfg.ActivePreset;
                    }
                    else
                    {
                        pkg.Presets.Add(curPreset.Clone());
                        pkg.ActivePreset = 0;
                    }

                    string json = CreateSerializer().Serialize(pkg);
                    File.WriteAllText(sfd.FileName, json, new UTF8Encoding(false));

                    MessageBox.Show(owner,
                        L10n.F("pkg.exportSuccess", sfd.FileName, pkg.Presets.Count, CountWheels(pkg.Presets)),
                        L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner,
                        L10n.F("pkg.exportFailed", ex.Message),
                        L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static bool TryLoadPackage(string filePath, out WheelPackage pkg, out string error)
        {
            pkg = null;
            error = "";
            try
            {
                string raw = File.ReadAllText(filePath, Encoding.UTF8);
                JavaScriptSerializer ser = CreateSerializer();

                WheelPackage candidate = null;
                try { candidate = ser.Deserialize<WheelPackage>(raw); }
                catch { candidate = null; }

                if (candidate != null && string.Equals(candidate.Format, WheelPackage.FormatId, StringComparison.OrdinalIgnoreCase) && candidate.Presets != null && candidate.Presets.Count > 0)
                {
                    pkg = candidate;
                    NormalizePackage(pkg);
                    return true;
                }

                // Fallback: allow importing raw PenRadial.json directly
                Config legacy = null;
                try { legacy = ser.Deserialize<Config>(raw); }
                catch { legacy = null; }

                if (legacy != null && ((legacy.Presets != null && legacy.Presets.Count > 0) || (legacy.Profiles != null && legacy.Profiles.Count > 0)))
                {
                    legacy.Normalize();
                    pkg = new WheelPackage();
                    pkg.Scope = "all";
                    pkg.ActivePreset = legacy.ActivePreset;
                    pkg.Presets = new List<ConfigPreset>();
                    foreach (ConfigPreset cp in legacy.Presets) pkg.Presets.Add(cp.Clone());
                    pkg.IncludeGlobalSettings = true;
                    pkg.Global = PackageGlobalSettings.FromConfig(legacy);
                    NormalizePackage(pkg);
                    return true;
                }

                error = "Invalid format or empty preset list.";
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        static void NormalizePackage(WheelPackage pkg)
        {
            if (pkg.Presets == null) pkg.Presets = new List<ConfigPreset>();
            for (int i = 0; i < pkg.Presets.Count; i++)
            {
                ConfigPreset cp = pkg.Presets[i];
                if (cp == null)
                {
                    cp = new ConfigPreset();
                    pkg.Presets[i] = cp;
                }
                if (string.IsNullOrEmpty(cp.Name)) cp.Name = L10n.F("preset.numberedName", i + 1);
                if (cp.Profiles == null) cp.Profiles = new List<Profile>();
                if (cp.Profiles.Count == 0) cp.Profiles.Add(Config.CreateDefaultProfile());
                foreach (Profile p in cp.Profiles)
                {
                    if (p.Items == null) p.Items = new List<Item>();
                    while (p.Items.Count < 8) p.Items.Add(new Item("", ""));
                    if (p.Items.Count > 8) p.Items.RemoveRange(8, p.Items.Count - 8);
                }
            }
            if (pkg.ActivePreset < 0 || pkg.ActivePreset >= pkg.Presets.Count) pkg.ActivePreset = 0;
        }

        static string MakeUniquePresetName(string baseName, List<ConfigPreset> existing)
        {
            string name = string.IsNullOrEmpty(baseName) ? L10n.T("preset.defaultName") : baseName.Trim();
            bool exists = false;
            foreach (ConfigPreset cp in existing)
            {
                if (string.Equals(cp.Name, name, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }
            }
            if (!exists) return name;

            string candidate = L10n.F("pkg.importedSuffix", name);
            int seq = 2;
            while (true)
            {
                bool dup = false;
                foreach (ConfigPreset cp in existing)
                {
                    if (string.Equals(cp.Name, candidate, StringComparison.OrdinalIgnoreCase)) { dup = true; break; }
                }
                if (!dup) return candidate;
                candidate = name + " (" + seq + ")";
                seq++;
            }
        }

        public static Config ImportInteractive(IWin32Window owner, Config currentCfg)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = L10n.T("pkg.importTitle");
                ofd.Filter = L10n.T("pkg.openFilter");
                if (ofd.ShowDialog(owner) != DialogResult.OK) return null;

                WheelPackage pkg;
                string err;
                if (!TryLoadPackage(ofd.FileName, out pkg, out err))
                {
                    MessageBox.Show(owner,
                        L10n.F("pkg.importInvalid", err),
                        L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                List<string> presetNames = new List<string>();
                foreach (ConfigPreset cp in pkg.Presets) presetNames.Add(cp.Name);
                string namesJoined = string.Join(", ", presetNames.ToArray());
                int totalWheels = CountWheels(pkg.Presets);

                bool appendMode = true;
                bool applyGlobal = false;

                using (Form dlg = new Form())
                {
                    dlg.Text = L10n.T("pkg.importTitle");
                    dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                    dlg.MaximizeBox = false;
                    dlg.MinimizeBox = false;
                    dlg.StartPosition = FormStartPosition.CenterParent;
                    dlg.ClientSize = new Size(520, 260);

                    Label summary = new Label();
                    summary.Text = L10n.F("pkg.importSummary", Path.GetFileName(ofd.FileName), pkg.Presets.Count, totalWheels, namesJoined);
                    summary.SetBounds(18, 14, 484, 52);
                    dlg.Controls.Add(summary);

                    RadioButton rbAppend = new RadioButton();
                    rbAppend.Text = L10n.T("pkg.importModeAppend");
                    rbAppend.Checked = true;
                    rbAppend.SetBounds(18, 76, 484, 24);
                    dlg.Controls.Add(rbAppend);

                    RadioButton rbReplace = new RadioButton();
                    rbReplace.Text = L10n.T("pkg.importModeReplace");
                    rbReplace.SetBounds(18, 106, 484, 24);
                    dlg.Controls.Add(rbReplace);

                    SkinCheckBox chkGlobal = new SkinCheckBox();
                    chkGlobal.Text = L10n.T("pkg.importApplyGlobal");
                    chkGlobal.Enabled = pkg.IncludeGlobalSettings && pkg.Global != null;
                    chkGlobal.Checked = false;
                    chkGlobal.SetBounds(18, 142, 484, 40);
                    dlg.Controls.Add(chkGlobal);

                    rbReplace.CheckedChanged += delegate
                    {
                        if (rbReplace.Checked && chkGlobal.Enabled) chkGlobal.Checked = true;
                    };
                    rbAppend.CheckedChanged += delegate
                    {
                        if (rbAppend.Checked) chkGlobal.Checked = false;
                    };

                    Button okBtn = new SkinButton();
                    okBtn.Text = L10n.T("pkg.importBtnOk");
                    okBtn.Tag = "primary";
                    okBtn.SetBounds(284, 206, 120, 32);
                    okBtn.DialogResult = DialogResult.OK;
                    dlg.Controls.Add(okBtn);

                    Button cancelBtn = new SkinButton();
                    cancelBtn.Text = L10n.T("common.cancel");
                    cancelBtn.SetBounds(412, 206, 90, 32);
                    cancelBtn.DialogResult = DialogResult.Cancel;
                    dlg.Controls.Add(cancelBtn);

                    dlg.AcceptButton = okBtn;
                    dlg.CancelButton = cancelBtn;
                    SkinManager.ApplyToForm(dlg);

                    if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
                    appendMode = rbAppend.Checked;
                    applyGlobal = chkGlobal.Enabled && chkGlobal.Checked;
                }

                try
                {
                    Config result = new Config();
                    currentCfg.Normalize();
                    // Start from current config's global settings
                    PackageGlobalSettings.FromConfig(currentCfg).ApplyToConfig(result);
                    result.TutorialSeen = currentCfg.TutorialSeen;

                    if (applyGlobal && pkg.Global != null)
                    {
                        pkg.Global.ApplyToConfig(result);
                    }

                    result.Presets = new List<ConfigPreset>();
                    if (appendMode)
                    {
                        foreach (ConfigPreset cp in currentCfg.Presets)
                        {
                            result.Presets.Add(cp.Clone());
                        }
                        int firstNewIndex = result.Presets.Count;
                        foreach (ConfigPreset imp in pkg.Presets)
                        {
                            ConfigPreset clone = imp.Clone();
                            clone.Name = MakeUniquePresetName(clone.Name, result.Presets);
                            result.Presets.Add(clone);
                        }
                        result.ActivePreset = firstNewIndex;
                    }
                    else
                    {
                        foreach (ConfigPreset imp in pkg.Presets)
                        {
                            result.Presets.Add(imp.Clone());
                        }
                        result.ActivePreset = pkg.ActivePreset;
                    }

                    result.Normalize();

                    string msg = L10n.F("pkg.importSuccess", pkg.Presets.Count, totalWheels);
                    int cspCount = CountCspBindings(pkg.Presets);
                    if (cspCount > 0)
                    {
                        msg += L10n.F("pkg.importCspHint", cspCount);
                    }
                    MessageBox.Show(owner, msg, L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return result;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner,
                        L10n.F("pkg.importFailed", ex.Message),
                        L10n.T("app.name"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
        }
    }
}
