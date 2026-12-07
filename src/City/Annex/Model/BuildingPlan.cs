// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The four outer faces of a building: the way the wall looks (+i, -i, +j, -j).</summary>
    enum PlanFace { PlusI, MinusI, PlusJ, MinusJ }

    /// <summary>What a room is for (decides what must be in it and whether it needs a window).</summary>
    enum PlanRoomKind { Living, Kitchen, Bedroom, Bath, Hall, Stair, Lift, Lobby, Shop, Office, Ward, Hall2, Service }

    /// <summary>A room of a floor: a rectangle in tiles, from the corner of the building at (0, 0).</summary>
    sealed class PlanRoom
    {
        public int Floor;
        public PlanRoomKind Kind;
        public string Name = "";
        public double I0, J0, I1, J1;
        /// <summary>Which flat or part it belongs to (flats share a number; the stair and the lift have -1).</summary>
        public int Unit = -1;

        public bool Needs { get { return Kind == PlanRoomKind.Living || Kind == PlanRoomKind.Kitchen || Kind == PlanRoomKind.Bedroom || Kind == PlanRoomKind.Office || Kind == PlanRoomKind.Ward; } }
    }

    /// <summary>A window (or a balcony door) in an outer wall: the room it belongs to and where it is along the wall.</summary>
    sealed class PlanWindow
    {
        public int Floor, Room;                // the index of the room in BuildingPlan.Rooms
        public PlanFace Face;
        public double Pos;                     // the middle, in tiles along the wall (j for the +i and -i faces, i for the +j and -j faces)
        public double Width = 1.0;
        public bool Balcony;                   // a door to a balcony that stands out of the wall
    }

    /// <summary>A door: from one room to another, or from a room to the outside (Room B = -1 and the face it is in).</summary>
    sealed class PlanDoor
    {
        public int Floor, A, B;
        public double At;                      // the middle of the door along the shared wall (i or j in tiles, whichever runs along it)
        public PlanFace Face;                  // only when B = -1
    }

    /// <summary>
    /// One building as data: its floors, its rooms, its windows and its doors. The painter of the outside and the painter of the inside both read it,
    /// so a window one sees in the front of the building is the window of a room one finds behind it. Pure logic.
    /// </summary>
    sealed class BuildingPlan
    {
        public string Name = "";
        public int Floors = 1;
        public double Width, Depth;            // the footprint: along i and along j (tiles)
        public double FloorHeight = 36;        // pixels of one floor on the picture of the city
        public readonly List<PlanRoom> Rooms = new List<PlanRoom>();
        public readonly List<PlanWindow> Windows = new List<PlanWindow>();
        public readonly List<PlanDoor> Doors = new List<PlanDoor>();

        public double Height { get { return Floors * FloorHeight; } }

        public int AddRoom(int floor, PlanRoomKind kind, string name, double i0, double j0, double i1, double j1, int unit)
        {
            PlanRoom r = new PlanRoom();
            r.Floor = floor; r.Kind = kind; r.Name = name; r.I0 = i0; r.J0 = j0; r.I1 = i1; r.J1 = j1; r.Unit = unit;
            Rooms.Add(r);
            return Rooms.Count - 1;
        }

        public void AddWindow(int floor, int room, PlanFace face, double pos, double width, bool balcony)
        {
            PlanWindow w = new PlanWindow();
            w.Floor = floor; w.Room = room; w.Face = face; w.Pos = pos; w.Width = width; w.Balcony = balcony;
            Windows.Add(w);
        }

        public void AddDoor(int floor, int a, int b, double at, PlanFace face)
        {
            PlanDoor d = new PlanDoor();
            d.Floor = floor; d.A = a; d.B = b; d.At = at; d.Face = face;
            Doors.Add(d);
        }

        /// <summary>The windows in one face of the building on one floor, in order along the wall.</summary>
        public List<PlanWindow> Facade(PlanFace face, int floor)
        {
            List<PlanWindow> list = Windows.FindAll(delegate(PlanWindow w) { return w.Face == face && w.Floor == floor; });
            list.Sort(delegate(PlanWindow a, PlanWindow b) { return a.Pos.CompareTo(b.Pos); });
            return list;
        }

        /// <summary>The windows of one room.</summary>
        public List<PlanWindow> WindowsOf(int room) { return Windows.FindAll(delegate(PlanWindow w) { return w.Room == room; }); }

        /// <summary>The rooms of one floor (their indices).</summary>
        public List<int> RoomsOn(int floor)
        {
            List<int> list = new List<int>();
            for (int k = 0; k < Rooms.Count; k++) if (Rooms[k].Floor == floor) list.Add(k);
            return list;
        }

        static bool Overlap(double a0, double a1, double b0, double b1) { return a0 < b1 - 1e-6 && b0 < a1 - 1e-6; }

        /// <summary>The stretch of wall two rooms share, along it: how far it runs (0 when they do not touch).</summary>
        public static bool Shared(PlanRoom a, PlanRoom b, out double from, out double to, out bool alongJ)
        {
            from = to = 0; alongJ = false;
            if (a.Floor != b.Floor) return false;
            if ((Math.Abs(a.I1 - b.I0) < 1e-6 || Math.Abs(b.I1 - a.I0) < 1e-6) && Overlap(a.J0, a.J1, b.J0, b.J1))
            {
                from = Math.Max(a.J0, b.J0); to = Math.Min(a.J1, b.J1); alongJ = true;
                return to - from > 1e-6;
            }
            if ((Math.Abs(a.J1 - b.J0) < 1e-6 || Math.Abs(b.J1 - a.J0) < 1e-6) && Overlap(a.I0, a.I1, b.I0, b.I1))
            {
                from = Math.Max(a.I0, b.I0); to = Math.Min(a.I1, b.I1); alongJ = false;
                return to - from > 1e-6;
            }
            return false;
        }

        /// <summary>Checks the plan against the rules; the empty string when it is sound, otherwise what is wrong (the first few problems).</summary>
        public string Validate()
        {
            List<string> bad = new List<string>();
            Action<string> say = delegate(string s) { if (bad.Count < 6) bad.Add(s); };
            if (Floors < 1 || Width <= 0 || Depth <= 0) say("no size;");
            for (int a = 0; a < Rooms.Count; a++)
            {
                PlanRoom r = Rooms[a];
                if (r.Floor < 0 || r.Floor >= Floors) say("room " + a + " is on no floor;");
                if (r.I1 <= r.I0 || r.J1 <= r.J0) say("room " + a + " has no size;");
                if (r.I0 < -1e-6 || r.J0 < -1e-6 || r.I1 > Width + 1e-6 || r.J1 > Depth + 1e-6) say("room " + a + " is outside the building;");
                for (int b = a + 1; b < Rooms.Count; b++)
                {
                    PlanRoom o = Rooms[b];
                    if (o.Floor == r.Floor && Overlap(r.I0, r.I1, o.I0, o.I1) && Overlap(r.J0, r.J1, o.J0, o.J1)) say("rooms " + a + " and " + b + " overlap;");
                }
                if (r.Needs && WindowsOf(a).Count == 0) say("room " + a + " (" + r.Name + ") has no window;");
            }
            foreach (PlanWindow w in Windows)
            {
                if (w.Room < 0 || w.Room >= Rooms.Count) { say("a window belongs to no room;"); continue; }
                PlanRoom r = Rooms[w.Room];
                if (r.Floor != w.Floor) { say("a window is on another floor than its room;"); continue; }
                double lo, hi; bool outer;
                switch (w.Face)
                {
                    case PlanFace.PlusI: outer = Math.Abs(r.I1 - Width) < 1e-6; lo = r.J0; hi = r.J1; break;
                    case PlanFace.MinusI: outer = Math.Abs(r.I0) < 1e-6; lo = r.J0; hi = r.J1; break;
                    case PlanFace.PlusJ: outer = Math.Abs(r.J1 - Depth) < 1e-6; lo = r.I0; hi = r.I1; break;
                    default: outer = Math.Abs(r.J0) < 1e-6; lo = r.I0; hi = r.I1; break;
                }
                if (!outer) say("a window of room " + w.Room + " is not in an outer wall of it;");
                else if (w.Pos - w.Width / 2 < lo - 1e-6 || w.Pos + w.Width / 2 > hi + 1e-6) say("a window of room " + w.Room + " runs past the wall of the room;");
            }
            for (int a = 0; a < Windows.Count; a++)                      // two windows of one wall never touch
                for (int b = a + 1; b < Windows.Count; b++)
                {
                    PlanWindow p = Windows[a], q = Windows[b];
                    if (p.Face == q.Face && p.Floor == q.Floor && Overlap(p.Pos - p.Width / 2, p.Pos + p.Width / 2, q.Pos - q.Width / 2, q.Pos + q.Width / 2)) say("two windows overlap;");
                }
            foreach (PlanDoor d in Doors)
            {
                if (d.A < 0 || d.A >= Rooms.Count) { say("a door has no room;"); continue; }
                if (d.B == -1) continue;
                if (d.B < 0 || d.B >= Rooms.Count) { say("a door leads nowhere;"); continue; }
                double from, to; bool alongJ;
                if (!Shared(Rooms[d.A], Rooms[d.B], out from, out to, out alongJ)) say("a door between rooms " + d.A + " and " + d.B + " that do not touch;");
                else if (d.At < from + 0.4 - 1e-6 || d.At > to - 0.4 + 1e-6) say("a door between rooms " + d.A + " and " + d.B + " is not in the shared wall;");
            }
            return string.Join(" ", bad.ToArray());
        }

        /// <summary>
        /// A block of flats as the first plan to build the others on: a stair and a lift in the middle of each floor, one flat on each side
        /// (hall, living room and kitchen to the front, bedroom to the side, bath to the back). Every floor has the same flats.
        /// </summary>
        public static BuildingPlan Block(int floors)
        {
            BuildingPlan p = new BuildingPlan();
            p.Name = "Block"; p.Floors = floors; p.Width = 14; p.Depth = 8;
            for (int f = 0; f < floors; f++)
            {
                int stair = p.AddRoom(f, PlanRoomKind.Stair, "Stairs", 6, 3, 8, 8, -1);
                int lift = p.AddRoom(f, PlanRoomKind.Lift, "Lift", 6, 0, 8, 3, -1);
                p.AddWindow(f, stair, PlanFace.PlusJ, 7, 1, false);
                for (int side = 0; side < 2; side++)
                {
                    bool left = side == 0;
                    Func<double, double> mirror = delegate(double i) { return left ? i : 14 - i; };
                    int unit = f * 2 + side;
                    // the rooms are written for the left flat; the right one is the same turned over (i becomes 14 - i)
                    Func<PlanRoomKind, string, double, double, double, double, int> room = delegate(PlanRoomKind kind, string name, double i0, double j0, double i1, double j1)
                    {
                        double a = mirror(i0), b = mirror(i1);
                        return p.AddRoom(f, kind, name, Math.Min(a, b), j0, Math.Max(a, b), j1, unit);
                    };
                    int living = room(PlanRoomKind.Living, "Living room", 0, 4, 4, 8);
                    int kitchen = room(PlanRoomKind.Kitchen, "Kitchen", 4, 4, 6, 8);
                    int bed = room(PlanRoomKind.Bedroom, "Bedroom", 0, 0, 3, 4);
                    int hall = room(PlanRoomKind.Hall, "Hall", 3, 2, 6, 4);
                    int bath = room(PlanRoomKind.Bath, "Bath", 3, 0, 6, 2);
                    PlanFace side0 = left ? PlanFace.MinusI : PlanFace.PlusI;
                    p.AddWindow(f, living, PlanFace.PlusJ, mirror(1.5), 1.2, true);
                    p.AddWindow(f, living, PlanFace.PlusJ, mirror(3.2), 0.8, false);
                    p.AddWindow(f, living, side0, 6, 1.2, false);
                    p.AddWindow(f, kitchen, PlanFace.PlusJ, mirror(5), 1.0, false);
                    p.AddWindow(f, bed, side0, 2, 1.2, false);
                    p.AddWindow(f, bed, PlanFace.MinusJ, mirror(1.5), 1.2, false);
                    p.AddDoor(f, hall, living, mirror(3.5), PlanFace.PlusJ);
                    p.AddDoor(f, hall, kitchen, mirror(5), PlanFace.PlusJ);
                    p.AddDoor(f, hall, bed, 3, PlanFace.PlusJ);
                    p.AddDoor(f, hall, bath, mirror(4.5), PlanFace.PlusJ);
                    p.AddDoor(f, hall, stair, 3.5, PlanFace.PlusJ);
                }
                p.AddDoor(f, stair, lift, 7, PlanFace.PlusJ);
            }
            return p;
        }

        /// <summary>
        /// A detached one-storey house for the gated sites: bedrooms and bath at the back, living room, kitchen and the hall with the front door at the front.
        /// The front door is in the +i wall, in the hall (a door to the outside, B = -1).
        /// </summary>
        public static BuildingPlan Villa()
        {
            BuildingPlan p = new BuildingPlan();
            p.Name = "Villa"; p.Floors = 1; p.Width = 10; p.Depth = 8;
            int bed1 = p.AddRoom(0, PlanRoomKind.Bedroom, "Bedroom", 0, 0, 3.5, 4, 0);
            int bed2 = p.AddRoom(0, PlanRoomKind.Bedroom, "Bedroom", 3.5, 0, 6.5, 4, 0);
            int bath = p.AddRoom(0, PlanRoomKind.Bath, "Bath", 6.5, 0, 10, 4, 0);
            int living = p.AddRoom(0, PlanRoomKind.Living, "Living room", 0, 4, 4.5, 8, 0);
            int kitchen = p.AddRoom(0, PlanRoomKind.Kitchen, "Kitchen", 4.5, 4, 7, 8, 0);
            int hall = p.AddRoom(0, PlanRoomKind.Hall, "Hall", 7, 4, 10, 8, 0);
            p.AddWindow(0, living, PlanFace.PlusJ, 1.2, 1.2, true);
            p.AddWindow(0, living, PlanFace.PlusJ, 3.4, 0.8, false);
            p.AddWindow(0, living, PlanFace.MinusI, 6, 1.2, false);
            p.AddWindow(0, kitchen, PlanFace.PlusJ, 5.75, 1.0, false);
            p.AddWindow(0, bed1, PlanFace.MinusJ, 1.5, 1.2, false);
            p.AddWindow(0, bed1, PlanFace.MinusI, 2, 1.2, false);
            p.AddWindow(0, bed2, PlanFace.MinusJ, 5, 1.2, false);
            p.AddWindow(0, bath, PlanFace.MinusJ, 8.2, 0.8, false);
            p.AddWindow(0, bath, PlanFace.PlusI, 2, 0.8, false);
            p.AddDoor(0, hall, kitchen, 6, PlanFace.PlusJ);
            p.AddDoor(0, kitchen, living, 6, PlanFace.PlusJ);
            p.AddDoor(0, hall, bath, 8.5, PlanFace.PlusJ);
            p.AddDoor(0, living, bed1, 2, PlanFace.PlusJ);
            p.AddDoor(0, kitchen, bed2, 5.5, PlanFace.PlusJ);
            p.AddDoor(0, bed1, bed2, 2, PlanFace.PlusJ);
            p.AddDoor(0, bath, bed2, 2, PlanFace.PlusJ);
            p.AddDoor(0, hall, -1, 6, PlanFace.PlusI);                 // the front door
            return p;
        }
    }
}
