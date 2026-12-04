// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ClaudeTogether
{
    /// <summary>A picture shown large with sharp pixels on a checkerboard (the previews of the asset manager).</summary>
    sealed class PicturePanel : Control
    {
        Bitmap bmp;
        string caption = "", empty = "";

        public PicturePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
        }

        public void Show(Bitmap picture, string title, string whenEmpty)
        {
            if (bmp != null) bmp.Dispose();
            bmp = picture; caption = title; empty = whenEmpty;
            Invalidate();
        }

        protected override void Dispose(bool disposing) { if (disposing && bmp != null) { bmp.Dispose(); bmp = null; } base.Dispose(disposing); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Surface);
            Rectangle box = new Rectangle(0, 0, Width - 1, Height - Theme.S(22));
            using (SolidBrush b1 = new SolidBrush(Color.FromArgb(38, 42, 52)), b2 = new SolidBrush(Color.FromArgb(46, 51, 62)))
            {
                int cs = Theme.S(8);
                for (int y = 0; y < box.Height; y += cs)
                    for (int x = 0; x < box.Width; x += cs)
                        g.FillRectangle(((x / cs + y / cs) & 1) == 0 ? b1 : b2, x, y, Math.Min(cs, box.Width - x), Math.Min(cs, box.Height - y));
            }
            using (Pen p = new Pen(Theme.Border)) g.DrawRectangle(p, box);
            if (bmp != null)
            {
                int k = Math.Max(1, Math.Min((box.Width - 8) / bmp.Width, (box.Height - 8) / bmp.Height));
                if (k < 1) k = 1;
                int w = bmp.Width * k, h = bmp.Height * k;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(bmp, new Rectangle(box.X + (box.Width - w) / 2, box.Y + (box.Height - h) / 2, w, h), 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel);
            }
            else TextRenderer.DrawText(g, empty, Theme.F(9f, false), box, Theme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            TextRenderer.DrawText(g, caption, Theme.F(9f, true), new Rectangle(0, Height - Theme.S(20), Width, Theme.S(20)), Theme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>
    /// The asset manager: every asset of the city by category, with its pictures, its fields and what the rules say about it. Fields can be changed; Save is only possible while no rule
    /// is broken (the two views the camera sees are required). The window works on an <see cref="AssetEditSession"/>, so it behaves exactly like the command line and the code.
    /// </summary>
    sealed class AssetManagerForm : Form
    {
        readonly AssetRegistry reg = AssetRegistry.Current;
        readonly AssetEditSession session;
        TreeView tree;
        ListView list;
        TextBox search;
        CheckBox onlyIncomplete, showOff, symmetric, mirrorI, mirrorJ;
        Label status, title, why;
        PicturePanel picI, picJ, picL;
        ListBox issues;
        ComboBox cmbCategory, cmbKind;
        Button btnSave, btnRevert, btnNew, btnCopy, btnDelete, btnRestore, btnAddGroup, btnDelGroup, btnPngI, btnPngJ;
        readonly Dictionary<string, TextBox> boxes = new Dictionary<string, TextBox>();
        readonly Dictionary<string, string> badText = new Dictionary<string, string>();
        bool loading;
        string selectedId = "";

        public static AssetManagerForm Instance;

        public static void Open(IWin32Window owner)
        {
            if (Instance != null && !Instance.IsDisposed) { Instance.Show(); Instance.Activate(); return; }
            Instance = new AssetManagerForm();
            Instance.Show(owner);
        }

        public AssetManagerForm()
        {
            session = new AssetEditSession(reg);
            Text = Loc.T("Asset manager");
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(Theme.S(1240), Theme.S(820));
            MinimumSize = new Size(Theme.S(1000), Theme.S(620));
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;
            Font = Theme.F(9.5f, false);
            KeyPreview = true;
            Build();
            FillTree();
            FillList();
            ShowAsset(null);
            HandleCreated += delegate { UiWin.DarkTitle(Handle); };
            FormClosing += delegate(object s, FormClosingEventArgs e)
            {
                if (session.Dirty && !Dlg.Ask(this, Loc.T("Close without saving?"), Loc.T("The asset has changes that are not saved."), Loc.T("Close"), Loc.T("Stay"))) e.Cancel = true;
            };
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

        TextBox Box(string key, bool wide)
        {
            TextBox t = new TextBox();
            t.BorderStyle = BorderStyle.FixedSingle; t.BackColor = Theme.Surface2; t.ForeColor = Theme.Text; t.Font = Theme.F(9.5f, false);
            t.TextChanged += delegate { if (!loading) OnField(key, t.Text); };
            boxes[key] = t;
            return t;
        }

        void Build()
        {
            Panel top = new Panel(); top.Dock = DockStyle.Top; top.Height = Theme.S(48); top.BackColor = Theme.Surface;
            title = Lab(Loc.T("Asset manager"), false); title.Font = Theme.F(14f, true); title.SetBounds(Theme.S(16), Theme.S(8), Theme.S(420), Theme.S(32)); top.Controls.Add(title);
            status = Lab("", true); status.TextAlign = ContentAlignment.MiddleRight; top.Controls.Add(status);
            top.Resize += delegate { status.SetBounds(top.Width - Theme.S(16 + 620), Theme.S(8), Theme.S(620), Theme.S(32)); };
            Controls.Add(top);

            Panel bottom = new Panel(); bottom.Dock = DockStyle.Bottom; bottom.Height = Theme.S(52); bottom.BackColor = Theme.Surface;
            btnNew = Btn(Loc.T("New asset"), false, NewAsset); btnCopy = Btn(Loc.T("Copy"), false, CopyAsset); btnDelete = Btn(Loc.T("Delete"), false, DeleteAsset); btnRestore = Btn(Loc.T("Restore"), false, RestoreAsset);
            btnRevert = Btn(Loc.T("Revert"), false, delegate { session.Revert(); badText.Clear(); ShowAsset(session.Draft); }); btnSave = Btn(Loc.T("Save"), true, SaveAsset);
            Button[] left = { btnNew, btnCopy, btnDelete, btnRestore };
            int x = Theme.S(16);
            foreach (Button b in left) { b.SetBounds(x, Theme.S(10), Theme.S(110), Theme.S(32)); bottom.Controls.Add(b); x += Theme.S(118); }
            bottom.Controls.Add(btnSave); bottom.Controls.Add(btnRevert);
            bottom.Resize += delegate
            {
                btnSave.SetBounds(bottom.Width - Theme.S(16 + 120), Theme.S(10), Theme.S(120), Theme.S(32));
                btnRevert.SetBounds(bottom.Width - Theme.S(16 + 120 + 8 + 110), Theme.S(10), Theme.S(110), Theme.S(32));
            };
            Controls.Add(bottom);

            // the left column: search, filters, the category tree
            Panel leftCol = new Panel(); leftCol.Dock = DockStyle.Left; leftCol.Width = Theme.S(270); leftCol.BackColor = Theme.Bg; leftCol.Padding = new Padding(Theme.S(12), Theme.S(10), Theme.S(6), Theme.S(8));
            search = new TextBox(); search.BorderStyle = BorderStyle.FixedSingle; search.BackColor = Theme.Surface2; search.ForeColor = Theme.Text; search.Font = Theme.F(10f, false); search.Dock = DockStyle.Top;
            search.TextChanged += delegate { FillList(); };
            onlyIncomplete = new CheckBox(); onlyIncomplete.Text = Loc.T("Only incomplete"); onlyIncomplete.ForeColor = Theme.Text; onlyIncomplete.Dock = DockStyle.Top; onlyIncomplete.Height = Theme.S(26); onlyIncomplete.CheckedChanged += delegate { FillList(); };
            showOff = new CheckBox(); showOff.Text = Loc.T("Show switched off"); showOff.ForeColor = Theme.Text; showOff.Dock = DockStyle.Top; showOff.Height = Theme.S(26); showOff.Checked = true; showOff.CheckedChanged += delegate { FillList(); };
            Panel groupBtns = new Panel(); groupBtns.Dock = DockStyle.Bottom; groupBtns.Height = Theme.S(40); groupBtns.BackColor = Theme.Bg;
            btnAddGroup = Btn(Loc.T("Add group"), false, AddGroup); btnDelGroup = Btn(Loc.T("Delete group"), false, DeleteGroup);
            btnAddGroup.SetBounds(0, Theme.S(6), Theme.S(120), Theme.S(30)); btnDelGroup.SetBounds(Theme.S(128), Theme.S(6), Theme.S(120), Theme.S(30));
            groupBtns.Controls.Add(btnAddGroup); groupBtns.Controls.Add(btnDelGroup);
            tree = new TreeView(); tree.Dock = DockStyle.Fill; tree.BackColor = Theme.Surface; tree.ForeColor = Theme.Text; tree.BorderStyle = BorderStyle.None; tree.HideSelection = false; tree.Font = Theme.F(9.5f, false);
            tree.ShowLines = false; tree.FullRowSelect = true; tree.ItemHeight = Theme.S(22);
            tree.AfterSelect += delegate { if (!loading) FillList(); };
            leftCol.Controls.Add(tree); leftCol.Controls.Add(groupBtns); leftCol.Controls.Add(showOff); leftCol.Controls.Add(onlyIncomplete); leftCol.Controls.Add(search);
            Controls.Add(leftCol);

            // the right column: pictures, fields, issues
            Panel rightCol = new Panel(); rightCol.Dock = DockStyle.Right; rightCol.Width = Theme.S(470); rightCol.BackColor = Theme.Bg; rightCol.Padding = new Padding(Theme.S(8), Theme.S(10), Theme.S(12), Theme.S(8));
            Panel pics = new Panel(); pics.Dock = DockStyle.Top; pics.Height = Theme.S(190); pics.BackColor = Theme.Bg;
            picI = new PicturePanel(); picJ = new PicturePanel(); picL = new PicturePanel();
            picI.SetBounds(0, 0, Theme.S(148), Theme.S(184)); picJ.SetBounds(Theme.S(154), 0, Theme.S(148), Theme.S(184)); picL.SetBounds(Theme.S(308), 0, Theme.S(148), Theme.S(184));
            pics.Controls.Add(picI); pics.Controls.Add(picJ); pics.Controls.Add(picL);
            issues = new ListBox(); issues.Dock = DockStyle.Bottom; issues.Height = Theme.S(120); issues.BackColor = Theme.Surface; issues.ForeColor = Theme.Text; issues.BorderStyle = BorderStyle.None;
            issues.DrawMode = DrawMode.OwnerDrawVariable; issues.IntegralHeight = false;
            issues.MeasureItem += delegate(object s, MeasureItemEventArgs e) { e.ItemHeight = Math.Max(Theme.S(20), TextRenderer.MeasureText(Convert.ToString(issues.Items[e.Index]), Theme.F(9f, false), new Size(issues.Width - Theme.S(30), 0), TextFormatFlags.WordBreak).Height + Theme.S(6)); };
            issues.DrawItem += DrawIssue;
            why = Lab("", true); why.Dock = DockStyle.Bottom; why.Height = Theme.S(22); why.ForeColor = Theme.Err;
            Panel fields = new Panel(); fields.Dock = DockStyle.Fill; fields.AutoScroll = true; fields.BackColor = Theme.Bg;
            BuildFields(fields);
            rightCol.Controls.Add(fields); rightCol.Controls.Add(why); rightCol.Controls.Add(issues); rightCol.Controls.Add(pics);
            Controls.Add(rightCol);

            // the middle: the list
            list = new ListView(); list.Dock = DockStyle.Fill; list.View = View.Details; list.FullRowSelect = true; list.HideSelection = false; list.MultiSelect = false; list.BackColor = Theme.Surface; list.ForeColor = Theme.Text;
            list.BorderStyle = BorderStyle.None; list.OwnerDraw = true; list.Font = Theme.F(9.5f, false);
            list.Columns.Add(Loc.T("Id"), Theme.S(230)); list.Columns.Add(Loc.T("Name"), Theme.S(170)); list.Columns.Add(Loc.T("Kind"), Theme.S(90)); list.Columns.Add(Loc.T("State"), Theme.S(110));
            list.DrawColumnHeader += delegate(object s, DrawListViewColumnHeaderEventArgs e)
            {
                using (SolidBrush b = new SolidBrush(Theme.Surface2)) e.Graphics.FillRectangle(b, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, Theme.F(9f, true), new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height), Theme.Muted, TextFormatFlags.VerticalCenter);
            };
            list.DrawItem += delegate(object s, DrawListViewItemEventArgs e) { };
            list.DrawSubItem += DrawRow;
            list.SelectedIndexChanged += delegate { OnListSelect(); };
            list.Resize += delegate { ResizeColumns(); };
            Panel mid = new Panel(); mid.Dock = DockStyle.Fill; mid.Padding = new Padding(Theme.S(6), Theme.S(10), Theme.S(8), Theme.S(8)); mid.BackColor = Theme.Bg; mid.Controls.Add(list);
            Controls.Add(mid);
            // docking order: the filling control must be added first so that the others cut their share from it
            Controls.SetChildIndex(mid, 0);
            Controls.SetChildIndex(bottom, Controls.Count - 1);
            Controls.SetChildIndex(top, Controls.Count - 1);
            ResizeColumns();
        }

        void ResizeColumns()
        {
            if (list == null || list.Columns.Count != 4) return;
            int rest = list.ClientSize.Width - Theme.S(200 + 70 + 90);
            list.Columns[0].Width = Theme.S(200); list.Columns[2].Width = Theme.S(70); list.Columns[3].Width = Theme.S(90); list.Columns[1].Width = Math.Max(Theme.S(60), rest);
        }

        void BuildFields(Panel p)
        {
            int y = Theme.S(4), labW = Theme.S(120), x0 = Theme.S(2), w = Theme.S(310);
            Action<string, string, Control> row = delegate(string key, string label, Control c)
            {
                Label l = Lab(label, true); l.SetBounds(x0, y + Theme.S(3), labW, Theme.S(22)); p.Controls.Add(l);
                c.SetBounds(x0 + labW, y, w, Theme.S(26)); p.Controls.Add(c);
                y += Theme.S(32);
            };
            row("id", Loc.T("Id"), Box("id", false));
            row("name", Loc.T("Name"), Box("name", false));
            row("name-tr", Loc.T("Turkish name"), Box("name-tr", false));
            cmbCategory = new ComboBox(); cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList; cmbCategory.FlatStyle = FlatStyle.Flat; cmbCategory.BackColor = Theme.Surface2; cmbCategory.ForeColor = Theme.Text;
            cmbCategory.SelectedIndexChanged += delegate { if (!loading && cmbCategory.SelectedItem != null) OnField("category", ((KeyValuePair<string, string>)cmbCategory.SelectedItem).Key); };
            cmbCategory.DisplayMember = "Value"; cmbCategory.ValueMember = "Key";
            row("category", Loc.T("Category"), cmbCategory);
            cmbKind = new ComboBox(); cmbKind.DropDownStyle = ComboBoxStyle.DropDownList; cmbKind.FlatStyle = FlatStyle.Flat; cmbKind.BackColor = Theme.Surface2; cmbKind.ForeColor = Theme.Text;
            cmbKind.Items.Add("");
            foreach (string n in Enum.GetNames(typeof(ItemKind))) cmbKind.Items.Add(n);
            cmbKind.SelectedIndexChanged += delegate { if (!loading && cmbKind.SelectedItem != null) OnField("item-kind", Convert.ToString(cmbKind.SelectedItem)); };
            row("item-kind", Loc.T("Kind of thing"), cmbKind);
            // the two views the camera sees
            Panel vi = new Panel(); vi.BackColor = Theme.Bg;
            TextBox bi = Box("view-i", true); bi.SetBounds(0, 0, Theme.S(150), Theme.S(26)); vi.Controls.Add(bi);
            btnPngI = Btn("PNG...", false, delegate { ChoosePng(ViewDir.PlusI); }); btnPngI.SetBounds(Theme.S(156), 0, Theme.S(70), Theme.S(26)); btnPngI.Height = Theme.S(26); vi.Controls.Add(btnPngI);
            mirrorI = new CheckBox(); mirrorI.Text = Loc.T("mirror"); mirrorI.ForeColor = Theme.Text; mirrorI.SetBounds(Theme.S(232), Theme.S(2), Theme.S(80), Theme.S(24)); mirrorI.CheckedChanged += delegate { if (!loading) OnField("view-i", mirrorI.Checked ? "mirror" : boxes["view-i"].Text); }; vi.Controls.Add(mirrorI);
            row("view-i", Loc.T("View towards +i"), vi);
            Panel vj = new Panel(); vj.BackColor = Theme.Bg;
            TextBox bj = Box("view-j", true); bj.SetBounds(0, 0, Theme.S(150), Theme.S(26)); vj.Controls.Add(bj);
            btnPngJ = Btn("PNG...", false, delegate { ChoosePng(ViewDir.PlusJ); }); btnPngJ.SetBounds(Theme.S(156), 0, Theme.S(70), Theme.S(26)); btnPngJ.Height = Theme.S(26); vj.Controls.Add(btnPngJ);
            mirrorJ = new CheckBox(); mirrorJ.Text = Loc.T("mirror"); mirrorJ.ForeColor = Theme.Text; mirrorJ.SetBounds(Theme.S(232), Theme.S(2), Theme.S(80), Theme.S(24)); mirrorJ.CheckedChanged += delegate { if (!loading) OnField("view-j", mirrorJ.Checked ? "mirror" : boxes["view-j"].Text); }; vj.Controls.Add(mirrorJ);
            row("view-j", Loc.T("View towards +j"), vj);
            Label src = Lab("", true); src.Name = "source"; row("source", Loc.T("Picture from"), src);
            row("half-i", Loc.T("Half side along i"), Box("half-i", false));
            row("half-j", Loc.T("Half side along j"), Box("half-j", false));
            row("height", Loc.T("Height (px)"), Box("height", false));
            row("offset-i", Loc.T("Offset along i"), Box("offset-i", false));
            row("offset-j", Loc.T("Offset along j"), Box("offset-j", false));
            row("variants", Loc.T("Variants"), Box("variants", false));
            symmetric = new CheckBox(); symmetric.Text = Loc.T("Symmetric (a mirror may stand for a view)"); symmetric.ForeColor = Theme.Text; symmetric.CheckedChanged += delegate { if (!loading) OnField("symmetric", symmetric.Checked ? "true" : "false"); };
            row("symmetric", "", symmetric);
            row("tags", Loc.T("Tags"), Box("tags", false));
            row("notes", Loc.T("Notes"), Box("notes", false));
            // the lights of the asset: one a line (what the light engine draws), with a picture of them at night beside the other two
            Label ll = Lab(Loc.T("Lights"), true); ll.SetBounds(x0, y + Theme.S(3), labW, Theme.S(22)); p.Controls.Add(ll);
            TextBox lb = Box("lights", true); lb.Multiline = true; lb.WordWrap = false; lb.AcceptsReturn = true; lb.ScrollBars = ScrollBars.Both; lb.Font = new Font("Consolas", 9f);
            lb.SetBounds(x0 + labW, y, w, Theme.S(96)); p.Controls.Add(lb); y += Theme.S(102);
            Label hint = Lab(Loc.T("One light a line: shape=point|cone|area src=i,j,z color=RRGGBB core outer falloff cone dir=i|j|-i|-j steps strength flicker when=always|night|dark|braking"), true);
            hint.SetBounds(x0 + labW, y, w, Theme.S(60)); hint.ForeColor = Theme.Muted; p.Controls.Add(hint); y += Theme.S(66);
        }

        // ---------- drawing the list and the issues ----------

        void DrawRow(object sender, DrawListViewSubItemEventArgs e)
        {
            bool sel = e.Item.Selected;
            using (SolidBrush b = new SolidBrush(sel ? Theme.Surface2 : Theme.Surface)) e.Graphics.FillRectangle(b, e.Bounds);
            Color c = e.ColumnIndex == 3 ? StateColor(e.SubItem.Text) : (e.ColumnIndex == 0 ? Theme.Text : Theme.Muted);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, list.Font, new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height), c, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        Color StateColor(string text)
        {
            if (text == Loc.T("incomplete")) return Theme.Warn;
            if (text == Loc.T("off") || text == Loc.T("in code")) return Theme.Muted;
            if (text == Loc.T("changed") || text == Loc.T("mine")) return Theme.Accent;
            return Theme.Ok;
        }

        void DrawIssue(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            string text = Convert.ToString(issues.Items[e.Index]);
            bool err = text.StartsWith("x ");
            using (SolidBrush b = new SolidBrush(Theme.Surface)) e.Graphics.FillRectangle(b, e.Bounds);
            Color c = err ? Theme.Err : (text.StartsWith("! ") ? Theme.Warn : Theme.Ok);
            TextRenderer.DrawText(e.Graphics, (err ? "✖ " : (text.StartsWith("! ") ? "▲ " : "✔ ")) + text.Substring(2), Theme.F(9f, false), new Rectangle(e.Bounds.X + 6, e.Bounds.Y + 2, e.Bounds.Width - 12, e.Bounds.Height - 2), c, TextFormatFlags.WordBreak);
        }

        // ---------- tree and list ----------

        string SelectedCategory() { return tree.SelectedNode == null ? "" : Convert.ToString(tree.SelectedNode.Tag); }

        void FillTree()
        {
            loading = true;
            string keep = SelectedCategory();
            tree.BeginUpdate();
            tree.Nodes.Clear();
            TreeNode all = tree.Nodes.Add(Loc.T("All assets") + "  (" + reg.All(true).Count + ")"); all.Tag = "";
            foreach (AssetCategory top in reg.Categories.Where(delegate(AssetCategory c) { return c.IsTop; }))
            {
                TreeNode tn = all.Nodes.Add(top.DisplayName(Loc.Lang) + "  (" + reg.InCategory(top.Id, true).Count + ")"); tn.Tag = top.Id;
                foreach (AssetCategory sub in reg.Categories.Where(delegate(AssetCategory c) { return c.Parent == top.Id; }))
                {
                    TreeNode sn = tn.Nodes.Add(sub.DisplayName(Loc.Lang) + "  (" + reg.InCategory(sub.Id, true).Count + ")"); sn.Tag = sub.Id;
                }
            }
            all.Expand();
            TreeNode pick = Find(tree.Nodes, keep) ?? all;
            tree.SelectedNode = pick;
            tree.EndUpdate();
            loading = false;
        }

        static TreeNode Find(TreeNodeCollection nodes, string tag)
        {
            foreach (TreeNode n in nodes) { if (Convert.ToString(n.Tag) == tag) return n; TreeNode r = Find(n.Nodes, tag); if (r != null) return r; }
            return null;
        }

        string StateOf(AssetDef d)
        {
            if (d.Disabled) return Loc.T("off");
            if (d.InCode) return Loc.T("in code");
            if (d.Legacy || reg.Validate(d).Any(delegate(AssetIssue i) { return i.Error; })) return Loc.T("incomplete");
            if (!d.Builtin) return Loc.T("mine");
            return reg.IsModified(d.Id) ? Loc.T("changed") : Loc.T("ok");
        }

        void FillList()
        {
            if (list == null) return;
            string cat = SelectedCategory();
            List<AssetDef> items = string.IsNullOrWhiteSpace(search.Text) ? (cat.Length > 0 ? reg.InCategory(cat, true) : reg.All(true)) : reg.Search(search.Text).Where(delegate(AssetDef d) { return cat.Length == 0 || d.Category == cat || d.Category.StartsWith(cat + "/"); }).ToList();
            if (!showOff.Checked) items = items.Where(delegate(AssetDef d) { return !d.Disabled; }).ToList();
            if (onlyIncomplete.Checked) items = items.Where(delegate(AssetDef d) { return StateOf(d) == Loc.T("incomplete"); }).ToList();
            loading = true;
            list.BeginUpdate();
            list.Items.Clear();
            foreach (AssetDef d in items)
            {
                ListViewItem it = new ListViewItem(d.Id);
                it.SubItems.Add(d.DisplayName(Loc.Lang)); it.SubItems.Add(d.ItemKind.Length > 0 ? d.ItemKind : "-"); it.SubItems.Add(StateOf(d));
                it.Tag = d.Id;
                if (d.Id == selectedId) it.Selected = true;
                list.Items.Add(it);
            }
            list.EndUpdate();
            loading = false;
            int incomplete = reg.All(true).Count(delegate(AssetDef d) { return StateOf(d) == Loc.T("incomplete"); });
            status.Text = Loc.T("{0} shown, {1} assets, {2} incomplete", list.Items.Count, reg.All(true).Count, incomplete);
        }

        // ---------- selecting and showing ----------

        bool LeaveOk()
        {
            if (!session.Dirty) return true;
            return Dlg.Ask(this, Loc.T("Discard the changes?"), Loc.T("The asset has changes that are not saved."), Loc.T("Discard"), Loc.T("Keep editing"));
        }

        void OnListSelect()
        {
            if (loading || list.SelectedItems.Count == 0) return;
            string id = Convert.ToString(list.SelectedItems[0].Tag);
            if (id == selectedId) return;
            if (!LeaveOk()) { loading = true; foreach (ListViewItem it in list.Items) it.Selected = Convert.ToString(it.Tag) == selectedId; loading = false; return; }
            selectedId = id;
            badText.Clear();
            session.Begin(id);
            ShowAsset(session.Draft);
        }

        /// <summary>For tests and code: selects an asset as a click on its row would.</summary>
        public bool SelectAsset(string id)
        {
            if (reg.Get(id) == null) return false;
            if (!LeaveOk()) return false;
            selectedId = id; badText.Clear(); session.Begin(id);
            FillList();
            ShowAsset(session.Draft);
            return true;
        }

        void ShowAsset(AssetDef d)
        {
            loading = true;
            bool has = d != null;
            foreach (KeyValuePair<string, TextBox> kv in boxes) { kv.Value.Enabled = has; kv.Value.Text = has ? AssetEditing.Read(d, kv.Key).Replace("\n", "\r\n") : ""; kv.Value.BackColor = Theme.Surface2; }
            if (has) boxes["id"].Text = d.Id;
            boxes["id"].ReadOnly = !has || !session.IsNew;
            FillCategories(has ? d.Category : "");
            cmbKind.Enabled = has; cmbCategory.Enabled = has; symmetric.Enabled = has;
            cmbKind.SelectedItem = has && d.ItemKind.Length > 0 ? d.ItemKind : "";
            symmetric.Checked = has && d.Symmetric;
            AssetView vi = has ? d.ViewOf(ViewDir.PlusI) : null, vj = has ? d.ViewOf(ViewDir.PlusJ) : null;
            mirrorI.Checked = vi != null && vi.MirrorOf >= 0; mirrorJ.Checked = vj != null && vj.MirrorOf >= 0;
            mirrorI.Enabled = mirrorJ.Enabled = btnPngI.Enabled = btnPngJ.Enabled = has;
            Control srcLabel = Controls.Find("source", true).FirstOrDefault();
            if (srcLabel != null) srcLabel.Text = !has ? "" : (d.Source == AssetSource.Png ? "PNG" : Loc.T("recipe") + " " + d.Recipe);
            loading = false;
            RefreshState();
            ShowPictures();
        }

        void FillCategories(string current)
        {
            cmbCategory.Items.Clear();
            foreach (AssetCategory c in reg.Categories.Where(delegate(AssetCategory k) { return !k.IsTop; }))
            {
                AssetCategory top = reg.Category(c.Parent);
                cmbCategory.Items.Add(new KeyValuePair<string, string>(c.Id, (top != null ? top.DisplayName(Loc.Lang) + " / " : "") + c.DisplayName(Loc.Lang)));
            }
            for (int i = 0; i < cmbCategory.Items.Count; i++) if (((KeyValuePair<string, string>)cmbCategory.Items[i]).Key == current) cmbCategory.SelectedIndex = i;
        }

        void ShowPictures()
        {
            AssetDef d = session.Draft;
            if (d == null) { picI.Show(null, "+i", Loc.T("Select an asset")); picJ.Show(null, "+j", ""); picL.Show(null, Loc.T("lights at night"), ""); return; }
            picI.Show(WorldArt.AssetPicture(d, ViewDir.PlusI), Loc.T("looks towards +i"), Loc.T("no picture yet"));
            picJ.Show(WorldArt.AssetPicture(d, ViewDir.PlusJ), Loc.T("looks towards +j"), Loc.T("no picture yet"));
            picL.Show(d.Lights.Count > 0 ? WorldArt.LightPicture(d, 140, 96) : null, Loc.T("lights at night"), Loc.T("no lights"));
        }

        // ---------- editing ----------

        void OnField(string key, string text)
        {
            if (session.Draft == null) return;
            if (session.Set(key, text)) { badText.Remove(key); if (boxes.ContainsKey(key)) boxes[key].BackColor = Theme.Surface2; }
            else { badText[key] = session.LastWhy; if (boxes.ContainsKey(key)) boxes[key].BackColor = Color.FromArgb(70, 36, 38); }
            if (key == "view-i" || key == "view-j" || key == "symmetric" || key == "recipe" || key == "lights") { ShowPictures(); }
            RefreshState();
        }

        /// <summary>For tests and code: types text into a field as a person would.</summary>
        public void TypeInto(string key, string text)
        {
            if (boxes.ContainsKey(key)) boxes[key].Text = text;                       // raises the change that does the rest
            else if (key == "category") { for (int i = 0; i < cmbCategory.Items.Count; i++) if (((KeyValuePair<string, string>)cmbCategory.Items[i]).Key == text) cmbCategory.SelectedIndex = i; }
            else if (key == "item-kind") cmbKind.SelectedItem = text;
            else if (key == "symmetric") symmetric.Checked = text == "true";
        }

        void RefreshState()
        {
            issues.Items.Clear();
            bool bad = badText.Count > 0;
            foreach (KeyValuePair<string, string> kv in badText) issues.Items.Add("x " + kv.Value);
            if (session.Draft != null)
            {
                foreach (AssetIssue i in session.Issues.Where(delegate(AssetIssue x) { return x.Error; })) issues.Items.Add("x " + i.Message);
                foreach (AssetIssue i in session.Issues.Where(delegate(AssetIssue x) { return !x.Error; })) issues.Items.Add("! " + i.Message);
                if (issues.Items.Count == 0) issues.Items.Add("ok " + Loc.T("All rules are met."));
            }
            why.Text = "";
            AssetDef d = session.Draft;
            btnSave.Enabled = !bad && session.CanSave;
            btnRevert.Enabled = d != null && session.Dirty && !session.IsNew;
            AssetDef inReg = d == null ? null : reg.Get(d.Id);
            btnCopy.Enabled = d != null && !session.IsNew && inReg != null && !inReg.InCode;
            btnDelete.Enabled = inReg != null && !session.IsNew && !inReg.Disabled && !inReg.InCode;
            btnDelete.Text = inReg != null && inReg.Builtin ? Loc.T("Switch off") : Loc.T("Delete");
            btnRestore.Enabled = inReg != null && inReg.Builtin && (inReg.Disabled || reg.IsModified(inReg.Id));
            btnSave.BackColor = btnSave.Enabled ? Theme.Accent : Theme.Surface2;
            btnSave.ForeColor = btnSave.Enabled ? Color.White : Theme.Muted;
            Text = Loc.T("Asset manager") + (d != null ? " - " + d.Id + (session.Dirty ? " *" : "") : "");
        }

        void ChoosePng(ViewDir dir)
        {
            if (session.Draft == null) return;
            if (reg.Validate(session.Draft).Any(delegate(AssetIssue i) { return i.Code == "id.format"; })) { Dlg.Info(this, Loc.T("Id needed"), Loc.T("Give the asset a valid id before choosing pictures.")); return; }
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "PNG (*.png)|*.png"; dlg.Title = Loc.T("Choose a picture");
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (!session.SetPicture(dir, dlg.FileName)) { why.Text = session.LastWhy; return; }
                ShowAsset(session.Draft);
            }
        }

        // ---------- buttons ----------

        void SaveAsset()
        {
            List<AssetIssue> iss;
            if (!session.Save(out iss)) { why.Text = iss.Count > 0 ? iss.First(delegate(AssetIssue i) { return i.Error; }).Message : ""; return; }
            selectedId = session.Draft.Id;
            FillTree(); FillList(); ShowAsset(session.Draft);
        }

        string AskId(string label, string initial)
        {
            return Dlg.Input(this, label, Loc.T("Lowercase words joined by dots, for example user.shop.kiosk."), Loc.T("Id"), initial, delegate(string t)
            {
                if (reg.Get(t) != null) return Loc.T("Another asset already has the id {0}.", t);
                AssetDef probe = new AssetDef(); probe.Id = t;
                return AssetValidator.Check(probe, new AssetContext()).Any(delegate(AssetIssue i) { return i.Code == "id.format"; }) ? Loc.T("The id must be lowercase words joined by dots (for example prop.street.lamp), at most 64 characters.") : null;
            }, Loc.T("Create"));
        }

        void NewAsset()
        {
            if (!LeaveOk()) return;
            string cat = SelectedCategory().IndexOf('/') > 0 ? SelectedCategory() : "decor/street";
            string id = AskId(Loc.T("New asset"), "user.thing.new");
            if (id == null) return;
            session.BeginNew(id, cat);
            selectedId = id; badText.Clear();
            ShowAsset(session.Draft);
        }

        void CopyAsset()
        {
            if (session.Draft == null || session.IsNew) return;
            if (!LeaveOk()) return;
            string id = AskId(Loc.T("Copy"), session.Draft.Id + "-copy");
            if (id == null) return;
            session.BeginCopy(selectedId, id);
            selectedId = id; badText.Clear();
            ShowAsset(session.Draft);
        }

        void DeleteAsset()
        {
            AssetDef d = reg.Get(selectedId);
            if (d == null) return;
            string text = d.Builtin ? Loc.T("{0} is switched off (it can be restored).", d.Id) : Loc.T("{0} is deleted with its pictures. This cannot be undone.", d.Id);
            if (!Dlg.Ask(this, d.Builtin ? Loc.T("Switch this asset off?") : Loc.T("Delete this asset?"), text, d.Builtin ? Loc.T("Switch off") : Loc.T("Delete"), Loc.T("Cancel"))) return;
            string reason;
            if (!reg.Delete(d.Id, out reason)) { why.Text = reason; return; }
            session.Begin(d.Builtin ? d.Id : "");
            if (!d.Builtin) selectedId = "";
            FillTree(); FillList(); ShowAsset(d.Builtin ? session.Draft : null);
        }

        void RestoreAsset()
        {
            AssetDef d = reg.Get(selectedId);
            if (d == null || !reg.Restore(d.Id)) return;
            session.Begin(d.Id);
            FillTree(); FillList(); ShowAsset(session.Draft);
        }

        void AddGroup()
        {
            string id = Dlg.Input(this, Loc.T("Add a group"), Loc.T("A group of a category, for example decor/signage."), Loc.T("Id"), (SelectedCategory().Length > 0 ? SelectedCategory().Split('/')[0] : "decor") + "/new", null, Loc.T("Add"));
            if (id == null) return;
            string name = Dlg.Input(this, Loc.T("Add a group"), Loc.T("The name of the group."), Loc.T("Name"), "", delegate(string t) { return t.Length == 0 ? Loc.T("The name of a category must not be empty and at most 40 characters.") : null; }, Loc.T("Add"));
            if (name == null) return;
            string reason;
            if (!reg.AddCategory(id, name, "", out reason)) { why.Text = reason; return; }
            FillTree();
        }

        void DeleteGroup()
        {
            string id = SelectedCategory();
            if (id.Length == 0) return;
            string reason;
            if (!reg.DeleteCategory(id, out reason)) { why.Text = reason; return; }
            FillTree(); FillList();
        }

        // ---------- what tests and code can look at ----------

        public AssetEditSession Session { get { return session; } }
        public bool SaveEnabled { get { return btnSave.Enabled; } }
        public int ListCount { get { return list.Items.Count; } }
        public List<string> IssueLines { get { return issues.Items.Cast<object>().Select(delegate(object o) { return Convert.ToString(o); }).ToList(); } }
        public void ClickSave() { if (btnSave.Enabled) SaveAsset(); }
        public void FilterIncomplete(bool on) { onlyIncomplete.Checked = on; }
        public void SearchFor(string text) { search.Text = text; }
        public void SelectCategory(string id) { TreeNode n = Find(tree.Nodes, id); if (n != null) tree.SelectedNode = n; }
    }
}
