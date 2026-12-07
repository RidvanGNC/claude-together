// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The church inside: a floor of stone slabs with a red carpet in the sanctuary and down the aisle, tall windows of coloured geometric glass (no figures, no letters) whose
    // light moves across the floor through the day, a round window over the altar, a painted band, and the furniture (it is in this file too). Candles glow after dark.
    static partial class WorldArt
    {
        sealed class ChurchStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Wood; }
            public override Ramp Rail(Interior r) { return Ramp.Stone; }
            public override void Floor(Iso g, Interior r) { ChurchFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { ChurchWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { ChurchLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return ChurchThingItem(items, g, (ChurchLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeChurchThing(t); }
            public override int Look(RoomPerson q) { return 0; }
            public override CharacterLook Cast(RoomPerson q) { return q.Guest != null ? Casting.Worker(q.Guest, q.Style) : Casting.Churchgoer(q.Style, q.Role); }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                PoseKind pose = q.Walking ? PoseKind.Walk : (q.Posture == (int)Posture.Standing ? PoseKind.Fold : (q.Posture == (int)Posture.Kneeling ? PoseKind.Kneel : (q.Sitting ? PoseKind.Sit : PoseKind.Stand)));
                frame = pose == PoseKind.Walk ? Posing.FrameAt(pose, q.Walked, 0) : 0;
                return pose;
            }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face) { }
        }

        static readonly Ramp[] ChurchGlass = { Ramp.Blue, Ramp.Red, Ramp.Yellow, Ramp.Green, Ramp.Orange, Ramp.Sea };

        // ---------- the floor ----------

        static void ChurchFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 0.75, C(Ramp.Stone, 3), C(Ramp.Stone, 2), C(Ramp.Stone, 1));
            // the carpet of the sanctuary with a border, and the runner down the aisle
            g.Top(3.0, 0.1, 0, 9.0, 4.3, C(Ramp.Red, 1)); g.Top(3.2, 0.3, 0, 8.6, 3.9, C(Ramp.Red, 2));
            g.Top(3.0, 0.1, 0, 9.0, 0.14, C(Ramp.Yellow, 1)); g.Top(3.0, 4.26, 0, 9.0, 0.14, C(Ramp.Yellow, 1)); g.Top(3.0, 0.1, 0, 0.14, 4.3, C(Ramp.Yellow, 1)); g.Top(11.86, 0.1, 0, 0.14, 4.3, C(Ramp.Yellow, 1));
            for (double i = 3.7; i < 11.6; i += 0.8) g.Top(i, 1.7, 0, 0.3, 0.3, C(Ramp.Yellow, 0));
            g.Top(6.5, 4.5, 0, 2.0, r.D - 4.5, C(Ramp.Red, 1)); g.Top(6.65, 4.5, 0, 1.7, r.D - 4.5, C(Ramp.Red, 2));
            g.Top(6.5, 4.5, 0, 0.1, r.D - 4.5, C(Ramp.Yellow, 1)); g.Top(8.4, 4.5, 0, 0.1, r.D - 4.5, C(Ramp.Yellow, 1));
            for (double j = 5.2; j < r.D - 1; j += 0.8) g.Top(7.35, j, 0, 0.3, 0.3, C(Ramp.Yellow, 0));
            // the mat at the door
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Wood, 1)); g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Wood, 2));
        }

        // ---------- the far walls ----------

        static Ramp PaneOf(int index, int col) { return ChurchGlass[City.Hash(index * 7 + col, 3, 351) % ChurchGlass.Length]; }

        static void ChurchWallThing(Iso g, WallThing w)
        {
            bool night = Pal.Night || roomLight.StartsWith("n");
            int index = (int)(w.A * 10) + (w.North ? 1 : 2);
            if (w.Kind == ChurchThing.Window)
            {
                double spring = w.Z1 - (w.B - w.A) * 24 * 0.55;
                g.Poly(C(Ramp.Stone, 3), Arch(g, w, w.A - 0.07, w.B + 0.07, w.Z0 - 2, spring + 0.5, w.Z1 + 2.5));
                g.Poly(night ? 0x141A30 : C(PaneOf(index, 9), 2), Arch(g, w, w.A, w.B, w.Z0, spring, w.Z1));
                int cols = 3;
                double cw = (w.B - w.A) / cols, rh = (spring - w.Z0) / 3;
                for (int c = 0; c < cols; c++)
                    for (int rr = 0; rr < 3; rr++)
                    {
                        Ramp colour = PaneOf(index + rr, c);
                        int rgb = night ? Pal.Light(C(colour, 0), -0.4) : C(colour, 2 + (c + rr) % 2);
                        g.Poly(rgb, WallQuad(g, w.North, w.A + c * cw + 0.025, w.A + (c + 1) * cw - 0.025, w.Z0 + rr * rh + 0.6, w.Z0 + (rr + 1) * rh - 0.6));
                    }
                // the little wheel in the point of the arch
                Point o = OnFar(g, w, (w.A + w.B) / 2, spring + (w.Z1 - spring) * 0.4);
                g.P.R(o.X - 1, o.Y - 1, 3, 3, night ? 0x2A3050 : C(Ramp.Yellow, 3));
                return;
            }
            if (w.Kind == ChurchThing.Rose)
            {
                double mid = (w.A + w.B) / 2, zc = (w.Z0 + w.Z1) / 2, radius = (w.Z1 - w.Z0) / 2;
                g.Poly(C(Ramp.Stone, 3), Round(g, w, mid, zc, radius + 3));
                for (int k = 0; k < 12; k++)
                {
                    double a0 = k * Math.PI / 6, a1 = (k + 1) * Math.PI / 6;
                    List<Point> pts = new List<Point>();
                    pts.Add(OnFar(g, w, mid + Math.Cos(a0) * radius * 0.22 / 24, zc + Math.Sin(a0) * radius * 0.22));
                    for (int s = 0; s <= 4; s++) { double t = a0 + (a1 - a0) * s / 4; pts.Add(OnFar(g, w, mid + Math.Cos(t) * radius * 0.96 / 24, zc + Math.Sin(t) * radius * 0.96)); }
                    pts.Add(OnFar(g, w, mid + Math.Cos(a1) * radius * 0.22 / 24, zc + Math.Sin(a1) * radius * 0.22));
                    Ramp colour = ChurchGlass[(k * 5 + 1) % ChurchGlass.Length];
                    g.Poly(night ? Pal.Light(C(colour, 0), -0.4) : C(colour, k % 2 == 0 ? 2 : 3), pts.ToArray());
                }
                g.Poly(C(Ramp.Stone, 3), Round(g, w, mid, zc, radius * 0.2));
                for (int k = 0; k < 6; k++) { double t = k * Math.PI / 3 + Math.PI / 6; Point a = OnFar(g, w, mid, zc), b = OnFar(g, w, mid + Math.Cos(t) * radius / 24, zc + Math.Sin(t) * radius); g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Stone, 3), 1); }
                return;
            }
            // the painted band: a gold line, and diamonds in red and blue between two thin lines
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
            quad(w.A, w.B, w.Z0, w.Z0 + 0.8, C(Ramp.Yellow, 1)); quad(w.A, w.B, w.Z1 - 0.8, w.Z1, C(Ramp.Yellow, 1));
            for (double a = w.A + 0.2; a < w.B - 0.3; a += 0.6)
            {
                int k = (int)((a - w.A) / 0.6);
                Point m = OnFar(g, w, a + 0.2, (w.Z0 + w.Z1) / 2);
                Point t = OnFar(g, w, a + 0.2, w.Z1 - 1.3), b2 = OnFar(g, w, a + 0.2, w.Z0 + 1.3), l = OnFar(g, w, a, (w.Z0 + w.Z1) / 2), r2 = OnFar(g, w, a + 0.4, (w.Z0 + w.Z1) / 2);
                g.Poly(k % 2 == 0 ? C(Ramp.Red, 2) : C(Ramp.Blue, 2), t, r2, b2, l);
                g.P.P(m.X, m.Y, C(Ramp.Yellow, 3));
            }
        }

        // ---------- what is drawn every picture ----------

        static void ChurchLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6.5 || hour >= 19;
            double day = Math.Max(0, Math.Min(1, (hour - 7.0) / 1.5)) * Math.Max(0, Math.Min(1, (18.8 - hour) / 1.5));
            int index = 0;
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != ChurchThing.Window && w.Kind != ChurchThing.Rose) continue;
                index++;
                if (day <= 0.02) continue;
                // the light of the windows lies on the floor in the colours of the glass; through the day it lengthens and shortens and slides along the wall
                double reach = 1.6 + 4.2 * Math.Min(1, Math.Abs(hour - 12.5) / 5.0), slide = (hour - 12.5) * 0.42;
                int alpha = (int)(46 * day);
                if (w.Kind == ChurchThing.Rose)
                {
                    double mid = (w.A + w.B) / 2;
                    Glaze(p.G, C(ChurchGlass[1], 3), alpha, g.Pt(mid - 0.8, 0.5, 0), g.Pt(mid + 0.8, 0.5, 0), g.Pt(mid + 0.8 + slide, 0.5 + reach * 0.8, 0), g.Pt(mid - 0.8 + slide, 0.5 + reach * 0.8, 0));
                    continue;
                }
                int cols = 3;
                double cw = (w.B - w.A) / cols;
                for (int c = 0; c < cols; c++)
                {
                    int rgb = C(PaneOf((int)(w.A * 10) + (w.North ? 1 : 2) + 1, c), 3);
                    double a = w.A + c * cw, b = a + cw;
                    if (w.North) Glaze(p.G, rgb, alpha, g.Pt(a, 0.5, 0), g.Pt(b, 0.5, 0), g.Pt(b + slide, 0.5 + reach, 0), g.Pt(a + slide, 0.5 + reach, 0));
                    else Glaze(p.G, rgb, alpha, g.Pt(0.5, a, 0), g.Pt(0.5, b, 0), g.Pt(0.5 + reach, b + slide, 0), g.Pt(0.5 + reach, a + slide, 0));
                }
            }
            // a soft light over the sanctuary while a service is on, a warm one by the candles after dark
            ChurchLife church = life as ChurchLife;
            if (church != null && (church.Service >= 0 && church.Since > -60 && church.Since < ChurchLife.End))
                Glaze(p.G, 0xFFE8B0, 14, g.Pt(3.2, 0.3, 0), g.Pt(11.8, 0.3, 0), g.Pt(11.8, 4.2, 0), g.Pt(3.2, 4.2, 0));
        }

        static bool ChurchThingItem(List<Item> items, Iso g, ChurchLife church, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != ChurchThing.CandleStand && t.Kind != ChurchThing.Votive && t.Kind != ChurchThing.Chandelier && t.Kind != ChurchThing.Organ) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("church" + t.Kind + "_" + t.Seed, delegate { return MakeChurchThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool dim = f.Level < 0.8 || f.Hour < 7 || f.Hour >= 18.5;
            bool playing = church.Playing;
            bool hangs = t.Kind == ChurchThing.Chandelier;
            items.Add(Mk(hangs ? ItemKind.Glow : ItemKind.Prop, box, sx - 30, sy - 24, sx + s.Bmp.Width + 30, sy + s.Bmp.Height + 30, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                long beat = f.Ms / 140;
                if (tt.Kind == ChurchThing.CandleStand)
                {
                    int x = g.X(tt.CI, tt.CJ), y = g.Y(tt.CI, tt.CJ, 31);
                    LampGlow(p.G, x, y, dim ? 14 : 8, dim ? 130 : 60);
                    p.R(x - 1, y - 2 + (int)((beat + tt.Seed) % 3 == 0 ? 1 : 0), 2, 3, 0xFFF4C0);
                }
                else if (tt.Kind == ChurchThing.Votive)
                {
                    int lit = Math.Min(14, 3 + church.Candles % 12);
                    for (int k = 0; k < lit; k++)
                    {
                        double a = tt.I0 + 0.14 + (k % 5) * 0.16, b = tt.J0 + 0.18 + (k / 5) * 0.26;
                        int x = g.X(a, b), y = g.Y(a, b, 17 - (k / 5) * 4);
                        if (dim) LampGlow(p.G, x, y, 6, 90);
                        p.R(x, y - 1 + (int)((beat + k) % 4 == 0 ? 1 : 0), 1, 2, 0xFFE9A0);
                    }
                }
                else if (tt.Kind == ChurchThing.Chandelier)
                {
                    double ci = tt.CI, cj = tt.CJ;
                    for (int k = 0; k < 8; k++)
                    {
                        double an = k * Math.PI / 4;
                        int x = g.X(ci + Math.Cos(an) * 0.5, cj + Math.Sin(an) * 0.5), y = g.Y(ci + Math.Cos(an) * 0.5, cj + Math.Sin(an) * 0.5, 40);
                        if (dim) LampGlow(p.G, x, y, 9, 100);
                        p.R(x, y - 1 + (int)((beat + k) % 5 == 0 ? 1 : 0), 1, 2, 0xFFE9A0);
                    }
                }
                else if (playing)
                {
                    // the music: a few pipes shine for a moment in turn
                    for (int k = 0; k < 5; k++)
                    {
                        double a = tt.I0 + 0.35 + ((beat + k * 3) % 11) * 0.22;
                        int x = g.X(a, tt.J1 - 0.05), y = g.Y(a, tt.J1 - 0.05, 36);
                        p.R(x - 1, y, 2, 6, C(Ramp.Yellow, 3));
                    }
                }
            }));
            return true;
        }

        // ---------- the furniture ----------

        static Sprite MakeChurchThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood, 0), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), stone = RMat.Of(Ramp.Stone, 2), gold = RMat.Of(Ramp.Yellow, 1), white = RMat.Of(Ramp.White, 2), red = RMat.Of(Ramp.Red, 0);
            switch (t.Kind)
            {
                case ChurchThing.Pew:
                    s.Box(woodDark, 0, 2.2, 0, v, 0, 14); s.Box(woodDark, w - 2.2, w, 0, v, 0, 14);        // the two ends
                    s.Box(woodLight, -0.3, 2.5, 0, v, 14, 15.2); s.Box(woodLight, w - 2.5, w + 0.3, 0, v, 14, 15.2);
                    s.Box(wood, 2.2, w - 2.2, 1.5, v, 4, 7);                                              // the seat
                    s.Box(RMat.Of(Ramp.Red, -1), 2.2, w - 2.2, -1.5, 3.2, 0.5, 2.5);                      // the kneeler before it
                    break;
                case ChurchThing.PewBack:
                    s.Box(wood, 0, 2.2, 0, v, 8, h); s.Box(wood, w - 2.2, w, 0, v, 8, h);
                    s.Box(woodLight, 2.2, w - 2.2, 0, v, h - 5, h);
                    s.Box(wood, 2.2, w - 2.2, 0, v, 8, 11);
                    break;
                case ChurchThing.Step:
                    s.Box(RMat.Of(Ramp.Stone, 3), 0, w, 0, v, 0, 3);
                    break;
                case ChurchThing.Altar:
                    {
                        s.Shadow(w / 2, v / 2 + 1, w / 2 + 2, v / 2 + 2);
                        s.Box(stone, 0, w, 0, v, 0, 14);
                        s.Box(white, -1, w + 1, -1, v + 1, 12, 15);                                       // the cloth
                        s.Box(red, 4, 10, v, v + 1.0, 4, 12); s.Box(red, w - 10, w - 4, v, v + 1.0, 4, 12);   // its drapes in front
                        s.Box(gold, w / 2 - 1.1, w / 2 + 1.1, v / 2 - 1.0, v / 2 + 1.0, 15, 36); s.Box(gold, w / 2 - 6, w / 2 + 6, v / 2 - 1.0, v / 2 + 1.0, 28, 31);   // a plain cross
                        foreach (double a in new[] { 7.0, w - 7 }) { s.Box(white, a - 1.6, a + 1.6, v / 2 - 1.6, v / 2 + 1.6, 15, 24); s.Sphere(RMat.Lamp(0xFFE9A0), a, v / 2, 25.5, 1.4); }
                        s.Box(RMat.Of(Ramp.Red, 1), w / 2 + 10, w / 2 + 18, v / 2 - 3, v / 2 + 3, 15, 17);
                        break;
                    }
                case ChurchThing.Lectern:
                    s.Box(woodDark, w / 2 - 3, w / 2 + 3, v / 2 - 2.5, v / 2 + 2.5, 0, 16);
                    s.Hull(wood, 1, 1, 16, w - 1, 1, 16, 1, v - 1, 20, w - 1, v - 1, 20, 1, 1, 19, w - 1, 1, 19, 1, v - 1, 22, w - 1, v - 1, 22);
                    s.Box(white, w * 0.2, w * 0.8, v * 0.35, v * 0.65, 21, 22.2);
                    break;
                case ChurchThing.Pulpit:
                    {
                        s.Shadow(w / 2, v / 2 + 1, w / 2 + 2, v / 2 + 2);
                        s.Box(woodDark, 2, w - 2, 2, v - 2, 0, 18);
                        s.Box(woodLight, 0.5, w - 0.5, 0.5, v - 0.5, 18, 20);
                        s.Box(woodLight, 0.5, w - 0.5, v - 3, v - 0.5, 20, 26); s.Box(woodLight, w - 3, w - 0.5, 0.5, v - 0.5, 20, 26);
                        for (int k = 0; k < 3; k++) s.Box(wood, 4 + k * (w - 10) / 3, 4 + k * (w - 10) / 3 + (w - 10) / 3 - 2, v - 1.6, v - 0.8, 4, 14);   // panels
                        s.Box(wood, w - 9, w - 2, 0.5, v - 0.5, 3, 8);
                        break;
                    }
                case ChurchThing.Organ:
                    {
                        s.Box(woodDark, 0, w, 0, v, 0, 16);
                        s.Box(wood, 1, w - 1, v - 2, v - 0.5, 1, 15);
                        for (int k = 0; k < 14; k++)
                        {
                            double x = 3 + k * (w - 6) / 14.0, hh = 22 + 26 * Math.Abs(Math.Sin(k * 0.55 + 0.4)) + (k % 3) * 2;
                            s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', x + 2, v * 0.4, 14, hh, 2.4, 2.4, 8);
                            s.Frustum(gold, 'z', x + 2, v * 0.4, 14 + hh * 0.55, 1.2, 2.5, 2.5, 8);
                        }
                        s.Box(woodDark, 0, w, 0, 3, 14, 52); s.Box(woodLight, -1, w + 1, 0, 3.4, 50, 54);
                        s.Box(RMat.Of(Ramp.Wood, 0), 4, w - 4, v - 1, v + 6, 8, 12);                    // the keyboards stand out of the case
                        s.Box(white, 6, w - 6, v + 1, v + 5, 12, 12.6);
                        break;
                    }
                case ChurchThing.OrganBench:
                    s.Box(woodDark, 0, w, 0, v, 0, 7); s.Box(wood, -0.5, w + 0.5, -0.5, v + 0.5, 7, 9);
                    break;
                case ChurchThing.CandleStand:
                    s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 0, 24, 1.0, 0.8, 8); s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 0, 2.5, 4, 3.5, 10);
                    s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 24, 1.2, 3.4, 3.4, 10);
                    s.Frustum(white, 'z', w / 2, v / 2, 25.2, 5, 1.4, 1.4, 8); s.Sphere(RMat.Lamp(0xFFE9A0), w / 2, v / 2, 31, 1.2);
                    break;
                case ChurchThing.Votive:
                    s.Box(RMat.Of(Ramp.Dark, 1), 0, w, 0, v, 0, 3);
                    for (int tier = 0; tier < 3; tier++)
                    {
                        double z0 = 3 + tier * 5;
                        s.Box(RMat.Of(Ramp.Dark, 0), 1 + tier * 2, w - 1 - tier * 2, 1 + tier * 2, v - 1 - tier * 2, z0, z0 + 1.2);
                        for (int k = 0; k < 5 - tier; k++) s.Frustum(white, 'z', 4 + tier * 2.2 + k * (w - 8 - tier * 4.4) / Math.Max(1, 4 - tier), v / 2, z0 + 1.2, 3, 1, 1, 6);
                    }
                    s.Box(RMat.Of(Ramp.Dark, 1), 1, 2, 1, 2, 0, 20); s.Box(RMat.Of(Ramp.Dark, 1), w - 2, w - 1, 1, 2, 0, 20);
                    break;
                case ChurchThing.Font:
                    s.Frustum(stone, 'z', w / 2, v / 2, 0, 9, 7, 5, 12); s.Frustum(RMat.Of(Ramp.Stone, 3), 'z', w / 2, v / 2, 9, 5, 8.5, 10, 14);
                    s.Frustum(RMat.Glassy(0), 'z', w / 2, v / 2, 13.5, 0.8, 8, 8, 14); s.Frustum(stone, 'z', w / 2, v / 2, 0, 1.5, 9, 9, 12);
                    break;
                case ChurchThing.Pillar:
                    s.Box(RMat.Of(Ramp.Stone, 3), 0, w, 0, v, 0, 5); s.Frustum(stone, 'z', w / 2, v / 2, 5, 48, w * 0.42, w * 0.38, 12);
                    s.Box(RMat.Of(Ramp.Stone, 3), -1.5, w + 1.5, -1.5, v + 1.5, 52, 56); s.Box(RMat.Of(Ramp.Stone, 3), -3, w + 3, -3, v + 3, 56, 60);
                    break;
                case ChurchThing.Rail:
                    {
                        s.Box(woodDark, 0, w, 0, v, 0, 2);
                        for (double a = 2; a < w - 1; a += 4) s.Frustum(woodLight, 'z', a, v / 2, 2, 7, 1.1, 1.4, 6);
                        s.Box(woodLight, 0, w, 0, v, 9, 11);
                        break;
                    }
                case ChurchThing.Chandelier:
                    {
                        double cx = w / 2, cy = v / 2;
                        RMat iron = RMat.Of(Ramp.Dark, 1);
                        for (int k = 0; k < 12; k++)
                        {
                            double a0 = k * Math.PI / 6, a1 = (k + 1) * Math.PI / 6, rr = 12;
                            s.Hull(iron, cx + Math.Cos(a0) * rr, cy + Math.Sin(a0) * rr, 36, cx + Math.Cos(a1) * rr, cy + Math.Sin(a1) * rr, 36, cx + Math.Cos(a0) * rr, cy + Math.Sin(a0) * rr, 38, cx + Math.Cos(a1) * rr, cy + Math.Sin(a1) * rr, 38);
                        }
                        for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; s.Frustum(white, 'z', cx + Math.Cos(a) * 12, cy + Math.Sin(a) * 12, 38, 3.5, 0.9, 0.9, 5); }
                        for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2 + 0.4; s.Box(iron, cx + Math.Cos(a) * 6 - 0.3, cx + Math.Cos(a) * 6 + 0.3, cy + Math.Sin(a) * 6 - 0.3, cy + Math.Sin(a) * 6 + 0.3, 38, 66); }
                        s.Box(iron, cx - 0.6, cx + 0.6, cy - 0.6, cy + 0.6, 66, 74);
                        break;
                    }
                case ChurchThing.Flowers:
                    s.Frustum(RMat.Of(Ramp.White, 1), 'z', w / 2, v / 2, 0, 8, 3.2, 3.8, 10);
                    for (int k = 0; k < 7; k++)
                    {
                        Ramp[] cs = { Ramp.White, Ramp.Yellow, Ramp.Red, Ramp.White, Ramp.Orange, Ramp.Yellow, Ramp.White };
                        s.Sphere(RMat.Of(cs[(k + t.Seed) % cs.Length], 1), w / 2 + Math.Cos(k * 0.9) * 3.2, v / 2 + Math.Sin(k * 0.9) * 3.2, 11 + (k % 3) * 1.6, 2.2);
                    }
                    s.Sphere(RMat.Of(Ramp.Leaf, 0), w / 2, v / 2, 10, 3.4);
                    break;
                case ChurchThing.Offering:
                    s.Box(woodDark, 1, w - 1, 1, v - 1, 0, 14); s.Box(woodLight, 0, w, 0, v, 14, 17); s.Box(RMat.Of(Ramp.Dark, 1), w * 0.3, w * 0.7, v - 1.5, v - 0.5, 12, 13.2);
                    s.Box(gold, w * 0.4, w * 0.6, v - 1.2, v - 0.4, 4, 5);
                    break;
                default: s.Box(stone, 0, w, 0, v, 0, h); break;
            }
            return s.Render(true);
        }
    }
}
