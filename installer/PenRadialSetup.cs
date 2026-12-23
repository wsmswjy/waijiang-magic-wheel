using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PenRadialSetup
{
    public class OldCandidate
    {
        public string Dir;
        public string ConfigText;
        public bool HasConfig;
        public DateTime Time;

        public override string ToString()
        {
            return Dir;
        }
    }

    public static class InstallerEngine
    {
        public const string Brand = "歪的魔幻轮盘";
        public const string NewExeName = "歪的魔幻轮盘.exe";
        public const string LegacyExeName = "PenRadial.exe";
        static readonly string[] ExeNames = { NewExeName, LegacyExeName };
        static readonly string[] ConfigNames = { "PenRadial.json", "PenRadial.ini" };

        public static string DefaultInstallDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand); }
        }

        public static string ConfigInfo(string dir)
        {
            int count = 0;
            if (File.Exists(Path.Combine(dir, "PenRadial.json"))) count++;
            if (File.Exists(Path.Combine(dir, "PenRadial.ini"))) count++;
            if (count == 0) return "";
            if (count == 2) return "json 和 ini 两份（新版优先读取 json）";
            return "1 份";
        }

        public static List<string> ConfigFiles(string dir)
        {
            List<string> found = new List<string>();
            if (!Directory.Exists(dir)) return found;
            foreach (string name in ConfigNames)
            {
                string path = Path.Combine(dir, name);
                if (File.Exists(path)) found.Add(path);
            }
            return found;
        }

        public static DateTime LastWriteTime(string dir)
        {
            DateTime latest = DateTime.MinValue;
            try
            {
                foreach (string p in ConfigFiles(dir))
                {
                    DateTime t = File.GetLastWriteTime(p);
                    if (t > latest) latest = t;
                }
                foreach (string exeName in ExeNames)
                {
                    string exe = Path.Combine(dir, exeName);
                    if (File.Exists(exe))
                    {
                        DateTime t = File.GetLastWriteTime(exe);
                        if (t > latest) latest = t;
                    }
                }
            }
            catch { }
            return latest;
        }

        public static List<string> ManifestPaths()
        {
            List<string> paths = new List<string>();
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("manifest"))
            {
                if (stream == null) throw new Exception("安装包缺少文件清单。");
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (line.Length > 0) paths.Add(line);
                    }
                }
            }
            return paths;
        }

        public static void ExtractPayload(string targetDir, Action<int, string> progress)
        {
            List<string> paths = ManifestPaths();
            Directory.CreateDirectory(targetDir);
            Assembly asm = Assembly.GetExecutingAssembly();
            for (int i = 0; i < paths.Count; i++)
            {
                string relative = paths[i].Replace('/', '\\');
                string dest = Path.Combine(targetDir, relative);
                string destDir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(destDir)) Directory.CreateDirectory(destDir);

                using (Stream resource = asm.GetManifestResourceStream("p" + i))
                {
                    if (resource == null) throw new Exception("安装包缺少资源：" + relative);
                    using (GZipStream gz = new GZipStream(resource, CompressionMode.Decompress))
                    using (FileStream output = new FileStream(dest, FileMode.Create, FileAccess.Write))
                    {
                        byte[] buffer = new byte[65536];
                        int read;
                        while ((read = gz.Read(buffer, 0, buffer.Length)) > 0)
                            output.Write(buffer, 0, read);
                    }
                }
                if (progress != null) progress((int)Math.Round((i + 1) * 100.0 / paths.Count), relative);
            }
        }

        public static bool SameDir(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            try
            {
                return string.Equals(Path.GetFullPath(a).TrimEnd('\\'), Path.GetFullPath(b).TrimEnd('\\'),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        public static void CopyOldSettings(string oldDir, string targetDir)
        {
            if (string.IsNullOrEmpty(oldDir) || string.IsNullOrEmpty(targetDir)) return;
            if (SameDir(oldDir, targetDir)) return;
            Directory.CreateDirectory(targetDir);
            foreach (string name in ConfigNames)
            {
                string src = Path.Combine(oldDir, name);
                string dst = Path.Combine(targetDir, name);
                if (File.Exists(src) && !File.Exists(dst))
                {
                    File.Copy(src, dst, false);
                }
            }
        }

        static List<Process> FindRunningApps()
        {
            List<Process> found = new List<Process>();
            foreach (string name in ExeNames)
            {
                try
                {
                    foreach (Process p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(name)))
                    {
                        found.Add(p);
                    }
                }
                catch { }
            }
            return found;
        }

        public static bool AnyPenRadialRunning()
        {
            try { return FindRunningApps().Count > 0; }
            catch { return false; }
        }

        public static void CloseRunningPenRadial()
        {
            foreach (Process p in FindRunningApps())
            {
                try
                {
                    if (!p.HasExited) p.Kill();
                }
                catch { }
            }
            for (int i = 0; i < 30; i++)
            {
                if (!AnyPenRadialRunning()) return;
                Thread.Sleep(100);
            }
        }

        static void RetargetStartupShortcut(string targetDir)
        {
            try
            {
                string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string lnk = Path.Combine(startup, "PenRadial.lnk");
                string exe = Path.Combine(targetDir, NewExeName);
                if (!File.Exists(lnk) || !File.Exists(exe)) return;
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return;
                object shell = Activator.CreateInstance(t);
                object shortcut = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                shortcut.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { exe });
                shortcut.GetType().InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut,
                    new object[] { targetDir });
                shortcut.GetType().InvokeMember("Description", BindingFlags.SetProperty, null, shortcut,
                    new object[] { "歪的魔幻轮盘（后台运行）" });
                shortcut.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut,
                    new object[] { exe + ",0" });
                shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                Marshal.FinalReleaseComObject(shortcut);
                Marshal.FinalReleaseComObject(shell);
            }
            catch { }
        }

        static string ShortcutTarget(string lnkPath)
        {
            object shell = null;
            object shortcut = null;
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return null;
                shell = Activator.CreateInstance(t);
                shortcut = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                object val = shortcut.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null);
                return val as string;
            }
            catch { return null; }
            finally
            {
                try { if (shortcut != null) Marshal.FinalReleaseComObject(shortcut); } catch { }
                try { if (shell != null) Marshal.FinalReleaseComObject(shell); } catch { }
            }
        }

        static void CreateShortcut(string lnkPath, string targetExe)
        {
            try
            {
                string dir = Path.GetDirectoryName(lnkPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                if (t == null) return;
                object shell = Activator.CreateInstance(t);
                object shortcut = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                shortcut.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetExe });
                shortcut.GetType().InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut,
                    new object[] { Path.GetDirectoryName(targetExe) });
                shortcut.GetType().InvokeMember("Description", BindingFlags.SetProperty, null, shortcut,
                    new object[] { "歪的魔幻轮盘 · 圆盘快捷键盘" });
                shortcut.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut,
                    new object[] { targetExe + ",0" });
                shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                Marshal.FinalReleaseComObject(shortcut);
                Marshal.FinalReleaseComObject(shell);
            }
            catch { }
        }

        static void RemoveLegacyShortcuts()
        {
            try
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                foreach (string name in new string[] { "圆盘键盘 PenRadial.lnk", "PenRadial.lnk" })
                {
                    string path = Path.Combine(desktop, name);
                    if (File.Exists(path)) File.Delete(path);
                }
            }
            catch { }
            try
            {
                string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                string oldDir = Path.Combine(programs, "PenRadial");
                string lnk = Path.Combine(oldDir, "圆盘键盘 PenRadial.lnk");
                if (File.Exists(lnk)) File.Delete(lnk);
                if (Directory.Exists(oldDir) && Directory.GetFileSystemEntries(oldDir).Length == 0) Directory.Delete(oldDir);
            }
            catch { }
        }

        static void RetargetPinnedShortcuts(string targetDir)
        {
            string exe = Path.Combine(targetDir, NewExeName);
            if (!File.Exists(exe)) return;
            string[] dirs = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    @"Microsoft\Internet Explorer\Quick Launch")
            };
            foreach (string dir in dirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (string lnk in Directory.GetFiles(dir, "*.lnk"))
                {
                    try
                    {
                        string target = ShortcutTarget(lnk);
                        if (string.IsNullOrEmpty(target)) continue;
                        if (!Path.GetFileName(target).Equals(LegacyExeName, StringComparison.OrdinalIgnoreCase)) continue;
                        Type t = Type.GetTypeFromProgID("WScript.Shell");
                        if (t == null) continue;
                        object shell = Activator.CreateInstance(t);
                        object shortcut = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
                        shortcut.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { exe });
                        shortcut.GetType().InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut,
                            new object[] { targetDir });
                        shortcut.GetType().InvokeMember("Description", BindingFlags.SetProperty, null, shortcut,
                            new object[] { "歪的魔幻轮盘（后台运行）" });
                        shortcut.GetType().InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut,
                            new object[] { exe + ",0" });
                        shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                        Marshal.FinalReleaseComObject(shortcut);
                        Marshal.FinalReleaseComObject(shell);
                    }
                    catch { }
                }
            }
        }

        public static void CreateShortcuts(string targetDir, bool desktop, bool startMenu)
        {
            string exe = Path.Combine(targetDir, NewExeName);
            if (!File.Exists(exe)) return;
            if (desktop)
            {
                try
                {
                    string folder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    CreateShortcut(Path.Combine(folder, Brand + ".lnk"), exe);
                }
                catch { }
            }
            if (startMenu)
            {
                try
                {
                    string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                    string startDir = Path.Combine(programs, Brand);
                    CreateShortcut(Path.Combine(startDir, Brand + ".lnk"), exe);
                }
                catch { }
            }
        }

        static bool LooksLikePenRadialDir(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) return false;
                foreach (string exeName in ExeNames)
                {
                    if (File.Exists(Path.Combine(dir, exeName))) return true;
                }
                return File.Exists(Path.Combine(dir, "PenRadial.json")) ||
                       File.Exists(Path.Combine(dir, "PenRadial.ini"));
            }
            catch { return false; }
        }

        static void AddCandidate(Dictionary<string, OldCandidate> map, string dir)
        {
            if (string.IsNullOrEmpty(dir)) return;
            try
            {
                string full = Path.GetFullPath(dir).TrimEnd('\\');
                if (!LooksLikePenRadialDir(full)) return;
                string key = full.ToLowerInvariant();
                if (map.ContainsKey(key)) return;
                OldCandidate c = new OldCandidate();
                c.Dir = full;
                c.ConfigText = ConfigInfo(full);
                c.HasConfig = c.ConfigText.Length > 0;
                c.Time = LastWriteTime(full);
                map[key] = c;
            }
            catch { }
        }

        static void CheckFolder(Dictionary<string, OldCandidate> map, string dir)
        {
            AddCandidate(map, dir);
            try
            {
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    AddCandidate(map, sub);
                    string name = Path.GetFileName(sub);
                    if (name.IndexOf("PenRadial", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("圆盘", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        name.IndexOf("魔幻轮盘", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        try
                        {
                            foreach (string sub2 in Directory.GetDirectories(sub)) AddCandidate(map, sub2);
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        static void ScanShortcuts(Dictionary<string, OldCandidate> map, string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
            try
            {
                foreach (string lnk in Directory.GetFiles(dir, "*.lnk", SearchOption.AllDirectories))
                {
                    string target = ShortcutTarget(lnk);
                    if (string.IsNullOrEmpty(target)) continue;
                    string targetName = Path.GetFileName(target);
                    bool isOurExe = false;
                    foreach (string exeName in ExeNames)
                    {
                        if (targetName.Equals(exeName, StringComparison.OrdinalIgnoreCase)) { isOurExe = true; break; }
                    }
                    if (!isOurExe) continue;
                    string folder = Path.GetDirectoryName(target);
                    if (!string.IsNullOrEmpty(folder)) AddCandidate(map, folder);
                }
            }
            catch { }
        }

        public static List<OldCandidate> DetectOldCandidates()
        {
            Dictionary<string, OldCandidate> map = new Dictionary<string, OldCandidate>(StringComparer.OrdinalIgnoreCase);

            try
            {
                foreach (Process p in FindRunningApps())
                {
                    try
                    {
                        string file = p.MainModule.FileName;
                        if (!string.IsNullOrEmpty(file)) AddCandidate(map, Path.GetDirectoryName(file));
                    }
                    catch { }
                }
            }
            catch { }

            List<string> roots = new List<string>();
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"));
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PenRadial"));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), Brand));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PenRadial"));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Brand));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PenRadial"));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Brand));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "PenRadial"));
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), Brand));
            roots.Add(Path.GetDirectoryName(Application.ExecutablePath));
            try
            {
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
            }
            catch { }

            foreach (string root in roots)
            {
                if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) continue;
                CheckFolder(map, root);
            }

            ScanShortcuts(map, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
            ScanShortcuts(map, Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
            ScanShortcuts(map, Environment.GetFolderPath(Environment.SpecialFolder.Programs));
            ScanShortcuts(map, Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms));

            List<OldCandidate> list = new List<OldCandidate>(map.Values);
            list.Sort(delegate(OldCandidate a, OldCandidate b)
            {
                if (a.HasConfig != b.HasConfig) return a.HasConfig ? -1 : 1;
                int t = b.Time.CompareTo(a.Time);
                if (t != 0) return t;
                return string.Compare(a.Dir, b.Dir, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        public static void Install(string targetDir, string oldDir, bool useOldSettings, bool killRunning,
            bool updateStartup, bool createDesktopShortcut, bool createStartMenuShortcut, bool launch,
            Action<int, string> progress, Action<string> log)
        {
            if (string.IsNullOrEmpty(targetDir)) throw new Exception("没有指定安装位置。");
            targetDir = Path.GetFullPath(targetDir);
            Directory.CreateDirectory(targetDir);

            if (killRunning && AnyPenRadialRunning())
            {
                CloseRunningPenRadial();
                if (AnyPenRadialRunning()) throw new Exception("歪的魔幻轮盘正在运行，请先退出后再安装。");
            }

            if (useOldSettings && !string.IsNullOrEmpty(oldDir))
            {
                CopyOldSettings(oldDir, targetDir);
            }

            if (log != null) log("提取程序文件到：" + targetDir);
            ExtractPayload(targetDir, progress);

            string legacyExe = Path.Combine(targetDir, LegacyExeName);
            if (File.Exists(legacyExe))
            {
                try { File.Delete(legacyExe); } catch { }
            }
            RemoveLegacyShortcuts();
            if (updateStartup) RetargetStartupShortcut(targetDir);
            CreateShortcuts(targetDir, createDesktopShortcut, createStartMenuShortcut);
            RetargetPinnedShortcuts(targetDir);
            if (log != null) log("安装完成。");

            if (launch)
            {
                string exe = Path.Combine(targetDir, NewExeName);
                if (File.Exists(exe))
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = exe;
                    psi.WorkingDirectory = targetDir;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
            }
        }
    }

    public class SetupForm : Form
    {
        PictureBox banner;
        ComboBox oldCombo;
        Label oldInfo;
        CheckBox useOldChk;
        Button chooseOldBtn;
        TextBox targetBox;
        Button browseTargetBtn;
        CheckBox desktopChk;
        CheckBox startMenuChk;
        CheckBox launchChk;
        Label statusLabel;
        ProgressBar progressBar;
        Button installBtn;
        Button cancelBtn;
        List<OldCandidate> candidates = new List<OldCandidate>();
        bool filling;
        bool targetEdited;
        bool scanning;
        bool installing;

        Color Bg = Color.FromArgb(244, 248, 253);
        Color Card = Color.White;
        Color TextColor = Color.FromArgb(31, 42, 55);
        Color SubColor = Color.FromArgb(100, 116, 139);
        Color Accent = Color.FromArgb(59, 130, 246);
        Color Border = Color.FromArgb(213, 226, 241);

        public SetupForm()
        {
            Text = "歪的魔幻轮盘 安装程序";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(680, 602);
            BackColor = Bg;
            ForeColor = TextColor;
            Font = new Font("Microsoft YaHei UI", 9f);

            banner = new PictureBox();
            banner.SetBounds(0, 0, 680, 121);
            banner.SizeMode = PictureBoxSizeMode.StretchImage;
            banner.BackColor = Bg;
            Controls.Add(banner);
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("banner"))
                {
                    if (s != null)
                    {
                        using (Image img = Image.FromStream(s)) banner.Image = new Bitmap(img);
                    }
                }
            }
            catch { }

            Label title = MakeLabel("安装 歪的魔幻轮盘 最新版", 24, 134, 620, 28);
            title.Font = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold);
            Controls.Add(title);
            Label sub = MakeLabel("安装程序会自动保留旧版设置，不会覆盖你的圆盘和热键配置。", 24, 162, 632, 32);
            sub.ForeColor = SubColor;
            Controls.Add(sub);

            GroupBox oldGroup = new GroupBox();
            oldGroup.Text = "旧版程序与设置";
            oldGroup.SetBounds(20, 198, 640, 132);
            oldGroup.BackColor = Card;
            oldGroup.ForeColor = TextColor;
            Controls.Add(oldGroup);

            Label oldLabel = MakeLabel("找到的旧版：", 12, 26, 90, 20);
            oldGroup.Controls.Add(oldLabel);
            oldCombo = new ComboBox();
            oldCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            oldCombo.SetBounds(102, 22, 400, 26);
            oldCombo.DropDownWidth = 620;
            oldCombo.SelectedIndexChanged += delegate { OldSelectionChanged(); };
            oldGroup.Controls.Add(oldCombo);
            chooseOldBtn = new Button();
            chooseOldBtn.Text = "选择旧版文件夹…";
            chooseOldBtn.SetBounds(510, 21, 116, 28);
            chooseOldBtn.Click += delegate { ChooseOldFolder(); };
            oldGroup.Controls.Add(chooseOldBtn);

            oldInfo = MakeLabel("", 12, 58, 610, 36);
            oldInfo.ForeColor = SubColor;
            oldGroup.Controls.Add(oldInfo);

            useOldChk = new CheckBox();
            useOldChk.Text = "保留并迁移旧版设置";
            useOldChk.SetBounds(14, 98, 320, 24);
            useOldChk.Checked = true;
            useOldChk.Enabled = false;
            useOldChk.CheckedChanged += delegate { OldSelectionChanged(); };
            oldGroup.Controls.Add(useOldChk);

            GroupBox targetGroup = new GroupBox();
            targetGroup.Text = "安装位置";
            targetGroup.SetBounds(20, 342, 640, 86);
            targetGroup.BackColor = Card;
            targetGroup.ForeColor = TextColor;
            Controls.Add(targetGroup);

            targetBox = new TextBox();
            targetBox.SetBounds(12, 24, 506, 26);
            targetBox.TextChanged += delegate
            {
                if (!filling) targetEdited = true;
            };
            targetGroup.Controls.Add(targetBox);
            browseTargetBtn = new Button();
            browseTargetBtn.Text = "更改…";
            browseTargetBtn.SetBounds(524, 23, 96, 26);
            browseTargetBtn.Click += delegate { ChooseTargetFolder(); };
            targetGroup.Controls.Add(browseTargetBtn);
            Label targetNote = MakeLabel("默认沿用旧版文件夹；旧设置原样保留。改到新目录时会把旧设置带过去。", 12, 56, 610, 20);
            targetNote.ForeColor = SubColor;
            targetGroup.Controls.Add(targetNote);

            desktopChk = MakeCheck("创建桌面快捷方式", 24, 438, 200, true);
            Controls.Add(desktopChk);
            startMenuChk = MakeCheck("创建开始菜单快捷方式", 238, 438, 230, true);
            Controls.Add(startMenuChk);
            launchChk = MakeCheck("安装后启动 歪的魔幻轮盘", 488, 438, 190, true);
            Controls.Add(launchChk);

            statusLabel = MakeLabel("准备安装", 24, 470, 632, 20);
            statusLabel.ForeColor = SubColor;
            Controls.Add(statusLabel);
            progressBar = new ProgressBar();
            progressBar.SetBounds(24, 494, 632, 10);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            Controls.Add(progressBar);

            installBtn = new Button();
            installBtn.Text = "安装";
            installBtn.SetBounds(480, 544, 112, 34);
            installBtn.BackColor = Accent;
            installBtn.ForeColor = Color.White;
            installBtn.FlatStyle = FlatStyle.Flat;
            installBtn.FlatAppearance.BorderSize = 0;
            installBtn.UseVisualStyleBackColor = false;
            installBtn.Click += delegate { StartInstall(); };
            Controls.Add(installBtn);

            cancelBtn = new Button();
            cancelBtn.Text = "取消";
            cancelBtn.SetBounds(604, 544, 56, 34);
            cancelBtn.Click += delegate { Close(); };
            Controls.Add(cancelBtn);

            AcceptButton = installBtn;
            CancelButton = cancelBtn;
            Shown += delegate { BeginScan(); };
            FormClosing += delegate(object sender, FormClosingEventArgs e)
            {
                if (installing)
                {
                    e.Cancel = true;
                }
            };
        }

        Label MakeLabel(string text, int x, int y, int w, int h)
        {
            Label l = new Label();
            l.Text = text;
            l.SetBounds(x, y, w, h);
            l.BackColor = Bg;
            l.ForeColor = TextColor;
            return l;
        }

        CheckBox MakeCheck(string text, int x, int y, int w, bool value)
        {
            CheckBox c = new CheckBox();
            c.Text = text;
            c.SetBounds(x, y, w, 24);
            c.Checked = value;
            c.BackColor = Bg;
            c.ForeColor = TextColor;
            return c;
        }

        void SetStatus(string text)
        {
            statusLabel.Text = text ?? "";
        }

        void SetTarget(string dir)
        {
            filling = true;
            try { targetBox.Text = dir ?? ""; }
            finally { filling = false; }
        }

        void BeginScan()
        {
            if (scanning) return;
            scanning = true;
            oldCombo.Enabled = false;
            chooseOldBtn.Enabled = false;
            installBtn.Enabled = false;
            SetStatus("正在查找旧版程序和设置，请稍候…");
            Thread t = new Thread(delegate()
            {
                List<OldCandidate> found = null;
                try { found = InstallerEngine.DetectOldCandidates(); } catch { found = new List<OldCandidate>(); }
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        scanning = false;
                        oldCombo.Enabled = true;
                        chooseOldBtn.Enabled = true;
                        installBtn.Enabled = true;
                        PopulateCandidates(found);
                        SetStatus("准备安装");
                    });
                }
                catch { }
            });
            t.IsBackground = true;
            try { t.SetApartmentState(ApartmentState.STA); } catch { }
            t.Start();
        }

        void PopulateCandidates(List<OldCandidate> found)
        {
            candidates = found ?? new List<OldCandidate>();
            filling = true;
            try
            {
                oldCombo.Items.Clear();
                foreach (OldCandidate c in candidates) oldCombo.Items.Add(c);
                int pick = -1;
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (candidates[i].HasConfig) { pick = i; break; }
                }
                if (pick < 0 && candidates.Count > 0) pick = 0;
                oldCombo.SelectedIndex = pick;
            }
            finally { filling = false; }
            useOldChk.Enabled = candidates.Count > 0;
            useOldChk.Checked = candidates.Count > 0;
            if (candidates.Count == 0)
            {
                SetTarget(InstallerEngine.DefaultInstallDir);
                targetEdited = false;
            }
            UpdateOldInfo();
            if (!targetEdited)
            {
                string dir = SelectedOldDir();
                if (string.IsNullOrEmpty(dir)) dir = InstallerEngine.DefaultInstallDir;
                SetTarget(dir);
            }
        }

        string SelectedOldDir()
        {
            if (!useOldChk.Checked) return null;
            OldCandidate c = oldCombo.SelectedItem as OldCandidate;
            if (c == null) return null;
            return c.Dir;
        }

        void OldSelectionChanged()
        {
            if (filling) return;
            if (candidates.Count == 0) useOldChk.Enabled = false;
            else if (!useOldChk.Enabled) useOldChk.Enabled = true;
            if (!targetEdited)
            {
                string dir = SelectedOldDir();
                if (string.IsNullOrEmpty(dir)) dir = InstallerEngine.DefaultInstallDir;
                SetTarget(dir);
            }
            UpdateOldInfo();
        }

        void UpdateOldInfo()
        {
            if (candidates.Count == 0)
            {
                oldInfo.Text = "没有自动找到旧版。请点“选择旧版文件夹…”，选中旧版程序所在文件夹；或者直接安装到默认位置。";
                return;
            }
            if (!useOldChk.Checked)
            {
                oldInfo.Text = "不导入旧版设置。安装位置可在上面更改。";
                return;
            }
            OldCandidate c = oldCombo.SelectedItem as OldCandidate;
            if (c == null)
            {
                oldInfo.Text = "请选择一个旧版文件夹。";
                return;
            }
            if (c.HasConfig)
                oldInfo.Text = "将保留旧设置：" + c.ConfigText;
            else
                oldInfo.Text = "找到了旧版程序，但没有找到设置文件。旧版可能没有保存过设置。";
        }

        void ChooseOldFolder()
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择旧版程序或旧设置所在的文件夹";
                dlg.ShowNewFolderButton = false;
                OldCandidate current = oldCombo.SelectedItem as OldCandidate;
                if (current != null) dlg.SelectedPath = current.Dir;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string dir = dlg.SelectedPath;
                if (!File.Exists(Path.Combine(dir, InstallerEngine.NewExeName)) &&
                    !File.Exists(Path.Combine(dir, InstallerEngine.LegacyExeName)) &&
                    !File.Exists(Path.Combine(dir, "PenRadial.json")) &&
                    !File.Exists(Path.Combine(dir, "PenRadial.ini")))
                {
                    if (MessageBox.Show(this, "这个文件夹里没有找到旧版程序或旧设置文件。\n仍要继续使用这个文件夹吗？",
                        "歪的魔幻轮盘 安装程序", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }
                OldCandidate c = new OldCandidate();
                c.Dir = Path.GetFullPath(dir).TrimEnd('\\');
                c.ConfigText = InstallerEngine.ConfigInfo(c.Dir);
                c.HasConfig = c.ConfigText.Length > 0;
                c.Time = InstallerEngine.LastWriteTime(c.Dir);
                candidates.Insert(0, c);
                filling = true;
                try
                {
                    oldCombo.Items.Insert(0, c);
                    oldCombo.SelectedIndex = 0;
                }
                finally { filling = false; }
                useOldChk.Enabled = true;
                useOldChk.Checked = true;
                if (!targetEdited) SetTarget(c.Dir);
                UpdateOldInfo();
                SetStatus("已选择旧版文件夹");
            }
        }

        void ChooseTargetFolder()
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择歪的魔幻轮盘的安装文件夹";
                dlg.ShowNewFolderButton = true;
                dlg.SelectedPath = targetBox.Text;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                targetEdited = true;
                SetTarget(dlg.SelectedPath);
            }
        }

        string EffectiveTarget()
        {
            string target = (targetBox.Text ?? "").Trim();
            if (target.Length == 0) target = InstallerEngine.DefaultInstallDir;
            return target;
        }

        void StartInstall()
        {
            if (installing) return;
            string target = EffectiveTarget();
            string oldDir = SelectedOldDir();
            bool useOld = useOldChk.Checked && !string.IsNullOrEmpty(oldDir);
            if (useOld && targetEdited && !InstallerEngine.SameDir(oldDir, target))
            {
                if (MessageBox.Show(this, "将把旧设置复制到新的安装文件夹。目标文件夹里已有设置时会保留目标现有的设置。\n继续吗？",
                    "歪的魔幻轮盘 安装程序", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
            }
            if (InstallerEngine.AnyPenRadialRunning())
            {
                if (MessageBox.Show(this, "安装前需要关闭正在运行的歪的魔幻轮盘（托盘里的也要退出）。未保存的界面修改会丢失。\n现在关闭并继续安装吗？",
                    "歪的魔幻轮盘 安装程序", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }
            installing = true;
            installBtn.Enabled = false;
            chooseOldBtn.Enabled = false;
            oldCombo.Enabled = false;
            browseTargetBtn.Enabled = false;
            useOldChk.Enabled = false;
            desktopChk.Enabled = false;
            startMenuChk.Enabled = false;
            launchChk.Enabled = false;
            cancelBtn.Enabled = false;
            progressBar.Value = 0;
            SetStatus("正在安装…");
            Application.DoEvents();

            try
            {
                InstallerEngine.Install(target, oldDir, useOld, true, true, desktopChk.Checked, startMenuChk.Checked, false, delegate(int percent, string file)
                {
                    progressBar.Value = Math.Max(0, Math.Min(100, percent));
                    SetStatus("正在安装：" + file);
                    Application.DoEvents();
                }, null);
            }
            catch (Exception ex)
            {
                installing = false;
                installBtn.Enabled = true;
                chooseOldBtn.Enabled = true;
                oldCombo.Enabled = true;
                browseTargetBtn.Enabled = true;
                useOldChk.Enabled = candidates.Count > 0;
                desktopChk.Enabled = true;
                startMenuChk.Enabled = true;
                launchChk.Enabled = true;
                cancelBtn.Enabled = true;
                SetStatus("安装失败");
                MessageBox.Show(this, "安装失败：\n" + ex.Message, "歪的魔幻轮盘 安装程序", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            progressBar.Value = 100;
            SetStatus("安装完成，旧设置已保留。");
            installing = false;
            bool launch = launchChk.Checked;
            string targetExe = Path.Combine(target, InstallerEngine.NewExeName);
            MessageBox.Show(this, "歪的魔幻轮盘 最新版已安装完成。\n旧版设置文件已保留，首次打开新版会自动迁移。",
                "歪的魔幻轮盘 安装程序", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (launch && File.Exists(targetExe))
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = targetExe;
                    psi.WorkingDirectory = target;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }
                catch { }
            }
            Close();
        }
    }

    public static class Program
    {
        static string ArgValue(string[] args, string key)
        {
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (string.Equals(args[i], key, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
            }
            return null;
        }

        static bool HasArg(string[] args, string key)
        {
            foreach (string a in args)
            {
                if (string.Equals(a, key, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        static string SilentLogPath
        {
            get { return Path.Combine(Path.GetTempPath(), "PenRadialSetup.log"); }
        }

        static void SilentLog(string message)
        {
            try { File.AppendAllText(SilentLogPath, message + Environment.NewLine, Encoding.UTF8); } catch { }
        }

        [STAThread]
        static int Main(string[] args)
        {
            if (HasArg(args, "/silent"))
            {
                try
                {
                    SilentLog("silent args: " + string.Join(" | ", args));
                    string target = ArgValue(args, "/target");
                    if (string.IsNullOrEmpty(target)) target = InstallerEngine.DefaultInstallDir;
                    string oldDir = ArgValue(args, "/old");
                    bool useOld = !string.IsNullOrEmpty(oldDir);
                    bool kill = HasArg(args, "/kill");
                    bool shortcuts = HasArg(args, "/shortcuts");
                    bool launch = !HasArg(args, "/nolaunch");
                    InstallerEngine.Install(target, oldDir, useOld, kill, HasArg(args, "/startup"), shortcuts, shortcuts, launch, null, SilentLog);
                    return 0;
                }
                catch (Exception ex)
                {
                    SilentLog("silent error: " + ex.ToString());
                    return 1;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SetupForm());
            return 0;
        }
    }
}
