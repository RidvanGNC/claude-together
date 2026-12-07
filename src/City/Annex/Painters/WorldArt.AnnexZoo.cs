// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // What stands in the zoo: the wall and gate, the barriers of the habitats, rocks, trees, ice and climbing frames, the huts and the houses (docs/rework/10, phase 20).
    static partial class WorldArt
    {
        static bool ZooSees(Iso g, double i, double j, int margin)
        {
            int x = g.X(i, j), y = g.Y(i, j, 0);
            return annexBuf == null || x > -margin && x < annexBuf.Width + margin && y > -margin && y < annexBuf.Height + margin;
        }

        static void ZooItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            string light = Pal.Night ? "n" : "d";
            foreach (AnnexThing each in annexSheet.Things)
            {
                AnnexThing t = each;
                if (!ZooSees(g, t.CentreI, t.CentreJ, 360)) continue;
                double wide = Math.Round((t.I1 - t.I0) * 100) / 100, deep = Math.Round((t.J1 - t.J0) * 100) / 100;
                string key = "zoo:" + t.Kind + ":" + t.Seed + ":" + wide + "x" + deep + light;
                switch (t.Kind)
                {
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Cafe: SquareThing(items, g, t, seconds, f); break;
                    case AnnexKind.ZooWall:
                    case AnnexKind.ZooRockWall:
                    case AnnexKind.ZooLowWall: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeZooWall(t); }), null)); break;
                    case AnnexKind.ZooFence:
                    case AnnexKind.ZooRail: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooFence(t); }), null)); break;
                    case AnnexKind.ZooGlass:
                        {
                            AnnexThing pane = t;
                            items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooGlass(pane); }), delegate(Px q) { ZooPane(q, new Iso(q, g.Ox, g.Oy), pane); }));
                            break;
                        }
                    case AnnexKind.ZooArch:
                        {
                            Sprite arch = AnnexSprite(key + Loc.Lang, delegate { return MakeZooArch(t); });
                            int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                            items.Add(Mk(ItemKind.Building, new Box3(t.I0, t.I1, t.J0, t.J1, 54, 80), x - arch.Ax, y - arch.Ay, x - arch.Ax + arch.Bmp.Width, y - arch.Ay + arch.Bmp.Height, delegate(Px q) { Stamp(q, arch, x, y); }));
                            break;
                        }
                    case AnnexKind.ZooGatePost: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeZooGatePost(t); }), null)); break;
                    case AnnexKind.ZooBoard: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooBoard(t); }), null)); break;
                    case AnnexKind.ZooHut: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("zoo:hut" + light, delegate { return MakeZooHut(t); }), null)); break;
                    case AnnexKind.ZooRock: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooRock(t); }), null)); break;
                    case AnnexKind.ZooAcacia: items.Add(Standing(g, ItemKind.Tree, t, AnnexSprite("zoo:acacia" + t.Seed + light, delegate { return MakeAcacia(t); }), null)); break;
                    case AnnexKind.ZooIce: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooIce(t); }), null)); break;
                    case AnnexKind.ZooFrame:
                        {
                            AnnexThing frame = t;
                            items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeZooFrame(frame); }), delegate(Px q) { FrameMonkey(q, new Iso(q, g.Ox, g.Oy), frame, seconds); }));
                            break;
                        }
                    case AnnexKind.ZooCave: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeZooCave(t); }), null)); break;
                    case AnnexKind.ZooHouse:
                        {
                            AnnexThing house = t;
                            Sprite s = AnnexSprite(key + Loc.Lang, delegate { return MakeZooHouse(house); });
                            items.Add(Standing(g, ItemKind.Building, t, s, delegate(Px q) { ZooHouseLive(q, new Iso(q, g.Ox, g.Oy), house, seconds); }));
                            break;
                        }
                    case AnnexKind.ZooMap: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite(key, delegate { return MakeZooMapBoard(t); }), null)); break;
                    case AnnexKind.ZooStation: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeZooStop(t); }), null)); break;
                }
            }
            ZooLife(items, g, seconds, f);
        }

        // ---------- walls, fences, glass ----------

        static Sprite MakeZooWall(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            bool along = w >= d;
            RayScene s = new RayScene();
            if (t.Kind == AnnexKind.ZooRockWall)
            {
                RMat rock = RMat.Of(Ramp.Stone, 0), dark = RMat.Of(Ramp.Slate, 0), light = RMat.Of(Ramp.Stone, 1), leaf = RMat.Of(Ramp.Leaf, 0);
                double len = along ? w : d, thick = along ? d : w;
                s.Box(dark, 0, w, 0, d, 0, 8);
                int n = 0;
                for (double a = 3; a < len - 1; a += 6.4, n++)
                {
                    int h = City.Hash(n, t.Seed, 4511);
                    double r = 4.2 + (h % 5) * 0.55, up = 8 + (h / 5 % 7);
                    double u = along ? a : thick / 2, v = along ? thick / 2 : a;
                    s.Sphere(h % 3 == 0 ? light : rock, u, v, up, r);
                    if (h % 5 == 0) s.Sphere(leaf, u, v, up + r * 0.7, r * 0.55);
                }
                return s.Render(true);
            }
            double high = t.Height - 4;
            RMat body = RMat.Of(t.Kind == AnnexKind.ZooWall ? Ramp.Sand : Ramp.Brick, 1), cap = RMat.Of(Ramp.Stone, 2);
            s.Box(body, 0, w, 0, d, 0, high);
            s.Box(cap, 0, w, 0, d, high, high + 3);
            if (t.Kind == AnnexKind.ZooWall)
                for (double a = 2; a < (along ? w : d) - 3; a += 24)
                {
                    if (along) s.Box(cap, a, a + 4, -0.6, d + 0.6, 0, high + 6);
                    else s.Box(cap, -0.6, w + 0.6, a, a + 4, 0, high + 6);
                }
            return s.Render(true);
        }

        static Sprite MakeZooFence(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            bool along = w >= d, metal = t.Kind == AnnexKind.ZooRail;
            RayScene s = new RayScene();
            RMat post = RMat.Of(metal ? Ramp.Steel : Ramp.Wood, 0), bar = RMat.Of(metal ? Ramp.Steel : Ramp.Wood, 2);
            double len = along ? w : d, mid = (along ? d : w) / 2, high = t.Height;
            for (double a = 1; a < len; a += 12)
            {
                if (along) s.Box(post, a - 1, a + 1, mid - 1, mid + 1, 0, high);
                else s.Box(post, mid - 1, mid + 1, a - 1, a + 1, 0, high);
            }
            foreach (double z in metal ? new[] { high - 1.6 } : new[] { high - 3, high * 0.45 })
            {
                if (along) s.Box(bar, 0, w, mid - 0.6, mid + 0.6, z - 0.9, z + 0.9);
                else s.Box(bar, mid - 0.6, mid + 0.6, 0, d, z - 0.9, z + 0.9);
            }
            return s.Render(false);
        }

        static Sprite MakeZooGlass(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            bool along = w >= d;
            RayScene s = new RayScene();
            RMat foot = RMat.Of(Ramp.Concrete, 1), post = RMat.Of(Ramp.Steel, 2);
            double len = along ? w : d, mid = (along ? d : w) / 2;
            s.Box(foot, 0, w, 0, d, 0, 4);
            for (double a = 0.8; a < len; a += 24)
            {
                if (along) s.Box(post, a - 0.8, a + 0.8, mid - 0.8, mid + 0.8, 4, t.Height);
                else s.Box(post, mid - 0.8, mid + 0.8, a - 0.8, a + 0.8, 4, t.Height);
            }
            if (along) s.Box(post, 0, w, mid - 0.7, mid + 0.7, t.Height - 1.2, t.Height);
            else s.Box(post, mid - 0.7, mid + 0.7, 0, d, t.Height - 1.2, t.Height);
            return s.Render(false);
        }

        // the glass itself: see-through, with a glint
        static void ZooPane(Px p, Iso g, AnnexThing t)
        {
            bool along = t.I1 - t.I0 >= t.J1 - t.J0;
            double i0 = t.I0, i1 = t.I1, j0 = t.J0, j1 = t.J1;
            if (along) { j0 = j1 = (t.J0 + t.J1) / 2; } else { i0 = i1 = (t.I0 + t.I1) / 2; }
            Glaze(p.G, Pal.Shift(0xBFE4F2), 54, g.Pt(i0, j0, 4), g.Pt(i1, j1, 4), g.Pt(i1, j1, t.Height - 1), g.Pt(i0, j0, t.Height - 1));
            Point a = g.Pt(i0 + (i1 - i0) * 0.3, j0 + (j1 - j0) * 0.3, t.Height - 3);
            p.RA(a.X, a.Y, 2, 5, 0xFFFFFF, Pal.Night ? 40 : 110);
        }

        // ---------- the gate ----------

        static Sprite MakeZooGatePost(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Sand, 2), stone = RMat.Of(Ramp.Stone, 2), roof = RMat.Of(Ramp.Green, 1), glass = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Glass, 1), dark = RMat.Of(Ramp.Wood, 0);
            s.Box(stone, -1, w + 1, -1, d + 1, 0, 5);
            s.Box(wall, 0, w, 0, d, 5, 50);
            s.Box(stone, -2, w + 2, -2, d + 2, 50, 55);
            s.Frustum(roof, 'z', w / 2, d / 2, 55, 24, w * 0.74, 2, 4);
            s.Sphere(RMat.Of(Ramp.Yellow, 2), w / 2, d / 2, 80, 3.5);
            s.Box(stone, w * 0.1, w * 0.9, d - 0.4, d + 0.8, 36, 39);
            s.Box(glass, w * 0.32, w * 0.68, d - 0.2, d + 0.6, 40, 47);
            // the ticket window on the front, with its counter
            s.Box(dark, w / 2 - 12, w / 2 + 12, d - 0.4, d + 0.6, 11, 27);
            s.Box(glass, w / 2 - 10, w / 2 + 10, d, d + 1, 13, 25);
            s.Box(stone, w / 2 - 13, w / 2 + 13, d - 0.4, d + 4, 9, 11.5);
            return s.Render(true);
        }

        static Sprite MakeZooArch(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood, 1), board = RMat.Of(Ramp.Green, 1), leaf = RMat.Of(Ramp.Leaf, 1);
            s.Box(wood, -2, w + 2, d / 2 - 2, d / 2 + 2, 56, 60);
            string name = Loc.T("ZOO");
            double half = PixelFont.Width(name) + 8, mid = w / 2;
            s.Box(board, mid - half, mid + half, d / 2 - 1.4, d / 2 + 1.4, 60, 76);
            for (int k = 0; k < 9; k++) s.Sphere(leaf, 4 + k * (w - 8) / 8.0, d / 2, 60.5, 3.0 + (k % 3) * 0.6);
            Sprite sp = s.Render(true);
            FaceText(sp, name, mid - PixelFont.Width(name) + 1, d / 2 + 1.8, 72, 0xF8F0C8, 2, false);
            return sp;
        }

        static Sprite MakeZooBoard(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Wood, 0), plate = RMat.Of(Ramp.Cream, 2);
            AnimalSpec kind = AnimalSpec.Of((AnimalKind)t.Seed);
            s.Box(post, 3, 5, d / 2 - 1, d / 2 + 1, 0, 9);
            s.Box(post, w - 5, w - 3, d / 2 - 1, d / 2 + 1, 0, 9);
            s.Box(plate, 1, w - 1, d / 2 - 1, d / 2 + 1, 8, 16);
            // a picture of the coat and two lines of writing
            s.Box(RMat.Fix(kind.Coat), 3, 10, d / 2 + 0.8, d / 2 + 1.4, 9.5, 14.5);
            s.Box(RMat.Fix(kind.Dark), 4.5, 6, d / 2 + 1.2, d / 2 + 1.6, 9.5, 14.5);
            s.Box(post, 12, w - 3, d / 2 + 0.8, d / 2 + 1.4, 13, 14);
            s.Box(post, 12, w - 6, d / 2 + 0.8, d / 2 + 1.4, 10.5, 11.5);
            return s.Render(true);
        }

        static Sprite MakeZooHut(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Wood, 2), trim = RMat.Of(Ramp.Wood, 0), roof = RMat.Of(Ramp.Terra, 1);
            s.Box(wall, 1, w - 1, 1, d - 1, 0, 17);
            s.Box(trim, w * 0.2, w * 0.45, d - 1.4, d - 0.6, 0, 13);
            s.Box(Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Glass, 1), w * 0.6, w * 0.82, d - 1.4, d - 0.6, 7, 12);
            s.Hull(roof, -1, -1, 17, w + 1, -1, 17, -1, d + 1, 17, w + 1, d + 1, 17, -1, d / 2, 23, w + 1, d / 2, 23);
            return s.Render(true);
        }

        // ---------- what stands in the habitats ----------

        static Sprite MakeZooRock(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat a = RMat.Of(Ramp.Stone, 0), b = RMat.Of(Ramp.Slate, 1), c = RMat.Of(Ramp.Stone, 1);
            double r = w * 0.32, high = t.Height;
            s.Shadow(w / 2, d / 2, w * 0.55, d * 0.5);
            s.Sphere(a, w * 0.42, d * 0.5, r * 0.5, r, 0);
            s.Sphere(b, w * 0.7, d * 0.6, r * 0.35, r * 0.7, 0);
            s.Sphere(c, w * 0.45, d * 0.4, Math.Max(r * 0.8, high - r * 0.8), r * 0.7);
            if (t.Seed == 2) s.Sphere(RMat.Of(Ramp.Grass, 1), w * 0.3, d * 0.75, 2, r * 0.4, 0);
            return s.Render(true);
        }

        static Sprite MakeAcacia(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24;
            RayScene s = new RayScene();
            RMat trunk = RMat.Of(Ramp.Wood, 0), leaf = RMat.Of(Ramp.Leaf, 0), top = RMat.Of(Ramp.Grass, 1);
            double m = w / 2;
            s.Shadow(m, m, 18, 18);
            s.Frustum(trunk, 'z', m, m, 0, 28, 2.4, 1.6, 6);
            s.Hull(trunk, m - 1, m - 1, 26, m + 1, m + 1, 26, m - 12, m - 3, 42, m - 11, m - 1, 42);
            s.Hull(trunk, m - 1, m - 1, 24, m + 1, m + 1, 24, m + 11, m + 4, 40, m + 12, m + 2, 40);
            // the flat crown
            double[][] at = { new[] { -13.0, -3, 43 }, new[] { 12.0, 4, 41 }, new[] { 0.0, 0, 47 }, new[] { -4.0, 9, 44 }, new[] { 6.0, -9, 45 } };
            for (int k = 0; k < at.Length; k++) s.Sphere(k % 2 == t.Seed % 2 ? leaf : top, m + at[k][0], m + at[k][1], at[k][2] - 5, 10 - (k % 3), at[k][2] - 4);
            return s.Render(true);
        }

        static Sprite MakeZooIce(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat white = RMat.Of(Ramp.White, 2), blue = RMat.Of(Ramp.Glass, 2), shade = RMat.Of(Ramp.White, 1);
            s.Hull(white, 2, 3, 0, w - 4, 2, 0, 3, d - 3, 0, w - 3, d - 4, 0, w * 0.3, d * 0.3, t.Height - 4, w * 0.55, d * 0.45, t.Height - 8);
            s.Hull(blue, w * 0.45, d * 0.4, 0, w - 1, d * 0.5, 0, w * 0.6, d - 1, 0, w - 2, d - 2, 0, w * 0.72, d * 0.7, t.Height * 0.55);
            s.Box(shade, 3, w * 0.5, d - 7, d - 2, 0, 5 + t.Seed * 2);
            return s.Render(true);
        }

        static Sprite MakeZooFrame(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat log = RMat.Of(Ramp.Wood, 1), plank = RMat.Of(Ramp.Wood, 2), rope = RMat.Of(Ramp.Sand, 1), tyre = RMat.Of(Ramp.Dark, 1);
            s.Shadow(w / 2, d / 2, w * 0.45, d * 0.4);
            foreach (double u in new[] { 8.0, w - 8 })
                foreach (double v in new[] { d * 0.3, d * 0.7 }) s.Frustum(log, 'z', u, v, 0, 40, 2.2, 1.8, 5);
            s.Box(plank, 4, w * 0.52, d * 0.2, d * 0.8, 22, 25);
            s.Box(plank, w * 0.56, w - 4, d * 0.2, d * 0.8, 36, 39);
            s.Box(log, 6, w - 6, d * 0.49, d * 0.53, 38, 40);
            s.Box(rope, w * 0.4, w * 0.4 + 1, d * 0.84, d * 0.86, 12, 38);
            s.Sphere(tyre, w * 0.4, d * 0.85, 10, 4);
            // a ramp up to the lower floor
            s.Hull(plank, w * 0.2, d * 0.8, 21, w * 0.34, d * 0.8, 21, w * 0.2, d + 4, 0, w * 0.34, d + 4, 0, w * 0.2, d * 0.8, 23, w * 0.34, d * 0.8, 23);
            return s.Render(true);
        }

        // somebody who sits on top
        static void FrameMonkey(Px p, Iso g, AnnexThing t, double seconds)
        {
            AnimalLook who = AnimalLook.Of(AnimalKind.Monkey, t.Seed * 7 + (int)t.I0, false, t.Seed % 2 == 0);
            bool awake = seconds % 86400 >= ZooShow.Wake && seconds % 86400 < ZooShow.Sleep;
            AnimalPose pose = !awake ? AnimalPose.Sleep : ((int)(seconds / 23 + t.I0) % 3 == 0 ? AnimalPose.Eat : AnimalPose.Sit);
            double i = t.I0 + (t.I1 - t.I0) * 0.74, j = t.CentreJ;
            DrawAnimal(p, who, pose, AnimalMotion.FrameAt(AnimalKind.Monkey, pose, 0, seconds + t.I0), 1, g.X(i, j), g.Y(i, j, 39), false);
        }

        static Sprite MakeZooCave(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat a = RMat.Of(Ramp.Stone, 0), b = RMat.Of(Ramp.Slate, 1), c = RMat.Of(Ramp.Stone, 1), hole = RMat.Of(Ramp.Dark, 0);
            s.Sphere(a, w * 0.36, d * 0.4, 6, 26, 0);
            s.Sphere(b, w * 0.7, d * 0.38, 2, 24, 0);
            s.Sphere(c, w * 0.52, d * 0.3, 20, 17);
            s.Box(hole, w * 0.4, w * 0.62, d * 0.72, d * 0.86, 0, 15);
            s.Sphere(hole, w * 0.51, d * 0.74, 14, 8);
            return s.Render(true);
        }

        // ---------- the houses ----------

        static Sprite MakeZooHouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat glass = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Glass, 1), frame = RMat.Of(Ramp.White, 2), dark = RMat.Of(Ramp.Wood, 0), stone = RMat.Of(Ramp.Stone, 1);
            double mid = w / 2, high = t.Height - 14;
            s.Shadow(mid + 6, d / 2 + 6, w / 2 + 8, d / 2 + 6);
            string name;
            RMat wall, roof;
            switch (t.Seed)
            {
                case 0: name = Loc.T("REPTILES"); wall = RMat.Of(Ramp.Sand, 1); roof = RMat.Of(Ramp.Pine, 1); break;
                case 1: name = Loc.T("AQUARIUM"); wall = RMat.Of(Ramp.Blue, 2); roof = RMat.Of(Ramp.Sea, 1); break;
                case 2: name = Loc.T("AVIARY"); wall = RMat.Of(Ramp.Stone, 2); roof = RMat.Of(Ramp.Steel, 1); break;
                case 3: name = Loc.T("CLINIC"); wall = RMat.Of(Ramp.White, 2); roof = RMat.Of(Ramp.Slate, 1); break;
                default: name = Loc.T("ZOO SHOP"); wall = RMat.Of(Ramp.Wood, 2); roof = RMat.Of(Ramp.Terra, 2); break;
            }
            double doorU = mid;
            if (t.Seed == 2)
            {
                // the great cage: a low wall, ribs and rings; the net is drawn over it
                s.Box(RMat.Of(Ramp.Grass, 1), 0, w, 0, d, 0, 1.5);
                s.Box(wall, 0, w, 0, 4, 0, 12); s.Box(wall, 0, w, d - 4, d, 0, 12); s.Box(wall, 0, 4, 0, d, 0, 12); s.Box(wall, w - 4, w, 0, d, 0, 12);
                for (int k = 0; k < 14; k++) s.Sphere(RMat.Of(k % 3 == 0 ? Ramp.Pine : Ramp.Leaf, k % 2), 16 + City.Hash(k, 2, 167) % (int)(w - 32), 14 + City.Hash(2, k, 169) % (int)(d - 28), 5, 6 + k % 4);
                s.Box(RMat.Of(Ramp.Sea, 2), w * 0.45, w * 0.62, d * 0.55, d * 0.8, 1.5, 2.2);
                for (int k = 0; k <= 4; k++)
                    foreach (double v in new[] { 1.5, d - 1.5 })
                    {
                        double u = 2 + k * (w - 4) / 4.0;
                        s.Box(roof, u - 1.2, u + 1.2, v - 1.2, v + 1.2, 12, high - 6);
                        s.Hull(roof, u - 1, v - 1, high - 7, u + 1, v + 1, high - 7, u - 1, d / 2 - 1, high + 8, u + 1, d / 2 + 1, high + 8);
                    }
                s.Box(roof, 0, w, d / 2 - 1, d / 2 + 1, high + 7, high + 9);
                s.Box(roof, 0, w, 0, 2, high - 7, high - 5); s.Box(roof, 0, w, d - 2, d, high - 7, high - 5);
                s.Sphere(RMat.Of(Ramp.Leaf, 1), w * 0.25, d * 0.45, 20, 12); s.Sphere(RMat.Of(Ramp.Grass, 1), w * 0.72, d * 0.55, 16, 10);
                s.Frustum(dark, 'z', w * 0.25, d * 0.45, 12, 8, 2, 1.6, 5);
            }
            else
            {
                s.Box(stone, -1, w + 1, -1, d + 1, 0, 4);
                s.Box(wall, 0, w, 0, d, 4, high);
                s.Box(frame, -1.5, w + 1.5, -1.5, d + 1.5, high, high + 3);
                if (t.Seed == 1)
                    for (int k = 0; k < 4; k++) s.Frustum(roof, 'v', (k + 0.5) * w / 4, high + 3, 0, d, w / 8, w / 8, 10);          // a roof of waves
                else if (t.Seed == 3) s.Box(roof, 3, w - 3, 3, d - 3, high + 3, high + 7);
                else s.Hull(roof, -2, -2, high + 3, w + 2, -2, high + 3, -2, d + 2, high + 3, w + 2, d + 2, high + 3, w * 0.18, d / 2, high + 14, w * 0.82, d / 2, high + 14);
                if (t.Seed == 0 || t.Seed == 4)
                {
                    s.Box(frame, w * 0.18, w * 0.82, d / 2 - 1.5, d / 2 + 1.5, high + 13, high + 15.5);                              // the ridge
                    for (double u = w * 0.24; u < w * 0.74; u += 36) { s.Box(frame, u, u + 22, d * 0.62, d * 0.8, high + 6, high + 10.5); s.Box(glass, u + 2, u + 20, d * 0.64, d * 0.78, high + 6, high + 11.2); }
                }
                else if (t.Seed == 1)
                    for (int k = 0; k < 4; k++)
                    {
                        double u = (k + 0.5) * w / 4;
                        s.Box(frame, u - 1.2, u + 1.2, 4, d - 4, high + 3 + w / 8 - 2, high + 3 + w / 8 + 0.8);
                        foreach (double v in new[] { d * 0.3, d * 0.7 }) { s.Sphere(frame, u, v, high + 3 + w / 8, 8, high + 3 + w / 8); s.Sphere(glass, u, v, high + 4.5 + w / 8, 6, high + 3.5 + w / 8); }
                    }
                else if (t.Seed == 3)
                {
                    s.Box(frame, 3, w - 3, 3, 6, high + 7, high + 9); s.Box(frame, 3, w - 3, d - 6, d - 3, high + 7, high + 9);
                    foreach (double u in new[] { w * 0.2, w * 0.62 }) { s.Box(RMat.Of(Ramp.Steel, 2), u, u + 26, d * 0.25, d * 0.45, high + 7, high + 17); s.Box(RMat.Of(Ramp.Dark, 1), u + 5, u + 21, d * 0.29, d * 0.41, high + 17, high + 18); }
                    s.Box(frame, w * 0.35, w * 0.7, d * 0.6, d * 0.82, high + 7, high + 10); s.Box(glass, w * 0.37, w * 0.68, d * 0.62, d * 0.8, high + 7, high + 11);
                }
                // windows along the front and the side
                for (double u = 10; u < w - 14; u += 24)
                {
                    if (Math.Abs(u + 7 - doorU) < 18) continue;
                    if (t.Seed == 1) { s.Sphere(frame, u + 7, d - 3.4, high * 0.5, 7); s.Sphere(glass, u + 7, d - 2.2, high * 0.5, 5.4); }
                    else { s.Box(frame, u, u + 14, d - 0.6, d + 0.4, 12, high - 14); s.Box(glass, u + 1.5, u + 12.5, d - 0.2, d + 0.8, 13.5, high - 15.5); }
                }
                for (double v = 10; v < d - 14; v += 26) { s.Box(frame, w - 0.6, w + 0.4, v, v + 14, 12, high - 14); s.Box(glass, w - 0.2, w + 0.8, v + 1.5, v + 12.5, 13.5, high - 15.5); }
                if (t.Seed == 3) { s.Box(RMat.Of(Ramp.Green, 2), w - 0.4, w + 1, d / 2 - 3, d / 2 + 3, high - 13, high - 1); s.Box(RMat.Of(Ramp.Green, 2), w - 0.4, w + 1.1, d / 2 - 9, d / 2 + 9, high - 10, high - 4); }
                if (t.Seed == 4)
                    for (int k = 0; k < (int)((w - 8) / 8); k++) s.Box(k % 2 == 0 ? RMat.Of(Ramp.Red, 2) : frame, 4 + k * 8, 12 + k * 8, d - 0.5, d + 7, 24, 26);          // an awning
            }
            s.Box(frame, doorU - 11, doorU + 11, d - 0.8, d + 0.6, 0, 23);
            s.Box(dark, doorU - 9, doorU + 9, d - 0.4, d + 1.0, 0, 21);
            s.Box(glass, doorU - 7, doorU - 1, d, d + 1.4, 3, 19); s.Box(glass, doorU + 1, doorU + 7, d, d + 1.4, 3, 19);
            double half = PixelFont.Width(name) + 4, top = t.Seed == 2 ? 36 : high - 1;
            s.Box(frame, doorU - half, doorU + half, d - 0.4, d + 1.2, top - 9, top);
            Sprite sp = s.Render(true);
            FaceText(sp, name, doorU - PixelFont.Width(name) + 1, d + 1.6, top - 1, 0x2A3A30, 2, false);
            return sp;
        }

        // what moves about the houses: the net and the birds of the aviary, the bubbles in the windows of the aquarium
        static void ZooHouseLive(Px p, Iso g, AnnexThing t, double seconds)
        {
            if (t.Seed == 2)
            {
                double high = t.Height - 14;
                int wire = Pal.Shift(0x9AA6B0);
                for (double i = t.I0; i <= t.I1 + 0.01; i += 1.0)
                {
                    Point a = g.Pt(i, t.J1, 12), b = g.Pt(i, t.J1, high - 6), c = g.Pt(i, t.CentreJ, high + 8);
                    g.Line(a.X, a.Y, b.X, b.Y, wire, 1); g.Line(b.X, b.Y, c.X, c.Y, wire, 1);
                }
                for (double j = t.J0; j <= t.J1 + 0.01; j += 1.0)
                {
                    Point a = g.Pt(t.I1, j, 12), b = g.Pt(t.I1, j, high - 6);
                    g.Line(a.X, a.Y, b.X, b.Y, wire, 1);
                }
                bool day = !Pal.Night;
                for (int k = 0; day && k < 9; k++)
                {
                    double a = seconds * (0.5 + k % 3 * 0.17) + k * 2.1;
                    double i = t.CentreI + Math.Cos(a) * (t.I1 - t.I0) * 0.36, j = t.CentreJ + Math.Sin(a * 1.31) * (t.J1 - t.J0) * 0.3;
                    int x = g.X(i, j), y = g.Y(i, j, 28 + (k % 4) * 6 + Math.Sin(a * 2.3) * 3);
                    int colour = Pal.Shift(k % 3 == 0 ? 0xE84A3A : k % 3 == 1 ? 0x3AA8E8 : 0xF2C230);
                    bool up = ((int)(seconds * 7 + k) & 1) == 0;
                    p.R(x - 1, y, 3, 2, colour);
                    p.R(x - 4, y + (up ? -2 : 1), 3, 1, colour); p.R(x + 2, y + (up ? -2 : 1), 3, 1, colour);
                }
            }
            else if (t.Seed == 1)
            {
                double d = (t.J1 - t.J0);
                for (int k = 0; k < 8; k++)
                {
                    double i = t.I0 + 0.8 + k * ((t.I1 - t.I0) - 1.6) / 7.0, up = (seconds * 4 + k * 7) % 14;
                    p.RA(g.X(i, t.J0 + d), g.Y(i, t.J0 + d, t.Height - 6 + up), 2, 2, 0xE8F8FF, 180 - (int)up * 11);
                }
            }
        }

        static Sprite MakeZooMapBoard(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, m = d / 2;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood, 0), plate = RMat.Of(Ramp.Cream, 2);
            s.Box(wood, 2, 4, m - 1, m + 1, 0, 14); s.Box(wood, w - 4, w - 2, m - 1, m + 1, 0, 14);
            s.Box(plate, 0, w, m - 1, m + 1, 10, 26);
            int[] colours = { 0xC8A85A, 0x6AAE5A, 0x5AA8D8, 0xB87A4A, 0xE8E8F0, 0x8AC878 };
            for (int k = 0; k < 6; k++) s.Box(RMat.Fix(colours[k]), 3 + (k % 3) * 6, 8 + (k % 3) * 6, m + 0.8, m + 1.4, 12 + (k / 3) * 6, 17 + (k / 3) * 6);
            s.Box(wood, -1, w + 1, m - 2, m + 2, 26, 28);
            return s.Render(true);
        }

        static Sprite MakeZooStop(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Wood, 0), roof = RMat.Of(t.Seed == 0 ? Ramp.Green : Ramp.Terra, 2), seat = RMat.Of(Ramp.Wood, 2);
            foreach (double v in new[] { 3.0, d - 3 }) s.Box(post, 3, 5, v - 1, v + 1, 0, 28);
            s.Hull(roof, -3, -2, 28, w + 3, -2, 28, -3, d + 2, 28, w + 3, d + 2, 28, w / 2, -2, 34, w / 2, d + 2, 34);
            s.Box(seat, 6, 11, 8, d - 8, 7, 9);
            s.Box(post, 7, 9, 10, 12, 0, 7); s.Box(post, 7, 9, d - 12, d - 10, 0, 7);
            return s.Render(true);
        }

        // ---------- the ground ----------

        // the habitats have plain floors (no squares of mown lawn); the tiles under a pool get the floor too, and the pool is painted over them with its own shore
        static void ZooTile(int i, int j, ref AnnexGround kind, ref Ramp ramp, ref int tone, ref int speck, ref int specks)
        {
            if (kind == AnnexGround.Water)
                foreach (Habitat h in ZooSheet.Habitats)
                    if (h.HasPool && i >= (int)Math.Floor(h.PoolI0) && i < Math.Ceiling(h.PoolI1) && j >= (int)Math.Floor(h.PoolJ0) && j < Math.Ceiling(h.PoolJ1)) { kind = h.Floor; break; }
            switch (kind)
            {
                case AnnexGround.Lawn: ramp = Ramp.Grass; tone = 2; speck = City.Hash(i, j, 33) % 2 == 0 ? 1 : 3; specks = 9; break;
                case AnnexGround.Savanna: ramp = Ramp.Sand; tone = 2; speck = City.Hash(i, j, 31) % 2 == 0 ? 3 : 1; specks = 11; break;
                case AnnexGround.Sand: ramp = Ramp.Sand; tone = 3; speck = 2; specks = 9; break;
                case AnnexGround.Ice: ramp = Ramp.White; tone = 3; speck = 1; specks = 3; break;
                case AnnexGround.Dirt: ramp = Ramp.Sand; tone = 0; speck = 1; specks = 14; break;
                case AnnexGround.Gravel: ramp = Ramp.Stone; tone = 1; speck = 2; specks = 26; break;
            }
        }

        // an uneven round patch on the ground
        static void ZooBlob(Iso g, int rgb, double i, double j, double ri, double rj, int seed)
        {
            Point[] ring = new Point[14];
            for (int n = 0; n < ring.Length; n++)
            {
                double a = n * Math.PI * 2 / ring.Length, k = 0.72 + (City.Hash(seed, n, 131) % 100) / 180.0;
                ring[n] = g.Pt(i + Math.Cos(a) * ri * k, j + Math.Sin(a) * rj * k, 0);
            }
            g.Poly(rgb, ring);
        }

        // the outline of a pool: round the rectangle with rounded corners and an uneven edge; "out" pushes it outwards
        static Point[] ZooShore(Habitat h, double outwards)
        {
            double i0 = h.PoolI0 - outwards, i1 = h.PoolI1 + outwards, j0 = h.PoolJ0 - outwards, j1 = h.PoolJ1 + outwards;
            double r = Math.Min(2.0, Math.Min(i1 - i0, j1 - j0) * 0.45);
            List<Point> ring = new List<Point>();
            double[][] corners = { new[] { i1 - r, j0 + r, -90 }, new[] { i1 - r, j1 - r, 0 }, new[] { i0 + r, j1 - r, 90 }, new[] { i0 + r, j0 + r, 180 } };
            int n = 0;
            for (int c = 0; c < 4; c++)
            {
                double[] at = corners[c], next = corners[(c + 1) % 4];
                for (int k = 0; k <= 5; k++, n++)
                {
                    double a = (at[2] + k * 18) * Math.PI / 180, wob = (City.Hash(h.Number, n, 137) % 100) / 100.0 * 0.22;
                    ring.Add(g0(at[0] + Math.Cos(a) * (r - wob), at[1] + Math.Sin(a) * (r - wob)));
                }
                // along the straight side to the next corner
                double e = (at[2] + 90) * Math.PI / 180;
                double fi = at[0] + Math.Cos(e) * r, fj = at[1] + Math.Sin(e) * r, ti = next[0] + Math.Cos(e) * r, tj = next[1] + Math.Sin(e) * r;
                double len = Math.Abs(ti - fi) + Math.Abs(tj - fj);
                for (double s = 1.2; s < len - 0.6; s += 1.2, n++)
                {
                    double wob = (City.Hash(h.Number, n, 139) % 100) / 100.0 * 0.4 - 0.08;
                    ring.Add(g0(fi + (ti - fi) * s / len - Math.Cos(e) * wob, fj + (tj - fj) * s / len - Math.Sin(e) * wob));
                }
            }
            return ring.ToArray();
        }

        // a place on the ground as a point in thousandths of a tile, to be put on the picture by ZooRing
        static Point g0(double i, double j) { return new Point((int)Math.Round(i * 1000), (int)Math.Round(j * 1000)); }

        static Point[] ZooRing(Iso g, Point[] tiles)
        {
            Point[] ring = new Point[tiles.Length];
            for (int n = 0; n < tiles.Length; n++) ring[n] = g.Pt(tiles[n].X / 1000.0, tiles[n].Y / 1000.0, 0);
            return ring;
        }

        static void ZooMarks(Iso g, Px p)
        {
            ZooSheet sheet = (ZooSheet)annexSheet;
            // patches of other earth and grass on the floors
            foreach (Habitat h in ZooSheet.Habitats)
            {
                int[] tones;
                switch (h.Floor)
                {
                    case AnnexGround.Lawn: tones = new[] { Pal.C(Ramp.Grass, 1), Pal.C(Ramp.Grass, 3), Pal.C(Ramp.Sand, 1) }; break;
                    case AnnexGround.Savanna: tones = new[] { Pal.C(Ramp.Sand, 1), Pal.C(Ramp.Sand, 3), Pal.C(Ramp.Sand, 1), Pal.C(Ramp.Sand, 3), Pal.C(Ramp.Grass, 3) }; break;
                    case AnnexGround.Dirt: tones = new[] { Pal.C(Ramp.Sand, 1), Pal.C(Ramp.Wood, 1), Pal.C(Ramp.Grass, 1) }; break;
                    case AnnexGround.Gravel: tones = new[] { Pal.C(Ramp.Stone, 2), Pal.C(Ramp.Slate, 2), Pal.C(Ramp.Stone, 2), Pal.C(Ramp.Slate, 2), Pal.C(Ramp.Grass, 1) }; break;
                    case AnnexGround.Ice: tones = new[] { Pal.C(Ramp.White, 2), Pal.C(Ramp.White, 2), Pal.C(Ramp.Glass, 3) }; break;
                    default: tones = new[] { Pal.C(Ramp.Sand, 2), Pal.C(Ramp.Sand, 2), Pal.C(Ramp.Sand, 1) }; break;
                }
                int patches = (int)((h.I1 - h.I0) * (h.J1 - h.J0) / 22);
                for (int k = 0; k < patches; k++)
                {
                    int a = City.Hash(k, h.Number, 149), b = City.Hash(h.Number, k, 151);
                    double ri = 0.5 + (a % 100) / 80.0, rj = 0.4 + (b % 100) / 90.0;
                    double i = h.I0 + ri + (a / 100 % 1000) / 1000.0 * Math.Max(0, h.I1 - h.I0 - 2 * ri), j = h.J0 + rj + (b / 100 % 1000) / 1000.0 * Math.Max(0, h.J1 - h.J0 - 2 * rj);
                    ZooBlob(g, tones[k % tones.Length], i, j, ri, rj, a);
                    ZooBlob(g, tones[k % tones.Length], i + ri * 0.6, j + rj * 0.3, ri * 0.6, rj * 0.6, b);
                }
            }
            // the water with its shore
            foreach (Habitat h in ZooSheet.Habitats)
            {
                if (!h.HasPool) continue;
                bool ice = h.Floor == AnnexGround.Ice;
                g.Poly(Pal.C(ice ? Ramp.Glass : Ramp.Sand, ice ? 3 : 1), ZooRing(g, ZooShore(h, 0.35)));
                g.Poly(Pal.C(Ramp.Sea, 3), ZooRing(g, ZooShore(h, 0.08)));
                g.Poly(Pal.C(Ramp.Sea, 2), ZooRing(g, ZooShore(h, -0.1)));
                if (!h.Shallow) g.Poly(Pal.C(Ramp.Sea, 1), ZooRing(g, ZooShore(h, -0.9)));
                Point[] rim = ZooShore(h, 0.2);
                for (int n = 0; n < rim.Length; n++)
                {
                    int k = City.Hash(h.Number, n, 157);
                    if (k % 3 == 0) continue;
                    Point at = g.Pt(rim[n].X / 1000.0, rim[n].Y / 1000.0, 0);
                    int w = 4 + k % 5;
                    p.R(at.X - w / 2, at.Y - 1, w, 3, Pal.C(ice ? Ramp.White : Ramp.Stone, 1));
                    p.R(at.X - w / 2 + 1, at.Y - 2, w - 2, 2, Pal.C(ice ? Ramp.White : Ramp.Stone, 3));
                }
                // floes on the penguins' water, reeds and lily leaves in the shallows
                for (int k = 0; k < (int)(h.PoolI1 - h.PoolI0) / 2; k++)
                {
                    int a = City.Hash(k, h.Number, 163);
                    double i = h.PoolI0 + 1 + (a % 1000) / 1000.0 * (h.PoolI1 - h.PoolI0 - 2), j = h.PoolJ0 + 0.7 + (a / 1000 % 1000) / 1000.0 * (h.PoolJ1 - h.PoolJ0 - 1.4);
                    if (ice) { if (k % 2 == 0) { ZooBlob(g, Pal.C(Ramp.Glass, 3), i, j + 0.12, 0.55, 0.45, a); ZooBlob(g, Pal.C(Ramp.White, 3), i, j, 0.55, 0.45, a); } }
                    else if (h.Shallow || k % 2 == 0)
                    {
                        Point at = g.Pt(i, j, 0);
                        p.R(at.X - 3, at.Y - 1, 7, 3, Pal.C(Ramp.Leaf, 2)); p.R(at.X - 1, at.Y - 2, 3, 1, Pal.C(Ramp.Leaf, 3)); p.R(at.X + 1, at.Y, 2, 2, Pal.C(Ramp.Sea, 2));
                    }
                }
            }
            // the moats have stone edges
            foreach (Habitat h in ZooSheet.Habitats)
            {
                if (h.Front != ZooBarrier.Moat) continue;
                int stone = Pal.C(Ramp.Stone, 3), shade = Pal.C(Ramp.Sea, 0);
                Point a = g.Pt(h.I0, h.J1 - 1, 0), b = g.Pt(h.I1 - 1, h.J1 - 1, 0), c = g.Pt(h.I1 - 1, h.J0, 0);
                g.Line(a.X, a.Y + 3, b.X, b.Y + 3, shade, 2); g.Line(c.X, c.Y + 3, b.X, b.Y + 3, shade, 2);
                g.Line(a.X, a.Y, b.X, b.Y, stone, 3); g.Line(c.X, c.Y, b.X, b.Y, stone, 3);
            }
            // tufts, pebbles, bushes, flowers, logs, and on the ice cracks
            foreach (Habitat h in ZooSheet.Habitats)
            {
                for (int k = 0; k < (int)((h.I1 - h.I0) * (h.J1 - h.J0) * 0.55); k++)
                {
                    int a = City.Hash(k, h.Number, 61), b = City.Hash(h.Number, k, 67);
                    double i = h.I0 + 0.4 + (a % 1000) / 1000.0 * (h.I1 - h.I0 - 0.8), j = h.J0 + 0.4 + (b % 1000) / 1000.0 * (h.J1 - h.J0 - 0.8);
                    if (sheet.GroundAt((int)i, (int)j) == AnnexGround.Water) continue;
                    int x = g.X(i, j), y = g.Y(i, j, 0);
                    ZooLitter(g, p, h.Floor, x, y, a / 7 % 40);
                }
            }
            // the track of the little train
            int sleeper = Pal.C(Ramp.Wood, 0), rail = Pal.C(Ramp.Steel, 3);
            for (double s = 0; s <= ZooShow.RailLength; s += 0.34)
            {
                double i, j, di, dj;
                ZooShow.Rail(s, out i, out j, out di, out dj);
                Point a = g.Pt(i - dj * 0.42, j + di * 0.42, 0), b = g.Pt(i + dj * 0.42, j - di * 0.42, 0);
                g.Line(a.X, a.Y, b.X, b.Y, sleeper, 2);
            }
            foreach (double side in new[] { -0.28, 0.28 })
            {
                double w = ZooSheet.RailWest + side, e = ZooSheet.RailEast - side, n = ZooSheet.RailNorth + side, end = ZooSheet.RailEnd + 0.5;
                Point a = g.Pt(w, end, 0), b = g.Pt(w, n, 0), c = g.Pt(e, n, 0), d = g.Pt(e, end, 0);
                g.Line(a.X, a.Y, b.X, b.Y, rail, 1); g.Line(b.X, b.Y, c.X, c.Y, rail, 1); g.Line(c.X, c.Y, d.X, d.Y, rail, 1);
            }
        }

        // one small thing lying or growing on a floor
        static void ZooLitter(Iso g, Px p, AnnexGround floor, int x, int y, int what)
        {
            if (floor == AnnexGround.Ice)
            {
                if (what < 22) g.Line(x, y, x + 6 - what % 13, y + 3, Pal.C(Ramp.Glass, 2), 1);
                else if (what < 30) { p.R(x - 3, y - 1, 8, 4, Pal.C(Ramp.White, 2)); p.R(x - 2, y - 3, 6, 3, Pal.C(Ramp.White, 3)); }
                return;
            }
            bool dry = floor == AnnexGround.Savanna || floor == AnnexGround.Sand || floor == AnnexGround.Dirt || floor == AnnexGround.Gravel;
            int blade = dry ? Pal.C(Ramp.Sand, 0) : Pal.C(Ramp.Grass, 0), tip = dry ? Pal.C(Ramp.Yellow, 1) : Pal.C(Ramp.Grass, 3);
            if (what < 20)
            {
                p.R(x, y - 3, 1, 4, blade); p.R(x + 2, y - 4, 1, 5, blade); p.R(x + 4, y - 2, 1, 3, blade);
                p.R(x, y - 4, 1, 1, tip); p.R(x + 2, y - 5, 1, 1, tip); p.R(x - 2, y - 1, 1, 2, blade);
            }
            else if (what < 26) { p.R(x, y, 4, 2, Pal.C(Ramp.Stone, 1)); p.R(x + 1, y - 1, 2, 1, Pal.C(Ramp.Stone, 3)); }
            else if (what < 31)
            {
                // a bush seen from above
                Ramp leaf = floor == AnnexGround.Savanna || floor == AnnexGround.Sand ? Ramp.Leaf : Ramp.Pine;
                p.R(x - 5, y - 1, 12, 4, Pal.C(leaf, 0)); p.R(x - 4, y - 4, 10, 5, Pal.C(leaf, 1)); p.R(x - 2, y - 6, 6, 4, Pal.C(leaf, 2)); p.R(x - 1, y - 5, 2, 2, Pal.C(leaf, 3));
            }
            else if (what < 33 && !dry) { p.R(x, y, 2, 2, Pal.Shift(0xF2E04A)); p.R(x + 5, y + 2, 2, 2, Pal.Shift(0xF8F8F8)); p.R(x - 3, y + 3, 2, 2, Pal.Shift(0xE87AA0)); }
            else if (what == 33)
            {
                // a log
                g.Line(x - 9, y - 3, x + 9, y + 5, Pal.C(Ramp.Wood, 0), 4); g.Line(x - 9, y - 4, x + 9, y + 4, Pal.C(Ramp.Wood, 2), 2); p.R(x - 11, y - 5, 3, 4, Pal.C(Ramp.Sand, 3));
            }
            else if (what == 34) { g.Line(x - 6, y + 2, x + 6, y - 3, Pal.C(Ramp.Wood, 1), 1); g.Line(x, y - 1, x + 3, y + 3, Pal.C(Ramp.Wood, 1), 1); }
        }

        // the water moves a little
        static void ZooGroundLive(Px p, Iso g, double seconds)
        {
            int light = Pal.C(Ramp.Sea, 3);
            foreach (Habitat h in ZooSheet.Habitats)
            {
                if (!h.HasPool || !ZooSees(g, (h.PoolI0 + h.PoolI1) / 2, (h.PoolJ0 + h.PoolJ1) / 2, 500)) continue;
                for (double i = h.PoolI0 + 0.4; i < h.PoolI1 - 0.4; i += 1.3)
                    for (double j = h.PoolJ0 + 0.4; j < h.PoolJ1 - 0.2; j += 1.2)
                    {
                        int k = City.Hash((int)(i * 10), (int)(j * 10), 71);
                        double wave = Math.Sin(seconds * 1.1 + k % 17);
                        if (wave > 0.3) p.RA(g.X(i, j) - 3 + (int)(wave * 2), g.Y(i, j, 0), 5 + k % 4, 1, light, 60 + (int)(wave * 110));
                    }
            }
        }
    }
}
