// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    // The hall of the gates: its carpet, the great windows onto the apron through which the very aircraft of the street are seen (at their stands, with the bridge up
    // while their doors are open), the doors of the gates, the screen of departures.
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
            g.Top(r.DoorFrom, r.D - 0.7, 0, r.DoorTo - r.DoorFrom, 0.7, C(Ramp.Slate, 0));
            g.Top(r.DoorFrom + 0.12, r.D - 0.58, 0, r.DoorTo - r.DoorFrom - 0.24, 0.46, C(Ramp.Slate, 1));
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
                case GateThing.Door:                                              // the door to the bridge, the number of the gate over it
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 1.5, C(Ramp.Steel, 0));
                    quad(w.A, w.B, 0, w.Z1, C(Ramp.Slate, 1));
                    quad(w.A + 0.12, w.B - 0.12, 2, w.Z1 - 4, C(Ramp.Slate, 2));
                    quad(w.A + 0.35, w.B - 0.35, 17, 28, C(Ramp.Glass, 1));
                    quad((w.A + w.B) / 2 - 0.03, (w.A + w.B) / 2 + 0.03, 2, w.Z1 - 4, C(Ramp.Steel, 0));
                    quad(w.A, w.B, w.Z1 + 2, w.Z1 + 12, C(Ramp.Blue, 1));
                    string name = Loc.T("G") + (w.Seed + 1);
                    OnWall(g, w, name, (cols - PixelFont.Width(name) * 2) / 2, -9, C(Ramp.Yellow, 3), 2);
                    break;
                case GateThing.Lobby:
                    PortalDoor(g, w, Loc.T("LOBBY"));
                    break;
            }
        }

        // ---------- the apron through the windows ----------

        static readonly Ramp[] Liveries = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Sea };

        static void ApronView(Px p, Iso g, WallThing w, int gate, List<AircraftState> sky, double hour, long ms)
        {
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            double ground = w.Z0 + 13;
            g.Poly(night ? 0x101A38 : (dusk ? 0xF0A468 : 0x92CCF2), WallQuad(g, true, w.A, w.B, ground, w.Z1));
            g.Poly(night ? 0x1A2848 : (dusk ? 0xF8CC90 : 0xC8E6F8), WallQuad(g, true, w.A, w.B, ground, ground + 7));
            g.Poly(night ? 0x101620 : (dusk ? 0x7A5A60 : 0x7C9A78), WallQuad(g, true, w.A, w.B, ground, ground + 3));                      // the hills far off
            g.Poly(night ? 0x20242E : C(Ramp.Concrete, 2), WallQuad(g, true, w.A, w.B, w.Z0, ground));
            g.Poly(night ? 0x585030 : C(Ramp.Yellow, 2), WallQuad(g, true, w.A, w.B, w.Z0 + 3, w.Z0 + 3.8));
            if (night) for (double s = w.A + 0.3; s < w.B; s += 0.7) { Point lamp = g.Pt(s, 0, ground + 0.5); p.P(lamp.X, lamp.Y, (int)(s * 10) % 3 == 0 ? Pal.NeonBlue : Pal.WarmLight); }
            GraphicsState keep = p.G.Save();
            using (GraphicsPath pane = new GraphicsPath())
            {
                pane.AddPolygon(WallQuad(g, true, w.A, w.B, w.Z0, w.Z1));
                p.G.SetClip(pane, CombineMode.Intersect);
                if (gate >= 0)
                    foreach (AircraftState a in sky)
                        if (a.Stand == gate && a.Flight >= 0 && a.OnGround && Math.Abs(a.I - (Airport.StandColumns[gate] + 0.5)) < 6 && a.J > AirTraffic.TaxiJ - 0.5) SideOfAircraft(p, g, w, a, gate, ms);
                p.G.Restore(keep);
            }
            // the frames of the panes
            for (double s = w.A; s <= w.B + 0.001; s += (w.B - w.A) / 4) g.Line(g.X(s, 0), g.Y(s, 0, w.Z0), g.X(s, 0), g.Y(s, 0, w.Z1), C(Ramp.Steel, 2), 1);
        }

        // an aircraft seen from its side: it slides in from the taxiway, stands with the bridge to its door, and is pushed back away
        static void SideOfAircraft(Px p, Iso g, WallThing w, AircraftState a, int gate, long ms)
        {
            double away = Math.Max(0, AirTraffic.StandJ - a.J), across = a.I - (Airport.StandColumns[gate] + 0.5);
            double centre = (w.A + w.B) / 2 + 0.15 + across * 0.55 + away * 0.5, size = Math.Max(0.55, 1.12 - away * 0.09), z = w.Z0 + 2 + away * 1.4, tall = 1.2;
            Func<double, double, Point> at = delegate(double s, double up) { return g.Pt(centre + s * size, 0, z + up * size * tall); };
            Ramp livery = Liveries[a.Airline % Liveries.Length];
            int white = C(Ramp.White, 3), belly = C(Ramp.Stone, 2), line = C(Ramp.Steel, 0);
            // the wheels
            foreach (double s in new[] { -1.25, 0.15 }) { g.Line(at(s, 2).X, at(s, 2).Y, at(s, 8).X, at(s, 8).Y, line, 1); Point wheel = at(s, 1); p.R(wheel.X - 1, wheel.Y - 1, 3, 3, 0x14161C); }
            g.Poly(C(livery, 2), at(1.05, 16), at(1.55, 28), at(1.82, 28), at(1.7, 14));                                   // the fin
            g.Poly(C(Ramp.Stone, 1), at(1.2, 12), at(1.85, 14), at(1.9, 12.6), at(1.4, 10.6));
            g.Poly(line, at(-1.8, 10), at(-1.55, 15.4), at(-1.05, 17.4), at(1.45, 17.4), at(1.82, 14.6), at(1.2, 8.4), at(-1.45, 7.2));
            g.Poly(white, at(-1.74, 10.4), at(-1.5, 15), at(-1.02, 16.7), at(1.4, 16.7), at(1.72, 14.4), at(1.16, 9), at(-1.42, 8));
            g.Poly(belly, at(-1.6, 9.4), at(1.2, 9.8), at(1.14, 9), at(-1.42, 8));
            g.Poly(C(livery, 2), at(-1.7, 11), at(1.5, 12.2), at(1.5, 11), at(-1.68, 10));
            for (double s = -0.95; s < 1.25; s += 0.2) { Point q = at(s, 14.2); p.R(q.X, q.Y - 1, 1, 2, C(Ramp.Glass, 0)); }
            g.Poly(C(Ramp.Glass, 0), at(-1.6, 13.4), at(-1.45, 15), at(-1.28, 14.8), at(-1.34, 13.4));
            g.Poly(C(Ramp.Stone, 1), at(-0.35, 10.4), at(0.55, 10.8), at(0.05, 3.6), at(-0.4, 3.8));                      // the wing coming towards one
            g.Poly(C(Ramp.Steel, 1), at(-0.4, 7), at(-0.05, 7.2), at(-0.05, 3), at(-0.4, 2.8));
            Point intake = at(-0.4, 4.9); p.R(intake.X - 1, intake.Y - 2, 3, 4, C(Ramp.Dark, 1));
            if (a.DoorsOpen)
            {
                // the bridge from the wall of the gate to the front door
                double door = Math.Max(w.A + 0.1, centre - 1.38 * size), low = z + 9.8 * size * tall, high = z + 14.6 * size * tall;
                g.Poly(C(Ramp.Slate, 1), WallQuad(g, true, w.A - 0.1, door, low - 1, high + 1));
                g.Poly(C(Ramp.Slate, 2), WallQuad(g, true, w.A - 0.1, door - 0.05, low, high));
                for (double s = w.A + 0.15; s < door - 0.15; s += 0.3) g.Line(g.X(s, 0), g.Y(s, 0, low), g.X(s, 0), g.Y(s, 0, high), C(Ramp.Slate, 0), 1);
                double leg = (w.A + door) / 2;
                g.Line(g.X(leg, 0), g.Y(leg, 0, w.Z0 + 3), g.X(leg, 0), g.Y(leg, 0, low), C(Ramp.Steel, 0), 2);
            }
            if (!a.DoorsOpen && (ms / 600) % 2 == 0) { Point beacon = at(0.2, 18); p.R(beacon.X - 1, beacon.Y - 1, 2, 2, Pal.NeonRed); }
        }

        static void GatesLive(Px p, Iso g, GatesLife gates, AnimFrame f)
        {
            List<AircraftState> sky = AirTraffic.At(gates.Clock);
            foreach (WallThing w in gates.Room.Walls)
            {
                if (w.Kind == GateThing.Lobby) PortalLeaves(g, w, HeldOpen(f, w));
                if (w.Kind != GateThing.Window) continue;
                if (!w.North) Outlook(g, w, f.Hour);
                else ApronView(p, g, w, w.Seed - 1, sky, f.Hour, f.Ms);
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
