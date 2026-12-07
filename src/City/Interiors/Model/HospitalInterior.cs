// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the hospital and hangs on its far walls (the numbers the painter knows).</summary>
    static class HospitalThing
    {
        public const int Partition = 1, Desk = 2, Chair = 3, Bed = 4, Trolley = 5, Couch = 6, Scanner = 7, Console = 8, Table = 9, Lamp = 10, Monitor = 11, Cabinet = 12, Counter = 13,
                         Shelf = 14, Plant = 15, Vending = 16, CafeTable = 17, LabBench = 18, Stairs = 20, Lift = 21, Sink = 22, Bench = 23, Screen = 24, Cart = 25, IvStand = 26, Dispenser = 27;
        public const int Window = 101, Chart = 102, Clock = 103, Cross = 104;
    }

    /// <summary>
    /// One floor of the city hospital, read from <see cref="HospitalPlan"/>: low walls between the rooms with a gap at every door of the plan, the windows of the plan in the two far
    /// walls, and the furniture each room needs. The ground floor has the front door (a gap in the near wall); the others are reached by the lift or the stair, which stand at the
    /// same place on every floor. Pure logic.
    /// </summary>
    static class HospitalInterior
    {
        public const double Wall = 14, Gap = 0.5;
        public const double LiftDoorI = 12.0, LiftDoorJ = 10.4;

        static RoomThing Add(Interior r, int kind, double i0, double j0, double i1, double j1, double h, int seed, bool solid)
        {
            RoomThing t = r.Add(kind, i0, j0, i1, j1, h); t.Seed = seed; t.Solid = solid; return t;
        }

        // a chair with a place on it; the seed says which way the back stands (the way somebody on it looks) and the colour
        static void Seat(Interior r, string group, double i, double j, double fromI, double fromJ, Heading face, int colour)
        {
            Add(r, HospitalThing.Chair, i - 0.2, j - 0.2, i + 0.2, j + 0.2, 7, (int)face + 4 * colour, false);
            r.Spot(group, i, j, fromI, fromJ, face, true);
        }

        static void Stand(Interior r, string group, double i, double j, Heading face) { r.Spot(group, i, j, i, j, face, false); }

        public static Interior Make(int floor)
        {
            BuildingPlan plan = HospitalPlan.Plan;
            Interior r = new Interior();
            r.Kind = InteriorKind.Hospital; r.Variant = floor; r.W = (int)HospitalPlan.W; r.D = (int)HospitalPlan.D;
            if (floor == 0) { r.DoorFrom = 14.5; r.DoorTo = 17.5; } else { r.DoorFrom = r.DoorTo = r.W; }
            List<int> mine = plan.RoomsOn(floor);

            // the low walls between the rooms, with a gap at each door of the plan
            for (int a = 0; a < mine.Count; a++)
                for (int b = a + 1; b < mine.Count; b++)
                {
                    double from, to; bool alongJ;
                    PlanRoom ra = plan.Rooms[mine[a]], rb = plan.Rooms[mine[b]];
                    if (!BuildingPlan.Shared(ra, rb, out from, out to, out alongJ)) continue;
                    List<double[]> gaps = new List<double[]>();
                    foreach (PlanDoor dr in plan.Doors)
                        if (dr.B >= 0 && ((dr.A == mine[a] && dr.B == mine[b]) || (dr.A == mine[b] && dr.B == mine[a]))) gaps.Add(new[] { dr.At - Gap, dr.At + Gap });
                    gaps.Sort(delegate(double[] x, double[] y) { return x[0].CompareTo(y[0]); });
                    double line = alongJ ? (Math.Abs(ra.I1 - rb.I0) < 1e-6 ? ra.I1 : ra.I0) : (Math.Abs(ra.J1 - rb.J0) < 1e-6 ? ra.J1 : ra.J0);
                    double at0 = from;
                    List<double[]> pieces = new List<double[]>();
                    foreach (double[] gap in gaps) { if (gap[0] > at0 + 0.05) pieces.Add(new[] { at0, Math.Min(gap[0], to) }); at0 = Math.Max(at0, gap[1]); }
                    if (to > at0 + 0.05) pieces.Add(new[] { at0, to });
                    foreach (double[] pc in pieces)
                    {
                        if (alongJ) Add(r, HospitalThing.Partition, line - 0.06, pc[0], line + 0.06, pc[1], Wall, 0, true);
                        else Add(r, HospitalThing.Partition, pc[0], line - 0.06, pc[1], line + 0.06, Wall, 0, true);
                    }
                }

            // the windows that look at the two far walls
            foreach (PlanWindow w in plan.Windows)
            {
                if (w.Floor != floor) continue;
                if (w.Face == PlanFace.MinusJ) r.Wall(HospitalThing.Window, true, w.Pos - w.Width / 2, w.Pos + w.Width / 2, 10, 36);
                else if (w.Face == PlanFace.MinusI) r.Wall(HospitalThing.Window, false, w.Pos - w.Width / 2, w.Pos + w.Width / 2, 10, 36);
            }

            foreach (int k in mine) Furnish(r, plan.Rooms[k], floor, k);
            Corridor(r, floor);
            return r;
        }

        // ---------- the corridor: benches where no door is, and the place to wait for the lift ----------

        static void Corridor(Interior r, int floor)
        {
            List<double> doors = new List<double>();
            foreach (PlanDoor d in HospitalPlan.Plan.Doors)
            {
                PlanRoom a = HospitalPlan.Plan.Rooms[d.A];
                if (d.B < 0 || a.Floor != floor) continue;
                if (HospitalPlan.Plan.Rooms[d.B].J0 >= HospitalPlan.CorrJ1 - 1e-6) doors.Add(d.At);                  // the doors in the south wall of the corridor
            }
            int n = 0;
            for (double x = 1.0; x + 2.2 < HospitalPlan.W - 0.5 && n < 4; x += 0.5)
            {
                bool clear = true;
                foreach (double d in doors) if (d > x - 1.0 && d < x + 3.2) clear = false;
                if (!clear) continue;
                Add(r, HospitalThing.Bench, x, 11.15, x + 2.2, 11.85, 9, n, true);
                r.Spot("bench", x + 0.6, 11.5, x + 0.6, 10.5, Heading.North, true);
                r.Spot("bench", x + 1.6, 11.5, x + 1.6, 10.5, Heading.North, true);
                n++; x += 4.5;
            }
            r.Spot("liftwait", LiftDoorI - 0.5, LiftDoorJ, LiftDoorI - 0.5, LiftDoorJ, Heading.North, false);
            r.Spot("liftwait", LiftDoorI + 0.5, LiftDoorJ, LiftDoorI + 0.5, LiftDoorJ, Heading.North, false);
            r.Spot("liftwait", LiftDoorI + 1.5, LiftDoorJ, LiftDoorI + 1.5, LiftDoorJ, Heading.North, false);
        }

        // ---------- the rooms ----------

        static void Furnish(Interior r, PlanRoom room, int floor, int index)
        {
            double i0 = room.I0, j0 = room.J0, i1 = room.I1, j1 = room.J1, ci = (i0 + i1) / 2;
            switch (room.Name)
            {
                case "Waiting room": Waiting(r, i0, j0, i1, j1); break;
                case "Radiology": Radiology(r, i0, j0, i1, j1); break;
                case "Emergency": Emergency(r, i0, j0, i1, j1); break;
                case "Pharmacy": Pharmacy(r, i0, j0, i1, j1); break;
                case "Reception": Reception(r, i0, j0, i1, j1); break;
                case "Cafeteria": Cafeteria(r, i0, j0, i1, j1); break;
                case "Operating theatre": Theatre(r, i0, j0, i1, j1); break;
                case "Intensive care": Intensive(r, i0, j0, i1, j1); break;
                case "Laboratory": Laboratory(r, i0, j0, i1, j1); break;
                case "Doctors' room": Doctors(r, i0, j0, i1, j1); break;
                case "Nurses' station": Station(r, i0, j0, i1, j1); break;
                case "Stairs":
                    {
                        RoomThing s = Add(r, HospitalThing.Stairs, i0 + 0.15, 4.0, i1 - 0.15, 8.8, 20, floor, true);
                        r.Portal(s, InteriorKind.Hospital, floor == 0 ? 1 : floor - 1);
                        break;
                    }
                case "Lift":
                    {
                        RoomThing l = Add(r, HospitalThing.Lift, i0 + 0.2, 5.4, i1 - 0.2, 8.8, 34, floor, true);
                        r.Portal(l, InteriorKind.Hospital, (floor + 1) % HospitalPlan.Floors);
                        break;
                    }
                default:
                    if (room.Name.StartsWith("Consulting")) Consulting(r, i0, j0, i1, j1);
                    else if (room.Name.StartsWith("Ward")) Ward(r, i0, j0, i1, j1);
                    break;
            }
        }

        static void Waiting(Interior r, double i0, double j0, double i1, double j1)
        {
            foreach (double j in new[] { 2.4, 4.6, 6.8 })
                foreach (double i in new[] { 1.4, 3.2, 5.0, 6.8 })
                    Seat(r, "wait", i, j, i, j + 1.1, Heading.North, (int)(i + j) % 3);
            Add(r, HospitalThing.Plant, 8.0, 0.4, 8.7, 1.1, 24, 0, true);
            Add(r, HospitalThing.Plant, 0.3, 8.0, 1.0, 8.7, 24, 1, true);
            r.Wall(HospitalThing.Chart, false, 1.4, 2.8, 16, 36).Seed = 0;
            r.Wall(HospitalThing.Chart, false, 6.0, 7.4, 16, 36).Seed = 2;
            r.Wall(HospitalThing.Clock, true, 4.0, 5.0, 28, 38);
        }

        static void Radiology(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Scanner, 15.4, 1.6, 18.6, 6.4, 34, 0, true);
            r.Spot("scan", 17.0, 3.6, 17.0, 6.9, Heading.North, false);
            Add(r, HospitalThing.Console, 19.6, 1.0, 21.6, 2.0, 16, 0, true);
            Stand(r, "tech", 20.6, 3.0, Heading.North);
            Add(r, HospitalThing.Cabinet, 13.3, 1.0, 14.0, 5.0, 30, 1, true);
            Add(r, HospitalThing.Plant, 21.0, 7.8, 21.7, 8.5, 24, 2, true);
            r.Wall(HospitalThing.Chart, true, 16.5, 17.7, 16, 34).Seed = 3;
        }

        static void Emergency(Interior r, double i0, double j0, double i1, double j1)
        {
            double[] beds = { 23.2, 25.4, 27.6, 29.8 };
            for (int k = 0; k < beds.Length; k++)
            {
                Add(r, HospitalThing.Trolley, beds[k], 0.15, beds[k] + 1.0, 2.15, 11, k, true);
                r.Spot("erbed", beds[k] + 0.5, 1.15, beds[k] + 0.5, 3.0, Heading.North, false);
                Add(r, HospitalThing.Monitor, beds[k] + 0.25, 0.12, beds[k] + 0.75, 0.5, 26, k, false);
                if (k < beds.Length - 1) Add(r, HospitalThing.Screen, beds[k] + 1.1, 0.4, beds[k] + 1.2, 2.4, 28, k, false);
            }
            foreach (double i in new[] { 24.4, 26.6, 28.8 }) Stand(r, "erwork", i, 3.1, Heading.North);
            Add(r, HospitalThing.Desk, 30.2, 5.4, 31.7, 6.3, 12, 0, true);
            Stand(r, "triagenurse", 30.9, 4.6, Heading.South);
            Stand(r, "triage", 30.9, 7.1, Heading.North);
            Add(r, HospitalThing.Cart, 22.4, 4.6, 23.2, 5.4, 14, 0, true);
            Add(r, HospitalThing.Cabinet, 22.3, 6.2, 23.0, 8.4, 30, 2, true);
            Stand(r, "orderly", 24.0, 7.6, Heading.North);
        }

        static void Pharmacy(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Counter, 1.6, 15.4, 8.4, 16.3, 15, 0, true);
            foreach (double i in new[] { 3.4, 6.2 }) { Stand(r, "pharm", i, 14.5, Heading.South); Stand(r, "pharmacist", i, 17.0, Heading.North); }
            Add(r, HospitalThing.Shelf, 1.6, 18.5, 8.4, 19.3, 34, 0, true);
            Add(r, HospitalThing.Shelf, 0.25, 13.0, 0.95, 18.0, 34, 1, true);
            Add(r, HospitalThing.Dispenser, 8.9, 13.0, 9.6, 14.0, 30, 0, true);
        }

        static void Reception(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Desk, 11.0, 15.0, 14.4, 16.0, 13, 0, true);
            Stand(r, "regstaff", 11.9, 14.3, Heading.South); Stand(r, "regstaff", 13.5, 14.3, Heading.South);
            Stand(r, "reg", 11.9, 16.9, Heading.North); Stand(r, "reg", 13.5, 16.9, Heading.North);
            Add(r, HospitalThing.Desk, 18.2, 15.0, 20.8, 16.0, 13, 1, true);
            Stand(r, "infostaff", 19.5, 14.3, Heading.South);
            Stand(r, "info", 19.5, 16.9, Heading.North);
            Add(r, HospitalThing.Plant, 10.4, 18.6, 11.1, 19.3, 24, 3, true);
            Add(r, HospitalThing.Plant, 20.9, 18.6, 21.6, 19.3, 24, 4, true);
            Add(r, HospitalThing.Plant, 10.4, 12.4, 11.0, 13.0, 24, 5, true);
            Add(r, HospitalThing.Plant, 21.2, 12.4, 21.8, 13.0, 24, 6, true);
        }

        static void Cafeteria(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Counter, 24.0, 18.5, 31.0, 19.3, 16, 1, true);
            Stand(r, "order", 25.6, 17.6, Heading.South); Stand(r, "order", 28.6, 17.6, Heading.South);
            Stand(r, "barista", 27.0, 19.8, Heading.North);
            double[] cols = { 24.4, 30.0 };
            foreach (double tj in new[] { 14.4, 16.2 })
                for (int k = 0; k < cols.Length; k++)
                {
                    double ti = cols[k];
                    Add(r, HospitalThing.CafeTable, ti - 0.4, tj - 0.4, ti + 0.4, tj + 0.4, 11, k, true);
                    Seat(r, "eat", ti - 0.8, tj, ti - 0.8, tj + 0.9, Heading.East, k);
                    Seat(r, "eat", ti + 0.8, tj, ti + 0.8, tj + 0.9, Heading.West, k);
                }
            Add(r, HospitalThing.Vending, 22.4, 12.7, 23.4, 13.5, 30, 0, true);
            Add(r, HospitalThing.Plant, 31.0, 12.6, 31.6, 13.2, 24, 7, true);
        }

        // a consulting room: a desk at the far end with the doctor behind it, a chair for the patient, a couch, a cabinet. The room is written from the far end (v, 0 at the desk).
        static void Consulting(Interior r, double i0, double j0, double i1, double j1)
        {
            bool north = j0 < 1e-6;                                          // a room of the north row: its door is in the south wall
            double ci = (i0 + i1) / 2;
            Func<double, double> J = delegate(double v) { return north ? j0 + v : j1 - v; };
            Heading toDesk = north ? Heading.North : Heading.South, awayFromDesk = north ? Heading.South : Heading.North;
            double dd = 1.0;
            RoomThing desk = Add(r, HospitalThing.Desk, ci - 0.8, Math.Min(J(dd), J(dd + 0.8)), ci + 0.8, Math.Max(J(dd), J(dd + 0.8)), 12, 0, true);
            Seat(r, "doc", ci, J(0.55), ci, J(0.55), awayFromDesk, 1);
            Seat(r, "exam", ci, J(2.5), ci, J(3.4), toDesk, 2);
            Add(r, HospitalThing.Monitor, ci - 0.3, Math.Min(J(dd + 0.2), J(dd + 0.6)), ci + 0.3, Math.Max(J(dd + 0.2), J(dd + 0.6)), 24, 0, false);
            double cw = i1 - i0;
            RoomThing couch = Add(r, HospitalThing.Couch, i0 + 0.2, Math.Min(J(4.2), J(6.2)), i0 + 1.1, Math.Max(J(4.2), J(6.2)), 10, 0, true);
            Add(r, HospitalThing.Cabinet, i1 - 0.65, Math.Min(J(6.0), J(7.8)), i1 - 0.1, Math.Max(J(6.0), J(7.8)), 30, 0, true);
            if (cw > 6) Add(r, HospitalThing.Sink, i1 - 1.8, Math.Min(J(0.2), J(0.8)), i1 - 0.9, Math.Max(J(0.2), J(0.8)), 16, 0, true);
            if (cw > 6) Add(r, HospitalThing.Plant, i0 + 0.3, Math.Min(J(7.2), J(7.9)), i0 + 0.95, Math.Max(J(7.2), J(7.9)), 24, 0, true);
        }

        static void Theatre(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Table, 16.95, 3.0, 18.05, 5.2, 12, 0, true);
            r.Spot("table", 17.5, 4.1, 17.5, 6.4, Heading.North, false);
            Add(r, HospitalThing.Lamp, 16.8, 3.4, 18.2, 4.8, 60, 0, false);
            Stand(r, "surgeon", 16.2, 3.5, Heading.East); Stand(r, "surgeon", 18.8, 3.5, Heading.West);
            Stand(r, "anaes", 17.5, 2.1, Heading.South); Stand(r, "scrub", 16.3, 5.3, Heading.East);
            Add(r, HospitalThing.Monitor, 19.3, 1.2, 20.1, 1.9, 34, 0, true);
            Add(r, HospitalThing.Cart, 19.4, 5.2, 20.2, 6.0, 14, 1, true);
            Add(r, HospitalThing.Cabinet, 13.3, 1.0, 14.0, 5.6, 30, 1, true);
            Add(r, HospitalThing.Cabinet, 21.1, 1.0, 21.8, 4.6, 30, 2, true);
            Add(r, HospitalThing.Sink, 13.3, 6.4, 14.0, 7.8, 16, 0, true);
        }

        static void Intensive(Interior r, double i0, double j0, double i1, double j1)
        {
            double[] beds = { 23.2, 25.4, 28.6, 30.8 };
            for (int k = 0; k < beds.Length; k++)
            {
                Add(r, HospitalThing.Bed, beds[k], 0.15, beds[k] + 1.0, 2.15, 11, k, true);
                r.Spot("icu", beds[k] + 0.5, 1.15, beds[k] + 0.5, 3.0, Heading.North, false);
                Add(r, HospitalThing.Monitor, beds[k] + 0.25, 0.12, beds[k] + 0.75, 0.5, 26, k, false);
                Add(r, HospitalThing.IvStand, beds[k] - 0.3, 1.0, beds[k] - 0.1, 1.2, 30, k, false);
                r.Spot("icuside", beds[k] - 0.5, 2.6, beds[k] - 0.5, 2.6, Heading.North, false);
            }
            Add(r, HospitalThing.Desk, 26.2, 5.2, 27.8, 6.0, 12, 0, true);
            Stand(r, "icunurse", 26.5, 6.7, Heading.North); Stand(r, "icunurse", 27.5, 6.7, Heading.North);
            Add(r, HospitalThing.Cabinet, 22.3, 6.4, 23.0, 8.6, 30, 3, true);
            Add(r, HospitalThing.Cabinet, 31.2, 6.4, 31.8, 8.6, 30, 4, true);
        }

        static void Laboratory(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.LabBench, 16.6, 13.8, 19.0, 14.8, 16, 0, true);
            Add(r, HospitalThing.LabBench, 21.0, 13.8, 23.4, 14.8, 16, 1, true);
            Add(r, HospitalThing.LabBench, 16.6, 18.3, 23.4, 19.3, 16, 2, true);
            Stand(r, "lab", 17.8, 15.5, Heading.North); Stand(r, "lab", 22.2, 15.5, Heading.North); Stand(r, "lab", 20.0, 17.6, Heading.South);
            Add(r, HospitalThing.Cabinet, 23.3, 16.0, 23.9, 18.0, 30, 5, true);
        }

        static void Doctors(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Desk, 26.2, 15.6, 29.8, 16.8, 12, 1, true);
            Seat(r, "dsit", 27.0, 15.0, 27.0, 14.3, Heading.South, 0); Seat(r, "dsit", 29.0, 15.0, 29.0, 14.3, Heading.South, 1);
            Seat(r, "dsit", 27.0, 17.4, 27.0, 18.1, Heading.North, 2); Seat(r, "dsit", 29.0, 17.4, 29.0, 18.1, Heading.North, 3);
            Add(r, HospitalThing.Cabinet, 31.2, 13.0, 31.8, 16.0, 30, 6, true);
            Add(r, HospitalThing.Couch, 24.4, 17.6, 25.3, 19.6, 10, 1, true);
            Add(r, HospitalThing.Plant, 24.3, 12.6, 24.9, 13.2, 24, 8, true);
        }

        static void Station(Interior r, double i0, double j0, double i1, double j1)
        {
            Add(r, HospitalThing.Desk, 11.4, 15.6, 14.6, 16.6, 12, 0, true);
            Add(r, HospitalThing.Desk, 17.4, 15.6, 20.6, 16.6, 12, 1, true);
            Seat(r, "nurses", 12.2, 17.3, 12.2, 17.9, Heading.North, 0); Seat(r, "nurses", 13.8, 17.3, 13.8, 17.9, Heading.North, 1);
            Seat(r, "nurses", 18.2, 17.3, 18.2, 17.9, Heading.North, 2); Seat(r, "nurses", 19.8, 17.3, 19.8, 17.9, Heading.North, 3);
            Add(r, HospitalThing.Cabinet, 10.3, 18.4, 21.5, 19.2, 30, 7, true);
            Add(r, HospitalThing.Cart, 10.4, 13.0, 11.2, 13.8, 14, 2, true);
            Add(r, HospitalThing.Plant, 21.0, 12.5, 21.6, 13.1, 24, 9, true);
        }

        // a ward: four beds with their heads at the far end, a chair beside each for a visitor, and a place at the foot for a nurse or a doctor on their round
        static void Ward(Interior r, double i0, double j0, double i1, double j1)
        {
            bool north = j0 < 1e-6;
            double ci = (i0 + i1) / 2, span = i1 - i0;
            double[] at;
            if (span > 9.5) at = new[] { i0 + 0.9, i0 + 2.7, i1 - 3.9, i1 - 2.1 };
            else if (span > 8.5) at = new[] { i0 + 0.9, i0 + 2.6, i1 - 3.6, i1 - 1.9 };
            else at = new[] { i0 + 0.9, i0 + 2.6, i1 - 3.6, i1 - 1.9 };
            if (!north && Math.Abs(ci - 5.0) < 0.1) at = new[] { i0 + 0.9, i0 + 2.7, i1 - 3.6, i1 - 1.9 };
            for (int k = 0; k < at.Length; k++)
            {
                double bi = at[k];
                double bj = j0 + 0.15;                                         // the heads of the beds are at the north end, the way a lying person is drawn
                Add(r, HospitalThing.Bed, bi, bj, bi + 1.0, bj + 2.0, 11, k, true);
                r.Spot("ward", bi + 0.5, bj + 1.0, bi + 0.5, bj + 2.9, Heading.North, false);
                Add(r, HospitalThing.Monitor, bi + 0.25, bj - 0.03, bi + 0.75, bj + 0.35, 26, k, false);
                Seat(r, "visit", bi + 1.45, bj + 1.1, bi + 1.45, bj + 2.9, Heading.West, k % 3);
                Stand(r, "bedfoot", bi + 0.5, bj + 2.8, Heading.North);
                if (k % 2 == 0) Add(r, HospitalThing.IvStand, bi - 0.3, bj + 0.9, bi - 0.1, bj + 1.1, 30, k, false);
            }
            if (north) Add(r, HospitalThing.Cabinet, i1 - 0.65, j1 - 2.4, i1 - 0.1, j1 - 0.4, 30, 8, true);
        }
    }
}
