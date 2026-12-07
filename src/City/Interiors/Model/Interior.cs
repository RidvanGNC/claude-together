// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The buildings of the city that can be entered.</summary>
    enum InteriorKind { Bank, Market, Library, Mosque, Police, Gym, Lobby, Gates, Mall, Changing, Home, Entrance, Garage, Church, Museum, Hospital, School, Barber, Gallery, Restaurant, DriveThru, FuelShop, Station, CoachHall, Pier, ZooHouse }

    /// <summary>Which way somebody looks: towards -j (the far wall on the right), +i, +j (towards the viewer) or -i.</summary>
    enum Heading { North, East, South, West }

    /// <summary>One thing that stands in a room: what it is (a number the painter knows), its footprint on the floor (tiles) and how high it reaches (pixels).</summary>
    sealed class RoomThing
    {
        public int Kind, Seed;
        public double I0, J0, I1, J1, Z0, Z1;
        /// <summary>Nobody can walk through it.</summary>
        public bool Solid = true;
        // a part of a piece of home furniture (see HomePieces): which way its front looks, which part, which shape, and the corner of the whole piece
        public Heading Front = Heading.South;
        public int Part, Style;
        public double PI, PJ;

        public double CI { get { return (I0 + I1) / 2; } }
        public double CJ { get { return (J0 + J1) / 2; } }
    }

    /// <summary>Something on one of the two far walls (a window, a screen, a clock): from A to B along the wall (tiles), from Z0 to Z1 up (pixels).</summary>
    sealed class WallThing
    {
        public int Kind, Seed;
        /// <summary>True on the wall at j = 0 (it runs along i), false on the wall at i = 0 (along j).</summary>
        public bool North;
        public double A, B, Z0, Z1;
    }

    /// <summary>A way into another room (a door on a far wall, or a thing such as a stair or a lift): a click on it goes there.</summary>
    sealed class RoomPortal
    {
        public WallThing Wall;                      // the door on a wall, or
        public RoomThing Thing;                     // the thing in the room
        public bool Door;                           // or the room's own way in, in a near wall, which leads there instead of into the street
        public bool Street;                         // it leads out into the city (To means nothing then)
        public InteriorKind To;
        public int Variant;                         // which floor or which of the kind
    }

    /// <summary>A place where somebody can be: where to stand or sit, where to walk to first, and which way to look.</summary>
    sealed class RoomSpot
    {
        public string Group;
        public int Index;
        public double I, J, FromI, FromJ;
        public Heading Face;
        public bool Sit;
        public bool Lie;                            // lying down here (a bed)
        public double SeatZ;                        // the top of the seat or the mattress (pixels); 0 where the room's style knows it
        public RoomThing Owner;                     // the piece of furniture the place belongs to
        public int Side;                            // which of the places of that piece
    }

    /// <summary>
    /// A room one can walk into: its size, what stands in it, what hangs on its far walls, the places people use and the way in (a gap in the front wall). The floor is walked
    /// on a grid of half tiles. Pure rules: nothing here draws.
    /// </summary>
    sealed class Interior
    {
        public const double Cell = 0.5, Room = 0.12;          // the size of a cell of the walking grid, and how close somebody may pass a thing

        public InteriorKind Kind;
        public int Variant;                                   // which building of this kind: the colours and the goods differ
        public object Data;                                   // what a kind of room keeps for its painter (the rooms of a flat, say)
        public int W, D;
        public double Behind;                       // how far a recess reaches behind the far wall at j = 0 (tiles): a stairwell
        public double DoorFrom, DoorTo;                       // the gap in the front wall (along i at j = D)
        public readonly List<RoomThing> Things = new List<RoomThing>();
        public readonly List<WallThing> Walls = new List<WallThing>();
        public readonly List<RoomSpot> Spots = new List<RoomSpot>();
        public readonly List<RoomPortal> Portals = new List<RoomPortal>();
        bool[] blocked;
        int cols, rows;

        /// <summary>The way in is a gap in the right near wall (i = W) instead: DoorFrom and DoorTo run along j.</summary>
        public bool SideDoor;
        public double DoorI { get { return (DoorFrom + DoorTo) / 2; } }       // the middle of the gap, along the wall it is in
        /// <summary>The place just inside the way in.</summary>
        public double InI { get { return SideDoor ? W - 0.25 : DoorI; } }
        public double InJ { get { return SideDoor ? DoorI : D - 0.25; } }

        public RoomThing Add(int kind, double i0, double j0, double i1, double j1, double height)
        {
            RoomThing t = new RoomThing(); t.Kind = kind; t.I0 = i0; t.J0 = j0; t.I1 = i1; t.J1 = j1; t.Z1 = height;
            Things.Add(t); blocked = null;
            return t;
        }

        /// <summary>Call after taking things out of <see cref="Things"/> by hand, so the walking grid is made again.</summary>
        public void Changed() { blocked = null; }

        public WallThing Wall(int kind, bool north, double a, double b, double z0, double z1) { WallThing w = new WallThing(); w.Kind = kind; w.North = north; w.A = a; w.B = b; w.Z0 = z0; w.Z1 = z1; Walls.Add(w); return w; }

        public void Portal(WallThing wall, InteriorKind to) { RoomPortal p = new RoomPortal(); p.Wall = wall; p.To = to; Portals.Add(p); }
        public void Portal(WallThing wall, InteriorKind to, int variant) { RoomPortal p = new RoomPortal(); p.Wall = wall; p.To = to; p.Variant = variant; Portals.Add(p); }
        public void Portal(RoomThing thing, InteriorKind to, int variant) { RoomPortal p = new RoomPortal(); p.Thing = thing; p.To = to; p.Variant = variant; Portals.Add(p); }
        public void StreetPortal(WallThing wall) { RoomPortal p = new RoomPortal(); p.Wall = wall; p.Street = true; Portals.Add(p); }
        public void DoorPortal(InteriorKind to) { RoomPortal p = new RoomPortal(); p.Door = true; p.To = to; Portals.Add(p); }
        public void DoorPortal(InteriorKind to, int variant) { RoomPortal p = new RoomPortal(); p.Door = true; p.To = to; p.Variant = variant; Portals.Add(p); }

        public RoomSpot Spot(string group, double i, double j, double fromI, double fromJ, Heading face, bool sit)
        {
            RoomSpot s = new RoomSpot(); s.Group = group; s.I = i; s.J = j; s.FromI = fromI; s.FromJ = fromJ; s.Face = face; s.Sit = sit;
            int n = 0; foreach (RoomSpot o in Spots) if (o.Group == group) n++;
            s.Index = n; Spots.Add(s);
            return s;
        }

        public List<RoomSpot> SpotsOf(string group) { return Spots.FindAll(delegate(RoomSpot s) { return s.Group == group; }); }

        // ---------- walking ----------

        void BuildGrid()
        {
            cols = (int)Math.Round(W / Cell); rows = (int)Math.Round(D / Cell);
            blocked = new bool[cols * rows];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                {
                    double i = (x + 0.5) * Cell, j = (y + 0.5) * Cell;
                    foreach (RoomThing t in Things)
                        if (t.Solid && i > t.I0 - Room && i < t.I1 + Room && j > t.J0 - Room && j < t.J1 + Room) { blocked[y * cols + x] = true; break; }
                }
        }

        /// <summary>Can somebody stand at this place?</summary>
        public bool Walkable(double i, double j)
        {
            if (blocked == null) BuildGrid();
            int x = (int)Math.Floor(i / Cell), y = (int)Math.Floor(j / Cell);
            return x >= 0 && y >= 0 && x < cols && y < rows && !blocked[y * cols + x];
        }

        /// <summary>True when one can walk straight from one place to the other.</summary>
        bool Straight(double i0, double j0, double i1, double j1)
        {
            double len = Math.Sqrt((i1 - i0) * (i1 - i0) + (j1 - j0) * (j1 - j0));
            int n = (int)Math.Ceiling(len / 0.02);                  // finely, so no corner of a blocked cell is clipped
            for (int k = 1; k < n; k++)
            {
                double i = i0 + (i1 - i0) * k / n, j = j0 + (j1 - j0) * k / n;
                foreach (double oi in new[] { -0.03, 0.03 }) foreach (double oj in new[] { -0.03, 0.03 }) if (!Walkable(i + oi, j + oj)) return false;        // not along the very edge of a thing
            }
            return true;
        }

        /// <summary>A way from one place to another round the things, as the points to walk to one after the other (the last is the goal); null when there is none.</summary>
        public List<double[]> Path(double i0, double j0, double i1, double j1)
        {
            if (!Walkable(i0, j0) || !Walkable(i1, j1)) return null;
            int sx = (int)(i0 / Cell), sy = (int)(j0 / Cell), gx = (int)(i1 / Cell), gy = (int)(j1 / Cell), start = sy * cols + sx, goal = gy * cols + gx;
            int[] from = new int[cols * rows];
            for (int k = 0; k < from.Length; k++) from[k] = -1;
            from[start] = start;
            Queue<int> q = new Queue<int>();
            q.Enqueue(start);
            int[] dx = { 1, -1, 0, 0, 1, 1, -1, -1 }, dy = { 0, 0, 1, -1, 1, -1, 1, -1 };
            while (q.Count > 0 && from[goal] < 0)
            {
                int c = q.Dequeue(), x = c % cols, y = c / cols;
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + dx[d], ny = y + dy[d];
                    if (nx < 0 || ny < 0 || nx >= cols || ny >= rows || blocked[ny * cols + nx] || from[ny * cols + nx] >= 0) continue;
                    if (d >= 4 && (blocked[y * cols + nx] || blocked[ny * cols + x])) continue;       // no cutting of corners
                    from[ny * cols + nx] = c;
                    q.Enqueue(ny * cols + nx);
                }
            }
            if (from[goal] < 0) return null;
            List<double[]> cells = new List<double[]>();
            for (int c = goal; c != start; c = from[c]) cells.Add(new[] { (c % cols + 0.5) * Cell, (c / cols + 0.5) * Cell });
            // from the middle of the first cell to the middle of the last, then to the goal itself: so every piece lies in cells one may walk on
            cells.Add(new[] { (sx + 0.5) * Cell, (sy + 0.5) * Cell });
            cells.Reverse();
            cells.Add(new[] { i1, j1 });
            // pull the way tight: skip every point one can pass by walking straight
            List<double[]> way = new List<double[]>();
            double ai = i0, aj = j0;
            for (int k = 0; k < cells.Count; k++)
            {
                if (k + 1 < cells.Count && Straight(ai, aj, cells[k + 1][0], cells[k + 1][1])) continue;
                way.Add(cells[k]); ai = cells[k][0]; aj = cells[k][1];
            }
            return way;
        }
    }
}
