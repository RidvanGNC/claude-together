// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The square of the clock tower: the tower with its clock of four faces (two are seen) that shows the real time and its bells, the little shops, the fountains,
    // the benches, the lamps, the café and the pigeons.
    static partial class WorldArt
    {
        static void SquareThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
            if (t.Kind == AnnexKind.ClockTower)
                items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("clock", MakeClockTower), delegate(Px q) { ClockLive(new Iso(q, g.Ox, g.Oy), x, y, seconds); }));
            else if (t.Kind == AnnexKind.Shop)
                items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("shop" + t.Seed, delegate { return MakeAnnexShop(thing); }), null));
            else if (t.Kind == AnnexKind.Fountain)
            {
                Sprite s = AnnexSprite("fountain", delegate { RayScene r = new RayScene(); r.Xf = delegate(double u, double v, double z) { return new[] { u + 24, v + 24, z }; }; Fountain(r); return r.Render(true); });
                items.Add(Standing(g, ItemKind.Prop, t, s, delegate(Px q) { FountainSpray(q, new Iso(q, g.Ox, g.Oy), thing.CentreI, thing.CentreJ, f.Ms + thing.Seed * 400); }));
            }
            else if (t.Kind == AnnexKind.Bench)
            {
                Centred(items, g, ItemKind.Prop, t, AnnexSprite("bench" + t.Seed, delegate { RayScene r = new RayScene(); Bench(r, thing.Seed); return r.Render(true); }));
            }
            else if (t.Kind == AnnexKind.Lamp) AnnexLamp(items, g, t, f);
            else if (t.Kind == AnnexKind.FlowerBed)
            {
                Sprite s = AnnexSprite("bed" + t.Seed, delegate { RayScene r = new RayScene(); FlowerBed(r, thing.Seed); return r.Render(true); });
                Centred(items, g, ItemKind.Prop, t, s);
            }
            else if (t.Kind == AnnexKind.Cafe) Centred(items, g, ItemKind.Prop, t, AnnexSprite("cafe" + t.Seed, delegate { return MakeCafeTable(thing.Seed); }));
            else if (t.Kind == AnnexKind.Tree)
            {
                int seed = (City.Hash((int)(t.I0 * 10), (int)(t.J0 * 10), 61)) % 3;
                Centred(items, g, ItemKind.Tree, t, GetSprite("tr:" + t.Seed + ":" + seed, delegate { return MakeTree(thing.Seed, seed); }, true));
            }
        }

        /// <summary>A thing whose sprite has its origin at the middle of its box.</summary>
        static void Centred(List<Item> items, Iso g, ItemKind kind, AnnexThing t, Sprite s)
        {
            int cx = g.X(t.CentreI, t.CentreJ), cy = g.Y(t.CentreI, t.CentreJ, 0);
            items.Add(Mk(kind, new Box3(t.I0, t.I1, t.J0, t.J1, 0, t.Height), cx - s.Ax, cy - s.Ay, cx - s.Ax + s.Bmp.Width, cy - s.Ay + s.Bmp.Height, delegate(Px q) { Stamp(q, s, cx, cy); }));
        }

        static void AnnexLamp(List<Item> items, Iso g, AnnexThing t, AnimFrame f)
        {
            Sprite s = AnnexSprite("lamp" + (Pal.Night ? "n" : "d"), delegate { RayScene r = new RayScene(); Lamp(r); return r.Render(true); });
            int cx = g.X(t.CentreI, t.CentreJ), cy = g.Y(t.CentreI, t.CentreJ, 0);
            List<AssetLight> lights = AssetLights.Defaults("prop", 1);
            items.Add(Mk(ItemKind.LightPole, new Box3(t.I0, t.I1, t.J0, t.J1, 0, t.Height), cx - s.Ax, cy - s.Ay, cx - s.Ax + s.Bmp.Width, cy - s.Ay + s.Bmp.Height, delegate(Px q)
            {
                Stamp(q, s, cx, cy);
                DrawLights(q, lights, cx, cy, 0, false, f.Ms, (int)(t.I0 * 7 + t.J0), -1);
            }));
        }

        static RMat Window(int lit) { return Pal.Night ? RMat.Lamp(lit) : RMat.Glassy(0); }

        static Sprite MakeClockTower()
        {
            RayScene s = new RayScene();
            RMat stone = RMat.Of(Ramp.Stone), pale = RMat.Of(Ramp.Cream), wall = RMat.Of(Ramp.Cream, -1), dark = RMat.Of(Ramp.Dark, 1), copper = RMat.Of(Ramp.Green), gold = RMat.Of(Ramp.Yellow);
            Action<RMat, double, double, double> slab = delegate(RMat m, double inset, double z0, double z1) { s.Box(m, inset, 72 - inset, inset, 72 - inset, z0, z1); };
            s.Shadow(44, 44, 50, 46);
            slab(RMat.Of(Ramp.Stone, -1), 1, 0, 4);
            slab(stone, 5, 4, 9);
            // the foot of the tower with its two doors
            slab(stone, 11, 9, 46);
            foreach (double c in new[] { 11.0, 55.0 }) foreach (double d in new[] { 11.0, 55.0 }) s.Box(RMat.Of(Ramp.Stone, -1), c - 1, c + 7, d - 1, d + 7, 9, 46);
            for (int face = 0; face < 2; face++)
            {
                bool right = face == 1;
                Action<RMat, double, double, double, double, double> on = delegate(RMat m, double a0, double a1, double deep, double z0, double z1)
                {
                    if (right) s.Box(m, 60.5, 61 + deep, a0, a1, z0, z1); else s.Box(m, a0, a1, 60.5, 61 + deep, z0, z1);
                };
                on(pale, 26, 46, 0.6, 9, 32);
                on(RMat.Of(Ramp.Wood, right ? -1 : 0), 29, 43, 1.0, 9, 30);
                on(dark, 35.6, 36.4, 1.2, 9, 30);
                on(Window(Pal.WarmLight), 30, 42, 1.2, 30, 34);
                on(pale, 24, 48, 1.0, 34, 37);
            }
            slab(pale, 8, 46, 51);
            // the shaft with its narrow windows between stone corners
            slab(wall, 18, 51, 146);
            foreach (double c in new[] { 16.0, 50.0 }) foreach (double d in new[] { 16.0, 50.0 }) s.Box(stone, c, c + 6, d, d + 6, 51, 146);
            for (int level = 0; level < 3; level++)
            {
                double z = 60 + level * 28;
                foreach (double a in new[] { 28.0, 40.0 })
                {
                    s.Box(stone, a - 1, a + 5, 53.5, 54.8, z - 2, z);
                    s.Box(Window(Pal.WarmLightDeep), a, a + 4, 53.5, 54.5, z, z + 16);
                    s.Hull(stone, a - 1, 53.5, z + 16, a + 5, 53.5, z + 16, a + 2, 53.5, z + 21, a - 1, 54.8, z + 16, a + 5, 54.8, z + 16, a + 2, 54.8, z + 21);
                    s.Box(stone, 53.5, 54.8, a - 1, a + 5, z - 2, z);
                    s.Box(Window(Pal.WarmLightDeep), 53.5, 54.5, a, a + 4, z, z + 16);
                    s.Hull(stone, 53.5, a - 1, z + 16, 53.5, a + 5, z + 16, 53.5, a + 2, z + 21, 54.8, a - 1, z + 16, 54.8, a + 5, z + 16, 54.8, a + 2, z + 21);
                }
                slab(RMat.Of(Ramp.Stone, 1), 16.5, z + 22, z + 24);
            }
            // the stage of the clock
            slab(pale, 12, 146, 151);
            slab(pale, 14, 151, 190);
            foreach (double c in new[] { 12.5, 53.5 }) foreach (double d in new[] { 12.5, 53.5 }) s.Box(stone, c, c + 6, d, d + 6, 151, 190);
            slab(stone, 10, 190, 195);
            // the bells hang behind four open arches
            slab(RMat.Of(Ramp.Dark), 19, 195, 218);
            foreach (double c in new[] { 14.0, 50.0 }) foreach (double d in new[] { 14.0, 50.0 }) s.Box(pale, c, c + 8, d, d + 8, 195, 218);
            for (int face = 0; face < 2; face++)
            {
                bool right = face == 1;
                foreach (double a in new[] { 22.0, 44.0 })
                    if (right) s.Hull(pale, 55, a, 218, 55, a + 6, 218, 55, a == 22.0 ? a : a + 6, 210, 58, a, 218, 58, a + 6, 218, 58, a == 22.0 ? a : a + 6, 210);
                    else s.Hull(pale, a, 55, 218, a + 6, 55, 218, a == 22.0 ? a : a + 6, 55, 210, a, 58, 218, a + 6, 58, 218, a == 22.0 ? a : a + 6, 58, 210);
                if (right) s.Box(stone, 57, 59, 22, 50, 195, 199); else s.Box(stone, 22, 50, 57, 59, 195, 199);
            }
            slab(pale, 13, 218, 222);
            slab(stone, 10, 222, 226);
            // the spire of green copper, a pinnacle on each corner and a gilded ball on top
            s.Hull(copper, 16, 16, 226, 56, 16, 226, 56, 56, 226, 16, 56, 226, 36, 36, 262);
            foreach (double c in new[] { 14.0, 58.0 }) foreach (double d in new[] { 14.0, 58.0 })
            {
                s.Box(stone, c - 3, c + 3, d - 3, d + 3, 226, 233);
                s.Hull(copper, c - 3, d - 3, 233, c + 3, d - 3, 233, c + 3, d + 3, 233, c - 3, d + 3, 233, c, d, 245);
            }
            s.Frustum(gold, 'z', 36, 36, 259, 8, 0.8, 0.8, 6);
            s.Sphere(gold, 36, 36, 268, 3);
            return s.Render(true);
        }

        // the two clock faces one sees, the hands on them, and the bells that swing when the hour strikes
        static void ClockLive(Iso g, int x0, int y0, double seconds)
        {
            Px p = g.P;
            double hour, minute, second;
            AnnexShow.Hands(seconds, out hour, out minute, out second);
            for (int face = 0; face < 2; face++)
            {
                bool right = face == 1;
                Func<double, double, Point> at = delegate(double a, double b)
                {
                    double u = right ? 58.6 : 36 + a, v = right ? 36 - a : 58.6, z = 170.5 + b;
                    return new Point(x0 + (int)Math.Round(u - v), y0 + (int)Math.Round((u + v) * 0.5 - z));
                };
                Func<double, Point[]> circle = delegate(double r)
                {
                    Point[] pts = new Point[28];
                    for (int k = 0; k < pts.Length; k++) pts[k] = at(Math.Sin(k * Math.PI / 14) * r, Math.Cos(k * Math.PI / 14) * r);
                    return pts;
                };
                g.Poly(Pal.C(Ramp.Stone, right ? 0 : 1), circle(18.4));
                g.Poly(Pal.C(Ramp.Yellow, right ? 1 : 2), circle(17));
                g.Poly(Pal.Night ? (right ? 0xF6DC98 : Pal.WarmLight) : Pal.C(Ramp.White, right ? 2 : 3), circle(14.8));
                int ink = Pal.Night ? 0x2A1E10 : Pal.C(Ramp.Dark, 1);
                for (int k = 0; k < 12; k++)
                {
                    double an = k * Math.PI / 6, r0 = k % 3 == 0 ? 10.4 : 12.2;
                    Point a = at(Math.Sin(an) * r0, Math.Cos(an) * r0), b = at(Math.Sin(an) * 13.4, Math.Cos(an) * 13.4);
                    g.Line(a.X, a.Y, b.X, b.Y, ink, 1);
                }
                Action<double, double, int, int> hand = delegate(double part, double len, int rgb, int thick)
                {
                    double an = part * 2 * Math.PI;
                    Point a = at(-Math.Sin(an) * 2.2, -Math.Cos(an) * 2.2), b = at(Math.Sin(an) * len, Math.Cos(an) * len);
                    g.Line(a.X, a.Y, b.X, b.Y, rgb, thick);
                };
                hand(hour, 7.6, ink, 2);
                hand(minute, 12.2, ink, 1);
                hand(second, 12.6, Pal.Night ? 0xC0301E : Pal.C(Ramp.Red, 2), 1);
                Point mid = at(0, 0);
                p.R(mid.X - 1, mid.Y - 1, 2, 2, Pal.C(Ramp.Yellow, 1));
            }
            // the bells, one in each of the two arches one sees
            int stroke, strokes;
            double since = AnnexShow.Bell(seconds, out stroke, out strokes);
            double swing = since < 0 ? 0 : Math.Sin(since * Math.PI * 2) * Math.Max(0, 1 - since / 3.0);
            for (int face = 0; face < 2; face++)
            {
                bool right = face == 1;
                int bx = x0 + (right ? 56 - 36 : 36 - 56), by = y0 + (56 + 36) / 2 - 213;
                int sway = (int)Math.Round(swing * 4);
                p.R(bx - 6, by - 2, 12, 1, Pal.C(Ramp.Wood, 1));
                Point[] bell = { new Point(bx - 2, by - 1), new Point(bx + 2, by - 1), new Point(bx + 4 + sway / 2, by + 5), new Point(bx + 6 + sway, by + 10), new Point(bx - 6 + sway, by + 10), new Point(bx - 4 + sway / 2, by + 5) };
                g.Poly(Pal.C(Ramp.Yellow, right ? 0 : 1), bell);
                p.R(bx - 3 + sway / 2, by + 2, 2, 7, Pal.C(Ramp.Yellow, right ? 2 : 3));
                p.R(bx - 6 + sway, by + 10, 13, 2, Pal.C(Ramp.Yellow, 0));
                p.R(bx - sway, by + 12, 2, 3, Pal.C(Ramp.Dark, 2));
                if (since >= 0 && since < 1.4)                                         // the sound going out
                {
                    int reach = 8 + (int)(since * 18), alpha = (int)(190 * (1 - since / 1.4));
                    int dir = right ? 1 : -1;
                    for (int k = -3; k <= 3; k++)
                    {
                        double an = k * 0.2;
                        p.RA(bx + dir * (6 + (int)(Math.Cos(an) * reach)), by + 5 + (int)(Math.Sin(an) * reach), 2, 2, 0xFFF4D0, alpha);
                    }
                }
            }
        }

        static Sprite MakeAnnexShop(AnnexThing t)
        {
            bool turned = t.J1 - t.J0 > t.I1 - t.I0;                  // the shops along the side of the square look towards +i, the others towards +j
            double wide = (turned ? t.J1 - t.J0 : t.I1 - t.I0) * 24, deep = (turned ? t.I1 - t.I0 : t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            if (turned) s.Xf = delegate(double a, double b, double z) { return new[] { b, a, z }; };
            else s.Xf = delegate(double a, double b, double z) { return new[] { a, b, z }; };
            Ramp[] walls = { Ramp.Brick, Ramp.Cream, Ramp.Stone, Ramp.Terra, Ramp.Cream };
            Ramp[] cloth = { Ramp.Green, Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Orange };
            Ramp[] roofs = { Ramp.Slate, Ramp.Terra, Ramp.Wood, Ramp.Slate, Ramp.Brick };
            int k = t.Seed % 5;
            s.Shadow(wide / 2 + 5, deep / 2 + 5, wide / 2 + 3, deep / 2 + 3);
            s.Box(RMat.Of(Ramp.Stone, -1), 1, wide - 1, 3, deep - 3, 0, 3);
            s.Box(RMat.Of(walls[k]), 2, wide - 2, 4, deep - 4, 3, 34);
            double f = deep - 4;
            s.Box(Window(Pal.WarmLight), 5, wide * 0.58, f, f + 0.7, 5, 17);
            for (double a = 5; a < wide * 0.58; a += 9) s.Box(RMat.Of(Ramp.Wood, -1), a, a + 1, f, f + 1.0, 5, 17);
            s.Box(RMat.Of(Ramp.Wood), wide * 0.66, wide * 0.66 + 10, f, f + 0.9, 3, 18);
            s.Sphere(RMat.Of(Ramp.Yellow), wide * 0.66 + 8, f + 1.3, 10, 0.8);
            for (int a = 0; a * 6 < wide - 8; a++)
            {
                double a0 = 4 + a * 6, a1 = Math.Min(wide - 4, a0 + 6);
                s.Hull(RMat.Of(a % 2 == 0 ? cloth[k] : Ramp.White), a0, f, 22, a1, f, 22, a0, f + 7, 18, a1, f + 7, 18, a0, f, 20.5, a1, f, 20.5, a0, f + 7, 16.8, a1, f + 7, 16.8);
            }
            s.Box(RMat.Of(Ramp.Wood, -1), 6, wide - 6, f, f + 0.8, 23, 26.5);
            for (double a = 8; a < wide - 12; a += (wide - 18) / 2.0)
            {
                s.Box(RMat.Of(Ramp.White), a - 1, a + 9, f, f + 0.5, 27, 33);
                s.Box(Window(Pal.WarmLightDeep), a, a + 8, f, f + 0.8, 28, 32.5);
            }
            s.Box(RMat.Of(Ramp.Cream, 1), 1, wide - 1, 3, deep - 3, 34, 36);
            double mid = deep / 2;
            s.Hull(RMat.Of(roofs[k]), 1, 3, 36, wide - 1, 3, 36, 1, deep - 3, 36, wide - 1, deep - 3, 36, 5, mid, 47, wide - 5, mid, 47);
            s.Box(RMat.Of(Ramp.Brick), wide * 0.2, wide * 0.2 + 5, mid - 7, mid - 2, 40, 49);
            return s.Render(true);
        }

        static Sprite MakeCafeTable(int seed)
        {
            RayScene s = new RayScene();
            Ramp[] cloth = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange };
            s.Shadow(2, 2, 15, 11);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 7.4, 1.2, 6, 6, 10);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 7.6, 1.2, 1.2, 6);
            foreach (double[] c in new[] { new[] { -10.0, 1.0 }, new[] { 2.0, 10.0 }, new[] { 8.0, -7.0 } })
            {
                s.Box(RMat.Of(Ramp.Wood), c[0] - 2.6, c[0] + 2.6, c[1] - 2.6, c[1] + 2.6, 4.4, 5.6);
                s.Box(RMat.Of(Ramp.Dark, 1), c[0] - 0.7, c[0] + 0.7, c[1] - 0.7, c[1] + 0.7, 0, 4.4);
                double bx = c[0] < 0 ? -2.6 : (c[0] > 5 ? 1.8 : -2.6), by = c[1] > 5 ? 1.8 : (c[1] < 0 ? -2.6 : -2.6);
                s.Box(RMat.Of(Ramp.Wood, -1), c[0] + bx, c[0] + bx + (c[0] < 0 || c[0] > 5 ? 0.9 : 5.2), c[1] + by, c[1] + by + (c[0] < 0 || c[0] > 5 ? 5.2 : 0.9), 5.6, 11);
            }
            s.Sphere(RMat.Of(Ramp.White), -2, 1, 9.4, 1.1); s.Sphere(RMat.Of(Ramp.Yellow), 2.4, -1.4, 9.4, 1.1);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 8, 15, 0.7, 0.7, 6);
            for (int k = 0; k < 10; k++)
            {
                double a0 = k * Math.PI / 5, a1 = (k + 1) * Math.PI / 5;
                s.Hull(RMat.Of(k % 2 == 0 ? cloth[seed % 4] : Ramp.White), 0, 0, 27, Math.Cos(a0) * 14, Math.Sin(a0) * 14, 21, Math.Cos(a1) * 14, Math.Sin(a1) * 14, 21, 0, 0, 24.4);
            }
            s.Sphere(RMat.Of(Ramp.Yellow), 0, 0, 27.6, 1.2);
            return s.Render(true);
        }

        // ---------- the pigeons ----------

        static void SquareLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            for (int k = 0; k < AnnexPeople.Pigeons; k++)
            {
                AnnexMover m = AnnexPeople.Pigeon(k, seconds);
                int n = k;
                int x = g.X(m.I, m.J), y = g.Y(m.I, m.J, m.Z);
                if (m.Moving)
                    items.Add(Over(g, m.I, m.J, m.Z, 8, delegate(Px q)
                    {
                        bool up = (f.Ms / 110 + n) % 2 == 0;
                        int body = Pal.Shift(n % 5 == 0 ? 0xE8E8EE : 0x8A90A4), wing = Pal.Shift(n % 5 == 0 ? 0xFFFFFF : 0xB4BACB);
                        q.R(x - 2, y, 4, 2, body);
                        q.R(x - 4, y + (up ? -2 : 1), 3, 1, wing); q.R(x + 2, y + (up ? -2 : 1), 3, 1, wing);
                        q.P(x + (m.Di - m.Dj > 0 ? 2 : -3), y - 1, body);
                    }));
                else
                    items.Add(MkAt(g, ItemKind.Walker, m.I, m.J, delegate(Px q)
                    {
                        bool pecking = (f.Ms / 380 + n * 3) % 7 == 0;
                        int body = Pal.Shift(n % 5 == 0 ? 0xE8E8EE : 0x7A8096), side = m.Di > 0 ? 1 : -1;
                        q.RA(x - 2, y, 6, 2, 0x000000, 50);
                        q.R(x - 2, y - 3, 5, 3, body); q.R(x - 2 - side, y - 3, 2, 1, Pal.Shift(0x585E72));
                        q.R(x + side * 2, y - (pecking ? 1 : 5), 2, 2, body);
                        q.P(x + side * 4, y - (pecking ? 0 : 4), Pal.Shift(0xE8A040));
                        q.P(x - 1, y, Pal.Shift(0xD86A4A)); q.P(x + 1, y, Pal.Shift(0xD86A4A));
                    }));
            }
        }
    }
}
