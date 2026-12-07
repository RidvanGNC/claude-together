// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The hall of the coach terminal inside: terrazzo, the ticket offices of the four companies in their own colours, the board of departures (the same timetable as the coaches
    // outside), left luggage, the tea corner on its boards, and the furniture it shares with the railway station.
    static partial class WorldArt
    {
        static readonly Ramp[] CoachColour = { Ramp.Sea, Ramp.Red, Ramp.Slate, Ramp.Green };

        sealed class CoachStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Terra; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { CoachHallFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { CoachWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { CoachHallLive(g, life.Room, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeCoachThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case CoachHallLife.Clerk: case CoachHallLife.Info: return Casting.Staff;
                    case CoachHallLife.Guard: return Casting.Guard;
                    case CoachHallLife.Barista: return Casting.Waiter;
                    case CoachHallLife.Seller: case CoachHallLife.Keeper: return Casting.Assistant;
                    default: return 0;
                }
            }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face)
            {
                if (who.Carry != CoachHallLife.Cup) { base.Held(p, who, fx, fy, face); return; }
                int dx = face == Facing.Left ? -4 : 3;
                p.R(fx + dx, fy - 8, 2, 3, C(Ramp.Orange, 1)); p.R(fx + dx, fy - 8, 2, 1, C(Ramp.White, 3)); p.R(fx + dx - 1, fy - 5, 4, 1, C(Ramp.White, 2));       // a glass of tea on its saucer
            }
        }

        static void CoachHallFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Stone, 3), C(Ramp.Cream, 2), C(Ramp.Stone, 2));
            for (int k = 0; k < 260; k++) g.Top((City.Hash(k, 1, 88) % (r.W * 20)) / 20.0, (City.Hash(k, 2, 88) % (r.D * 20)) / 20.0, 0, 0.07, 0.07, C(k % 2 == 0 ? Ramp.Terra : Ramp.Stone, k % 2 == 0 ? 2 : 1));     // terrazzo
            // the boards of the tea corner
            g.Top(20.8, 5.2, 0, r.W - 20.8, 8.6, C(Ramp.Wood, 3));
            for (double j = 5.2; j < 13.7; j += 0.45) g.Top(20.8, j, 0, r.W - 20.8, 0.05, C(Ramp.Wood, 1));
            for (int k = 0; k < 4; k++)
            {
                double c = CoachInterior.CounterI[k];
                g.Top(c - 2.2, 2.4, 0, 4.4, 0.35, C(CoachColour[k], 2));                                   // each office has its colour before it
                for (int side = -1; side <= 1; side += 2) g.Top(c + side * 0.9 - 0.2, 3.4, 0, 0.4, 0.12, C(Ramp.Yellow, 2));
            }
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(14.85, 6.0, 0, 0.3, r.D - 7.2, C(Ramp.Yellow, 2));                                       // the guide line from the door
            g.Top(r.DoorFrom, r.D - 0.7, 0, doorW, 0.7, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.58, 0, doorW - 0.3, 0.45, C(Ramp.Red, 1));
        }

        static void CoachWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double m = (w.A + w.B) / 2;
            switch (w.Kind)
            {
                case CoachWall.Company:
                    {
                        Ramp colour = CoachColour[w.Seed % 4];
                        quad(w.A, w.B, w.Z0, w.Z1, C(colour, 0)); quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(colour, 1));
                        string name = CoachBrand(w.Seed).Name.ToUpperInvariant();
                        int col = (int)Math.Round(((w.B - w.A) * Iso.HW - PixelFont.Width(name) * 2) / 2);
                        OnWall(g, w, name, Math.Max(2, col), 6, C(Ramp.White, 3), 2);
                        // the price list below the name
                        for (int k = 0; k < 3; k++) { quad(w.A + 0.5 + k * 1.35, w.A + 1.5 + k * 1.35, 17, 27, C(Ramp.White, 3)); for (int z = 19; z < 26; z += 3) quad(w.A + 0.6 + k * 1.35, w.A + 1.4 + k * 1.35, z, z + 1, C(Ramp.Stone, 0)); }
                        break;
                    }
                case CoachWall.Departures:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 0)); quad(w.A, w.B, w.Z0, w.Z1, 0x101820);
                    quad(w.A, w.B, w.Z1 - 7, w.Z1, C(Ramp.Blue, 0));
                    break;
                case CoachWall.Luggage:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 0));
                    for (int k = 0; k < 6; k++)
                    {
                        double a = w.A + 0.1 + k * (w.B - w.A - 0.2) / 6;
                        Ramp bag = new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Slate }[City.Hash(k, 7, 91) % 5];
                        quad(a, a + 0.3, w.Z0 + 1, w.Z0 + 4 + City.Hash(k, 8, 91) % 4, C(bag, 2));
                        quad(a + 0.04, a + 0.34, w.Z0 + 10, w.Z0 + 12 + City.Hash(k, 9, 91) % 3, C(bag, 1));
                    }
                    quad(w.A, w.B, w.Z0 + 8.5, w.Z0 + 10, C(Ramp.Wood, 2));
                    break;
                case CoachWall.WcDoor:
                case CoachWall.PrayerDoor:
                    {
                        bool wc = w.Kind == CoachWall.WcDoor;
                        quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 2, C(Ramp.Steel, 2)); quad(w.A, w.B, 0, w.Z1, wc ? C(Ramp.Blue, 1) : C(Ramp.Wood, 1));
                        quad(w.B - 0.3, w.B - 0.16, 16, 22, C(Ramp.Steel, 3));
                        string text = wc ? "WC" : Loc.T("PRAYER ROOM");
                        int col = (int)Math.Round(((w.B - w.A) * Iso.HW - PixelFont.Width(text)) / 2);
                        if (!wc) quad(w.A - 0.35, w.B + 0.35, w.Z1 + 3, w.Z1 + 11, C(Ramp.Green, 1));
                        if (wc) OnWall(g, w, text, Math.Max(1, col), 8, C(Ramp.White, 3), 1);
                        else OnWall(g, w, text, col, -9, C(Ramp.White, 3), 1);
                        break;
                    }
                case CoachWall.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, m, (w.Z0 + w.Z1) / 2, 8.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, m, (w.Z0 + w.Z1) / 2, 7.0));
                    break;
                case CoachWall.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    for (double a = w.A + 0.85; a < w.B - 0.2; a += 0.85) quad(a - 0.03, a + 0.03, w.Z0, w.Z1, C(Ramp.Steel, 1));
                    break;
            }
        }

        // the departures on the left wall, read from the same timetable as the coaches on the apron, and the hands of the clock
        static void CoachHallLive(Iso g, Interior r, AnimFrame f)
        {
            double seconds = f.Hour * 3600.0;
            List<CoachRow> rows = CoachShow.Board(seconds, 3);
            foreach (WallThing w in r.Walls)
            {
                if (w.Kind == CoachWall.Departures)
                {
                    OnWall(g, w, Loc.T("COACH DEPARTURES"), 6, 1, C(Ramp.White, 3), 1);
                    for (int k = 0; k < rows.Count; k++)
                    {
                        CoachRow row = rows[k];
                        int rgb = row.Departs - seconds < 60 && f.Ms % 800 < 520 ? Pal.NeonGreen : Pal.NeonYellow;
                        OnWall(g, w, CoachShow.Clock(row.Departs), 6, 9 + k * 6, rgb, 1);
                        OnWall(g, w, (row.Bay + 1).ToString(), 30, 9 + k * 6, rgb, 1);
                        OnWall(g, w, row.Town, 42, 9 + k * 6, rgb, 1);
                        OnWall(g, w, CoachBrand(row.Company).Name.ToUpperInvariant(), 86, 9 + k * 6, rgb, 1);
                    }
                }
                else if (w.Kind == CoachWall.Clock)
                {
                    double m = (w.A + w.B) / 2, mid = (w.Z0 + w.Z1) / 2, hour = f.Hour % 12, minute = (f.Hour * 60) % 60;
                    Point c = OnFar(g, w, m, mid);
                    double ha = hour * Math.PI / 6, ma = minute * Math.PI / 30;
                    Point hp = OnFar(g, w, m - Math.Sin(ha) * 3.5 / 24.0, mid + Math.Cos(ha) * 3.5), mp = OnFar(g, w, m - Math.Sin(ma) * 5.5 / 24.0, mid + Math.Cos(ma) * 5.5);
                    g.Line(c.X, c.Y, hp.X, hp.Y, 0x14141C, 2);
                    g.Line(c.X, c.Y, mp.X, mp.Y, 0x14141C, 1);
                }
            }
        }

        // furniture the station also has is made by its maker, from a copy with the station's number for the same thing
        static Sprite AsStationThing(RoomThing t, int kind)
        {
            RoomThing c = new RoomThing();
            c.Kind = kind; c.Seed = t.Seed; c.I0 = t.I0; c.I1 = t.I1; c.J0 = t.J0; c.J1 = t.J1; c.Z0 = t.Z0; c.Z1 = t.Z1;
            return MakeStationThing(c);
        }

        static Sprite MakeCoachThing(RoomThing t)
        {
            switch (t.Kind)
            {
                case CoachThing.Bench: return AsStationThing(t, RailThing.Bench);
                case CoachThing.BenchBack: return AsStationThing(t, RailThing.BenchBack);
                case CoachThing.Bar: return AsStationThing(t, RailThing.CafeBar);
                case CoachThing.Table: return AsStationThing(t, RailThing.Table);
                case CoachThing.Chair: return AsStationThing(t, RailThing.Chair);
                case CoachThing.ChairBack: return AsStationThing(t, RailThing.ChairBack);
                case CoachThing.Kiosk: return AsStationThing(t, RailThing.Kiosk);
                case CoachThing.Info: return AsStationThing(t, RailThing.Info);
                case CoachThing.Machine: return AsStationThing(t, RailThing.Machine);
                case CoachThing.Plant: return AsStationThing(t, RailThing.Plant);
                case CoachThing.Bin: return AsStationThing(t, RailThing.Bin);
                case CoachThing.Vending: return AsStationThing(t, RailThing.Vending);
            }
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White, 3), wood = RMat.Of(Ramp.Wood, 2);
            switch (t.Kind)
            {
                case CoachThing.Counter:
                    {
                        Ramp colour = CoachColour[t.Seed % 4];
                        s.Box(RMat.Of(colour, 1), 0, w, 0, v, 0, 10); s.Box(wood, -0.8, w + 0.8, -0.6, v + 0.8, 10, 12);
                        s.Box(white, 2, w - 2, v - 0.4, v + 0.6, 4, 6);
                        for (double a = 0; a <= w - 1.4; a += (w - 1.4) / 2) s.Box(steel, a, a + 1.4, v - 4, v - 2.6, 12, h);       // the posts of the windows
                        s.Box(RMat.Of(colour, 2), 0, w, v - 5, v - 2, h - 2.4, h);
                        foreach (double a in new[] { w * 0.3, w * 0.7 })
                        {
                            s.Box(dark, a - 6, a + 6, 2, 4, 12, 20); s.Box(RMat.Lamp(0x9FE0FF), a - 5, a + 5, 4, 4.4, 13, 19);      // the clerk's screen
                            s.Box(white, a + 9, a + 14, v - 7, v - 3, 12, 12.8);                                                   // tickets
                        }
                        break;
                    }
                case CoachThing.Luggage:
                    s.Box(RMat.Of(Ramp.Wood, 1), 0, w, 0, v, 0, 11); s.Box(RMat.Of(Ramp.Wood, 3), -0.8, w + 0.8, -0.8, v + 0.8, 11, 13);
                    s.Box(RMat.Of(Ramp.Red, 2), 3, w - 3, 8, 22, 13, 19); s.Box(dark, 6, w - 6, 13, 17, 19, 20.4);
                    s.Box(white, 4, w - 4, v - 20, v - 12, 13, 14);                                                                // the ledger of labels
                    break;
                case CoachThing.Shelves:
                    s.Box(RMat.Of(Ramp.Wood, 0), 0, 2, 0, v, 0, h); s.Box(RMat.Of(Ramp.Wood, 0), 0, w, 0, 1.4, 0, h); s.Box(RMat.Of(Ramp.Wood, 0), 0, w, v - 1.4, v, 0, h);
                    foreach (double z in new[] { 1.0, 11.0, 21.0 })
                    {
                        s.Box(wood, 0, w, 0, v, z - 1, z);
                        for (int k = 0; k < 3; k++)
                        {
                            Ramp bag = new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Slate }[City.Hash(k, (int)z, 93) % 5];
                            double b = 3 + k * (v - 5) / 3;
                            s.Box(RMat.Of(bag, 2), 5, w - 3, b, b + (v - 5) / 3 - 2, z, z + 5 + City.Hash(k, (int)z, 94) % 3);
                        }
                    }
                    break;
                case CoachThing.Cases:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Blue, 1), 1, w * 0.55, 2, v - 4, 0, 8); s.Box(RMat.Of(Ramp.Red, 2), w * 0.6, w - 1, 4, v - 2, 0, 10);
                    s.Box(RMat.Of(Ramp.Green, 2), 4, w * 0.45, 4, v - 7, 8, h); s.Box(dark, w * 0.18, w * 0.3, v / 2 - 3, v / 2 - 1, h, h + 2);
                    s.Box(dark, w * 0.72, w * 0.86, v / 2, v / 2 + 2, 10, 12.4);
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
