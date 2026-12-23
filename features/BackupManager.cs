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
        const string EmptyHint = "还没有备份；只有自动写入过 CSP 快捷键后才会产生备份。";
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
                return when + "    主文件：" + (MainPath != null ? "有" : "无") +
                       "    Modified 副本：" + (ModifiedPath != null ? "有" : "无");
            }
        }

        public CspBackupDialog(SettingsForm owner)
        {
            Owner = owner;
            Text = "CSP 备份/还原";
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
            emptyLabel.Text = EmptyHint;
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Visible = false;
            Controls.Add(emptyLabel);
            emptyLabel.BringToFront();

            Button refreshBtn = new SkinButton();
            refreshBtn.Text = "刷新";
            refreshBtn.SetBounds(20, 424, 90, 32);
            refreshBtn.Click += delegate { ReloadList(); };
            Controls.Add(refreshBtn);

            Button restoreBtn = new SkinButton();
            restoreBtn.Text = "恢复选中备份";
            restoreBtn.SetBounds(120, 424, 150, 32);
            restoreBtn.Click += delegate { RestoreSelected(); };
            Controls.Add(restoreBtn);

            Button latestBtn = new SkinButton();
            latestBtn.Text = "一键恢复最新备份";
            latestBtn.SetBounds(280, 424, 150, 32);
            latestBtn.Click += delegate
            {
                if (list.Items.Count == 0)
                {
                    MessageBox.Show("还没有备份。", "CSP 备份/还原", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                list.SelectedIndex = 0;
                RestoreSelected();
            };
            Controls.Add(latestBtn);

            Button closeBtn = new SkinButton();
            closeBtn.Text = "关闭";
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
                    info.Text = "当前 CSP 工作区：未找到\n备份目录：" + backDir +
                                (string.IsNullOrEmpty(err) ? "" : "\n" + err);
                }
                else
                {
                    loadedFile = file;
                    string display = string.IsNullOrEmpty(wsName) ? file : wsName + "（" + file + "）";
                    info.Text = "当前 CSP 工作区：" + display +
                                "\n备份目录：" + backDir +
                                "\n备份由歪的魔幻轮盘写入 CSP 快捷键时自动生成；最新备份在最上面。这里只还原 CSP 工作区。" +
                                (string.IsNullOrEmpty(err) ? "" : "\n" + err);
                    try
                    {
                        List<BackupGroup> groups = LoadGroups(file, backDir);
                        foreach (BackupGroup g in groups) list.Items.Add(g);
                    }
                    catch (Exception ex)
                    {
                        info.Text += "\n读取备份失败：" + ex.Message;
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
                MessageBox.Show("请先在列表中选中要恢复的备份。", "CSP 备份/还原",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (g.MainPath == null)
            {
                MessageBox.Show("选中的备份没有主工作区文件（只有 Modified 副本），无法恢复。", "CSP 备份/还原",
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
                MessageBox.Show("找不到 CSP 当前工作区，无法恢复。" +
                    (string.IsNullOrEmpty(err) ? "" : "\n" + err), "CSP 备份/还原",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.Equals(loadedFile, file, StringComparison.OrdinalIgnoreCase))
            {
                ReloadList();
                MessageBox.Show("CSP 当前工作区已经变化，列表已刷新；请重新选择备份后再恢复。", "CSP 备份/还原",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show("请先在 CSP 里保存并关闭 CSP，然后再恢复备份；本次没有执行恢复。\n" +
                    "（CSP 运行时恢复的内容可能被它退出时覆盖。）", "歪的魔幻轮盘",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string summary = g.ToString();
            DialogResult confirm = MessageBox.Show(
                "确定要用选中的备份覆盖当前 CSP 工作区吗？\n\n" + summary +
                "\n\n恢复会覆盖当前 CSP 工作区，并且需要重新打开 CSP 才能生效。\n" +
                "只还原 CSP 工作区，圆盘配置不会回退。",
                "确认恢复", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes) return;

            if (CspWorkspace.IsCspRunning())
            {
                MessageBox.Show("检测到 CSP 正在运行，请先保存并关闭 CSP 后再恢复；本次没有执行恢复。", "歪的魔幻轮盘",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!File.Exists(g.MainPath))
                {
                    MessageBox.Show("选中的主工作区备份文件已不存在：\n" + g.MainPath, "CSP 备份/还原",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ReloadList();
                    return;
                }
                if (g.ModifiedPath != null && !File.Exists(g.ModifiedPath))
                {
                    MessageBox.Show("选中的 Modified 副本备份文件已不存在：\n" + g.ModifiedPath, "CSP 备份/还原",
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

                MessageBox.Show("已恢复 CSP 工作区「" + wsName + "」。\n\n" +
                    "只还原了 CSP 工作区，圆盘配置不会回退。\n" +
                    "请重新打开 CSP 工作区使恢复生效。", "CSP 备份/还原",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("恢复失败：" + ex.Message, "CSP 备份/还原",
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
            throw new IOException("无法创建安全副本：同名文件过多");
        }
    }
}
