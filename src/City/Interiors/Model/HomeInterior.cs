// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in a flat and in the entrance of a block, and what hangs on their far walls (the numbers the painter knows).</summary>
    // New numbers go into the file of the group that needs them (static partial class HomeThing), each group in its own range:
    // seating 200, beds 220, storage 240, kitchen 260, tables 280, bathroom 300, living 320, entrance 340; things on walls: the same plus 200 (400 to 559).
    static partial class HomeThing
    {
        // what stands on the floor (HomePieces knows the size and the parts of each)
        public const int Sofa = 1, Tv = 2, CoffeeTable = 3, Dining = 4, Chair = 5, Bed = 7, Wardrobe = 8, Nightstand = 9, Counter = 10, Stove = 11, Fridge = 12,
                         Sink = 13, Bath = 14, Toilet = 15, Basin = 16, Plant = 17, Shelf = 18, Desk = 19, Partition = 20, Armchair = 21, Mailboxes = 23, Stairs = 24,
                         Lift = 25, Reception = 26, Lamp = 27, Crib = 28, Washer = 29, Bench = 30, LSofa = 32, Pouffe = 33, SingleBed = 34, BunkBed = 35, Dresser = 36,
                         ShoeCabinet = 37, CoatStand = 38, Dishwasher = 39, Island = 40, Stool = 41, DeskChair = 42, Shower = 43, SideTable = 45, Fireplace = 46,
                         ToyChest = 47, Mirror = 49, Rug = 50;
        // what hangs on the far walls
        public const int Window = 101, Picture = 103, Clock = 104, Door = 105, Notice = 106, WallCabinet = 107, WallMirror = 108, TowelRail = 109, Hood = 110,
                         Radiator = 111, WallShelf = 112, Intercom = 113, SignBoard = 114;
    }

    /// <summary>A room of a flat as the painter needs it: where it is on the floor of the flat and what it is.</summary>
    sealed class HomeRoom
    {
        public PlanRoomKind Kind;
        public string Name = "";
        public double I0, J0, I1, J1;
        public int Seed;
        public int Floor, Wall;                  // which floor covering and which wall finish (the painters of surfaces know the numbers)
    }

    /// <summary>What the painter keeps for a flat or an entrance.</summary>
    sealed class HomeLayout
    {
        public int Design, Unit, Seed;
        public int Theme;                        // the colours and woods of the furniture
        public bool Entrance;
        public readonly List<HomeRoom> Rooms = new List<HomeRoom>();
        public bool FlippedI;
    }

    /// <summary>
    /// A flat, built from the plan of its block: the rooms of the unit, low walls between them with a gap at every door of the plan, one window in the far wall for each window
    /// of the plan that looks that way, furniture by what the room is for. The front door of the flat (the door from its hall to the stair) is the way in. A flat that lies
    /// on the other side of the stair is turned over (i becomes W - i), so every flat is entered from the right. The entrance of the block is its own room.
    /// </summary>
    static partial class HomeInterior
    {
        public const double Wall = 12, Gap = 0.5;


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
                if (face == PlanFace.MinusJ) { double c = X(w.Pos); WallThing t = new WallThing(); t.Kind = HomeThing.Window; t.North = true; t.A = c - w.Width / 2; t.B = c + w.Width / 2; t.Z0 = w.Balcony ? 0 : HomeScale.Px(HomeScale.SillCm); t.Z1 = HomeScale.Px(220); t.Seed = w.Balcony ? 1 : 0; r0.Walls.Add(t); }
                else if (face == PlanFace.MinusI) { double c = Y(w.Pos); WallThing t = new WallThing(); t.Kind = HomeThing.Window; t.North = false; t.A = c - w.Width / 2; t.B = c + w.Width / 2; t.Z0 = w.Balcony ? 0 : HomeScale.Px(HomeScale.SillCm); t.Z1 = HomeScale.Px(220); t.Seed = w.Balcony ? 1 : 0; r0.Walls.Add(t); }
            }
            lay.Theme = Math.Abs(key * 7 + key / 100) % 8;
            // the places of the doors stay free of furniture
            List<double[]> doors = new List<double[]>();
            foreach (PlanDoor dr in plan.Doors)
            {
                double from, to; bool alongJ;
                if (dr.B < 0 || !byIndex.ContainsKey(dr.A) || !byIndex.ContainsKey(dr.B) || !BuildingPlan.Shared(plan.Rooms[dr.A], plan.Rooms[dr.B], out from, out to, out alongJ)) continue;
                PlanRoom ra = plan.Rooms[dr.A], rb = plan.Rooms[dr.B];
                if (alongJ) { double x = X(Math.Abs(ra.I1 - rb.I0) < 1e-6 ? ra.I1 : ra.I0), y = Y(dr.At); doors.Add(new[] { x - 0.5, y - Gap, x + 0.5, y + Gap }); }
                else { double x = X(dr.At), y = Y(Math.Abs(ra.J1 - rb.J0) < 1e-6 ? ra.J1 : ra.J0); doors.Add(new[] { x - Gap, y - 0.5, x + Gap, y + 0.5 }); }
            }
            if (r0.SideDoor) doors.Add(new[] { r0.W - 0.7, r0.DoorFrom, r0.W, r0.DoorTo });
            foreach (HomeRoom h in lay.Rooms) Furnish(r0, h, key, doors);
            if (!d.IsVilla) r0.DoorPortal(InteriorKind.Entrance, d.Id);   // the front door of a flat leads to the entrance of the block; that of a house to the garden
            return r0;
        }

        /// <summary>Every piece of the homes once, standing apart: the asset catalogue reads the sizes from it and draws its pictures.</summary>
        public static Interior Showcase()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Home; r.W = 24; r.D = 24;
            HomeLayout lay = new HomeLayout();
            r.Data = lay;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Living; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            double i = 0.5, j = 0.5, deepest = 0;
            foreach (HomePiece p in HomePieces.All.Values)
            {
                if (p.Group == PieceGroup.Entrance) continue;                 // those are in the entrance of a block
                double di, dj;
                HomePieces.Footprint(p, Heading.South, out di, out dj);
                if (i + di > r.W - 0.5) { i = 0.5; j += deepest + 1.5; deepest = 0; }
                HomePieces.Put(r, p.Kind, i, j, Heading.South, 0);
                i += di + 1.5; deepest = Math.Max(deepest, dj);
            }
            return r;
        }

        // ---------- furnishing ----------

        const double Edge = 0.07;                 // nothing stands closer to the edge of a room than the thickness of a low wall

        /// <summary>
        /// Puts a piece against a side of a room with its front looking into the room, at a part of the way along that side (0 to 1); other ways along are tried when
        /// it does not fit. A piece never stands in a door, in another piece, or (when it is taller than the sill) before a window. False when there is no place.
        /// </summary>
        static bool Against(Interior r, HomeRoom h, List<double[]> doors, int kind, Heading front, double along, int style)
        {
            HomePiece p = HomePieces.Get(kind);
            double di, dj;
            HomePieces.Footprint(p, front, out di, out dj);
            double freeI = h.I1 - h.I0 - 2 * Edge - di, freeJ = h.J1 - h.J0 - 2 * Edge - dj;
            if (freeI < -1e-6 || freeJ < -1e-6) return false;
            for (int n = 0; n < 21; n++)
            {
                double t = along + (n % 2 == 0 ? 1 : -1) * ((n + 1) / 2) * 0.1;
                if (t < -1e-6 || t > 1 + 1e-6) continue;
                double i = front == Heading.East ? h.I0 + Edge : front == Heading.West ? h.I1 - Edge - di : h.I0 + Edge + freeI * t;
                double j = front == Heading.South ? h.J0 + Edge : front == Heading.North ? h.J1 - Edge - dj : h.J0 + Edge + freeJ * t;
                if (At(r, doors, p, i, j, front, style)) return true;
            }
            return false;
        }

        // puts a piece at a corner of its footprint when nothing is in the way
        static bool At(Interior r, List<double[]> doors, HomePiece p, double i, double j, Heading front, int style)
        {
            double di, dj;
            HomePieces.Footprint(p, front, out di, out dj);
            if (i < -1e-6 || j < -1e-6 || i + di > r.W + 1e-6 || j + dj > r.D + 1e-6) return false;
            foreach (double[] d in doors) if (i < d[2] - 1e-6 && d[0] < i + di - 1e-6 && j < d[3] - 1e-6 && d[1] < j + dj - 1e-6) return false;
            foreach (RoomThing t in r.Things) if (t.I0 < i + di - 1e-6 && i < t.I1 - 1e-6 && t.J0 < j + dj - 1e-6 && j < t.J1 - 1e-6 && (t.Solid || t.Kind != HomeThing.Rug)) return false;
            if (p.TallerThanSill)
                foreach (WallThing w in r.Walls)
                    if (w.Kind == HomeThing.Window && (w.North ? j < 0.4 && i < w.B && w.A < i + di : i < 0.4 && j < w.B && w.A < j + dj)) return false;
            int things = r.Things.Count, spots = r.Spots.Count;
            HomePieces.Put(r, p.Kind, i, j, front, style);
            // the walking grid is coarse: where one walks to before using a new place is moved to the nearest square one can stand on
            for (int k = spots; k < r.Spots.Count; k++) Approach(r, r.Spots[k]);
            // every place of it, and every place there was before, can still be walked to from the front door
            for (int k = 0; k < r.Spots.Count; k++)
                if (r.Path(r.InI, r.InJ, r.Spots[k].FromI, r.Spots[k].FromJ) == null)
                {
                    r.Things.RemoveRange(things, r.Things.Count - things); r.Spots.RemoveRange(spots, r.Spots.Count - spots); r.Changed();
                    return false;
                }
            return true;
        }

        // the point one walks to before sitting down, lying down or using something: kept when it can be stood on, else the nearest such point not far away
        static void Approach(Interior r, RoomSpot s)
        {
            if (r.Walkable(s.FromI, s.FromJ)) return;
            for (double far = 0.1; far <= 0.61; far += 0.1)
                for (int dir = 0; dir < 8; dir++)
                {
                    double i = s.FromI + Math.Cos(dir * Math.PI / 4) * far, j = s.FromJ + Math.Sin(dir * Math.PI / 4) * far;
                    if (r.Walkable(i, j) && r.Path(r.InI, r.InJ, i, j) != null) { s.FromI = i; s.FromJ = j; return; }
                }
        }

        static void Furnish(Interior r, HomeRoom h, int key, List<double[]> doors)
        {
            int seed = h.Seed;
            double cx = (h.I0 + h.I1) / 2;
            switch (h.Kind)
            {
                case PlanRoomKind.Living:
                    Against(r, h, doors, HomeThing.Tv, Heading.South, 0.5, seed);
                    Against(r, h, doors, HomeThing.Sofa, Heading.North, 0.5, seed);
                    At(r, doors, HomePieces.Get(HomeThing.CoffeeTable), cx - 0.35, h.J0 + 1.25, Heading.South, seed);
                    Against(r, h, doors, HomeThing.Armchair, Heading.West, 0.45, seed);
                    Against(r, h, doors, HomeThing.Shelf, Heading.East, 0.3, seed);
                    Against(r, h, doors, HomeThing.Plant, Heading.South, 0.0, seed);
                    break;
                case PlanRoomKind.Kitchen:
                    {
                        Against(r, h, doors, HomeThing.Fridge, Heading.East, 0.0, seed);
                        Against(r, h, doors, HomeThing.Stove, Heading.East, 0.3, seed);
                        Against(r, h, doors, HomeThing.Sink, Heading.East, 0.6, seed);
                        double ti = h.I1 - 1.15, tj = h.J1 - 1.35;
                        if (At(r, doors, HomePieces.Get(HomeThing.Dining), ti, tj, Heading.South, seed))
                        {
                            At(r, doors, HomePieces.Get(HomeThing.Chair), ti + 0.3, tj - 0.36, Heading.South, seed);
                            At(r, doors, HomePieces.Get(HomeThing.Chair), ti + 0.3, tj + 0.58, Heading.North, seed);
                        }
                        break;
                    }
                case PlanRoomKind.Bedroom:
                    {
                        // a bed there must be: its head against whichever wall takes it
                        Heading[] walls = { Heading.South, Heading.East, Heading.West, Heading.North };
                        int kind = key % 4 == 2 && seed % 2 == 0 ? HomeThing.SingleBed : HomeThing.Bed;
                        bool done = false;
                        foreach (Heading wall in walls) if (!done) done = Against(r, h, doors, kind, wall, 0.5, seed);
                        foreach (Heading wall in walls) if (!done) done = Against(r, h, doors, HomeThing.SingleBed, wall, 0.5, seed);
                    }
                    Against(r, h, doors, HomeThing.Nightstand, Heading.South, 0.0, seed);
                    Against(r, h, doors, HomeThing.Wardrobe, Heading.North, 0.0, seed);
                    Against(r, h, doors, HomeThing.Desk, Heading.West, 1.0, seed);
                    break;
                case PlanRoomKind.Bath:
                    Against(r, h, doors, HomeThing.Bath, Heading.South, 0.0, seed);
                    Against(r, h, doors, HomeThing.Basin, Heading.South, 0.75, seed);
                    Against(r, h, doors, HomeThing.Toilet, Heading.South, 1.0, seed);
                    Against(r, h, doors, HomeThing.Washer, Heading.West, 1.0, seed);
                    break;
                case PlanRoomKind.Hall:
                    Against(r, h, doors, HomeThing.ShoeCabinet, Heading.South, 0.0, seed);
                    r.Spot("door", h.I1 - 0.4, (h.J0 + h.J1) / 2, h.I1 - 0.4, (h.J0 + h.J1) / 2, Heading.East, false);
                    break;
            }
            // something on the walls: a picture in the living room, a clock in the kitchen
            if (h.Kind == PlanRoomKind.Living && h.J0 < 0.01) r.Wall(HomeThing.Picture, true, cx - 0.4, cx + 0.4, HomeScale.Px(HomeScale.PictureLowCm), HomeScale.Px(HomeScale.PictureTopCm)).Seed = seed;
            else if (h.Kind == PlanRoomKind.Kitchen && h.J0 < 0.01) r.Wall(HomeThing.Clock, true, cx - 0.2, cx + 0.2, HomeScale.Px(HomeScale.ClockLowCm), HomeScale.Px(HomeScale.ClockTopCm));
        }
    }
}
