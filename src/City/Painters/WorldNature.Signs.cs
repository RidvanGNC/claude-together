// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Traffic signs.
    static partial class WorldArt
    {
        // ---------- traffic signs ----------

        /// <summary>
        /// A traffic sign on a pole. It faces the cars it is for: the seed says which way (0 towards +j, 1 towards -j, 2 towards +i, 3 towards -i); from the
        /// other side one sees the plain grey back of it. kind: 0 a stop sign, 1 a speed limit, 2 a crossing.
        /// </summary>
        static Sprite SignSprite(int kind, int o)
        {
            RayScene s = new RayScene();
            if (o == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (o == 1) s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };
            else if (o == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -v, u, z }; };
            RMat pole = RMat.Of(Ramp.Steel), back = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 3, 2.5);
            s.Frustum(pole, 'z', 0, 0, 0, 33, 0.8, 0.7, 5);
            double zc = 32;
            if (kind == 0)
            {
                s.Frustum(back, 'v', 0, zc, 0.2, 0.4, 6.6, 6.6, 8);
                s.Frustum(RMat.Of(Ramp.White), 'v', 0, zc, 0.5, 0.8, 6.8, 6.8, 8);
                s.Frustum(RMat.Of(Ramp.Red, 1), 'v', 0, zc, 0.5, 1.2, 5.8, 5.8, 8);
                s.Box(RMat.Of(Ramp.White, 1), -3.6, 3.6, 1.5, 1.9, zc - 0.8, zc + 0.9);
            }
            else if (kind == 1)
            {
                s.Frustum(back, 'v', 0, zc, 0.2, 0.4, 6.6, 6.6, 12);
                s.Frustum(RMat.Of(Ramp.Red), 'v', 0, zc, 0.5, 0.8, 6.8, 6.8, 12);
                s.Frustum(RMat.Of(Ramp.White), 'v', 0, zc, 0.5, 1.2, 5.0, 5.0, 12);
            }
            else
            {
                s.Box(back, -5.8, 5.8, 0.2, 0.6, zc - 5.8, zc + 5.8);
                s.Box(RMat.Of(Ramp.Blue, 1), -6, 6, 0.5, 1.3, zc - 6, zc + 6);
                s.Hull(RMat.Of(Ramp.White), -4.6, 1.3, zc - 4.6, 4.6, 1.3, zc - 4.6, 0, 1.3, zc + 4.6, -4.6, 1.8, zc - 4.6, 4.6, 1.8, zc - 4.6, 0, 1.8, zc + 4.6);
                s.Hull(RMat.Fix(0x1B1B22), -3.3, 1.8, zc - 3.6, 3.3, 1.8, zc - 3.6, 0, 1.8, zc + 3.2, -3.3, 2.2, zc - 3.6, 3.3, 2.2, zc - 3.6, 0, 2.2, zc + 3.2);
                s.Box(RMat.Of(Ramp.White), -0.7, 0.7, 2.2, 2.6, zc - 2.6, zc + 1.4);
            }
            Sprite sp = s.Render(true);
            if (kind == 1 && o == 0) FaceText(sp, "30", -3.5, 1.9, zc + 2.5, Pal.Shift(0x1B1B22), 1, false);
            if (kind == 1 && o == 2) FaceText(sp, "30", 1.9, 3.5, zc + 2.5, Pal.Shift(0x1B1B22), 1, true);
            return sp;
        }

        /// <summary>
        /// Writes text on a sprite, lying on a face: faceRight false for a face towards +j (the text reads along +i), true for a face towards +i
        /// (it reads along -j). (i, j) is where the text starts, z the height of its top; one text pixel is xs pixels wide.
        /// </summary>
        static void FaceText(Sprite sp, string text, double i, double j, double z, int rgb, int xs, bool faceRight)
        {
            int x0 = sp.Ax + (int)Math.Round(i - j), y0 = sp.Ay + (int)Math.Round((i + j) * 0.5 - z);
            using (Graphics g = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(g))
                PixelFont.Each(text, delegate(int tx, int ty)
                {
                    for (int k = 0; k < xs; k++)
                    {
                        int c = tx * xs + k;
                        p.P(x0 + c, y0 + ty + (faceRight ? -(c / 2) : c / 2), rgb);
                    }
                });
        }

        static void TableUmbrella(RayScene s, int seed)
        {
            Ramp[] cols = { Ramp.Red, Ramp.Green, Ramp.Blue, Ramp.Orange };
            Ramp cr = cols[seed % 4];
            s.Shadow(2, 1, 18, 12);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 35, 0.7, 0.6, 6);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 11, 1.4, 6.6, 6.6, 10);
            foreach (double[] st in new[] { new[] { -11.0, 5.0 }, new[] { 10.0, -7.0 } })
            {
                s.Frustum(RMat.Of(Ramp.Wood), 'z', st[0], st[1], 0, 6.5, 2.6, 2.8, 8);
                s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', st[0], st[1], 6.5, 1.4, 3.6, 3.6, 8);
            }
            for (int k = 0; k < 8; k++)
            {
                double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4, r = 17.0;
                s.Hull(k % 2 == 0 ? RMat.Of(cr, 0) : RMat.Of(Ramp.White), 0, 0, 37.5, Math.Cos(a0) * r, Math.Sin(a0) * r, 29.5, Math.Cos(a1) * r, Math.Sin(a1) * r, 29.5,
                       0, 0, 36.2, Math.Cos(a0) * (r - 0.5), Math.Sin(a0) * (r - 0.5), 28.6, Math.Cos(a1) * (r - 0.5), Math.Sin(a1) * (r - 0.5), 28.6);
            }
        }

        static void Flag(RayScene s, int seed)
        {
            s.Shadow(0, 0, 3, 2.5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 82, 0.9, 0.6, 6);
            s.Sphere(RMat.Of(Ramp.Yellow, 1), 0, 0, 83.5, 1.4);
            Ramp a = seed % 2 == 0 ? Ramp.Red : Ramp.Blue;
            for (int k = 0; k < 9; k++)
            {
                double u0 = 1.0 + k * 3.0, wave = Math.Sin(k * 0.6) * 1.5, zt = 78 + wave;
                s.Box(RMat.Of(a), u0, u0 + 3.0, -0.3, 0.3, zt, zt + 2.8);
                s.Box(RMat.Of(Ramp.White, 1), u0, u0 + 3.0, -0.3, 0.3, zt - 2.7, zt);
                s.Box(RMat.Of(a), u0, u0 + 3.0, -0.3, 0.3, zt - 5.4, zt - 2.7);
            }
        }
    }
}
