// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The school campus: its cafeteria, the iron fence round it, its gates and the guard house.
    static partial class WorldArt
    {
        /// <summary>The cafeteria: one tall storey with a glass front, a striped awning over it all, the name, vents and a chimney on the roof.</summary>
        static void Cafeteria(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Cream, TexFor(Ramp.Cream), 3, 2);
            int colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW), door = (int)Math.Round((b.DoorI - b.I0) * Iso.HW);
            for (int c = 6; c < colsL - 18; c += 18) if (Math.Abs(c + 7 - door) > 17) Window(g, b, true, c, 14, 3, 11, b.Seed + c, false, false);
            for (int c = 8; c < colsR - 16; c += 18) Window(g, b, false, c, 12, 4, 10, b.Seed + c + 20, false, false);
            DoorOnL(g, b, 18, 15, Ramp.Steel, true);
            Awning(g, b, 4, colsL - 8, 16, 4, Ramp.Red, Ramp.White);
            SignBoard(g, b, Loc.T("CAFETERIA"), colsL / 2 - 34, 68, (int)H - 3, 7, Ramp.Dark, Pal.NeonYellow, false);
            FlatRoof(g, b, H, Ramp.Cream, false);
            g.Box(b.I0 + 0.5, b.J0 + 0.4, H, 0.4, 0.4, 14, Ramp.Brick);                                           // the chimney of the kitchen
            g.Box(b.I0 + 0.45, b.J0 + 0.35, H + 14, 0.5, 0.5, 2, Ramp.Stone);
            g.Box(b.I0 + b.W - 1.6, b.J0 + 0.6, H, 0.9, 0.7, 5, Ramp.Steel);                                      // a vent
        }

        /// <summary>One tile of an iron fence on a low stone foot, with a post at one end; along i or along j.</summary>
        static void IronFence(RayScene s, bool alongJ)
        {
            RMat foot = RMat.Of(Ramp.Stone), cap = RMat.Of(Ramp.Concrete, 1), iron = RMat.Of(Ramp.Dark, 2);
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (alongJ) s.Box(m, d0, d1, a0, a1, z0, z1); else s.Box(m, a0, a1, d0, d1, z0, z1);
            };
            box(foot, -12, 12, -1.3, 1.3, 0, 4);
            for (double a = -8.5; a < 11; a += 3.4) box(iron, a, a + 0.9, -0.45, 0.45, 4, 15);
            box(iron, -12, 12, -0.5, 0.5, 6, 7); box(iron, -12, 12, -0.5, 0.5, 12.4, 13.4);
            box(foot, -12.2, -10.2, -1.5, 1.5, 0, 16.5); box(cap, -12.7, -9.7, -2, 2, 16.5, 18);
        }

        /// <summary>The gate for people: two stone posts with lamps, a board with the name over them, one leaf of iron standing open.</summary>
        static Sprite MakePedGate()
        {
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Brick), cap = RMat.Of(Ramp.Stone), iron = RMat.Of(Ramp.Dark, 2), board = RMat.Of(Ramp.Blue);
            RMat lamp = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Cream, 1);
            foreach (double u in new[] { -18.0, 14.0 }) { s.Box(post, u, u + 4, -2.5, 2.5, 0, 30); s.Box(cap, u - 0.6, u + 4.6, -3.1, 3.1, 30, 32); }
            s.Box(board, -18, 18, -1.2, 1.2, 32, 40); s.Box(cap, -19, 19, -1.7, 1.7, 40, 41.5);
            s.Sphere(lamp, -16, 3.4, 26, 1.6); s.Sphere(lamp, 16, 3.4, 26, 1.6);
            for (double v = -13; v < -3; v += 2.6) s.Box(iron, -13.6, -12.8, v, v + 0.8, 1, 22);                    // the leaf that stands open, inwards
            s.Box(iron, -13.7, -12.7, -13, -2.5, 4, 5); s.Box(iron, -13.7, -12.7, -13, -2.5, 19, 20);
            Sprite sp = s.Render(true);
            string name = Loc.T("SCHOOL");
            FaceText(sp, name, -PixelFont.Width(name) / 2.0, 1.2, 38.5, 0xFFF4D0, 1, false);
            return sp;
        }

        /// <summary>The gate for cars: two stout posts, the sliding iron gate standing half open and a striped barrier lowered across the rest.</summary>
        static Sprite MakeCarGate()
        {
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Brick), cap = RMat.Of(Ramp.Stone), iron = RMat.Of(Ramp.Dark, 2), steel = RMat.Of(Ramp.Steel), red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White);
            foreach (double u in new[] { -37.0, 31.0 }) { s.Box(post, u, u + 6, -3, 3, 0, 24); s.Box(cap, u - 0.7, u + 6.7, -3.7, 3.7, 24, 26); }
            for (double u = -31; u < -8; u += 3.2) s.Box(iron, u, u + 0.9, -2.4, -1.6, 1, 20);                      // the sliding gate, pushed aside
            foreach (double z in new[] { 3.0, 17.0 }) s.Box(iron, -31, -7, -2.5, -1.5, z, z + 1.2);
            s.Box(steel, 26, 30, -2, 2, 0, 12); s.Box(RMat.Of(Ramp.Yellow), 25.7, 30.3, -2.3, 2.3, 7, 9);           // the barrier on its stand
            for (int k = 0; k < 7; k++) s.Box(k % 2 == 0 ? red : white, 26 - (k + 1) * 4.7, 26 - k * 4.7, -0.9, 0.9, 10.2, 12.4);
            s.Sphere(Pal.Night ? RMat.Lamp(0xFF5A4A) : RMat.Of(Ramp.Red, 1), 28, 0, 13.6, 1.4);
            return s.Render(true);
        }

        /// <summary>The guard house with its guard standing before it.</summary>
        static Sprite MakeGuardHouse()
        {
            RayScene s = new RayScene();
            RMat white = RMat.Of(Ramp.White), blue = RMat.Of(Ramp.Blue, 1), glass = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(0, 0, 11, 10);
            s.Box(white, -8, 6, -8, 6, 0, 11); s.Box(glass, -7, 5, 5.4, 6.6, 12, 20); s.Box(glass, 5.4, 6.6, -7, 5, 12, 20);
            foreach (double u in new[] { -8.0, 4.8 }) foreach (double v in new[] { -8.0, 4.8 }) s.Box(white, u, u + 1.2, v, v + 1.2, 11, 21);
            s.Box(white, -8, -6.8, -8, 5, 11, 21);
            s.Box(blue, -10.5, 8.5, -10.5, 8.5, 21, 24);
            s.Shadow(-2, 13, 4, 3);
            Sprite sp = s.Render(true);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr)) DrawFigure(p, Casting.Of(5150, Casting.Guard), PoseKind.Stand, 0, 1, sp.Ax - 2 - 13, sp.Ay + (-2 + 13) / 2, true);
            return sp;
        }
    }
}
