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
    // The floor control: the front door and the street, the bins, the elevator and the floors.
    partial class FloorView : Control
    {
        // ---------- the front door and the street ----------

        /// <summary>The front door of the office, seen from inside (the usual view only).</summary>
        static Rectangle MainDoorRect()
        {
            TileRect d = FloorPlan.MainDoor;
            return new Rectangle(FloorArt.X(d.X), FloorArt.Y(d.Y), d.W * 16, 40);          // the door and the mat in front of it
        }

        bool MainDoorAt(Point m)
        {
            if (editing || rot != 0 || fadePhase != 0 || menu != null || level != 0) return false;
            return MainDoorRect().Contains(Logical(m));
        }

        /// <summary>Goes out through the front door: the picture goes dark and comes back in the street.</summary>
        public void EnterWorld()
        {
            UserNav();
            if (editing || fadePhase != 0 || level != 0) return;
            fadeTarget = 2;
            fadePhase = 1;
            fadeT = 0;
            CloseCardQuietly();
        }

        /// <summary>Goes back into the office from the street.</summary>
        public void LeaveWorld()
        {
            UserNav();
            if (fadePhase != 0 || level != 2) return;
            fadeTarget = 0;
            fadePhase = 1;
            fadeT = 0;
            CloseCardQuietly();
        }

        // ---------- bins ----------

        readonly List<long> binClicks = new List<long>();

        /// <summary>A bin pressed six times within six seconds spills its rubbish on the floor.</summary>
        void CountBinClick(string key)
        {
            long now = frozen ? clockMs : watch.ElapsedMilliseconds;
            binClicks.RemoveAll(t => now - t > 6000);
            binClicks.Add(now);
            if (binClicks.Count < 6 || crowd == null) return;
            binClicks.Clear();
            string[] xy = key.Substring(4).Split(',');
            int bx, by;
            if (xy.Length == 2 && int.TryParse(xy[0], out bx) && int.TryParse(xy[1], out by)) crowd.SpillLitter(bx, by);
        }

        // ---------- the elevator ----------

        /// <summary>The place of the elevator door in the picture (the usual view only: it hangs on the back wall).</summary>
        static Rectangle ElevatorRect()
        {
            TileRect e = FloorPlan.ElevatorWall;
            return new Rectangle(FloorArt.X(e.X), FloorArt.Y(e.Y), e.W * 16, 16);
        }

        bool ElevatorAt(Point m)
        {
            if (editing || rot != 0 || fadePhase != 0 || menu != null || level >= 2) return false;
            return ElevatorRect().Contains(Logical(m));
        }

        /// <summary>Takes the elevator to the other floor: the picture goes dark, the floor changes, the picture comes back.</summary>
        public void UseElevator()
        {
            UserNav();
            if (editing || fadePhase != 0) return;
            fadeTarget = 1 - level;
            fadePhase = 1;
            fadeT = 0;
            CloseCardQuietly();
        }

        void CloseCardQuietly() { card = null; menu = null; menuHover = -1; }

        void StepFade(double seconds)
        {
            if (fadePhase == 0) return;
            fadeT += seconds / FadeSeconds;
            if (fadeT < 1.0) return;
            if (fadePhase == 1)
            {
                SwitchFloor(fadeTarget);
                fadePhase = 2;
                fadeT = 0;
            }
            else fadePhase = 0;
        }

        /// <summary>The fade as 0 (clear) to 1 (black).</summary>
        double FadeAmount { get { return fadePhase == 1 ? Math.Min(1.0, fadeT) : fadePhase == 2 ? Math.Max(0.0, 1.0 - fadeT) : 0.0; } }

        /// <summary>
        /// The street fills the whole window: the picture has as many pixels as the window has at the scale it would have anyway (the width gives more of the street
        /// when the window is wide, the height more when it is tall), instead of a fixed picture with walls left round it.
        /// </summary>
        void FitWorld()
        {
            if (level < 2 || Width < 64 || Height < 64) return;
            int s = Math.Max(1, Math.Min(Width / FloorArt.W, Height / FloorArt.H));
            int w = Math.Max(240, Width / s), h = Math.Max(150, Height / s);
            if (geo.W == w && geo.H == h && WorldArt.Area.Width == w) return;
            geo = ViewGeo.Custom(w, h);
            int top = FloorArt.Oy - 2;
            WorldArt.Area = new Rectangle(0, top, w, h - top);
            if (composite != null) { composite.Dispose(); composite = null; }
            card = null; menu = null;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (level >= 2) { FitWorld(); Invalidate(); }
        }

        void SwitchFloor(int to)
        {
            if (to == level && to != 3 && !(to == 4 && pendingSheet != null && pendingSheet != WorldArt.AnnexNow.Id)) return;      // from one room into another is a change too, and so is from one map into another
            if (to >= 1 && to <= 4)
            {
                if (level == 0) { rotBeforeStairs = rot; if (rot != 0) SetRotation(0); }
                int from = level;
                level = to;
                if (to == 2) { if (from < 3) { int zoomWas = WorldArt.ZoomStep; WorldArt.ResetPan(); if (following != null) WorldArt.ZoomStep = zoomWas; } FitWorld(); }       // coming out of a building or back from the new places, the city stays where it was
                if (to == 4)
                {
                    if (pendingSheet != null) { WorldArt.UseAnnexSheet(pendingSheet); pendingSheet = null; if (from != 3) WorldArt.ResetAnnexView(); }
                    else if (from != 3) WorldArt.ResetAnnexView();               // coming back out of a building, the map stays where it was
                    FitWorld();
                }
                if (to == 3)
                {
                    bool sameBuilding = from == 3 && room is MallFloor && roomKind == InteriorKind.Mall;          // up or down: the view stays where it was
                    room = RoomOf(roomKind, roomVariant); if (!sameBuilding) WorldArt.ResetRoomView(); FitWorld();
                }
                panning = false; panMoved = false;
            }
            else
            {
                if (cedit != null) EndCityEdit(true);
                level = 0;
                geo = ViewGeo.Of(rot);
                WorldArt.Area = Rectangle.Empty;
                if (rotBeforeStairs != 0) SetRotation(rotBeforeStairs);
            }
            hover = -1;
            hudHover = null;
            worldHover = null;
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
        }

        /// <summary>Puts the floor at once, without the fade (for tests and screenshots).</summary>
        public void SetFloor(int to)
        {
            fadePhase = 0;
            SwitchFloor(to);
        }

        /// <summary>Darkens the building while the elevator moves; the header stays.</summary>
        void DrawFade(Px p)
        {
            double a = FadeAmount;
            if (a <= 0.0) return;
            Rectangle r = level >= 2 ? WorldArt.Area : (rot == 0 ? FloorArt.Building() : geo.Rect(0, 0, FloorPlan.Cols * 16, FloorPlan.Rows * 16));
            p.RA(r.X, r.Y, r.Width, r.Height, 0x000000, (int)Math.Round(255 * Math.Min(1.0, a)));
        }

        /// <summary>
        /// The office turned: the fixed picture, then everything that stands on the floor (furniture, desks, workers) in the order of its
        /// depth, so that a worker walks behind a cupboard and in front of a table.
        /// </summary>
        void DrawTurned(Px p, Bitmap fixedPicture)
        {
            p.G.DrawImageUnscaled(fixedPicture, 0, 0);
            List<DepthItem> items = new List<DepthItem>();
            FloorArt.AddStanding(items, geo, layout, crowd != null ? crowd.Pool : null);
            for (int i = 0; i < layout.Slots.Count; i++)
            {
                Account a = AccountAt(i);
                DeskView dv = new DeskView();
                dv.Empty = a == null;
                dv.Hover = hover == i;
                if (a != null)
                {
                    dv.Name = a.Name;
                    dv.State = StateOf(a);
                    dv.InUse = crowd != null && crowd.SeatedAtDesk(a.Name);
                }
                FloorArt.AddDesk(items, geo, layout.Slots[i], dv);
            }
            if (crowd != null)
            {
                FloorNpc.Stroke stroke = StrokeOfTurned();
                foreach (Npc n in crowd.Npcs)
                {
                    if (n.Level != 0) continue;
                    if (crowd.IsHidden(n)) continue;
                    Npc worker = n;
                    FloorNpc.Stroke st = n == crowd.Shooter ? stroke : null;
                    double key;
                    if (!n.Walking && n.At != null && n.Pose == Pose.Work && n.At.Desk >= 0 && n.At.Desk < layout.Slots.Count) key = FloorArt.SeatKey(geo, layout.Slots[n.At.Desk]);
                    else { int fx, fy; geo.Point(n.X * 16.0, n.Y * 16.0, out fx, out fy); key = fy + 0.25; }
                    items.Add(new DepthItem(key, fyTie(n), delegate(Px q) { FloorNpc.DrawView(q, worker, clockMs, st, geo, layout); }));
                }
            }
            foreach (DepthItem it in items.OrderBy(q => q.Key).ThenBy(q => q.Tie)) it.Draw(p);
        }

        static int fyTie(Npc n) { return 100000 + (int)(n.X * 16.0); }

        /// <summary>The stroke of the player at the pool table, in the turned picture (the ball lies on the table, 15 pixels up).</summary>
        FloorNpc.Stroke StrokeOfTurned()
        {
            FloorNpc.Stroke plan = StrokeOf();
            if (plan == null) return null;
            FloorNpc.Stroke st = new FloorNpc.Stroke();
            int bx, by;
            geo.Point(plan.BallX - FloorArt.Ox, plan.BallY - FloorArt.Oy, out bx, out by);
            st.BallX = bx; st.BallY = by - 15;
            double dx, dy;
            ViewMap.Vector(rot, plan.DirX, plan.DirY, out dx, out dy);
            st.DirX = dx; st.DirY = dy;
            st.Pull = plan.Pull;
            return st;
        }

        /// <summary>Draws a piece of the light layer with the given strength (0 to 1).</summary>
        static void DrawFaded(Graphics g, Bitmap part, Rectangle at, double alpha)
        {
            if (alpha <= 0.01) return;
            if (alpha >= 0.99) { g.DrawImageUnscaled(part, at.Location); return; }
            ColorMatrix m = new ColorMatrix();
            m.Matrix00 = m.Matrix11 = m.Matrix22 = (float)alpha;      // the pixels are premultiplied: the colours fade with the alpha
            m.Matrix33 = (float)alpha;
            using (ImageAttributes ia = new ImageAttributes())
            {
                ia.SetColorMatrix(m);
                g.DrawImage(part, at, 0, 0, at.Width, at.Height, GraphicsUnit.Pixel, ia);
            }
        }

        /// <summary>The stroke of the player whose turn it is, while the cue is drawn back and for a moment after the hit; otherwise null.</summary>
        FloorNpc.Stroke StrokeOf()
        {
            PoolGame g = crowd.Pool;
            Npc sh = crowd.Shooter;
            if (sh == null || sh.Walking || sh.At == null || sh.At.Group != "pool") return null;
            if (g.State != PoolGame.Stage.Aiming && !(g.State == PoolGame.Stage.Rolling && g.SinceStrike < 0.45)) return null;
            FloorNpc.Stroke st = new FloorNpc.Stroke();
            st.BallX = FloorArt.Ox + crowd.TableX + g.AimX;
            st.BallY = FloorArt.Oy + crowd.TableY + g.AimY;
            st.DirX = g.DirX; st.DirY = g.DirY;
            st.Pull = g.CuePull;
            return st;
        }

        void DrawDeskAt(Px p, Slot s, int desk)
        {
            Account a = AccountAt(desk);
            bool over = !editing && hover == desk;
            if (a != null) FloorArt.DrawDesk(p, s, StateOf(a), a.Name, over, clockMs, !editing && crowd != null && crowd.SeatedAtDesk(a.Name));
            else FloorArt.DrawEmptyDesk(p, s, over);
        }

        void DrawEditing(Px p)
        {
            FloorArt.DrawEditOverlay(p, layout);
            if (panel != null && panel.StyleTab && !Dragging && placing == null)       // the room the style tab works on
            {
                RoomKind chosen = KindOfRoom(styleRoom);
                foreach (Room r in layout.Rooms)
                    if (r.Kind == chosen && !r.Hidden)
                        foreach (TileRect t in r.Parts) p.Frame(FloorArt.Ox + t.X * 16 + 1, FloorArt.Oy + t.Y * 16 + 1, t.W * 16 - 2, t.H * 16 - 2, 0xFFD27F);
            }
            if (selDesk >= 0 && selDesk != dragDesk)
            {
                Slot s = layout.Slots[selDesk];
                p.Frame(FloorArt.Ox + s.X * 16 - 2, FloorArt.Oy + s.Y * 16 - 8, 36, 40, 0xFFD27F);
            }
            if (selItem >= 0 && selItem != dragItem && selItem < office.Items.Count)
            {
                DecorItem it = office.Items[selItem];
                DecorKind k = Decorating.Find(it.Kind, it.Variant);
                if (k != null) p.Frame(FloorArt.Ox + it.X * 16 - 1, FloorArt.Oy + it.Y * 16 - 1, k.Wid(it.Rot) * 16 + 2, k.Hei(it.Rot) * 16 + 2, 0xFFD27F);
            }
            if (dragDesk >= 0)
            {
                Slot ghost = new Slot();
                ghost.X = ghostX; ghost.Y = ghostY;
                DrawDeskAt(p, ghost, dragDesk);
                Tint(p, ghostX, ghostY, 2, 2);
            }
            else if (dragItem >= 0 || placing != null)
            {
                DecorKind k = placing;
                if (dragItem >= 0) k = Decorating.Find(office.Items[dragItem].Kind, office.Items[dragItem].Variant);
                if (k != null)
                {
                    FloorArt.DrawKindAt(p, k, ghostX, ghostY, turn);
                    Tint(p, ghostX, ghostY, k.Wid(turn), k.Hei(turn));
                }
            }
        }

        /// <summary>Green over a spot that is allowed, red over one that is not.</summary>
        void Tint(Px p, int tx, int ty, int w, int h)
        {
            int x = FloorArt.Ox + tx * 16, y = FloorArt.Oy + ty * 16;
            p.RA(x, y, w * 16, h * 16, ghostWhy == Why.Ok ? 0x3DD68C : 0xF25F5C, ghostWhy == Why.Ok ? 70 : 100);
            p.Frame(x, y, w * 16, h * 16, ghostWhy == Why.Ok ? 0x3DD68C : 0xF25F5C);
        }

        int Scale() { Rectangle v = ViewRect; return Math.Max(1, Math.Min(Width / v.Width, Height / v.Height)); }

        Point Origin()
        {
            int s = Scale();
            Rectangle v = ViewRect;
            return new Point((Width - v.Width * s) / 2, (Height - v.Height * s) / 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (composite == null) Compose();
            int s = Scale();
            Point o = Origin();
            Rectangle view = ViewRect;
            Rectangle dest = new Rectangle(o.X, o.Y, view.Width * s, view.Height * s);
            g.SetClip(dest, CombineMode.Exclude);                  // the walls are only painted where the picture does not cover them
            PaintWalls(g, s, o);
            g.ResetClip();
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.CompositingQuality = CompositingQuality.HighSpeed;
            using (ImageAttributes ia = new ImageAttributes())
            {
                ia.SetWrapMode(WrapMode.TileFlipXY);
                g.DrawImage(composite, dest, view.X, view.Y, view.Width, view.Height, GraphicsUnit.Pixel, ia);
            }
        }

        /// <summary>The walls grow to the edge of the window: boards of wall in the same colours as the walls of the building.</summary>
        void PaintWalls(Graphics g, int s, Point o)
        {
            using (SolidBrush body = new SolidBrush(Color.FromArgb(0x4A, 0x3B, 0x33)))
            using (SolidBrush seam = new SolidBrush(Color.FromArgb(0x3A, 0x2E, 0x28)))
            using (SolidBrush lit = new SolidBrush(Color.FromArgb(0x5A, 0x48, 0x3D)))
            {
                g.FillRectangle(body, 0, 0, Width, Height);
                int bw = WallBoard * s;
                int x = o.X - ((o.X + bw - 1) / bw) * bw;
                for (; x < Width; x += bw)
                {
                    g.FillRectangle(seam, x, 0, s, Height);
                    g.FillRectangle(lit, x + s, 0, s, Height);
                }
            }
        }
    }
}
