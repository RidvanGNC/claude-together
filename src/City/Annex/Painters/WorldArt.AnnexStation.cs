// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The shuttle station: the assembly building with its great door, the service tower with its crew arm, the lightning masts, the water tower, the fuel spheres,
    // the control building and the countdown board, and the shuttle on its crawler: waiting, lifting off in fire and smoke, and the next one rolling out.
    static partial class WorldArt
    {
        const double Deck = 18;                                  // how high the deck of the launch platform stands
        const int DoorSteps = 10;

        static void StationThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            LaunchPose pose = AnnexShow.Launch(seconds);
            if (t.Kind == AnnexKind.Assembly)
            {
                int open = (int)Math.Round(pose.Door * DoorSteps);
                items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("vab" + open, delegate { return MakeAssembly(thing, open / (double)DoorSteps); }), null));
            }
            else if (t.Kind == AnnexKind.ServiceTower)
            {
                int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("fss", MakeServiceTower), delegate(Px q) { RedLamp(q, x, y + 17 - 198, f.Ms, 0); }));
            }
            else if (t.Kind == AnnexKind.Mast)
            {
                int x = g.X(t.CentreI, t.CentreJ), y = g.Y(t.CentreI, t.CentreJ, 0);
                Sprite s = AnnexSprite("mast", MakeMast);
                items.Add(Mk(ItemKind.Building, new Box3(t.I0, t.I1, t.J0, t.J1, 0, t.Height), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q) { Stamp(q, s, x, y); RedLamp(q, x, y - 192, f.Ms, thing.Seed * 300 + 200); }));
            }
            else if (t.Kind == AnnexKind.WaterTower) Centred(items, g, ItemKind.Building, t, AnnexSprite("water", MakeWaterTower));
            else if (t.Kind == AnnexKind.FuelSphere) Centred(items, g, ItemKind.Building, t, AnnexSprite("sphere" + t.Seed, delegate { return MakeFuelSphere(thing.Seed); }));
            else if (t.Kind == AnnexKind.Pipes) items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("pipes", delegate { return MakePipes(thing); }), null));
            else if (t.Kind == AnnexKind.Control) items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("control", delegate { return MakeControl(thing); }), null));
            else if (t.Kind == AnnexKind.CountdownBoard)
            {
                int x = g.X(t.I0, t.J1), y = g.Y(t.I0, t.J1, 0);
                items.Add(Standing(g, ItemKind.Sign, t, AnnexSprite("countboard", delegate { return MakeCountBoard(thing); }), delegate(Px q) { CountdownText(new Iso(q, g.Ox, g.Oy), x, y, thing, pose, f.Ms); }));
            }
        }

        static void RedLamp(Px p, int x, int y, long ms, int offset)
        {
            bool on = (ms + offset) % 1600 < 450;
            p.R(x - 1, y - 1, 3, 3, on ? 0xFF4A38 : Pal.Shift(0x7A2018));
            if (on) p.RA(x - 3, y - 3, 7, 7, 0xFF4A38, Pal.Night ? 90 : 45);
        }

        // ---------- what stands ----------

        static Sprite MakeAssembly(AnnexThing t, double open)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, mid = (AnnexMap.PadJ - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.White, -1), seam = RMat.Of(Ramp.Stone, 1), band = RMat.Of(Ramp.Blue), dark = RMat.Of(Ramp.Dark);
            s.Shadow(w / 2 + 14, d / 2 + 14, w / 2 + 12, d / 2 + 12);
            s.Box(RMat.Of(Ramp.Stone, -1), 0, w, 0, d, 0, 5);
            s.Box(wall, 1, w - 1, 1, d - 1, 5, 130);
            s.Box(seam, 0, w, 0, d, 130, 135);
            for (int k = 0; k < 4; k++) s.Box(RMat.Of(Ramp.Stone), 14 + k * 30, 32 + k * 30, 20, 40, 135, 140);
            for (double a = 8; a < w - 8; a += 21) s.Box(seam, a, a + 2, d - 1.2, d - 0.4, 5, 130);
            for (double b = 8; b < d - 8; b += 22) { if (b > mid - 40 && b < mid + 36) continue; s.Box(seam, w - 1.2, w - 0.4, b, b + 2, 5, 130); }
            s.Box(band, 1, w - 1, d - 1.4, d - 0.2, 112, 122);
            s.Box(band, w - 1.4, w - 0.2, 1, d - 1, 112, 122);
            for (double a = 12; a < w - 20; a += 21) s.Box(Window(Pal.WarmLight), a, a + 10, d - 1.2, d - 0.1, 96, 104);
            s.Box(RMat.Of(Ramp.Steel), 16, 28, d - 1.2, d - 0.2, 5, 24);
            // the great door in the wall towards the pad
            const double half = 31, high = 104;
            s.Box(RMat.Of(Ramp.Stone, -1), w - 1.4, w + 0.4, mid - half - 3, mid + half + 3, 5, high + 4);
            s.Box(Pal.Night ? RMat.Lamp(0x7A6440) : dark, w - 1, w + 0.7, mid - half, mid + half, 5, high);
            for (int k = 0; k < 3; k++) s.Box(RMat.Of(Ramp.Dark, 2), w - 0.8, w + 0.9, mid - half, mid + half, 28 + k * 28, 30 + k * 28);
            double from = 5 + (high - 5) * open;
            if (open < 0.99)
            {
                s.Box(RMat.Of(Ramp.Steel), w - 0.6, w + 1.4, mid - half, mid + half, from, high);
                for (double z = high - 8; z > from + 2; z -= 9) s.Box(RMat.Of(Ramp.Steel, -1), w - 0.4, w + 1.7, mid - half, mid + half, z, z + 1.6);
                s.Box(RMat.Of(Ramp.Yellow), w - 0.4, w + 1.9, mid - half, mid + half, from, from + 3);
            }
            return s.Render(true);
        }

        static Sprite MakeServiceTower()
        {
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Terra), grey = RMat.Of(Ramp.Stone), dim = RMat.Of(Ramp.Terra, -1);
            s.Shadow(24, 24, 24, 22);
            s.Box(RMat.Of(Ramp.Stone, -1), 10, 22, 8, 20, 0, 176);
            for (double z = 18; z < 170; z += 26) s.Box(RMat.Of(Ramp.Dark, 1), 13, 19, 19.8, 20.6, z, z + 8);
            double[][] feet = { new[] { 1.0, 1.0 }, new[] { 30.0, 1.0 }, new[] { 1.0, 30.0 }, new[] { 30.0, 30.0 } };
            foreach (double[] c in feet) s.Box(red, c[0], c[0] + 2.6, c[1], c[1] + 2.6, 0, 176);
            for (double z = 0; z < 170; z += 24)
            {
                bool flip = ((int)(z / 24)) % 2 == 0;
                double a = flip ? 1.5 : 30.5, b = flip ? 30.5 : 1.5;
                s.Hull(dim, a, 31.4, z, a + 2.2, 31.4, z, b, 31.4, z + 23, b + 2.2, 31.4, z + 23, a, 32.6, z, a + 2.2, 32.6, z, b, 32.6, z + 23, b + 2.2, 32.6, z + 23);
                s.Hull(dim, 31.4, a, z, 31.4, a + 2.2, z, 31.4, b, z + 23, 31.4, b + 2.2, z + 23, 32.6, a, z, 32.6, a + 2.2, z, 32.6, b, z + 23, 32.6, b + 2.2, z + 23);
                s.Box(grey, 0, 33.6, 0, 2.4, z + 23, z + 25); s.Box(grey, 0, 2.4, 0, 33.6, z + 23, z + 25);
                s.Box(grey, 0, 33.6, 31.2, 33.6, z + 23, z + 25); s.Box(grey, 31.2, 33.6, 0, 33.6, z + 23, z + 25);
            }
            s.Box(grey, -2, 35.6, -2, 35.6, 175, 179);
            s.Box(RMat.Of(Ramp.Yellow), 4, 29, 33.8, 35.8, 179, 182);
            s.Box(red, 12, 22, 12, 22, 179, 184);
            s.Frustum(RMat.Of(Ramp.White), 'z', 17, 17, 184, 12, 1.6, 0.7, 6);
            s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', 17, 17, 196, 3, 0.7, 0.7, 5);
            return s.Render(true);
        }

        static Sprite MakeMast()
        {
            RayScene s = new RayScene();
            s.Shadow(3, 3, 9, 7);
            s.Box(RMat.Of(Ramp.Concrete), -5, 5, -5, 5, 0, 5);
            for (int k = 0; k < 9; k++)
            {
                double r0 = 3.2 - k * 0.26, r1 = 3.2 - (k + 1) * 0.26;
                s.Frustum(RMat.Of(k % 2 == 0 ? Ramp.Red : Ramp.White), 'z', 0, 0, 5 + k * 19.5, 19.5, r0, r1, 6);
                s.Box(RMat.Of(Ramp.Steel), -r0 - 1.4, r0 + 1.4, -0.6, 0.6, 5 + k * 19.5, 6.4 + k * 19.5);
            }
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 180, 12, 0.8, 0.5, 5);
            return s.Render(true);
        }

        static Sprite MakeWaterTower()
        {
            RayScene s = new RayScene();
            RMat leg = RMat.Of(Ramp.Steel, -1), white = RMat.Of(Ramp.White);
            s.Shadow(8, 8, 22, 20);
            Action<double, double, double, double, double, double, double, RMat> strut = delegate(double u0, double v0, double z0, double u1, double v1, double z1, double r, RMat m)
            {
                s.Hull(m, u0 - r, v0, z0, u0 + r, v0, z0, u0, v0 - r, z0, u0, v0 + r, z0, u1 - r, v1, z1, u1 + r, v1, z1, u1, v1 - r, z1, u1, v1 + r, z1);
            };
            foreach (double a in new[] { -1.0, 1.0 }) foreach (double b in new[] { -1.0, 1.0 }) strut(a * 19, b * 19, 0, a * 11, b * 11, 94, 2.0, leg);
            foreach (double z in new[] { 30.0, 62.0 })
            {
                double r = 19 - z / 94 * 8;
                s.Box(leg, -r, r, r - 0.8, r + 0.8, z, z + 1.6); s.Box(leg, r - 0.8, r + 0.8, -r, r, z, z + 1.6);
            }
            s.Frustum(RMat.Of(Ramp.Stone), 'z', 0, 0, 0, 98, 3.4, 3.4, 8);
            s.Frustum(RMat.Of(Ramp.Stone, -1), 'z', 0, 0, 92, 4, 19, 19, 12);
            s.Sphere(white, 0, 0, 110, 18);
            s.Frustum(RMat.Of(Ramp.Blue), 'z', 0, 0, 107, 6, 18.4, 18.4, 14);
            s.Frustum(RMat.Of(Ramp.Stone), 'z', 0, 0, 126, 4, 6, 2, 8);
            return s.Render(true);
        }

        static Sprite MakeFuelSphere(int seed)
        {
            RayScene s = new RayScene();
            RMat leg = RMat.Of(Ramp.Stone, -1);
            s.Shadow(10, 10, 30, 27);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 2, 30, 30, 12);
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4, c = Math.Cos(a) * 20, d = Math.Sin(a) * 20;
                s.Frustum(leg, 'z', c, d, 2, 32, 1.7, 1.7, 6);
            }
            s.Sphere(RMat.Of(Ramp.White), 0, 0, 35, 26);
            s.Frustum(RMat.Of(seed == 0 ? Ramp.Blue : Ramp.Orange), 'z', 0, 0, 32, 6, 26.2, 26.2, 18);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 59, 6, 3, 3, 8);
            s.Sphere(RMat.Of(Ramp.Red), 0, 0, 66, 2);
            // a stair to the top
            for (int k = 0; k < 9; k++) s.Box(RMat.Of(Ramp.Yellow), 18 - k * 2.2, 24 - k * 2.2, 22 - k * 0.6, 24 - k * 0.6, 4 + k * 5.4, 5.6 + k * 5.4);
            return s.Render(true);
        }

        static Sprite MakePipes(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24;
            RayScene s = new RayScene();
            for (double a = 4; a < w - 4; a += 20) s.Box(RMat.Of(Ramp.Stone, -1), a, a + 3, 0, 9.6, 0, 7);
            s.Frustum(RMat.Of(Ramp.White), 'u', 2.6, 9.0, 0, w, 2.0, 2.0, 8);
            s.Frustum(RMat.Of(Ramp.Yellow), 'u', 7.2, 8.6, 0, w, 1.6, 1.6, 8);
            for (double a = 10; a < w - 10; a += 28) s.Frustum(RMat.Of(Ramp.Red), 'u', 2.6, 9.0, a, 3, 2.7, 2.7, 8);
            return s.Render(true);
        }

        static Sprite MakeControl(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Concrete), trim = RMat.Of(Ramp.Slate);
            s.Shadow(w / 2 + 5, d / 2 + 5, w / 2 + 4, d / 2 + 4);
            s.Box(wall, 2, w - 2, 3, d - 3, 0, 24);
            s.Box(trim, 0, w, 1, d - 1, 24, 27);
            s.Box(Window(0xB8E8FF), 8, w - 34, d - 3, d - 2, 9, 20);
            for (double a = 8; a < w - 34; a += 11) s.Box(trim, a, a + 1.2, d - 3, d - 1.6, 9, 20);
            s.Box(RMat.Of(Ramp.Blue, -1), w - 24, w - 14, d - 3, d - 2, 0, 18);
            s.Box(Window(Pal.WarmLight), w - 2.6, w - 1.2, 10, d - 12, 10, 19);
            s.Box(RMat.Of(Ramp.Stone), 14, 40, 10, 32, 27, 33);
            foreach (double a in new[] { w * 0.45, w * 0.62 })
            {
                s.Frustum(RMat.Of(Ramp.Steel), 'z', a, d / 2, 27, 8, 1.4, 1.4, 6);
                s.Frustum(RMat.Of(Ramp.White), 'z', a, d / 2, 34, 4, 3, 10, 12);
                s.Frustum(RMat.Of(Ramp.Red), 'z', a, d / 2, 38, 4, 0.6, 0.6, 5);
            }
            s.Frustum(RMat.Of(Ramp.Steel), 'z', w - 14, 14, 27, 22, 0.8, 0.5, 5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', w - 24, 12, 27, 14, 0.7, 0.4, 5);
            return s.Render(true);
        }

        static Sprite MakeCountBoard(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            s.Shadow(w / 2 + 3, d, w / 2, 5);
            foreach (double a in new[] { 7.0, w - 10 }) s.Box(RMat.Of(Ramp.Steel), a, a + 3, 2, 5, 0, 16);
            s.Box(RMat.Of(Ramp.Dark), 0, w, 1, d, 15, 40);
            s.Box(RMat.Of(Ramp.Yellow), -1, w + 1, 0, d + 0.4, 40, 42);
            s.Box(RMat.Of(Ramp.Yellow, -1), -1, w + 1, 0, d + 0.4, 13, 15);
            return s.Render(true);
        }

        // the figures on the board, in the face of the board (they step down with it, as writing on such a wall does)
        static void CountdownText(Iso g, int x, int y, AnnexThing t, LaunchPose pose, long ms)
        {
            string text = AnnexShow.Countdown(pose);
            bool hot = pose.ToLaunch <= 10 || pose.Engines > 0;
            int rgb = pose.Into >= AnnexShow.LiftOff && pose.Into < AnnexShow.Gone ? Pal.NeonGreen : hot ? ((ms / 300) % 2 == 0 ? Pal.NeonRed : 0xFFB0A0) : Pal.NeonYellow;
            int w = (int)Math.Round((t.I1 - t.I0) * 24), len = PixelFont.Width(text) * 2;
            g.WallText(text, x, y - 35, Math.Max(1, (w - len) / 2), rgb, 2, false);
            string under = pose.Engines > 0 ? Loc.T("IGNITION") : pose.Moving || !pose.Standing ? Loc.T("ROLLOUT") : Loc.T("PAD A");
            if (pose.Boosters > 0) under = Loc.T("LIFTOFF");
            g.WallText(under, x, y - 25, Math.Max(1, (w - PixelFont.Width(under)) / 2), 0xE8ECF4, 1, false);
        }

        // ---------- the shuttle and its platform ----------

        static Sprite MakePlatform()
        {
            RayScene s = new RayScene();
            RMat deck = RMat.Of(Ramp.Stone), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(3, 3, 38, 29);
            foreach (double a in new[] { -1.0, 1.0 })
                foreach (double b in new[] { -1.0, 1.0 })
                {
                    double u0 = a < 0 ? -34 : 19, v0 = b < 0 ? -25 : 13;
                    s.Box(dark, u0, u0 + 15, v0, v0 + 12, 0, 7);
                    for (double k = 1.5; k < 14; k += 3.5) s.Box(RMat.Of(Ramp.Steel, -1), u0 + k, u0 + k + 1.6, v0 + 11.6, v0 + 12.4, 1.5, 5.5);
                    s.Box(RMat.Of(Ramp.Yellow, -1), u0 + 4, u0 + 11, v0 + 3, v0 + 9, 7, 10);
                }
            s.Box(deck, -31, 31, -22, 22, 8, Deck);
            s.Box(RMat.Of(Ramp.Yellow), -31.4, 31.4, 21.6, 22.6, 14.5, 16.5);
            s.Box(RMat.Of(Ramp.Yellow), 30.6, 31.6, -22.4, 22.4, 14.5, 16.5);
            for (double a = -28; a < 28; a += 8) s.Box(RMat.Of(Ramp.Dark, 2), a, a + 3.4, 21.8, 22.8, 14.5, 16.5);
            s.Box(RMat.Of(Ramp.Dark), -11, 11, -5, 19, Deck, Deck + 0.6);
            return s.Render(true);
        }

        static Sprite MakeShuttle()
        {
            RayScene s = new RayScene();
            RMat tank = RMat.Of(Ramp.Orange), ring = RMat.Of(Ramp.Orange, -1), white = RMat.Of(Ramp.White), shade = RMat.Of(Ramp.White, -1), black = RMat.Of(Ramp.Dark, 1), grey = RMat.Of(Ramp.Stone);
            // the great tank
            s.Frustum(tank, 'z', 0, 0, 5, 95, 10, 10, 16);
            s.Frustum(tank, 'z', 0, 0, 100, 12, 10, 7.2, 16);
            s.Frustum(tank, 'z', 0, 0, 112, 10, 7.2, 2.4, 16);
            s.Frustum(black, 'z', 0, 0, 122, 5, 1.6, 0.6, 8);
            foreach (double z in new[] { 38.0, 68.0, 98.0 }) s.Frustum(ring, 'z', 0, 0, z, 2, 10.35, 10.35, 16);
            // the two boosters
            foreach (double a in new[] { -14.6, 14.6 })
            {
                s.Frustum(grey, 'z', a, 0, 0, 7, 6.0, 4.8, 10);
                s.Frustum(white, 'z', a, 0, 7, 89, 4.7, 4.7, 12);
                s.Frustum(white, 'z', a, 0, 96, 11, 4.7, 1.2, 12);
                foreach (double z in new[] { 30.0, 55.0, 80.0 }) s.Frustum(grey, 'z', a, 0, z, 1.6, 5.0, 5.0, 12);
                s.Frustum(black, 'z', a, 0, 92, 3, 4.95, 4.95, 12);
            }
            // the orbiter on the side one looks at: its back, the wings, the tail
            const double v = 13.4;
            s.Frustum(white, 'z', 0, v, 8, 64, 6.4, 6.4, 14);
            s.Frustum(white, 'z', 0, v, 72, 12, 6.4, 3.4, 14);
            s.Sphere(black, 0, v, 84, 3.4);
            foreach (double a in new[] { -3.6, 1.0 }) s.Box(black, a, a + 2.6, v + 4.6, v + 6.5, 73.5, 77);
            s.Box(shade, -0.4, 0.4, v + 5.6, v + 6.8, 30, 70);
            s.Box(black, -4.8, 4.8, v + 3.4, v + 4.6, 78, 79);
            foreach (double side in new[] { -1.0, 1.0 })
            {
                s.Hull(shade, side * 5, v - 1.4, 10, side * 24, v - 1.4, 10, side * 24, v - 1.4, 18, side * 9, v - 1.4, 34, side * 5, v - 1.4, 52,
                              side * 5, v + 1.2, 10, side * 24, v + 1.2, 10, side * 24, v + 1.2, 18, side * 9, v + 1.2, 34, side * 5, v + 1.2, 52);
                s.Hull(black, side * 23, v - 1.6, 17, side * 24.6, v - 1.6, 17, side * 8.6, v - 1.6, 35, side * 9.6, v - 1.6, 35,
                              side * 23, v + 1.4, 17, side * 24.6, v + 1.4, 17, side * 8.6, v + 1.4, 35, side * 9.6, v + 1.4, 35);
                s.Box(black, side < 0 ? -24.4 : 6, side < 0 ? -6 : 24.4, v - 1.6, v + 1.4, 8.6, 10.4);
                s.Sphere(white, side * 4.2, v + 4.4, 14, 3.3);
                s.Frustum(black, 'z', side * 3.4, v + 4.4, 2, 7, 3.0, 1.6, 8);
            }
            s.Hull(white, -1.2, v + 5, 10, 1.2, v + 5, 10, -1.2, v + 17, 17, 1.2, v + 17, 17, -1.2, v + 16, 30, 1.2, v + 16, 30, -1.2, v + 5, 42, 1.2, v + 5, 42);
            s.Hull(black, -1.4, v + 15.4, 30, 1.4, v + 15.4, 30, -1.4, v + 17.6, 17, 1.4, v + 17.6, 17, -1.4, v + 14.4, 30, 1.4, v + 14.4, 30);
            s.Frustum(black, 'z', 0, v + 4.8, 1, 8, 3.2, 1.8, 8);
            return s.Render(true);
        }

        static void StampFaded(Px p, Sprite s, int x, int y, double alpha)
        {
            if (alpha >= 0.99) { Stamp(p, s, x, y); return; }
            if (alpha <= 0.02) return;
            ColorMatrix m = new ColorMatrix();
            m.Matrix00 = m.Matrix11 = m.Matrix22 = m.Matrix33 = (float)alpha;
            using (ImageAttributes ia = new ImageAttributes())
            {
                ia.SetColorMatrix(m);
                p.G.DrawImage(s.Bmp, new Rectangle(x - s.Ax, y - s.Ay, s.Bmp.Width, s.Bmp.Height), 0, 0, s.Bmp.Width, s.Bmp.Height, GraphicsUnit.Pixel, ia);
            }
        }

        // one tongue of flame hanging down from a nozzle
        static void Flame(Px p, Iso g, int x, int y, int half, int len, long ms, int seed, bool blue)
        {
            if (len < 2) return;
            int flick = City.Hash((int)(ms / 60), seed, 71) % 7 - 3;
            int[] tones = blue ? new[] { 0x6A9CFF, 0xB8D4FF, 0xFFFFFF } : new[] { 0xFF7A20, 0xFFC040, 0xFFF4C0 };
            for (int k = 0; k < 3; k++)
            {
                int h = Math.Max(1, half - k * Math.Max(1, half / 3)), l = (len + flick * 2) * (3 - k) / 3;
                g.Poly(tones[k], new Point(x - h, y), new Point(x + h, y), new Point(x + h + 1, y + l / 3), new Point(x + flick / 2, y + l), new Point(x - h - 1, y + l / 3));
            }
            p.RA(x - half * 2, y - 2, half * 4, len / 2 + 4, tones[1], 55);
        }

        static void StationLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            LaunchPose pose = AnnexShow.Launch(seconds);
            double u = pose.Into;
            Sprite platform = AnnexSprite("platform", MakePlatform), shuttle = AnnexSprite("shuttle", MakeShuttle);
            double i = pose.UnitI, j = AnnexMap.PadJ;
            // going into the building and coming out of it, it is lost in the dark of the door
            double seen = u >= AnnexShow.Gone && u < AnnexShow.RollFrom ? Math.Min(1, (AnnexShow.RollFrom - u) / 3.0) : u >= AnnexShow.RollFrom && u < AnnexShow.RollFrom + 3 ? (u - AnnexShow.RollFrom) / 3.0 : 1;
            int px = g.X(i, j), py = g.Y(i, j, 0);
            items.Add(MovingItem(g, ItemKind.Building, i - 1.4, i + 1.4, j - 1.05, j + 1.05, 0, Deck, 12, delegate(Px q) { StampFaded(q, platform, px, py, seen); }));
            if (pose.Standing)
            {
                double alt = pose.Altitude;
                int sx = g.X(i, j), sy = g.Y(i, j, Deck + alt);
                double boost = pose.Boosters, engines = pose.Engines;
                items.Add(MovingItem(g, ItemKind.Building, i - 1.0, i + 1.0, j - 0.5, j + 1.25, Deck + Math.Max(0, alt - 80), Deck + alt + 130, 60, delegate(Px q)
                {
                    Iso qg = new Iso(q, g.Ox, g.Oy);
                    int reach = (int)Math.Min(200, alt) + 7;                          // on the pad the fire has nowhere to go but into the platform
                    if (boost > 0) foreach (int side in new[] { -1, 1 }) Flame(q, qg, sx + (int)(side * 14.6), sy + (int)(side * 7.3), 5, Math.Min(reach + (int)(boost * 4), 62), f.Ms, 3 + side, false);
                    if (engines > 0) Flame(q, qg, sx - 13, sy + 7, 4, Math.Min(reach, (int)(26 * engines)), f.Ms, 9, true);
                    StampFaded(q, shuttle, sx, sy, seen);
                    if (engines > 0 && boost == 0) q.RA(sx - 24, sy - 4, 32, 14, 0xFFE0A0, (int)(engines * (80 + (f.Ms / 70) % 3 * 30)));
                }));
            }
            // the crew arm from the tower to the shuttle, and the hood over the nose of the tank
            double swing = pose.Arm * Math.PI / 2;
            double ei = 14.7 + Math.Sin(swing) * 1.35, ej = 10.2 + Math.Cos(swing) * 1.15;
            items.Add(MovingItem(g, ItemKind.BridgePiece, 14.6, Math.Max(14.85, ei), 10.2, Math.Max(10.45, ej), 110, 122, 8, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                Point a = qg.Pt(14.7, 10.2, 112), b = qg.Pt(ei, ej, 112);
                qg.Line(a.X, a.Y, b.X, b.Y, Pal.C(Ramp.Stone, 1), 4);
                qg.Line(a.X, a.Y - 6, b.X, b.Y - 6, Pal.C(Ramp.Yellow, 2), 1);
                for (int k = 0; k <= 4; k++) { int x = a.X + (b.X - a.X) * k / 4, y = a.Y + (b.Y - a.Y) * k / 4; q.R(x, y - 6, 1, 7, Pal.C(Ramp.Yellow, 1)); }
                q.R(b.X - 3, b.Y - 5, 7, 8, Pal.C(Ramp.White, 2));
            }));
            double lift = pose.Cap;
            double ci = AnnexMap.PadI + (14.9 - AnnexMap.PadI) * lift, cj = j + (10.2 - j) * lift;
            items.Add(MovingItem(g, ItemKind.BridgePiece, Math.Min(ci, 14.7) - 0.15, Math.Max(ci, 14.7) + 0.15, Math.Min(cj, 10.2), Math.Max(cj, 10.45), 144 + lift * 10, 160 + lift * 10, 10, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                Point a = qg.Pt(14.7, 10.2, 154 + lift * 10), b = qg.Pt(ci, cj, 148 + lift * 12);
                qg.Line(a.X, a.Y, b.X, b.Y - 3, Pal.C(Ramp.Stone, 2), 2);
                qg.Poly(Pal.C(Ramp.Stone, 3), new Point(b.X - 6, b.Y), new Point(b.X + 6, b.Y), new Point(b.X + 2, b.Y - 7), new Point(b.X - 2, b.Y - 7));
                q.R(b.X - 6, b.Y, 13, 2, Pal.C(Ramp.Stone, 1));
            }));
            StationSmoke(items, g, pose, seconds, f);
            if (Pal.Night)
                items.Add(Mk(ItemKind.GroundDecal, Box3.Around(AnnexMap.PadI, AnnexMap.PadJ + 1, 0.3, 0.3, 0, 0), g.X(10, 18), g.Y(10, 8, 40), g.X(19, 9), g.Y(19, 16, 0), delegate(Px q)
                {
                    DrawLightAt(q, FloodLight, g.X(AnnexMap.PadI, AnnexMap.PadJ + 1.2), g.Y(AnnexMap.PadI, AnnexMap.PadJ + 1.2, 0), ViewDir.PlusI, -1, 1);
                    if (pose.Engines > 0 && pose.Altitude < 500) DrawLightAt(q, FireLight, g.X(AnnexMap.PadI, AnnexMap.PadJ + 0.5), g.Y(AnnexMap.PadI, AnnexMap.PadJ + 0.5, 0), ViewDir.PlusI, -1, pose.Engines * (1 - pose.Altitude / 500));
                }));
        }

        static AssetLight PoolOfLight(int rgb, double core, double outer, double strength)
        {
            AssetLight l = new AssetLight();
            l.Shape = LightShape.Point; l.Color = rgb; l.CoreRadius = core; l.OuterRadius = outer; l.Strength = strength; l.Steps = 5; l.When = LightWhen.Night;
            return l;
        }

        static readonly AssetLight FloodLight = PoolOfLight(0xDCEBFF, 40, 150, 0.30), FireLight = PoolOfLight(0xFFB050, 60, 230, 0.55);

        // vapour while it waits, the cloud that rolls out of the flame trench at the lift off, and the column of smoke it leaves in the sky
        static void StationSmoke(List<Item> items, Iso g, LaunchPose pose, double seconds, AnimFrame f)
        {
            double i = AnnexMap.PadI, j = AnnexMap.PadJ;
            if (pose.Venting)
                for (int k = 0; k < 7; k++)
                {
                    double life = (seconds * 0.45 + k / 7.0) % 1.0;
                    int x = g.X(i, j) + 9 + (int)(life * 26), y = g.Y(i, j, Deck + 98) + (int)(life * 22) + (k % 3) - 1;
                    double l = life;
                    items.Add(Over(g, i, j, Deck + 98, 40, delegate(Px q) { Puff(q, x, y, 2 + (int)(l * 7), 0xF4F8FF, (int)(150 * (1 - l))); }));
                }
            if (pose.Smoke > 0)
                for (int k = 0; k < 70; k++)
                {
                    int h = City.Hash(k, 11, 733);
                    double far = 0.25 + (h % 100) / 100.0, side = (h / 100 % 100) / 100.0 - 0.5;
                    bool along = k % 3 != 0;                                           // most of it runs out along the trench
                    double away = pose.Spread * far * (along ? 6.2 : 3.4), wob = Math.Sin(seconds * 1.7 + k) * 0.18;
                    double pi = along ? i + side * (0.7 + away * 0.45) + wob : i + (k % 2 == 0 ? 1 : -1) * away;
                    double pj = along ? j + 0.6 + (k % 9 == 1 ? -0.5 : 1) * away : j + side * 2.4 + wob;
                    double z = 3 + (h / 10000 % 14) + pose.Spread * (h % 31);
                    int r = 5 + (int)(pose.Spread * (8 + h % 11)), alpha = (int)(pose.Smoke * (150 + h % 70));
                    int rgb = k % 4 == 0 ? 0xC8C4C0 : 0xEEEAE4;
                    bool fire = pose.Engines > 0 && pose.Altitude < 400 && away < (Pal.Night ? 3.2 : 1.2);
                    if (fire) rgb = away < 1.2 ? (k % 2 == 0 ? 0xFFD8A0 : 0xF4E8D8) : (k % 2 == 0 ? 0xC89870 : 0xA88C80);
                    bool lit = fire && Pal.Night;
                    items.Add(Over(g, pi, pj, z, 50, delegate(Px q) { if (lit) LitPuff(q, g.X(pi, pj), g.Y(pi, pj, z), r, rgb, Math.Min(215, alpha)); else Puff(q, g.X(pi, pj), g.Y(pi, pj, z), r, rgb, Math.Min(215, alpha)); }));
                }
            if (pose.Engines > 0 && pose.Standing && pose.Into < AnnexShow.Gone)         // the glare of the fire shines through its own smoke
            {
                int x = g.X(i, j), y = g.Y(i, j, Deck + pose.Altitude);
                double burn = pose.Engines * (0.85 + (f.Ms / 70) % 3 * 0.07);
                items.Add(Over(g, i + 6, j + 6, Deck + pose.Altitude - 144, 90, delegate(Px q)
                {
                    int strong = Pal.Night ? 2 : 1;
                    for (int k = 3; k >= 1; k--)
                        using (SolidBrush glare = new SolidBrush(Color.FromArgb((int)(burn * 16 * strong), 255, 190 + (3 - k) * 20, 110 + (3 - k) * 40)))
                            q.G.FillEllipse(glare, x - k * 20, y + 8 - k * 12, k * 40, k * 24);
                }));
            }
            if (pose.Trail > 0)
            {
                double top = pose.Into < AnnexShow.Gone ? pose.Altitude - 40 : 1400;
                for (double z = 14; z < Math.Min(1400, top); z += 11)
                {
                    int h = City.Hash((int)z, 5, 977);
                    double drift = Math.Sin(z * 0.021 + seconds * 0.6) * (z / 90.0) + (h % 9 - 4);
                    int r = 7 + (int)Math.Min(14, z / 34) + h % 4, alpha = (int)(pose.Trail * Math.Max(40, 170 - z / 8));
                    int x = g.X(i, j) + (int)drift, y = g.Y(i, j, z);
                    items.Add(Over(g, i, j, z, 40, delegate(Px q) { Puff(q, x, y, r, 0xE8E6E2, alpha); }));
                }
            }
        }
    }
}
