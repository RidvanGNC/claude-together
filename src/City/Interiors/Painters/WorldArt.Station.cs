// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The railway station inside: a stone hall with a yellow guide line to the turnstiles, a departure board that follows the trains, pits where the stairs go down; below, the
    // island platform between two tracks with its yellow lines, lit tunnel mouths, moving stairs, glass lifts and the trains. The nearer train is cut open so that the platform
    // stays in view. The furniture is in WorldArt.StationThings.cs.
    static partial class WorldArt
    {
        sealed class StationStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return r.Variant == 0 ? Ramp.Cream : Ramp.White; }
            public override Ramp Panel(Interior r) { return r.Variant == 0 ? Ramp.Stone : Ramp.Sea; }
            public override Ramp Rail(Interior r) { return r.Variant == 0 ? Ramp.Wood : Ramp.Steel; }
            public override void Floor(Iso g, Interior r) { if (r.Variant == 0) StationHallFloor(g, r); else StationPlatformFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { StationWallThing(g, r.Variant, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { StationLive(p, g, (StationFloor)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return StationMoving(items, g, (StationFloor)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeStationThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case StationFloor.Clerk: case StationFloor.Info: return Casting.Staff;
                    case StationFloor.Guard: return Casting.Guard;
                    case StationFloor.Barista: return Casting.Waiter;
                    case StationFloor.Seller: return Casting.Assistant;
                    case StationFloor.Attendant: return Casting.Mechanic;
                    default: return 0;
                }
            }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if (q.State == "ride" || q.State == "landing") { frame = 0; return PoseKind.Stand; }          // carried by the moving stair
                return base.Doing(q, ms, out frame);
            }
        }

        // ---------- the floors ----------

        static void StationHallFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Cream, 3), C(Ramp.Cream, 2), C(Ramp.Stone, 2));
            Squares(g, 0, 0, r.W, StationInterior.GateJ, 1.0, C(Ramp.Stone, 3), C(Ramp.Concrete, 3), C(Ramp.Stone, 2));       // the paid side
            g.Top(0, StationInterior.GateJ - 0.35, 0, r.W, 0.7, C(Ramp.Slate, 2));
            // the guide line for the blind, from the door to the wide turnstile
            g.Top(14.85, StationInterior.GateJ + 0.35, 0, 0.3, r.D - StationInterior.GateJ - 1.2, C(Ramp.Yellow, 2));
            for (double j = StationInterior.GateJ + 0.5; j < r.D - 1.1; j += 0.3) g.Top(14.92, j, 0, 0.16, 0.1, C(Ramp.Yellow, 1));
            g.Top(14.4, r.D - 0.9, 0, 1.2, 0.2, C(Ramp.Yellow, 2));
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(r.DoorFrom, r.D - 0.7, 0, doorW, 0.7, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.58, 0, doorW - 0.3, 0.45, C(Ramp.Blue, 1));
            // a border round the head of the way down
            g.Top(6.9, StationInterior.PitJ, 0, 16.2, 0.28, C(Ramp.Slate, 1));
            for (double i = 7.2; i < 22.8; i += 0.45) g.Top(i, StationInterior.PitJ + 0.06, 0, 0.22, 0.14, C(Ramp.Yellow, 2));
        }

        static void StationPlatformFloor(Iso g, Interior r)
        {
            Squares(g, 0, StationInterior.TrackAJ1, r.W, StationInterior.TrackBJ0 - StationInterior.TrackAJ1, 1.0, C(Ramp.Concrete, 3), C(Ramp.Concrete, 2), C(Ramp.Concrete, 1));
            g.Top(0, 0, 0, r.W, StationInterior.TrackAJ0, C(Ramp.Slate, 1));
            g.Top(0, StationInterior.TrackBJ1, 0, r.W, r.D - StationInterior.TrackBJ1, C(Ramp.Slate, 1));
            foreach (double[] bed in new[] { new[] { StationInterior.TrackAJ0, StationInterior.TrackAJ1 }, new[] { StationInterior.TrackBJ0, StationInterior.TrackBJ1 } })
            {
                g.Top(0, bed[0], 0, r.W, bed[1] - bed[0], C(Ramp.Dark, 1));
                for (double i = 0.2; i < r.W - 0.2; i += 0.35)
                    for (int k = 0; k < 4; k++) g.Top(i + (City.Hash((int)(i * 20), k, 77) % 10) / 60.0, bed[0] + 0.2 + k * 0.75, 0, 0.08, 0.06, C(Ramp.Stone, 0));       // ballast
                double mid = (bed[0] + bed[1]) / 2;
                for (double i = 0.15; i < r.W - 0.3; i += 0.7) g.Top(i, mid - 1.0, 0, 0.28, 2.0, C(Ramp.Wood, 0));              // sleepers
                foreach (double rail in new[] { mid - 0.68, mid + 0.6 }) { g.Top(0, rail, 1, r.W, 0.1, C(Ramp.Steel, 3)); g.Top(0, rail + 0.1, 0, r.W, 0.05, C(Ramp.Steel, 0)); }
            }
            foreach (double[] edge in new[] { new[] { StationInterior.TrackAJ1, 1.0 }, new[] { StationInterior.TrackBJ0, -1.0 } })
            {
                double e = edge[0], s = edge[1];
                g.Top(0, s > 0 ? e : e - 0.18, 0, r.W, 0.18, C(Ramp.White, 3));                          // the lip of the platform
                double line = s > 0 ? e + 0.55 : e - 0.85;
                g.Top(0, line, 0, r.W, 0.3, C(Ramp.Yellow, 2));                                           // the line one waits behind
                for (double i = 0.15; i < r.W; i += 0.28) g.Top(i, line + 0.1, 0, 0.1, 0.1, C(Ramp.Yellow, 0));
            }
        }

        // ---------- the far walls ----------

        static void StationWallThing(Iso g, int floor, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double m = (w.A + w.B) / 2;
            switch (w.Kind)
            {
                case RailWall.LiftDoor:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 6, C(Ramp.Steel, 1));
                    quad(w.A, m - 0.03, 0, w.Z1, C(Ramp.Steel, 3)); quad(m + 0.03, w.B, 0, w.Z1, C(Ramp.Steel, 2));
                    quad(m - 0.2, m + 0.2, w.Z1 + 1, w.Z1 + 5, 0x14101C); quad(m - 0.05, m + 0.05, w.Z1 + 2, w.Z1 + 4, Pal.NeonGreen);
                    quad(w.B + 0.14, w.B + 0.3, 14, 20, C(Ramp.Dark, 1));
                    break;
                case RailWall.StairSign:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Blue, 0)); quad(w.A + 0.1, w.B - 0.1, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.Blue, 1));
                    OnWall(g, w, Loc.T("PLATFORMS 1 - 2"), 18, 5, C(Ramp.White, 3), 2);
                    for (int k = 0; k < 2; k++)
                    {
                        double a = k == 0 ? w.A + 0.4 : w.B - 0.8;
                        g.Poly(C(Ramp.Yellow, 3), OnFar(g, w, a, w.Z0 + 9), OnFar(g, w, a + 0.4, w.Z0 + 9), OnFar(g, w, a + 0.2, w.Z0 + 3));       // an arrow down
                        quad(a + 0.13, a + 0.27, w.Z0 + 9, w.Z0 + 14, C(Ramp.Yellow, 3));
                    }
                    break;
                case RailWall.Departures:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 0)); quad(w.A, w.B, w.Z0, w.Z1, 0x101820);
                    quad(w.A, w.B, w.Z1 - 6, w.Z1, C(Ramp.Blue, 0));
                    break;
                case RailWall.WcDoor:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 2, C(Ramp.Steel, 2)); quad(w.A, w.B, 0, w.Z1, C(Ramp.Blue, 1));
                    quad(w.B - 0.3, w.B - 0.16, 16, 22, C(Ramp.Steel, 3));
                    OnWall(g, w, "WC", 8, 6, C(Ramp.White, 3), 2);
                    break;
                case RailWall.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, m, (w.Z0 + w.Z1) / 2, 8.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, m, (w.Z0 + w.Z1) / 2, 7.0));
                    break;
                case RailWall.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    for (double a = w.A + 0.85; a < w.B - 0.2; a += 0.85) quad(a - 0.03, a + 0.03, w.Z0, w.Z1, C(Ramp.Steel, 1));
                    quad(w.A, w.B, w.Z0 + 14, w.Z0 + 15.5, C(Ramp.Steel, 1));
                    break;
                case RailWall.Poster:
                    {
                        Ramp back = new[] { Ramp.Orange, Ramp.Green, Ramp.Blue, Ramp.Red }[w.Seed % 4];
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(back, 2));
                        g.Poly(C(Ramp.Yellow, 3), Round(g, w, w.A + 0.6, w.Z1 - 7, 4.0));                       // a sun over a hill or a sea
                        quad(w.A, w.B, w.Z0, w.Z0 + 8, C(w.Seed % 2 == 0 ? Ramp.Grass : Ramp.Sea, 2));
                        for (double a = w.A + 1.3; a < w.B - 0.2; a += 0.3) quad(a, a + 0.2, w.Z0 + 8, w.Z0 + 10 + (City.Hash((int)(a * 10), w.Seed, 3) % 7), C(Ramp.Slate, 2));
                        quad(w.A + 0.2, w.B - 0.2, w.Z0 + 2, w.Z0 + 4, C(Ramp.White, 3));
                        break;
                    }
                case RailWall.TrackSign:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Blue, 1)); quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1, w.Z1 - 1, C(Ramp.Blue, 2));
                    OnWall(g, w, "1", 12, 5, C(Ramp.White, 3), 2);
                    break;
                case RailWall.Tunnel:
                    quad(w.A - 0.25, w.B + 0.25, 0, w.Z1 + 4, C(Ramp.Concrete, 1)); quad(w.A, w.B, 0, w.Z1, 0x0A0A10);
                    quad(w.A + 0.4, w.B - 0.4, 0, w.Z1 - 10, 0x050508);
                    for (double a = w.A + 0.5; a < w.B - 0.3; a += 1.0) g.Poly(0xC8A040, Round(g, w, a, w.Z1 - 5, 1.2));
                    quad(w.B + 0.02, w.B + 0.18, 24, 30, C(w.Seed == 0 ? Ramp.Green : Ramp.Red, 2));            // the signal beside the mouth
                    break;
            }
        }

        // ---------- what moves on the walls ----------

        static void StationLive(Px p, Iso g, StationFloor floor, AnimFrame f)
        {
            Interior r = floor.Room;
            List<StationRow> rows = StationShow.Board(floor.Station.Time, f.Hour, 3);
            foreach (WallThing w in r.Walls)
            {
                if (w.Kind == RailWall.Departures)
                {
                    OnWall(g, w, Loc.T("DEPARTURES"), 6, 1, C(Ramp.White, 3), 1);
                    if (rows.Count == 0) OnWall(g, w, Loc.T("NO TRAINS NOW"), 8, 9, Pal.NeonYellow, 1);
                    for (int k = 0; k < rows.Count; k++)
                    {
                        StationRow row = rows[k];
                        int rgb = row.Boarding && f.Ms % 800 < 520 ? Pal.NeonGreen : Pal.NeonYellow;
                        OnWall(g, w, StationShow.Clock(f.Hour, row.Wait) + "  " + (row.Track + 1) + "  " + Loc.T(StationShow.Places[row.Destination]), 6, 8 + k * 6, rgb, 1);
                    }
                }
                else if (w.Kind == RailWall.Clock)
                {
                    double m = (w.A + w.B) / 2, mid = (w.Z0 + w.Z1) / 2, hour = f.Hour % 12, minute = (f.Hour * 60) % 60;
                    Point c = OnFar(g, w, m, mid);
                    double ha = hour * Math.PI / 6, ma = minute * Math.PI / 30;
                    Point hp = OnFar(g, w, m + Math.Sin(ha) * (w.North ? 3.5 : -3.5) / 24.0, mid + Math.Cos(ha) * 3.5), mp = OnFar(g, w, m + Math.Sin(ma) * (w.North ? 5.5 : -5.5) / 24.0, mid + Math.Cos(ma) * 5.5);
                    g.Line(c.X, c.Y, hp.X, hp.Y, 0x14141C, 2);
                    g.Line(c.X, c.Y, mp.X, mp.Y, 0x14141C, 1);
                }
            }
        }

        // ---------- what moves among the people ----------

        static bool StationMoving(List<Item> items, Iso g, StationFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            switch (t.Kind)
            {
                case RailThing.Track: StationTrainItems(items, g, floor, t.Seed, f); return true;
                case RailThing.EscDown:
                case RailThing.EscUp:
                case RailThing.Stair:
                    if (floor.Level == 0) StationPit(items, g, t, f); else StationRun(items, g, t, f);
                    return true;
                case RailThing.LiftShaft: StationLift(items, g, floor, t, box, f); return true;
                case RailThing.GatePost: StationGate(items, g, floor, t, box, f); return true;
                case RailThing.Board: StationHanging(items, g, floor, t, box, f); return true;
            }
            return false;
        }

        // a pit in the floor of the hall: the steps going down towards the far wall, glass at the sides; everybody on them is drawn over the steps
        static void StationPit(List<Item> items, Iso g, RoomThing t, AnimFrame f)
        {
            bool stair = t.Kind == RailThing.Stair, up = t.Kind == RailThing.EscUp;
            double i0 = t.I0 + (stair ? 0.1 : 0.15), i1 = t.I1 - (stair ? 0.1 : 0.15), j1 = StationInterior.PitJ, j0 = 0.25, deep = StationInterior.Deep;
            RoomThing tt = t;
            items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, -34, -28), g.X(t.I0, t.J1) - 4, g.Y(t.I0, t.J0, 30), g.X(t.I1, t.J0) + 4, g.Y(t.I1, t.J1, 0) + 6, delegate(Px p)
            {
                g.Poly(C(Ramp.Dark, 0), g.Pt(i0, 0, 0), g.Pt(i1, 0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
                int face = C(Ramp.Steel, 0), tread = stair ? C(Ramp.Stone, 2) : C(Ramp.Steel, 2), nose = stair ? C(Ramp.Stone, 3) : C(Ramp.Yellow, 2);
                const int steps = 9;
                double step = (j1 - j0) / steps, phase = stair ? 0 : (f.Ms % 700) / 700.0;
                if (up) phase = -phase;
                g.Poly(face, g.Pt(i0, j0, -deep), g.Pt(i1, j0, -deep), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
                for (int k = stair ? 0 : -1; k <= steps; k++)
                {
                    double at = k + (phase % 1 + 1) % 1, a = j1 - at * step, b = a - step * 0.55;
                    if (a > j1) a = j1; if (b < j0) b = j0; if (b >= a) continue;
                    double za = -deep * (j1 - a) / (j1 - j0), zb = -deep * (j1 - b) / (j1 - j0);
                    int shade = k < steps / 2 ? 0 : 1;
                    g.Poly(shade == 0 ? tread : C(stair ? Ramp.Stone : Ramp.Steel, 1), g.Pt(i0 + 0.06, a, za), g.Pt(i1 - 0.06, a, za), g.Pt(i1 - 0.06, b, zb), g.Pt(i0 + 0.06, b, zb));
                    g.Line(g.X(i0 + 0.06, a), g.Y(i0 + 0.06, a, za), g.X(i1 - 0.06, a), g.Y(i1 - 0.06, a, za), nose, 1);
                }
                if (stair)
                {
                    double mid = (i0 + i1) / 2;
                    g.Line(g.X(mid, j1), g.Y(mid, j1, 9), g.X(mid, j0), g.Y(mid, j0, 9 - deep), C(Ramp.Steel, 3), 2);
                    for (int k = 0; k <= 3; k++) { double j = j1 - (j1 - j0) * k / 3, z = -deep * k / 3.0; g.Line(g.X(mid, j), g.Y(mid, j, z), g.X(mid, j), g.Y(mid, j, z + 9), C(Ramp.Steel, 2), 1); }
                }
                else
                {
                    // an arrow at the head: down is for going away, up for coming
                    Point a = g.Pt((i0 + i1) / 2, j1 + 0.14, 0);
                    p.R(a.X - 2, a.Y - 3, 5, 5, 0x14101C);
                    p.R(a.X, a.Y - 2, 1, 3, up ? Pal.NeonYellow : Pal.NeonGreen); p.R(a.X - 1, up ? a.Y - 2 + 1 : a.Y - 1, 3, 1, up ? Pal.NeonYellow : Pal.NeonGreen);
                }
            }));
            // the glass at both sides: the far one behind those on the steps, the near one in front of them
            foreach (double side in new[] { i0, i1 })
            {
                double s = side;
                items.Add(MkBox(g, ItemKind.Prop, new Box3(s - 0.04, s + 0.04, 0.2, j1, 0, 12), delegate(Px p)
                {
                    Glaze(p.G, C(Ramp.Glass, 3), 56, g.Pt(s, 0.2, 11), g.Pt(s, j1, 11), g.Pt(s, j1, 1), g.Pt(s, 0.2, 1));
                    g.Line(g.X(s, 0.2), g.Y(s, 0.2, 11), g.X(s, j1), g.Y(s, j1, 11), C(Ramp.Dark, 1), 2);
                    g.Line(g.X(s, j1), g.Y(s, j1, 0), g.X(s, j1), g.Y(s, j1, 11), C(Ramp.Steel, 2), 2);
                }));
            }
        }

        // a stair or moving stair on the platforms: it climbs to the left wall, in slices so that those on it stand on it
        static void StationRun(List<Item> items, Iso g, RoomThing t, AnimFrame f)
        {
            bool stair = t.Kind == RailThing.Stair, up = t.Kind == RailThing.EscUp;
            const int slices = 8;
            double wide = StationInterior.RunI / slices, deep = StationInterior.Deep, j0 = t.J0 + 0.06, j1 = t.J1 - 0.06;
            for (int k = 0; k < slices; k++)
            {
                double a = k * wide, b = a + wide, high = deep * (StationInterior.RunI - a) / StationInterior.RunI, low = deep * (StationInterior.RunI - b) / StationInterior.RunI;
                int index = k;
                items.Add(Mk(ItemKind.Prop, new Box3(a, b, t.J0, t.J1, 0, Math.Max(0.4, low - 0.3)), g.X(a, t.J1) - 2, g.Y(a, t.J0, high + 14), g.X(b, t.J0) + 2, g.Y(b, t.J1, 0) + 2, delegate(Px p)
                {
                    // the side under the steps, then the treads
                    g.Poly(C(stair ? Ramp.Concrete : Ramp.Steel, 0), g.Pt(a, j1, high), g.Pt(b, j1, low), g.Pt(b, j1, 0), g.Pt(a, j1, 0));
                    if (index == slices - 1) g.Poly(C(Ramp.Steel, 1), g.Pt(b, j0, low), g.Pt(b, j1, low), g.Pt(b, j1, 0), g.Pt(b, j0, 0));
                    g.Poly(C(stair ? Ramp.Stone : Ramp.Steel, stair ? 2 : 1), g.Pt(a, j0, high), g.Pt(b, j0, low), g.Pt(b, j1, low), g.Pt(a, j1, high));
                    double phase = stair ? 0 : (f.Ms % 500) / 500.0;
                    if (!up) phase = 1 - phase;
                    for (int n = 0; n < 2; n++)
                    {
                        double u = b - ((phase + n) % 2.0) * wide / 2;
                        double z = deep * (StationInterior.RunI - u) / StationInterior.RunI;
                        g.Line(g.X(u, j0), g.Y(u, j0, z), g.X(u, j1), g.Y(u, j1, z), C(stair ? Ramp.Stone : Ramp.Yellow, stair ? 3 : 2), 1);
                    }
                }));
            }
            foreach (double side in new[] { j0, j1 })
            {
                double s = side;
                items.Add(MkBox(g, ItemKind.Prop, new Box3(0, StationInterior.RunI, s - 0.03, s + 0.03, 0, deep + 11), delegate(Px p)
                {
                    if (!stair) Glaze(p.G, C(Ramp.Glass, 3), 40, g.Pt(0, s, deep + 10), g.Pt(StationInterior.RunI, s, 10), g.Pt(StationInterior.RunI, s, 2), g.Pt(0, s, deep + 2));
                    g.Line(g.X(0, s), g.Y(0, s, deep + 10), g.X(StationInterior.RunI, s), g.Y(StationInterior.RunI, s, 10), C(Ramp.Dark, 1), 2);
                    g.Line(g.X(StationInterior.RunI, s), g.Y(StationInterior.RunI, s, 0), g.X(StationInterior.RunI, s), g.Y(StationInterior.RunI, s, 10), C(Ramp.Steel, 2), 2);
                }));
            }
        }

        // a glass lift shaft on the platforms
        static void StationLift(List<Item> items, Iso g, StationFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            bool open = StationShow.LiftOpen(t.Seed, floor.Station.Time);
            items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
            {
                double i0 = t.I0, i1 = t.I1, j0 = t.J0, j1 = t.J1, high = t.Z1, mid = (i0 + i1) / 2;
                g.Top(i0, j0, 0.5, i1 - i0, j1 - j0, C(Ramp.Dark, 1));
                Glaze(p.G, C(Ramp.Glass, 2), 80, g.Pt(i0, j0, high), g.Pt(i1, j0, high), g.Pt(i1, j0, 0), g.Pt(i0, j0, 0));
                Glaze(p.G, C(Ramp.Glass, 1), 80, g.Pt(i0, j0, high), g.Pt(i0, j1, high), g.Pt(i0, j1, 0), g.Pt(i0, j0, 0));
                if (open)
                {
                    g.Poly(0xE8DCB8, g.Pt(i0 + 0.12, j0 + 0.12, 28), g.Pt(i1 - 0.12, j0 + 0.12, 28), g.Pt(i1 - 0.12, j0 + 0.12, 1), g.Pt(i0 + 0.12, j0 + 0.12, 1));
                    g.Top(i0 + 0.12, j0 + 0.12, 1, i1 - i0 - 0.24, j1 - j0 - 0.24, C(Ramp.Slate, 2));
                }
                double gap = open ? 0.42 : 0.02;
                Glaze(p.G, C(Ramp.Glass, 3), 60, g.Pt(i0, j1, 30), g.Pt(mid - gap, j1, 30), g.Pt(mid - gap, j1, 1), g.Pt(i0, j1, 1));
                Glaze(p.G, C(Ramp.Glass, 3), 60, g.Pt(mid + gap, j1, 30), g.Pt(i1, j1, 30), g.Pt(i1, j1, 1), g.Pt(mid + gap, j1, 1));
                Glaze(p.G, C(Ramp.Glass, 3), 36, g.Pt(i1, j0, high), g.Pt(i1, j1, high), g.Pt(i1, j1, 0), g.Pt(i1, j0, 0));
                foreach (double s in new[] { mid - gap, mid + gap }) g.Line(g.X(s, j1), g.Y(s, j1, 0), g.X(s, j1), g.Y(s, j1, 30), C(Ramp.Steel, 2), 1);
                foreach (double[] post in new[] { new[] { i0, j0 }, new[] { i1, j0 }, new[] { i0, j1 }, new[] { i1, j1 } }) g.Line(g.X(post[0], post[1]), g.Y(post[0], post[1], 0), g.X(post[0], post[1]), g.Y(post[0], post[1], high), C(Ramp.Steel, 3), 2);
                g.Box(i0, j0, high, i1 - i0, j1 - j0, 3, Ramp.Steel);
                Point sign = g.Pt(mid, j1, 36);
                p.R(sign.X - 3, sign.Y - 3, 7, 6, 0x14101C); p.R(sign.X - 1, sign.Y - 1, 3, 2, open ? Pal.NeonGreen : Pal.NeonYellow);
            }));
        }

        // a post of a turnstile; its glass flap swings shut across the way when nobody is passing
        static void StationGate(List<Item> items, Iso g, StationFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            double cj = StationInterior.GateJ, ci = (t.I0 + t.I1) / 2, middle = ci;
            foreach (double gate in StationInterior.GateI) if (Math.Abs(gate - ci) < 1.0) middle = gate;
            bool leftPost = ci < middle;
            double reach = Math.Abs(middle - ci) - 0.08;
            bool open = floor.People.Exists(delegate(RoomPerson q) { return Math.Abs(q.I - middle) < 0.65 && Math.Abs(q.J - cj) < 0.9; });
            Sprite s = RoomSprite("stgate", delegate { return MakeStationThing(t); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                Point light = g.Pt(ci, t.J1 - 0.1, 15);
                p.R(light.X - 1, light.Y - 1, 3, 2, open ? Pal.NeonGreen : 0xE04038);
            }));
            double from = leftPost ? t.I1 : t.I0, to = leftPost ? from + (open ? 0.08 : reach) : from - (open ? 0.08 : reach);
            double a = Math.Min(from, to), b = Math.Max(from, to);
            items.Add(MkBox(g, ItemKind.Prop, new Box3(a, b, cj - 0.03, cj + 0.03, 4, 13), delegate(Px p)
            {
                Glaze(p.G, C(Ramp.Glass, 3), 130, g.Pt(a, cj, 13), g.Pt(b, cj, 13), g.Pt(b, cj, 5), g.Pt(a, cj, 5));
                g.Line(g.X(a, cj), g.Y(a, cj, 13), g.X(b, cj), g.Y(b, cj, 13), C(Ramp.Steel, 3), 1);
            }));
        }

        // a screen on a post: where the next train of each track goes and when
        static void StationHanging(List<Item> items, Iso g, StationFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
            {
                double ci = (t.I0 + t.I1) / 2, cj = (t.J0 + t.J1) / 2;
                g.Box(t.I0, t.J0 + 0.18, 0, t.I1 - t.I0, t.J1 - t.J0 - 0.36, 36, Ramp.Steel);
                List<StationRow> rows = StationShow.Board(floor.Station.Time, f.Hour, 6);
                string[] line = new string[2];
                for (int track = 0; track < 2; track++)
                    foreach (StationRow row in rows)
                        if (row.Track == track)
                        {
                            line[track] = (track + 1) + " " + Loc.T(StationShow.Places[row.Destination]) + " " + (row.Boarding ? Loc.T("NOW") : ((int)(row.Wait / 20) + 1) + "'");
                            break;
                        }
                int w = 12;
                foreach (string l in line) if (l != null) w = Math.Max(w, PixelFont.Width(l) + 6);
                Point at = g.Pt(ci, cj, 44);
                p.R(at.X - w / 2 - 1, at.Y - 9, w + 2, 17, C(Ramp.Steel, 0));
                p.R(at.X - w / 2, at.Y - 8, w, 15, 0x101820);
                for (int track = 0; track < 2; track++)
                    if (line[track] != null) PixelFont.Draw(p, line[track], at.X - w / 2 + 3, at.Y - 6 + track * 7, Pal.NeonYellow);
            }));
        }

        // ---------- the trains ----------

        static void StationTrainItems(List<Item> items, Iso g, StationFloor floor, int track, AnimFrame f)
        {
            StationTrain train = floor.Station.Train(track);
            if (!train.Here) return;
            bool far = track == 0;
            double j0 = (far ? StationInterior.TrackAJ0 : StationInterior.TrackBJ0) + 0.45, j1 = j0 + 2.55, width = floor.Room.W;
            for (int car = 0; car < StationShow.Cars; car++)
            {
                double from = train.I + car * (StationShow.CarLen + StationShow.CarGap), to = from + StationShow.CarLen;
                double a = Math.Max(0.02, from), b = Math.Min(width - 0.02, to);
                if (b - a < 0.15) continue;
                bool head = far ? car == 0 : car == StationShow.Cars - 1;
                int number = car;
                if (far) FarCar(items, g, a, b, from, j0, j1, train.Doors, head, number);
                else NearCar(items, g, a, b, from, to, j0, j1, train.Doors, head, number);
            }
        }

        // a car at the far track: seen whole, its doors towards the platform
        static void FarCar(List<Item> items, Iso g, double a, double b, double from, double j0, double j1, double doors, bool head, int car)
        {
            items.Add(Mk(ItemKind.Prop, new Box3(a, b, j0, j1, 2, 38), g.X(a, j1) - 2, g.Y(a, j0, 42), g.X(b, j0) + 2, g.Y(b, j1, 0) + 4, delegate(Px p)
            {
                Action<double, double, double, double, int> side = delegate(double s0, double s1, double z0, double z1, int rgb)
                {
                    s0 = Math.Max(a, s0); s1 = Math.Min(b, s1);
                    if (s1 > s0) g.Poly(rgb, g.Pt(s0, j1, z1), g.Pt(s1, j1, z1), g.Pt(s1, j1, z0), g.Pt(s0, j1, z0));
                };
                side(a, b, 3, 8, C(Ramp.Dark, 2));
                side(a, b, 8, 34, C(Ramp.White, 3));
                side(a, b, 12, 15, C(Ramp.Sea, 2)); side(a, b, 15, 16, C(Ramp.Red, 2));
                for (double w = 0.35; w < StationShow.CarLen - 0.4; w += 0.78)
                {
                    if ((w > 0.85 && w < 2.2) || (w > 3.85 && w < 5.2)) continue;
                    side(from + w, from + w + 0.6, 19, 29, Pal.Night ? 0xF2DCA0 : C(Ramp.Glass, 1));
                    if (City.Hash((int)(w * 10), car, 41) % 3 != 0) side(from + w + 0.2, from + w + 0.38, 19, 25, C(Ramp.Slate, 0));        // somebody at the window
                }
                foreach (double d in new[] { 1.7, 4.7 })
                {
                    double slide = doors * 0.52;
                    side(from + d - 0.55, from + d + 0.55, 8, 31, Pal.Night || doors > 0 ? 0xF2E8C8 : C(Ramp.Slate, 1));
                    side(from + d - 0.55 - slide, from + d - slide, 8, 31, C(Ramp.Red, 2));
                    side(from + d + slide, from + d + 0.55 + slide, 8, 31, C(Ramp.Red, 1));
                    side(from + d - 0.42 - slide, from + d - 0.1 - slide, 18, 28, C(Ramp.Glass, 2));
                    side(from + d + 0.1 + slide, from + d + 0.42 + slide, 18, 28, C(Ramp.Glass, 1));
                }
                g.Poly(C(Ramp.Steel, 2), g.Pt(b, j0, 34), g.Pt(b, j1, 34), g.Pt(b, j1, 3), g.Pt(b, j0, 3));                        // the end
                g.Poly(C(Ramp.Glass, 1), g.Pt(b, j0 + 0.4, 30), g.Pt(b, j1 - 0.4, 30), g.Pt(b, j1 - 0.4, 19), g.Pt(b, j0 + 0.4, 19));
                g.Top(a, j0, 34, b - a, j1 - j0, C(Ramp.Steel, 3));
                g.Top(a + 0.2, j0 + 0.5, 37, Math.Max(0, b - a - 0.4), j1 - j0 - 1.0, C(Ramp.Concrete, 2));
                if (head) { p.R(g.X(b, j0 + 0.5) - 1, g.Y(b, j0 + 0.5, 12), 3, 3, 0xFFF2C0); p.R(g.X(b, j1 - 0.5) - 1, g.Y(b, j1 - 0.5, 12), 3, 3, 0xFFF2C0); }
            }));
        }

        // a car at the near track, cut open: floor, seats, low sides, and its doors on the side of the platform
        static void NearCar(List<Item> items, Iso g, double a, double b, double from, double to, double j0, double j1, double doors, bool head, int car)
        {
            items.Add(Mk(ItemKind.Prop, new Box3(a, b, j0, j1, 2, 20), g.X(a, j1) - 2, g.Y(a, j0, 30), g.X(b, j0) + 2, g.Y(b, j1, 0) + 4, delegate(Px p)
            {
                g.Top(a, j0, 8, b - a, j1 - j0, C(Ramp.Slate, 2));
                Action<double, double, double, double, double, int> wall = delegate(double s0, double s1, double j, double z0, double z1, int rgb)
                {
                    s0 = Math.Max(a, s0); s1 = Math.Min(b, s1);
                    if (s1 > s0) g.Poly(rgb, g.Pt(s0, j, z1), g.Pt(s1, j, z1), g.Pt(s1, j, z0), g.Pt(s0, j, z0));
                };
                // the side towards the platform, seen from inside, with the doorways
                wall(a, b, j0, 8, 20, C(Ramp.White, 2));
                foreach (double d in new[] { 1.7, 4.7 })
                {
                    double slide = doors * 0.52;
                    wall(from + d - 0.55, from + d + 0.55, j0, 8, 20, C(Ramp.Dark, 1));
                    wall(from + d - 0.55 - slide, from + d - slide, j0, 8, 20, C(Ramp.Red, 2));
                    wall(from + d + slide, from + d + 0.55 + slide, j0, 8, 20, C(Ramp.Red, 1));
                }
                foreach (double w in new[] { 0.35, 2.5, 3.1, 5.4 })
                {
                    double s0 = Math.Max(a, from + w), s1 = Math.Min(b, from + w + 0.45);
                    if (s1 <= s0) continue;
                    foreach (double sj in new[] { j0 + 0.15, j1 - 0.65 }) g.Box(s0, sj, 8, s1 - s0, 0.5, 5, Ramp.Blue);
                    if (City.Hash((int)(w * 10), car, 43) % 2 == 0) g.Box(s0 + 0.1, j1 - 0.55, 13, Math.Max(0, s1 - s0 - 0.2), 0.25, 7, City.Hash((int)(w * 10), car, 47) % 2 == 0 ? Ramp.Green : Ramp.Orange);
                }
                wall(a, b, j1, 3, 8, C(Ramp.Dark, 2));
                wall(a, b, j1, 8, 15, C(Ramp.White, 3));
                wall(a, b, j1, 11, 13, C(Ramp.Sea, 2));
                wall(a, b, j1, 15, 16, C(Ramp.Steel, 2));
                g.Poly(C(Ramp.Steel, 2), g.Pt(b, j0, 20), g.Pt(b, j1, 15), g.Pt(b, j1, 3), g.Pt(b, j0, 3));
                if (from >= 0.02) g.Poly(C(Ramp.White, 1), g.Pt(a, j0, 20), g.Pt(a, j1, 15), g.Pt(a, j1, 8), g.Pt(a, j0, 8));
                if (head && to <= b + 0.01) p.R(g.X(b, j1 - 0.5) - 1, g.Y(b, j1 - 0.5, 9), 3, 3, 0xFFF2C0);
            }));
        }
    }
}
