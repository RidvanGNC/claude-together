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
    // The floor control: decorating mode.
    partial class FloorView : Control
    {
        // ---------- decorating ----------

        public void BeginEdit()
        {
            if (editing || level != 0 || fadePhase != 0) return;
            editing = true;
            card = null;
            rotBeforeEdit = rot;
            if (rot != 0) SetRotation(0);              // decorating happens in the usual view
            hover = -1;
            Cursor = Cursors.Default;
            selDesk = selItem = -1;
            panel = new FloorPanel(this);
            Compose();
            Invalidate();
            Focus();
        }

        public void EndEdit()
        {
            if (!editing) return;
            CancelDrag();
            placing = null;
            editing = false;
            selDesk = selItem = -1;
            panel.Dispose();
            panel = null;
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
            if (rotBeforeEdit != 0) { int back = rotBeforeEdit; rotBeforeEdit = 0; SetRotation(back); }
            if (EditEnded != null) EditEnded();
        }

        void Notice(Why why)
        {
            if (panel != null) panel.Say(why);
        }

        void Saved()
        {
            if (Changed != null) Changed();
            if (panel != null) panel.RefreshSelection();
        }

        public void StartPlacing(DecorKind kind)
        {
            CancelDrag();
            placing = kind;
            turn = 0;
            selDesk = selItem = -1;
            Cursor = Cursors.Cross;
            ghostX = -5; ghostY = -5; ghostWhy = Why.Outside;
            Compose();
            Invalidate();
            Focus();
            if (panel != null) panel.RefreshSelection();
        }

        /// <summary>What is selected, for the panel: a desk ("account" or empty) or a decoration.</summary>
        public string SelectionName()
        {
            if (selDesk >= 0)
            {
                string a = office.Desks[selDesk].Account;
                return a == null ? Loc.T("Empty desk") : Loc.T("Desk: {0}", a);
            }
            if (selItem >= 0 && selItem < office.Items.Count)
            {
                DecorKind k = Decorating.Find(office.Items[selItem].Kind, office.Items[selItem].Variant);
                return k == null ? "" : Loc.T(k.Name);
            }
            if (placing != null) return Loc.T(placing.Name);
            return "";
        }

        public bool CanRemoveSelected { get { return selItem >= 0; } }
        public DecorKind Placing { get { return placing; } }

        /// <summary>True while a desk or a thing is being dragged.</summary>
        public bool Dragging { get { return dragDesk >= 0 || dragItem >= 0; } }

        /// <summary>The room the style tab of the panel works on: 0 the office, 1 the kitchen, 2 the hall, 3 the game room.</summary>
        public int StyleRoom
        {
            get { return styleRoom; }
            set { if (value == styleRoom || value < 0 || value >= OfficeStyles.Rooms.Length) return; styleRoom = value; Compose(); Invalidate(); }
        }

        static RoomKind KindOfRoom(int index)
        {
            switch (index) { case 1: return RoomKind.Kitchen; case 2: return RoomKind.Hall; case 3: return RoomKind.Game; default: return RoomKind.Office; }
        }

        public void RemoveSelected()
        {
            if (selItem < 0 || selItem >= office.Items.Count) return;
            office.Items.RemoveAt(selItem);
            selItem = -1;
            Rebuild();
            Saved();
        }

        public void SetFloor(string style)
        {
            if (office.RoomFloor[styleRoom] == style) return;
            office.RoomFloor[styleRoom] = style;
            Rebuild();
            Saved();
        }

        public void SetWallpaper(string style)
        {
            if (office.RoomWall[styleRoom] == style) return;
            office.RoomWall[styleRoom] = style;
            Rebuild();
            Saved();
        }

        /// <summary>Back to the starting arrangement. Accounts stay at a desk.</summary>
        /// <summary>Asks, then puts the office back to the start.</summary>
        public void AskReset()
        {
            if (Dlg.Ask(FindForm(), Loc.T("Reset the building?"), Loc.T("Desks, decorations, floors and wallpapers of all rooms go back to the start. Accounts keep a desk."), Loc.T("Reset"), Loc.T("Cancel")))
                ResetOffice();
        }

        public void ResetOffice()
        {
            CancelDrag();
            placing = null;
            OfficeState d = OfficeState.Default();
            for (int i = 0; i < d.Desks.Count && i < office.Desks.Count; i++) d.Desks[i].Account = office.Desks[i].Account;
            office = d;
            selDesk = selItem = -1;
            Rebuild();
            Saved();
        }

        void CancelDrag()
        {
            dragDesk = dragItem = -1;
            without = null;
            if (dragStatic != null) { dragStatic.Dispose(); dragStatic = null; }
        }

        void MoveEditing(Point m)
        {
            lastEdit = m;
            if (dragDesk < 0 && dragItem < 0 && placing == null) return;
            Point l = Logical(m);
            int tx = Tile(l.X, FloorArt.Ox), ty = Tile(l.Y, FloorArt.Oy);
            int gx, gy;
            Why why;
            if (dragDesk >= 0)
            {
                gx = tx - grabX; gy = ty - grabY;
                why = Decorating.CanMoveDesk(office, dragDesk, gx, gy);
            }
            else if (dragItem >= 0)
            {
                DecorItem it = office.Items[dragItem];
                DecorKind k = Decorating.Find(it.Kind, it.Variant);
                gx = tx - grabX; gy = k.OnWall ? Decorating.WallRowAt(layout, tx, ty) : ty - grabY;
                why = Decorating.CanPlaceItem(office, dragItem, gx, gy, turn);
            }
            else
            {
                gx = tx - (placing.Wid(turn) - 1) / 2; gy = placing.OnWall ? Decorating.WallRowAt(layout, tx, ty) : ty - (placing.Hei(turn) - 1) / 2;
                why = Decorating.CanAdd(office, placing, gx, gy, turn);
            }
            if (gx == ghostX && gy == ghostY && why == ghostWhy) return;
            ghostX = gx; ghostY = gy; ghostWhy = why;
            Compose();
            Invalidate();
        }

        /// <summary>The mouse wheel zooms the city in and out, round the place under the mouse.</summary>
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (level == 3 && fadePhase == 0 && menu == null && e.Delta != 0) { WorldArt.ZoomRoom(room.Room, e.Delta > 0 ? 1 : -1, Logical(e.Location)); Compose(); Invalidate(); return; }
            if (level == 4 && fadePhase == 0 && menu == null && e.Delta != 0) { AnnexWheel(e.Delta, Logical(e.Location)); return; }
            if (level != 2 || fadePhase != 0 || menu != null || e.Delta == 0) return;
            WorldArt.ZoomAt(e.Delta > 0 ? 1 : -1, Logical(e.Location));
            mouseLogical = Logical(e.Location);
            Compose();
            string hot = WorldArt.HotAt(mouseLogical.Value);
            if (hot != worldHover) { worldHover = hot; Compose(); }
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (menu != null) return;
            if (cedit != null && level == 2 && fadePhase == 0 && CityEditDown(e)) return;
            if (level >= 2 && e.Button == MouseButtons.Left && fadePhase == 0 && hudHover == null)
            {
                panning = true; panMoved = false;
                panStart = panLast = Logical(e.Location);
                return;
            }
            if (!editing) return;
            Point l = Logical(e.Location);
            if (panel != null && panel.Contains(l))
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (panel.OnTitle(l)) panel.BeginMove(l);          // the title picks the panel up
                    else panel.Click(l);
                }
                Compose();
                Invalidate();
                return;
            }
            int tx = Tile(l.X, FloorArt.Ox), ty = Tile(l.Y, FloorArt.Oy);
            if (e.Button == MouseButtons.Right)
            {
                if (placing != null) { placing = null; Cursor = Cursors.Default; Compose(); Invalidate(); if (panel != null) panel.RefreshSelection(); return; }
                int rm = ItemAt(e.Location);
                if (rm >= 0) { selItem = rm; selDesk = -1; RemoveSelected(); }
                return;
            }
            if (e.Button != MouseButtons.Left) return;
            if (placing != null)
            {
                MoveEditing(e.Location);
                if (ghostWhy != Why.Ok) { Notice(ghostWhy); return; }
                DecorItem it = new DecorItem();
                it.Kind = placing.Kind; it.Variant = placing.Variant; it.X = ghostX; it.Y = ghostY; it.Rot = turn;
                office.Items.Add(it);
                selItem = office.Items.Count - 1; selDesk = -1;
                placing = null;
                Cursor = Cursors.Default;
                Rebuild();
                Saved();
                return;
            }
            int d = DeskAt(e.Location);
            if (d >= 0)
            {
                dragDesk = d; selDesk = d; selItem = -1;
                grabX = Math.Max(0, Math.Min(1, tx - layout.Slots[d].X)); grabY = Math.Max(0, Math.Min(1, ty - layout.Slots[d].Y));
                ghostX = layout.Slots[d].X; ghostY = layout.Slots[d].Y; ghostWhy = Why.Ok;
            }
            else
            {
                int i = ItemAt(e.Location);
                if (i >= 0)
                {
                    DecorItem it = office.Items[i];
                    dragItem = i; selItem = i; selDesk = -1; turn = it.Rot;
                    grabX = Math.Max(0, tx - it.X); grabY = Math.Max(0, ty - it.Y);
                    ghostX = it.X; ghostY = it.Y; ghostWhy = Why.Ok;
                    without = office.Clone();
                    without.Items.RemoveAt(i);
                    dragStatic = FloorArt.RenderStatic(FloorPlan.Build(without), without);
                }
                else
                {
                    selDesk = selItem = -1;
                    Room clicked = layout.RoomAt(tx, ty);
                    if (clicked != null && panel != null) panel.ChooseRoom(OfficeStyles.RoomIndex(clicked.Kind));      // the style tab then works on this room
                }
            }
            if (panel != null) panel.RefreshSelection();
            Compose();
            Invalidate();
        }

        void FinishDrag()
        {
            if (dragDesk < 0 && dragItem < 0) return;
            bool moved = false;
            if (ghostWhy == Why.Ok)
            {
                if (dragDesk >= 0) { office.Desks[dragDesk].X = ghostX; office.Desks[dragDesk].Y = ghostY; moved = true; }
                else { office.Items[dragItem].X = ghostX; office.Items[dragItem].Y = ghostY; office.Items[dragItem].Rot = turn; moved = true; }
            }
            else Notice(ghostWhy);
            CancelDrag();
            Rebuild();
            if (moved) Saved();
        }

        protected override bool IsInputKey(Keys keyData)
        {
            return keyData == Keys.Delete || keyData == Keys.Escape || (editing && keyData == Keys.Tab) || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (menu != null) { if (e.KeyCode == Keys.Escape) CloseMenu(); return; }
            if (card != null && e.KeyCode == Keys.Escape) { CloseCard(); return; }
            if (following != null && e.KeyCode == Keys.Escape) { StopFollow(); return; }
            if (cedit != null && level == 2) { CityEditKey(e); return; }
            if (level == 3) { if (e.KeyCode == Keys.Escape) LeaveRoom(); return; }
            if (level == 4) { if (e.KeyCode == Keys.Escape) LeaveNewPlaces(); return; }
            if (!editing)
            {
                if (e.KeyCode == Keys.R && level == 0) Turn(e.Shift ? -1 : 1);
                return;
            }
            if (e.KeyCode == Keys.R) TurnSelected();
            else if (e.KeyCode == Keys.Tab) { if (panel != null) { panel.ToggleFold(); Compose(); Invalidate(); } }
            else if (e.KeyCode == Keys.Delete) RemoveSelected();
            else if (e.KeyCode == Keys.Escape)
            {
                if (dragDesk >= 0 || dragItem >= 0) { CancelDrag(); Rebuild(); }
                else if (placing != null) { placing = null; Cursor = Cursors.Default; Compose(); Invalidate(); if (panel != null) panel.RefreshSelection(); }
            }
        }

        /// <summary>
        /// The R key: turns the thing that is being placed or dragged, or the selected one. A rug lies the other way, everything
        /// else faces the other way. It only turns where it still fits.
        /// </summary>
        void TurnSelected()
        {
            DecorKind turning = placing;
            int which = dragItem >= 0 ? dragItem : selItem;
            if (turning == null && which >= 0 && which < office.Items.Count) turning = Decorating.Find(office.Items[which].Kind, office.Items[which].Variant);
            if (turning != null && turning.Set) return;                    // a table with a chair on each side looks the same turned
            if (placing != null || dragItem >= 0)
            {
                turn ^= 1;
                ghostX = int.MinValue;                    // force a new check at the same mouse position
                MoveEditing(lastEdit);
                return;
            }
            if (selItem < 0 || selItem >= office.Items.Count) return;
            int rot = office.Items[selItem].Rot ^ 1;
            Why why = Decorating.CanPlaceItem(office, selItem, office.Items[selItem].X, office.Items[selItem].Y, rot);
            if (why != Why.Ok) { Notice(why); return; }
            office.Items[selItem].Rot = rot;
            Rebuild();
            Saved();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (staticLayer != null) staticLayer.Dispose();
                if (lights != null) lights.Dispose();
                if (upperStatic != null) upperStatic.Dispose();
                if (upperLights != null) upperLights.Dispose();
                if (composite != null) composite.Dispose();
                if (dragStatic != null) dragStatic.Dispose();
                anim.Dispose();
                tip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
