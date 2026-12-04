// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    // The hall of the gates: its carpet, the great windows onto the apron through which the very aircraft of the street are seen (one view behind all the windows:
    // what rolls past one comes by the next, at its stand with the bridge up while its doors are open), the doors of the gates and of the toilets, the screen of departures.
    static partial class WorldArt
    {
        sealed class GatesStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Slate; }
            public override Ramp Rail(Interior r) { return Ramp.Steel; }
            public override void Floor(Iso g, Interior r) { GatesFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { GatesWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { GatesLive(p, g, (GatesLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return GateThingItem(items, g, (GatesLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeGateThing(t); }
            public override int Look(RoomPerson q) { return q.Role == GatesLife.Agent ? 4 : (q.Role == GatesLife.Seller ? 6 : 0); }
        }

        static void GatesFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Stone, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
            for (int k = 0; k < GatesInterior.Gates; k++)
            {
                double c = GatesInterior.GateI(k);
                Rug(g, c - 2.75, 3.4, 4.9, 4.3, Ramp.Blue, Ramp.Slate);
                g.Top(c - 0.55, 0, 0, 1.1, 3.35, C(Ramp.Slate, 3));
                for (double j = 0.3; j < 3.1; j += 0.55) g.Poly(C(Ramp.Yellow, 2), g.Pt(c - 0.18, j + 0.25, 0), g.Pt(c, j, 0), g.Pt(c + 0.18, j + 0.25, 0));
            }
            g.Top(23.0, 7.9, 0, 6.8, 3.1, C(Ramp.Terra, 3));                                                    // the floor of the shop
            g.Top(r.W - 0.8, r.DoorFrom, 0, 0.8, r.DoorTo - r.DoorFrom, C(Ramp.Slate, 0));                      // the mat before the door to the lobby
            g.Top(r.W - 0.68, r.DoorFrom + 0.12, 0, 0.56, r.DoorTo - r.DoorFrom - 0.24, C(Ramp.Slate, 1));
            foreach (double j in GatesInterior.WcJ) g.Top(0.05, j - 0.45, 0, 0.7, 0.9, C(Ramp.Sea, 3));
        }

        static void GatesWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case GateThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 2));
                    break;
                case GateThing.Door:                                              // the frame of the door to the bridge, the number of the gate over it (the leaves are drawn every picture)
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 1.5, C(Ramp.Steel, 0));
                    quad(w.A, w.B, w.Z1 + 2, w.Z1 + 12, C(Ramp.Blue, 1));
                    string name = Loc.T("G") + (w.Seed + 1);
                    OnWall(g, w, name, (cols - PixelFont.Width(name) * 2) / 2, -9, C(Ramp.Yellow, 3), 2);
                    break;
                case GateThing.WcDoor:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 1.5, C(Ramp.Steel, 1));
                    break;
                case GateThing.WcSign:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Sea, 0));
                        quad(w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.Sea, 1));
                        string text = Loc.T("TOILETS");
                        OnWall(g, w, text, (cols - PixelFont.Width(text)) / 2, 3, 0xFFFFFF, 1);
                        break;
                    }
            }
        }

        // the bridge behind the door of a gate and its two leaves, which slide apart: 0 shut, 1 open
        static void GateLeaves(Iso g, WallThing w, double open)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, true, a, b, z0, z1)); };
            double mid = (w.A + w.B) / 2, half = mid - w.A, slide = Math.Max(0, Math.Min(1, open)) * (half - 0.1);
            quad(w.A, w.B, 0, w.Z1, C(Ramp.Slate, 0));
            quad(w.A + 0.16, w.B - 0.16, 2, w.Z1 - 3, C(Ramp.Concrete, 1));                 // the tube of the bridge, running away in ribs
            quad(w.A + 0.34, w.B - 0.34, 5, w.Z1 - 7, C(Ramp.Concrete, 2));
            quad(w.A + 0.52, w.B - 0.52, 8, w.Z1 - 11, C(Ramp.Concrete, 1));
            quad(mid - 0.13, mid + 0.13, 11, 21, C(Ramp.Slate, 1)); quad(mid - 0.07, mid + 0.07, 13, 19, 0xFFF4D0);
            quad(w.A + 0.16, w.B - 0.16, 0, 3, C(Ramp.Slate, 2)); quad(w.A + 0.4, w.B - 0.4, 3, 6, C(Ramp.Slate, 1));
            for (int leaf = 0; leaf < 2; leaf++)
            {
                double a = leaf == 0 ? w.A : mid + slide, b = leaf == 0 ? mid - slide : w.B;
                quad(a, b, 0, w.Z1, C(Ramp.Slate, 1));
                if (b - a > 0.2) { quad(a + 0.08, b - 0.08, 2, w.Z1 - 4, C(Ramp.Slate, 2)); quad(a + 0.2, b - 0.18, 17, 28, C(Ramp.Glass, 1)); }
                double edge = leaf == 0 ? b - 0.03 : a;
                quad(edge, edge + 0.03, 0, w.Z1, C(Ramp.Steel, 0));
            }
        }

        // a door of the toilets: shut with its figure and a lamp (green free, red taken); standing open while somebody goes in or comes out
        static void WcDoor(Px p, Iso g, GatesLife gates, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, false, a, b, z0, z1)); };
            RoomSpot spot = gates.Room.SpotsOf("wc")[w.Seed];
            RoomPerson inside = gates.Holder(spot);
            bool taken = inside != null && inside.Arrived, open = taken && (inside.Stood < 0.8 || (inside.Wait > 0 && inside.Wait < 0.8));
            double mid = (w.A + w.B) / 2;
            Ramp figure = w.Seed == 0 ? Ramp.Blue : Ramp.Red;
            if (open)
            {
                quad(w.A, w.B, 0, w.Z1, C(Ramp.Sea, 0));                                     // tiles, a basin and its mirror inside
                for (double z = 7; z < w.Z1; z += 7) quad(w.A, w.B, z, z + 0.7, C(Ramp.Slate, 1));
                quad(w.A + 0.18, w.A + 0.55, 17, 27, C(Ramp.Glass, 2)); quad(w.A + 0.14, w.A + 0.59, 10, 13, C(Ramp.White, 3)); quad(w.A + 0.33, w.A + 0.4, 6, 10, C(Ramp.Steel, 2));
                quad(w.B - 0.2, w.B, 0, w.Z1, C(Ramp.White, 1)); quad(w.B - 0.2, w.B - 0.17, 0, w.Z1, C(Ramp.Steel, 0));      // the leaf swung in
            }
            else
            {
                quad(w.A, w.B, 0, w.Z1, C(Ramp.White, 2));
                quad(w.A + 0.07, w.B - 0.07, 2, w.Z1 - 2, C(Ramp.White, 3));
                // the figure: a head, a coat or a dress, legs
                quad(mid - 0.07, mid + 0.07, 25, 29, C(figure, 1));
                if (w.Seed == 0) quad(mid - 0.13, mid + 0.13, 17, 24, C(figure, 1));
                else g.Poly(C(figure, 1), g.Pt(0, mid - 0.06, 24), g.Pt(0, mid + 0.06, 24), g.Pt(0, mid + 0.18, 16), g.Pt(0, mid - 0.18, 16));
                quad(mid - 0.1, mid - 0.025, 11, w.Seed == 0 ? 17 : 16, C(figure, 1)); quad(mid + 0.025, mid + 0.1, 11, w.Seed == 0 ? 17 : 16, C(figure, 1));
                quad(w.A + 0.12, w.A + 0.22, 15, 17, C(Ramp.Yellow, 2));
            }
            Point lamp = g.Pt(0, w.B + 0.2, 24);
            p.R(lamp.X - 1, lamp.Y - 1, 3, 3, taken ? Pal.NeonRed : Pal.NeonGreen);
        }

        // ---------- the apron through the windows ----------

        static readonly Ramp[] Liveries = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Sea };
        const double Horizon = 25;                                   // how high up the windows the far edge of the apron lies

        // where a place along the apron of the city (its i) lies along the far wall of the hall: the stands stand behind the windows right of their gates
        static double ApronAlong(double cityI)
        {
            double[] from = new double[GatesInterior.Gates], to = { 8.65, 16.15, 23.65, 30.2 };
            for (int k = 0; k < from.Length; k++) from[k] = Airport.StandColumns[k] + 0.5;
            int n = 1;
            while (n < from.Length - 1 && cityI > from[n]) n++;
            double rate = cityI < from[0] || cityI > from[from.Length - 1] ? 7.5 / 7.0 : (to[n] - to[n - 1]) / (from[n] - from[n - 1]);
            if (cityI < from[0]) return to[0] + (cityI - from[0]) * rate;
            if (cityI > from[from.Length - 1]) return to[to.Length - 1] + (cityI - from[from.Length - 1]) * rate;
            return to[n - 1] + (cityI - from[n - 1]) * rate;
        }

        // sky, far hills, the runway, the taxiway and the apron behind a window; the same whatever window one looks through (round the corner too)
        static void ApronBackdrop(Px p, Iso g, WallThing w, double hour)
        {
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            quad(w.A, w.B, Horizon, w.Z1, night ? 0x101A38 : (dusk ? 0xF0A468 : 0x92CCF2));
            quad(w.A, w.B, Horizon, Horizon + 8, night ? 0x1A2848 : (dusk ? 0xF8CC90 : 0xC8E6F8));
            for (double s = w.A; s < w.B - 0.001; s += 0.25)
            {
                double q = w.North ? s : -s;                           // how far round the view one is: it goes on round the corner
                double high = 3.2 + Math.Sin(q * 0.75) * 1.7 + Math.Sin(q * 1.9 + 1.3) * 0.9;
                quad(s, Math.Min(w.B, s + 0.25), Horizon, Horizon + high, night ? 0x101620 : (dusk ? 0x7A5A60 : 0x7C9A78));
            }
            quad(w.A, w.B, w.Z0, Horizon, night ? 0x20242E : C(Ramp.Concrete, 2));
            quad(w.A, w.B, Horizon - 2.6, Horizon - 0.8, night ? 0x14161E : C(Ramp.Slate, 1));                      // the runway far off
            quad(w.A, w.B, 19.2, 19.9, night ? 0x585030 : C(Ramp.Yellow, 2));                                        // the line of the taxiway
            for (double s = w.A; s < w.B; s += 0.05)
            {
                double q = w.North ? s : -s;
                if (night && Math.Abs(q / 0.7 - Math.Round(q / 0.7)) < 0.035) { Point lamp = g.Pt(w.North ? s : 0, w.North ? 0 : s, Horizon - 1.5); p.P(lamp.X, lamp.Y, (int)Math.Abs(q * 10) % 3 == 0 ? Pal.NeonBlue : Pal.WarmLight); }
            }
        }

        // the lines of the stands on the ground behind the windows of the far wall
        static void StandLines(Iso g, WallThing w, double hour)
        {
            bool night = hour < 6 || hour >= 19.5;
            int paint = night ? 0x585030 : C(Ramp.Yellow, 2);
            for (int k = 0; k < GatesInterior.Gates; k++)
            {
                double c = ApronAlong(Airport.StandColumns[k] + 0.5);
                if (c < w.A - 1 || c > w.B + 1) continue;
                g.Line(g.X(c, 0), g.Y(c, 0, 12), g.X(c, 0), g.Y(c, 0, 19.2), paint, 1);
                g.Poly(paint, WallQuad(g, true, c - 0.35, c + 0.35, 12, 12.8));
            }
        }

        // an aircraft seen from the hall: at the stand large and near, with the bridge to its door; out on the taxiway and the runway small and far off
        static void SideOfAircraft(Px p, Iso g, AircraftState a, long ms)
        {
            double far = Math.Max(0, Math.Min(1, (AirTraffic.StandJ - a.J) / (AirTraffic.StandJ - AirTraffic.RunwayJ)));
            double size = 1.12 - 0.68 * far, centre = ApronAlong(a.I) + 0.15, z = 12.5 + 10.5 * far + a.Z * 0.35, tall = 1.2;
            double way = Math.Cos(a.Heading) > 0.7 ? -1 : 1;                              // the nose is drawn to the left, or to the right when it rolls that way
            Func<double, double, Point> at = delegate(double s, double up) { return g.Pt(centre + s * size * way, 0, z + up * size * tall); };
            Ramp livery = Liveries[a.Airline % Liveries.Length];
            int white = C(Ramp.White, 3), belly = C(Ramp.Stone, 2), line = C(Ramp.Steel, 0);
            // the wheels
            if (a.Z < 30) foreach (double s in new[] { -1.25, 0.15 }) { g.Line(at(s, 2).X, at(s, 2).Y, at(s, 8).X, at(s, 8).Y, line, 1); Point wheel = at(s, 1); p.R(wheel.X - 1, wheel.Y - 1, 3, 3, 0x14161C); }
            g.Poly(C(livery, 2), at(1.05, 16), at(1.55, 28), at(1.82, 28), at(1.7, 14));                                   // the fin
            g.Poly(C(Ramp.Stone, 1), at(1.2, 12), at(1.85, 14), at(1.9, 12.6), at(1.4, 10.6));
            g.Poly(line, at(-1.8, 10), at(-1.55, 15.4), at(-1.05, 17.4), at(1.45, 17.4), at(1.82, 14.6), at(1.2, 8.4), at(-1.45, 7.2));
            g.Poly(white, at(-1.74, 10.4), at(-1.5, 15), at(-1.02, 16.7), at(1.4, 16.7), at(1.72, 14.4), at(1.16, 9), at(-1.42, 8));
            g.Poly(belly, at(-1.6, 9.4), at(1.2, 9.8), at(1.14, 9), at(-1.42, 8));
            g.Poly(C(livery, 2), at(-1.7, 11), at(1.5, 12.2), at(1.5, 11), at(-1.68, 10));
            for (double s = -0.95; s < 1.25; s += 0.2) { Point q = at(s, 14.2); p.R(q.X, q.Y - 1, 1, size > 0.7 ? 2 : 1, C(Ramp.Glass, 0)); }
            g.Poly(C(Ramp.Glass, 0), at(-1.6, 13.4), at(-1.45, 15), at(-1.28, 14.8), at(-1.34, 13.4));
            g.Poly(C(Ramp.Stone, 1), at(-0.35, 10.4), at(0.55, 10.8), at(0.05, 3.6), at(-0.4, 3.8));                      // the wing coming towards one
            g.Poly(C(Ramp.Steel, 1), at(-0.4, 7), at(-0.05, 7.2), at(-0.05, 3), at(-0.4, 2.8));
            Point intake = at(-0.4, 4.9); p.R(intake.X - 1, intake.Y - 2, 3, size > 0.7 ? 4 : 2, C(Ramp.Dark, 1));
            if (a.DoorsOpen && a.Stand >= 0 && a.Stand < GatesInterior.Gates)
            {
                // the bridge from the wall of the gate to the front door
                double from = GatesInterior.GateI(a.Stand) + 0.75, door = Math.Max(from + 0.2, centre - 1.38 * size), low = z + 9.8 * size * tall, high = z + 14.6 * size * tall;
                g.Poly(C(Ramp.Slate, 1), WallQuad(g, true, from - 0.2, door, low - 1, high + 1));
                g.Poly(C(Ramp.Slate, 2), WallQuad(g, true, from - 0.2, door - 0.05, low, high));
                for (double s = from + 0.15; s < door - 0.15; s += 0.3) g.Line(g.X(s, 0), g.Y(s, 0, low), g.X(s, 0), g.Y(s, 0, high), C(Ramp.Slate, 0), 1);
                double leg = (from + door) / 2 + 0.2;
                g.Line(g.X(leg, 0), g.Y(leg, 0, 13), g.X(leg, 0), g.Y(leg, 0, low), C(Ramp.Steel, 0), 2);
            }
            if (!a.DoorsOpen && (ms / 600) % 2 == 0) { Point beacon = at(0.2, 18); p.R(beacon.X - 1, beacon.Y - 1, 2, 2, Pal.NeonRed); }
        }

        // what one sees through the windows: the one apron, with the aircraft of the airport where they are this very moment
        static void ApronView(Px p, Iso g, GatesLife gates, AnimFrame f)
        {
            List<WallThing> windows = gates.Room.Walls.FindAll(delegate(WallThing w) { return w.Kind == GateThing.Window; });
            foreach (WallThing w in windows) { ApronBackdrop(p, g, w, f.Hour); if (w.North) StandLines(g, w, f.Hour); }
            List<AircraftState> sky = AirTraffic.At(gates.Clock).FindAll(delegate(AircraftState a) { return a.Flight >= 0; });
            sky.Sort(delegate(AircraftState a, AircraftState b) { return a.J.CompareTo(b.J); });                    // the far ones first
            GraphicsState keep = p.G.Save();
            using (GraphicsPath panes = new GraphicsPath())
            {
                panes.FillMode = FillMode.Winding;
                foreach (WallThing w in windows) if (w.North) panes.AddPolygon(WallQuad(g, true, w.A, w.B, w.Z0, w.Z1));
                p.G.SetClip(panes, CombineMode.Intersect);
                foreach (AircraftState a in sky) { double c = ApronAlong(a.I); if (c > -3 && c < gates.Room.W + 3) SideOfAircraft(p, g, a, f.Ms); }
                p.G.Restore(keep);
            }
            // the frames of the panes
            foreach (WallThing w in windows)
                for (double s = w.A; s <= w.B + 0.001; s += (w.B - w.A) / (w.North ? 4 : 3))
                    g.Line(w.North ? g.X(s, 0) : g.X(0, s), w.North ? g.Y(s, 0, w.Z0) : g.Y(0, s, w.Z0), w.North ? g.X(s, 0) : g.X(0, s), w.North ? g.Y(s, 0, w.Z1) : g.Y(0, s, w.Z1), C(Ramp.Steel, 2), 1);
        }

        static void GatesLive(Px p, Iso g, GatesLife gates, AnimFrame f)
        {
            ApronView(p, g, gates, f);
            foreach (WallThing w in gates.Room.Walls)
            {
                if (w.Kind == GateThing.Door) GateLeaves(g, w, Math.Max(gates.DoorOpen[w.Seed], HeldOpen(f, w)));
                else if (w.Kind == GateThing.WcDoor) WcDoor(p, g, gates, w);
            }
            foreach (FlightLine line in FlightBoard.At(gates.Clock))
            {
                // the lamp over the door of a gate: green while people board
                if (line.Status != FlightStatus.Boarding && line.Status != FlightStatus.Arrived) continue;
                double c = GatesInterior.GateI(line.Gate);
                Point lamp = g.Pt(c + 0.62, 0, 44);
                p.R(lamp.X - 1, lamp.Y - 1, 3, 3, line.Status == FlightStatus.Boarding ? ((f.Ms / 400) % 2 == 0 ? Pal.NeonGreen : 0xD8FFE0) : Pal.NeonYellow);
            }
        }

        static bool GateThingItem(List<Item> items, Iso g, GatesLife gates, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != GateThing.Board) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("gateboard", delegate { return MakeGateThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                double j = tt.J1 - 0.02;
                int xW = g.X(tt.I0, j), yTop = g.Y(tt.I0, j, tt.Z1 - 3), cols = (int)Math.Round((tt.I1 - tt.I0) * Iso.HW);
                List<FlightLine> all = FlightBoard.At(gates.Clock);
                for (int k = 0; k < 3 && k < all.Count; k++)
                {
                    FlightLine line = all[k];
                    g.WallText(line.Code, xW, yTop + k * 6, 4, 0xFFFFFF, 1, false);
                    g.WallText(Loc.T("G") + (line.Gate + 1), xW, yTop + k * 6, 28, Pal.NeonYellow, 1, false);
                    string status = StatusText(line.Status);
                    g.WallText(status, xW, yTop + k * 6, cols - 4 - PixelFont.Width(status), StatusColour(line.Status, f.Ms), 1, false);
                }
            }));
            return true;
        }
    }
}
