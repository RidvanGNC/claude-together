// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in a flat and in the entrance of a block, and what hangs on their far walls (the numbers the painter knows).</summary>
    static class HomeThing
    {
        public const int Sofa = 1, Tv = 2, CoffeeTable = 3, Dining = 4, Chair = 5, ChairBack = 6, Bed = 7, Wardrobe = 8, Nightstand = 9, Counter = 10, Stove = 11, Fridge = 12,
                         Sink = 13, Bath = 14, Toilet = 15, Basin = 16, Plant = 17, Shelf = 18, Desk = 19, Partition = 20, Armchair = 21, ArmBack = 22, Mailboxes = 23, Stairs = 24,
                         Lift = 25, Reception = 26, Lamp = 27, Crib = 28, Washer = 29, Bench = 30, SignBoard = 31;
        public const int Window = 101, Picture = 103, Clock = 104, Door = 105, Notice = 106;
    }

    /// <summary>A room of a flat as the painter needs it: where it is on the floor of the flat and what it is.</summary>
    sealed class HomeRoom
    {
        public PlanRoomKind Kind;
        public string Name = "";
        public double I0, J0, I1, J1;
        public int Seed;
    }

    /// <summary>What the painter keeps for a flat or an entrance.</summary>
    sealed class HomeLayout
    {
        public int Design, Unit, Seed;
        public bool Entrance;
        public readonly List<HomeRoom> Rooms = new List<HomeRoom>();
        public bool FlippedI;
    }

    /// <summary>
    /// A flat, built from the plan of its block: the rooms of the unit, low walls between them with a gap at every door of the plan, one window in the far wall for each window
    /// of the plan that looks that way, furniture by what the room is for. The front door of the flat (the door from its hall to the stair) is the way in. A flat that lies
    /// on the other side of the stair is turned over (i becomes W - i), so every flat is entered from the right. The entrance of the block is its own room.
    /// </summary>
    static class HomeInterior
    {
        public const double Wall = 12, Gap = 0.5;

        static bool Between(double a, double lo, double hi) { return a > lo - 1e-6 && a < hi + 1e-6; }

        /// <summary>The flat of a number: <c>design * 100 + unit</c>.</summary>
        public static Interior Flat(int key)
        {
            ApartmentDesign d = Apartments.Get(Apartments.DesignOf(key));
            int unit = Apartments.UnitOf(key) % d.Units;
            BuildingPlan plan = d.Plan;
            List<int> mine = new List<int>();
            for (int k = 0; k < plan.Rooms.Count; k++) if (plan.Rooms[k].Unit == unit) mine.Add(k);
            double i0 = 1e9, j0 = 1e9, i1 = -1e9, j1 = -1e9;
            foreach (int k in mine) { PlanRoom r = plan.Rooms[k]; i0 = Math.Min(i0, r.I0); j0 = Math.Min(j0, r.J0); i1 = Math.Max(i1, r.I1); j1 = Math.Max(j1, r.J1); }
            int floor = plan.Rooms[mine[0]].Floor;
            // the stair lies on one side of the flat: the flat is turned so that the stair is on its right
            bool flip = false;
            foreach (int k in plan.RoomsOn(floor))
                if (plan.Rooms[k].Kind == PlanRoomKind.Stair && plan.Rooms[k].I1 <= i0 + 1e-6) flip = true;
            Interior r0 = new Interior();
            r0.Kind = InteriorKind.Home; r0.Variant = key;
            r0.W = (int)Math.Ceiling(i1 - i0 - 1e-6); r0.D = (int)Math.Ceiling(j1 - j0 - 1e-6);
            Func<double, double> X = delegate(double i) { return flip ? (i1 - i) : (i - i0); };
            Func<double, double> Y = delegate(double j) { return j - j0; };
            HomeLayout lay = new HomeLayout(); lay.Design = d.Id; lay.Unit = unit; lay.Seed = key; lay.FlippedI = flip;
            r0.Data = lay;
            Dictionary<int, HomeRoom> byIndex = new Dictionary<int, HomeRoom>();
            foreach (int k in mine)
            {
                PlanRoom p = plan.Rooms[k];
                HomeRoom h = new HomeRoom(); h.Kind = p.Kind; h.Name = p.Name; h.Seed = key * 13 + k;
                double a = X(p.I0), b = X(p.I1);
                h.I0 = Math.Min(a, b); h.I1 = Math.Max(a, b); h.J0 = Y(p.J0); h.J1 = Y(p.J1);
                lay.Rooms.Add(h); byIndex[k] = h;
            }
            // the front door: from the hall to the stair, in the right wall
            foreach (PlanDoor dr in plan.Doors)
            {
                if (dr.Floor != floor || !byIndex.ContainsKey(dr.A)) continue;
                if (!(dr.B == -1 && d.IsVilla) && (dr.B < 0 || plan.Rooms[dr.B].Kind != PlanRoomKind.Stair)) continue;
                double at = Y(dr.At);
                r0.SideDoor = true; r0.DoorFrom = at - 0.55; r0.DoorTo = at + 0.55;
                break;
            }
            // the low walls between the rooms of the flat, with a gap at each door
            for (int a = 0; a < mine.Count; a++)
                for (int b = a + 1; b < mine.Count; b++)
                {
                    double from, to; bool alongJ;
                    if (!BuildingPlan.Shared(plan.Rooms[mine[a]], plan.Rooms[mine[b]], out from, out to, out alongJ)) continue;
                    List<double[]> gaps = new List<double[]>();
                    foreach (PlanDoor dr in plan.Doors)
                        if ((dr.A == mine[a] && dr.B == mine[b]) || (dr.A == mine[b] && dr.B == mine[a])) gaps.Add(new[] { dr.At - Gap, dr.At + Gap });
                    gaps.Sort(delegate(double[] x, double[] y) { return x[0].CompareTo(y[0]); });
                    PlanRoom ra = plan.Rooms[mine[a]], rb = plan.Rooms[mine[b]];
                    double line = alongJ ? (Math.Abs(ra.I1 - rb.I0) < 1e-6 ? ra.I1 : ra.I0) : (Math.Abs(ra.J1 - rb.J0) < 1e-6 ? ra.J1 : ra.J0);
                    double at0 = from;
                    List<double[]> pieces = new List<double[]>();
                    foreach (double[] gap in gaps) { if (gap[0] > at0 + 0.05) pieces.Add(new[] { at0, Math.Min(gap[0], to) }); at0 = Math.Max(at0, gap[1]); }
                    if (to > at0 + 0.05) pieces.Add(new[] { at0, to });
                    foreach (double[] pc in pieces)
                    {
                        double s0 = pc[0], s1 = pc[1];
                        RoomThing t;
                        if (alongJ) { double x = X(line); t = r0.Add(HomeThing.Partition, x - 0.06, Y(s0), x + 0.06, Y(s1), Wall); }
                        else { double xa = X(s0), xb = X(s1); t = r0.Add(HomeThing.Partition, Math.Min(xa, xb), Y(line) - 0.06, Math.Max(xa, xb), Y(line) + 0.06, Wall); }
                        t.Seed = Apartments.DesignOf(key);
                    }
                }
            // windows in the two far walls (the other two walls are cut away); the near ones are still in the plan
            foreach (PlanWindow w in plan.Windows)
            {
                if (!byIndex.ContainsKey(w.Room)) continue;
                PlanFace face = w.Face;
                if (flip) { if (face == PlanFace.MinusI) face = PlanFace.PlusI; else if (face == PlanFace.PlusI) face = PlanFace.MinusI; }
                if (face == PlanFace.MinusJ) { double c = X(w.Pos); WallThing t = new WallThing(); t.Kind = HomeThing.Window; t.North = true; t.A = c - w.Width / 2; t.B = c + w.Width / 2; t.Z0 = 7; t.Z1 = 31; t.Seed = w.Balcony ? 1 : 0; r0.Walls.Add(t); }
                else if (face == PlanFace.MinusI) { double c = Y(w.Pos); WallThing t = new WallThing(); t.Kind = HomeThing.Window; t.North = false; t.A = c - w.Width / 2; t.B = c + w.Width / 2; t.Z0 = 7; t.Z1 = 31; t.Seed = w.Balcony ? 1 : 0; r0.Walls.Add(t); }
            }
            foreach (HomeRoom h in lay.Rooms) { cur = h; Furnish(r0, h, key); }
            cur = null;
            if (!d.IsVilla) r0.DoorPortal(InteriorKind.Entrance, d.Id);   // the front door of a flat leads to the entrance of the block; that of a house to the garden
            return r0;
        }

        static HomeRoom cur;             // the room being furnished: nothing is put closer than a low wall's thickness to its edge

        static RoomThing Piece(Interior r, int kind, double i0, double j0, double i1, double j1, double height, int seed, bool solid)
        {
            if (cur != null && solid)
            {
                i0 = Math.Max(i0, cur.I0 + 0.08); j0 = Math.Max(j0, cur.J0 + 0.08); i1 = Math.Min(i1, cur.I1 - 0.08); j1 = Math.Min(j1, cur.J1 - 0.08);
            }
            RoomThing t = r.Add(kind, i0, j0, i1, j1, height); t.Seed = seed; t.Solid = solid; return t;
        }

        // a chair at a table: a seat and a back, a place to sit
        static void ChairAt(Interior r, string group, double i, double j, int back, int seed)
        {
            double h = 0.22;
            Piece(r, HomeThing.Chair, i - h, j - h, i + h, j + h, 7, seed, false);
            double bi0 = back == 2 ? i - h - 0.06 : back == 3 ? i + h : i - h, bi1 = back == 2 ? i - h : back == 3 ? i + h + 0.06 : i + h;
            double bj0 = back == 0 ? j - h - 0.06 : back == 1 ? j + h : j - h, bj1 = back == 0 ? j - h : back == 1 ? j + h + 0.06 : j + h;
            Piece(r, HomeThing.ChairBack, bi0, bj0, bi1, bj1, 15, back * 10 + seed % 10, false);
            Heading face = back == 0 ? Heading.South : back == 1 ? Heading.North : back == 2 ? Heading.East : Heading.West;
            double fi = back == 2 ? i - 0.6 : back == 3 ? i + 0.6 : i, fj = back == 0 ? j - 0.6 : back == 1 ? j + 0.6 : j;
            r.Spot(group, i, j, fi, fj, face, true);
        }

        static void Furnish(Interior r, HomeRoom h, int key)
        {
            double w = h.I1 - h.I0, d = h.J1 - h.J0, cx = (h.I0 + h.I1) / 2;
            int seed = h.Seed;
            switch (h.Kind)
            {
                case PlanRoomKind.Living:
                    {
                        double tvw = Math.Min(1.6, w - 1.0);
                        Piece(r, HomeThing.Tv, cx - tvw / 2, h.J0 + 0.1, cx + tvw / 2, h.J0 + 0.55, 20, seed, true);
                        double sw = Math.Min(2.3, w - 0.8), sy = h.J1 - 0.95;
                        Piece(r, HomeThing.Sofa, cx - sw / 2, sy, cx + sw / 2, sy + 0.8, 17, seed, true);
                        Piece(r, HomeThing.CoffeeTable, cx - 0.55, h.J0 + 0.95, cx + 0.55, h.J0 + 1.4, 6, seed, false);
                        r.Spot("sofa", cx - sw / 4, sy + 0.4, cx - sw / 4, sy - 0.45, Heading.North, true);
                        r.Spot("sofa", cx + sw / 4, sy + 0.4, cx + sw / 4, sy - 0.45, Heading.North, true);
                        if (w > 3)
                        {
                            Piece(r, HomeThing.Armchair, h.I1 - 0.9, h.J0 + 1.2, h.I1 - 0.1, h.J0 + 1.9, 10, seed, true);
                            Piece(r, HomeThing.ArmBack, h.I1 - 0.9, h.J0 + 1.2, h.I1 - 0.75, h.J0 + 1.9, 18, seed, false);
                            r.Spot("sofa", h.I1 - 0.45, h.J0 + 1.55, h.I1 - 1.3, h.J0 + 1.55, Heading.East, true);
                        }
                        Piece(r, HomeThing.Plant, h.I0 + 0.12, h.J0 + 0.12, h.I0 + 0.52, h.J0 + 0.52, 26, seed, true);
                        Piece(r, HomeThing.Shelf, h.I0 + 0.05, h.J0 + 0.7, h.I0 + 0.45, h.J0 + Math.Min(d - 1.2, 2.1), 28, seed, true);
                        r.Spot("shelf", h.I0 + 0.9, h.J0 + 1.2, h.I0 + 0.9, h.J0 + 1.2, Heading.West, false);
                        break;
                    }
                case PlanRoomKind.Kitchen:
                    {
                        double x = h.I0 + 0.05;
                        double each = Math.Max(0.55, (w - 0.1) / 3);
                        Piece(r, HomeThing.Stove, x, h.J0 + 0.05, x + each, h.J0 + 0.7, 15, seed, true);
                        Piece(r, HomeThing.Sink, x + each, h.J0 + 0.05, x + each * 2, h.J0 + 0.7, 15, seed, true);
                        Piece(r, HomeThing.Fridge, x + each * 2, h.J0 + 0.05, h.I1 - 0.05, h.J0 + 0.7, 34, seed, true);
                        r.Spot("cook", x + each / 2, h.J0 + 0.95, x + each / 2, h.J0 + 1.2, Heading.North, false);
                        r.Spot("wash", x + each * 1.5, h.J0 + 0.95, x + each * 1.5, h.J0 + 1.2, Heading.North, false);
                        double ty = h.J0 + Math.Min(d - 1.1, 2.0);
                        if (w >= 1.9 && d >= 3.0)
                        {
                            Piece(r, HomeThing.Dining, cx - 0.5, ty, cx + 0.5, ty + 0.7, 11, seed, true);
                            ChairAt(r, "eat", cx - 0.25, ty - 0.35, 0, seed);
                            ChairAt(r, "eat", cx + 0.25, ty - 0.35, 0, seed);
                            ChairAt(r, "eat", cx - 0.25, ty + 1.05, 1, seed);
                            ChairAt(r, "eat", cx + 0.25, ty + 1.05, 1, seed);
                        }
                        break;
                    }
                case PlanRoomKind.Bedroom:
                    {
                        bool kid = key % 4 == 2 && h.Seed % 2 == 0;
                        double bw = kid ? 1.0 : 1.5, bl = kid ? 1.7 : 2.0;
                        double bi = h.I0 + Math.Min(w - bw - 0.1, 0.9);
                        Piece(r, HomeThing.Bed, bi, h.J0 + 0.05, bi + bw, h.J0 + 0.05 + bl, kid ? 10 : 11, seed, true);
                        if (kid) r.Spot("bed", bi + bw / 2, h.J0 + 0.05 + bl / 2, bi + bw / 2, h.J0 + 0.05 + bl + 0.55, Heading.North, false);
                        else { r.Spot("bed", bi + bw * 0.28, h.J0 + 0.05 + bl / 2, bi + bw * 0.28, h.J0 + 0.05 + bl + 0.55, Heading.North, false); r.Spot("bed", bi + bw * 0.72, h.J0 + 0.05 + bl / 2, bi + bw * 0.72, h.J0 + 0.05 + bl + 0.55, Heading.North, false); }
                        if (!kid) Piece(r, HomeThing.Nightstand, bi - 0.45, h.J0 + 0.08, bi - 0.05, h.J0 + 0.48, 9, seed, true);
                        else Piece(r, HomeThing.Crib, bi + bw + 0.1, h.J0 + 0.1, Math.Min(h.I1 - 0.05, bi + bw + 0.8), h.J0 + 1.0, 12, seed, true);
                        double ww = 0.55;
                        Piece(r, HomeThing.Wardrobe, h.I0 + 0.04, h.J1 - 1.5, h.I0 + 0.04 + ww, h.J1 - 0.1, 36, seed, true);
                        r.Spot("dress", h.I0 + 1.0, h.J1 - 0.8, h.I0 + 1.0, h.J1 - 0.8, Heading.West, false);
                        if (key % 4 != 1 && w > 2.4 && d > 3)
                        {
                            Piece(r, HomeThing.Desk, h.I1 - 1.3, h.J1 - 0.75, h.I1 - 0.1, h.J1 - 0.1, 11, seed, true);
                            ChairAt(r, "desk", h.I1 - 0.7, h.J1 - 1.15, 0, seed);
                        }
                        break;
                    }
                case PlanRoomKind.Bath:
                    {
                        double tub = Math.Min(1.7, w - 1.3);
                        Piece(r, HomeThing.Bath, h.I0 + 0.05, h.J0 + 0.05, h.I0 + 0.05 + tub, h.J0 + 0.75, 9, seed, true);
                        double bx = h.I0 + 0.2 + tub;
                        Piece(r, HomeThing.Basin, bx, h.J0 + 0.05, bx + 0.5, h.J0 + 0.55, 14, seed, true);
                        Piece(r, HomeThing.Toilet, Math.Min(h.I1 - 0.55, bx + 0.6), h.J0 + 0.05, Math.Min(h.I1 - 0.05, bx + 1.1), h.J0 + 0.6, 12, seed, true);
                        r.Spot("wash", bx + 0.25, h.J0 + 0.95, bx + 0.25, h.J0 + 1.15, Heading.North, false);
                        if (d > 1.6 && w > 2.4) Piece(r, HomeThing.Washer, h.I0 + 0.05, h.J1 - 0.65, h.I0 + 0.65, h.J1 - 0.05, 14, seed, true);
                        break;
                    }
                case PlanRoomKind.Hall:
                    Piece(r, HomeThing.Shelf, h.I0 + 0.05, h.J0 + 0.05, h.I0 + 0.7, h.J0 + 0.4, 18, seed + 1, true);
                    r.Spot("door", h.I1 - 0.4, (h.J0 + h.J1) / 2, h.I1 - 0.4, (h.J0 + h.J1) / 2, Heading.East, false);
                    break;
            }
            // something on the walls: a picture over the sofa, a clock in the kitchen
            if (h.Kind == PlanRoomKind.Living && h.J0 < 0.01)
            {
                WallThing t = new WallThing(); t.Kind = HomeThing.Picture; t.North = true; t.A = cx - 0.5; t.B = cx + 0.5; t.Z0 = 24; t.Z1 = 36; t.Seed = seed; r.Walls.Add(t);
            }
            else if (h.Kind == PlanRoomKind.Kitchen && h.J0 < 0.01)
            {
                WallThing t = new WallThing(); t.Kind = HomeThing.Clock; t.North = true; t.A = cx - 0.2; t.B = cx + 0.2; t.Z0 = 34; t.Z1 = 41; r.Walls.Add(t);
            }
        }

        // ---------- the entrance of a block ----------

        public const int EntranceW = 12, EntranceD = 8;

        /// <summary>The entrance hall of a block: mailboxes, the stair, the lift, the porter's desk, a bench and the doors of the flats on the ground floor.</summary>
        public static Interior Entrance(int design)
        {
            ApartmentDesign d = Apartments.Get(design);
            Interior r = new Interior();
            r.Kind = InteriorKind.Entrance; r.Variant = design; r.W = EntranceW; r.D = EntranceD; r.DoorFrom = 4.8; r.DoorTo = 7.2;
            HomeLayout lay = new HomeLayout(); lay.Design = design; lay.Entrance = true; lay.Seed = design * 31 + 7; r.Data = lay;
            HomeRoom floor = new HomeRoom(); floor.Kind = PlanRoomKind.Lobby; floor.Name = "Entrance"; floor.I0 = 0; floor.J0 = 0; floor.I1 = EntranceW; floor.J1 = EntranceD; lay.Rooms.Add(floor);
            // the mailboxes on the left wall, the notice board beside them
            Piece(r, HomeThing.Mailboxes, 0.05, 1.2, 0.45, 4.4, 22, d.Id, true);
            r.Spot("mail", 1.0, 2.0, 1.0, 2.0, Heading.West, false);
            r.Spot("mail", 1.0, 3.6, 1.0, 3.6, Heading.West, false);
            WallThing notice = new WallThing(); notice.Kind = HomeThing.Notice; notice.North = false; notice.A = 5.0; notice.B = 6.4; notice.Z0 = 14; notice.Z1 = 30; r.Walls.Add(notice);
            // the stair and the lift on the far wall
            RoomThing stairs = Piece(r, HomeThing.Stairs, 3.0, 0.05, 6.4, 1.8, 28, d.Id, true);
            RoomThing lift = Piece(r, HomeThing.Lift, 7.4, 0.05, 9.0, 0.7, 36, d.Id, true);
            r.Spot("stairs", 4.7, 2.5, 4.7, 2.5, Heading.North, false);
            r.Spot("lift", 8.2, 1.4, 8.2, 1.4, Heading.North, false);
            // the porter's desk and a bench for the waiting
            Piece(r, HomeThing.Reception, 9.6, 3.2, 11.5, 4.1, 14, d.Id, true);
            r.Spot("porter", 10.5, 4.5, 10.5, 4.5, Heading.North, false);
            Piece(r, HomeThing.Bench, 2.0, 6.4, 3.6, 6.9, 8, d.Id, false);
            r.Spot("wait", 2.8, 6.65, 2.8, 7.3, Heading.North, true);
            Piece(r, HomeThing.Plant, 0.15, 6.6, 0.65, 7.1, 28, 1, true);
            Piece(r, HomeThing.Plant, 11.0, 0.2, 11.5, 0.7, 28, 2, true);
            // the doors of the two flats on the ground floor, on the far wall
            for (int side = 0; side < 2; side++)
            {
                WallThing door = new WallThing(); door.Kind = HomeThing.Door; door.North = true; door.A = side == 0 ? 1.0 : 10.0; door.B = door.A + 1.0; door.Z0 = 0; door.Z1 = 24; door.Seed = side; r.Walls.Add(door);
                r.Portal(door, InteriorKind.Home, Apartments.Key(design, side));
            }
            r.Portal(stairs, InteriorKind.Home, Apartments.Key(design, 2));
            r.Portal(lift, InteriorKind.Home, Apartments.Key(design, (d.Plan.Floors - 1) * 2));
            WallThing street = new WallThing(); street.Kind = HomeThing.SignBoard; street.North = false; street.A = 2.0; street.B = 3.6; street.Z0 = 28; street.Z1 = 38; r.Walls.Add(street);
            return r;
        }
    }
}
