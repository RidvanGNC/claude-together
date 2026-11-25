// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The art of the office: light.
    static partial class FloorArt
    {
        // ---------- light ----------

        sealed class Emitter
        {
            public float X, Y, Rx, Ry, Strength;
            public int R, G, B;
            public bool Toilet;        // only shines while the lights of the toilets are on
            public Emitter(float x, float y, float rx, float ry, float strength, int rgb)
            {
                X = x; Y = y; Rx = rx; Ry = ry; Strength = strength;
                R = (rgb >> 16) & 255; G = (rgb >> 8) & 255; B = rgb & 255;
            }
        }

        static Emitter Lamp(float x, float y, float rx, float ry, float strength, int rgb) { return new Emitter(x, y, rx, ry, strength, rgb); }
        static Emitter ToiletLamp(float x, float y, float rx, float ry, float strength, int rgb) { Emitter e = new Emitter(x, y, rx, ry, strength, rgb); e.Toilet = true; return e; }

        /// <summary>The lights of the floor above: ceiling lamps in the lobby and the corridor, over the meeting tables and the tea tables, cool tubes in the storage room.</summary>
        static void UpperEmitters(List<Emitter> em)
        {
            em.Add(Lamp(X(3), Y(3), 56, 40, 0.50f, 0xFFEBC8));                    // lobby
            em.Add(Lamp(X(4), Y(1), 24, 16, 0.40f, 0xCFE8FF));                    // the elevator's own light
            foreach (int tx in new[] { 4, 12, 20, 27 }) em.Add(Lamp(X(tx), Y(7) + 8, 46, 22, 0.45f, 0xFFEBC8));    // corridor
            foreach (int mx in new[] { 10, 18 })                                  // meeting rooms: over the table, and the glow of the screen
            {
                em.Add(Lamp(X(mx), Y(3), 62, 36, 0.55f, 0xF4F1E8));
                em.Add(Lamp(X(mx), Y(1), 40, 14, 0.45f, 0xBFD8FF));
            }
            em.Add(Lamp(X(25), Y(2), 58, 20, 0.50f, 0xEAF4FF));                   // storage: cool tubes
            em.Add(Lamp(X(25), Y(4), 58, 16, 0.40f, 0xEAF4FF));
            em.Add(Lamp(X(5), Y(13), 72, 44, 0.50f, 0xFFF0C0));                   // prayer room: soft and warm
            em.Add(Lamp(X(7), Y(9) + 8, 22, 12, 0.50f, 0xFFE9A8));                // the lamp in the niche
            em.Add(Lamp(X(19), Y(10), 52, 18, 0.50f, 0xFFD890));                  // tea house: over the counter
            foreach (int tx in new[] { 15, 19, 23, 27 }) em.Add(Lamp(X(tx), Y(13), 46, 28, 0.50f, 0xFFDDA0));
        }

        /// <summary>The toilets (cabins and hall) in picture pixels: the part of the picture whose light is switched.</summary>
        public static Rectangle ToiletArea() { return new Rectangle(X(18), Y(5), 12 * 16, Y(10) - Y(5)); }

        /// <summary>
        /// The lighting for one moment: the shade over the whole picture, and the toilets twice, once with the lights on and
        /// once with them off. The view fades from one to the other when somebody comes in or leaves.
        /// </summary>
        public sealed class LightSet : IDisposable
        {
            public Bitmap Base, ToiletOn, ToiletOff;
            public Rectangle Toilet;
            public void Dispose()
            {
                if (Base != null) Base.Dispose();
                if (ToiletOn != null) ToiletOn.Dispose();
                if (ToiletOff != null) ToiletOff.Dispose();
            }
        }

        /// <summary>The same light for the office turned r quarter turns: made flat, then turned like the floor.</summary>
        public static LightSet RenderLights(Layout l, double hour, int r)
        {
            if (ViewMap.Norm(r) == 0) return RenderLights(l, hour);
            ViewGeo g = ViewGeo.Of(r);
            Bitmap on, off;
            noStrip = true;
            try { on = Layer(l, hour, true); off = Layer(l, hour, false); }
            finally { noStrip = false; }
            Bitmap onT = TurnBuilding(on, g), offT = TurnBuilding(off, g);
            on.Dispose(); off.Dispose();
            LightSet set = new LightSet();
            set.Toilet = g.Rect(18 * 16, 5 * 16, 12 * 16, 5 * 16);
            set.ToiletOn = onT.Clone(set.Toilet, onT.PixelFormat);
            set.ToiletOff = offT.Clone(set.Toilet, offT.PixelFormat);
            using (Graphics gr = Graphics.FromImage(offT))
            {
                gr.CompositingMode = CompositingMode.SourceCopy;
                using (SolidBrush clear = new SolidBrush(Color.FromArgb(0, 0, 0, 0))) gr.FillRectangle(clear, set.Toilet);
            }
            onT.Dispose();
            set.Base = offT;
            return set;
        }

        public static LightSet RenderLights(Layout l, double hour)
        {
            if (l.Level == 1)           // the floor above has no toilets whose light is switched
            {
                Bitmap all = Layer(l, hour, true);
                LightSet up = new LightSet();
                up.Toilet = new Rectangle(0, 0, 1, 1);
                up.ToiletOn = all.Clone(up.Toilet, all.PixelFormat);
                up.ToiletOff = all.Clone(up.Toilet, all.PixelFormat);
                up.Base = all;
                return up;
            }
            Bitmap on = Layer(l, hour, true), off = Layer(l, hour, false);
            LightSet set = new LightSet();
            set.Toilet = ToiletArea();
            set.ToiletOn = on.Clone(set.Toilet, on.PixelFormat);
            set.ToiletOff = off.Clone(set.Toilet, off.PixelFormat);
            using (Graphics g = Graphics.FromImage(off))
            {
                g.CompositingMode = CompositingMode.SourceCopy;
                using (SolidBrush clear = new SolidBrush(Color.FromArgb(0, 0, 0, 0))) g.FillRectangle(clear, set.Toilet);
            }
            on.Dispose();
            set.Base = off;
            return set;
        }

        /// <summary>
        /// A dim blue shade over everything, lifted and tinted around real light sources (ceiling panels, lamps over the
        /// tables, the neon sign, the arcade screens, floor lamps) and by daylight or moonlight through the windows. Every
        /// source falls off smoothly; the result is reduced to a few steps with ordered dithering, so it keeps the pixel
        /// look without visible rings. The light is a see-through tint blended over the picture (never added), so bright
        /// floors cannot overflow into black dots.
        /// </summary>
        static Bitmap Layer(Layout l, double hour, bool toiletLit)
        {
            double level = Daylight.Level(hour), warmth = Daylight.Warmth(hour), side = Daylight.Side(hour), night = 1.0 - level;
            List<Emitter> em = new List<Emitter>();
            bool upper = l.Level == 1;
            if (upper) UpperEmitters(em);
            else
            {
            // office: wide, soft ceiling light over each row of desks, a lamp at the door
            foreach (int row in new[] { 7, 13 })
                foreach (int tx in new[] { 3, 9, 15 }) em.Add(Lamp(X(tx), Y(row) - 8, 56, 40, 0.50f, 0xFFEBC8));
            em.Add(Lamp(X(2), Y(2), 30, 22, 0.45f, 0xFFE2B0));
            em.Add(Lamp(X(4), Y(1), 24, 16, 0.40f, 0xCFE8FF));          // the elevator's own light
            foreach (Prop pr in l.Props)                // floor lamps the player put in the office
                if (pr.Kind == PropKind.Lamp) em.Add(Lamp(X(pr.X) + 8, Y(pr.Y) - 2, 48, 34, 0.60f, 0xFFD890));
            // kitchen: light under the wall cabinets, and a hanging lamp over each small table (wherever the player put it)
            em.Add(Lamp(X(21), Y(2) - 2, 64, 20, 0.42f, 0xFFE6BC));
            foreach (Prop pr in l.Props)
                if (pr.Kind == PropKind.SmallTable) em.Add(Lamp(X(pr.X + 1), Y(pr.Y) + 6, 30, 22, 0.50f, 0xFFDDA0));
            // toilets and hall: cool white ceiling lights, light at the mirrors (on only while somebody is there)
            em.Add(ToiletLamp(X(21), Y(8), 44, 24, 0.40f, 0xEAF4FF));
            em.Add(ToiletLamp(X(27), Y(8), 44, 24, 0.40f, 0xEAF4FF));
            em.Add(ToiletLamp(X(27), Y(6) + 6, 40, 16, 0.42f, 0xEAF4FF));
            // game room: a lamp over the pool table, the glow of the neon sign, the lit side table, the screens of the arcade machines and the vending machine
            foreach (Prop pr in l.Props)
                switch (pr.Kind)
                {
                    case PropKind.Billiard: em.Add(Lamp(X(pr.X + 2) + 8, Y(pr.Y + 1) + 8, 70, 38, 0.80f, 0xFFD08A)); break;
                    case PropKind.NeonSign: em.Add(Lamp(X(pr.X) + pr.W * 8, Y(pr.Y) + 16, 44, 16, 0.50f, 0xFF4FA3)); break;
                    case PropKind.SideTable: em.Add(Lamp(X(pr.X) + 8, Y(pr.Y) + 2, 22, 16, 0.50f, 0xFFD08A)); break;
                    case PropKind.Arcade: em.Add(Lamp(X(pr.X) + 8, Y(pr.Y) + 2, 16, 12, 0.32f, pr.Variant == 0 ? 0x7FE3FF : (pr.Variant == 1 ? 0xFF8AD0 : 0x7FFFB0))); break;
                    case PropKind.Vending: em.Add(Lamp(X(pr.X) + 8, Y(pr.Y + 1), 18, 14, 0.45f, 0xCFE8FF)); break;
                }
            }

            foreach (Emitter e in em) e.Strength = Math.Min(0.95f, e.Strength * (1f + 0.35f * (float)night));   // lamps count for more in the dark
            int navy = Outdoor.Mix(0x0A1030, 0x050820, night);
            int navyR = (navy >> 16) & 255, navyG = (navy >> 8) & 255, navyB = navy & 255;
            // daylight (or moonlight) falling through the windows: it leans with the sun and turns orange in the evening
            int beamColor = Outdoor.Mix(Outdoor.Mix(0xB8D0FF, 0xFFF3D0, level), 0xFFA560, warmth * 0.95);
            int beamR = (beamColor >> 16) & 255, beamG = (beamColor >> 8) & 255, beamB = beamColor & 255;
            float lift = (float)(0.85 * level + 0.22 * night);
            int lean = (int)Math.Round(10.0 - side * 50.0);
            List<int[]> beams = new List<int[]>();       // left, right, top, bottom, lean
            if (upper)
            {
                foreach (Prop wp in l.Props)
                    if (wp.Kind == PropKind.Window) beams.Add(new[] { X(wp.X) + 3, X(wp.X) + wp.W * 16 - 3, Y(wp.Y + 1), Y(wp.Y + 5), lean / 2 });
            }
            else
            {
                foreach (int wx in new[] { 6, 10, 14 }) beams.Add(new[] { X(wx) + 3, X(wx) + 29, Y(1), Y(7), lean });
                beams.Add(new[] { X(26) + 3, X(26) + 29, Y(1), Y(4), lean / 2 });
            }
            Rectangle toilet = upper ? Rectangle.Empty : ToiletArea();
            Rectangle building = Building();
            int[] bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
            float shade = (float)(58.0 + 54.0 * night);   // strength of the blue shade away from lights (0 to 255)
            float toiletShade = shade + 50f;               // with the lights off the toilets are darker, but things stay visible
            const int steps = 5;
            int lw = W, lh = noStrip ? H + (16 - StripPixels) : H;
            int[] buf = new int[lw * lh];
            for (int y = 0; y < lh; y++)
                for (int x = 0; x < lw; x++)
                {
                    if (!building.Contains(x, y)) continue;               // the margin around the walls stays clear
                    float sum = 0f, r = 0f, g = 0f, b = 0f;
                    foreach (Emitter e in em)
                    {
                        if (e.Toilet && !toiletLit) continue;
                        float dx = (x - e.X) / e.Rx, dy = (y - e.Y) / e.Ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 >= 1f) continue;
                        float t = 1f - (float)Math.Sqrt(d2);
                        float f = t * t * (3f - 2f * t) * e.Strength;
                        sum += f; r += f * e.R; g += f * e.G; b += f * e.B;
                    }
                    foreach (int[] bm in beams)
                    {
                        if (y < bm[2] || y > bm[3]) continue;
                        double t = (y - bm[2]) / (double)(bm[3] - bm[2]);
                        int shift = (int)Math.Round(bm[4] * t);
                        if (x < bm[0] + shift || x > bm[1] + shift) continue;
                        float f = lift * (float)(1.0 - 0.3 * t);
                        sum += f; r += f * beamR; g += f * beamG; b += f * beamB;
                    }
                    float lit = Math.Min(1f, sum);
                    float th = (bayer[(y & 3) * 4 + (x & 3)] + 0.5f) / 16f;
                    float here = !toiletLit && toilet.Contains(x, y) ? toiletShade : shade;
                    float darkStep = here / steps;
                    int a = (int)(Math.Floor(here * (1f - lit) / darkStep + th) * darkStep);
                    if (a > (int)here) a = (int)here;
                    int tintAlpha = (int)(Math.Floor(lit * 4f + th) / 4f * 30f * 1.3f);   // how strongly the colour of the light shows
                    int outA = a, pr = navyR * a / 255, pg = navyG * a / 255, pb = navyB * a / 255;
                    if (sum > 0f && tintAlpha > 0)
                    {
                        float keep = (255 - a) / 255f;
                        pr += (int)(r / sum * tintAlpha / 255f * keep);
                        pg += (int)(g / sum * tintAlpha / 255f * keep);
                        pb += (int)(b / sum * tintAlpha / 255f * keep);
                        outA = a + (int)(tintAlpha * keep);
                    }
                    buf[y * lw + x] = (outA << 24) | (Math.Min(outA, pr) << 16) | (Math.Min(outA, pg) << 8) | Math.Min(outA, pb);
                }

            Bitmap bmp = new Bitmap(lw, lh, PixelFormat.Format32bppPArgb);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, lw, lh), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            Marshal.Copy(buf, 0, bd.Scan0, buf.Length);
            bmp.UnlockBits(bd);
            return bmp;
        }
    }
}
