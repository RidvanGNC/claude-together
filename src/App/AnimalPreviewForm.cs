// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ClaudeTogether
{
    /// <summary>The animals (developer mode): a kind, one of its animals, male or female, grown or young; a picture that moves in every pose and from eight sides.</summary>
    sealed class AnimalPreviewForm : Form
    {
        static readonly string[] PoseNames = { "Standing", "Walking", "Runs", "Eating", "Drinking", "Sleeping", "Sitting", "Swimming" };

        ListBox kinds;
        ComboBox pose;
        NumericUpDown number;
        CheckBox male, young, turning;
        PicturePanel big, around;
        Label status;
        int heading = 1;
        double clock;
        readonly WinTimer timer = new WinTimer();

        public static AnimalPreviewForm Instance;

        public static void Open(IWin32Window owner)
        {
            if (Instance != null && !Instance.IsDisposed) { Instance.Show(); Instance.Activate(); return; }
            Instance = new AnimalPreviewForm();
            Instance.Show(owner);
        }

        public AnimalPreviewForm()
        {
            Text = Loc.T("Animal preview");
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Theme.S(900), Theme.S(660));
            MinimumSize = new Size(Theme.S(760), Theme.S(560));
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.F(9.5f, false);
            Build();
            kinds.SelectedIndex = 0;
            HandleCreated += delegate { UiWin.DarkTitle(Handle); };
            timer.Interval = 100;
            timer.Tick += delegate { if (Visible && WindowState != FormWindowState.Minimized) Advance(0.1); };
            timer.Start();
            FormClosed += delegate { timer.Stop(); timer.Dispose(); };
        }

        CheckBox Check(string text, bool on)
        {
            CheckBox c = new CheckBox();
            c.Text = text; c.ForeColor = Theme.Text; c.BackColor = Color.Transparent; c.Checked = on;
            return c;
        }

        Button Btn(string text, Action click)
        {
            Button b = new Button();
            b.Text = text; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderColor = Theme.Border; b.BackColor = Theme.Surface2; b.ForeColor = Theme.Text;
            b.Cursor = Cursors.Hand; b.UseVisualStyleBackColor = false;
            b.Click += delegate { click(); };
            return b;
        }

        void Build()
        {
            Panel top = new Panel(); top.Dock = DockStyle.Top; top.Height = Theme.S(48); top.BackColor = Theme.Surface;
            Label title = new Label(); title.Text = Loc.T("Animal preview"); title.Font = Theme.F(14f, true); title.ForeColor = Theme.Text; title.SetBounds(Theme.S(16), Theme.S(8), Theme.S(380), Theme.S(32)); top.Controls.Add(title);
            status = new Label(); status.ForeColor = Theme.Muted; status.TextAlign = ContentAlignment.MiddleRight; top.Controls.Add(status);
            top.Resize += delegate { status.SetBounds(top.Width - Theme.S(16 + 420), Theme.S(8), Theme.S(420), Theme.S(32)); };

            Panel left = new Panel(); left.Dock = DockStyle.Left; left.Width = Theme.S(220); left.BackColor = Theme.Bg; left.Padding = new Padding(Theme.S(12), Theme.S(10), Theme.S(6), Theme.S(10));
            kinds = new ListBox(); kinds.Dock = DockStyle.Fill; kinds.BackColor = Theme.Surface; kinds.ForeColor = Theme.Text; kinds.BorderStyle = BorderStyle.None; kinds.IntegralHeight = false; kinds.Font = Theme.F(10.5f, false);
            foreach (AnimalKind k in Enum.GetValues(typeof(AnimalKind))) kinds.Items.Add(Loc.T(AnimalSpec.Of(k).Name));
            kinds.SelectedIndexChanged += delegate { clock = 0; Draw(); };
            left.Controls.Add(kinds);

            Panel mid = new Panel(); mid.Dock = DockStyle.Fill; mid.BackColor = Theme.Bg;
            big = new PicturePanel(); around = new PicturePanel();
            pose = new ComboBox(); pose.DropDownStyle = ComboBoxStyle.DropDownList; pose.FlatStyle = FlatStyle.Flat; pose.BackColor = Theme.Surface2; pose.ForeColor = Theme.Text;
            foreach (string p in PoseNames) pose.Items.Add(Loc.T(p));
            pose.SelectedIndex = 1;
            pose.SelectedIndexChanged += delegate { clock = 0; Draw(); };
            Button turnLeft = Btn("<", delegate { turning.Checked = false; heading = (heading + 1) & 7; Draw(); });
            Button turnRight = Btn(">", delegate { turning.Checked = false; heading = (heading + 7) & 7; Draw(); });
            turning = Check(Loc.T("Turn round"), false);
            male = Check(Loc.T("Male"), true);
            young = Check(Loc.T("Young"), false);
            male.CheckedChanged += delegate { Draw(); };
            young.CheckedChanged += delegate { Draw(); };
            Label which = new Label(); which.Text = Loc.T("Which one"); which.ForeColor = Theme.Muted; which.TextAlign = ContentAlignment.MiddleRight;
            number = new NumericUpDown(); number.Minimum = 1; number.Maximum = 24; number.Value = 4; number.BackColor = Theme.Surface2; number.ForeColor = Theme.Text;
            number.ValueChanged += delegate { Draw(); };
            foreach (Control c in new Control[] { big, around, turnLeft, turnRight, pose, turning, male, young, which, number }) mid.Controls.Add(c);
            mid.Resize += delegate
            {
                int w = mid.ClientSize.Width - Theme.S(20), h = mid.ClientSize.Height - Theme.S(20), x = Theme.S(8);
                int bigH = (int)(h * 0.48);
                big.SetBounds(x, Theme.S(10), w, bigH);
                int y = Theme.S(18) + bigH;
                turnLeft.SetBounds(x, y, Theme.S(36), Theme.S(28)); turnRight.SetBounds(x + Theme.S(42), y, Theme.S(36), Theme.S(28));
                pose.SetBounds(x + Theme.S(90), y + Theme.S(1), Theme.S(130), Theme.S(26));
                turning.SetBounds(x + Theme.S(232), y + Theme.S(2), Theme.S(110), Theme.S(24));
                male.SetBounds(x + Theme.S(346), y + Theme.S(2), Theme.S(74), Theme.S(24));
                young.SetBounds(x + Theme.S(422), y + Theme.S(2), Theme.S(74), Theme.S(24));
                which.SetBounds(x + Theme.S(498), y + Theme.S(2), Theme.S(70), Theme.S(24));
                number.SetBounds(x + Theme.S(574), y + Theme.S(2), Theme.S(52), Theme.S(24));
                y += Theme.S(38);
                around.SetBounds(x, y, w, Math.Max(Theme.S(80), h + Theme.S(10) - y));
            };

            Controls.Add(mid); Controls.Add(left); Controls.Add(top);
        }

        /// <summary>Moves the preview on by some seconds.</summary>
        public void Advance(double seconds)
        {
            clock += seconds;
            if (turning.Checked) heading = (1 + 8 - (int)(clock / 0.7) % 8) % 8;
            Draw();
        }

        AnimalLook Chosen()
        {
            return AnimalLook.Of((AnimalKind)kinds.SelectedIndex, (int)number.Value - 1, male.Checked, young.Checked);
        }

        void Draw()
        {
            if (big == null || kinds.SelectedIndex < 0 || pose.SelectedIndex < 0) return;
            AnimalLook who = Chosen();
            AnimalPose p = (AnimalPose)pose.SelectedIndex;
            // walking and running go by the way walked: about two steps' way a second here
            double way = clock * who.Spec.Stride * (p == AnimalPose.Run ? 2.4 : 1.1);
            int frame = AnimalMotion.FrameAt(who.Kind, p, way, clock);
            big.Show(Preview(who, p, frame, new[] { heading }, 1, 80, 72), Loc.T(who.Spec.Name), "");
            around.Show(Preview(who, p, frame, new[] { 3, 2, 1, 0, 4, 5, 6, 7 }, 4, 76, 70), Loc.T("From eight sides"), "");
            status.Text = p == AnimalPose.Swim && !who.Spec.CanSwim ? Loc.T("This animal does not swim.") : Loc.T(PoseNames[pose.SelectedIndex]);
        }

        static Bitmap Preview(AnimalLook who, AnimalPose pose, int frame, int[] headings, int perRow, int cw, int ch)
        {
            double level = Pal.Level, warmth = Pal.Warmth;
            Pal.Level = 1; Pal.Warmth = 0;                     // in daylight, whatever the hour in the office
            try
            {
                Bitmap b = new Bitmap(cw * perRow, ch * ((headings.Length + perRow - 1) / perRow));
                using (Graphics g = Graphics.FromImage(b))
                using (Px p = new Px(g))
                {
                    g.Clear(pose == AnimalPose.Swim && who.Spec.CanSwim ? Color.FromArgb(92, 152, 190) : Color.FromArgb(138, 166, 116));
                    for (int k = 0; k < headings.Length; k++)
                        WorldArt.DrawAnimal(p, who, pose, frame, headings[k], (k % perRow) * cw + cw / 2, (k / perRow) * ch + ch - 16, true);
                }
                return b;
            }
            finally { Pal.Level = level; Pal.Warmth = warmth; }
        }

        // ---------- for the tools that drive the window ----------

        public void ChooseKind(int k) { kinds.SelectedIndex = k; }
        public void ChoosePose(int k) { pose.SelectedIndex = k; }
    }
}
