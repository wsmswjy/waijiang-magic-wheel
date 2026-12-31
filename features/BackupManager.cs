using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PenRadial
{
    public class CspBackupDialog : Form
    {
        
        static readonly string[] TimestampFormats = { "yyyyMMdd-HHmmss", "yyyyMMdd-HHmmss-fff" };

        ListBox list;
        Label info;
        Label emptyLabel;
        string loadedFile;

        class BackupGroup
        {
            public string Timestamp;
            public DateTime When;
            public bool HasMilliseconds;
            public string MainPath;
            public string ModifiedPath;

            public override string ToString()
            {
                string when = When.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                if (HasMilliseconds) when += "." + Timestamp.Substring(16);
                return L10n.F("backup.rowFormat", when, MainPath != null ? L10n.T("common.yes") : L10n.T("common.no"), ModifiedPath != null ? L10n.T("common.yes") : L10n.T("common.no"));
            }
        }

        public CspBackupDialog(SettingsForm owner)
        {
            Owner = owner;
            Text = L10n.T("backup.title");
            Font = new Font("Microsoft YaHei UI", 9f);
            ClientSize = new Size(720, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            info = new Label();
            info.SetBounds(20, 12, 680, 74);
            info.AutoSize = false;
            Controls.Add(info);

            list = SkinFields.MakeListBox(this, 20, 94, 680, 314);
            list.HorizontalScrollbar = true;

            emptyLabel = new SkinEmptyLabel();
            emptyLabel.SetBounds(20, 94, 680, 314);
            emptyLabel.Text = L10n.T("backup.emptyHint");
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Visible = false;
            Controls.Add(emptyLabel);
            emptyLabel.BringToFront();

            Button refreshBtn = new SkinButton();
            refreshBtn.Text = L10n.T("common.refresh");
            refreshBtn.SetBounds(20, 424, 90, 32);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button restoreBtn = new SkinButton();
            restoreBtn.Text = L10n.T("backup.btnRestore");
            restoreBtn.Tag = "primary";
            restoreBtn.SetBounds(118, 424, 185, 32);
            restoreBtn.Click += delegate { RestoreSelected(); };
            Controls.Add(restoreBtn);

            Button latestBtn = new SkinButton();
            latestBtn.Text = L10n.T("backup.btnRestoreLatest");
            latestBtn.Tag = "primary";
            latestBtn.SetBounds(313, 424, 215, 32);
            latestBtn.Click += delegate
            {
                if (list.Items.Count == 0)
                {
                    MessageBox.Show(L10n.T("backup.noBackup"), L10n.T("backup.title"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                list.SelectedIndex = 0;
                RestoreSelected();
            };
            Controls.Add(latestBtn);

            Button closeBtn = new SkinButton();
            closeBtn.Text = L10n.T("common.close");
            closeBtn.SetBounds(610, 424, 90, 32);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);
            CancelButton = closeBtn;

            TutorialService.Attach(info, "backup");
            TutorialService.Attach(list, "backup");
            TutorialService.Attach(emptyLabel, "backup");
            TutorialService.Attach(refreshBtn, "backup");
            TutorialService.Attach(restoreBtn, "backup");
            TutorialService.Attach(latestBtn, "backup");
            TutorialService.Attach(closeBtn, "backup");

            ReloadList();
            SkinManager.ApplyToForm(this);
        }

        static string BackupDir
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "歪的魔幻轮盘", "CspBackup");
            }
        }

        void ReloadList()
        {
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                loadedFile = null;

                string file, wsName, err;
                file = null;
                wsName = null;
                err = "";
                try
                {
                    CspWorkspace.GetCurrentRows(null, out file, out wsName, out err);
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                }

                string backDir = BackupDir;
                if (string.IsNullOrEmpty(file))
                {
                    info.Text = L10n.F("backup.infoNotFound", backDir) +
                                (string.IsNullOrEmpty(err) ? "" : "\n" + err);
                }
                else
                {
                    loadedFile = file;
                    string display = string.IsNullOrEmpty(wsName) ? file : wsName + "（" + file + "）";
                    info.Text = L10n.F("backup.infoFound", display, backDir) +
                                (string.IsNullOrEmpty(err) ? "" : "\n" + err);
                    try
                    {
                        List<BackupGroup> groups = LoadGroups(file, backDir);
                        foreach (BackupGroup g in groups) list.Items.Add(g);
                    }
                    catch (Exception ex)
                    {
                        info.Text += L10n.F("backup.readFailed", ex.Message);
                    }
                }

                bool empty = list.Items.Count == 0;
                emptyLabel.Visible = empty;
                if (empty) emptyLabel.BringToFront();
            }
            finally
            {
                list.EndUpdate();
            }
        }

        List<BackupGroup> LoadGroups(string file, string backDir)
        {
            List<BackupGroup> result = new List<BackupGroup>();
            if (!Directory.Exists(backDir)) return result;

            string token = "(\\d{8}-\\d{6}(?:-\\d{3})?)";
            Regex primaryRx = new Regex("^" + Regex.Escape(file) + "\\." + token + "\\.bak$", RegexOptions.IgnoreCase);
            Regex modifiedRx = new Regex("^Modified_" + Regex.Escape(file) + "\\." + token + "\\.bak$", RegexOptions.IgnoreCase);
            Dictionary<string, BackupGroup> groups = new Dictionary<string, BackupGroup>(StringComparer.Ordinal);

            string[] files = Directory.GetFiles(backDir, "*.bak");
            foreach (string path in files)
            {
                string name = Path.GetFileName(path);
                Match m = primaryRx.Match(name);
                bool isModified = false;
                if (!m.Success)
                {
                    m = modifiedRx.Match(name);
                    if (!m.Success) continue;
                    isModified = true;
                }

                string ts = m.Groups[1].Value;
                DateTime when;
                if (!DateTime.TryParseExact(ts, TimestampFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out when))
                    continue;

                BackupGroup g;
                if (!groups.TryGetValue(ts, out g))
                {
                    g = new BackupGroup();
                    g.Timestamp = ts;
                    g.When = when;
                    g.HasMilliseconds = ts.Length > 15;
                    groups.Add(ts, g);
                }
                if (isModified) g.ModifiedPath = path;
                else g.MainPath = path;
            }

            result.AddRange(groups.Values);
            result.Sort(delegate(BackupGroup a, BackupGroup b)
            {
                int c = b.When.CompareTo(a.When);
                if (c != 0) return c;
                return string.CompareOrdinal(b.Timestamp, a.Timestamp);
            });
            return result;
        }

        void RestoreSelected()
        {
            BackupGroup g = list.SelectedItem as BackupGroup;
            if (g == null)
            {
                MessageBox.Show(L10n.T("backup.selectFirst"), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (g.MainPath == null)
            {
                MessageBox.Show(L10n.T("backup.noMainFile"), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string file, wsName, err;
            try
            {
                CspWorkspace.GetCurrentRows(null, out file, out wsName, out err);
            }
            catch (Exception ex)
            {
                file = null;
                wsName = null;
                err = ex.Message;
            }
            if (string.IsNullOrEmpty(file))
            {
                ReloadList();
                MessageBox.Show(L10n.T("backup.wsNotFound") +
                    (string.IsNullOrEmpty(err) ? "" : "\n" + err), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.Equals(loadedFile, file, StringComparison.OrdinalIgnoreCase))
            {
                ReloadList();
                MessageBox.Show(L10n.T("backup.wsChanged"), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show(L10n.T("backup.cspRunning"), L10n.T("app.name"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string summary = g.ToString();
            DialogResult confirm = MessageBox.Show(
                L10n.F("backup.confirmBody", summary),
                L10n.T("backup.confirmTitle"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show(L10n.T("backup.cspRunning2"), L10n.T("app.name"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!File.Exists(g.MainPath))
                {
                    MessageBox.Show(L10n.F("backup.mainMissing", g.MainPath), L10n.T("backup.title"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ReloadList();
                    return;
                }
                if (g.ModifiedPath != null && !File.Exists(g.ModifiedPath))
                {
                    MessageBox.Show(L10n.F("backup.modMissing", g.ModifiedPath), L10n.T("backup.title"),
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ReloadList();
                    return;
                }

                string workDir = CspWorkspace.WorkSpaceDir;
                string mainTarget = Path.Combine(workDir, file);
                string modDir = Path.Combine(workDir, "Modified");
                string modTarget = Path.Combine(modDir, file);
                string backDir = BackupDir;
                Directory.CreateDirectory(backDir);

                // Save the files being overwritten as before_restore_* copies.
                // They deliberately do not follow the <file>.<timestamp>.bak naming,
                // so they never appear in the list above.
                string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
                if (File.Exists(mainTarget)) SaveSafetyCopy(mainTarget, backDir, stamp, file);
                if (File.Exists(modTarget)) SaveSafetyCopy(modTarget, backDir, stamp, "Modified_" + file);

                Directory.CreateDirectory(workDir);
                File.Copy(g.MainPath, mainTarget, true);
                if (g.ModifiedPath != null)
                {
                    Directory.CreateDirectory(modDir);
                    File.Copy(g.ModifiedPath, modTarget, true);
                }

                MessageBox.Show(L10n.F("backup.restored", wsName), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(L10n.F("backup.restoreFailed", ex.Message), L10n.T("backup.title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void SaveSafetyCopy(string source, string backDir, string stamp, string label)
        {
            for (int n = 0; n < 1000; n++)
            {
                string name = "before_restore_" + stamp + (n == 0 ? "" : "_" + n.ToString(CultureInfo.InvariantCulture)) +
                              "_" + label;
                string dest = Path.Combine(backDir, name);
                if (File.Exists(dest)) continue;
                File.Copy(source, dest, false);
                return;
            }
            throw new IOException(L10n.T("backup.safetyCopyFailed"));
        }
    }
}
