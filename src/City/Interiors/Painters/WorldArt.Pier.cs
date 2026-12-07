// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The hall of the ferry pier inside: boards underfoot, the token windows, the turnstiles, the great windows that show the water and the same boat as outside, the board of
    // sailings, and the door to the gangway that opens while one may go aboard.
    static partial class WorldArt
    {
        sealed class PierStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Sea; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { PierFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { PierWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { PierLive(p, g, (PierLife)life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakePierThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case PierLife.Clerk: return Casting.Staff;
                    case PierLife.Guard: return Casting.Guard;
                    case PierLife.Barista: return Casting.Waiter;
                    case PierLife.Seller: case PierLife.Simitci: return Casting.Assistant;
                    default: return 0;
                }
            }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face)
            {
                if (who.Carry != PierLife.Cup) { base.Held(p, who, fx, fy, face); return; }
                int dx = face == Facing.Left ? -4 : 3;
                p.R(fx + dx, fy - 8, 2, 3, C(Ramp.Orange, 1)); p.R(fx + dx, fy - 8, 2, 1, C(Ramp.White, 3)); p.R(fx + dx - 1, fy - 5, 4, 1, C(Ramp.White, 2));
            }
        }

        static void PierFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, PierInterior.GateI, r.D, 1.0, C(Ramp.Stone, 3), C(Ramp.Cream, 2), C(Ramp.Stone, 2));
            g.Top(PierInterior.GateI, 0, 0, r.W - PierInterior.GateI, r.D, C(Ramp.Wood, 3));                     // the boards of the waiting hall
            for (double j = 0.0; j < r.D; j += 0.45)
            {
                g.Top(PierInterior.GateI, j, 0, r.W - PierInterior.GateI, 0.04, C(Ramp.Wood, 1));
                for (double i = PierInterior.GateI + (City.Hash((int)(j * 20), 1, 95) % 30) / 10.0; i < r.W; i += 3.4) g.Top(i, j, 0, 0.05, 0.45, C(Ramp.Wood, 1));
            }
            foreach (double j in PierInterior.Gaps) g.Top(PierInterior.GateI - 1.0, j - 0.2, 0, 0.5, 0.4, C(Ramp.Green, 2));       // where one steps up to a turnstile
            g.Top(PierInterior.BoardI - 1.0, 0.1, 0, 2.0, 0.8, C(Ramp.Dark, 1));
            for (double i = PierInterior.BoardI - 0.9; i < PierInterior.BoardI + 0.9; i += 0.4) g.Top(i, 0.95, 0, 0.2, 0.18, C(Ramp.Yellow, 2));
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(r.DoorFrom, r.D - 0.7, 0, doorW, 0.7, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.58, 0, doorW - 0.3, 0.45, C(Ramp.Blue, 1));
        }

        static void PierWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double m = (w.A + w.B) / 2;
            switch (w.Kind)
            {
                case PierWall.Window:
                    quad(w.A - 0.14, w.B + 0.14, w.Z0 - 2.5, w.Z1 + 2.5, C(Ramp.Wood, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    break;
                case PierWall.Departures:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Wood, 0)); quad(w.A, w.B, w.Z0, w.Z1, 0x101820);
                    quad(w.A, w.B, w.Z1 - 7, w.Z1, C(Ramp.Sea, 0));
                    break;
                case PierWall.Tokens:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Sea, 0)); quad(w.A + 0.08, w.B - 0.08, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.Sea, 1));
                        string text = Loc.T("TOKENS");
                        OnWall(g, w, text, Math.Max(2, (int)Math.Round(((w.B - w.A) * Iso.HW - PixelFont.Width(text) * 2) / 2)), 5, C(Ramp.White, 3), 2);
                        break;
                    }
                case PierWall.Gate:
                    quad(w.A - 0.16, w.B + 0.16, 0, w.Z1 + 3, C(Ramp.Wood, 1)); quad(w.A, w.B, 0, w.Z1, C(Ramp.Sea, 1));
                    break;
                case PierWall.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, m, (w.Z0 + w.Z1) / 2, 8.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, m, (w.Z0 + w.Z1) / 2, 7.0));
                    break;
                case PierWall.WcDoor:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 2, C(Ramp.Steel, 2)); quad(w.A, w.B, 0, w.Z1, C(Ramp.Blue, 1));
                    quad(w.B - 0.3, w.B - 0.16, 16, 22, C(Ramp.Steel, 3));
                    OnWall(g, w, "WC", 8, 8, C(Ramp.White, 3), 1);
                    break;
                case PierWall.Poster:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Blue, 2));
                    quad(w.A, w.B, w.Z0, w.Z0 + 9, C(Ramp.Sea, 1));
                    g.Poly(C(Ramp.Yellow, 3), Round(g, w, w.A + 0.4, w.Z1 - 6, 3.2));
                    quad(m - 0.5, m + 0.4, w.Z0 + 8, w.Z0 + 11, C(Ramp.White, 3)); quad(m - 0.2, m + 0.15, w.Z0 + 11, w.Z0 + 15, C(Ramp.White, 2)); quad(m - 0.05, m + 0.1, w.Z0 + 15, w.Z0 + 18, C(Ramp.Red, 2));
                    break;
            }
        }

        // what the great windows show (the water, the far shore and the boat of this very moment), the board, the door of the gangway and the clock
        static void PierLive(Px p, Iso g, PierLife life, AnimFrame f)
        {
            Interior r = life.Room;
            double seconds = f.Hour * 3600.0;
            long n = FerryShow.Current(seconds);
            Ferry boat = FerryShow.At(n, seconds);
            List<FerryRow> rows = FerryShow.Board(seconds, 3);
            bool night = f.Level < 0.55;
            double[] far = { 11.0, 23.9 };                  // the stretch of wall the four windows share
            foreach (WallThing w in r.Walls)
            {
                if (w.Kind == PierWall.Window)
                {
                    Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb)
                    {
                        a = Math.Max(a, w.A); b = Math.Min(b, w.B);
                        if (b - a > 0.001) g.Poly(rgb, WallQuad(g, true, a, b, z0, z1));
                    };
                    double mid = w.Z0 + (w.Z1 - w.Z0) * 0.55;
                    quad(w.A, w.B, mid, w.Z1, night ? 0x1A2240 : C(Ramp.Glass, 3));                             // sky
                    quad(w.A, w.B, w.Z0, mid, night ? 0x0C1830 : C(Ramp.Sea, 2));                               // water
                    // the far shore with its roofs
                    for (double a = far[0]; a < far[1]; a += 0.45)
                    {
                        int tall = 2 + City.Hash((int)(a * 10), 2, 96) % 5;
                        quad(a, a + 0.47, mid - 0.5, mid + tall, night ? 0x141A2C : C(Ramp.Slate, 2));
                        if (night && City.Hash((int)(a * 10), 3, 96) % 3 == 0) quad(a + 0.15, a + 0.25, mid + 1, mid + 2.4, Pal.NeonYellow);
                    }
                    // little waves
                    for (int k = 0; k < 14; k++)
                    {
                        double a = far[0] + (City.Hash(k, 4, 96) % 129) / 10.0 + 0.2 * Math.Sin(f.Ms / 900.0 + k);
                        double z = w.Z0 + 1.5 + City.Hash(k, 5, 96) % (int)(mid - w.Z0 - 3);
                        quad(a, a + 0.3, z, z + 0.9, night ? 0x24406A : C(Ramp.Sea, 3));
                    }
                    // the boat: it comes in from the left, lies before the windows, and backs away again
                    if (boat.Visible)
                    {
                        double c = (far[0] + far[1]) / 2 - (boat.J - FerryShow.StopJ) * 0.2;
                        quad(c - 3.4, c + 3.4, w.Z0 + 3, w.Z0 + 10, night ? 0x20283C : C(Ramp.Dark, 1));                 // hull
                        quad(c - 3.4, c + 3.4, w.Z0 + 9, w.Z0 + 10.5, C(Ramp.Red, 2));
                        quad(c - 2.9, c + 2.9, w.Z0 + 10.5, w.Z0 + 18, C(Ramp.White, night ? 1 : 3));
                        for (double a = c - 2.7; a < c + 2.6; a += 0.42) quad(a, a + 0.24, w.Z0 + 12.5, w.Z0 + 16, night ? Pal.WarmLight : C(Ramp.Slate, 2));
                        quad(c - 2.0, c + 1.8, w.Z0 + 18, w.Z0 + 23, C(Ramp.White, night ? 1 : 2));
                        for (double a = c - 1.8; a < c + 1.5; a += 0.42) quad(a, a + 0.24, w.Z0 + 19, w.Z0 + 22, night ? Pal.WarmLight : C(Ramp.Slate, 2));
                        quad(c - 0.4, c + 0.4, w.Z0 + 23, w.Z0 + 29, C(Ramp.Yellow, 2)); quad(c - 0.4, c + 0.4, w.Z0 + 27, w.Z0 + 29, C(Ramp.Dark, 1));
                    }
                    // the bars of the window over what is outside
                    quad((w.A + w.B) / 2 - 0.04, (w.A + w.B) / 2 + 0.04, w.Z0, w.Z1, C(Ramp.Wood, 1));
                    quad(w.A, w.B, w.Z1 - 10, w.Z1 - 8.8, C(Ramp.Wood, 1));
                }
                else if (w.Kind == PierWall.Departures)
                {
                    OnWall(g, w, Loc.T("SAILINGS"), 6, 1, C(Ramp.White, 3), 1);
                    if (rows.Count == 0) OnWall(g, w, Loc.T("NO BOATS NOW"), 8, 9, Pal.NeonYellow, 1);
                    for (int k = 0; k < rows.Count; k++)
                    {
                        FerryRow row = rows[k];
                        int rgb = life.Boarding && row.Number == n && f.Ms % 800 < 520 ? Pal.NeonGreen : Pal.NeonYellow;
                        OnWall(g, w, FerryShow.Clock(row.Leaves), 6, 9 + k * 6, rgb, 1);
                        OnWall(g, w, Loc.T(FerryShow.Places[row.Line]), 34, 9 + k * 6, rgb, 1);
                    }
                }
                else if (w.Kind == PierWall.Gate)
                {
                    bool open = life.Landing || life.Boarding;
                    double m = (w.A + w.B) / 2;
                    if (open)
                    {
                        g.Poly(night ? 0x182840 : C(Ramp.Sea, 2), WallQuad(g, true, w.A + 0.12, w.B - 0.12, 0, w.Z1 - 2));
                        g.Poly(C(Ramp.Wood, 2), WallQuad(g, true, w.A + 0.12, w.B - 0.12, 0, 7));                     // the gangway beyond
                        g.Poly(C(Ramp.White, night ? 1 : 3), WallQuad(g, true, w.A + 0.12, w.B - 0.12, 7, 22));       // the side of the boat
                        for (double a = w.A + 0.3; a < w.B - 0.4; a += 0.5) g.Poly(night ? Pal.WarmLight : C(Ramp.Slate, 2), WallQuad(g, true, a, a + 0.3, 12, 18));
                    }
                    else
                    {
                        g.Poly(C(Ramp.Sea, 2), WallQuad(g, true, w.A + 0.08, m - 0.03, 0, w.Z1 - 2)); g.Poly(C(Ramp.Sea, 2), WallQuad(g, true, m + 0.03, w.B - 0.08, 0, w.Z1 - 2));
                        foreach (double a in new[] { w.A + 0.4, m + 0.35 }) g.Poly(C(Ramp.Glass, 2), WallQuad(g, true, a, a + 0.4, 17, 28));
                    }
                    g.Poly(C(Ramp.Dark, 1), WallQuad(g, true, m - 0.3, m + 0.3, w.Z1 + 4, w.Z1 + 9));
                    g.Poly(open ? Pal.NeonGreen : Pal.NeonRed, WallQuad(g, true, m - 0.1, m + 0.1, w.Z1 + 5, w.Z1 + 8));
                }
                else if (w.Kind == PierWall.Clock)
                {
                    double m = (w.A + w.B) / 2, mid = (w.Z0 + w.Z1) / 2, hour = f.Hour % 12, minute = (f.Hour * 60) % 60;
                    Point c = OnFar(g, w, m, mid);
                    double ha = hour * Math.PI / 6, ma = minute * Math.PI / 30;
                    Point hp = OnFar(g, w, m + Math.Sin(ha) * 3.5 / 24.0, mid + Math.Cos(ha) * 3.5), mp = OnFar(g, w, m + Math.Sin(ma) * 5.5 / 24.0, mid + Math.Cos(ma) * 5.5);
                    g.Line(c.X, c.Y, hp.X, hp.Y, 0x14141C, 2);
                    g.Line(c.X, c.Y, mp.X, mp.Y, 0x14141C, 1);
                }
            }
        }

        static Sprite MakePierThing(RoomThing t)
        {
            switch (t.Kind)
            {
                case PierThing.Rail: return AsStationThing(t, RailThing.Barrier);
                case PierThing.Post: return AsStationThing(t, RailThing.GatePost);
                case PierThing.Machine: return AsStationThing(t, RailThing.Machine);
                case PierThing.Bar: return AsStationThing(t, RailThing.CafeBar);
                case PierThing.Table: return AsStationThing(t, RailThing.Table);
                case PierThing.Chair: return AsStationThing(t, RailThing.Chair);
                case PierThing.ChairBack: return AsStationThing(t, RailThing.ChairBack);
                case PierThing.Kiosk: return AsStationThing(t, RailThing.Kiosk);
                case PierThing.Plant: return AsStationThing(t, RailThing.Plant);
                case PierThing.Bin: return AsStationThing(t, RailThing.Bin);
            }
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), wood = RMat.Of(Ramp.Wood, 2), white = RMat.Of(Ramp.White, 3), red = RMat.Of(Ramp.Red, 2), dark = RMat.Of(Ramp.Dark, 1);
            switch (t.Kind)
            {
                // the long benches of a pier hall, painted the colour of the water so that they stand out from the boards
                case PierThing.Bench:
                    s.Box(RMat.Of(Ramp.Sea, 2), 0, w, 0.6, v - 0.6, 5, 7.4);
                    for (double a = 2; a < w - 2; a += Math.Max(6, (w - 6) / 3)) s.Box(dark, a, a + 2, 2, v - 2, 0, 5);
                    s.Box(white, 0, w, v - 1.6, v - 0.6, 6.4, 7.8);
                    break;
                case PierThing.BenchBack:
                    s.Box(RMat.Of(Ramp.Sea, 1), 0.4, w - 0.4, 0.6, v - 0.6, 7, h);
                    s.Box(white, 0, w, 0, v, h - 1.6, h);
                    break;
                case PierThing.Counter:
                    s.Box(RMat.Of(Ramp.Sea, 1), 0, w, 0, v, 0, 10); s.Box(wood, -0.8, w + 1.0, -0.6, v + 0.6, 10, 12);
                    for (double b = 0; b <= v - 1.4; b += (v - 1.4) / 4) s.Box(steel, 3, 4.4, b, b + 1.4, 12, h);
                    s.Box(RMat.Of(Ramp.Sea, 2), 2, 6, 0, v, h - 2.4, h);
                    for (double b = 12; b < v - 8; b += 26) { s.Box(white, w - 6, w - 2, b, b + 6, 12, 13); s.Box(RMat.Of(Ramp.Yellow, 2), w - 12, w - 8, b + 10, b + 14, 12, 13.4); }
                    break;
                case PierThing.Lifebuoy:
                    s.Box(wood, 0, w, 0, 2, 4, h);
                    for (int k = 0; k < 14; k++) { double a = k * Math.PI * 2 / 14; s.Sphere(k % 4 < 2 ? red : white, w / 2 + Math.Cos(a) * 5.4, 3.4, h - 8 + Math.Sin(a) * 5.4, 2.0); }
                    break;
                case PierThing.Cat:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2.6, v / 2.6);
                    s.Sphere(RMat.Of(Ramp.Orange, 2), w / 2 - 2, v / 2, 3, 3.6); s.Sphere(RMat.Of(Ramp.Orange, 2), w / 2 + 2, v / 2, 3.4, 3.2);
                    s.Sphere(RMat.Of(Ramp.Orange, 3), w / 2 + 4.4, v / 2 + 1.4, 5, 2.4);
                    s.Box(RMat.Of(Ramp.Orange, 1), w / 2 + 3.4, w / 2 + 4.4, v / 2 + 0.4, v / 2 + 1.2, 6.4, 8.4); s.Box(RMat.Of(Ramp.Orange, 1), w / 2 + 5, w / 2 + 6, v / 2 + 1.8, v / 2 + 2.6, 6.4, 8.4);
                    s.Box(RMat.Of(Ramp.Orange, 1), w / 2 - 8, w / 2 - 3, v / 2 + 2, v / 2 + 3.4, 0.5, 2);
                    break;
                case PierThing.Simit:
                    // the glass cart on two wheels with its rings of bread
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double a in new[] { 5.0, w - 5.0 }) { s.Frustum(dark, 'v', a, 4, v - 2.4, 2.4, 4, 4, 12); s.Frustum(steel, 'v', a, 4, v, 0.8, 1.4, 1.4, 8); }
                    s.Box(red, 0, w, 0, v, 5, 11); s.Box(white, 0, w, v - 0.4, v + 0.4, 7, 9);
                    foreach (double a in new[] { 0.4, w - 1.6 }) foreach (double b in new[] { 0.4, v - 1.6 }) s.Box(steel, a, a + 1.2, b, b + 1.2, 11, h - 2);
                    s.Box(red, -1, w + 1, -1, v + 1, h - 2, h);
                    for (double z = 11; z < h - 6; z += 4.4)
                        for (double a = 5; a < w - 3; a += 6.4) { s.Sphere(RMat.Of(Ramp.Orange, 1), a, v / 2 + 2, z + 2, 2.4); s.Sphere(RMat.Of(Ramp.Sand, 2), a, v / 2 + 2, z + 2.8, 1.4); }
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
