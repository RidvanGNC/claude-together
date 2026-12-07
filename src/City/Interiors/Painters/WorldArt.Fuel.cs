// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The shops of the fuel stations inside: green and yellow for Kalyra, blue and orange for Orvane Oil; shelves of packets, glass-fronted fridges, a counter with tills and a hot-food case,
    // a café bar with its tables. The boards on the walls carry pictures made of blocks of colour, no words.
    static partial class WorldArt
    {
        sealed class FuelStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return r.Variant == 0 ? Ramp.Blue : Ramp.Green; }
            public override Ramp Rail(Interior r) { return r.Variant == 0 ? Ramp.Orange : Ramp.Yellow; }
            public override void Floor(Iso g, Interior r) { FuelFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { FuelWallThing(g, r.Variant, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { FuelLive(p, g, (FuelLife)life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeFuelThing(r.Variant, t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case FuelLife.Cashier: case FuelLife.Stocker: return Casting.Mechanic;
                    case FuelLife.Barista: return Casting.Waiter;
                    default: return 0;
                }
            }
        }

        static void FuelFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.White, 3), C(Ramp.Stone, 3), C(Ramp.Stone, 2));
            if (r.Variant == 1)
            {
                g.Top(13.6, 0, 0, r.W - 13.6, 7.6, C(Ramp.Wood, 2));                            // boards under the café
                for (double j = 0.9; j < 7.6; j += 0.9) g.Top(13.6, j, 0, r.W - 13.6, 0.06, C(Ramp.Wood, 1));
            }
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(r.DoorFrom, r.D - 0.85, 0, doorW, 0.85, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, doorW - 0.3, 0.6, C(r.Variant == 0 ? Ramp.Blue : Ramp.Green, 1));
        }

        static void FuelWallThing(Iso g, int variant, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            Ramp main = variant == 0 ? Ramp.Blue : Ramp.Green;
            switch (w.Kind)
            {
                case FuelThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 1));
                    quad(w.A + (w.B - w.A) / 2 - 0.04, w.A + (w.B - w.A) / 2 + 0.04, w.Z0, w.Z1, C(Ramp.Steel, 1));
                    break;
                case FuelThing.WcDoor:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 2, C(Ramp.Steel, 2)); quad(w.A, w.B, 0, w.Z1, C(main, 1));
                    quad(w.B - 0.3, w.B - 0.16, 16, 22, C(Ramp.Steel, 3));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, w.Z1 - 9, 3.2)); quad((w.A + w.B) / 2 - 0.16, (w.A + w.B) / 2 + 0.16, w.Z1 - 22, w.Z1 - 13, C(Ramp.White, 3));   // a figure
                    break;
                case FuelThing.Board:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Dark, 2)); quad(w.A, w.B, w.Z0, w.Z1, C(main, 1));
                        double m = (w.A + w.B) / 2, mid = (w.Z0 + w.Z1) / 2;
                        if (w.Seed == 0) { g.Poly(C(Ramp.Yellow, 3), Round(g, w, w.A + 0.6, mid, 6.0)); for (int k = 0; k < 3; k++) quad(w.A + 1.2, w.B - 0.2 - (k % 2) * 0.4, w.Z1 - 6 - k * 5.4, w.Z1 - 3.4 - k * 5.4, C(Ramp.White, 3)); }
                        else { quad(m - 0.45, m + 0.45, w.Z0 + 3, mid + 3, C(Ramp.White, 3)); quad(m - 0.45, m + 0.45, mid + 1, mid + 3, C(Ramp.Brick, 2)); quad(m + 0.45, m + 0.65, mid - 4, mid, C(Ramp.White, 3)); quad(m - 0.2, m - 0.08, mid + 5, mid + 9, C(Ramp.White, 2)); }   // a cup
                        break;
                    }
                case FuelThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 6.0));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 4.8));
                    break;
                case FuelThing.Poster:
                    quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
                    quad(w.A + 0.15, w.B - 0.15, w.Z0 + 3, w.Z0 + 10, C(main, 2)); g.Poly(C(Ramp.Orange, 2), Round(g, w, (w.A + w.B) / 2, w.Z1 - 7, 4.4));
                    break;
            }
        }

        static void FuelLive(Px p, Iso g, FuelLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5;
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != FuelThing.Window) continue;
                Outlook(g, w, hour);
                if (!night) Glaze(p.G, 0xFFF4C8, 28, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
            }
            foreach (RoomThing t in life.Room.Things)
                if (t.Kind == FuelThing.Fridge || t.Kind == FuelThing.HotFood) LampGlow(p.G, g.X((t.I0 + t.I1) / 2, t.J1), g.Y((t.I0 + t.I1) / 2, t.J1, 18), 44, night ? 48 : 24);
        }

        static Sprite MakeFuelThing(int variant, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            Ramp main = variant == 0 ? Ramp.Blue : Ramp.Green, second = variant == 0 ? Ramp.Orange : Ramp.Yellow;
            RMat steel = RMat.Of(Ramp.Steel, 1), chrome = RMat.Of(Ramp.Steel, 3), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White, 3), colour = RMat.Of(main, 2), deep = RMat.Of(main, 1), accent = RMat.Of(second, 2);
            Ramp[] packs = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Cream, Ramp.Brick };
            s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
            switch (t.Kind)
            {
                case FuelThing.Counter:
                    s.Box(deep, 0, w, 0, v, 0, h - 1.8); s.Box(white, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(accent, 0, w, v - 0.4, v + 0.5, h - 7, h - 5);
                    for (double a = 18; a < w - 24; a += Math.Max(48, w / 2)) { s.Box(dark, a, a + 9, 4, 10, h, h + 6); s.Box(RMat.Of(Ramp.Green, 2), a + 1, a + 8, 3.4, 4.4, h + 1.4, h + 5); }
                    for (double a = w - 20; a < w - 4; a += 5) s.Box(RMat.Of(packs[(int)a % packs.Length], 2), a, a + 3.4, v - 8, v - 3, h, h + 4);
                    break;
                case FuelThing.Shelf:
                    s.Box(steel, 1, w - 1, v * 0.42, v * 0.58, 0, h);
                    for (int level = 0; level < 3; level++)
                    {
                        double z = 2 + level * 5.6;
                        s.Box(chrome, 0, w, 1, v - 1, z, z + 0.9);
                        for (double a = 2; a < w - 5; a += 5.2)
                        {
                            Ramp pr = packs[((int)(a / 5.2) * 3 + level + t.Seed) % packs.Length];
                            s.Box(RMat.Of(pr, 2), a, a + 4, v * 0.6, v - 2, z + 0.9, z + 4.6);
                            s.Box(RMat.Of(pr, 1), a, a + 4, 2, v * 0.4, z + 0.9, z + 4.2);
                        }
                    }
                    s.Box(accent, 0, w, v * 0.4, v * 0.6, h, h + 1.6);
                    break;
                case FuelThing.Fridge:
                    s.Box(steel, 0, w, 0, v, 0, h);
                    s.Box(deep, 0, w, v - 3, v + 0.6, h - 6, h);
                    s.Box(RMat.Lamp(Pal.Night ? 0xBFE0FF : 0xE0F0FA), 2.5, w - 2.5, v - 0.6, v, 3, h - 7);
                    for (int row = 0; row < 3; row++)
                    {
                        double z = 4 + row * 7.4;
                        s.Box(chrome, 2.5, w - 2.5, v - 0.2, v + 0.6, z - 1, z - 0.2);
                        for (double a = 4; a < w - 6; a += 4.4) s.Box(RMat.Of(packs[((int)(a / 4.4) + row * 2 + t.Seed) % packs.Length], 2), a, a + 2.6, v, v + 0.7, z, z + 5);
                    }
                    s.Box(chrome, w / 2 - 0.6, w / 2 + 0.6, v, v + 1.2, 3, h - 7);
                    break;
                case FuelThing.Coffee:
                    s.Box(dark, 0, w, 0, v, 0, 13); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, 13, 14);
                    s.Box(RMat.Of(Ramp.Brick, 1), 2, w - 2, 1, v * 0.7, 14, h);
                    s.Box(RMat.Lamp(0xFFD890), 5, w - 5, v * 0.7, v * 0.7 + 0.8, h - 8, h - 4);
                    for (double a = 6; a < w - 8; a += 11) { s.Box(chrome, a, a + 4, v * 0.7, v * 0.7 + 3, 22, 23.4); s.Frustum(white, 'z', a + 2, v * 0.82, 14, 3.4, 1.6, 2.0, 8); }
                    break;
                case FuelThing.CafeBar:
                    s.Box(RMat.Of(Ramp.Wood, 1), 0, w, 0, v, 0, h - 1.8); s.Box(RMat.Of(Ramp.Wood, 3), -0.8, w + 0.8, -0.8, v + 0.8, h - 1.8, h);
                    s.Box(colour, 0, w, v - 0.4, v + 0.5, 4, 8);
                    s.Box(RMat.Glassy(0), w - 40, w - 6, 3, v - 3, h, h + 8);                                          // cakes under glass
                    for (double a = w - 36; a < w - 12; a += 9) { s.Frustum(RMat.Of(Ramp.Brick, 2), 'z', a + 3, v / 2, h, 3.6, 3.4, 3.4, 8); s.Frustum(RMat.Of(Ramp.Cream, 3), 'z', a + 3, v / 2, h + 3.6, 1, 3.4, 3.4, 8); }
                    s.Box(dark, 10, 24, 3, 12, h, h + 7); s.Box(chrome, 12, 22, 11.6, 13, h + 1, h + 3);
                    break;
                case FuelThing.HotFood:
                    s.Box(deep, 0, w, 0, v, 0, h - 7); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, h - 7, h - 6);
                    for (double a = 5; a < w - 8; a += 9) { s.Box(RMat.Of(Ramp.Orange, 2), a, a + 6, v * 0.3, v * 0.7, h - 6, h - 3); s.Box(RMat.Of(Ramp.Sand, 3), a + 1, a + 5, v * 0.35, v * 0.65, h - 3, h - 1.8); }
                    s.Box(RMat.Lamp(0xFFB050), 2, w - 2, 1, 2.4, h - 1, h);
                    s.Box(chrome, 1, 2, 1, 2, h - 6, h - 1); s.Box(chrome, w - 2, w - 1, 1, 2, h - 6, h - 1);
                    break;
                case FuelThing.Table:
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 1.4, w / 2 + 1.4, v / 2 - 1.4, v / 2 + 1.4, 0, 8.4);
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 5, w / 2 + 5, v / 2 - 5, v / 2 + 5, 0, 1.2);
                    s.Frustum(RMat.Of(Ramp.Wood, 3), 'z', w / 2, v / 2, 8.4, 1.6, w / 2 - 1, w / 2 - 1, 14);
                    break;
                case FuelThing.Chair:
                    foreach (double a in new[] { 1.0, w - 2.2 }) foreach (double b in new[] { 1.0, v - 2.2 }) s.Box(steel, a, a + 1.2, b, b + 1.2, 0, 4.6);
                    s.Box(Smooth(main, 2), 0.4, w - 0.4, 0.4, v - 0.4, 4.6, 6.4);
                    if (t.Seed == 0) s.Box(Smooth(main, 1), 0.2, 2.4, 0.6, v - 0.6, 6.4, 14);
                    break;
                case FuelThing.ChairBack:
                    s.Box(Smooth(main, 1), 0.2, w - 0.2, 0.4, v - 0.4, 0, h - 6.4);
                    break;
                case FuelThing.Rack:
                    s.Box(steel, 1, w - 1, 1, 3, 0, h); s.Box(steel, 1, w - 1, v - 3, v - 1, 0, h);
                    for (int level = 0; level < 3; level++)
                    {
                        double z = 3 + level * 6;
                        s.Box(chrome, 0, w, 0, v, z, z + 0.8);
                        for (double b = 3; b < v - 5; b += 5) s.Box(RMat.Of(packs[((int)(b / 5) + level * 3 + t.Seed) % packs.Length], 2), w * 0.3, w * 0.85, b, b + 3.8, z + 0.8, z + 4.6);
                    }
                    break;
                case FuelThing.Plant:
                    s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', w / 2, v / 2, 0, 8, 5.4, 4.2, 10);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9 + t.Seed; s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.2, v / 2 + Math.Sin(a) * 4.2, 11 + (k * 3) % 11, 3.6); }
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, h);
                    break;
            }
            return s.Render(true);
        }
    }
}
