using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PenRadial
{
    public class TutorialTopic
    {
        public string Id;
        public string Title;
        public string Tip;
        public string Detail;
        public string Example;

        public string TooltipText
        {
            get
            {
                string text = "【" + Title + "】\r\n" + Tip;
                if (!string.IsNullOrEmpty(Example)) text += "\r\n例：" + Example;
                return text;
            }
        }
    }

    public static class TutorialCatalog
    {
        static readonly List<TutorialTopic> topics = Build();

        public static List<TutorialTopic> All
        {
            get { return topics; }
        }

        public static TutorialTopic Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (TutorialTopic t in topics)
            {
                if (string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase)) return t;
            }
            return null;
        }

        public static TutorialTopic Credits
        {
            get { return Get("credits"); }
        }

        static TutorialTopic Topic(string id, string title, string tip, string detail, string example)
        {
            TutorialTopic t = new TutorialTopic();
            t.Id = id;
            t.Title = title;
            t.Tip = tip;
            t.Detail = detail;
            t.Example = example;
            return t;
        }

        static List<TutorialTopic> Build()
        {
            List<TutorialTopic> list = new List<TutorialTopic>();

            list.Add(Topic("pinCloseCsp", "置顶：哪些操作要先关 CSP",
                "保存并同步、生成新快捷键、恢复 CSP 备份前，先在 CSP 里保存并退出。",
                "必须先保存并关闭 CSP：① 保存并同步到 CSP；② 自动补全、CSP 功能库、自动动作在需要生成新快捷键时；③ 恢复 CSP 备份。只是绑定已有快捷键、检查冲突、查看备份列表、绑定管理，通常可以开着 CSP。",
                "先把需要生成的功能都选好或录好 → 在 CSP 里保存并退出 → 回软件一次性做同步或自动补全 → 重新打开 CSP。"));

            list.Add(Topic("pinImportWorkspace", "置顶：导入/切换 CSP 工作区",
                "软件跟随 CSP 当前工作区；要换工作区，先在 CSP 的「窗口 → 工作区」里导入/切换。",
                "软件自己没有“导入工作区”按钮；它读取的是 CSP 当前工作区。要使用另一个工作区：在 CSP 顶部菜单「窗口 → 工作区」选择已登记或要导入的工作区，并按提示确认；切好后再回软件做同步或自动补全。如果是恢复本软件自动备份的 CSP 工作区，用「CSP 工具 → CSP 备份/还原」，恢复前也要保存并关闭 CSP。",
                "软件里还是旧工作区的快捷键：先在 CSP 里「窗口 → 工作区」切到目标工作区，再回软件点自动补全或保存并同步。"));

            list.Add(Topic("pinCspReloadWorkspace", "置顶：设置快捷键后让 CSP 生效",
                "先保存并关闭 CSP 再设置；重新打开 CSP 即可生效。软件会同时写入 CSP 启动读取的快捷键文件。",
                "CSP 的快捷键保存在工作区里，但启动时读取的是当前快捷键文件。以前只写工作区，重启 CSP 不会自动生效；现在保存并同步、自动补全或功能库写入快捷键时，会同时写入工作区、Modified 副本和当前快捷键文件，重新打开 CSP 就能直接生效。如果重开后仍然没出现：在 CSP 顶部菜单「窗口 → 工作区 → 重新读取当前工作区」（繁体界面是「視窗 → 工作區 → 重新讀取目前工作區」），弹窗里确认「捷徑設定」勾着，点 OK。CSP 不会自动监听外部程序对工作区的修改。",
                "设置「影片」和「连续图像」的快捷键 → 保存并退出 CSP → 重新打开 CSP → 快捷键设置里应直接出现 Ctrl+Alt+Shift+A / Ctrl+Alt+Shift+B；若没出现，再做「窗口 → 工作区 → 重新读取当前工作区」。"));

            list.Add(Topic("install", "安装与升级",
                "用安装版升级会寻找旧版目录并保留设置；没找到就手动选旧版文件夹。",
                "双击安装版升级时，程序会自动寻找旧版的位置，并把旧设置保留下来。安装程序默认装回旧版文件夹，也可以改到新文件夹；旧设置会被带过去。",
                "旧版目录一般有旧程序和旧设置。运行安装版，看到旧版目录后直接点安装；如果没看到，就点「选择旧版文件夹…」手动选中旧版所在文件夹。"));

            list.Add(Topic("profiles", "圆盘列表",
                "每个圆盘有独立热键；可新建、复制、删除，拖动列表可排序。",
                "左边是圆盘列表。每个圆盘独立保存 8 个扇区和自己的热键；新建后按需要改，复制会复制整个圆盘。",
                "想给画画一套、修图一套：点「新建」做第二个圆盘，再分别录不同的热键。"));

            list.Add(Topic("hotkey", "圆盘热键",
                "点「录制热键」后按下组合键；按 Esc 取消。",
                "热键是唤出圆盘的总开关。不同圆盘可以各用自己的热键；两个圆盘不能用同一个热键。圆盘打开后，W/E/D/C/X/Z/A/Q 是八个方向键；如果把其中一个设成圆盘热键，它会只负责开关，不再作为这个圆盘的方向键（其余方向键和鼠标照常可用）。想 8 个方向都能按，建议换一个不带冲突的热键。",
                "点「录制热键」→按 Ctrl+Alt+Space；在 CSP 里按住它，圆盘就会出现在鼠标位置。"));

            list.Add(Topic("hotkeyDirectionConflict", "方向键冲突（例如 Q 热键）",
                "圆盘打开时 W/E/D/C/X/Z/A/Q 是八个方向键；其中一个当圆盘热键后，只负责开关，不能再选那个方向。",
                "例如 4 盘把 Q 设为热键：按住 Q 打开圆盘后，Q 已经按着当开关，不能再按一次 Q 选方向；其余 W/E/D/C/X/Z/A 和鼠标照常可以选方向。Esc 是关闭圆盘，不是“启用八个方向键”的开关。想让八个方向都能用键盘按，给这个圆盘换一个不是这八个键的热键。",
                "4 盘的 Q 方向用不了：用鼠标选那个方向，或者把 4 盘热键换成 F1 等非方向键。"));

            list.Add(Topic("sectorLabel", "扇区标签",
                "点一下空标签可以选 CSP 功能；已有文字时只会进入编辑。",
                "8 行对应圆盘的 8 个方向。标签是给人看的名字；空标签点一下会打开 CSP 功能库，选中功能后会直接填入这个扇区。",
                "第一个扇区标签空着，点一下选「重做」；CSP 里已有快捷键会沿用，没有会生成一个。"));

            list.Add(Topic("sectorCombo", "扇区快捷键",
                "点「录制」或「清空」设置按键；按 Esc 取消。",
                "这是这个扇区实际发出的组合键。标签为空时，录制到能识别的 CSP 快捷键还会自动补全功能名。",
                "想让上方扇区做撤销：标签写「撤销」，点录制按 Ctrl+Z，然后点保存并应用。"));

            list.Add(Topic("reorder", "拖动排序",
                "拖行前「≡」换扇区方向；拖左侧圆盘换顺序。",
                "每个圆盘的 8 个扇区按顺时针从正上方开始排列。拖到别的位置只是换方向，不改快捷键内容。",
                "把「重做」这一行拖到第一行，它在圆盘里就位于最上方。"));

            list.Add(Topic("whitelist", "程序白名单",
                "留空=所有程序；填了就只在指定程序生效，其他软件里按键照常输入。",
                "白名单用来限制圆盘热键在哪些程序里弹出圆盘。下拉列表来自当前正在运行的程序；要添加 CSP，先打开 CSP，再把设置窗口关闭后重开以刷新列表。白名单以外的软件里，圆盘热键会照常输入，不会被吃掉。",
                "先留空测试。确认好用后，如果只希望在 CSP 里用，打开 CSP，重开设置，选中 CLIPStudioPaint 点添加；这样在记事本等软件里按圆盘热键会正常打字。"));

            list.Add(Topic("mode", "呼出模式",
                "按住=松开热键执行；切换=按一次显示、再按一次隐藏。",
                "按住模式下，热键按住时圆盘出现，选好扇区后松开热键执行。切换模式适合不方便一直按住热键的操作。",
                "想按住热键再选方向：保持「按住热键」；想点一下再慢慢选：改成「按一次显示」。"));

            list.Add(Topic("skin", "皮肤",
                "四套皮肤，会同时改变窗口、标题图、圆盘配色。",
                "全局页的皮肤决定整个界面的配色和标题插画。选好后要点保存并应用。",
                "白天用「晴空浅色」，晚上用「深空霓虹」；选完后点「保存并应用」。"));

            list.Add(Topic("font", "字体",
                "默认跟随皮肤；也可以固定用思源黑体、霞鹜文楷或思源宋体。",
                "字体有四种选择：跟随皮肤、思源黑体、霞鹜文楷、思源宋体。字体文件已经内置，不需要安装到系统；选完后保存并应用。",
                "想在手绘画室皮肤下固定用霞鹜文楷：全局页字体选「霞鹜文楷」→保存并应用。"));

            list.Add(Topic("sliders", "半径与透明度",
                "调圆盘的大小和透明程度。",
                "半径越大，圆盘越大；透明度越低，圆盘越淡。改完保存并应用；也可以点预览马上看效果。",
                "圆盘挡住画面：把半径调小一点，或把透明度降到 70%。"));

            list.Add(Topic("startup", "开机自启",
                "勾选后登录 Windows 会自动后台运行，热键随时可用。",
                "勾选并保存后，Windows 启动文件夹会有一个快捷方式；取消勾选会移除它。",
                "想开机就能直接用圆盘：勾选「开机自启」→保存并应用。"));

            list.Add(Topic("save", "保存并应用",
                "所有设置改完都点这个按钮；只关窗口不会保存或退出。",
                "保存并应用会把圆盘和窗口设置写入配置文件，并立即生效。多数设置不会自动生效。",
                "换了字体但界面没变？回到全局页点「保存并应用」。"));

            list.Add(Topic("preview", "预览圆盘",
                "在当前鼠标位置显示圆盘，检查方向、标签和大小。",
                "预览会使用当前正在编辑的圆盘，不需要先保存，适合调整完马上试看。",
                "改完「镜像翻转」的方向后点预览，把鼠标移到对应方向看是否选对。"));

            list.Add(Topic("wheel", "日常使用",
                "按住热键→移向扇区→松开；轻点热键=原按键。方向键也可直接选。",
                "按住模式下，圆盘会在光标处出现。移动鼠标选扇区后松开热键执行；鼠标停在中心松开或点中心是取消。切换模式下，再按一次同一热键隐藏。",
                "按住圆盘热键，鼠标移到上方「镜像翻转」扇区后松开；或者按住热键时直接按 W 也会执行上方扇区。"));

            list.Add(Topic("cspLibrary", "CSP 功能库",
                "从全局页多选功能，或点空标签单选功能填入扇区。",
                "功能库会列出 CSP 自动动作、工具，以及 CSP 快捷键设置里的全部 925 个菜单命令。菜单命令按 CSP 的多层分类整理，可以先按类型、分类筛选，或直接搜索名称、分类、命令 ID。工具除了内置常用工具，还会读取 CSP 当前工具面板的一级工具组；在 CSP 里新增或删除工具后，点底部的「刷新工具列表」重新读取，不用重启圆盘。如果软件提示找不到新工具，先在 CSP 里保存并正常关闭一次，让 CSP 把新工具写进当前工作区，再打开功能库刷新。选中的功能会绑定到圆盘；菜单命令/自动动作没有快捷键时会生成一个并写入 CSP（生成前需要关闭 CSP）；工具在 CSP 里只支持单键，自动生成时只用字母键盘右半边（YUIOPHJKLNM）；右侧键已被别的工具占用时会先问你是否替换，并告知会替换哪个功能。圆盘正在用的键不会碰。",
                "全局页点「CSP 功能库…」，搜索「GIF」，或打开「分类」选「菜单命令 / 文件 / 导出动画」，选中「动画GIF」后点应用；如果生成快捷键，按提示先关闭 CSP。"));

            list.Add(Topic("autoComplete", "自动补全快捷键",
                "按标签或组合键识别功能，复用现有快捷键；菜单命令/自动动作没有时才生成复杂组合键，工具只用字母键盘右半边（YUIOPHJKLNM）的单键。",
                "自动补全会扫描还没绑定 CSP 的扇区。标签能匹配就按标签识别（菜单命令现在覆盖 CSP 快捷键设置里的全部 925 个）；标签空但填了组合键，会按 CSP 当前快捷键反查功能名。工具的快捷键在 CSP 里只支持单个按键，自动生成时只用字母键盘右半边（YUIOPHJKLNM）：先用空闲的；都已被 CSP 工具占用时，会问你是否替换，并告诉你会替换掉哪个功能的这个键——确认后原功能会失去这个键。圆盘里正在用的键不会碰，也不会用左半边或数字。",
                "标签写「重做」、组合键空着，点自动补全：CSP 里已有快捷键就绑定，没有就生成一个新的。"));

            list.Add(Topic("reverse", "快捷键反查",
                "标签空着、填了组合键，再点自动补全，就能反查功能名。",
                "反查只在标签为空时自动填入；标签已经有字不会被覆盖。录制组合键时也会尝试识别。",
                "标签留空，组合键录 Ctrl+Z，点自动补全；标签会被填成「撤销」并绑定。"));

            list.Add(Topic("cspSync", "保存并同步到 CSP",
                "把圆盘已绑定扇区的组合键写入 CSP；先保存并关闭 CSP。",
                "同步时，程序把已绑定 CSP 功能的扇区组合键写进 CSP 当前工作区。只改已绑定的扇区；未绑定扇区不会写入。写之前会自动备份 CSP 工作区。",
                "在 CSP 保存并退出，再点「保存并同步到 CSP」；重新打开 CSP 后应直接生效。如没出现，再做「窗口 → 工作区 → 重新读取当前工作区」并确认「捷徑設定」，然后按住圆盘热键测试。"));

            list.Add(Topic("conflict", "检查快捷键冲突",
                "检查圆盘、CSP 和系统常用键是否冲突。",
                "它会找出扇区组合键重复、与圆盘热键冲突、在 CSP 中一个键对应多个功能等问题，并给出空闲示例。只检查，不会改设置。",
                "热键按了没反应，先点它看是否有别的程序占用了这个键。"));

            list.Add(Topic("binding", "绑定管理",
                "查看每个扇区绑定到哪个 CSP 功能，也可以解除绑定。",
                "如果标签和实际绑定的功能不一致，可以在这里选中该扇区解除绑定，再用功能库或自动补全重新绑定。解除只影响圆盘，不改 CSP。",
                "「镜像翻转」扇区误绑成「自由变换」：打开绑定管理→选中该扇区→解除绑定→回到圆盘页重新选择功能。"));

            list.Add(Topic("backup", "CSP 备份/还原",
                "自动写 CSP 前会备份；恢复只还原 CSP 工作区，不动圆盘设置。",
                "CSP 工具页可以查看自动生成的备份。恢复时要先保存并关闭 CSP；恢复后圆盘设置还是当前设置。",
                "同步后发现 CSP 里快捷键配错，先保存并关闭 CSP，再回来点「一键恢复最新备份」。"));

            list.Add(Topic("exit", "关闭窗口与退出",
                "关窗口只隐藏到托盘；「退出程序」才会停止热键。",
                "右上角关闭和「关闭窗口」都只是隐藏设置窗口，圆盘热键继续工作。想真正退出，用窗口里的「退出程序」或托盘菜单的「退出」。",
                "要暂时停用热键：点「退出程序」；想再次使用，双击桌面快捷方式即可。"));

            list.Add(Topic("pitfalls", "最容易错的点",
                "CSP 写入前要关 CSP；空标签才弹功能库；轻点热键=原按键。",
                "写入 CSP 前先保存并关闭 CSP；改完设置要点保存并应用；只有空标签才会弹出 CSP 功能库；按住模式下轻点热键等于原按键；白名单留空=所有程序。",
                "同步时报 CSP 正在运行→先关 CSP；点标签不弹功能库→标签里已经有字；字体没变→还没点保存并应用。"));

            list.Add(Topic("tutorial", "总教程索引",
                "打开这个索引；把鼠标停在任意功能上 2 秒，会弹出对应例子。",
                "设置窗口底部的「总教程索引」能看到全部主题。每个功能悬停 2 秒也会出现小教程，方便边用边看。",
                "把鼠标停在「自动补全快捷键」上 2 秒：先看一句玩法，再点索引看完整例子。"));

            list.Add(Topic("credits", "制作者：为什么是歪酱与 DeepSeek",
                "制作者：歪酱与 DeepSeek。",
                "制作者：我（歪酱）与 DeepSeek\r\n我负责出点子、反复试用、挑毛病；DeepSeek 负责写代码、做界面和测试。\r\n一个负责想，一个负责做，所以署名「歪酱与 DeepSeek」。",
                ""));

            return list;
        }
    }

    public static class TutorialService
    {
        static ToolTip tip;

        public static void Initialize()
        {
            if (tip != null) return;
            tip = new ToolTip();
            tip.InitialDelay = 2000;
            tip.ReshowDelay = 2000;
            tip.AutoPopDelay = 30000;
            tip.ShowAlways = true;
            tip.IsBalloon = false;
        }

        public static void Attach(Control control, string topicId)
        {
            if (control == null) return;
            TutorialTopic topic = TutorialCatalog.Get(topicId);
            if (topic == null) return;
            Initialize();
            tip.SetToolTip(control, topic.TooltipText);
        }

        public static void ShowIndex(IWin32Window owner, string startId)
        {
            using (TutorialDialog dlg = new TutorialDialog(startId))
            {
                dlg.ShowDialog(owner);
            }
        }

        public static bool ShowFirstRun(IWin32Window owner)
        {
            using (FirstRunTutorialDialog dlg = new FirstRunTutorialDialog())
            {
                dlg.ShowDialog(owner);
                return dlg.OpenFull;
            }
        }
    }

    public class FirstRunTutorialDialog : Form
    {
        bool openFull;

        public bool OpenFull
        {
            get { return openFull; }
        }

        public FirstRunTutorialDialog()
        {
            Text = "歪的魔幻轮盘 · 第一次使用";
            ClientSize = new Size(840, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Microsoft YaHei UI", 9f);

            Label title = new Label();
            title.Text = "第一次使用，先看这两件事";
            title.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            title.SetBounds(20, 18, 800, 36);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "这个提示只出现一次；以后想再看，点设置窗口底部的「总教程索引」。";
            sub.ForeColor = Color.DimGray;
            sub.SetBounds(22, 58, 790, 22);
            Controls.Add(sub);

            SkinCardPanel card1 = new SkinCardPanel();
            card1.SetBounds(20, 102, 800, 180);
            card1.Tag = 0;
            Controls.Add(card1);

            Label card1Title = new Label();
            card1Title.Text = "① 哪些操作要先关 CSP";
            card1Title.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
            card1Title.SetBounds(20, 14, 760, 28);
            card1.Controls.Add(card1Title);

            Label card1Body = new Label();
            card1Body.Text = "保存并同步、生成新快捷键、恢复 CSP 备份前，先在 CSP 里保存并退出。\r\n" +
                             "设置好后重开 CSP 即生效；若快捷键没出现：窗口 → 工作区 → 重新读取当前工作区，勾选「捷徑設定」。\r\n" +
                             "只绑定已有快捷键、查冲突、看备份列表、绑定管理，通常可以开着 CSP。";
            card1Body.UseMnemonic = false;
            card1Body.SetBounds(20, 48, 760, 118);
            card1.Controls.Add(card1Body);

            SkinCardPanel card2 = new SkinCardPanel();
            card2.SetBounds(20, 294, 800, 180);
            card2.Tag = 0;
            Controls.Add(card2);

            Label card2Title = new Label();
            card2Title.Text = "② 导入/切换 CSP 工作区";
            card2Title.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
            card2Title.SetBounds(20, 14, 760, 28);
            card2.Controls.Add(card2Title);

            Label card2Body = new Label();
            card2Body.Text = "软件跟随 CSP 当前工作区，没有单独的导入工作区按钮。\r\n" +
                             "换/导入：CSP 菜单「窗口 → 工作区」选目标工作区；恢复本软件的备份：CSP 工具 → CSP 备份/还原。\r\n" +
                             "例：软件里显示旧快捷键 → 先在 CSP 切到目标工作区 → 回软件自动补全或同步。";
            card2Body.UseMnemonic = false;
            card2Body.SetBounds(20, 48, 760, 118);
            card2.Controls.Add(card2Body);

            Label note = new Label();
            note.Text = "改完设置记得点「保存并应用」；鼠标停在任意功能上 2 秒也会出现小教程。";
            note.ForeColor = Color.DimGray;
            note.SetBounds(22, 494, 790, 44);
            Controls.Add(note);

            SkinButton fullBtn = new SkinButton();
            fullBtn.Text = "打开完整教程";
            fullBtn.Tag = "secondary";
            fullBtn.SetBounds(560, 558, 160, 36);
            fullBtn.Click += delegate
            {
                openFull = true;
                Close();
            };
            Controls.Add(fullBtn);

            SkinButton okBtn = new SkinButton();
            okBtn.Text = "知道了";
            okBtn.Tag = "primary";
            okBtn.SetBounds(730, 558, 90, 36);
            okBtn.Click += delegate { Close(); };
            Controls.Add(okBtn);

            AcceptButton = okBtn;
            CancelButton = okBtn;

            SkinManager.ApplyToForm(this);
        }
    }

    public class TutorialDialog : Form
    {
        ListBox topicList;
        Label detailTitle;
        Label detailText;
        Label exampleTitle;
        Label exampleText;
        Label creditsLabel;

        public TutorialDialog(string startId)
        {
            Text = "歪的魔幻轮盘 · 总教程索引";
            ClientSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Microsoft YaHei UI", 9f);

            Label title = new Label();
            title.Text = "总教程索引";
            title.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            title.SetBounds(20, 16, 500, 34);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = "把鼠标停在任意功能上 2 秒，也会出现对应的小教程和例子。";
            sub.ForeColor = Color.DimGray;
            sub.SetBounds(22, 50, 760, 22);
            Controls.Add(sub);

            topicList = SkinFields.MakeListBox(this, 20, 82, 292, 468);
            topicList.IntegralHeight = false;
            foreach (TutorialTopic topic in TutorialCatalog.All) topicList.Items.Add(topic.Title);

            SkinCardPanel card = new SkinCardPanel();
            card.SetBounds(326, 82, 554, 468);
            card.Tag = 0;
            Controls.Add(card);

            detailTitle = new Label();
            detailTitle.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
            detailTitle.SetBounds(20, 18, 514, 34);
            card.Controls.Add(detailTitle);

            detailText = new Label();
            detailText.SetBounds(20, 60, 514, 200);
            detailText.UseMnemonic = false;
            card.Controls.Add(detailText);

            exampleTitle = new Label();
            exampleTitle.Text = "例子";
            exampleTitle.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            exampleTitle.SetBounds(20, 272, 514, 24);
            card.Controls.Add(exampleTitle);

            exampleText = new Label();
            exampleText.SetBounds(20, 302, 514, 140);
            exampleText.UseMnemonic = false;
            card.Controls.Add(exampleText);

            creditsLabel = new Label();
            creditsLabel.Text = "制作者：歪酱与 DeepSeek";
            creditsLabel.ForeColor = Color.DimGray;
            creditsLabel.SetBounds(20, 604, 700, 20);
            Controls.Add(creditsLabel);

            SkinButton closeBtn = new SkinButton();
            closeBtn.Text = "关闭";
            closeBtn.SetBounds(790, 592, 90, 34);
            closeBtn.Click += delegate { Close(); };
            Controls.Add(closeBtn);
            CancelButton = closeBtn;

            topicList.SelectedIndexChanged += delegate
            {
                ShowTopic(topicList.SelectedIndex);
            };

            int start = 0;
            if (!string.IsNullOrEmpty(startId))
            {
                for (int i = 0; i < TutorialCatalog.All.Count; i++)
                {
                    if (string.Equals(TutorialCatalog.All[i].Id, startId, StringComparison.OrdinalIgnoreCase))
                    {
                        start = i;
                        break;
                    }
                }
            }
            if (topicList.Items.Count > 0)
            {
                topicList.SelectedIndex = start;
                ShowTopic(start);
            }

            SkinManager.ApplyToForm(this);
        }

        void ShowTopic(int index)
        {
            if (index < 0 || index >= TutorialCatalog.All.Count) return;
            TutorialTopic topic = TutorialCatalog.All[index];
            detailTitle.Text = topic.Title;
            detailText.Text = topic.Detail;
            bool hasExample = !string.IsNullOrEmpty(topic.Example);
            exampleTitle.Visible = hasExample;
            exampleText.Visible = hasExample;
            detailText.SetBounds(20, 60, 514, hasExample ? 200 : 360);
            if (hasExample)
            {
                exampleText.Text = topic.Example;
            }
            else
            {
                exampleText.Text = "";
            }
        }
    }
}
