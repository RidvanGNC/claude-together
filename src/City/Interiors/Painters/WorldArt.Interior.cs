// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The inside of a building: the same angle as the street, the floor and the two far walls kept as a picture, the near walls cut low, everything that stands or moves
    // sorted by its box like in the street.
    static partial class WorldArt
    {
        public const int WallH = 52;                                  // how high the far walls of a room stand (pixels)
        static readonly int[] RoomZooms = { 1, 2, 3, 4 };
        static int roomZoom = -1;                                     // -1: not chosen yet (the largest at which the room fits)
        static double roomPanX, roomPanY;                             // how far the room has been dragged from the middle (room pixels)
        static Bitmap roomBuf;

        public static void ResetRoomView() { roomZoom = -1; roomPanX = roomPanY = 0; }

        static int RoomZoomNow(Interior r)
        {
            if (roomZoom >= 0) return RoomZooms[roomZoom];
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            int w = (r.W + r.D) * Iso.HW + 16, h = (r.W + r.D) * Iso.HH + WallH + 20 + (int)Math.Ceiling(r.Behind) * Iso.HH, best = 0;
            for (int k = 0; k < RoomZooms.Length; k++) if (w * RoomZooms[k] <= clip.Width && h * RoomZooms[k] <= clip.Height) best = k;
            return RoomZooms[best];
        }

        /// <summary>Drags the room by an amount of picture pixels; it stays in view.</summary>
        public static void DragRoom(Interior r, int dx, int dy)
        {
            int z = RoomZoomNow(r);
            double mx = (r.W + r.D) * Iso.HW / 2.0, my = (r.W + r.D) * Iso.HH / 2.0 + 20;
            roomPanX = Math.Max(-mx, Math.Min(mx, roomPanX - dx / (double)z));
            roomPanY = Math.Max(-my, Math.Min(my, roomPanY - dy / (double)z));
        }

        /// <summary>One step of zoom in or out, keeping the place under the mouse where it is.</summary>
        public static void ZoomRoom(Interior r, int steps, Point at)
        {
            int now = roomZoom >= 0 ? roomZoom : Array.IndexOf(RoomZooms, RoomZoomNow(r));
            int next = Math.Max(0, Math.Min(RoomZooms.Length - 1, now + steps));
            roomZoom = next;
            if (next == now) return;
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double k = 1.0 / RoomZooms[now] - 1.0 / RoomZooms[next];
            roomPanX += (at.X - (clip.X + clip.Width / 2.0)) * k;
            roomPanY += (at.Y - (clip.Y + clip.Height / 2.0)) * k;
            DragRoom(r, 0, 0);
        }

        // ---------- the picture ----------

        static readonly Dictionary<string, Sprite> roomSprites = new Dictionary<string, Sprite>();
        static readonly Dictionary<string, Sprite> roomShells = new Dictionary<string, Sprite>();
        static string roomLight = "d";

        const int RoomsKept = 8;                                       // whose pictures are held at once (day and night of a room count as two)

        // the pictures of many rooms add up to hundreds of megabytes: when one more room would be too many, all are let go and made again when looked at
        // (a tenth of a second or two). Only at the start of a picture, when nothing holds a sprite.
        static void TrimRooms(Interior r)
        {
            if (roomShells.Count < RoomsKept || roomShells.ContainsKey(r.Kind.ToString() + r.Variant + roomLight)) return;
            foreach (Sprite s in roomSprites.Values) if (s != null) s.Free();             // a thing that has no picture of its own is kept as null
            foreach (Sprite s in roomShells.Values) s.Free();
            roomSprites.Clear(); roomShells.Clear();
        }

        static Sprite RoomSprite(string key, Func<Sprite> make)
        {
            string k = key + roomLight;
            Sprite s;
            if (!roomSprites.TryGetValue(k, out s)) { s = make(); roomSprites[k] = s; }
            return s;
        }

        // where a room lies in the picture: the zoom, the place of its far corner in the buffer, and the part of the picture it fills
        static void RoomPlace(Interior r, out Rectangle clip, out int z, out int bw, out int bh, out int ox, out int oy)
        {
            clip = Area.IsEmpty ? FloorArt.Building() : Area;
            z = RoomZoomNow(r); bw = (int)Math.Ceiling(clip.Width / (double)z); bh = (int)Math.Ceiling(clip.Height / (double)z);
            double cx = (r.W - r.D) * Iso.HW / 2.0, cy = ((r.W + r.D) * Iso.HH - WallH - (int)Math.Ceiling(r.Behind) * Iso.HH) / 2.0;      // a stairwell may rise behind the far wall
            ox = (int)Math.Round(bw / 2.0 - cx - roomPanX); oy = (int)Math.Round(bh / 2.0 - cy - roomPanY);
        }

        /// <summary>The door into another room under a point of the picture, or null.</summary>
        public static RoomPortal RoomPortalAt(Interior r, Point at)
        {
            Rectangle clip; int z, bw, bh, ox, oy;
            RoomPlace(r, out clip, out z, out bw, out bh, out ox, out oy);
            if (!clip.Contains(at)) return null;
            foreach (RoomPortal portal in r.Portals)
            {
                if (portal.Door) continue;                              // the way in itself: RoomDoorAt
                WallThing w = portal.Wall;
                Iso g = new Iso(null, ox, oy);
                RoomThing t = portal.Thing;
                // the outline of the door, or of the box of the thing (its six corners seen from here)
                Point[] quad = w != null ? WallQuad(g, w.North, w.A - 0.2, w.B + 0.2, 0, w.Z1 + 2)
                    : new[] { g.Pt(t.I0, t.J0, t.Z1), g.Pt(t.I1, t.J0, t.Z1), g.Pt(t.I1, t.J0, 0), g.Pt(t.I1, t.J1, 0), g.Pt(t.I0, t.J1, 0), g.Pt(t.I0, t.J1, t.Z1) };
                for (int k = 0; k < quad.Length; k++) quad[k] = new Point(clip.X + quad[k].X * z, clip.Y + quad[k].Y * z);
                using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    path.AddPolygon(quad);
                    if (path.IsVisible(at)) return portal;
                }
            }
            return null;
        }

        /// <summary>Whether a point of the picture is on the way out of a room: the glass door in a near wall and the mat before it. Upper floors have none.</summary>
        public static bool RoomDoorAt(Interior r, Point at)
        {
            if (r.DoorTo <= r.DoorFrom) return false;
            Rectangle clip; int z, bw, bh, ox, oy;
            RoomPlace(r, out clip, out z, out bw, out bh, out ox, out oy);
            if (!clip.Contains(at)) return false;
            Iso g = new Iso(null, ox, oy);
            double a = r.DoorFrom, b = r.DoorTo, out_ = (r.SideDoor ? r.W : r.D) + 0.1, in_ = (r.SideDoor ? r.W : r.D) - 0.8;
            Func<double, double, double, Point> on = delegate(double along, double across, double up) { return r.SideDoor ? g.Pt(across, along, up) : g.Pt(along, across, up); };
            double top = r.Kind == InteriorKind.Home ? 36 : 30;       // the front door of a flat stands higher than the glass doors
            Point[] outline = { on(a, in_, 0), on(b, in_, 0), on(b, out_, 0), on(b, out_, top), on(a, out_, top), on(a, out_, 0) };
            for (int k = 0; k < outline.Length; k++) outline[k] = new Point(clip.X + outline[k].X * z, clip.Y + outline[k].Y * z);
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath()) { path.AddPolygon(outline); if (path.IsVisible(at)) return true; }
            if (r.Kind != InteriorKind.Home || !r.SideDoor) return false;
            // the doorstep with the mat, outside the front door of a flat
            Point[] step = { on(a - 2 / 24.0, r.W, 0), on(b, r.W, 0), on(b, r.W + DoorStepDeep, 0), on(a - 2 / 24.0, r.W + DoorStepDeep, 0) };
            for (int k = 0; k < step.Length; k++) step[k] = new Point(clip.X + step[k].X * z, clip.Y + step[k].Y * z);
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath()) { path.AddPolygon(step); return path.IsVisible(at); }
        }

        /// <summary>The picture of a room in a moment: the hour sets the light and what one sees through the windows.</summary>
        public static void DrawRoom(Px p, AnimFrame f, InteriorLife life)
        {
            Interior r = life.Room;
            // indoors the lamps are lit: it never gets as dark as the street, and at night the light is warmer
            bool evening = f.Level < 0.55;
            double keepLevel = Pal.Level, keepWarm = Pal.Warmth;
            Pal.Level = evening ? 0.88 : 1.0; Pal.Warmth = evening ? 0.35 : f.Warmth * 0.4;
            roomLight = evening ? "n" : "d";
            Rectangle clip; int z, bw, bh, ox, oy;
            RoomPlace(r, out clip, out z, out bw, out bh, out ox, out oy);
            if (roomBuf == null || roomBuf.Width != bw || roomBuf.Height != bh) { if (roomBuf != null) roomBuf.Dispose(); roomBuf = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb); }
            using (Graphics bg = Graphics.FromImage(roomBuf))
            using (Px bp = new Px(bg))
            {
                bg.Clear(Color.FromArgb(255, 0x1C, 0x1E, 0x2A));
                Iso g = new Iso(bp, ox, oy);
                TrimRooms(r);
                Sprite shell = RoomShell(r);
                bg.DrawImageUnscaled(shell.Bmp, ox - shell.Ax, oy - shell.Ay);
                StyleOf(r).Live(bp, g, life, f);
                List<Item> items = new List<Item>();
                foreach (RoomThing t in r.Things) AddThing(items, g, life, t, f);
                if (!StyleOf(r).NearWalls(items, g, life, f.RoomDoor)) AddNearWalls(items, g, life, f.RoomDoor);
                foreach (RoomPerson person in life.People) AddPerson(items, g, life, person, f);
                sortIn.Clear();
                foreach (Item it in items) sortIn.Add(it);
                DepthSorter.Order(sortIn, sortOut);
                foreach (SortItem it in sortOut) ((Item)it).Draw(bp);
            }
            p.G.SetClip(clip);
            p.G.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            p.G.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            p.G.DrawImage(roomBuf, new Rectangle(clip.X, clip.Y, bw * z, bh * z), 0, 0, bw, bh, GraphicsUnit.Pixel);
            p.G.ResetClip();
            Pal.Level = keepLevel; Pal.Warmth = keepWarm;
        }

        /// <summary>The floor and the two far walls with what is painted on them for good, made once for each light.</summary>
        static Sprite RoomShell(Interior r)
        {
            string key = r.Kind.ToString() + r.Variant + roomLight;
            Sprite s;
            if (roomShells.TryGetValue(key, out s)) return s;
            Iso g; Graphics gr; Px px;
            int back = (int)Math.Ceiling(r.Behind);                    // room behind the far wall for a stairwell
            s = NewSprite(-r.D * Iso.HW - 8, -WallH - 12 - back * Iso.HH, (r.W + back) * Iso.HW + 8, (r.W + r.D) * Iso.HH + 8, out g, out gr, out px);
            g.Ox = s.Ax; g.Oy = s.Ay;
            StyleOf(r).Floor(g, r);
            if (!StyleOf(r).FarWall(g, r)) FarWalls(g, r);
            foreach (WallThing w in r.Walls) StyleOf(r).Wall(g, r, w);
            FinishSprite(s, gr, px);
            roomShells[key] = s;
            return s;
        }

        // ---------- what differs from room to room ----------

        /// <summary>How one kind of room looks: its walls, floor, things, what moves in it and the clothes of its people.</summary>
        abstract class RoomStyle
        {
            /// <summary>How many times larger than in the street people are drawn here.</summary>
            public virtual int FigureScale { get { return 1; } }
            /// <summary>Draws the two far walls its own way: true when it did.</summary>
            public virtual bool FarWall(Iso g, Interior r) { return false; }
            /// <summary>Draws the near walls and the way in its own way: true when it did.</summary>
            public virtual bool NearWalls(List<Item> items, Iso g, InteriorLife life, double opened) { return false; }
            /// <summary>What the kept picture of a thing depends on.</summary>
            public virtual string ThingKey(Interior r, RoomThing t) { return "t" + (int)r.Kind + "_" + r.Variant + "_" + t.Kind + "_" + t.Seed + "_" + (int)((t.I1 - t.I0) * 100) + "x" + (int)((t.J1 - t.J0) * 100) + "x" + (int)t.Z1; }
            public virtual Ramp Upper(Interior r) { return Ramp.Cream; }
            public virtual Ramp Panel(Interior r) { return Ramp.Stone; }
            public virtual Ramp Rail(Interior r) { return Ramp.Wood; }
            public abstract void Floor(Iso g, Interior r);
            public abstract void Wall(Iso g, Interior r, WallThing w);
            public abstract void Live(Px p, Iso g, InteriorLife life, AnimFrame f);
            /// <summary>A thing drawn anew in every picture (glass, something that moves): true when it was handled.</summary>
            public virtual bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return false; }
            public abstract Sprite Make(Interior r, RoomThing t);
            /// <summary>The sort of clothes somebody wears here (see <see cref="Casting"/>).</summary>
            public abstract int Look(RoomPerson p);
            /// <summary>Who somebody looks like here: a worker of the office as itself, a child, or somebody in the clothes of their work.</summary>
            public virtual CharacterLook Cast(RoomPerson q) { return q.Guest != null ? Casting.Worker(q.Guest, q.Style) : q.Kid ? Casting.Child(q.Style) : Casting.Of(q.Style, Look(q)); }
            /// <summary>The pose somebody is in at a moment, and its frame.</summary>
            public virtual PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                PoseKind pose = q.Sitting ? PoseKind.Sit : !q.Walking ? PoseKind.Stand : q.Carry == 3 ? PoseKind.Carry : PoseKind.Walk;
                frame = Posing.FrameAt(pose, q.Walked, (ms + q.Id * 370) / 1000.0);
                return pose;
            }
            /// <summary>How far above the floor somebody on a seat is drawn (pixels): the seats are higher than a body sits by itself.</summary>
            public virtual int SeatLift(RoomPerson q, PoseKind pose, CharacterLook look) { return !q.Sitting || !Posing.Seated(pose) ? 0 : look.Body == BodyKind.Child ? 2 : 3; }
            /// <summary>What somebody has in the hand, drawn over them (a box that is walked with is part of the figure).</summary>
            public virtual void Held(Px p, RoomPerson who, int fx, int fy, Facing face) { if (who.Carry != 0 && !(who.Carry == 3 && who.Walking)) Carried(p, who.Carry, fx, fy, face, who.Style); }
        }

        static readonly RoomStyle bankStyle = new BankStyle(), marketStyle = new MarketStyle(), libraryStyle = new LibraryStyle(), mosqueStyle = new MosqueStyle(), policeStyle = new PoliceStyle(), gymStyle = new GymStyle(), lobbyStyle = new LobbyStyle(), gatesStyle = new GatesStyle(), mallStyle = new MallStyle(), changingStyle = new ChangingStyle(), homeStyle = new HomeStyle(), garageStyle = new GarageStyle(), churchStyle = new ChurchStyle(), museumStyle = new MuseumStyle(), hospitalStyle = new HospitalStyle(), schoolStyle = new SchoolStyle(), barberStyle = new BarberStyle(), galleryStyle = new GalleryStyle(), restaurantStyle = new RestaurantStyle(), driveStyle = new DriveStyle(), fuelStyle = new FuelStyle(), stationStyle = new StationStyle(), coachStyle = new CoachStyle(), pierStyle = new PierStyle(), zooHouseStyle = new ZooHouseStyle();

        static RoomStyle StyleOf(Interior r)
        {
            if (r.Kind == InteriorKind.Market) return marketStyle;
            if (r.Kind == InteriorKind.Library) return libraryStyle;
            if (r.Kind == InteriorKind.Police) return policeStyle;
            if (r.Kind == InteriorKind.Gym) return gymStyle;
            if (r.Kind == InteriorKind.Lobby) return lobbyStyle;
            if (r.Kind == InteriorKind.Gates) return gatesStyle;
            if (r.Kind == InteriorKind.Mall) return mallStyle;
            if (r.Kind == InteriorKind.Changing) return changingStyle;
            if (r.Kind == InteriorKind.Home || r.Kind == InteriorKind.Entrance) return homeStyle;
            if (r.Kind == InteriorKind.Garage) return garageStyle;
            if (r.Kind == InteriorKind.Church) return churchStyle;
            if (r.Kind == InteriorKind.Museum) return museumStyle;
            if (r.Kind == InteriorKind.Hospital) return hospitalStyle;
            if (r.Kind == InteriorKind.School) return schoolStyle;
            if (r.Kind == InteriorKind.Barber) return barberStyle;
            if (r.Kind == InteriorKind.Gallery) return galleryStyle;
            if (r.Kind == InteriorKind.Restaurant) return restaurantStyle;
            if (r.Kind == InteriorKind.DriveThru) return driveStyle;
            if (r.Kind == InteriorKind.FuelShop) return fuelStyle;
            if (r.Kind == InteriorKind.Station) return stationStyle;
            if (r.Kind == InteriorKind.CoachHall) return coachStyle;
            if (r.Kind == InteriorKind.Pier) return pierStyle;
            if (r.Kind == InteriorKind.ZooHouse) return zooHouseStyle;
            return r.Kind == InteriorKind.Mosque ? mosqueStyle : bankStyle;
        }

        /// <summary>The far walls: plaster above a panelled foot, a rail between them, a cap on top and a shadow at the floor; the left one in the shade.</summary>
        static void FarWalls(Iso g, Interior r)
        {
            for (int side = 0; side < 2; side++)
            {
                bool north = side == 0;
                int len = north ? r.W : r.D;
                Func<double, double, Point> at = delegate(double s, double z) { return north ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
                Action<double, double, double, double, int> band = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, at(a, z1), at(b, z1), at(b, z0), at(a, z0)); };
                Ramp upper = StyleOf(r).Upper(r), panel = StyleOf(r).Panel(r), rail = StyleOf(r).Rail(r);
                band(0, len, 0, WallH, C(upper, north ? 3 : 2));
                band(0, len, 0, 13, C(panel, north ? 2 : 1));
                for (double s = 0.2; s < len - 0.4; s += 1.0) { band(s, s + 0.7, 3, 10, C(panel, north ? 3 : 2)); band(s, s + 0.7, 3, 4, C(panel, north ? 1 : 0)); }
                band(0, len, 13, 15, C(rail, north ? 2 : 1));
                band(0, len, WallH - 4, WallH, C(Ramp.Stone, north ? 3 : 2));
                band(0, len, WallH - 5, WallH - 4, C(Ramp.Stone, 0));
                band(0, len, 0, 2, C(rail, 0));
            }
            // the tops of the walls, so they look thick, and the corner between them
            g.Poly(C(Ramp.Stone, 3), g.Pt(-0.2, -0.2, WallH), g.Pt(r.W, -0.2, WallH), g.Pt(r.W, 0, WallH), g.Pt(0, 0, WallH));
            g.Poly(C(Ramp.Stone, 2), g.Pt(-0.2, -0.2, WallH), g.Pt(0, 0, WallH), g.Pt(0, r.D, WallH), g.Pt(-0.2, r.D, WallH));
            g.Line(g.X(0, 0), g.Y(0, 0, 0), g.X(0, 0), g.Y(0, 0, WallH), C(Ramp.Stone, 0), 1);
        }

        /// <summary>A quadrangle of a colour with some of what is behind it showing through (glass).</summary>
        static void Glaze(Graphics gr, int rgb, int alpha, params Point[] pts)
        {
            using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, (rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255))) gr.FillPolygon(b, pts);
        }

        static void AddThing(List<Item> items, Iso g, InteriorLife life, RoomThing t, AnimFrame f)
        {
            Interior r = life.Room;
            RoomStyle style = StyleOf(r);
            Box3 box = new Box3(t.I0, t.I1, t.J0, t.J1, t.Z0, t.Z1);
            if (style.Moving(items, g, life, t, box, f)) return;
            RoomThing tt = t;
            Sprite s = RoomSprite(style.ThingKey(r, t), delegate { return style.Make(r, tt); });
            if (s == null) return;
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
        }

        /// <summary>The walls towards the viewer, cut low, with the way in left open and its glass doors sliding apart for somebody near.</summary>
        static void AddNearWalls(List<Item> items, Iso g, InteriorLife life, double opened)
        {
            Interior r = life.Room;
            const double t = 0.14, high = 9;
            bool side = r.SideDoor;                                                  // the gap is in the right wall, along j; else in the left one, along i
            double edge = side ? r.W : r.D;
            Func<double, double, double, Point> at = delegate(double along, double across, double z) { return side ? g.Pt(across, along, z) : g.Pt(along, across, z); };
            Func<double, double, double, double, double, Box3> boxOf = delegate(double a, double b, double c0, double c1, double z)
                { return side ? new Box3(c0, c1, a, b, 0, z) : new Box3(a, b, c0, c1, 0, z); };
            Action<double, double, double, double> stub = delegate(double i0, double i1, double j0, double j1)
            {
                items.Add(MkBox(g, ItemKind.Prop, new Box3(i0, i1, j0, j1, 0, high), delegate(Px p)
                {
                    g.Box(i0, j0, 0, i1 - i0, j1 - j0, (int)high - 2, Ramp.Stone);
                    g.Box(i0, j0, high - 2, i1 - i0, j1 - j0, 2, Ramp.Cream);
                }));
            };
            // short pieces, so each is sorted well against what stands beside it
            double gapFrom = side ? r.W : r.DoorFrom, gapTo = side ? r.W : r.DoorTo;
            for (double a = 0; a < gapFrom - 0.01; a += 2) stub(a, Math.Min(gapFrom, a + 2), r.D, r.D + t);
            for (double a = gapTo; a < r.W - 0.01; a += 2) stub(a, Math.Min(r.W, a + 2), r.D, r.D + t);
            double sideFrom = side ? r.DoorFrom : r.D, sideTo = side ? r.DoorTo : r.D;
            for (double a = 0; a < sideFrom - 0.01; a += 2) stub(r.W, r.W + t, a, Math.Min(sideFrom, a + 2));
            for (double a = sideTo; a < r.D - 0.01; a += 2) stub(r.W, r.W + t, a, Math.Min(r.D, a + 2));
            if (r.DoorTo <= r.DoorFrom) return;                                     // an upper floor: no way in from outside
            bool near = life.People.Exists(delegate(RoomPerson q) { return (side ? q.I : q.J) > edge - 1.3 && Math.Abs((side ? q.J : q.I) - r.DoorI) < 1.8; });
            double slide = Math.Max(near ? 0.85 : 0.0, opened * 0.85), half = (r.DoorTo - r.DoorFrom) / 2;
            foreach (double post in new[] { r.DoorFrom, r.DoorTo })
            {
                double s = post;
                Box3 box = boxOf(s - 0.07, s + 0.07, edge, edge + t, 30);
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p) { g.Box(box.I0, box.J0, 0, box.I1 - box.I0, box.J1 - box.J0, 30, Ramp.Steel); }));
            }
            for (int leaf = 0; leaf < 2; leaf++)
            {
                double a = leaf == 0 ? r.DoorFrom - slide * half : r.DoorI + slide * half, b = a + half;
                items.Add(MkBox(g, ItemKind.Prop, boxOf(Math.Max(r.DoorFrom, a), Math.Min(r.DoorTo, b), edge + 0.05, edge + 0.09, 26), delegate(Px p)
                {
                    double c = edge + 0.07;
                    Glaze(p.G, C(Ramp.Glass, 3), 70, at(a, c, 25), at(b, c, 25), at(b, c, 1), at(a, c, 1));
                    Action<double, double, double, double, int> line = delegate(double s0, double z0, double s1, double z1, int rgb) { Point p0 = at(s0, c, z0), p1 = at(s1, c, z1); g.Line(p0.X, p0.Y, p1.X, p1.Y, rgb, 1); };
                    foreach (double s in new[] { a, b }) line(s, 1, s, 25, C(Ramp.Steel, 2));
                    line(a, 25, b, 25, C(Ramp.Steel, 3));
                    line(a, 12, b, 12, C(Ramp.Steel, 1));
                }));
            }
        }

        /// <summary>What somebody holds: a red basket, a paper bag with greens in it, a box of goods before the chest.</summary>
        static void Carried(Px p, int what, int fx, int fy, Facing face, int style)
        {
            int dx = face == Facing.Left ? -6 : 4;
            if (what == 9)                                               // a tray of food held in front
            {
                p.R(fx - 5, fy - 7, 10, 2, C(Ramp.Slate, 2)); p.R(fx - 3, fy - 9, 3, 2, C(Ramp.Orange, 2)); p.R(fx + 1, fy - 9, 2, 2, C(Ramp.White, 3)); p.P(fx + 2, fy - 10, C(Ramp.Red, 2));
            }
            else if (what == 10)                                         // a bucket of popcorn
            {
                p.R(fx + dx, fy - 7, 4, 4, C(Ramp.White, 3)); p.R(fx + dx + 1, fy - 7, 1, 4, C(Ramp.Red, 2)); p.R(fx + dx + 3, fy - 7, 1, 4, C(Ramp.Red, 2)); p.R(fx + dx, fy - 9, 4, 2, C(Ramp.Yellow, 3)); p.P(fx + dx + 1, fy - 10, C(Ramp.Cream, 3));
            }
            else if (what == 12)                                              // a small gift bag from the museum shop
            {
                p.R(fx + dx + 1, fy - 9, 3, 1, C(Ramp.Dark, 1)); p.P(fx + dx + 1, fy - 8, C(Ramp.Dark, 1)); p.P(fx + dx + 3, fy - 8, C(Ramp.Dark, 1));
                p.R(fx + dx, fy - 7, 5, 6, C(Ramp.Orange, 2)); p.R(fx + dx, fy - 7, 5, 1, C(Ramp.Orange, 3)); p.R(fx + dx + 2, fy - 5, 1, 3, C(Ramp.Cream, 3));
            }
            else if (what == 8)                                               // a case on wheels, drawn along beside its owner
            {
                Ramp shell = Luggage[LobbyLife.BagColour(style)];
                p.R(fx + dx + 1, fy - 9, 1, 3, C(Ramp.Steel, 0)); p.R(fx + dx + 3, fy - 9, 1, 3, C(Ramp.Steel, 0)); p.R(fx + dx + 1, fy - 9, 3, 1, C(Ramp.Steel, 1));
                p.R(fx + dx, fy - 6, 5, 6, C(shell, 2)); p.R(fx + dx, fy - 6, 5, 1, C(shell, 3)); p.R(fx + dx + 2, fy - 5, 1, 5, C(shell, 1));
                p.P(fx + dx, fy, 0x14161C); p.P(fx + dx + 4, fy, 0x14161C);
            }
            else if (what == 11)                                              // the bag one keeps when the case is checked in: on a strap at the side
            {
                Ramp shell = Luggage[LobbyLife.BagColour(style)];
                p.R(fx + dx + 1, fy - 9, 3, 1, C(Ramp.Dark, 1)); p.P(fx + dx + 1, fy - 8, C(Ramp.Dark, 1)); p.P(fx + dx + 3, fy - 8, C(Ramp.Dark, 1));
                p.R(fx + dx, fy - 7, 5, 4, C(shell, 2)); p.R(fx + dx, fy - 7, 5, 1, C(shell, 3)); p.R(fx + dx, fy - 4, 5, 1, C(shell, 1)); p.P(fx + dx + 2, fy - 5, C(Ramp.Yellow, 3));
            }
            else if (what == 1)
            {
                p.R(fx + dx - 1, fy - 5, 7, 4, C(Ramp.Red, 2)); p.R(fx + dx - 1, fy - 5, 7, 1, C(Ramp.Red, 3)); p.R(fx + dx + 1, fy - 7, 1, 2, C(Ramp.Dark, 2)); p.R(fx + dx + 3, fy - 7, 1, 2, C(Ramp.Dark, 2)); p.R(fx + dx + 1, fy - 8, 3, 1, C(Ramp.Dark, 2));
                p.R(fx + dx, fy - 6, 2, 1, C(Ramp.Yellow, 3)); p.R(fx + dx + 3, fy - 6, 2, 1, C(Ramp.Leaf, 3));
            }
            else if (what == 2)
            {
                p.R(fx + dx, fy - 7, 5, 6, C(Ramp.Sand, 2)); p.R(fx + dx, fy - 7, 5, 1, C(Ramp.Sand, 3)); p.R(fx + dx + 1, fy - 9, 2, 2, C(Ramp.Leaf, 2)); p.R(fx + dx + 3, fy - 8, 1, 1, C(Ramp.Red, 3));
            }
            else if (what == 4)                                          // a book under the arm
            {
                Ramp cover = new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange }[(style >> 5) & 3];
                p.R(fx + dx, fy - 7, 5, 4, C(cover, 2)); p.R(fx + dx, fy - 7, 5, 1, C(cover, 3)); p.R(fx + dx + 1, fy - 4, 4, 1, C(Ramp.White, 3));
            }
            else if (what == 5)                                          // a folded newspaper
            {
                p.R(fx + dx, fy - 8, 5, 6, C(Ramp.White, 3)); p.R(fx + dx + 1, fy - 7, 3, 1, C(Ramp.Dark, 2)); p.R(fx + dx + 1, fy - 5, 3, 1, C(Ramp.Stone, 1)); p.R(fx + dx + 1, fy - 3, 3, 1, C(Ramp.Stone, 1));
            }
            else
            {
                int bx = face == Facing.Left ? fx - 8 : (face == Facing.Right ? fx + 1 : fx - 4);
                p.R(bx, fy - 8, 8, 5, C(Ramp.Sand, 1)); p.R(bx, fy - 8, 8, 1, C(Ramp.Sand, 3)); p.R(bx + 3, fy - 8, 2, 5, C(Ramp.Sand, 2));
            }
        }

        // which of the eight ways somebody in a room faces: the way they walk, or the side of the room they are turned to
        static int HeadingIn(RoomPerson q)
        {
            if (q.Walking && q.Way.Count > 0)
            {
                double di = q.Way[0][0] - q.I, dj = q.Way[0][1] - q.J;
                if (di * di + dj * dj > 0.0004) return Posing.Heading(di, dj);
            }
            return q.Face == Heading.East ? 0 : q.Face == Heading.South ? 2 : q.Face == Heading.West ? 4 : 6;
        }

        static void AddPerson(List<Item> items, Iso g, InteriorLife life, RoomPerson q, AnimFrame f)
        {
            bool sit = q.Sitting;
            RoomStyle style = StyleOf(life.Room);
            CharacterLook look = style.Cast(q);
            int frame;
            PoseKind pose = style.Doing(q, f.Ms, out frame);
            int lift = style.SeatLift(q, pose, look), heading = HeadingIn(q);
            int x = g.X(q.I, q.J), y = g.Y(q.I, q.J, q.Lift);
            int k = style.FigureScale;
            Box3 box = sit ? new Box3(q.I - 0.13, q.I + 0.13, q.J - 0.12, q.J + 0.1, q.Lift + (q.Kid ? 5.1 : 6.1), q.Lift + (q.Kid ? 15 : 20)) : new Box3(q.I - 0.12, q.I + 0.12, q.J - 0.1, q.J + 0.1, q.Lift + 0.5, q.Lift + (q.Kid ? 11 : 16));
            bool lying = k > 1 && q.Arrived && q.Spot != null && q.Spot.Lie;
            if (k > 1 && lying)
            {
                // on a mattress: a flat box from the head (behind the way they face) to the feet, just above the surface, under the blanket
                bool alongI = q.Face == Heading.East || q.Face == Heading.West;
                int s = q.Face == Heading.East || q.Face == Heading.South ? 1 : -1;
                double a0 = Math.Min(-0.8 * s, 0.4 * s), a1 = Math.Max(-0.8 * s, 0.4 * s), z = q.Spot.SeatZ;          // 0.8: as far as the drawn head reaches; a shorter box was drawn over its own blanket
                box = alongI ? new Box3(q.I + a0, q.I + a1, q.J - 0.12, q.J + 0.12, z + 0.1, z + 0.6) : new Box3(q.I - 0.12, q.I + 0.12, q.J + a0, q.J + a1, z + 0.1, z + 0.6);
            }
            else if (k > 1 && sit) box = new Box3(q.I - 0.12, q.I + 0.12, q.J - 0.12, q.J + 0.12, q.Lift + q.Spot.SeatZ + 0.2, q.Lift + q.Spot.SeatZ + (q.Kid ? 18 : 24));
            else if (k > 1) box = new Box3(q.I - 0.16, q.I + 0.16, q.J - 0.14, q.J + 0.14, q.Lift + 0.5, q.Lift + (q.Kid ? 21 : 30));
            Facing face = q.Walking ? (q.Face == Heading.North || q.Face == Heading.West ? Facing.Up : (q.Face == Heading.East ? Facing.Right : Facing.Left))
                : (q.Face == Heading.South ? Facing.Down : (q.Face == Heading.East ? Facing.Right : Facing.Up));
            RoomPerson who = q;
            Action<Px, int, int> paint = delegate(Px px, int fx, int fy)
            {
                DrawFigure(px, look, pose, frame, heading, fx, fy - lift, !sit && !lying, k, lying);          // who lies in a bed at home has the eyes shut
                if (who.Role == 0 && who.Ticket > 0 && !who.Leaving) { px.R(fx + 4, fy - 10, 3, 4, 0xFFFFFF); px.P(fx + 5, fy - 9, 0x303038); }        // the ticket in the hand
                style.Held(px, who, fx, fy, face);
            };
            items.Add(Mk(ItemKind.Walker, box, x - 10 * k - (k - 1) * 10, y - 26 * k, x + 10 * k + (k - 1) * 10, y + 3 * k + (k - 1) * 8, delegate(Px p)
            {
                if (who.Alpha >= 0.99) { paint(p, x, y); return; }
                using (Bitmap tb = new Bitmap(40 * k, 48 * k, PixelFormat.Format32bppPArgb))
                {
                    using (Graphics tg = Graphics.FromImage(tb)) using (Px tp = new Px(tg)) paint(tp, 20 * k, 44 * k);
                    System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes();
                    System.Drawing.Imaging.ColorMatrix cm = new System.Drawing.Imaging.ColorMatrix(); cm.Matrix33 = (float)Math.Max(0, who.Alpha);
                    ia.SetColorMatrix(cm);
                    p.G.DrawImage(tb, new Rectangle(x - 20 * k, y - 44 * k, 40 * k, 48 * k), 0, 0, 40 * k, 48 * k, GraphicsUnit.Pixel, ia);
                    ia.Dispose();
                }
            }));
            int head = y - lift - (q.Kid ? 12 : 17) * k - (sit ? 2 : 0);
            items.Add(Mk(ItemKind.Glow, box, x - 14, head - 22, x + 14, head, delegate(Px p) { if (who.Showing != Emote.None && !who.Leaving && who.Alpha >= 0.99) EmoteArt.Draw(p, who.Showing, x, head, who.ShowAge, who.ShowLeft); }));
            if (who.Guest != null && !who.Leaving && f.Following != null && f.Following.Equals(who.Guest, StringComparison.OrdinalIgnoreCase))
            {
                long ms = f.Ms;
                items.Add(Mk(ItemKind.Glow, box, x - 8, head - 44, x + 8, head - 28, delegate(Px p) { FollowMark(p, x, head - 27, ms); }));
            }
            if (who.Guest != null && !who.Leaving)                  // whose worker this is: its name, in the mosque only a small pointer (the name shows under the mouse)
            {
                bool quiet = life.Room.Kind == InteriorKind.Mosque || life.Room.Kind == InteriorKind.Church;
                items.Add(Mk(ItemKind.Glow, box, x - 26, y - 31, x + 26, y - 12, delegate(Px p) { if (quiet) Pointer(p, x, y - 19); else NameTag(p, x, y - (sit ? 18 : 16) * k, who.Guest); }));
            }
        }
    }
}
