// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ClaudeTogether
{
    // The floor control: looking and clicking.
    partial class FloorView : Control
    {
        // ---------- looking and clicking ----------

        /// <summary>Logical picture position of a mouse position.</summary>
        Point Logical(Point m)
        {
            int s = Scale();
            Point o = Origin();
            Rectangle v = ViewRect;
            return new Point((int)Math.Floor((m.X - o.X) / (double)s) + v.X, (int)Math.Floor((m.Y - o.Y) / (double)s) + v.Y);
        }

        static int Tile(int logical, int origin) { return (int)Math.Floor((logical - origin) / 16.0); }

        /// <summary>The desk under a mouse position (the desk, its monitor and its chair), or -1.</summary>
        int DeskAt(Point m)
        {
            Point l = Logical(m);
            if (rot != 0)
            {
                for (int i = 0; i < layout.Slots.Count; i++)
                {
                    Slot sl = layout.Slots[i];
                    Rectangle table = geo.Rect(sl.X * 16, sl.Y * 16 + 2, 32, 12), chair = geo.Rect(sl.X * 16, sl.Y * 16 + 16, 16, 16);
                    if (new Rectangle(table.X, table.Y - 22, table.Width, table.Height + 22).Contains(l) || new Rectangle(chair.X, chair.Y - 17, chair.Width, chair.Height + 17).Contains(l)) return i;
                }
                return -1;
            }
            for (int i = 0; i < layout.Slots.Count; i++)
            {
                Slot sl = layout.Slots[i];
                int x = FloorArt.Ox + sl.X * 16, y = FloorArt.Oy + sl.Y * 16;
                if (l.X >= x - 2 && l.X < x + 34 && l.Y >= y - 8 && l.Y < y + 32) return i;
            }
            return -1;
        }

        /// <summary>The decoration under a mouse position, or -1. Rugs are only taken when nothing else is there.</summary>
        int ItemAt(Point m)
        {
            Point l = Logical(m);
            int tx = Tile(l.X, FloorArt.Ox), ty = Tile(l.Y, FloorArt.Oy);
            int rug = -1;
            for (int i = office.Items.Count - 1; i >= 0; i--)
            {
                DecorItem it = office.Items[i];
                DecorKind k = Decorating.Find(it.Kind, it.Variant);
                if (k == null) continue;
                int top = it.Y - (k.OnWall || it.Kind == PropKind.Rug ? 0 : 1);     // tall things reach one row up
                if (tx >= it.X && tx < it.X + k.Wid(it.Rot) && ty >= top && ty < it.Y + k.Hei(it.Rot))
                {
                    if (it.Kind == PropKind.Rug) { if (rug < 0) rug = i; }
                    else return i;
                }
            }
            return rug;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (menu != null) { MoveMenu(Logical(e.Location)); return; }
            if (editing)
            {
                mouseLogical = null;
                Point at = Logical(e.Location);
                if (panel != null && panel.Moving)
                {
                    if (panel.MoveTo(at)) { Compose(); Invalidate(); }
                    return;
                }
                if (panel != null && panel.Contains(at))
                {
                    Cursor = panel.Clickable(at) ? Cursors.Hand : Cursors.Default;
                    if (panel.Move(at)) { Compose(); Invalidate(); }
                    return;
                }
                if (panel != null && panel.Move(new Point(-1, -1))) { Compose(); Invalidate(); }
                MoveEditing(e.Location);
                return;
            }
            mouseLogical = Logical(e.Location);
            if (level == 3 && panning && e.Button == MouseButtons.Left) { RoomMove(e); return; }
            if (level == 4 && panning && e.Button == MouseButtons.Left) { AnnexMove(e); return; }
            if (level == 2 && panning && e.Button == MouseButtons.Left)
            {
                if (!panMoved && (Math.Abs(mouseLogical.Value.X - panStart.X) > 3 || Math.Abs(mouseLogical.Value.Y - panStart.Y) > 3)) { panMoved = true; UserNav(); }
                if (panMoved)
                {
                    WorldArt.Drag(mouseLogical.Value.X - panLast.X, mouseLogical.Value.Y - panLast.Y);
                    Cursor = Cursors.SizeAll;
                    if (watch.ElapsedMilliseconds - lastDragDraw >= 16)              // a mouse can send a thousand moves a second: draw at most about 60 a second
                    {
                        lastDragDraw = watch.ElapsedMilliseconds;
                        Compose();
                        Invalidate();
                    }
                }
                panLast = mouseLogical.Value;
                return;
            }
            if (card != null)
            {
                int cb = card.Box.Contains(mouseLogical.Value) ? card.ButtonAt(mouseLogical.Value) : 0;
                if (cb != card.Hover) { card.Hover = cb; Compose(); Invalidate(); }
                if (card.Box.Contains(mouseLogical.Value)) { Cursor = cb != 0 ? Cursors.Hand : Cursors.Default; return; }
            }
            string hb = FloorHud.ButtonAt(HudButtons(), mouseLogical.Value);
            if (hb != hudHover) { hudHover = hb; Cursor = hb != null ? Cursors.Hand : Cursors.Default; Compose(); Invalidate(); }
            string buttonTip = hb == "rotate" ? Loc.T("Turn the office (R)") : "";
            if (hb != null || tipText == Loc.T("Turn the office (R)"))
            {
                if (buttonTip != tipText) { tipText = buttonTip; tip.SetToolTip(this, buttonTip); }
                if (hb != null) return;
            }
            if (level == 3) { RoomMove(e); return; }
            if (level == 4) { AnnexMove(e); return; }
            if (level == 2)
            {
                if (cedit != null) { CityEditMove(mouseLogical.Value); return; }
                string hot = fadePhase == 0 && menu == null ? WorldArt.HotAt(mouseLogical.Value) : null;
                if (hot != worldHover) { worldHover = hot; Compose(); Invalidate(); }
                Cursor = hot != null ? Cursors.Hand : Cursors.Default;
                string mine = hot == null && fadePhase == 0 && menu == null ? WorldArt.TravellerAt(mouseLogical.Value) : null;       // a worker of the office in the street
                string st = mine != null ? mine : hot == "office" || hot != null && hot.StartsWith("enter:") ? Loc.T("Go inside") : (hot == "bin" ? Loc.T("Dumpster: {0} of {1} bags", crowd != null ? crowd.Street.Bags : 0, WorldLife.Capacity) : "");
                if (st != tipText) { tipText = st; tip.SetToolTip(this, st); }
                return;
            }
            bool overLift = ElevatorAt(e.Location);
            if (overLift != liftHover) liftHover = overLift;
            if (overLift)
            {
                Cursor = Cursors.Hand;
                string et = level == 0 ? Loc.T("Go upstairs") : Loc.T("Go downstairs");
                if (et != tipText) { tipText = et; tip.SetToolTip(this, et); }
                return;
            }
            if (MainDoorAt(e.Location))
            {
                Cursor = Cursors.Hand;
                string dt = Loc.T("Go outside");
                if (dt != tipText) { tipText = dt; tip.SetToolTip(this, dt); }
                return;
            }
            if (tipText == Loc.T("Go upstairs") || tipText == Loc.T("Go downstairs") || tipText == Loc.T("Go outside") || tipText == Loc.T("Go inside")) { tipText = ""; tip.SetToolTip(this, ""); }
            Npc under = WorkerAt(e.Location);
            if (under != null)
            {
                Cursor = Cursors.Hand;
                string wt = WorkerTip(under);
                if (wt != tipText) { tipText = wt; tip.SetToolTip(this, wt); }
                if (hover != -1) { hover = -1; Compose(); Invalidate(); }
                return;
            }
            int h = level == 0 ? DeskAt(e.Location) : -1;
            string thing = rot != 0 ? null : FloorAnim.KeyAt(Shown, Tile(mouseLogical.Value.X, FloorArt.Ox), Tile(mouseLogical.Value.Y, FloorArt.Oy));
            Cursor = h >= 0 || thing != null ? Cursors.Hand : Cursors.Default;
            if (h == hover) return;
            hover = h;
            string text = "";
            if (h >= 0)
            {
                Account a = AccountAt(h);
                if (a != null)
                {
                    CardState st = StateOf(a);
                    Presence pr;
                    bool busyNow = presence.TryGetValue(a.Name, out pr) && pr == Presence.Busy;
                    text = a.Name + "  ·  " + (busyNow ? Loc.T("Busy") : st == CardState.Running ? Loc.T("Running") : (st == CardState.NeedLogin ? Loc.T("Sign-in needed") : Loc.T("Ready")));
                }
                else text = Loc.T("New account");
            }
            if (text != tipText) { tipText = text; tip.SetToolTip(this, text); }
            Compose();
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            liftHover = false;
            doorWanted = false; portalWanted = null;
            mouseLogical = null;
            if (hudHover != null) { hudHover = null; Compose(); Invalidate(); }
            if (editing || hover == -1) return;
            hover = -1;
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (menu != null) { ClickMenu(Logical(e.Location)); return; }
            if (level >= 2 && e.Button == MouseButtons.Left)
            {
                bool dragged = panMoved;
                panning = false; panMoved = false;
                if (dragged) { Cursor = Cursors.Default; return; }
            }
            if (editing)
            {
                if (panel != null && panel.Moving) { panel.EndMove(); return; }
                if (e.Button == MouseButtons.Left && panel != null && panel.Contains(Logical(e.Location)) && !Dragging) return;
                if (e.Button == MouseButtons.Left) FinishDrag();
                return;
            }
            if (card != null && e.Button == MouseButtons.Left)
            {
                if (card.Box.Contains(Logical(e.Location))) { ClickCard(Logical(e.Location)); return; }
                Npc other = WorkerAt(e.Location);
                if (other == null || other.Account != card.Account) { CloseCard(); if (other == null) return; }
            }
            if (e.Button == MouseButtons.Left && hudHover != null && FloorHud.ButtonAt(HudButtons(), Logical(e.Location)) == hudHover)
            {
                if (hudHover == "back") { if (level == 3) LeaveRoom(); else if (level == 4) LeaveNewPlaces(); else LeaveWorld(); return; }
                if (hudHover == "places") { EnterNewPlaces(); return; }
                if (hudHover == "maps") { ShowMapMenu(); return; }
                if (hudHover == "follow") { ShowFollowMenu(); return; }
                if (hudHover == "cityedit") { ToggleCityEdit(); return; }
                if (HudAction != null) HudAction(hudHover);
                return;
            }
            if (level == 3) { if (e.Button == MouseButtons.Left) RoomClick(Logical(e.Location)); return; }
            if (level == 4) { if (e.Button == MouseButtons.Left) AnnexClick(Logical(e.Location)); return; }
            if (e.Button == MouseButtons.Left && ElevatorAt(e.Location)) { UseElevator(); return; }
            if (cedit != null && level == 2) { CityEditUp(e); return; }
            if (level == 2)
            {
                if (e.Button != MouseButtons.Left || fadePhase != 0) return;
                string hot = WorldArt.HotAt(Logical(e.Location));
                if (hot == "office") LeaveWorld();
                else if (hot != null && hot.StartsWith("enter:")) EnterRoom(hot.Substring(6));
                else if (hot == "bin") { binLidUntil = (frozen ? clockMs : watch.ElapsedMilliseconds) + 1800; Compose(); Invalidate(); }
                return;
            }
            if (e.Button == MouseButtons.Left && MainDoorAt(e.Location)) { EnterWorld(); return; }
            if (e.Button == MouseButtons.Left)
            {
                Npc w = WorkerAt(e.Location);
                if (w != null) { OpenCard(w.Account); return; }
            }
            int h = level == 0 ? DeskAt(e.Location) : -1;
            if (h < 0)
            {
                if (e.Button != MouseButtons.Left) return;
                Point lp = Logical(e.Location);
                string key = rot != 0 ? null : FloorAnim.KeyAt(Shown, Tile(lp.X, FloorArt.Ox), Tile(lp.Y, FloorArt.Oy));
                if (key != null && key.StartsWith("bin:")) CountBinClick(key);
                if (key != null)       // a tap, the coffee machine, an arcade game: it runs for a while
                {
                    active.Activate(key, frozen ? clockMs : watch.ElapsedMilliseconds, FloorAnim.Duration(key));
                    Compose();
                    Invalidate();
                }
                return;
            }
            Account a = AccountAt(h);
            if (a != null)
            {
                if (Act == null) return;
                if (e.Button == MouseButtons.Right) Act(a, "menu");
                else if (e.Button == MouseButtons.Left) Act(a, StateOf(a) == CardState.NeedLogin ? "login" : "open");
            }
            else if (e.Button == MouseButtons.Left && AddRequested != null) AddRequested(h);
        }
    }
}
