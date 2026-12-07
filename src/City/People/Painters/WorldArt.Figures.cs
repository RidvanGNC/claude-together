// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>The people drawn from their figures: the solids of a figure turned to its heading, drawn by the ray tracer of the city and kept as small pictures.</summary>
    static partial class WorldArt
    {
        const int FigureRing = unchecked((int)0x8C0E0C12);          // the soft line round a person
        const int FigureRoom = 5000;                                // pictures of one generation
        static Dictionary<string, Sprite> figures = new Dictionary<string, Sprite>(), older = new Dictionary<string, Sprite>();

        /// <summary>The picture of a person; the anchor is the ground between the feet.</summary>
        public static Sprite FigureSprite(CharacterLook look, PoseKind pose, int frame, int heading) { return FigureSprite(look, pose, frame, heading, 1); }

        /// <summary>The same, so many times larger (a home is drawn at a larger scale than the street).</summary>
        public static Sprite FigureSprite(CharacterLook look, PoseKind pose, int frame, int heading, int scale) { return FigureSprite(look, pose, frame, heading, scale, false); }

        /// <summary>The same; 'asleep' draws the eyes shut.</summary>
        public static Sprite FigureSprite(CharacterLook look, PoseKind pose, int frame, int heading, int scale, bool asleep)
        {
            int n = Posing.Frames(pose);
            frame = ((frame % n) + n) % n;
            heading &= 7;
            string key = look.Key + "/" + (int)pose + "." + frame + "." + heading + "x" + scale + "/" + (int)(Pal.Level * 50) + "." + (int)(Pal.Warmth * 50) + (asleep ? "z" : "");
            Sprite s;
            if (figures.TryGetValue(key, out s)) return s;
            if (figures.Count >= FigureRoom)
            {
                // the pictures nobody has asked for since the last time go; the others are taken over as they are asked for
                foreach (Sprite old in older.Values) old.Free();
                older = figures;
                figures = new Dictionary<string, Sprite>();
            }
            if (older.TryGetValue(key, out s)) older.Remove(key);
            else s = MakeFigure(FigureBuilder.Build(look, pose, frame), heading, scale, asleep ? LidColour(look.SkinColour, FigureBuilder.EyeRgb) : -1);
            figures[key] = s;
            return s;
        }

        public static void ForgetFigures()
        {
            foreach (Sprite s in figures.Values) s.Free();
            foreach (Sprite s in older.Values) s.Free();
            figures.Clear(); older.Clear();
        }

        // two fifths of the skin and three of the eye: the line of a shut eyelid
        static int LidColour(int a, int b)
        {
            int r = (((a >> 16) & 255) * 2 + ((b >> 16) & 255) * 3) / 5, g = (((a >> 8) & 255) * 2 + ((b >> 8) & 255) * 3) / 5, c = ((a & 255) * 2 + (b & 255) * 3) / 5;
            return (r << 16) | (g << 8) | c;
        }

        // lid: -1 for open eyes, else the colour of a shut eyelid
        static Sprite MakeFigure(Figure f, int heading, int k0, int lid)
        {
            RayScene scene = new RayScene();
            scene.Ring = FigureRing;
            scene.Xf = delegate(double u, double v, double z)
            {
                double i, j, up;
                Posing.ToWorld(heading, new P3(u, v, z), out i, out j, out up);
                return new[] { i * k0, j * k0, up * k0 };
            };
            Dictionary<long, RMat> paints = new Dictionary<long, RMat>();
            foreach (FigureSolid s in f.Solids)
            {
                long k = s.Rgb * 256L + s.Bias + 8;
                RMat m;
                if (!paints.TryGetValue(k, out m)) { m = RMat.Fix(s.Rgb); m.Bias = s.Bias; m.NoOutline = true; m.Soft = true; paints[k] = m; }
                double[] p = s.Points;
                if (s.Kind == SolidKind.Ball) scene.Sphere(m, p[0], p[1], p[2], s.R0 * k0, s.Under > -1e8 ? s.Under * k0 : s.Under);
                else if (s.Kind == SolidKind.Hull) scene.Hull(m, p);
                else
                {
                    // a limb is a row of balls from one end to the other: round from every side, and thinner towards the far end
                    double len = new P3(p[3] - p[0], p[4] - p[1], p[5] - p[2]).Length;
                    int steps = Math.Max(2, (int)Math.Ceiling(len / (Math.Min(s.R0, s.R1) * 0.6))) * (k0 > 1 ? 2 : 1);
                    for (int n = 0; n <= steps; n++)
                    {
                        double t = (double)n / steps;
                        scene.Sphere(m, p[0] + (p[3] - p[0]) * t, p[1] + (p[4] - p[1]) * t, p[2] + (p[5] - p[2]) * t, (s.R0 + (s.R1 - s.R0) * t) * k0);
                    }
                }
            }
            foreach (P3[] eye in f.Eyes)
            {
                double i, j, z;
                Posing.ToWorld(heading, eye[1], out i, out j, out z);
                if ((i + j + z) / Math.Sqrt(3) <= 0.2) continue;                                                                      // an eye that looks away is not seen
                if (lid >= 0)
                {
                    // shut: a short line across the face instead of the dot
                    for (int n = -1; n <= 1; n++) scene.Dot(Pal.Shift(lid), eye[0].U, eye[0].V + n * 0.6 / k0, eye[0].Z);
                    continue;
                }
                scene.Dot(Pal.Shift(FigureBuilder.EyeRgb), eye[0].U, eye[0].V, eye[0].Z);
                if (k0 > 1) scene.Dot(Pal.Shift(FigureBuilder.EyeRgb), eye[0].U, eye[0].V, eye[0].Z - 1.0 / k0);                     // two pixels tall when drawn large
            }
            return scene.Render(false);
        }

        /// <summary>The soft shadow under somebody who stands on the ground at a point.</summary>
        public static void FigureShadow(Px p, BodyKind body, int fx, int fy)
        {
            int w = body == BodyKind.Child ? 3 : 4;
            p.RA(fx - w + 2, fy - 2, w * 2 - 3, 1, 0x000000, 45);
            p.RA(fx - w, fy - 1, w * 2 + 1, 2, 0x000000, 55);
            p.RA(fx - w + 2, fy + 1, w * 2 - 3, 1, 0x000000, 45);
        }

        /// <summary>Draws a person with the ground between its feet at (fx, fy).</summary>
        public static void DrawFigure(Px p, CharacterLook look, PoseKind pose, int frame, int heading, int fx, int fy, bool shadow) { DrawFigure(p, look, pose, frame, heading, fx, fy, shadow, 1); }

        public static void DrawFigure(Px p, CharacterLook look, PoseKind pose, int frame, int heading, int fx, int fy, bool shadow, int scale) { DrawFigure(p, look, pose, frame, heading, fx, fy, shadow, scale, false); }

        public static void DrawFigure(Px p, CharacterLook look, PoseKind pose, int frame, int heading, int fx, int fy, bool shadow, int scale, bool asleep)
        {
            if (shadow && scale == 1) FigureShadow(p, look.Body, fx, fy);
            else if (shadow)
            {
                int w = (look.Body == BodyKind.Child ? 3 : 4) * scale;
                p.RA(fx - w + 3, fy - 3, w * 2 - 5, 2, 0x000000, 40);
                p.RA(fx - w, fy - 1, w * 2 + 1, 3, 0x000000, 50);
                p.RA(fx - w + 3, fy + 2, w * 2 - 5, 2, 0x000000, 40);
            }
            Sprite s = FigureSprite(look, pose, frame, heading, scale, asleep);
            p.G.DrawImageUnscaled(s.Bmp, fx - s.Ax, fy - s.Ay);
        }
    }
}
