// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// How bright a light is at a place. Places are offsets on the ground from the light's source in pixels along i and j (a tile is 24 pixels); a light at a height shines
    /// at the same place on the screen as one on the ground under it, so the height only moves the picture of the light up. Shapes: <c>Point</c> a soft round light (full inside the
    /// core, falling to nothing at the outer radius), <c>Cone</c> the same limited to a cone round the direction of the light (headlights), <c>Area</c> a square that is full
    /// inside the core and falls to nothing at the outer radius (a lit window, a pixel-art pool of light). Steps cut the brightness into that many bands (0 is smooth).
    /// </summary>
    static class LightMath
    {
        /// <summary>The direction a view direction points to on the ground.</summary>
        public static void DirVector(ViewDir d, out double wi, out double wj)
        {
            switch (d) { case ViewDir.PlusI: wi = 1; wj = 0; break; case ViewDir.MinusI: wi = -1; wj = 0; break; case ViewDir.PlusJ: wi = 0; wj = 1; break; default: wi = 0; wj = -1; break; }
        }

        /// <summary>A direction turned by quarter turns (the way i turns into j).</summary>
        public static ViewDir Turn(ViewDir d, int turns)
        {
            int[] order = { (int)ViewDir.PlusI, (int)ViewDir.PlusJ, (int)ViewDir.MinusI, (int)ViewDir.MinusJ };
            int at = Array.IndexOf(order, (int)d);
            return (ViewDir)order[(((at + turns) % 4) + 4) % 4];
        }

        /// <summary>A place turned by quarter turns round the origin (i turns into j).</summary>
        public static void Turn(double i, double j, int turns, out double ti, out double tj)
        {
            int t = ((turns % 4) + 4) % 4;
            switch (t) { case 0: ti = i; tj = j; break; case 1: ti = -j; tj = i; break; case 2: ti = -i; tj = -j; break; default: ti = j; tj = -i; break; }
        }

        /// <summary>From an offset on the screen from the source (dx, dy) to the offset on the ground (i, j).</summary>
        public static void ScreenToGround(double dx, double dy, out double wi, out double wj) { wi = (dx + 2 * dy) / 2; wj = (2 * dy - dx) / 2; }

        /// <summary>From an offset on the ground to the offset on the screen.</summary>
        public static void GroundToScreen(double wi, double wj, out double dx, out double dy) { dx = wi - wj; dy = (wi + wj) / 2; }

        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        /// <summary>The brightness (0 to 1) of a light at a place, before the strength and the colour. <paramref name="dir"/> is the direction of the light (already turned for the thing it belongs to).</summary>
        public static double Intensity(AssetLight l, double wi, double wj, ViewDir dir)
        {
            double d = l.Shape == LightShape.Area ? Math.Max(Math.Abs(wi), Math.Abs(wj)) : Math.Sqrt(wi * wi + wj * wj);
            double outer = Math.Max(l.OuterRadius, l.CoreRadius + 0.0001);
            double v;
            if (d <= l.CoreRadius) v = 1;
            else if (d >= outer) return 0;
            else v = Math.Pow((outer - d) / (outer - l.CoreRadius), Math.Max(0.01, l.Falloff));
            if (l.Shape == LightShape.Cone && d > 0.0001)
            {
                double di, dj; DirVector(dir, out di, out dj);
                double cos = (wi * di + wj * dj) / d;
                double half = Math.Max(1, Math.Min(180, l.ConeAngle)) * Math.PI / 360.0;          // half the angle, in radians
                double ang = Math.Acos(Math.Max(-1, Math.Min(1, cos)));
                if (ang >= half) return 0;
                v *= Smooth((half - ang) / (half * 0.55));                                             // full along the axis, soft towards the edge of the cone
            }
            return Quantize(v, l.Steps);
        }

        /// <summary>Cuts a brightness into bands: anything above nothing is at least the first band. Steps of 0 leave it smooth.</summary>
        public static double Quantize(double v, int steps)
        {
            v = Math.Max(0, Math.Min(1, v));
            if (steps <= 0 || v <= 0) return v;
            return Math.Ceiling(v * steps - 1e-9) / steps;
        }

        /// <summary>How far on the screen a light can reach: half the width and the height of the box that holds it, in pixels, round its source.</summary>
        public static void Reach(AssetLight l, out int halfW, out int halfH)
        {
            double r = l.OuterRadius;
            if (l.Shape == LightShape.Area) { halfW = (int)Math.Ceiling(2 * r) + 1; halfH = (int)Math.Ceiling(r) + 1; }
            else { halfW = (int)Math.Ceiling(r * Math.Sqrt(2)) + 1; halfH = (int)Math.Ceiling(r / Math.Sqrt(2)) + 1; }
        }

        /// <summary>Whether a light shines now: Always, at night (the picture is dark), when it is very dark, or while the thing brakes.</summary>
        public static bool On(LightWhen when, double level, bool braking)
        {
            switch (when)
            {
                case LightWhen.Always: return true;
                case LightWhen.Night: return level < 0.55;
                case LightWhen.Dark: return level < 0.35;
                default: return braking;
            }
        }

        /// <summary>A flickering light: 1 when steady, dipping now and then by up to <paramref name="flicker"/>; the same for the same time and seed.</summary>
        public static double Flicker(double flicker, long ms, int seed)
        {
            if (flicker <= 0) return 1;
            long slot = ms / 90;
            int h = City.Hash((int)(slot & 0x7FFFFFFF), seed, 91) % 1000;
            return 1 - flicker * (h / 1000.0);
        }
    }
}
