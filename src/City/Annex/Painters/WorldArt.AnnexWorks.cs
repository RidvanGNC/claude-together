// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The factories, each of its own make: the old brick works with its two chimneys, the long hall with the roof like the teeth of a saw, the refinery with its
    // columns, tanks and flare, and the food factory with its silos, packing hall and belt. Smoke, steam, flame, a forklift and boxes that ride into a truck.
    static partial class WorldArt
    {
        static void WorksThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            double ci = t.CentreI, cj = t.CentreJ;
            string key = "w" + t.Kind + "." + t.Seed;
            switch (t.Kind)
            {
                case AnnexKind.BrickHall: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeBrickHall(thing); }), null)); break;
                case AnnexKind.SawtoothHall: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeSawtooth(thing); }), null)); break;
                case AnnexKind.PackingHall:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakePackingHall(thing); }), null));
                    foreach (double off in new[] { -1.4, 1.1 }) Smoke(items, g, ci + off, cj, 51, 0xF4F6F8, 6, 40, seconds, (int)(off * 10));
                    break;
                case AnnexKind.Chimney:
                    Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeChimney(thing); }));
                    Smoke(items, g, ci, cj, t.Height, t.Seed == 0 ? 0xC4C0BC : 0x8E8A90, 10, 96, seconds, t.Seed * 7);
                    break;
                case AnnexKind.Column:
                {
                    Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeColumn(thing); }));
                    Smoke(items, g, ci, cj, t.Height + 2, 0xF4F6F8, 4, 34, seconds, t.Seed * 5 + 2);
                    if (Pal.Night)
                    {
                        int x = g.X(ci, cj), y = g.Y(ci, cj, 0);
                        items.Add(Over(g, ci, cj, t.Height * 0.6, 100, delegate(Px q)
                        {
                            for (int z = 30; z < thing.Height - 10; z += 28)
                            {
                                q.R(x - 12, y - z + 4, 2, 2, Pal.WarmLight); q.RA(x - 14, y - z + 2, 6, 6, Pal.WarmLight, 60);
                                q.R(x + 10, y - z + 4, 2, 2, Pal.WarmLight); q.RA(x + 8, y - z + 2, 6, 6, Pal.WarmLight, 60);
                            }
                        }));
                    }
                    break;
                }
                case AnnexKind.Flare:
                {
                    int x = g.X(ci, cj), y = g.Y(ci, cj, 0), top = (int)t.Height - 8;
                    Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeFlare(thing); }));
                    items.Add(Over(g, ci, cj, top, 40, delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        foreach (int side in new[] { -1, 1 }) { qg.Line(x, y - top + 30, x + side * 34, y + 4, Pal.C(Ramp.Steel, 1), 1); }
                        FlameUp(q, qg, x, y - top - 4, 5, 22, f.Ms, 17);
                        if (Pal.Night) { q.RA(x - 18, y - top - 34, 36, 36, 0xFFA040, 36); q.RA(x - 10, y - top - 26, 20, 22, 0xFFC060, 44); }
                    }));
                    Smoke(items, g, ci, cj, top + 20, 0x6E6A6E, 5, 70, seconds, 31);
                    break;
                }
                case AnnexKind.Tank: Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeTank(thing); })); break;
                case AnnexKind.Sphere: Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeSphereTank(); })); break;
                case AnnexKind.PipeRack: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakePipeRack(thing); }), null)); break;
                case AnnexKind.Silo: Centred(items, g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeSilo(thing); })); break;
                case AnnexKind.Elevator:
                {
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeGrainTower(thing); }), null));
                    // the bridge that carries the grain over the silos
                    Sprite bridge = AnnexSprite("grainbridge", MakeGrainBridge);
                    double bi = 11.4, bj = 35.26;
                    int x = g.X(bi, bj), y = g.Y(bi, bj, 113);
                    items.Add(Mk(ItemKind.BridgePiece, new Box3(bi, 16.4, bj, bj + 0.32, 113, 124), x - bridge.Ax, y - bridge.Ay, x - bridge.Ax + bridge.Bmp.Width, y - bridge.Ay + bridge.Bmp.Height, delegate(Px q) { Stamp(q, bridge, x, y); }));
                    break;
                }
                case AnnexKind.Belt:
                {
                    Iso at = g;
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeBelt(thing); }), delegate(Px q)
                    {
                        Iso qg = new Iso(q, at.Ox, at.Oy);
                        for (int k = 0; k < AnnexShow.Boxes; k++)
                        {
                            double i = AnnexShow.Box(k, seconds);
                            if (i > 17.85) continue;
                            qg.Box(i - 0.14, 41.36, 11, 0.28, 0.3, 7, Ramp.Wood);
                            Point a = qg.Pt(i, 41.36, 18), b = qg.Pt(i, 41.66, 18);
                            qg.Line(a.X, a.Y, b.X, b.Y, Pal.C(Ramp.Cream, 3), 1);
                        }
                    }));
                    break;
                }
                case AnnexKind.Crates: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeCrates(thing); }), null)); break;
                case AnnexKind.ParkedTruck:
                {
                    CityCar c = new CityCar();
                    c.Kind = t.Seed == 0 ? 12 : 2; c.Style = t.Seed == 0 ? 2 : 5; c.Axis = 0; c.Dir = t.Seed == 0 ? -1 : 1; c.I = ci; c.J = cj; c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                    items.Add(Mk(ItemKind.Car, new Box3(t.I0, t.I1, t.J0, t.J1, 0, t.Height), g.X(t.I0, t.J1) - 8, g.Y(t.I0, t.J0, t.Height) - 8, g.X(t.I1, t.J0) + 8, g.Y(t.I1, t.J1, 0) + 8,
                        delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, true); }));
                    break;
                }
            }
        }

        /// <summary>Puffs of smoke or steam that rise from a place, drift with the wind and thin out.</summary>
        static void Smoke(List<Item> items, Iso g, double i, double j, double z, int rgb, int count, int rise, double seconds, int seed)
        {
            for (int k = 0; k < count; k++)
            {
                double life = (seconds * 7.0 / rise + k / (double)count + seed * 0.13) % 1.0;
                int x = g.X(i, j) + (int)(life * life * rise * 0.75 + Math.Sin(life * 9 + k + seed) * 3);
                int y = g.Y(i, j, z + life * rise);
                int r = 3 + (int)(life * Math.Min(15, rise / 6)), alpha = (int)(215 * (1 - life * 0.85) * Math.Min(1, life * 8) * (life < 0.9 ? 1 : (1 - life) * 10));
                items.Add(Over(g, i, j, z + life * rise, 30, delegate(Px q) { Puff(q, x, y, r, rgb, alpha); }));
            }
        }

        static void FlameUp(Px p, Iso g, int x, int y, int half, int len, long ms, int seed)
        {
            int[] tones = { 0xE8581E, 0xFFA830, 0xFFF0A8 };
            for (int k = 0; k < 3; k++)
            {
                int flick = City.Hash((int)(ms / 90), seed + k, 73) % 9 - 4;
                int h = Math.Max(1, half - k * 2), l = Math.Max(4, (len + flick) * (3 - k) / 3);
                g.Poly(tones[k], new Point(x - h, y), new Point(x - h - 1, y - l / 3), new Point(x + flick, y - l), new Point(x + h + 2, y - l / 2), new Point(x + h, y));
            }
        }

        // ---------- the brick works ----------

        static Sprite MakeBrickHall(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat brick = RMat.Of(Ramp.Brick), pale = RMat.Of(Ramp.Cream), roof = RMat.Of(Ramp.Slate), stone = RMat.Of(Ramp.Stone);
            s.Shadow(w / 2 + 7, d / 2 + 7, w / 2 + 5, d / 2 + 5);
            s.Box(stone, 1, w - 1, 1, d - 1, 0, 4);
            s.Box(brick, 3, w - 3, 3, d - 3, 4, 36);
            s.Box(pale, 2.4, w - 2.4, 2.4, d - 2.4, 20, 21.4);
            for (double a = 3; a < w - 3; a += 34.5) s.Box(RMat.Of(Ramp.Brick, -1), a, a + 3, d - 3, d - 1.6, 4, 36);
            for (double a = 10; a < w - 18; a += 17)
            {
                if (a > w / 2 - 24 && a < w / 2 + 8) continue;
                foreach (double z in new[] { 7.0, 23.0 })
                {
                    s.Box(pale, a - 1.4, a + 9.4, d - 3, d - 2.2, z - 1.4, z);
                    s.Box(Window(Pal.WarmLightDeep), a, a + 8, d - 3, d - 2.4, z, z + 8);
                    s.Hull(Window(Pal.WarmLightDeep), a, d - 3, z + 8, a + 8, d - 3, z + 8, a + 4, d - 3, z + 11.4, a, d - 2.4, z + 8, a + 8, d - 2.4, z + 8, a + 4, d - 2.4, z + 11.4);
                    s.Box(RMat.Of(Ramp.Dark, 2), a + 3.6, a + 4.4, d - 2.6, d - 2.1, z, z + 10);
                }
            }
            double m = w / 2 - 8;
            s.Box(pale, m - 12, m + 12, d - 3, d - 2.0, 4, 18);
            s.Box(RMat.Of(Ramp.Wood, -1), m - 10, m + 10, d - 3, d - 1.6, 4, 16);
            s.Box(RMat.Of(Ramp.Dark, 1), m - 0.5, m + 0.5, d - 2, d - 1.2, 4, 16);
            for (double b = 12; b < d - 16; b += 22)
                foreach (double z in new[] { 8.0, 24.0 })
                {
                    s.Box(pale, w - 3, w - 2.2, b - 1.4, b + 11.4, z - 1.4, z);
                    s.Box(Window(Pal.WarmLightDeep), w - 3, w - 2.4, b, b + 10, z, z + 9);
                    s.Box(RMat.Of(Ramp.Dark, 2), w - 2.6, w - 2.1, b + 4.6, b + 5.4, z, z + 9);
                }
            s.Box(pale, 1, w - 1, 1, d - 1, 36, 39);
            s.Hull(roof, 2, 2, 39, w - 2, 2, 39, 2, d - 2, 39, w - 2, d - 2, 39, 2, d / 2, 52, w - 2, d / 2, 52);
            s.Hull(brick, w - 4, 8, 39, w - 1.4, 8, 39, w - 4, d - 8, 39, w - 1.4, d - 8, 39, w - 4, d / 2, 49, w - 1.4, d / 2, 49);
            s.Frustum(pale, 'u', d / 2, 43, w - 1.6, 1.2, 4.4, 4.4, 10);
            s.Frustum(Window(Pal.WarmLight), 'u', d / 2, 43, w - 0.6, 0.8, 3.2, 3.2, 10);
            for (double a = 22; a < w - 20; a += 36) s.Box(RMat.Of(Ramp.Stone, -1), a, a + 12, d / 2 - 4, d / 2 + 4, 48, 55);
            SignBoard(s, pale, Loc.T("BRICK WORKS"), 98, d + 0.4, 45);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("BRICK WORKS"), 98, d + 0.4, 45, Pal.C(Ramp.Dark, 1));
            return sp;
        }

        static Sprite MakeChimney(AnnexThing t)
        {
            double h = t.Height;
            RayScene s = new RayScene();
            RMat brick = RMat.Of(Ramp.Brick), dark = RMat.Of(Ramp.Brick, -1);
            s.Shadow(7, 7, 17, 16);
            s.Box(RMat.Of(Ramp.Stone, -1), -12.6, 12.6, -12.6, 12.6, 0, 4);
            s.Box(brick, -11, 11, -11, 11, 4, 20);
            s.Box(RMat.Of(Ramp.Cream), -12, 12, -12, 12, 20, 23);
            s.Frustum(brick, 'z', 0, 0, 23, h - 31, 9.6, 6.8, 14);
            for (double z = 48; z < h - 30; z += 30) { double r = 9.6 - (z - 23) / (h - 31) * 2.8 + 0.35; s.Frustum(dark, 'z', 0, 0, z, 2.4, r, r, 14); }
            foreach (double z in new[] { h - 26, h - 18 }) { double r = 9.6 - (z - 23) / (h - 31) * 2.8 + 0.3; s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, z, 4, r, r, 14); }
            s.Frustum(RMat.Of(Ramp.Stone), 'z', 0, 0, h - 8, 3, 7.6, 8.4, 14);
            s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', 0, 0, h - 5, 4, 8.4, 8.0, 14);
            s.Frustum(RMat.Of(Ramp.Dark), 'z', 0, 0, h - 1.4, 1.6, 5.6, 5.6, 12);
            return s.Render(true);
        }

        // ---------- the long hall ----------

        static Sprite MakeSawtooth(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream), post = RMat.Of(Ramp.Stone), roof = RMat.Of(Ramp.Steel), edge = RMat.Of(Ramp.Slate);
            s.Shadow(w / 2 + 7, d / 2 + 7, w / 2 + 5, d / 2 + 5);
            s.Box(RMat.Of(Ramp.Stone, -1), 0, w, 0, d, 0, 4);
            s.Box(wall, 2, w - 2, 2, d - 2, 4, 33);
            s.Box(RMat.Of(Ramp.Green), 1.6, w - 1.6, 1.6, d - 1.6, 28, 31);
            for (double a = 2; a <= w - 5; a += (w - 7) / 6) s.Box(post, a, a + 3, d - 2, d - 0.8, 4, 33);
            // the great roller door, half rolled up
            double door = 44;
            s.Box(post, door - 3, door + 45, d - 2, d - 1.0, 4, 28);
            s.Box(Pal.Night ? RMat.Lamp(0x9A7A48) : RMat.Of(Ramp.Dark), door, door + 42, d - 2, d - 0.6, 4, 25);
            for (double z = 18; z < 25; z += 2.4) s.Box(RMat.Of(Ramp.Steel, z % 4.8 < 2.4 ? 0 : -1), door, door + 42, d - 1.4, d - 0.2, z, z + 2.4);
            for (double a = 100; a < w - 20; a += 22) { s.Box(post, a - 1.2, a + 14.2, d - 2, d - 1.4, 11, 24); s.Box(Window(Pal.WarmLight), a, a + 13, d - 2, d - 1.2, 12.4, 22.6); s.Box(post, a + 6, a + 7, d - 1.4, d - 0.9, 12, 23); }
            for (double b = 14; b < d - 18; b += 24) { s.Box(post, w - 2, w - 1.4, b - 1.2, b + 14.2, 11, 24); s.Box(Window(Pal.WarmLight), w - 2, w - 1.2, b, b + 13, 12.4, 22.6); }
            s.Box(edge, 0.6, w - 0.6, 0.6, d - 0.6, 33, 35);
            // the roof: four long teeth, each with its face of glass towards the light
            double tooth = (w - 4) / 4;
            for (int k = 0; k < 4; k++)
            {
                double a = 2 + k * tooth, b = a + tooth - 1;
                s.Hull(roof, a, 2, 35, b, 2, 35, b, 2, 55, a, d - 2, 35, b, d - 2, 35, b, d - 2, 55);
                s.Hull(edge, b - 2.4, 1.6, 53.6, b + 0.6, 1.6, 55, b - 2.4, d - 1.6, 53.6, b + 0.6, d - 1.6, 55, b - 2.4, 1.6, 55.6, b + 0.6, 1.6, 56.6, b - 2.4, d - 1.6, 55.6, b + 0.6, d - 1.6, 56.6);
                s.Box(Window(Pal.WarmLight), b - 0.4, b + 0.5, 6, d - 6, 38, 52);
                for (double v = 6; v < d - 6; v += 16) s.Box(edge, b - 0.2, b + 0.9, v, v + 1.2, 37, 53);
                for (double along = 0.25; along < 0.9; along += 0.3)
                {
                    double u = a + (b - a) * along, z = 35 + 20 * along;
                    s.Hull(RMat.Of(Ramp.Steel, -1), u, 2, z, u + 1.4, 2, z + 1.1, u, d - 1.6, z, u + 1.4, d - 1.6, z + 1.1, u, 2, z + 0.9, u + 1.4, 2, z + 2.0, u, d - 1.6, z + 0.9, u + 1.4, d - 1.6, z + 2.0);
                }
            }
            SignBoard(s, RMat.Of(Ramp.White), Loc.T("MOTOR PARTS"), 146, d + 0.2, 33);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("MOTOR PARTS"), 146, d + 0.2, 33, Pal.C(Ramp.Dark, 1));
            return sp;
        }

        // ---------- the refinery ----------

        static Sprite MakeColumn(AnnexThing t)
        {
            double h = t.Height, r = t.Seed == 0 ? 10.4 : (t.Seed == 1 ? 9.2 : 8.0);
            RayScene s = new RayScene();
            RMat body = RMat.Of(t.Seed == 1 ? Ramp.Steel : Ramp.White), deck = RMat.Of(Ramp.Stone, -1), rail = RMat.Of(Ramp.Yellow);
            s.Shadow(7, 7, r + 8, r + 7);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 5, r + 3, r + 3, 12);
            s.Frustum(RMat.Of(Ramp.Stone, -1), 'z', 0, 0, 5, 8, r + 1, r, 12);
            s.Frustum(body, 'z', 0, 0, 13, h - 19, r, r, 16);
            s.Sphere(body, 0, 0, h - 6, r, h - 6);
            for (double z = 34; z < h - 16; z += 28)
            {
                s.Frustum(deck, 'z', 0, 0, z, 2, r + 4.6, r + 4.6, 14);
                Ring(s, rail, 0, 0, r + 3.8, r + 4.8, z + 7, z + 8, 14);
                for (int k = 0; k < 10; k++) { double an = k * Math.PI / 5; s.Box(rail, Math.Cos(an) * (r + 4.2) - 0.4, Math.Cos(an) * (r + 4.2) + 0.4, Math.Sin(an) * (r + 4.2) - 0.4, Math.Sin(an) * (r + 4.2) + 0.4, z + 2, z + 8); }
                s.Frustum(RMat.Of(Ramp.Steel, -1), 'z', 0, 0, z - 14, 2, r + 0.4, r + 0.4, 16);
            }
            s.Frustum(RMat.Of(t.Seed == 2 ? Ramp.Orange : Ramp.Red), 'z', 0, 0, h - 14, 4, r + 0.3, r + 0.3, 16);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', r * 0.75 + 3, r * 0.5, 8, h - 14, 1.7, 1.7, 6);
            s.Box(RMat.Of(Ramp.Steel), r * 0.4, r * 0.75 + 3, r * 0.2, r * 0.8, h - 8, h - 6);
            for (double z = 8; z < h - 12; z += 4.6) s.Box(RMat.Of(Ramp.Dark, 2), -2.6, 2.6, r, r + 1.3, z, z + 0.9);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, h + r - 7, 6, 1.6, 1.2, 6);
            return s.Render(true);
        }

        static Sprite MakeFlare(AnnexThing t)
        {
            double h = t.Height - 8;
            RayScene s = new RayScene();
            s.Shadow(5, 5, 11, 10);
            s.Box(RMat.Of(Ramp.Concrete), -8, 8, -8, 8, 0, 5);
            for (int k = 0; k < 7; k++) s.Frustum(RMat.Of(k % 2 == 0 ? Ramp.Steel : Ramp.Stone), 'z', 0, 0, 5 + k * (h - 11) / 7, (h - 11) / 7, 3.2, 3.2, 10);
            s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', 0, 0, h - 6, 6, 4.2, 4.8, 10);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 5, 3, 5, h - 10, 0.9, 0.9, 5);
            s.Box(RMat.Of(Ramp.Yellow), -6, 6, -6, 6, h - 34, h - 32);
            return s.Render(true);
        }

        static Sprite MakeTank(AnnexThing t)
        {
            double h = t.Height - 10;
            RayScene s = new RayScene();
            Ramp body = t.Seed == 0 ? Ramp.Cream : Ramp.Steel;
            s.Shadow(8, 8, 27, 25);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 3, 23, 23, 16);
            s.Frustum(RMat.Of(body), 'z', 0, 0, 3, h - 3, 21, 21, 20);
            foreach (double z in new[] { h * 0.35, h * 0.68 }) s.Frustum(RMat.Of(body, -1), 'z', 0, 0, z, 1.6, 21.4, 21.4, 20);
            s.Frustum(RMat.Of(t.Seed == 0 ? Ramp.Green : Ramp.Red), 'z', 0, 0, h - 8, 5, 21.3, 21.3, 20);
            s.Frustum(RMat.Of(body, -1), 'z', 0, 0, h, 3, 22, 22, 20);
            s.Frustum(RMat.Of(body), 'z', 0, 0, h + 3, 6, 20, 5, 20);
            s.Frustum(RMat.Of(Ramp.Stone), 'z', 0, 0, h + 8, 3, 3.4, 3.4, 8);
            for (double z = 5; z < h + 3; z += 4.4) s.Box(RMat.Of(Ramp.Dark, 2), -3, 3, 20.4, 22.6, z, z + 1);
            return s.Render(true);
        }

        static Sprite MakeSphereTank()
        {
            RayScene s = new RayScene();
            s.Shadow(10, 10, 28, 25);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 2, 28, 28, 14);
            for (int k = 0; k < 6; k++) { double a = k * Math.PI / 3 + 0.4; s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', Math.Cos(a) * 19, Math.Sin(a) * 19, 2, 27, 1.6, 1.6, 6); }
            s.Sphere(RMat.Of(Ramp.Steel), 0, 0, 29, 24);
            s.Frustum(RMat.Of(Ramp.Yellow), 'z', 0, 0, 26.4, 5.2, 24.3, 24.3, 18);
            s.Frustum(RMat.Of(Ramp.Stone), 'z', 0, 0, 51, 4, 4, 3, 8);
            return s.Render(true);
        }

        static Sprite MakePipeRack(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Stone, -1);
            for (double a = 2; a < w - 4; a += (w - 7) / 5)
            {
                foreach (double v in new[] { 2.0, d - 4 }) s.Box(post, a, a + 3, v, v + 2.6, 0, 27);
                foreach (double z in new[] { 14.0, 25.0 }) s.Box(post, a, a + 3, 1, d - 1, z, z + 2);
            }
            Ramp[] cols = { Ramp.White, Ramp.Yellow, Ramp.Green, Ramp.Red };
            for (int k = 0; k < 4; k++) s.Frustum(RMat.Of(cols[k]), 'u', 4 + k * 4.6, k % 2 == 0 ? 29.4 : 18.4, 0, w, 2.2, 2.2, 8);
            s.Frustum(RMat.Of(Ramp.Steel), 'u', d / 2, 9, 4, w - 8, 1.6, 1.6, 6);
            for (double a = 30; a < w - 20; a += 52) s.Frustum(RMat.Of(Ramp.Steel), 'z', a, 4, 0, 30, 1.6, 1.6, 6);
            return s.Render(true);
        }

        // ---------- the food factory ----------

        static Sprite MakeSilo(AnnexThing t)
        {
            RayScene s = new RayScene();
            RMat body = RMat.Of(t.Seed == 1 ? Ramp.Cream : Ramp.White), ring = RMat.Of(Ramp.Stone);
            s.Shadow(8, 8, 23, 21);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 8, 19.6, 19.6, 16);
            s.Frustum(body, 'z', 0, 0, 8, 84, 17.6, 17.6, 20);
            for (double z = 22; z < 90; z += 14) s.Frustum(ring, 'z', 0, 0, z, 1.2, 17.9, 17.9, 20);
            s.Frustum(RMat.Of(Ramp.Green), 'z', 0, 0, 72, 7, 18.0, 18.0, 20);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 92, 3, 19.2, 19.2, 20);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 95, 15, 18.4, 3, 20);
            s.Frustum(ring, 'z', 0, 0, 109, 4, 3.6, 3.6, 8);
            s.Box(RMat.Of(Ramp.Wood, -1), -5, 5, 16.4, 18.6, 8, 20);
            for (double z = 22; z < 92; z += 4.4) s.Box(RMat.Of(Ramp.Dark, 2), 8, 13.4, 13.4, 15.6, z, z + 1);
            return s.Render(true);
        }

        static Sprite MakeGrainTower(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Concrete), dark = RMat.Of(Ramp.Slate);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 5, d / 2 + 5);
            s.Box(wall, 3, w - 3, 3, d - 3, 0, 112);
            for (double z = 18; z < 104; z += 20) { s.Box(Window(Pal.WarmLightDeep), 11, 18, d - 3, d - 2.2, z, z + 9); s.Box(Window(Pal.WarmLightDeep), w - 3, w - 2.2, 11, 18, z + 6, z + 15); }
            s.Box(RMat.Of(Ramp.Green), 1, w - 1, 1, d - 1, 112, 129);
            s.Box(Window(Pal.WarmLight), 7, w - 7, d - 1.4, d - 0.4, 118, 125);
            s.Box(dark, -0.5, w + 0.5, -0.5, d + 0.5, 129, 132);
            s.Hull(dark, 0, 0, 132, w, 0, 132, 0, d, 132, w, d, 132, 0, d / 2, 141, w, d / 2, 141);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', w - 5, d - 5, 0, 112, 2.0, 2.0, 6);
            s.Box(RMat.Of(Ramp.Wood, -1), w - 3, w - 1.8, 5, 15, 0, 16);
            return s.Render(true);
        }

        static Sprite MakeGrainBridge()
        {
            RayScene s = new RayScene();
            s.Box(RMat.Of(Ramp.Steel), 0, 122, 0, 7.6, 1, 8);
            s.Box(RMat.Of(Ramp.Slate), -1, 122, -0.6, 8.2, 8, 10);
            s.Box(RMat.Of(Ramp.Stone, -1), 0, 122, 0.4, 7.2, 0, 1);
            for (double a = 5; a < 116; a += 11) s.Box(Window(Pal.WarmLightDeep), a, a + 5, 7.6, 8.4, 2.6, 6.4);
            foreach (double a in new[] { 12.0, 54.0, 96.0 }) s.Frustum(RMat.Of(Ramp.Stone), 'z', a, 3.8, -4, 5, 2.4, 2.4, 6);
            return s.Render(true);
        }

        static Sprite MakePackingHall(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream), trim = RMat.Of(Ramp.Green), roof = RMat.Of(Ramp.Terra);
            s.Shadow(w / 2 + 6, d / 2 + 6, w / 2 + 5, d / 2 + 5);
            s.Box(RMat.Of(Ramp.Stone, -1), 0, w, 0, d, 0, 3);
            s.Box(wall, 2, w - 2, 2, d - 2, 3, 26);
            s.Box(trim, 1.4, w - 1.4, 1.4, d - 1.4, 22, 26);
            for (double a = 8; a < w - 34; a += 17) { s.Box(trim, a - 1.2, a + 11.2, d - 2, d - 1.5, 7, 18); s.Box(Window(Pal.WarmLight), a, a + 10, d - 2, d - 1.2, 8.2, 16.8); }
            s.Box(RMat.Of(Ramp.Wood), w - 26, w - 8, d - 2, d - 1.0, 3, 19);
            s.Box(RMat.Of(Ramp.Dark, 1), w - 17.5, w - 16.5, d - 1.4, d - 0.6, 3, 19);
            for (double b = 12; b < d - 14; b += 20) { s.Box(trim, w - 2, w - 1.5, b - 1.2, b + 11.2, 7, 18); s.Box(Window(Pal.WarmLight), w - 2, w - 1.2, b, b + 10, 8.2, 16.8); }
            // the round roof, made of its arch
            List<double> pts = new List<double>();
            for (int k = 0; k <= 8; k++)
            {
                double an = k * Math.PI / 8, v = d / 2 - Math.Cos(an) * (d / 2), z = 26 + Math.Sin(an) * 14;
                pts.AddRange(new[] { 0.6, v, z, w - 0.6, v, z });
            }
            s.Hull(roof, pts.ToArray());
            foreach (double a in new[] { w / 2 - 1.4 * 24, w / 2 + 1.1 * 24 })
            {
                s.Frustum(RMat.Of(Ramp.Steel), 'z', a, d / 2, 36, 13, 3.4, 3.4, 8);
                s.Frustum(RMat.Of(Ramp.Slate), 'z', a, d / 2, 49, 2.4, 5, 4, 8);
            }
            SignBoard(s, trim, Loc.T("BISCUITS"), w / 2 - 6, d + 0.4, 28);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("BISCUITS"), w / 2 - 6, d + 0.4, 28, Pal.C(Ramp.White, 3));
            return sp;
        }

        static Sprite MakeBelt(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            s.Shadow(w / 2 + 2, d / 2 + 3, w / 2, d / 2);
            for (double a = 4; a < w - 4; a += 22) foreach (double v in new[] { 1.0, d - 3 }) s.Box(RMat.Of(Ramp.Stone, -1), a, a + 2.4, v, v + 2, 0, 8);
            s.Box(RMat.Of(Ramp.Yellow, -1), 0, w, 0, d, 8, 10);
            s.Box(RMat.Of(Ramp.Dark, 1), 0, w, 1.4, d - 1.4, 10, 11);
            foreach (double a in new[] { 1.0, w - 3.4 }) s.Frustum(RMat.Of(Ramp.Steel), 'v', a + 1.2, 9, 0.6, d - 1.2, 2.2, 2.2, 8);
            return s.Render(true);
        }

        static Sprite MakeCrates(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            s.Shadow(w / 2 + 2, d / 2 + 2, w / 2, d / 2);
            Action<double, double, double, double, Ramp> crate = delegate(double u, double v, double z, double size, Ramp r)
            {
                s.Box(RMat.Of(r), u, u + size, v, v + size, z, z + size - 1);
                s.Box(RMat.Of(r, -1), u - 0.2, u + size + 0.2, v - 0.2, v + size + 0.2, z + size * 0.42, z + size * 0.58);
            };
            crate(0, 3, 0, 11, Ramp.Wood); crate(12, 5, 0, 9, Ramp.Wood);
            crate(2, 5, 10, 8, t.Seed == 0 ? Ramp.Orange : Ramp.Green);
            s.Frustum(RMat.Of(t.Seed == 0 ? Ramp.Blue : Ramp.Red), 'z', w - 4.6, d / 2, 0, 10, 4, 4, 10);
            return s.Render(true);
        }

        // ---------- the forklift ----------

        static Sprite MakeForklift(int di, int dj, bool loaded)
        {
            RayScene s = new RayScene();
            if (di != 0) s.Xf = delegate(double u, double v, double z) { return new[] { di * u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, dj * u, z }; };
            RMat body = RMat.Of(Ramp.Yellow), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 13, 9);
            foreach (double u in new[] { -6.0, 4.0 }) foreach (double v in new[] { -5.8, 5.8 }) s.Frustum(dark, 'v', u, 2.8, v - 1.4, 2.8, 2.8, 2.8, 8);
            s.Box(body, -9, 7, -5, 5, 2.4, 8);
            s.Box(RMat.Of(Ramp.Yellow, -1), -10, -6, -5, 5, 8, 10.4);
            foreach (double u in new[] { -5.4, 4.0 }) foreach (double v in new[] { -4.6, 3.8 }) s.Box(dark, u, u + 0.8, v, v + 0.8, 8, 17);
            s.Box(body, -6, 5.2, -5, 5, 17, 18.2);
            s.Box(RMat.Of(Ramp.Blue), -3.4, 0, -2.4, 2.4, 8, 13.4); s.Sphere(RMat.Fix(0xE8B890), -1.8, 0, 15, 1.9);
            foreach (double v in new[] { -3.6, 2.8 }) { s.Box(steel, 7.4, 8.6, v, v + 0.8, 1, 19); s.Box(steel, 8.6, 15.4, v, v + 0.8, loaded ? 4 : 1, loaded ? 5 : 2); }
            if (loaded) { s.Box(RMat.Of(Ramp.Wood), 8.8, 16, -4.6, 4.6, 5, 12); s.Box(RMat.Of(Ramp.Wood, -1), 8.7, 16.1, -4.7, 4.7, 8, 9); s.Box(RMat.Of(Ramp.Orange), 9.8, 14.6, -3, 3, 12, 16); }
            return s.Render(true);
        }

        static void WorksLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            bool loaded;
            AnnexMover m = AnnexShow.Forklift(seconds, out loaded);
            int di = Math.Abs(m.Di) >= Math.Abs(m.Dj) ? (m.Di < 0 ? -1 : 1) : 0, dj = di != 0 ? 0 : (m.Dj < 0 ? -1 : 1);
            if (Math.Abs(m.Di) < 1e-6 && Math.Abs(m.Dj) < 1e-6) { di = 0; dj = 1; }
            bool load = loaded;
            Sprite s = AnnexSprite("fork" + di + dj + (load ? "l" : ""), delegate { return MakeForklift(di, dj, load); });
            int x = g.X(m.I, m.J), y = g.Y(m.I, m.J, 0);
            double hi = di != 0 ? 0.5 : 0.28, hj = di != 0 ? 0.28 : 0.5;
            items.Add(Mk(ItemKind.Car, Box3.Around(m.I, m.J, hi, hj, 0, 20), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q)
            {
                Stamp(q, s, x, y);
                if (f.Ms / 300 % 2 == 0) { q.R(x - 1, y - 21, 3, 2, 0xFFB020); q.RA(x - 3, y - 23, 7, 6, 0xFFB020, 70); }
            }));
        }
    }
}
