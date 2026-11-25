// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    /// <summary>
    /// The isometric drawing kit: tiles are 48 x 24 pixels, i grows to the lower right and j to the lower left, z is up in pixels. Walls are drawn
    /// column by column (so that every edge is a clean two-to-one pixel line), roofs and other slanted things as polygons.
    /// </summary>
    sealed class Iso
    {
        public const int HW = 24, HH = 12;
        public int Ox, Oy;                 // where i = 0, j = 0, z = 0 lands
        public readonly Px P;

        public Iso(Px p, int ox, int oy) { P = p; Ox = ox; Oy = oy; }

        public int X(double i, double j) { return Ox + (int)Math.Round((i - j) * HW); }
        public int Y(double i, double j, double z) { return Oy + (int)Math.Round((i + j) * HH - z); }
        public Point Pt(double i, double j, double z) { return new Point(X(i, j), Y(i, j, z)); }

        /// <summary>The wall that faces +j (the lower left in the picture): i from i0 to i0 + w, standing at j. The texture, when given, says the colour of the pixel at (column, row from the top), or -1 for the base colour.</summary>
        public void FaceL(double i0, double j, double z0, double w, int h, int rgb, Func<int, int, int> tex)
        {
            int xW = X(i0, j), yW = Y(i0, j, z0), cols = (int)Math.Round(w * HW);
            int hi = Pal.Light(rgb, 0.2);
            for (int c = 0; c < cols; c++) Column(xW + c, yW + c / 2 - h, h, rgb, tex, c, hi);
        }

        public void FaceL(double i0, double j, double z0, double w, int h, int rgb) { FaceL(i0, j, z0, w, h, rgb, null); }

        /// <summary>The wall that faces +i (the lower right): j from jFar (the near end) back to jFar - d, standing at i.</summary>
        public void FaceR(double i, double jFar, double z0, double d, int h, int rgb, Func<int, int, int> tex)
        {
            int xS = X(i, jFar), yS = Y(i, jFar, z0), cols = (int)Math.Round(d * HW);
            int hi = Pal.Light(rgb, 0.1);
            for (int c = 0; c < cols; c++) Column(xS + c, yS - c / 2 - h, h, rgb, tex, c, hi);
        }

        public void FaceR(double i, double jFar, double z0, double d, int h, int rgb) { FaceR(i, jFar, z0, d, h, rgb, null); }

        void Column(int x, int top, int h, int rgb, Func<int, int, int> tex, int c, int hi)
        {
            if (tex == null) { P.R(x, top, 1, h, rgb); P.P(x, top, hi); return; }
            int run = 0, runColor = rgb;                       // texture colours: -1 the base colour, -2 nothing (see through)
            for (int r = 0; r < h; r++)
            {
                int t = tex(c, r);
                int col = t == -1 ? rgb : t;
                if (r > 0 && col != runColor) { if (runColor != -2) P.R(x, top + r - run, 1, run, runColor); run = 0; }
                runColor = col; run++;
            }
            if (run > 0 && runColor != -2) P.R(x, top + h - run, 1, run, runColor);
        }

        /// <summary>The flat top of a box at height z.</summary>
        public void Top(double i0, double j0, double z, double w, double d, int rgb)
        {
            int xn = X(i0, j0), yn = Y(i0, j0, z);
            int rows = (int)Math.Round(HH * (w + d)), wl = (int)Math.Round(HH * d), wr = (int)Math.Round(HH * w);
            int cw = (int)Math.Round(HW * w), cd = (int)Math.Round(HW * d);
            for (int t = 0; t < rows; t++)
            {
                int xl = t < wl ? xn - 2 * t : xn - cd + 2 * (t - wl);
                int xr = t < wr ? xn + 2 * t : xn + cw - 2 * (t - wr);
                if (xr > xl) P.R(xl, yn + t, xr - xl, 1, rgb);
            }
        }

        public void Box(double i0, double j0, double z0, double w, double d, int h, int left, int right, int top)
        {
            FaceL(i0, j0 + d, z0, w, h, left);
            FaceR(i0 + w, j0 + d, z0, d, h, right);
            Top(i0, j0, z0 + h, w, d, top);
        }

        /// <summary>A box in the colours of one ramp: the wall in the light, the wall in the shade, the top.</summary>
        public void Box(double i0, double j0, double z0, double w, double d, int h, Ramp r)
        {
            Box(i0, j0, z0, w, d, h, Pal.C(r, 2), Pal.C(r, 1), Pal.C(r, 3));
        }

        public void Poly(int rgb, params Point[] pts)
        {
            Graphics g = P.G;
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            using (SolidBrush b = new SolidBrush(Px.Rgb(rgb))) g.FillPolygon(b, pts);
            using (Pen pen = new Pen(Px.Rgb(rgb), 1f)) g.DrawPolygon(pen, pts);
            g.SmoothingMode = old;
        }

        public void Line(int x0, int y0, int x1, int y1, int rgb, int thick)
        {
            int dx = Math.Abs(x1 - x0), dy = Math.Abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx - dy;
            for (int guard = 0; guard < 4000; guard++)
            {
                P.R(x0, y0, thick, thick, rgb);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        /// <summary>One line of small text on a wall that faces +j: the letters slant down to the right like the wall.</summary>
        public void ShearText(string text, int x, int y, int rgb)
        {
            int tw = PixelFont.Width(text);
            if (tw <= 0) return;
            using (Bitmap bmp = new Bitmap(tw + 1, 7, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Px q = new Px(g)) PixelUi.Text(q, text, 0, 0, rgb);
                for (int c = 0; c < tw; c++)
                    P.G.DrawImage(bmp, new Rectangle(x + c, y + c / 2, 1, 7), c, 0, 1, 7, GraphicsUnit.Pixel);
            }
        }

        /// <summary>The same for a wall that faces +i: the letters slant up to the right.</summary>
        public void ShearTextR(string text, int x, int y, int rgb)
        {
            int tw = PixelFont.Width(text);
            if (tw <= 0) return;
            using (Bitmap bmp = new Bitmap(tw + 1, 7, PixelFormat.Format32bppPArgb))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Px q = new Px(g)) PixelUi.Text(q, text, 0, 0, rgb);
                for (int c = 0; c < tw; c++)
                    P.G.DrawImage(bmp, new Rectangle(x + c, y - c / 2, 1, 7), c, 0, 1, 7, GraphicsUnit.Pixel);
            }
        }

        // ---------- a box that can be turned: the dumpster being tipped ----------

        /// <summary>A point in the world with the three numbers in pixels (i, j and height); one tile is 24 pixels.</summary>
        public Point Pt3(double ip, double jp, double z) { return new Point(Ox + (int)Math.Round(ip - jp), Oy + (int)Math.Round((ip + jp) * 0.5 - z)); }

        /// <summary>
        /// A box turned about the horizontal edge at its front top (the edge nearest the truck). Pieces are given in the box's own frame (u along i from
        /// the front, v along j, w up, all in pixels); each is turned and drawn in a colour chosen from the way it faces.
        /// </summary>
        public sealed class Turned
        {
            public double Ci, Cj, ZBase, Tilt, Dep, Len, Height;     // the middle of the box on the ground (tiles), its height above the ground, the turn, and its size in pixels
            public Iso G;

            public double[] World(double u, double v, double w)
            {
                double dw = w - Height;
                double ru = u * Math.Cos(Tilt) - dw * Math.Sin(Tilt), rw = u * Math.Sin(Tilt) + dw * Math.Cos(Tilt);
                return new[] { Ci * Iso.HW - Dep / 2 + ru, Cj * Iso.HW + v, ZBase + Height + rw };
            }

            /// <summary>The turned point of the box frame, as a pixel.</summary>
            public Point At(double u, double v, double w) { double[] c = World(u, v, w); return G.Pt3(c[0], c[1], c[2]); }

            static double[] Cross(double[] a, double[] b) { return new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] }; }

            /// <summary>One flat piece (four corners in the box frame): drawn in a colour chosen from its normal; two-sided when asked.</summary>
            public void Quad(double[][] local, Ramp ramp, bool twoSided, bool inside)
            {
                double[][] w = new double[4][];
                Point[] pts = new Point[4];
                for (int k = 0; k < 4; k++) { w[k] = World(local[k][0], local[k][1], local[k][2]); pts[k] = G.Pt3(w[k][0], w[k][1], w[k][2]); }
                double[] n = Cross(new[] { w[1][0] - w[0][0], w[1][1] - w[0][1], w[1][2] - w[0][2] }, new[] { w[3][0] - w[0][0], w[3][1] - w[0][1], w[3][2] - w[0][2] });
                double len = Math.Sqrt(n[0] * n[0] + n[1] * n[1] + n[2] * n[2]);
                if (len < 1e-6) return;
                for (int k = 0; k < 3; k++) n[k] /= len;
                double facing = n[0] + n[1] + n[2];                     // towards the eye when positive
                if (facing < 0 && !twoSided) return;
                bool back = facing < 0;
                if (back) for (int k = 0; k < 3; k++) n[k] = -n[k];
                double light = n[0] * 0.15 + n[1] * 0.65 + n[2] * 0.75;  // the light comes from the south-west, high up
                int tone = light > 0.62 ? 3 : (light > 0.25 ? 2 : (light > -0.1 ? 1 : 0));
                if (back) tone = Math.Max(0, tone - 1);
                G.Poly(Pal.C(ramp, inside ? 0 : tone), pts);
            }
        }
    }
}
