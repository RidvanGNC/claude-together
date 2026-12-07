// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The great towers of the district: each is painted storey by storey into one picture from its floor plates (TowerSpec), with its own skin, a tall lobby with the way in, a crown
    // and the made-up name of its company. Windows light up in the evening; screens, beacons and the glow of the crowns move over the picture. Light comes from the front.
    static partial class WorldArt
    {
        /// <summary>How the walls of a tower look (day colours; the hour shifts them).</summary>
        sealed class TowerSkin
        {
            public int Front, Side, Band, BandSide, Mullion, Accent, Roof;
            public int Pitch = 8, Pier = 1, BandH = 3, FinPitch, BandEvery;
            public bool Rail;
        }

        static TowerSkin SkinOf(TowerType type)
        {
            TowerSkin s = new TowerSkin();
            switch (type)
            {
                case TowerType.Twist: s.Front = 0x74BFD0; s.Side = 0x47839D; s.Band = 0xE4EAF2; s.BandSide = 0xA9B6C6; s.Mullion = 0x2F5E76; s.Accent = 0x4CE0D2; s.Roof = 0x8C9AAE; s.Pitch = 9; break;
                case TowerType.Setback: s.Front = 0x4F6F96; s.Side = 0x324A6A; s.Band = 0xD6CBB2; s.BandSide = 0xA49A83; s.Mullion = 0xC8BDA4; s.Accent = 0xC9A227; s.Roof = 0x8E8570; s.Pitch = 9; s.Pier = 4; s.BandH = 4; break;
                case TowerType.Hotel: s.Front = 0x6C92AE; s.Side = 0x47647E; s.Band = 0xEDE0BC; s.BandSide = 0xBFB08A; s.Mullion = 0xE2D3AC; s.Accent = 0x8A2A4C; s.Roof = 0x9C8F70; s.Pitch = 13; s.Pier = 3; s.Rail = true; break;
                case TowerType.Needle: s.Front = 0x4C4868; s.Side = 0x332F4C; s.Band = 0x8E88A8; s.BandSide = 0x625D7E; s.Mullion = 0x23203A; s.Accent = 0xE23D6D; s.Roof = 0x55506E; s.Pitch = 7; s.BandH = 2; s.BandEvery = 6; break;
                case TowerType.Twin: s.Front = 0x4A93C0; s.Side = 0x2F678E; s.Band = 0xC4D2DC; s.BandSide = 0x8FA2B2; s.Mullion = 0x24506E; s.Accent = 0xF2A900; s.Roof = 0x7B8C9C; s.Pitch = 6; s.BandH = 2; s.FinPitch = 14; break;
                case TowerType.Taper: s.Front = 0x3A424E; s.Side = 0x262C36; s.Band = 0xD9A441; s.BandSide = 0x9C7630; s.Mullion = 0x1A1E26; s.Accent = 0xF2C860; s.Roof = 0x4A515E; s.Pitch = 8; s.BandH = 1; break;
                default: s.Front = 0x3C86BC; s.Side = 0x285E88; s.Band = 0xF2F5F7; s.BandSide = 0xB8C4CE; s.Mullion = 0x1F4C70; s.Accent = 0xD9B310; s.Roof = 0xC4CED6; s.Pitch = 11; s.BandH = 4; s.Rail = true; break;
            }
            return s;
        }

        /// <summary>The paint of one tower picture: pixel numbers from the near corner of its box (u along i, v along j, z up).</summary>
        sealed class TowerPaint
        {
            public Px P;
            public int Ax, Ay;

            public double X(double u, double v) { return Ax + u - v; }
            public double Y(double u, double v, double z) { return Ay + (u + v) * 0.5 - z; }

            /// <summary>The columns of the upright face over the edge from a to b: for every column its number from the start, the column on the picture and the ground row under it.</summary>
            public void Columns(double au, double av, double bu, double bv, Action<int, int, int, int> draw)
            {
                double xa = X(au, av), xb = X(bu, bv), ya = Y(au, av, 0), yb = Y(bu, bv, 0);
                if (xa > xb) { double t = xa; xa = xb; xb = t; t = ya; ya = yb; yb = t; }
                int first = (int)Math.Round(xa), last = (int)Math.Round(xb);
                for (int x = first; x < last; x++)
                {
                    double f = (x + 0.5 - xa) / Math.Max(1e-6, xb - xa);
                    draw(x - first, x, (int)Math.Round(ya + (yb - ya) * Math.Max(0, Math.Min(1, f))), last - first);
                }
            }

            public void Wall(double au, double av, double bu, double bv, double z0, double z1, int rgb)
            {
                Columns(au, av, bu, bv, delegate(int n, int x, int y, int count) { P.R(x, y - (int)z1, 1, (int)(z1 - z0), rgb); });
            }

            /// <summary>A flat convex face at a height.</summary>
            public void Top(double[] plate, double z, int rgb)
            {
                int n = plate.Length / 2;
                double lo = 1e9, hi = -1e9;
                for (int k = 0; k < n; k++) { double x = X(plate[k * 2], plate[k * 2 + 1]); lo = Math.Min(lo, x); hi = Math.Max(hi, x); }
                for (int x = (int)Math.Round(lo); x < (int)Math.Round(hi); x++)
                {
                    double at = x + 0.5, y0 = 1e9, y1 = -1e9;
                    for (int k = 0; k < n; k++)
                    {
                        int m = (k + 1) % n;
                        double xa = X(plate[k * 2], plate[k * 2 + 1]), xb = X(plate[m * 2], plate[m * 2 + 1]);
                        if ((at < xa && at < xb) || (at > xa && at > xb) || Math.Abs(xb - xa) < 1e-6) continue;
                        double f = (at - xa) / (xb - xa), y = Y(plate[k * 2], plate[k * 2 + 1], z) + f * (Y(plate[m * 2], plate[m * 2 + 1], z) - Y(plate[k * 2], plate[k * 2 + 1], z));
                        y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                    }
                    if (y1 >= y0) P.R(x, (int)Math.Round(y0), 1, Math.Max(1, (int)Math.Round(y1) - (int)Math.Round(y0)), rgb);
                }
            }
        }

        // the edges of a plate that one sees (their outside points towards the viewer): au, av, bu, bv and whether the face is turned to the light
        static List<double[]> SeenFaces(double[] plate)
        {
            List<double[]> faces = new List<double[]>();
            int n = plate.Length / 2;
            for (int k = 0; k < n; k++)
            {
                int m = (k + 1) % n;
                double au = plate[k * 2], av = plate[k * 2 + 1], bu = plate[m * 2], bv = plate[m * 2 + 1];
                double nu = bv - av, nv = au - bu;
                if (nu + nv <= 0.5) continue;
                faces.Add(new[] { au, av, bu, bv, nv >= nu * 0.85 ? 1.0 : 0.0, k });
            }
            faces.Sort(delegate(double[] a, double[] b) { return (a[0] + a[1] + a[2] + a[3]).CompareTo(b[0] + b[1] + b[2] + b[3]); });
            return faces;
        }

        static double[] Box4(double u0, double v0, double u1, double v1) { return new[] { u0, v0, u1, v0, u1, v1, u0, v1 }; }

        // an upright block: its seen faces and its top
        static void TowerBlock(TowerPaint t, double[] plate, double z0, double z1, int front, int side, int top)
        {
            foreach (double[] f in SeenFaces(plate)) t.Wall(f[0], f[1], f[2], f[3], z0, z1, f[4] > 0.5 ? front : side);
            t.Top(plate, z1, top);
        }

        static void TowerStorey(TowerPaint t, TowerSpec spec, int index, int floor, TowerSkin skin, double hour)
        {
            double[] plate = spec.Plate(floor);
            double z = spec.LobbyH + floor * spec.FloorH, h = spec.FloorH;
            bool banded = skin.BandEvery > 0 && floor % skin.BandEvery == skin.BandEvery - 1;
            int front = Pal.Shift(skin.Front), side = Pal.Shift(skin.Side), high = Pal.Shift(Pal.Light(skin.Front, 0.28)), highSide = Pal.Shift(Pal.Light(skin.Side, 0.18));
            int band = Pal.Shift(banded ? skin.Accent : skin.Band), bandSide = Pal.Shift(banded ? Pal.Light(skin.Accent, -0.2) : skin.BandSide);
            int mull = Pal.Shift(skin.Mullion), fin = Pal.Shift(skin.Accent);
            foreach (double[] f in SeenFaces(plate))
            {
                bool lit = f[4] > 0.5;
                int face = (int)f[5];
                t.Columns(f[0], f[1], f[2], f[3], delegate(int n, int x, int y, int count)
                {
                    int glassLow = y - (int)z - skin.BandH, glassTop = y - (int)(z + h);
                    t.P.R(x, y - (int)z - skin.BandH, 1, skin.BandH, lit ? band : bandSide);
                    int cell = n / skin.Pitch, inCell = n % skin.Pitch;
                    bool pier = inCell < skin.Pier || n == 0 || n == count - 1;
                    if (pier) t.P.R(x, glassTop, 1, glassLow - glassTop, lit ? mull : Pal.Shift(Pal.Light(skin.Mullion, -0.2)));
                    else if (TowerSpec.Lit(index, floor % 5, face, cell, hour))
                    {
                        int warm = City.Hash(cell, floor + index * 31, 5) % 3 == 0 ? 0xCFE8FF : 0xFFD98A;
                        t.P.R(x, glassTop + 1, 1, glassLow - glassTop - 1, lit ? warm : Pal.Light(warm, -0.18));
                        t.P.P(x, glassTop, lit ? front : side);
                    }
                    else
                    {
                        t.P.R(x, glassTop, 1, glassLow - glassTop, lit ? front : side);
                        // the sky in the glass: a lighter upper part and a slanting streak that runs up the tower
                        t.P.R(x, glassTop, 1, 3, lit ? high : highSide);
                        if (lit && (((x + floor * (int)h) % 47) + 47) % 47 < 5) t.P.R(x, glassTop + 3, 1, Math.Max(1, glassLow - glassTop - 3), high);
                    }
                    if (skin.FinPitch > 0 && n % skin.FinPitch == skin.FinPitch / 2) t.P.R(x, glassTop, 2, (int)h, lit ? fin : Pal.Shift(Pal.Light(skin.Accent, -0.25)));
                    if (skin.Rail && lit) { t.P.P(x, glassLow - 4, Pal.Shift(skin.BandSide)); if (n % 4 == 0) t.P.R(x, glassLow - 4, 1, 4, Pal.Shift(skin.BandSide)); }
                });
            }
            t.Top(plate, z + h, Pal.Shift(skin.Roof));
        }

        // the tall ground floor: glass between columns, a fascia in the company's colour and the way in under a canopy
        static void TowerLobby(TowerPaint t, TowerSpec spec, Brand brand, TowerSkin skin)
        {
            double[] plate = spec.Plate(0);
            bool night = Pal.Night;
            int glass = night ? 0xF2CE86 : Pal.Shift(0xA6D2E4), glassSide = night ? 0xC9A566 : Pal.Shift(0x6F9CB4);
            int post = Pal.Shift(skin.Band), postSide = Pal.Shift(skin.BandSide);
            foreach (double[] f in SeenFaces(plate))
            {
                bool lit = f[4] > 0.5;
                t.Columns(f[0], f[1], f[2], f[3], delegate(int n, int x, int y, int count)
                {
                    bool column = n % 16 < 3 || n >= count - 3;
                    t.P.R(x, y - 3, 1, 3, Pal.Shift(0x6E6A66));
                    t.P.R(x, y - 18, 1, 15, column ? (lit ? post : postSide) : (lit ? glass : glassSide));
                    if (!column && n % 8 == 4) t.P.R(x, y - 18, 1, 15, Pal.Shift(0x5E7684));
                    t.P.R(x, y - spec.LobbyH, 1, 6, Pal.Shift(lit ? brand.Main : Pal.Light(brand.Main, -0.25)));
                    t.P.P(x, y - 18, Pal.Shift(brand.Accent));
                });
            }
            t.Top(plate, spec.LobbyH, Pal.Shift(skin.Roof));
            // the way in, in the middle of the front
            double front = FrontOf(plate), mid = spec.Width / 2;
            t.Wall(mid - 11, front, mid + 11, front, 0, 14, Pal.Shift(0x2A2E36));
            t.Wall(mid - 9, front, mid - 1, front, 0, 12, night ? 0xFFE3A6 : Pal.Shift(0x8FC3DA));
            t.Wall(mid + 1, front, mid + 9, front, 0, 12, night ? 0xFFE3A6 : Pal.Shift(0x8FC3DA));
            double[] canopy = Box4(mid - 17, front, mid + 17, front + 11);
            TowerBlock(t, canopy, 14, 16, Pal.Shift(brand.Accent), Pal.Shift(Pal.Light(brand.Accent, -0.3)), Pal.Shift(brand.Main));
            foreach (double u in new[] { mid - 15.0, mid + 13.0 }) t.Wall(u, front + 10, u + 2, front + 10, 0, 14, Pal.Shift(0xB8BEC6));
        }

        static double FrontOf(double[] plate)
        {
            double front = 0;
            for (int k = 1; k < plate.Length; k += 2) front = Math.Max(front, plate[k]);
            return front;
        }

        static void Octagon(double cu, double cv, double half, out double[] plate)
        {
            double c = half * 0.55;
            plate = new[] { cu - c, cv - half, cu + c, cv - half, cu + half, cv - c, cu + half, cv + c, cu + c, cv + half, cu - c, cv + half, cu - half, cv + c, cu - half, cv - c };
        }

        // what stands on the top storey
        static void TowerCrown(TowerPaint t, TowerSpec spec, TowerSkin skin)
        {
            double cu = spec.Width / 2, cv = spec.Depth / 2, roof = spec.Roof;
            double[] top = spec.Plate(spec.Floors - 1);
            bool night = Pal.Night;
            int trim = night ? Pal.Light(skin.Accent, 0.25) : Pal.Shift(skin.Accent);
            int wall = Pal.Shift(skin.Band), shade = Pal.Shift(skin.BandSide), cap = Pal.Shift(skin.Roof);
            // a parapet with a line of light round the top
            foreach (double[] f in SeenFaces(top)) { t.Wall(f[0], f[1], f[2], f[3], roof, roof + 4, f[4] > 0.5 ? wall : shade); t.Wall(f[0], f[1], f[2], f[3], roof + 2, roof + 3, trim); }
            switch (spec.Type)
            {
                case TowerType.Twist:
                    {
                        double[] ring;
                        Octagon(cu, cv, 26, out ring);
                        TowerBlock(t, ring, roof + 4, roof + 16, Pal.Shift(skin.Front), Pal.Shift(skin.Side), cap);
                        Octagon(cu, cv, 31, out ring);
                        TowerBlock(t, ring, roof + 16, roof + 20, trim, Pal.Shift(Pal.Light(skin.Accent, -0.3)), wall);
                        t.Wall(cu, cv, cu + 1, cv, roof + 20, roof + 34, shade);
                        break;
                    }
                case TowerType.Setback:
                    {
                        double z = roof + 4;
                        foreach (double half in new[] { 27.0, 20.0, 13.0 })
                        {
                            TowerBlock(t, Box4(cu - half, cv - half, cu + half, cv + half), z, z + 10, wall, shade, trim);
                            t.Wall(cu - half, cv + half, cu + half, cv + half, z + 8, z + 10, trim);
                            z += 10;
                        }
                        TowerBlock(t, Box4(cu - 5, cv - 5, cu + 5, cv + 5), z, z + 8, trim, Pal.Shift(Pal.Light(skin.Accent, -0.3)), trim);
                        t.Wall(cu - 1, cv, cu + 1, cv, z + 8, roof + 62, trim);
                        break;
                    }
                case TowerType.Hotel:
                    TowerBlock(t, Box4(cu - 40, cv - 18, cu + 10, cv + 10), roof + 4, roof + 18, wall, shade, Pal.Shift(skin.Accent));
                    for (double u = cu - 34; u < cu + 6; u += 10) t.Wall(u, cv + 10, u + 5, cv + 10, roof + 7, roof + 14, night ? 0xFFD98A : Pal.Shift(skin.Front));
                    TowerBlock(t, Box4(cu + 26, cv - 12, cu + 48, cv + 8), roof + 4, roof + 12, shade, Pal.Shift(Pal.Light(skin.BandSide, -0.2)), cap);
                    break;
                case TowerType.Needle:
                    {
                        double[] ring;
                        double z = roof + 4;
                        foreach (double half in new[] { 24.0, 16.0, 9.0 })
                        {
                            Octagon(cu, cv, half, out ring);
                            TowerBlock(t, ring, z, z + 12, Pal.Shift(skin.Front), Pal.Shift(skin.Side), cap);
                            t.Top(ring, z + 12, trim);
                            z += 12;
                        }
                        t.Wall(cu - 1.5, cv, cu + 1.5, cv, z, roof + spec.Crown - 24, Pal.Shift(0xC8CCD6));
                        t.Wall(cu - 0.5, cv, cu + 0.5, cv, roof + spec.Crown - 24, roof + spec.Crown, Pal.Shift(0xC8CCD6));
                        for (double a = z + 10; a < roof + spec.Crown - 26; a += 12) t.Wall(cu - 4, cv, cu + 4, cv, a, a + 1, Pal.Shift(0x8A90A0));
                        break;
                    }
                case TowerType.Twin:
                    {
                        double[] ring;
                        Octagon(cu, cv, 36, out ring);
                        TowerBlock(t, ring, roof + 4, roof + 12, Pal.Shift(skin.Front), Pal.Shift(skin.Side), cap);
                        Octagon(cu, cv, 39, out ring);
                        TowerBlock(t, ring, roof + 12, roof + 15, trim, Pal.Shift(Pal.Light(skin.Accent, -0.3)), cap);
                        for (int k = 0; k < 3; k++)                                    // sun panels in rows on the roof
                            TowerBlock(t, Box4(cu - 24, cv - 22 + k * 15, cu + 24, cv - 13 + k * 15), roof + 15, roof + 17, Pal.Shift(0x2A3F66), Pal.Shift(0x1C2C48), Pal.Shift(0x3C5C94));
                        t.Wall(cu - 20, cv - 20, cu - 19, cv - 20, roof + 15, roof + 30, shade);
                        break;
                    }
                case TowerType.Taper:
                    {
                        double half = (top[2] - top[0]) / 2, z = roof + 4;
                        for (double s = half - 4; s > 2; s -= 5)
                        {
                            double[] step = Box4(cu - s, cv - s, cu + s, cv + s);
                            TowerBlock(t, step, z, z + 6, Pal.Shift(skin.Front), Pal.Shift(skin.Side), cap);
                            foreach (double[] f in SeenFaces(step)) t.Wall(f[0], f[1], f[2], f[3], z + 5, z + 6, trim);
                            z += 6;
                        }
                        t.Wall(cu - 0.5, cv, cu + 0.5, cv, z, roof + spec.Crown, trim);
                        break;
                    }
                default:
                    {
                        // the fin of the sail: it rises from the back edge and slants
                        double u0 = top[0], u1 = top[2];
                        for (int k = 0; k < 8; k++)
                        {
                            double a = u0 + (u1 - u0) * k / 10.0;
                            t.Wall(a, 10, a + (u1 - u0) / 10.0, 10, roof + 4, roof + spec.Crown - k * 4.5, k % 2 == 0 ? wall : shade);
                        }
                        t.Wall(u0, 10, u0 + 3, 10, roof + 4, roof + spec.Crown, trim);
                        break;
                    }
            }
        }

        // the little mark of a company, 7 by 7, lying on a face that looks towards +j
        static void TowerMark(TowerPaint t, Brand brand, double u, double v, double zTop, int rgb)
        {
            for (int a = 0; a < 7; a++)
            {
                int x = (int)Math.Round(t.X(u + a, v)), y = (int)Math.Round(t.Y(u + a, v, zTop));
                for (int b = 0; b < 7; b++)
                {
                    int dx = a - 3, dy = b - 3;
                    bool on;
                    switch (brand.Mark)
                    {
                        case BrandMark.Triangle: on = Math.Abs(dx) <= b / 2; break;
                        case BrandMark.Diamond: on = Math.Abs(dx) + Math.Abs(dy) <= 3; break;
                        case BrandMark.Hex: on = Math.Abs(dx) <= 3 - Math.Max(0, Math.Abs(dy) - 1); break;
                        case BrandMark.Bars: on = a % 3 != 2 && b >= 6 - a; break;
                        case BrandMark.Wave: { int rise = a % 4 == 1 || a % 4 == 2 ? 0 : 1; on = b == 1 + rise || b == 4 + rise; break; }
                        default: on = dx * dx + dy * dy <= 10; break;
                    }
                    if (on) t.P.P(x, y + b, rgb);
                }
            }
        }

        public static string TowerName(Brand brand)
        {
            int space = brand.Name.IndexOf(' ');
            return (space < 0 ? brand.Name : brand.Name.Substring(0, space)).ToUpperInvariant();
        }

        // the name board of a company: high on the front of its tower, lit at night
        static void TowerSign(Sprite sp, TowerPaint t, TowerSpec spec, Brand brand)
        {
            string name = TowerName(brand);
            int words = PixelFont.Width(name) * 2, width = words + 18;
            double[] plate = spec.Plate(spec.Floors - 2);
            double front = FrontOf(plate) + 1.5, mid = (plate[0] + plate[2]) / 2;
            if (spec.Type == TowerType.Sail) mid = spec.Width * 0.56;
            if (spec.Type == TowerType.Twist) mid = spec.Width / 2;
            double u0 = mid - width / 2.0, z0 = spec.Roof - 14, z1 = spec.Roof - 1;
            bool night = Pal.Night;
            t.Wall(u0 - 1, front, u0 + width + 1, front, z0 - 1, z1 + 1, night ? Pal.Light(brand.Accent, 0.1) : Pal.Shift(brand.Accent));
            t.Wall(u0, front, u0 + width, front, z0, z1, night ? Pal.Light(brand.Main, -0.15) : Pal.Shift(brand.Main));
            int ink = night ? 0xFFFFFF : Pal.Shift(0xFFFFFF);
            TowerMark(t, brand, u0 + 3, front, z1 - 3, night ? Pal.Light(brand.Accent, 0.2) : Pal.Shift(brand.Accent));
            FaceText(sp, name, u0 + 13, front, z1 - 4, ink, 2, false);
        }

        static Sprite MakeTower(int index, double hour)
        {
            TowerSpec spec = CommerceSheet.Towers[index];
            Brand brand = Brands.Find(spec.Brand);
            TowerSkin skin = SkinOf(spec.Type);
            int w = (int)spec.Width, d = (int)spec.Depth, margin = 20;
            Sprite sp = new Sprite();
            sp.Ax = d + margin; sp.Ay = spec.Height + margin;
            sp.Bmp = new Bitmap(w + d + margin * 2, spec.Height + (w + d) / 2 + margin * 2, PixelFormat.Format32bppPArgb);
            sp.Step = CacheStep;
            using (Graphics g = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(g))
            {
                TowerPaint t = new TowerPaint();
                t.P = p; t.Ax = sp.Ax; t.Ay = sp.Ay;
                TowerLobby(t, spec, brand, skin);
                for (int k = 0; k < spec.Floors; k++) TowerStorey(t, spec, index, k, skin, hour);
                TowerCrown(t, spec, skin);
            }
            OutlinePicture(sp.Bmp, Pal.Shift(0x1C202C));
            using (Graphics g = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(g))
            {
                TowerPaint t = new TowerPaint();
                t.P = p; t.Ax = sp.Ax; t.Ay = sp.Ay;
                // the second twin has no board of its own: one name serves the pair
                if (index != 5) TowerSign(sp, t, spec, brand);
                // the name over the door
                string name = TowerName(brand);
                double front = FrontOf(spec.Plate(0)) - (spec.Type == TowerType.Sail ? 3.0 : -0.5);
                if (index != 5) FaceText(sp, name, w / 2.0 - PixelFont.Width(name) + 1, front, spec.LobbyH - 1, Pal.Night ? 0xFFF0C0 : Pal.Shift(0xFFFFFF), 2, false);
            }
            return sp;
        }

        // a dark line round the outside of a picture
        static void OutlinePicture(Bitmap bmp, int rgb)
        {
            int w = bmp.Width, h = bmp.Height;
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
            int[] pix = new int[w * h], res = new int[w * h];
            Marshal.Copy(data.Scan0, pix, 0, pix.Length);
            Array.Copy(pix, res, pix.Length);
            int edge = unchecked((int)0xFF000000) | rgb;
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                {
                    int at = y * w + x;
                    if (((pix[at] >> 24) & 255) != 0) continue;
                    if (((pix[at - 1] >> 24) & 255) == 255 || ((pix[at + 1] >> 24) & 255) == 255 || ((pix[at - w] >> 24) & 255) == 255 || ((pix[at + w] >> 24) & 255) == 255) res[at] = edge;
                }
            Marshal.Copy(res, 0, data.Scan0, res.Length);
            bmp.UnlockBits(data);
        }

        // what moves on a tower: the screen of the media house, the red lamps on the masts, and at night the glow of the crown and the lobby
        static void TowerLive(Px q, Iso g, int index, double seconds)
        {
            TowerSpec spec = CommerceSheet.Towers[index];
            TowerPaint t = new TowerPaint();
            t.P = q; t.Ax = g.X(spec.I0, spec.J0); t.Ay = g.Y(spec.I0, spec.J0, 0);
            double cu = spec.Width / 2, cv = spec.Depth / 2;
            if (spec.Type == TowerType.Needle)
            {
                // the screen: bars that rise and fall, and a bright band that runs along
                double front = FrontOf(spec.Plate(10)) + 1.0, z0 = spec.LobbyH + 9 * spec.FloorH, z1 = spec.LobbyH + 17 * spec.FloorH;
                t.Wall(cu - 25, front, cu + 25, front, z0 - 2, z1 + 2, 0x14121E);
                for (int k = 0; k < 8; k++)
                {
                    double level = 0.5 + 0.45 * Math.Sin(seconds * 2.2 + k * 1.1) * Math.Cos(seconds * 0.7 + k * 0.5);
                    double u = cu - 23 + k * 6;
                    t.Wall(u, front, u + 4, front, z0 + 12, z0 + 14 + level * (z1 - z0 - 28), k % 2 == 0 ? 0xE23D6D : 0x7AD8F0);
                }
                double run = (seconds * 14) % 62 - 12;
                t.Wall(cu - 25 + Math.Max(0, run), front, cu - 25 + Math.Min(50, run + 12), front, z0 + 2, z0 + 7, 0xFFE9A8);
                t.Wall(cu - 23, front, cu + 23, front, z1 - 8, z1 - 3, ((int)(seconds / 2.0)) % 2 == 0 ? 0xFFFFFF : 0xE23D6D);
            }
            bool blink = ((seconds + index * 0.37) % 1.6) < 0.8;
            if (blink && (spec.Type == TowerType.Needle || spec.Type == TowerType.Setback || spec.Type == TowerType.Taper || spec.Type == TowerType.Sail || spec.Type == TowerType.Twist || spec.Type == TowerType.Twin))
            {
                double u = cu, v = cv, z = spec.Height;
                if (spec.Type == TowerType.Sail) { u = spec.Plate(spec.Floors - 1)[0] + 1; v = 10; }
                if (spec.Type == TowerType.Twin) { u = cu - 20; v = cv - 20; }
                int x = (int)t.X(u, v), y = (int)t.Y(u, v, z);
                q.R(x - 1, y - 2, 3, 3, 0xFF4438);
                if (Pal.Night) LampGlow(q.G, x, y - 1, 12, 150);
            }
            if (!Pal.Night) return;
            LampGlow(q.G, (int)t.X(cu, cv), (int)t.Y(cu, cv, spec.Roof + 8), 46, 55);
            double door = FrontOf(spec.Plate(0)) + 6;
            LampGlow(q.G, (int)t.X(cu, door), (int)t.Y(cu, door, 10), 34, 80);
        }

        // the glass bridge between the two towers of the energy company
        static void TowerBridge(Px q, Iso g, AnnexThing thing)
        {
            TowerSpec a = CommerceSheet.Towers[4], b = CommerceSheet.Towers[5];
            TowerPaint t = new TowerPaint();
            t.P = q; t.Ax = g.X(thing.I0, thing.J0); t.Ay = g.Y(thing.I0, thing.J0, 0);
            double len = (b.I0 - a.I1) * 24, depth = (thing.J1 - thing.J0) * 24, z1 = thing.Height, z0 = z1 - 2 * a.FloorH;
            double u0 = -5, u1 = len + 5;
            t.Wall(u0, depth, u1, depth, z0 - 4, z0, Pal.Shift(0x9A6C00));
            t.Wall(u0, depth, u1, depth, z0, z1, Pal.Night ? 0xF2CE86 : Pal.Shift(0x86C4DE));
            for (double u = u0; u < u1; u += 8) t.Wall(u, depth, u + 1, depth, z0, z1, Pal.Shift(0x2C5470));
            t.Wall(u0, depth, u1, depth, z0 + a.FloorH - 1, z0 + a.FloorH + 1, Pal.Shift(0xC4D2DC));
            t.Wall(u0, depth, u1, depth, z1, z1 + 3, Pal.Shift(0xF2A900));
            t.Top(Box4(u0, 0, u1, depth), z1 + 3, Pal.Shift(0x7B8C9C));
        }

        static bool TowerItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            if (t.Kind == AnnexKind.SkyBridge)
            {
                double top = t.Height + 4, low = t.Height - 34;
                items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, low, top), g.X(t.I0, t.J1) - 8, g.Y(t.I0, t.J0, top) - 8, g.X(t.I1, t.J0) + 8, g.Y(t.I1, t.J1, low) + 8,
                    delegate(Px q) { TowerBridge(q, new Iso(q, g.Ox, g.Oy), thing); }));
                return true;
            }
            if (t.Kind != AnnexKind.Tower) return false;
            int index = t.Seed;
            double hour = f.Hour;
            Sprite sp = AnnexSprite("tower" + index + (Pal.Night ? "n" : "d"), delegate { return MakeTower(index, hour); });
            items.Add(Standing(g, ItemKind.Building, t, sp, delegate(Px q) { TowerLive(q, new Iso(q, g.Ox, g.Oy), index, seconds); }));
            return true;
        }
    }
}
