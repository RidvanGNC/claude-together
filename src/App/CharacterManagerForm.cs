// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ClaudeTogether
{
    /// <summary>A row of little squares to pick a colour from.</summary>
    sealed class SwatchRow : Control
    {
        int[] colours = new int[0];
        int selected = -1;
        public event Action<int> Picked;

        public SwatchRow()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg; Cursor = Cursors.Hand;
        }

        public int[] Colours { get { return colours; } set { colours = value; Invalidate(); } }
        public int Selected { get { return selected; } set { selected = value; Invalidate(); } }

        int Cell { get { return Theme.S(22); } }
        int PerRow { get { return Math.Max(1, Width / Cell); } }
        public int HeightFor(int width) { int per = Math.Max(1, width / Cell); return ((colours.Length + per - 1) / per) * Cell; }

        public void Pick(int rgb) { selected = rgb; Invalidate(); if (Picked != null) Picked(rgb); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            int k = (e.Y / Cell) * PerRow + e.X / Cell;
            if (e.X / Cell < PerRow && k >= 0 && k < colours.Length && Enabled) Pick(colours[k]);
            base.OnMouseDown(e);
        }

        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Bg);
            for (int k = 0; k < colours.Length; k++)
            {
                Rectangle r = new Rectangle((k % PerRow) * Cell + 2, (k / PerRow) * Cell + 2, Cell - 5, Cell - 5);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(Enabled ? 255 : 70, Color.FromArgb(255, Color.FromArgb(colours[k]))))) g.FillRectangle(b, r);
                if (colours[k] == selected && Enabled) using (Pen p = new Pen(Theme.Accent, 2)) g.DrawRectangle(p, r.X - 1, r.Y - 1, r.Width + 2, r.Height + 2);
                else using (Pen p = new Pen(Theme.Border)) g.DrawRectangle(p, r);
            }
        }
    }

    /// <summary>
    /// The character manager (developer mode): a body, its skin and hair, and the clothes of the four places chosen from the categories of that
    /// body; a preview that moves in every pose and from eight sides; the creation engine for a new person or for the clothes of a place; and
    /// the characters kept by name.
    /// </summary>
    sealed class CharacterManagerForm : Form
    {
        static readonly WearSlot[] SlotOrder = { WearSlot.Head, WearSlot.Top, WearSlot.Bottom, WearSlot.Shoes };
        static readonly PoseKind[] PoseOrder = { PoseKind.Stand, PoseKind.Walk, PoseKind.Run, PoseKind.Sit, PoseKind.Carry, PoseKind.Cheer, PoseKind.Fold, PoseKind.Bow, PoseKind.Prostrate,
            PoseKind.Kneel, PoseKind.KneelRight, PoseKind.KneelLeft, PoseKind.Lie, PoseKind.SitUp, PoseKind.Dig, PoseKind.Swim, PoseKind.Clap, PoseKind.Scarf, PoseKind.ArmsUp, PoseKind.Whistle, PoseKind.Scissors, PoseKind.Razor, PoseKind.Towel, PoseKind.Stir };
        static readonly string[] PoseNames = { "Standing", "Walking", "Runs", "Sitting", "Carrying", "Cheering", "At prayer: standing", "At prayer: bowing", "At prayer: prostrate",
            "At prayer: sitting", "Greeting to the right", "Greeting to the left", "Lying", "Sitting on the ground", "Digging", "Swimming", "Clapping", "Holding a scarf up", "Arms up", "Whistling", "Cutting hair", "Shaving", "Holding a towel", "Stirring a pan" };

        CharacterStore store;
        CharacterLook look = Outfitter.Make(1, BodyKind.Man, Setting.Street);
        string loadedName = "", loadedKey = "";
        int seed = 7, heading = 1;
        double clock;
        bool loading;

        ListBox saved;
        TextBox name;
        ComboBox body, hair, pose, setting;
        SwatchRow skin, hairColour;
        readonly ComboBox[] wear = new ComboBox[4];
        readonly SwatchRow[] dye = new SwatchRow[4];
        readonly Label[] wearLabel = new Label[4];
        readonly List<Garment>[] offered = new List<Garment>[4];
        List<HairStyle> hairOffered = new List<HairStyle>();
        CheckBox turning;
        PicturePanel big, around;
        Label status, why;
        Button btnSave, btnDelete;
        readonly WinTimer timer = new WinTimer();

        public static CharacterManagerForm Instance;

        public static void Open(IWin32Window owner)
        {
            if (Instance != null && !Instance.IsDisposed) { Instance.Show(); Instance.Activate(); return; }
            Instance = new CharacterManagerForm();
            Instance.Show(owner);
        }

        public CharacterManagerForm()
        {
            store = CharacterStore.Current;
            Text = Loc.T("Character manager");
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Theme.S(1100), Theme.S(740));
            MinimumSize = new Size(Theme.S(1000), Theme.S(700));
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.F(9.5f, false);
            Build();
            FillSaved();
            ShowLook();
            if (store.LoadIssue.Length > 0) why.Text = store.LoadIssue;
            HandleCreated += delegate { UiWin.DarkTitle(Handle); };
            timer.Interval = 100;
            timer.Tick += delegate { if (Visible && WindowState != FormWindowState.Minimized) Advance(0.1); };
            timer.Start();
            FormClosing += delegate(object s, FormClosingEventArgs e) { if (!MayLeave()) e.Cancel = true; };
            FormClosed += delegate { timer.Stop(); timer.Dispose(); };
        }

        // ---------- building the window ----------

        Label Lab(string text, bool muted)
        {
            Label l = new Label();
            l.Text = text; l.ForeColor = muted ? Theme.Muted : Theme.Text; l.BackColor = Color.Transparent; l.AutoSize = false; l.Font = Theme.F(9f, !muted);
            return l;
        }

        Button Btn(string text, bool primary, Action click)
        {
            Button b = new Button();
            b.Text = text; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderColor = primary ? Theme.Accent : Theme.Border; b.FlatAppearance.BorderSize = 1;
            b.BackColor = primary ? Theme.Accent : Theme.Surface2; b.ForeColor = primary ? Color.White : Theme.Text; b.Font = Theme.F(9.5f, primary);
            b.Height = Theme.S(32); b.Cursor = Cursors.Hand; b.UseVisualStyleBackColor = false;
            b.Click += delegate { click(); };
            return b;
        }

        ComboBox Combo()
        {
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat; c.BackColor = Theme.Surface2; c.ForeColor = Theme.Text; c.Font = Theme.F(9.5f, false);
            return c;
        }

        void Build()
        {
            Panel top = new Panel(); top.Dock = DockStyle.Top; top.Height = Theme.S(48); top.BackColor = Theme.Surface;
            Label title = Lab(Loc.T("Character manager"), false); title.Font = Theme.F(14f, true); title.SetBounds(Theme.S(16), Theme.S(8), Theme.S(420), Theme.S(32)); top.Controls.Add(title);
            status = Lab("", true); status.TextAlign = ContentAlignment.MiddleRight; top.Controls.Add(status);
            top.Resize += delegate { status.SetBounds(top.Width - Theme.S(16 + 520), Theme.S(8), Theme.S(520), Theme.S(32)); };

            // the left column: the characters that are kept
            Panel left = new Panel(); left.Dock = DockStyle.Left; left.Width = Theme.S(250); left.BackColor = Theme.Bg; left.Padding = new Padding(Theme.S(12), Theme.S(10), Theme.S(6), Theme.S(10));
            Label savedLabel = Lab(Loc.T("Saved characters"), false); savedLabel.Dock = DockStyle.Top; savedLabel.Height = Theme.S(24);
            saved = new ListBox(); saved.Dock = DockStyle.Fill; saved.BackColor = Theme.Surface; saved.ForeColor = Theme.Text; saved.BorderStyle = BorderStyle.None; saved.IntegralHeight = false; saved.Font = Theme.F(10f, false);
            saved.SelectedIndexChanged += delegate { OnPickSaved(); };
            Panel keep = new Panel(); keep.Dock = DockStyle.Bottom; keep.Height = Theme.S(180); keep.BackColor = Theme.Bg;
            Label nameLabel = Lab(Loc.T("Name"), true); nameLabel.SetBounds(0, Theme.S(8), Theme.S(228), Theme.S(20));
            name = new TextBox(); name.BorderStyle = BorderStyle.FixedSingle; name.BackColor = Theme.Surface2; name.ForeColor = Theme.Text; name.Font = Theme.F(10f, false); name.MaxLength = 40;
            name.SetBounds(0, Theme.S(30), Theme.S(228), Theme.S(28)); name.TextChanged += delegate { Buttons(); };
            btnSave = Btn(Loc.T("Save"), true, SaveCharacter); btnSave.SetBounds(0, Theme.S(66), Theme.S(110), Theme.S(32));
            btnDelete = Btn(Loc.T("Delete"), false, DeleteCharacter); btnDelete.SetBounds(Theme.S(118), Theme.S(66), Theme.S(110), Theme.S(32));
            Label hint = Lab(Loc.T("A character with the name of an account is how its worker looks in the city."), true);
            hint.SetBounds(0, Theme.S(106), Theme.S(228), Theme.S(40));
            why = Lab("", true); why.ForeColor = Theme.Err; why.SetBounds(0, Theme.S(148), Theme.S(228), Theme.S(32));
            keep.Controls.Add(nameLabel); keep.Controls.Add(name); keep.Controls.Add(btnSave); keep.Controls.Add(btnDelete); keep.Controls.Add(hint); keep.Controls.Add(why);
            left.Controls.Add(saved); left.Controls.Add(keep); left.Controls.Add(savedLabel);

            // the right column: who and what they wear
            Panel right = new Panel(); right.Dock = DockStyle.Right; right.Width = Theme.S(390); right.BackColor = Theme.Bg; right.AutoScroll = true;
            BuildFields(right);

            // the middle: the preview
            Panel mid = new Panel(); mid.Dock = DockStyle.Fill; mid.BackColor = Theme.Bg; mid.Padding = new Padding(Theme.S(8), Theme.S(10), Theme.S(8), Theme.S(10));
            big = new PicturePanel(); around = new PicturePanel();
            pose = Combo(); foreach (string p in PoseNames) pose.Items.Add(Loc.T(p)); pose.SelectedIndex = 1;
            pose.SelectedIndexChanged += delegate { clock = 0; Draw(); };
            Button turnLeft = Btn("<", false, delegate { turning.Checked = false; heading = (heading + 1) & 7; Draw(); });
            Button turnRight = Btn(">", false, delegate { turning.Checked = false; heading = (heading + 7) & 7; Draw(); });
            turning = new CheckBox(); turning.Text = Loc.T("Turn round"); turning.ForeColor = Theme.Text; turning.BackColor = Color.Transparent;
            mid.Controls.Add(big); mid.Controls.Add(around); mid.Controls.Add(pose); mid.Controls.Add(turnLeft); mid.Controls.Add(turnRight); mid.Controls.Add(turning);
            mid.Resize += delegate
            {
                int w = mid.ClientSize.Width - Theme.S(16), h = mid.ClientSize.Height - Theme.S(20), x = Theme.S(8);
                int bigH = (int)(h * 0.52);
                big.SetBounds(x, Theme.S(10), w, bigH);
                int y = Theme.S(18) + bigH;
                turnLeft.SetBounds(x, y, Theme.S(36), Theme.S(28)); turnRight.SetBounds(x + Theme.S(42), y, Theme.S(36), Theme.S(28));
                pose.SetBounds(x + Theme.S(90), y + Theme.S(1), Theme.S(130), Theme.S(26));
                turning.SetBounds(x + Theme.S(232), y + Theme.S(2), Theme.S(150), Theme.S(24));
                y += Theme.S(38);
                around.SetBounds(x, y, w, Math.Max(Theme.S(80), h + Theme.S(10) - y));
            };

            Controls.Add(mid); Controls.Add(right); Controls.Add(left); Controls.Add(top);
        }

        void BuildFields(Panel p)
        {
            int x = Theme.S(8), y = Theme.S(8), labW = Theme.S(84), w = Theme.S(270);
            Action<string, Control, int> row = delegate(string label, Control c, int high)
            {
                if (label.Length > 0) { Label l = Lab(label, true); l.SetBounds(x, y + Theme.S(3), labW, Theme.S(22)); p.Controls.Add(l); }
                c.SetBounds(x + labW, y, w, high); p.Controls.Add(c);
                y += high + Theme.S(6);
            };
            body = Combo(); foreach (string b in Wardrobe.Bodies) body.Items.Add(Loc.T(b));
            body.SelectedIndexChanged += delegate { if (!loading) { look.Body = (BodyKind)body.SelectedIndex; look.Fit(); ShowLook(); } };
            row(Loc.T("Body"), body, Theme.S(26));
            skin = new SwatchRow(); skin.Colours = CharacterLook.Skins;
            skin.Picked += delegate(int c) { look.Skin = Array.IndexOf(CharacterLook.Skins, c); Changed(); };
            row(Loc.T("Skin"), skin, skin.HeightFor(w));
            hair = Combo();
            hair.SelectedIndexChanged += delegate { if (!loading && hair.SelectedIndex >= 0) { look.Hair = hairOffered[hair.SelectedIndex]; Changed(); } };
            row(Loc.T("Hair"), hair, Theme.S(26));
            hairColour = new SwatchRow(); hairColour.Colours = CharacterLook.HairColours;
            hairColour.Picked += delegate(int c) { look.HairColour = Array.IndexOf(CharacterLook.HairColours, c); Changed(); };
            row("", hairColour, hairColour.HeightFor(w));
            y += Theme.S(6);

            for (int k = 0; k < 4; k++)
            {
                int n = k;
                WearSlot slot = SlotOrder[k];
                wearLabel[k] = Lab("", false); wearLabel[k].SetBounds(x, y, labW + w, Theme.S(20)); p.Controls.Add(wearLabel[k]); y += Theme.S(22);
                wear[k] = Combo();
                wear[k].SelectedIndexChanged += delegate { if (!loading && wear[n].SelectedIndex >= 0) { look.Wear(slot, offered[n][wear[n].SelectedIndex].Kind); Changed(); } };
                row("", wear[k], Theme.S(26));
                dye[k] = new SwatchRow(); dye[k].Colours = Wardrobe.Colours;
                dye[k].Picked += delegate(int c) { look.Colour(slot, c); Changed(); };
                row("", dye[k], dye[k].HeightFor(w));
            }
            y += Theme.S(4);

            setting = Combo(); foreach (string s in Outfitter.Settings) setting.Items.Add(Loc.T(s)); setting.SelectedIndex = 0;
            row(Loc.T("Occasion"), setting, Theme.S(26));
            Button dress = Btn(Loc.T("Dress for this place"), false, DressUp);
            Button person = Btn(Loc.T("New person"), false, NewPerson);
            Button bare = Btn(Loc.T("Take everything off"), false, TakeOff);
            dress.SetBounds(x, y, Theme.S(172), Theme.S(32)); person.SetBounds(x + Theme.S(180), y, Theme.S(174), Theme.S(32)); p.Controls.Add(dress); p.Controls.Add(person);
            y += Theme.S(38);
            bare.SetBounds(x, y, Theme.S(354), Theme.S(32)); p.Controls.Add(bare);
        }

        // ---------- showing ----------

        void ShowLook()
        {
            loading = true;
            body.SelectedIndex = (int)look.Body;
            skin.Selected = look.SkinColour;
            hairOffered = new List<HairStyle>(CharacterLook.HairOf(look.Body));
            if (!hairOffered.Contains(HairStyle.None)) hairOffered.Insert(0, HairStyle.None);
            hair.Items.Clear(); foreach (HairStyle s in hairOffered) hair.Items.Add(Loc.T(Wardrobe.Hairs[(int)s]));
            hair.SelectedIndex = Math.Max(0, hairOffered.IndexOf(look.Hair));
            hairColour.Selected = look.HairRgb;
            for (int k = 0; k < 4; k++)
            {
                WearSlot slot = SlotOrder[k];
                offered[k] = Wardrobe.Choices(look.Body, slot);
                wear[k].Items.Clear(); int at = 0;
                for (int n = 0; n < offered[k].Count; n++) { wear[k].Items.Add(Loc.T(offered[k][n].Name)); if (offered[k][n].Kind == look.Worn(slot)) at = n; }
                wear[k].SelectedIndex = at;
                wearLabel[k].Text = Loc.T(Wardrobe.Bodies[(int)look.Body]) + " · " + Loc.T(Wardrobe.Places[k]);
                dye[k].Selected = look.ColourOf(slot);
                dye[k].Enabled = look.Worn(slot) != 0;
            }
            loading = false;
            Buttons();
            Draw();
        }

        void Changed()
        {
            look.Fit();
            ShowLook();
        }

        void Buttons()
        {
            if (btnSave == null) return;
            string n = CharacterStore.CleanName(name.Text);
            btnSave.Enabled = n.Length > 0;
            btnDelete.Enabled = store.Find(n) != null;
            status.Text = Loc.T("{0} saved characters", store.All.Count);
        }

        /// <summary>Moves the preview on by some seconds.</summary>
        public void Advance(double seconds)
        {
            clock += seconds;
            if (turning.Checked) heading = (1 + 8 - (int)(clock / 0.7) % 8) % 8;
            Draw();
        }

        void Draw()
        {
            if (big == null || pose.SelectedIndex < 0) return;
            PoseKind kind = PoseOrder[pose.SelectedIndex];
            int frame = Posing.FrameAt(kind, clock * (kind == PoseKind.Run ? 2.6 : 1.2), clock);
            big.Show(Preview(look, kind, frame, new[] { heading }, 1, 26, 28), Loc.T(PoseNames[pose.SelectedIndex]), "");
            around.Show(Preview(look, kind, frame, new[] { 3, 2, 1, 0, 4, 5, 6, 7 }, 4, 24, 28), Loc.T("From eight sides"), "");
        }

        static Bitmap Preview(CharacterLook who, PoseKind kind, int frame, int[] headings, int perRow, int cw, int ch)
        {
            double level = Pal.Level, warmth = Pal.Warmth;
            Pal.Level = 1; Pal.Warmth = 0;                     // in daylight, whatever the hour in the office
            try
            {
                Bitmap b = new Bitmap(cw * perRow, ch * ((headings.Length + perRow - 1) / perRow));
                using (Graphics g = Graphics.FromImage(b))
                using (Px p = new Px(g))
                {
                    g.Clear(Color.FromArgb(150, 158, 150));        // the grey of a pavement, so that dark clothes show
                    for (int k = 0; k < headings.Length; k++)
                        WorldArt.DrawFigure(p, who, kind, frame, headings[k], (k % perRow) * cw + cw / 2, (k / perRow) * ch + ch - 6, true);
                }
                return b;
            }
            finally { Pal.Level = level; Pal.Warmth = warmth; }
        }

        // ---------- doing ----------

        void DressUp()
        {
            Outfitter.Dress(look, ++seed * 7919, (Setting)setting.SelectedIndex);
            look.Fit();
            ShowLook();
        }

        void NewPerson()
        {
            seed = Environment.TickCount & 0x7FFFFFF;
            look = Outfitter.Make(seed, (BodyKind)body.SelectedIndex, (Setting)setting.SelectedIndex);
            ShowLook();
        }

        void TakeOff()
        {
            foreach (WearSlot s in SlotOrder) look.Wear(s, 0);
            ShowLook();
        }

        bool MayLeave()
        {
            if (loadedName.Length == 0 || store.Find(loadedName) == null || look.Key == loadedKey) return true;
            return Dlg.Ask(this, Loc.T("Leave without saving?"), Loc.T("{0} has changes that are not saved.", loadedName), Loc.T("Leave"), Loc.T("Stay"));
        }

        void FillSaved()
        {
            loading = true;
            saved.Items.Clear();
            foreach (SavedCharacter c in store.All) saved.Items.Add(c.Name);
            saved.SelectedIndex = loadedName.Length > 0 ? saved.Items.IndexOf(loadedName) : -1;
            loading = false;
        }

        void OnPickSaved()
        {
            if (loading || saved.SelectedIndex < 0) return;
            string n = (string)saved.SelectedItem;
            if (n == loadedName) return;
            if (!MayLeave()) { FillSaved(); return; }
            LoadByName(n);
        }

        void LoadByName(string n)
        {
            SavedCharacter c = store.Find(n);
            if (c == null) return;
            look = c.Look.Copy(); loadedName = c.Name; loadedKey = look.Key; why.Text = "";
            name.Text = c.Name;
            FillSaved();
            ShowLook();
        }

        void SaveCharacter()
        {
            string error;
            if (!store.Save(name.Text, look, out error)) { why.Text = error; return; }
            loadedName = CharacterStore.CleanName(name.Text); loadedKey = look.Key; why.Text = "";
            FillSaved();
            Buttons();
        }

        void DeleteCharacter()
        {
            string n = CharacterStore.CleanName(name.Text);
            if (store.Find(n) == null) return;
            if (!Dlg.Ask(this, Loc.T("Delete the character?"), Loc.T("{0} moves to the removed ones in characters.json; nothing is thrown away.", n), Loc.T("Delete"), Loc.T("Stay"))) return;
            Remove(n);
        }

        void Remove(string n)
        {
            string error;
            if (!store.Delete(n, out error)) { why.Text = error; return; }
            if (string.Equals(loadedName, n, StringComparison.OrdinalIgnoreCase)) { loadedName = ""; loadedKey = ""; }
            FillSaved();
            Buttons();
        }

        // ---------- for the tools that drive the window ----------

        public int SavedCount { get { return saved.Items.Count; } }
        public string LookKey { get { return look.Key; } }
        public void ChooseBody(int k) { body.SelectedIndex = k; }
        public void ChooseGarment(int slot, string english) { for (int n = 0; n < offered[slot].Count; n++) if (offered[slot][n].Name == english) { wear[slot].SelectedIndex = n; return; } }
        public int Choices(int slot) { return offered[slot].Count; }
        public void ChoosePose(int k) { pose.SelectedIndex = k; }
        public void ChoosePlace(int k) { setting.SelectedIndex = k; DressUp(); }
        public void SaveAs(string n) { name.Text = n; SaveCharacter(); }
        public void LoadSaved(string n) { LoadByName(n); }
        public void RemoveSaved(string n) { Remove(n); }
    }
}
