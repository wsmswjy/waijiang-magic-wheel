using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PenRadial
{
    public class TutorialTopic
    {
        public string Id;

        public string Title
        {
            get { return L10n.T("tutorial.topic." + Id + ".title"); }
        }

        public string Tip
        {
            get { return L10n.T("tutorial.topic." + Id + ".tip"); }
        }

        public string Detail
        {
            get { return L10n.T("tutorial.topic." + Id + ".detail"); }
        }

        public string Example
        {
            get { return L10n.T("tutorial.topic." + Id + ".example"); }
        }

        public string TooltipText
        {
            get
            {
                string text = L10n.F("tutorial.tooltip.header", Title, Tip);
                string ex = Example;
                if (!string.IsNullOrEmpty(ex)) text += L10n.F("tutorial.tooltip.example", ex);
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

        static TutorialTopic Topic(string id)
        {
            TutorialTopic t = new TutorialTopic();
            t.Id = id;
            return t;
        }

        static List<TutorialTopic> Build()
        {
            List<TutorialTopic> list = new List<TutorialTopic>();
            string[] ids = new string[]
            {
                "pinCloseCsp",
                "pinImportWorkspace",
                "pinCspReloadWorkspace",
                "install",
                "profiles",
                "hotkey",
                "hotkeyDirectionConflict",
                "sectorLabel",
                "sectorCombo",
                "reorder",
                "whitelist",
                "mode",
                "skin",
                "font",
                "language",
                "sliders",
                "startup",
                "save",
                "preview",
                "wheel",
                "cspLibrary",
                "autoComplete",
                "reverse",
                "cspSync",
                "conflict",
                "binding",
                "backup",
                "exit",
                "pitfalls",
                "tutorial",
                "credits"
            };
            for (int i = 0; i < ids.Length; i++)
                list.Add(Topic(ids[i]));
            return list;
        }
    }

    public static class TutorialService
    {
        static ToolTip tip;
        static readonly Dictionary<Control, string> attached = new Dictionary<Control, string>();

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
            attached[control] = topicId;
            control.Disposed -= OnControlDisposed;
            control.Disposed += OnControlDisposed;
            tip.SetToolTip(control, topic.TooltipText);
        }

        static void OnControlDisposed(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c != null) attached.Remove(c);
        }

        public static void RefreshTooltips()
        {
            if (tip == null || attached.Count == 0) return;
            List<Control> dead = new List<Control>();
            foreach (KeyValuePair<Control, string> kv in attached)
            {
                if (kv.Key == null || kv.Key.IsDisposed)
                {
                    dead.Add(kv.Key);
                    continue;
                }
                TutorialTopic topic = TutorialCatalog.Get(kv.Value);
                if (topic != null) tip.SetToolTip(kv.Key, topic.TooltipText);
            }
            for (int i = 0; i < dead.Count; i++) attached.Remove(dead[i]);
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
            Text = L10n.T("tutorial.firstRun.title");
            ClientSize = new Size(840, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Microsoft YaHei UI", 9f);

            Label title = new Label();
            title.Text = L10n.T("tutorial.firstRun.heading");
            title.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            title.SetBounds(20, 18, 800, 36);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = L10n.T("tutorial.firstRun.sub");
            sub.ForeColor = Color.DimGray;
            sub.SetBounds(22, 58, 790, 28);
            Controls.Add(sub);

            SkinCardPanel card1 = new SkinCardPanel();
            card1.SetBounds(20, 102, 800, 180);
            card1.Tag = 0;
            Controls.Add(card1);

            Label card1Title = new Label();
            card1Title.Text = L10n.T("tutorial.firstRun.card1Title");
            card1Title.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
            card1Title.SetBounds(20, 14, 760, 28);
            card1.Controls.Add(card1Title);

            Label card1Body = new Label();
            card1Body.Text = L10n.T("tutorial.firstRun.card1Body");
            card1Body.UseMnemonic = false;
            card1Body.SetBounds(20, 48, 760, 122);
            card1.Controls.Add(card1Body);

            SkinCardPanel card2 = new SkinCardPanel();
            card2.SetBounds(20, 294, 800, 180);
            card2.Tag = 0;
            Controls.Add(card2);

            Label card2Title = new Label();
            card2Title.Text = L10n.T("tutorial.firstRun.card2Title");
            card2Title.Font = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold);
            card2Title.SetBounds(20, 14, 760, 28);
            card2.Controls.Add(card2Title);

            Label card2Body = new Label();
            card2Body.Text = L10n.T("tutorial.firstRun.card2Body");
            card2Body.UseMnemonic = false;
            card2Body.SetBounds(20, 48, 760, 122);
            card2.Controls.Add(card2Body);

            Label note = new Label();
            note.Text = L10n.T("tutorial.firstRun.note");
            note.ForeColor = Color.DimGray;
            note.SetBounds(22, 494, 790, 44);
            Controls.Add(note);

            SkinButton fullBtn = new SkinButton();
            fullBtn.Text = L10n.T("tutorial.firstRun.openFull");
            fullBtn.Tag = "secondary";
            fullBtn.SetBounds(520, 558, 195, 36);
            fullBtn.Click += delegate
            {
                openFull = true;
                Close();
            };
            Controls.Add(fullBtn);

            SkinButton okBtn = new SkinButton();
            okBtn.Text = L10n.T("tutorial.firstRun.ok");
            okBtn.Tag = "primary";
            okBtn.SetBounds(725, 558, 95, 36);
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
            Text = L10n.T("tutorial.dialog.title");
            ClientSize = new Size(920, 660);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Microsoft YaHei UI", 9f);

            Label title = new Label();
            title.Text = L10n.T("tutorial.dialog.heading");
            title.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            title.SetBounds(20, 16, 560, 34);
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = L10n.T("tutorial.dialog.sub");
            sub.ForeColor = Color.DimGray;
            sub.SetBounds(22, 50, 820, 22);
            Controls.Add(sub);

            topicList = SkinFields.MakeListBox(this, 20, 82, 310, 480);
            topicList.IntegralHeight = false;
            foreach (TutorialTopic topic in TutorialCatalog.All) topicList.Items.Add(topic.Title);

            SkinCardPanel card = new SkinCardPanel();
            card.SetBounds(344, 82, 556, 480);
            card.Tag = 0;
            Controls.Add(card);

            detailTitle = new Label();
            detailTitle.Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold);
            detailTitle.SetBounds(20, 18, 516, 36);
            card.Controls.Add(detailTitle);

            detailText = new Label();
            detailText.SetBounds(20, 60, 516, 220);
            detailText.UseMnemonic = false;
            card.Controls.Add(detailText);

            exampleTitle = new Label();
            exampleTitle.Text = L10n.T("tutorial.dialog.exampleTitle");
            exampleTitle.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            exampleTitle.SetBounds(20, 290, 516, 24);
            card.Controls.Add(exampleTitle);

            exampleText = new Label();
            exampleText.SetBounds(20, 318, 516, 142);
            exampleText.UseMnemonic = false;
            card.Controls.Add(exampleText);

            creditsLabel = new Label();
            creditsLabel.Text = L10n.T("tutorial.dialog.credits");
            creditsLabel.ForeColor = Color.DimGray;
            creditsLabel.SetBounds(20, 614, 700, 20);
            Controls.Add(creditsLabel);

            SkinButton closeBtn = new SkinButton();
            closeBtn.Text = L10n.T("common.close");
            closeBtn.SetBounds(800, 602, 100, 34);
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
            string ex = topic.Example;
            bool hasExample = !string.IsNullOrEmpty(ex);
            exampleTitle.Visible = hasExample;
            exampleText.Visible = hasExample;
            detailText.SetBounds(20, 60, 516, hasExample ? 220 : 380);
            exampleText.Text = hasExample ? ex : "";
        }
    }
}
