// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The light engine's drawing: every light of the city (of an asset, or a signal, a flash, a headlight) is a light stamp: a small picture of how that light looks, made once from
    // LightMath and kept; drawing a light is putting its stamp where its source is. The brightness comes from the rules, never from numbers in the painters.
    static partial class WorldArt
    {
        sealed class LightStamp { public Bitmap Bmp; public int Ax, Ay; }

        static readonly Dictionary<string, LightStamp> lightStamps = new Dictionary<string, LightStamp>();

        static string StampKey(AssetLight l, int rgb, ViewDir dir, int level)
        {
            return l.Shape + "|" + l.CoreRadius.ToString("0.###") + "|" + l.OuterRadius.ToString("0.###") + "|" + l.Falloff.ToString("0.###") + "|" + l.ConeAngle.ToString("0.###") + "|" + l.Steps + "|" + l.Strength.ToString("0.###") + "|" + rgb + "|" + (l.Shape == LightShape.Cone ? (int)dir : 0) + "|" + level;
        }

        /// <summary>The picture of a light: its colour, as bright as the rules say at every pixel, in premultiplied alpha so that it lies over the scene like a glow.</summary>
        static LightStamp GetLightStamp(AssetLight l, int rgb, ViewDir dir, int level)
        {
            string key = StampKey(l, rgb, dir, level);
            LightStamp s;
            if (lightStamps.TryGetValue(key, out s)) return s;
            int hw, hh;
            LightMath.Reach(l, out hw, out hh);
            int w = hw * 2 + 1, h = hh * 2 + 1;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            int[] px = new int[w * h];
            double mult = level / 4.0 * l.Strength;
            int r = (rgb >> 16) & 255, g = (rgb >> 8) & 255, b = rgb & 255;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    double wi, wj; LightMath.ScreenToGround(x - hw, y - hh, out wi, out wj);
                    double a = LightMath.Intensity(l, wi, wj, dir) * mult;
                    int alpha = (int)Math.Round(a * 255);
                    if (alpha <= 0) continue;
                    px[y * w + x] = (alpha << 24) | ((r * alpha / 255) << 16) | ((g * alpha / 255) << 8) | (b * alpha / 255);
                }
            System.Runtime.InteropServices.Marshal.Copy(px, 0, data.Scan0, px.Length);
            bmp.UnlockBits(data);
            s = new LightStamp(); s.Bmp = bmp; s.Ax = hw; s.Ay = hh;
            lightStamps[key] = s;
            return s;
        }

        /// <summary>Draws a light whose source is at an exact place of the screen.</summary>
        static void DrawLightAt(Px p, AssetLight l, int sx, int sy, ViewDir dir, int rgb, double mult)
        {
            int level = (int)Math.Round(Math.Max(0, Math.Min(1, mult)) * 4);
            if (level <= 0 || l.Strength <= 0) return;
            LightStamp s = GetLightStamp(l, rgb < 0 ? l.Color : rgb, dir, level);
            p.G.DrawImageUnscaled(s.Bmp, sx - s.Ax, sy - s.Ay);
        }

        /// <summary>
        /// Draws the lights of a thing whose origin (where its i and j are 0) is at a place of the screen, turned by quarter turns (the way a car turns on the road). A light shines only
        /// when its condition holds; <paramref name="flash"/> (when not negative) is the colour of the lights that are always on and change colour (the flash of a police car);
        /// with <see cref="NoFlash"/> those lights are out (a police car or an ambulance that is not on duty).
        /// </summary>
        const int NoFlash = -2;

        static void DrawLights(Px p, List<AssetLight> lights, int ox, int oy, int turns, bool braking, long ms, int seed, int flash)
        {
            if (lights == null) return;
            for (int k = 0; k < lights.Count; k++)
            {
                AssetLight l = lights[k];
                if (!LightMath.On(l.When, Pal.Level, braking)) continue;
                if (flash == NoFlash && l.When == LightWhen.Always) continue;
                double ti, tj; LightMath.Turn(l.SourceI, l.SourceJ, turns, out ti, out tj);
                double dx, dy; LightMath.GroundToScreen(ti, tj, out dx, out dy);
                double mult = LightMath.Flicker(l.Flicker, ms, seed + k);
                int rgb = -1;
                if (l.When == LightWhen.Always && flash >= 0) { rgb = flash; if (!Pal.Night) mult *= 0.55; }
                DrawLightAt(p, l, ox + (int)Math.Round(dx), oy + (int)Math.Round(dy - l.SourceZ), LightMath.Turn(l.Dir, turns), rgb, mult);
            }
        }

        /// <summary>How many quarter turns a car faces from the way its asset is drawn (forward is +i).</summary>
        static int CarTurns(int axis, int dir) { return axis == 0 ? (dir > 0 ? 0 : 2) : (dir > 0 ? 1 : 3); }

        static ViewDir TramDir(int dir) { return dir == 0 ? ViewDir.PlusI : (dir == 1 ? ViewDir.MinusI : (dir == 2 ? ViewDir.PlusJ : ViewDir.MinusJ)); }

        /// <summary>A picture of an asset's lights for the asset manager: the asset on a dark ground with its lights lit, whatever the time of day.</summary>
        public static Bitmap LightPicture(AssetDef d, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
            double keep = Pal.Level;
            Pal.Level = 0.1;
            try
            {
                using (Graphics gr = Graphics.FromImage(bmp))
                using (Px p = new Px(gr))
                {
                    gr.Clear(Color.FromArgb(0x16, 0x1A, 0x26));
                    // a little ground to see the pools of light on
                    for (int j = -3; j <= 3; j++)
                        for (int i = -3; i <= 3; i++)
                        {
                            int cx = width / 2 + (i - j) * 24, cy = height / 2 + 6 + (i + j) * 12;
                            Tile(p, cx, cy - 12, ((i + j) & 1) == 0 ? 0x2A3040 : 0x262B3A, -1, -1, 0);
                        }
                    Bitmap pic = AssetPicture(d, ViewDir.PlusI);
                    int ox = width / 2, oy = height / 2 + 18;
                    if (pic != null) { gr.DrawImageUnscaled(pic, ox - pic.Width / 2, oy - pic.Height + 6); pic.Dispose(); }
                    DrawLights(p, d.Lights, ox, oy, 0, true, 0, 0, Pal.NeonRed);
                }
            }
            finally { Pal.Level = keep; }
            return bmp;
        }
    }
}
