// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The main lobby of the airport inside: its floor, the departure boards and signs on its far walls and what moves in it (the furniture is in
    // WorldArt.TerminalThings.cs). The boards read the same schedule the aircraft outside fly by.
    static partial class WorldArt
    {
        sealed class LobbyStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Slate; }
            public override Ramp Rail(Interior r) { return Ramp.Steel; }
            public override void Floor(Iso g, Interior r) { LobbyFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { LobbyWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { LobbyLive(p, g, (LobbyLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return LobbyThingItem(items, g, (LobbyLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeLobbyThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case LobbyLife.Agent: return 4;
                    case LobbyLife.Screener: case LobbyLife.Guard: return 3;
                    case LobbyLife.Passport: return 9;
                    case LobbyLife.Barista: return 6;
                    case LobbyLife.Informer: return 5;
                    default: return 0;
                }
            }
        }

        // ---------- what the boards say ----------

        static string StatusText(FlightStatus s)
        {
            switch (s)
            {
                case FlightStatus.CheckIn: return Loc.T("CHECK-IN");
                case FlightStatus.Landing: return Loc.T("LANDING");
                case FlightStatus.Arrived: return Loc.T("ARRIVED");
                case FlightStatus.Boarding: return Loc.T("BOARDING");
                case FlightStatus.Closed: return Loc.T("GATE CLOSED");
                case FlightStatus.Departed: return Loc.T("DEPARTED");
                default: return Loc.T("ON TIME");
            }
        }

        static int StatusColour(FlightStatus s, long ms)
        {
            if (s == FlightStatus.Boarding) return (ms / 500) % 2 == 0 ? Pal.NeonGreen : 0xFFFFFF;
            if (s == FlightStatus.Closed) return Pal.NeonRed;
            if (s == FlightStatus.Departed) return 0x808898;
            return s == FlightStatus.OnTime ? 0xC8D4E8 : Pal.NeonYellow;
        }

        static string ClockOf(double seconds)
        {
            int minutes = (int)(seconds / 60) % (24 * 60);
            return (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
        }

        static string GateName(int gate) { return Loc.T("G") + (gate + 1); }

        // the board on a far wall: a title and the next flights, one a line
        static void DepartureBoard(Iso g, WallThing w, double clock, long ms, int lines, bool wide)
        {
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            string title = Loc.T("DEPARTING FLIGHTS");
            g.Poly(0x2A4A8A, WallQuad(g, w.North, w.A, w.B, w.Z1 - 8, w.Z1));                       // the head of the board
            OnWall(g, w, title, (cols - PixelFont.Width(title)) / 2, 2, 0xFFFFFF, 1);
            List<FlightLine> all = FlightBoard.At(clock);
            for (int k = 0; k < lines && k < all.Count; k++)
            {
                FlightLine line = all[k];
                int down = 11 + k * 6;
                if (wide)
                {
                    OnWall(g, w, ClockOf(line.DepartsAt), 5, down, 0xC8D4E8, 1);
                    OnWall(g, w, line.Code, 28, down, 0xFFFFFF, 1);
                    OnWall(g, w, line.City, 52, down, 0xFFFFFF, 1);
                    OnWall(g, w, GateName(line.Gate), 98, down, Pal.NeonYellow, 1);
                    string status = StatusText(line.Status);
                    OnWall(g, w, status, cols - 5 - PixelFont.Width(status), down, StatusColour(line.Status, ms), 1);
                }
                else
                {
                    OnWall(g, w, line.Code, 4, down, 0xFFFFFF, 1);
                    OnWall(g, w, GateName(line.Gate), cols - 4 - PixelFont.Width(GateName(line.Gate)), down, StatusColour(line.Status, ms), 1);
                }
            }
        }

        static void LobbyFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Stone, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
            Squares(g, 23.65, 0, r.W - 23.65, r.D, 1.0, C(Ramp.Slate, 3), C(Ramp.Stone, 3), C(Ramp.Slate, 2));          // past the barrier: the airside
            for (int island = 0; island < 2; island++)
            {
                double j = island == 0 ? 3.7 : 7.85;
                g.Top(LobbyInterior.DeskI(island, 0) - 0.2, j, 0, 10.6, 0.08, C(Ramp.Yellow, 2));
            }
            foreach (double laneJ in LobbyInterior.LaneJ)
            {
                g.Top(19.6, laneJ + 0.2, 0, 4.0, 0.85, C(Ramp.Blue, 3));
                for (double i = 19.9; i < 23.2; i += 0.8) g.Poly(C(Ramp.White, 3), g.Pt(i, laneJ + 0.42, 0), g.Pt(i + 0.35, laneJ + 0.62, 0), g.Pt(i, laneJ + 0.82, 0));
            }
            g.Top(r.DoorFrom, r.D - 0.8, 0, r.DoorTo - r.DoorFrom, 0.8, C(Ramp.Slate, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.68, 0, r.DoorTo - r.DoorFrom - 0.3, 0.56, C(Ramp.Slate, 1));
            g.Top(23.8, 12.55, 0, 2.6, 0.85, C(Ramp.Green, 2));                                                 // the way out of those who arrive
        }

        // the frame of a door into another room and its name above; the sliding leaves are drawn every picture (PortalLeaves)
        static void PortalDoor(Iso g, WallThing w, string name)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            quad(w.A - 0.12, w.B + 0.12, 0, w.Z1 - 9, C(Ramp.Steel, 1));
            quad(w.A, w.B, 0, w.Z1 - 11, C(Ramp.Slate, 0));
            quad(w.A - 0.25, w.B + 0.25, w.Z1 - 8, w.Z1 + 2, C(Ramp.Green, 1));
            WallThing sign = new WallThing(); sign.North = w.North; sign.A = w.A - 0.25; sign.B = w.B + 0.25; sign.Z0 = w.Z1 - 8; sign.Z1 = w.Z1 + 2;
            int wide = (int)Math.Round((sign.B - sign.A) * Iso.HW);
            OnWall(g, sign, name, (wide - PixelFont.Width(name)) / 2, 3, C(Ramp.White, 3), 1);
        }

        // the way behind a sliding door and its two glass leaves, which slide apart into the frame: 0 shut, 1 open
        static void PortalLeaves(Iso g, WallThing w, double open)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double mid = (w.A + w.B) / 2, top = w.Z1 - 11;
            // the passage: its walls in the shade, a lit way running on, lamps above and arrows on the floor
            quad(w.A, w.B, 0, top, C(Ramp.Slate, 0));
            quad(w.A + 0.22, w.B - 0.22, 0, top - 4, C(Ramp.Slate, 1));
            quad(w.A + 0.46, w.B - 0.46, 6, top - 8, C(Ramp.Slate, 2));
            quad(w.A + 0.62, w.B - 0.62, 8, top - 11, C(Ramp.Glass, 2));
            quad(w.A + 0.1, w.B - 0.1, 0, 3, C(Ramp.Stone, 1));
            quad(w.A + 0.3, w.B - 0.3, 3, 6, C(Ramp.Stone, 0));
            quad(mid - 0.07, mid + 0.07, 0.5, 2.5, C(Ramp.Yellow, 2)); quad(mid - 0.04, mid + 0.04, 3.5, 5, C(Ramp.Yellow, 2));
            quad(mid - 0.2, mid + 0.2, top - 3, top - 2, 0xFFF4D0); quad(mid - 0.1, mid + 0.1, top - 7, top - 6, 0xE8DCB4);
            double half = mid - w.A, slide = Math.Max(0, Math.Min(1, open)) * (half - 0.13);
            for (int leaf = 0; leaf < 2; leaf++)
            {
                double a = leaf == 0 ? w.A : mid + slide, b = leaf == 0 ? mid - slide : w.B;
                quad(a, b, 0, top, C(Ramp.Steel, 2));
                if (b - a > 0.2)
                {
                    quad(a + 0.07, b - 0.07, 3, top - 3, C(Ramp.Glass, 2));
                    quad(a + 0.11, Math.Min(b - 0.1, a + 0.34), 12, top - 6, C(Ramp.Glass, 3));
                    quad(a + 0.07, b - 0.07, 11, 12, C(Ramp.Steel, 1));
                }
                double edge = leaf == 0 ? b - 0.03 : a;
                quad(edge, edge + 0.03, 0, top, C(Ramp.Steel, 0));
            }
        }

        // how far a door of a room stands open for the mouse
        static double HeldOpen(AnimFrame f, WallThing w) { return f.PortalHover == w ? f.PortalOpen : 0; }

        static void LobbyWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case LobbyThing.Board:
                case LobbyThing.SmallBoard:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 0));
                    quad(w.A, w.B, w.Z0, w.Z1, 0x0C1020);
                    break;
                case LobbyThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 2));
                    break;
                case LobbyThing.Sign:
                    {
                        string[] names = { "CHECK-IN", "SECURITY", "PASSPORT", "EXIT" };
                        string text = Loc.T(names[w.Seed]);
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Blue, 0));
                        quad(w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.Blue, 1));
                        OnWall(g, w, text, (cols - PixelFont.Width(text)) / 2, 2, C(Ramp.Yellow, 3), 1);
                        break;
                    }
                case LobbyThing.Gates:
                    PortalDoor(g, w, Loc.T("GATES"));
                    break;
            }
        }

        static void LobbyLive(Px p, Iso g, LobbyLife lobby, AnimFrame f)
        {
            foreach (WallThing w in lobby.Room.Walls)
            {
                if (w.Kind == LobbyThing.Window) Outlook(g, w, f.Hour);
                else if (w.Kind == LobbyThing.Board) DepartureBoard(g, w, lobby.Clock, f.Ms, 3, true);
                else if (w.Kind == LobbyThing.SmallBoard) DepartureBoard(g, w, lobby.Clock, f.Ms, 2, false);
                else if (w.Kind == LobbyThing.Gates) PortalLeaves(g, w, Math.Max(lobby.GatesOpen, HeldOpen(f, w)));
            }
        }

        // ---------- the things that are drawn every picture ----------

        static readonly Ramp[] Luggage = { Ramp.Red, Ramp.Blue, Ramp.Slate, Ramp.Green, Ramp.Orange };

        static bool LobbyThingItem(List<Item> items, Iso g, LobbyLife lobby, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind == LobbyThing.Screen)
            {
                RoomThing tt = t;
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    double i = tt.CI;
                    Glaze(p.G, C(Ramp.Glass, 3), 40, g.Pt(i, tt.J0, 23), g.Pt(i, tt.J1, 23), g.Pt(i, tt.J1, 1), g.Pt(i, tt.J0, 1));
                    foreach (double j in new[] { tt.J0, tt.J1 }) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j), g.Y(i, j, 24), C(Ramp.Steel, 2), 1);
                    g.Line(g.X(i, tt.J0), g.Y(i, tt.J0, 24), g.X(i, tt.J1), g.Y(i, tt.J1, 24), C(Ramp.Steel, 3), 1);
                    g.Line(g.X(i, tt.J0 + 0.3), g.Y(i, tt.J0 + 0.3, 18), g.X(i, tt.J0 + 0.6), g.Y(i, tt.J0 + 0.6, 11), Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                }));
                return true;
            }
            if (t.Kind != LobbyThing.Belt && t.Kind != LobbyThing.XRay && t.Kind != LobbyThing.Table && t.Kind != LobbyThing.Arch && t.Kind != LobbyThing.Booth) return false;
            RoomThing th = t;
            Sprite s = RoomSprite("lob" + t.Kind + "_" + t.Seed, delegate { return MakeLobbyThing(th); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx - 4, sy - 12, sx + s.Bmp.Width + 4, sy + s.Bmp.Height + 4, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (th.Kind == LobbyThing.Belt)
                {
                    foreach (Ride ride in lobby.Rides)
                    {
                        if (ride.Belt != th.Seed) continue;
                        int down = (int)Math.Round(Math.Max(0, ride.I - LobbyInterior.BeltEnd(th.Seed)) * 14);      // into the hood and down
                        g.Box(ride.I - 0.22, th.CJ - 0.14, 7 - down, 0.44, 0.28, 5, Luggage[ride.Colour % Luggage.Length]);
                    }
                }
                else if (th.Kind == LobbyThing.Table || th.Kind == LobbyThing.XRay)
                {
                    // the trays slide along the tables and into the machine (hidden while inside)
                    int lane = th.Kind == LobbyThing.XRay ? th.Seed : th.Seed / 2;
                    if (th.Kind == LobbyThing.XRay) { p.R(g.X(th.I0 + 0.4, th.J1) - 1, g.Y(th.I0 + 0.4, th.J1, 16) - 1, 3, 2, lobby.Rides.Exists(delegate(Ride q) { return q.Belt == 2 + lane && q.I > th.I0 && q.I < th.I1; }) ? Pal.NeonGreen : C(Ramp.Dark, 2)); return; }
                    foreach (Ride ride in lobby.Rides)
                        if (ride.Belt == 2 + lane && ride.I >= th.I0 && ride.I < th.I1)
                        {
                            g.Box(ride.I - 0.2, th.CJ - 0.2, 9, 0.4, 0.4, 2, Ramp.Slate);
                            g.Box(ride.I - 0.13, th.CJ - 0.1, 11, 0.26, 0.2, 5, Luggage[ride.Colour % Luggage.Length]);
                            g.Line(g.X(ride.I - 0.07, th.CJ), g.Y(ride.I - 0.07, th.CJ, 18), g.X(ride.I + 0.07, th.CJ), g.Y(ride.I + 0.07, th.CJ, 18), C(Ramp.Dark, 1), 1);
                        }
                }
                else if (th.Kind == LobbyThing.Arch)
                {
                    bool through = lobby.People.Exists(delegate(RoomPerson q) { return q.State == "through" && Math.Abs(q.I - th.CI) < 0.35 && q.J > th.J0 - 0.2 && q.J < th.J1 + 0.2; });
                    p.R(g.X(th.CI, th.CJ) - 1, g.Y(th.CI, th.CJ, 27) - 2, 3, 3, through ? (th.Seed == 0 && (f.Ms / 200) % 2 == 0 ? Pal.NeonRed : Pal.NeonGreen) : C(Ramp.Dark, 2));
                }
                else
                {
                    // the glass of the booth, towards those who wait
                    double j = th.J1 - 0.03;
                    Glaze(p.G, C(Ramp.Glass, 3), 42, g.Pt(th.I0 + 0.05, j, 19), g.Pt(th.I1 - 0.05, j, 19), g.Pt(th.I1 - 0.05, j, 12), g.Pt(th.I0 + 0.05, j, 12));
                    g.Line(g.X(th.I0 + 0.2, j), g.Y(th.I0 + 0.2, j, 18), g.X(th.I0 + 0.45, j), g.Y(th.I0 + 0.45, j, 13), Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                }
            }));
            return true;
        }
    }
}
