// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClaudeTogether
{
    // The floor control: editing the city outside. Nothing moves while it is edited; things are picked, moved, turned, copied, deleted and placed with the mouse and a pixel toolbar.
    partial class FloorView : Control
    {
        enum CityTool { Select, Place, Paste }

        EditSession cedit;                       // the session while the city is edited, else null
        CityTool ctool = CityTool.Select;
        List<EditTemplate> cpalette = new List<EditTemplate>();
        EditKind ctab = EditKind.Building;
        int cpal;                                // the chosen template within the tab
        int cseed;                               // the look of what is placed
        object cdrag;                            // the thing being dragged
        double cgrabI, cgrabJ;                   // where it was taken, relative to its anchor
        bool cdragMoved;
        double chI = double.NaN, chJ = double.NaN;      // the ground under the mouse
        string cstatus = "", cstatusBad = "";
        readonly List<KeyValuePair<string, Rectangle>> cbuttons = new List<KeyValuePair<string, Rectangle>>();
        Rectangle cbar;
        string cbarHover;

        public bool CityEditing { get { return cedit != null; } }

        /// <summary>Starts or ends editing the city (in the street only).</summary>
        public void ToggleCityEdit()
        {
            if (cedit != null) EndCityEdit(true);
            else BeginCityEdit();
        }

        public void BeginCityEdit()
        {
            if (level != 2 || fadePhase != 0 || cedit != null) return;
            cedit = new EditSession();
            cpalette = EditPalette.Items();
            ctool = CityTool.Select; ctab = EditKind.Building; cpal = 0; cseed = 0; cdrag = null; cstatus = ""; cstatusBad = "";
            WorldArt.EditMode = true;
            WorldArt.EditHook = DrawEditOverlay;
            hudHover = null; worldHover = null;
            Compose(); Invalidate();
        }

        /// <summary>Ends editing; what was changed is written to the map file.</summary>
        public void EndCityEdit(bool save)
        {
            if (cedit == null) return;
            if (save && cedit.Dirty) cedit.Save();
            cedit = null; cdrag = null;
            WorldArt.EditMode = false;
            WorldArt.EditHook = null;
            Cursor = Cursors.Default;
            Compose(); Invalidate();
        }

        /// <summary>The session of the city editor (for tests and screenshots), or null.</summary>
        public EditSession CitySession { get { return cedit; } }

        // ---------- the toolbar ----------

        List<EditTemplate> Tab()
        {
            return cpalette.Where(delegate(EditTemplate t) { return t.Kind == ctab; }).ToList();
        }

        EditTemplate Chosen()
        {
            List<EditTemplate> l = Tab();
            if (l.Count == 0) return null;
            return l[((cpal % l.Count) + l.Count) % l.Count];
        }

        void LayoutCityBar()
        {
            cbuttons.Clear();
            Rectangle a = WorldArt.Area.IsEmpty ? new Rectangle(0, 0, geo.W, geo.H) : WorldArt.Area;
            int h = 2 * PixelUi.ButtonH + 22;
            cbar = new Rectangle(a.X + 6, a.Bottom - h - 6, Math.Min(a.Width - 12, 520), h);
            int x = cbar.X + 6, y = cbar.Y + 6;
            string[][] row1 = {
                new[] { "select", Loc.T("Select") }, new[] { "turn", Loc.T("Turn") }, new[] { "delete", Loc.T("Delete") }, new[] { "copy", Loc.T("Copy") }, new[] { "paste", Loc.T("Paste") }, new[] { "replace", Loc.T("Replace") },
                new[] { "undo", Loc.T("Undo") }, new[] { "redo", Loc.T("Redo") }, new[] { "save", Loc.T("Save") } };
            foreach (string[] b in row1)
            {
                int w = PixelUi.ButtonWidth(b[1], false);
                cbuttons.Add(new KeyValuePair<string, Rectangle>(b[0], new Rectangle(x, y, w, PixelUi.ButtonH)));
                x += w + 3;
            }
            x = cbar.X + 6; y += PixelUi.ButtonH + 4;
            string[][] tabs = { new[] { "tab0", Loc.T("Buildings") }, new[] { "tab1", Loc.T("Trees") }, new[] { "tab2", Loc.T("Things") } };
            foreach (string[] b in tabs)
            {
                int w = PixelUi.ButtonWidth(b[1], false);
                cbuttons.Add(new KeyValuePair<string, Rectangle>(b[0], new Rectangle(x, y, w, PixelUi.ButtonH)));
                x += w + 3;
            }
            x += 4;
            cbuttons.Add(new KeyValuePair<string, Rectangle>("prev", new Rectangle(x, y, 13, PixelUi.ButtonH))); x += 16;
            EditTemplate t = Chosen();
            int nameW = 120;
            cbuttons.Add(new KeyValuePair<string, Rectangle>("place", new Rectangle(x, y, nameW, PixelUi.ButtonH))); x += nameW + 3;
            cbuttons.Add(new KeyValuePair<string, Rectangle>("next", new Rectangle(x, y, 13, PixelUi.ButtonH)));
        }

        string CityBarAt(Point p)
        {
            if (cedit == null) return null;
            foreach (KeyValuePair<string, Rectangle> b in cbuttons) if (b.Value.Contains(p)) return b.Key;
            return null;
        }

        bool CityBarContains(Point p) { return cedit != null && cbar.Contains(p); }

        bool CityEnabled(string id)
        {
            switch (id)
            {
                case "undo": return cedit.CanUndo;
                case "redo": return cedit.CanRedo;
                case "save": return cedit.Dirty;
                case "turn": case "delete": case "copy": return cedit.Selected != null;
                case "paste": return cedit.HasClipboard;
                case "replace": return cedit.Selected != null && Chosen() != null && Chosen().Kind == EditGeom.KindOf(cedit.Selected);
                default: return true;
            }
        }

        void DrawCityBar(Px p)
        {
            if (cedit == null) return;
            LayoutCityBar();
            PixelUi.Panel(p, cbar);
            foreach (KeyValuePair<string, Rectangle> b in cbuttons)
            {
                bool hov = cbarHover == b.Key, en = CityEnabled(b.Key);
                string id = b.Key;
                if (id == "prev" || id == "next") { PixelUi.Button(p, b.Value, id == "prev" ? "<" : ">", PixelStyle.Secondary, hov, true, false); continue; }
                if (id == "place")
                {
                    EditTemplate t = Chosen();
                    PixelUi.Button(p, b.Value, PixelUi.Fit(t != null ? t.Name : "-", 22), ctool == CityTool.Place ? PixelStyle.Primary : PixelStyle.Secondary, hov, true, false);
                    continue;
                }
                bool lit = (id == "select" && ctool == CityTool.Select) || (id == "paste" && ctool == CityTool.Paste) || (id == "tab0" && ctab == EditKind.Building) || (id == "tab1" && ctab == EditKind.Tree) || (id == "tab2" && ctab == EditKind.Prop);
                string text = id == "select" ? Loc.T("Select") : id == "turn" ? Loc.T("Turn") : id == "delete" ? Loc.T("Delete") : id == "copy" ? Loc.T("Copy") : id == "paste" ? Loc.T("Paste") : id == "replace" ? Loc.T("Replace") : id == "undo" ? Loc.T("Undo") : id == "redo" ? Loc.T("Redo") : id == "save" ? Loc.T("Save") : id == "tab0" ? Loc.T("Buildings") : id == "tab1" ? Loc.T("Trees") : Loc.T("Things");
                PixelUi.Button(p, b.Value, text, lit ? PixelStyle.Primary : PixelStyle.Secondary, hov, en, false);
            }
            // the line below the buttons: what is selected, or why something was refused
            int ty = cbar.Bottom - 12;
            string line; int ink;
            if (cstatusBad.Length > 0) { line = cstatusBad; ink = PixelUi.Bad; }
            else if (cedit.Selected != null) { line = WorldArt.NameOfThing(cedit.Selected) + (EditGeom.Locked(cedit.Selected) ? "  (" + Loc.T("locked") + ")" : ""); ink = PixelUi.Gold; }
            else if (ctool == CityTool.Place) { line = Loc.T("Click on the ground to place it. R: another look. Esc: stop"); ink = PixelUi.Dim; }
            else if (ctool == CityTool.Paste) { line = Loc.T("Click on the ground to paste. Esc: stop"); ink = PixelUi.Dim; }
            else { line = cstatus.Length > 0 ? cstatus : Loc.T("Click a thing to select it, drag it to move it"); ink = PixelUi.Dim; }
            PixelUi.Text(p, PixelUi.Fit(line, (cbar.Width - 14) / 4), cbar.X + 7, ty, ink);
        }

        // ---------- the overlay on the map ----------

        static void FillQuad(Px p, Iso g, double i0, double i1, double j0, double j1, int rgb, int alpha)
        {
            Point T = new Point(g.X(i0, j0), g.Y(i0, j0, 0)), R = new Point(g.X(i1, j0), g.Y(i1, j0, 0)), B = new Point(g.X(i1, j1), g.Y(i1, j1, 0)), L = new Point(g.X(i0, j1), g.Y(i0, j1, 0));
            for (int y = T.Y; y <= B.Y; y++)
            {
                double xl = y <= L.Y ? Lerp(T, L, y) : Lerp(L, B, y), xr = y <= R.Y ? Lerp(T, R, y) : Lerp(R, B, y);
                int x0 = (int)Math.Round(Math.Min(xl, xr)), x1 = (int)Math.Round(Math.Max(xl, xr));
                if (x1 > x0) p.RA(x0, y, x1 - x0, 1, rgb, alpha);
            }
        }

        static double Lerp(Point a, Point b, int y) { return b.Y == a.Y ? a.X : a.X + (b.X - a.X) * (y - a.Y) / (double)(b.Y - a.Y); }

        static void OutlineQuad(Iso g, double i0, double i1, double j0, double j1, int rgb)
        {
            int[] x = { g.X(i0, j0), g.X(i1, j0), g.X(i1, j1), g.X(i0, j1) }, y = { g.Y(i0, j0, 0), g.Y(i1, j0, 0), g.Y(i1, j1, 0), g.Y(i0, j1, 0) };
            for (int k = 0; k < 4; k++) g.Line(x[k], y[k], x[(k + 1) % 4], y[(k + 1) % 4], rgb, 1);
        }

        static void Ghost(Px p, Iso g, object o, bool ok, bool selected)
        {
            double i0, i1, j0, j1; EditGeom.Footprint(o, out i0, out i1, out j0, out j1);
            if (i1 - i0 < 0.4) { double c = (i0 + i1) / 2; i0 = c - 0.2; i1 = c + 0.2; }
            if (j1 - j0 < 0.4) { double c = (j0 + j1) / 2; j0 = c - 0.2; j1 = c + 0.2; }
            int rgb = selected ? 0xFFE070 : (ok ? 0x50E070 : 0xF05040);
            FillQuad(p, g, i0, i1, j0, j1, rgb, selected ? 46 : 70);
            OutlineQuad(g, i0, i1, j0, j1, rgb);
        }

        /// <summary>Drawn over the city (in map pixels): the selection, and the ghost of what is dragged, placed or pasted, green where it may stand and red where it may not.</summary>
        void DrawEditOverlay(Px p, Iso g)
        {
            if (cedit == null) return;
            if (cedit.Selected != null && !(cdrag != null && cdragMoved)) Ghost(p, g, cedit.Selected, true, true);
            if (double.IsNaN(chI)) return;
            if (cdrag != null && cdragMoved)
            {
                object o = EditGeom.Clone(cdrag);
                EditKind k = EditGeom.KindOf(cdrag);
                EditGeom.SetAnchor(o, EditSession.Snap(k, chI + cgrabI), EditSession.Snap(k, chJ + cgrabJ));
                Ghost(p, g, o, cedit.WhyNotMove(cdrag, chI + cgrabI, chJ + cgrabJ) == null, false);
            }
            else if (ctool == CityTool.Place && Chosen() != null && cbarHover == null)
            {
                EditTemplate t = Chosen();
                object o = t.Make(EditSession.Snap(t.Kind, chI), EditSession.Snap(t.Kind, chJ), cseed);
                Ghost(p, g, o, cedit.WhyNotPlace(t, chI, chJ) == null, false);
            }
            else if (ctool == CityTool.Paste && cedit.HasClipboard && cbarHover == null)
            {
                object o = cedit.ClipboardCopy();
                EditKind k = EditGeom.KindOf(o);
                EditGeom.SetAnchor(o, EditSession.Snap(k, chI), EditSession.Snap(k, chJ));
                Ghost(p, g, o, cedit.WhyNotPaste(chI, chJ) == null, false);
            }
        }

        // ---------- the mouse and the keys ----------

        void CityRefresh() { Compose(); Invalidate(); }

        void CitySay(string why) { cstatusBad = why ?? ""; if (why == null) cstatus = ""; }

        void CityDo(string id)
        {
            switch (id)
            {
                case "select": ctool = CityTool.Select; cstatusBad = ""; break;
                case "turn": if (cedit.Selected != null) CitySay(cedit.Rotate(cedit.Selected)); break;
                case "delete": if (cedit.Selected != null) CitySay(cedit.Delete(cedit.Selected)); break;
                case "copy": if (cedit.Selected != null) { cedit.Copy(cedit.Selected); cstatus = Loc.T("Copied"); cstatusBad = ""; } break;
                case "paste": if (cedit.HasClipboard) { ctool = CityTool.Paste; cstatusBad = ""; } break;
                case "replace": if (cedit.Selected != null && Chosen() != null) CitySay(cedit.Replace(cedit.Selected, Chosen().Number)); break;
                case "undo": cedit.Undo(); cstatusBad = ""; break;
                case "redo": cedit.Redo(); cstatusBad = ""; break;
                case "save": if (cedit.Save()) { cstatus = Loc.T("Saved"); cstatusBad = ""; } else CitySay(Loc.T("Could not save")); break;
                case "tab0": ctab = EditKind.Building; cpal = 0; ctool = CityTool.Place; cseed = 0; break;
                case "tab1": ctab = EditKind.Tree; cpal = 0; ctool = CityTool.Place; cseed = 0; break;
                case "tab2": ctab = EditKind.Prop; cpal = 0; ctool = CityTool.Place; cseed = 0; break;
                case "prev": cpal--; ctool = CityTool.Place; cseed = 0; break;
                case "next": cpal++; ctool = CityTool.Place; cseed = 0; break;
                case "place": ctool = CityTool.Place; cstatusBad = ""; break;
            }
            if (cedit.Selected != null && EditGeom.Holder(cedit.Selected) == null) cedit.Selected = null;
            CityRefresh();
        }

        /// <summary>A mouse button went down in the street while it is edited. True when it was used.</summary>
        bool CityEditDown(MouseEventArgs e)
        {
            Point pt = Logical(e.Location);
            if (hudHover != null) return false;
            string b = CityBarAt(pt);
            if (b != null) { if (e.Button == MouseButtons.Left && CityEnabled(b)) CityDo(b); return true; }
            if (CityBarContains(pt)) return true;
            double gi, gj; WorldArt.GroundAtPoint(pt, out gi, out gj);
            chI = gi; chJ = gj;
            if (e.Button == MouseButtons.Right) { ctool = CityTool.Select; cedit.Selected = null; cstatusBad = ""; CityRefresh(); return true; }
            if (e.Button != MouseButtons.Left) return true;
            if (ctool == CityTool.Place)
            {
                EditTemplate t = Chosen();
                if (t != null)
                {
                    string why; object o = cedit.Place(t, gi, gj, cseed, out why);
                    CitySay(why);
                    if (o != null) cedit.Selected = null;
                }
                CityRefresh();
                return true;
            }
            if (ctool == CityTool.Paste)
            {
                string why; object o = cedit.Paste(gi, gj, out why);
                CitySay(why);
                CityRefresh();
                return true;
            }
            object hit = WorldArt.PickAt(pt);
            cedit.Selected = hit; cstatusBad = "";
            if (hit != null)
            {
                double ai, aj; EditGeom.Anchor(hit, out ai, out aj);
                cdrag = hit; cgrabI = ai - gi; cgrabJ = aj - gj; cdragMoved = false;
                panStart = pt;
                CityRefresh();
                return true;
            }
            CityRefresh();
            return false;                                   // nothing there: the map is dragged as usual
        }

        void CityEditMove(Point lp)
        {
            string bh = CityBarAt(lp);
            bool over = CityBarContains(lp);
            if (bh != cbarHover) { cbarHover = bh; CityRefresh(); }
            if (over) { Cursor = bh != null ? Cursors.Hand : Cursors.Default; return; }
            double gi, gj; WorldArt.GroundAtPoint(lp, out gi, out gj);
            chI = gi; chJ = gj;
            if (cdrag != null)
            {
                if (!cdragMoved && (Math.Abs(lp.X - panStart.X) > 3 || Math.Abs(lp.Y - panStart.Y) > 3)) cdragMoved = true;
                Cursor = Cursors.SizeAll;
                if (cdragMoved) CityRefresh();
                return;
            }
            Cursor = ctool == CityTool.Select ? (WorldArt.PickAt(lp) != null ? Cursors.Hand : Cursors.Default) : Cursors.Cross;
            if (ctool != CityTool.Select) CityRefresh();
        }

        void CityEditUp(MouseEventArgs e)
        {
            if (cdrag == null) return;
            object o = cdrag; bool moved = cdragMoved;
            cdrag = null; cdragMoved = false;
            Cursor = Cursors.Default;
            if (moved && e.Button == MouseButtons.Left)
            {
                string why = cedit.Move(o, chI + cgrabI, chJ + cgrabJ);
                CitySay(why);
            }
            CityRefresh();
        }

        void CityEditKey(KeyEventArgs e)
        {
            bool ctrl = e.Control;
            if (e.KeyCode == Keys.Escape)
            {
                if (cdrag != null) { cdrag = null; cdragMoved = false; }
                else if (ctool != CityTool.Select) ctool = CityTool.Select;
                else cedit.Selected = null;
                cstatusBad = "";
            }
            else if (e.KeyCode == Keys.Delete) { if (cedit.Selected != null) CitySay(cedit.Delete(cedit.Selected)); }
            else if (e.KeyCode == Keys.R) { if (ctool == CityTool.Place) cseed++; else if (cedit.Selected != null) CitySay(cedit.Rotate(cedit.Selected)); }
            else if (ctrl && e.KeyCode == Keys.Z) { if (e.Shift) cedit.Redo(); else cedit.Undo(); cstatusBad = ""; }
            else if (ctrl && e.KeyCode == Keys.Y) { cedit.Redo(); cstatusBad = ""; }
            else if (ctrl && e.KeyCode == Keys.C) { if (cedit.Selected != null) { cedit.Copy(cedit.Selected); cstatus = Loc.T("Copied"); } }
            else if (ctrl && e.KeyCode == Keys.V) { if (cedit.HasClipboard) ctool = CityTool.Paste; }
            else if (ctrl && e.KeyCode == Keys.S) { if (cedit.Save()) cstatus = Loc.T("Saved"); else CitySay(Loc.T("Could not save")); }
            else return;
            if (cedit.Selected != null && EditGeom.Holder(cedit.Selected) == null) cedit.Selected = null;
            CityRefresh();
        }
    }
}
