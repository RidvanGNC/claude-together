// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The two changing rooms of the sports hall: tiled floors with their showers, the shirts, mirrors, the board of tactics and the door back into the hall; the
    // lockers, benches, wash basins, the physiotherapist's table, towels, bags and balls. Each room has the colour of its side.
    static partial class WorldArt
    {
        static Ramp SideRamp(Interior r) { return r.Variant == 0 ? Ramp.Red : Ramp.Blue; }

        sealed class ChangingStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return SideRamp(r); }
            public override Ramp Rail(Interior r) { return Ramp.Slate; }
            public override void Floor(Iso g, Interior r) { ChangingFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { ChangingWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { ChangingLive(p, g, life.Room, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return ChangingGlass(items, g, t, box); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeChangingThing(r, t); }
            public override int Look(RoomPerson q) { return q.Role == GymLife.TeamA ? 11 : 12; }
        }

        static void ChangingFloor(Iso g, Interior r)
        {
            int tile = C(Ramp.Concrete, 2), joint = Pal.Light(tile, -0.13), pale = Pal.Light(tile, 0.12);
            g.Top(0, 0, 0, r.W, r.D, tile);
            for (int x = 0; x < r.W * 2; x++)
                for (int y = 0; y < r.D * 2; y++)
                    if (City.Hash(x, y, 611) % 5 == 0) g.Top(x * 0.5, y * 0.5, 0, 0.5, 0.5, pale);
            for (double i = 0.5; i < r.W; i += 0.5) g.Line(g.X(i, 0), g.Y(i, 0, 0), g.X(i, r.D), g.Y(i, r.D, 0), joint, 1);
            for (double j = 0.5; j < r.D; j += 0.5) g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), joint, 1);
            Ramp team = SideRamp(r);
            GymBox(g, 0.8, 0.8, r.W - 0.25, r.D - 0.25, C(team, 2));
            // the round mark of the side in the open part of the floor
            double ci = r.Variant == 0 ? 6.6 : 3.45, cj = r.Variant == 0 ? 5.2 : 5.9;
            g.Poly(C(team, 2), CircleOnFloor(g, ci, cj, 0.62));
            g.Poly(C(Ramp.White, 3), CircleOnFloor(g, ci, cj, 0.46));
            g.Poly(C(team, 1), CircleOnFloor(g, ci, cj, 0.3));
            // the wet floor of the showers with its curb and drains
            double a = r.Variant == 0 ? ChangingInterior.ShowerI0 : ChangingInterior.StallI0, deep = r.Variant == 0 ? ChangingInterior.ShowerJ1 : ChangingInterior.StallJ1;
            g.Top(a, 0, 0, r.W - a, deep, C(Ramp.Glass, 2));
            for (double i = a + 0.33; i < r.W; i += 0.33) g.Line(g.X(i, 0), g.Y(i, 0, 0), g.X(i, deep), g.Y(i, deep, 0), C(Ramp.Glass, 3), 1);
            for (double j = 0.33; j < deep; j += 0.33) g.Line(g.X(a, j), g.Y(a, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), C(Ramp.Glass, 3), 1);
            g.Top(a, deep, 0, r.W - a, 0.1, C(Ramp.Stone, 3));
            if (r.Variant == 0) { g.Top(8.55, 1.45, 0, 0.3, 0.3, C(Ramp.Slate, 1)); g.Top(8.62, 1.52, 0, 0.16, 0.16, C(Ramp.Dark, 1)); }
            else for (int k = 0; k < 3; k++) g.Top(ChangingInterior.StallI0 + k * ChangingInterior.StallWide + 0.58, 0.8, 0, 0.24, 0.24, C(Ramp.Slate, 0));
            // the mat before the door
            double door = r.Variant == 0 ? 5.65 : 4.95;
            g.Top(door - 0.48, 0.06, 0, 0.96, 0.6, C(Ramp.Slate, 0));
            g.Top(door - 0.38, 0.14, 0, 0.76, 0.44, C(Ramp.Slate, 1));
        }

        static void ChangingWallThing(Iso g, Interior r, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            Ramp team = SideRamp(r);
            switch (w.Kind)
            {
                case ChangingThing.Door:                                          // back into the hall
                    {
                        quad(w.A - 0.07, w.B + 0.07, 0, w.Z1 + 1.5, C(Ramp.Steel, 0));
                        quad(w.A, w.B, 0, w.Z1, C(Ramp.Wood, 2));
                        quad(w.A + 0.12, w.B - 0.12, 3, 15, C(Ramp.Wood, 1));
                        quad(w.A + 0.16, w.B - 0.16, 20, 31, C(Ramp.Slate, 1));
                        quad(w.A + 0.2, w.B - 0.2, 21, 30, C(Ramp.Glass, 2));
                        quad(w.B - 0.22, w.B - 0.13, 15, 18, C(Ramp.Yellow, 3));
                        quad(w.A - 0.07, w.B + 0.07, w.Z1 + 2.5, w.Z1 + 11, C(Ramp.Green, 1));
                        string text = Loc.T("HALL");
                        OnWall(g, w, text, (cols - PixelFont.Width(text)) / 2, -9, C(Ramp.White, 3), 1);
                        break;
                    }
                case ChangingThing.Jerseys:                                       // the shirts of the side on their rail, a number on each
                    {
                        quad(w.A - 0.1, w.B + 0.1, w.Z1 - 1.5, w.Z1, C(Ramp.Wood, 1));
                        int n = 0;
                        for (double s = w.A + 0.06; s + 0.46 <= w.B + 0.01; s += 0.66, n++)
                        {
                            double low = w.Z0 + (n % 2) * 0.8;
                            quad(s + 0.2, s + 0.28, w.Z1 - 4, w.Z1 - 1.5, C(Ramp.Steel, 1));
                            quad(s, s + 0.48, w.Z1 - 8.5, w.Z1 - 3.5, C(team, 2));                         // the shoulders and sleeves
                            quad(s + 0.08, s + 0.4, low, w.Z1 - 3.5, C(team, 2));
                            quad(s + 0.18, s + 0.3, w.Z1 - 4.8, w.Z1 - 3.5, C(team, 0));                   // the collar
                            quad(s + 0.08, s + 0.4, low, low + 1.2, C(Ramp.White, 3));
                            WallThing shirt = new WallThing(); shirt.North = w.North; shirt.A = s + 0.08; shirt.B = s + 0.4; shirt.Z0 = low; shirt.Z1 = w.Z1;
                            string number = (4 + n).ToString();
                            OnWall(g, shirt, number, (8 - PixelFont.Width(number)) / 2, 7, C(Ramp.White, 3), 1);
                        }
                        break;
                    }
                case ChangingThing.Shower:
                    {
                        double m = (w.A + w.B) / 2;
                        quad(w.A, w.B, 0, w.Z1 + 4, C(Ramp.Glass, 3));
                        for (double z = 7; z < w.Z1 + 4; z += 7) quad(w.A, w.B, z, z + 0.7, C(Ramp.Glass, 2));
                        quad(m - 0.03, m + 0.03, 16, w.Z1 - 2, C(Ramp.Steel, 0));                            // the pipe, the head and the tap
                        quad(m - 0.13, m + 0.13, w.Z1 - 4, w.Z1 - 1, C(Ramp.Steel, 1));
                        quad(m - 0.1, m + 0.1, w.Z1 - 5, w.Z1 - 4, C(Ramp.Dark, 2));
                        quad(m - 0.09, m + 0.09, 18, 22, C(Ramp.Steel, 0));
                        quad(m - 0.03, m + 0.03, 19, 21, C(Ramp.Blue, 2));
                        quad(w.A + 0.04, w.A + 0.2, 24, 25.2, C(Ramp.Steel, 1)); quad(w.A + 0.08, w.A + 0.15, 25.2, 28.5, C(Ramp.Green, 2));
                        break;
                    }
                case ChangingThing.Mirror:
                    {
                        quad(w.A - 0.07, w.B + 0.07, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 1));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 1));
                        for (double s = w.A + 0.2; s < w.B - 0.3; s += 0.9)
                            g.Poly(C(Ramp.Glass, 2), OnFar(g, w, s, w.Z0), OnFar(g, w, s + 0.22, w.Z0), OnFar(g, w, s + 0.55, w.Z1), OnFar(g, w, s + 0.33, w.Z1));
                        quad(w.A + 0.1, w.B - 0.1, w.Z1 + 3, w.Z1 + 5, Pal.WarmLight);                       // the strip of light over it
                        break;
                    }
                case ChangingThing.Board:                                         // the court drawn on a white board, the players as dots of two colours
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 0));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                        double a = w.A + 0.14, b = w.B - 0.14, z0 = w.Z0 + 3, z1 = w.Z1 - 3, m = (a + b) / 2;
                        Action<double, double, double, double> line = delegate(double s0, double h0, double s1, double h1) { Point p0 = OnFar(g, w, s0, h0), p1 = OnFar(g, w, s1, h1); g.Line(p0.X, p0.Y, p1.X, p1.Y, C(Ramp.Green, 1), 1); };
                        line(a, z0, b, z0); line(a, z1, b, z1); line(a, z0, a, z1); line(b, z0, b, z1); line(m, z0, m, z1);
                        for (int k = 0; k < 8; k++)
                        {
                            double t0 = k * Math.PI / 4, t1 = (k + 1) * Math.PI / 4;
                            line(m + Math.Cos(t0) * 0.17, (z0 + z1) / 2 + Math.Sin(t0) * 3.4, m + Math.Cos(t1) * 0.17, (z0 + z1) / 2 + Math.Sin(t1) * 3.4);
                        }
                        double[][] marks = { new[] { 0.16, 0.25 }, new[] { 0.3, 0.7 }, new[] { 0.36, 0.4 }, new[] { 0.64, 0.6 }, new[] { 0.72, 0.28 }, new[] { 0.86, 0.72 } };
                        for (int k = 0; k < marks.Length; k++)
                        {
                            Point q = OnFar(g, w, a + (b - a) * marks[k][0], z0 + (z1 - z0) * marks[k][1]);
                            g.P.R(q.X - 1, q.Y - 1, 2, 2, C(k < 3 ? Ramp.Red : Ramp.Blue, 2));
                        }
                        line(a + (b - a) * 0.38, z0 + (z1 - z0) * 0.42, a + (b - a) * 0.62, z0 + (z1 - z0) * 0.58);      // the pass that is meant
                        quad(w.A + 0.3, w.A + 0.7, w.Z0 - 2.5, w.Z0 - 1.5, C(Ramp.Red, 2));
                        break;
                    }
                case ChangingThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Slate, 0));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
            }
        }

        // the clock, and a drop that falls from a shower now and then
        static void ChangingLive(Px p, Iso g, Interior r, AnimFrame f)
        {
            int n = 0;
            foreach (WallThing w in r.Walls)
            {
                if (w.Kind == ChangingThing.Clock) ClockHands(p, g, w, f.Hour);
                else if (w.Kind == ChangingThing.Shower)
                {
                    double m = (w.A + w.B) / 2, z = w.Z1 - 6 - (f.Ms + 530 * n++) % 1900 / 10.0;
                    if (z > 0) p.R(g.X(m, 0.1), g.Y(m, 0.1, z), 1, 2, C(Ramp.Glass, 1));
                    else if (z > -9) p.R(g.X(m, 0.14) - 2, g.Y(m, 0.14, 0), 5, 1, C(Ramp.White, 3));
                }
            }
        }

        // the screens of the showers: a tiled foot and frosted glass above, drawn each picture so one sees through
        static bool ChangingGlass(List<Item> items, Iso g, RoomThing t, Box3 box)
        {
            if (t.Kind != ChangingThing.Partition) return false;
            RoomThing tt = t;
            items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
            {
                double m = (tt.I0 + tt.I1) / 2, top = tt.Z1;
                g.Box(tt.I0, tt.J0, 0, tt.I1 - tt.I0, tt.J1 - tt.J0, 11, Ramp.Glass);
                g.Box(tt.I0, tt.J0, 11, tt.I1 - tt.I0, tt.J1 - tt.J0, 2, Ramp.Stone);
                Glaze(p.G, C(Ramp.Glass, 3), 105, g.Pt(m, tt.J0, top), g.Pt(m, tt.J1, top), g.Pt(m, tt.J1, 13), g.Pt(m, tt.J0, 13));
                g.Line(g.X(m, tt.J0), g.Y(m, tt.J0, top), g.X(m, tt.J1), g.Y(m, tt.J1, top), C(Ramp.Steel, 3), 1);
                foreach (double j in new[] { tt.J0, tt.J1 }) g.Line(g.X(m, j), g.Y(m, j, 13), g.X(m, j), g.Y(m, j, top + 1), C(Ramp.Steel, 1), 1);
                g.Line(g.X(m, tt.J0 + 0.25), g.Y(m, tt.J0 + 0.25, 16), g.X(m, tt.J0 + 0.7), g.Y(m, tt.J0 + 0.7, top - 3), C(Ramp.White, 3), 1);
            }));
            return true;
        }

        static Sprite MakeChangingThing(Interior r, RoomThing t)
        {
            if (t.Kind == ChangingThing.Water) return MakeBankThing(Like(t, BankThing.Water, 0));
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            bool alongI = t.I1 - t.I0 > t.J1 - t.J0;
            double len = alongI ? w : v, dep = alongI ? v : w;
            RayScene s = new RayScene();
            Ramp side = SideRamp(r);
            RMat steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), wood = RMat.Of(Ramp.Wood), woodLight = RMat.Of(Ramp.Wood, 1),
                 team = RMat.Of(side), teamLight = RMat.Of(side, 1), teamDark = RMat.Of(side, -1);
            // a box along the thing's length (a) and across its depth (d), whichever way it stands; its front is at d = dep
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (alongI) s.Box(m, a0, a1, d0, d1, z0, z1); else s.Box(m, d0, d1, a0, a1, z0, z1);
            };
            switch (t.Kind)
            {
                case ChangingThing.Locker:
                    {
                        box(teamDark, 0.2, len - 0.2, 0, dep - 1.6, 0, h);
                        box(steel, 0, len, 0, dep - 0.8, h, h + 1.2);
                        if (t.Seed % 3 != 2)
                        {
                            box(team, 1.1, len - 1.1, dep - 1.6, dep - 0.8, 2, h - 1.6);
                            for (int k = 0; k < 3; k++) box(dark, 4, len - 4, dep - 0.8, dep - 0.6, h - 5 - k * 2.2, h - 4 - k * 2.2);
                            box(white, len - 4.6, len - 3.2, dep - 0.8, dep, 12, 16);
                            box(teamLight, 3, len - 3, dep - 0.8, dep - 0.6, 3.6, 4.6);
                        }
                        else
                        {
                            // standing open: a shirt on its peg, boots below, the door swung out
                            box(dark, 1.4, len - 1.4, dep - 1.6, dep - 1.3, 2, h - 1.6);
                            box(steel, 1.4, len - 1.4, dep - 1.3, dep - 0.7, h - 8.6, h - 7.6);
                            box(white, 5, len - 5, dep - 1.3, dep - 0.8, 9, 19); box(white, 3.4, len - 3.4, dep - 1.3, dep - 0.9, 15, 19);
                            box(team, 5, len - 5, dep - 0.8, dep - 0.7, 12, 13.6);
                            box(dark, 3.4, 7, dep - 1.3, dep + 0.8, 2, 4.2); box(dark, len - 7, len - 3.4, dep - 1.3, dep + 0.8, 2, 4.2);
                            box(team, -0.2, 0.9, dep - 0.8, dep + 4.6, 2, h - 1.6);
                        }
                        break;
                    }
                case ChangingThing.Bench:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double a in new[] { 2.0, len / 2 - 0.7, len - 3.4 }) { box(shade, a, a + 1.4, 2.4, dep - 2.4, 0, 4.4); box(shade, a - 0.8, a + 2.2, 1.4, dep - 1.4, 0, 1); }
                    box(wood, 0, len, 1, dep / 2 - 0.4, 4.4, 6); box(woodLight, 0, len, dep / 2 + 0.4, dep - 1, 4.4, 6);
                    if (t.Seed == 1) { box(white, len - 7.5, len - 1.5, 2, dep - 2, 6, 7.4); box(team, len - 7.5, len - 6, 2, dep - 2, 7.4, 7.8); }
                    break;
                case ChangingThing.Sinks:
                    {
                        box(white, 0, len, 0, dep - 1.8, 0, 9);
                        for (double a = len / 6; a < len; a += len / 3) { box(shade, a - 0.6, a + 0.6, dep - 1.8, dep - 1.4, 1, 8); box(steel, a - 4, a - 2.6, dep - 1.8, dep - 1.3, 5, 6.4); }
                        box(RMat.Of(Ramp.Stone, 1), -0.4, len + 0.4, 0, dep, 9, 11);
                        for (int k = 0; k < 3; k++)
                        {
                            double c = 14 + k * 22;
                            box(white, c - 7, c + 7, 3, dep - 1.4, 11, 11.8); box(RMat.Of(Ramp.Glass, -1), c - 5.4, c + 5.4, 4.4, dep - 2.8, 11.8, 12);
                            box(steel, c - 0.9, c + 0.9, 0.6, 2.2, 11, 16); box(steel, c - 0.9, c + 0.9, 2.2, 5.4, 14.6, 16);
                        }
                        box(RMat.Of(Ramp.Orange), len - 4.4, len - 2.4, 4, 6, 11, 15.6); box(RMat.Of(Ramp.Green), 2, 4, 3.4, 5.4, 11, 14);
                        break;
                    }
                case ChangingThing.Physio:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2);
                    foreach (double a in new[] { 2.0, len - 4 }) foreach (double d in new[] { 2.0, dep - 4 }) box(steel, a, a + 2, d, d + 2, 0, 8);
                    box(shade, 2, len - 2, dep / 2 - 0.8, dep / 2 + 0.8, 2.4, 3.6);
                    box(dark, 0.6, len - 0.6, 1.4, dep - 1.4, 7, 8.4);
                    box(RMat.Of(Ramp.Blue), 0, len, 1, dep - 1, 8.4, 11.4);
                    box(RMat.Of(Ramp.Blue, 1), 1.4, 11, 3, dep - 3, 11.4, 13.2);
                    box(white, len - 17, len - 9, 1, dep - 0.8, 11.4, 12.4);
                    break;
                case ChangingThing.Towels:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        foreach (double a in new[] { 0.0, len - 1.4 }) foreach (double d in new[] { 0.0, dep - 1.4 }) box(wood, a, a + 1.4, d, d + 1.4, 0, h);
                        int n = 0;
                        foreach (double z in new[] { 2.0, 10.0, 18.0 })
                        {
                            box(woodLight, 0, len, 0.2, dep - 0.2, z, z + 1.2);
                            for (double a = 2; a + 8 <= len - 1; a += 10, n++)
                                for (int k = 0; k < (z > 15 ? 2 : 3); k++) box((n + k) % 4 == 0 ? team : ((n + k) % 4 == 2 ? RMat.Of(Ramp.Glass) : white), a, a + 8, 1.6, dep - 1.2 - (k % 2) * 0.6, z + 1.2 + k * 1.7, z + 2.7 + k * 1.7);
                        }
                        break;
                    }
                case ChangingThing.KitBag:
                    {
                        RMat cloth = t.Seed == 0 ? team : RMat.Of(Ramp.Dark, 2);
                        s.Shadow(w / 2 + 1, v / 2 + 1.4, w / 2, v / 2);
                        box(cloth, 1, len - 1, 1, dep - 1, 0, h - 2.4);
                        box(cloth, 2.4, len - 2.4, 2.2, dep - 2.2, h - 2.4, h - 0.8);
                        box(white, 1, len - 1, dep - 1, dep - 0.7, 2.2, 3.4);
                        box(t.Seed == 0 ? teamDark : team, 6, len - 6, dep - 1, dep - 0.4, 0.8, 2.2);
                        box(dark, 5.4, 6.6, dep / 2 - 0.6, dep / 2 + 0.6, h - 0.8, h + 1.4); box(dark, len - 6.6, len - 5.4, dep / 2 - 0.6, dep / 2 + 0.6, h - 0.8, h + 1.4);
                        box(dark, 5.4, len - 5.4, dep / 2 - 0.6, dep / 2 + 0.6, h + 1.4, h + 2.2);
                        break;
                    }
                case ChangingThing.Balls:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 0.0, w - 1.4 }) foreach (double q in new[] { 0.0, v - 1.4 }) s.Box(shade, u, u + 1.4, q, q + 1.4, 0, h);
                        s.Box(shade, 0, w, 0, v, 1, 2.4);
                        RMat a = t.Seed == 0 ? RMat.Of(Ramp.Orange) : white;
                        s.Sphere(a, 5.4, 5.4, 6, 3.6); s.Sphere(t.Seed == 0 ? a : RMat.Of(Ramp.Yellow), w - 5.4, 6, 6, 3.6); s.Sphere(a, 6, v - 5.4, 6, 3.6); s.Sphere(a, w - 6, v - 5, 6.4, 3.6);
                        s.Sphere(t.Seed == 0 ? white : a, w / 2, v / 2, 11.4, 3.6);
                        s.Box(steel, 0, w, v - 1.1, v - 0.3, h - 1.2, h); s.Box(steel, w - 1.1, w - 0.3, 0, v, h - 1.2, h); s.Box(steel, 0, w, 0.3, 1.1, h - 1.2, h); s.Box(steel, 0.3, 1.1, 0, v, h - 1.2, h);
                        for (double u = 4.6; u < w - 3; u += 4.8) s.Box(Smooth(Ramp.Steel), u, u + 0.6, v - 0.9, v - 0.4, 2.4, h - 1.2);
                        break;
                    }
                case ChangingThing.Laundry:
                    s.Shadow(w / 2 + 1, v / 2 + 1, 7, 6.4);
                    s.Frustum(woodLight, 'z', w / 2, v / 2, 0, h - 2.6, 5.4, 6.8, 10);
                    s.Frustum(wood, 'z', w / 2, v / 2, h - 2.6, 1.4, 7.2, 7.2, 10);
                    s.Sphere(white, w / 2 - 2.2, v / 2 - 0.6, h - 2, 3.6); s.Sphere(team, w / 2 + 2.4, v / 2 + 1.2, h - 2.6, 3.2); s.Sphere(t.Seed == 0 ? RMat.Of(Ramp.Glass) : white, w / 2 + 0.4, v / 2 - 3, h - 2.8, 2.8);
                    break;
                default:
                    s.Box(RMat.Of(Ramp.Concrete), 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
