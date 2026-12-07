// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    /// <summary>What a shape is made of: a ramp of the palette (the tone comes from the way the surface faces the light), a fixed colour, a lamp, glass, or a shadow on the ground.</summary>
    sealed class RMat
    {
        public Ramp Ramp;
        public bool UseRamp, Emit, Glass, Shadow, Rough, Dither, NoOutline, Soft;      // soft: a fixed colour whose tones lie close together (people)
        public int Rgb, Bias, Edge = -1;
        public bool Hole;                       // nothing is painted where this is the nearest thing: room for something drawn before the picture (the head of a sleeper under a blanket)
        public int Alpha;                       // 1 to 254: the surface is see-through (glass); 0: solid
        public bool Ghost;                      // hides and bounds like a solid but is not painted: for a thing cut into parts that are drawn one by one

        public static RMat Of(Ramp r) { RMat m = new RMat(); m.Ramp = r; m.UseRamp = true; return m; }
        public static RMat Of(Ramp r, int bias) { RMat m = Of(r); m.Bias = bias; return m; }
        public static RMat Fix(int rgb) { RMat m = new RMat(); m.Rgb = rgb; return m; }
        public static RMat Lamp(int rgb) { RMat m = new RMat(); m.Rgb = rgb; m.Emit = true; return m; }
        public static RMat Glassy(int bias) { RMat m = Of(Ramp.Glass); m.Glass = true; m.Bias = bias; return m; }
        public static RMat Shade() { RMat m = new RMat(); m.Shadow = true; return m; }
        public static RMat Cut() { RMat m = new RMat(); m.Hole = true; m.NoOutline = true; return m; }
        public static RMat Leaf(Ramp r) { RMat m = Of(r); m.Rough = true; m.Dither = true; return m; }
    }

    /// <summary>A drawn thing of the city, kept as a bitmap: where its reference point lies, the light it was drawn for, and the lit parts that glow at night.</summary>
    sealed class Sprite
    {
        public Bitmap Bmp;
        public int Ax, Ay;                 // where the reference point lies in the bitmap
        public int Step;                   // the light it was drawn for
        public List<int[]> Glows = new List<int[]>();     // lit signs and windows: x, y, width, height, colour (relative to the bitmap)

        /// <summary>Gives back the picture.</summary>
        public void Free() { if (Bmp != null) Bmp.Dispose(); }
    }

    sealed class RShape
    {
        public double[] N;                       // plane normals (x, y, z), three numbers each
        public double[] D;                       // and the offsets: a point is inside when n . p <= d for every plane
        public int Count;
        public bool Sphere;
        public double Cx, Cy, Cz, R, ClipZ = -1e9;
        public RMat M;
        public int X0, Y0, X1, Y1;               // where it can be seen on the picture (relative to the origin of the scene)
    }

    /// <summary>
    /// A tiny renderer for the sprites of the city: a scene of convex solids and spheres, seen from the isometric camera, one ray per pixel. Pixel art
    /// does not come out of a 3D program by itself, so the tone of every pixel is one of the four of its palette ramp (chosen from the way the surface
    /// faces the light, like the walls of the buildings), the silhouette gets a dark edge, and a rough surface (leaves) gets a clustered texture.
    /// World numbers are pixels: i and j along the two ground axes (a tile is 24), z up; the picture is x = i - j, y = (i + j) / 2 - z.
    /// </summary>
    sealed class RayScene
    {
        readonly List<RShape> shapes = new List<RShape>();
        public Func<double, double, double, double[]> Xf;       // the model's own numbers (u, v, z) to the world (i, j, z)
        public int Ring;                                        // a soft line round the outside of the picture (ARGB, premultiplied); 0 for none
        public bool Creases;                                    // a darker line inside the picture where something stands clearly in front of what is behind it
        public bool LaterWins;                                  // where two solids show the same surface the one added later is seen (a panel flush with a face)
        readonly List<double[]> dots = new List<double[]>();    // single pixels of detail: i, j, z, colour

        /// <summary>One pixel of detail at a place (an eye): painted where nothing stands clearly in front of it.</summary>
        public void Dot(int rgb, double u, double v, double z)
        {
            double[] c = W(u, v, z);
            dots.Add(new[] { c[0], c[1], c[2], (double)rgb });
        }

        static double[] Same(double u, double v, double z) { return new[] { u, v, z }; }

        public RayScene() { Xf = Same; }

        double[] W(double u, double v, double z) { return Xf(u, v, z); }

        // ---------- building a scene ----------

        /// <summary>The convex solid that holds all the points (u, v, z, u, v, z, ...).</summary>
        public void Hull(RMat m, params double[] flat)
        {
            int n = flat.Length / 3;
            List<double[]> pts = new List<double[]>();
            for (int k = 0; k < n; k++) pts.Add(W(flat[k * 3], flat[k * 3 + 1], flat[k * 3 + 2]));
            RShape s = new RShape(); s.M = m;
            List<double[]> planes = new List<double[]>();
            for (int a = 0; a < n; a++)
                for (int b = a + 1; b < n; b++)
                    for (int c = b + 1; c < n; c++)
                    {
                        double[] pa = pts[a], pb = pts[b], pc = pts[c];
                        double ux = pb[0] - pa[0], uy = pb[1] - pa[1], uz = pb[2] - pa[2], vx = pc[0] - pa[0], vy = pc[1] - pa[1], vz = pc[2] - pa[2];
                        double nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx;
                        double len = Math.Sqrt(nx * nx + ny * ny + nz * nz);
                        if (len < 1e-6) continue;
                        nx /= len; ny /= len; nz /= len;
                        double d = nx * pa[0] + ny * pa[1] + nz * pa[2];
                        int pos = 0, neg = 0;
                        for (int k = 0; k < n; k++)
                        {
                            double t = nx * pts[k][0] + ny * pts[k][1] + nz * pts[k][2] - d;
                            if (t > 1e-4) pos++; else if (t < -1e-4) neg++;
                            if (pos > 0 && neg > 0) break;
                        }
                        if (pos > 0 && neg > 0) continue;
                        if (pos > 0) { nx = -nx; ny = -ny; nz = -nz; d = -d; }
                        bool dup = false;
                        foreach (double[] q in planes) if (Math.Abs(q[0] - nx) < 1e-3 && Math.Abs(q[1] - ny) < 1e-3 && Math.Abs(q[2] - nz) < 1e-3 && Math.Abs(q[3] - d) < 1e-2) { dup = true; break; }
                        if (!dup) planes.Add(new[] { nx, ny, nz, d });
                    }
            if (planes.Count < 4) return;
            s.Count = planes.Count; s.N = new double[planes.Count * 3]; s.D = new double[planes.Count];
            for (int k = 0; k < planes.Count; k++) { s.N[k * 3] = planes[k][0]; s.N[k * 3 + 1] = planes[k][1]; s.N[k * 3 + 2] = planes[k][2]; s.D[k] = planes[k][3]; }
            Bound(s, pts);
            shapes.Add(s);
        }

        public void Box(RMat m, double u0, double u1, double v0, double v1, double z0, double z1)
        {
            Hull(m, u0, v0, z0, u1, v0, z0, u0, v1, z0, u1, v1, z0, u0, v0, z1, u1, v0, z1, u0, v1, z1, u1, v1, z1);
        }

        /// <summary>A sphere; everything of it below clipZ is cut away (a dome).</summary>
        public void Sphere(RMat m, double u, double v, double z, double r, double clipZ)
        {
            double[] c = W(u, v, z);
            RShape s = new RShape(); s.M = m; s.Sphere = true; s.Cx = c[0]; s.Cy = c[1]; s.Cz = c[2]; s.R = r; s.ClipZ = clipZ;
            List<double[]> pts = new List<double[]>();
            for (int a = -1; a <= 1; a += 2) { pts.Add(new[] { c[0] + a * r, c[1] + a * r, c[2] + a * r }); pts.Add(new[] { c[0] + a * r, c[1] - a * r, c[2] + a * r }); pts.Add(new[] { c[0] - a * r, c[1] + a * r, c[2] + a * r }); }
            pts.Add(new[] { c[0] - r, c[1] - r, c[2] - r }); pts.Add(new[] { c[0] + r, c[1] + r, c[2] - r }); pts.Add(new[] { c[0] - r, c[1] + r, c[2] - r }); pts.Add(new[] { c[0] + r, c[1] - r, c[2] - r });
            Bound(s, pts);
            shapes.Add(s);
        }

        public void Sphere(RMat m, double u, double v, double z, double r) { Sphere(m, u, v, z, r, -1e9); }

        /// <summary>
        /// A round bar or cone (a frustum) along an axis ('u', 'v' or 'z') starting at s and ending at s + len; the ring is in the other two axes
        /// around (a, b), with the radius r0 at the start and r1 at the end.
        /// </summary>
        public void Frustum(RMat m, char axis, double a, double b, double s, double len, double r0, double r1, int sides)
        {
            double[] f = new double[sides * 2 * 3];
            for (int k = 0; k < sides; k++)
            {
                double an = k * 2 * Math.PI / sides + Math.PI / sides, ca = Math.Cos(an), sa = Math.Sin(an);
                for (int e = 0; e < 2; e++)
                {
                    double r = e == 0 ? r0 : r1, t = s + e * len;
                    int at = (k * 2 + e) * 3;
                    if (axis == 'z') { f[at] = a + r * ca; f[at + 1] = b + r * sa; f[at + 2] = t; }
                    else if (axis == 'u') { f[at] = t; f[at + 1] = a + r * ca; f[at + 2] = b + r * sa; }
                    else { f[at] = a + r * ca; f[at + 1] = t; f[at + 2] = b + r * sa; }
                }
            }
            Hull(m, f);
        }

        /// <summary>A soft shadow on the ground: a flat rounded shape.</summary>
        public void Shadow(double u, double v, double hu, double hv)
        {
            const int n = 14;
            double[] f = new double[n * 2 * 3];
            for (int k = 0; k < n; k++)
            {
                double an = k * 2 * Math.PI / n;
                for (int e = 0; e < 2; e++) { int at = (k * 2 + e) * 3; f[at] = u + hu * Math.Cos(an); f[at + 1] = v + hv * Math.Sin(an); f[at + 2] = e * 0.2; }
            }
            Hull(RMat.Shade(), f);
        }

        static void Bound(RShape s, List<double[]> pts)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (double[] p in pts)
            {
                int x = (int)Math.Floor(p[0] - p[1]), y = (int)Math.Floor((p[0] + p[1]) * 0.5 - p[2]);
                x0 = Math.Min(x0, x - 1); x1 = Math.Max(x1, x + 2); y0 = Math.Min(y0, y - 1); y1 = Math.Max(y1, y + 2);
            }
            s.X0 = x0; s.Y0 = y0; s.X1 = x1; s.Y1 = y1;
        }

        // ---------- the picture ----------

        const double LightI = 0.15, LightJ = 0.65, LightZ = 0.75;
        const double Z0 = 700;

        static int Scale(int rgb, double f)
        {
            int r = (int)Math.Min(255, ((rgb >> 16) & 255) * f), g = (int)Math.Min(255, ((rgb >> 8) & 255) * f), b = (int)Math.Min(255, (rgb & 255) * f);
            return (r << 16) | (g << 8) | b;
        }

        static readonly double[] Fac = { 0.55, 0.78, 1.0, 1.2 }, SoftFac = { 0.68, 0.84, 1.0, 1.09 };

        static int ToneOf(double light, RMat m, int x, int y)
        {
            if (m.Dither) light += (((x + y) & 1) == 0) ? 0.055 : -0.055;
            int t = light >= 0.70 ? 3 : (light >= 0.40 ? 2 : (light >= -0.05 ? 1 : 0));
            return Math.Max(0, Math.Min(3, t + m.Bias));
        }

        static int Paint(RMat m, int tone, int x, int y, RShape sh)
        {
            if (m.Emit) return m.Rgb;
            if (m.Glass)
            {
                // sky in the upper part of a pane, the dark inside of the car below it, and one slanting glint across it
                double f = (y - sh.Y0) / (double)Math.Max(1, sh.Y1 - sh.Y0);
                int t = f < 0.42 ? 3 : (f < 0.8 ? 2 : 1);
                t = Math.Max(0, Math.Min(3, t + m.Bias - (tone >= 2 ? 0 : 1)));
                if (sh.X1 - sh.X0 >= 12 && (((x - sh.X0) + 2 * (y - sh.Y0)) % 11 + 11) % 11 == 4 && t >= 1) t = Math.Min(3, t + 1);
                return Pal.C(Ramp.Glass, t);
            }
            if (m.UseRamp) return Pal.C(m.Ramp, tone);
            return Pal.Shift(Scale(m.Rgb, (m.Soft ? SoftFac : Fac)[tone]));
        }

        static int EdgeOf(RMat m)
        {
            if (m.Edge >= 0) return Pal.Shift(m.Edge);
            if (m.Emit) return Scale(m.Rgb, 0.6);
            if (m.Glass) return Pal.C(Ramp.Glass, 0);
            if (m.UseRamp) return Pal.C(m.Ramp, 0);
            return Pal.Shift(Scale(m.Rgb, 0.45));
        }

        static int Cell(int x, int y, int salt)
        {
            unchecked { int h = x * 73856093 ^ y * 19349663 ^ salt * 83492791; h ^= h >> 13; h *= 1274126177; return (h ^ (h >> 15)) & 0x7fffffff; }
        }

        /// <summary>Renders the scene to a sprite. The anchor of the sprite is the point (0, 0, 0) of the world.</summary>
        /// <summary>The solids added from now on belong to a group (see <see cref="RenderGroups"/>).</summary>
        public void BeginGroup(int group) { groupStarts.Add(shapes.Count); groupIds.Add(group); }
        readonly List<int> groupStarts = new List<int>(), groupIds = new List<int>();

        int GroupOf(int shape)
        {
            int g = 0;
            for (int k = 0; k < groupStarts.Count; k++) if (groupStarts[k] <= shape) g = groupIds[k];
            return g;
        }

        public Sprite Render(bool outline)
        {
            int[] pix, own; int w, h, x0, y0;
            Raster(outline, out pix, out own, out w, out h, out x0, out y0);
            return Make(pix, null, 0, w, h, x0, y0, 0, 0, w, h);
        }

        /// <summary>
        /// Renders the whole scene once (with one outline round it) and cuts the picture into <paramref name="count"/> sprites by group: a pixel goes to the sprite of the
        /// group of the solid that shows there. All sprites have the origin of the scene; seen together they are the picture of the whole, without seams.
        /// </summary>
        public Sprite[] RenderGroups(bool outline, int count)
        {
            int[] pix, own; int w, h, x0, y0;
            Raster(outline, out pix, out own, out w, out h, out x0, out y0);
            int[] grp = new int[own.Length];
            for (int k = 0; k < own.Length; k++) grp[k] = own[k] < 0 ? -1 : GroupOf(own[k]);
            Sprite[] list = new Sprite[count];
            for (int g = 0; g < count; g++)
            {
                int bx0 = w, by0 = h, bx1 = -1, by1 = -1;
                for (int py = 0; py < h; py++)
                    for (int px = 0; px < w; px++)
                        if (grp[py * w + px] == g && (pix[py * w + px] >> 24) != 0) { if (px < bx0) bx0 = px; if (px > bx1) bx1 = px; if (py < by0) by0 = py; if (py > by1) by1 = py; }
                if (bx1 < 0) { bx0 = by0 = 0; bx1 = by1 = 0; }
                list[g] = Make(pix, grp, g, w, h, x0, y0, bx0, by0, bx1 - bx0 + 1, by1 - by0 + 1);
            }
            return list;
        }

        static Sprite Make(int[] pix, int[] grp, int g, int w, int h, int x0, int y0, int bx, int by, int bw, int bh)
        {
            int[] part = new int[bw * bh];
            for (int py = 0; py < bh; py++)
                for (int px = 0; px < bw; px++)
                {
                    int at = (py + by) * w + px + bx;
                    if (grp == null || grp[at] == g) part[py * bw + px] = pix[at];
                }
            Sprite sp = new Sprite();
            sp.Bmp = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb);
            BitmapData bd = sp.Bmp.LockBits(new Rectangle(0, 0, bw, bh), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            Marshal.Copy(part, 0, bd.Scan0, part.Length);
            sp.Bmp.UnlockBits(bd);
            sp.Ax = -x0 - bx; sp.Ay = -y0 - by;
            sp.Step = WorldArt.CacheStep;
            return sp;
        }

        void Raster(bool outline, out int[] pixOut, out int[] ownOut, out int w, out int h, out int x0o, out int y0o)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (RShape s in shapes) { x0 = Math.Min(x0, s.X0); y0 = Math.Min(y0, s.Y0); x1 = Math.Max(x1, s.X1); y1 = Math.Max(y1, s.Y1); }
            if (x0 > x1) { x0 = y0 = 0; x1 = y1 = 1; }
            w = x1 - x0 + 2; h = y1 - y0 + 2;
            int[] pix = new int[w * h];
            int[] who = new int[w * h];
            int[] own = new int[w * h];
            for (int k = 0; k < own.Length; k++) own[k] = -1;
            for (int k = 0; k < who.Length; k++) who[k] = -1;
            double sumDir = 3.0;
            double[] depth = dots.Count > 0 || Creases ? new double[w * h] : null;
            for (int py = 0; py < h; py++)
                for (int px = 0; px < w; px++)
                {
                    int sx = px + x0, sy = py + y0;
                    double dx = sx + 0.5, dy = sy + 0.5;
                    double oi = (dx + 2 * (dy + Z0)) * 0.5, oj = (2 * (dy + Z0) - dx) * 0.5, oz = Z0;
                    double best = 1e18, bnx = 0, bny = 0, bnz = 1; int bs = -1;
                    for (int si = 0; si < shapes.Count; si++)
                    {
                        RShape s = shapes[si];
                        if (sx < s.X0 || sx >= s.X1 || sy < s.Y0 || sy >= s.Y1) continue;
                        double t, nx, ny, nz;
                        if (s.Sphere)
                        {
                            double ci = oi - s.Cx, cj = oj - s.Cy, cz = oz - s.Cz;
                            double bq = -(ci + cj + cz), cq = ci * ci + cj * cj + cz * cz - s.R * s.R;
                            double disc = bq * bq - sumDir * cq;
                            if (disc < 0) continue;
                            t = (-bq - Math.Sqrt(disc)) / sumDir;
                            if (t < 0 || t >= best + (LaterWins ? 1e-6 : 0)) continue;
                            double hz = oz - t;
                            if (hz < s.ClipZ) continue;
                            nx = (oi - t - s.Cx) / s.R; ny = (oj - t - s.Cy) / s.R; nz = (hz - s.Cz) / s.R;
                        }
                        else
                        {
                            double tIn = 0, tOut = 1e18; nx = ny = 0; nz = 1; bool miss = false;
                            for (int k = 0; k < s.Count; k++)
                            {
                                double a = s.N[k * 3], b = s.N[k * 3 + 1], c = s.N[k * 3 + 2];
                                double sd = a + b + c, q = a * oi + b * oj + c * oz - s.D[k];
                                if (sd > 1e-9) { double tt = q / sd; if (tt > tIn) { tIn = tt; nx = a; ny = b; nz = c; } }
                                else if (sd < -1e-9) { double tt = q / sd; if (tt < tOut) tOut = tt; }
                                else if (q > 0) { miss = true; break; }
                                if (tIn > tOut) { miss = true; break; }
                            }
                            if (miss || tIn > tOut || tIn >= best + (LaterWins ? 1e-6 : 0)) continue;
                            t = tIn;
                        }
                        best = t; bnx = nx; bny = ny; bnz = nz; bs = si;
                    }
                    if (bs < 0) continue;
                    RMat m = shapes[bs].M;
                    if (m.Hole) continue;
                    int at = py * w + px;
                    own[at] = bs;
                    if (depth != null) depth[at] = best;
                    if (m.Shadow) { pix[at] = 0x38000000; who[at] = -2; continue; }
                    if (m.Rough)
                    {
                        int cx = (sx + 1000) / 3, cy = (sy + 1000) / 3;
                        double j1 = (Cell(cx, cy, 1) % 1000) / 1000.0 - 0.5, j2 = (Cell(cx, cy, 2) % 1000) / 1000.0 - 0.5, j3 = (Cell(cx, cy, 3) % 1000) / 1000.0 - 0.5;
                        bnx += j1 * 0.9; bny += j2 * 0.9; bnz += j3 * 0.9;
                        double ln = Math.Sqrt(bnx * bnx + bny * bny + bnz * bnz); bnx /= ln; bny /= ln; bnz /= ln;
                    }
                    double light = bnx * LightI + bny * LightJ + bnz * LightZ;
                    pix[at] = unchecked((int)0xFF000000) | Paint(m, ToneOf(light, m, sx, sy), sx, sy, shapes[bs]);
                    who[at] = bs;
                }
            if (outline)
            {
                int[] edged = (int[])pix.Clone();
                for (int py = 0; py < h; py++)
                    for (int px = 0; px < w; px++)
                    {
                        int at = py * w + px;
                        if (who[at] < 0) continue;
                        RMat m = shapes[who[at]].M;
                        if (m.NoOutline) continue;
                        bool edge = px == 0 || py == 0 || px == w - 1 || py == h - 1
                            || who[at - 1] < 0 || who[at + 1] < 0 || who[at - w] < 0 || who[at + w] < 0;
                        if (edge) edged[at] = unchecked((int)0xFF000000) | EdgeOf(m);
                    }
                pix = edged;
            }
            if (Creases)
            {
                int[] lined = (int[])pix.Clone();
                for (int py = 1; py < h - 1; py++)
                    for (int px = 1; px < w - 1; px++)
                    {
                        int at = py * w + px;
                        if (who[at] < 0 || shapes[who[at]].M.NoOutline || shapes[who[at]].M.Emit) continue;
                        bool behind = false;
                        foreach (int n in new[] { at - 1, at + 1, at - w, at + w })
                            if (who[n] >= 0 && who[n] != who[at] && depth[n] < depth[at] - 1.2) behind = true;
                        if (!behind) continue;
                        int c = pix[at], e = EdgeOf(shapes[who[at]].M);
                        int cr = ((c >> 16) & 255) + ((e >> 16) & 255), cg = ((c >> 8) & 255) + ((e >> 8) & 255), cb = (c & 255) + (e & 255);
                        lined[at] = unchecked((int)0xFF000000) | ((cr / 2) << 16) | ((cg / 2) << 8) | (cb / 2);
                    }
                pix = lined;
            }
            foreach (double[] d in dots)
            {
                int sx = (int)Math.Floor(d[0] - d[1]), sy = (int)Math.Floor((d[0] + d[1]) * 0.5 - d[2]);
                int px = sx - x0, py = sy - y0;
                if (px < 0 || py < 0 || px >= w || py >= h) continue;
                int at = py * w + px;
                if (who[at] < 0) continue;
                double dy = sy + 0.5 + Z0, dx = sx + 0.5;
                double far = ((dx + 2 * dy) * 0.5 - d[0] + (2 * dy - dx) * 0.5 - d[1] + Z0 - d[2]) / 3;          // how far along the ray of that pixel the place lies
                if (depth[at] >= far - 1.7) pix[at] = unchecked((int)0xFF000000) | (int)d[3];
            }
            // see-through surfaces keep their colour at a part of its strength; ghosts are taken out again (they only took part in hiding and outlines)
            for (int k = 0; k < pix.Length; k++)
            {
                if (own[k] < 0) continue;
                RMat m = shapes[own[k]].M;
                if (m.Ghost) { pix[k] = 0; continue; }
                if (m.Alpha > 0 && m.Alpha < 255 && (pix[k] >> 24) != 0)
                {
                    int c = pix[k], a = m.Alpha;
                    pix[k] = (a << 24) | ((((c >> 16) & 255) * a / 255) << 16) | ((((c >> 8) & 255) * a / 255) << 8) | ((c & 255) * a / 255);
                }
            }
            if (Ring != 0)
            {
                int[] ringed = (int[])pix.Clone();
                for (int py = 0; py < h; py++)
                    for (int px = 0; px < w; px++)
                    {
                        int at = py * w + px;
                        if (who[at] >= 0) continue;
                        if ((px > 0 && who[at - 1] >= 0) || (px < w - 1 && who[at + 1] >= 0) || (py > 0 && who[at - w] >= 0) || (py < h - 1 && who[at + w] >= 0)) ringed[at] = Ring;
                    }
                pix = ringed;
            }
            pixOut = pix; ownOut = own; x0o = x0; y0o = y0;
        }
    }
}
