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
        public static Sprite FigureSprite(CharacterLook look, PoseKind pose, int frame, int heading)
        {
            int n = Posing.Frames(pose);
            frame = ((frame % n) + n) % n;
            heading &= 7;
            string key = look.Key + "/" + (int)pose + "." + frame + "." + heading + "/" + (int)(Pal.Level * 50) + "." + (int)(Pal.Warmth * 50);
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
            else s = MakeFigure(FigureBuilder.Build(look, pose, frame), heading);
            figures[key] = s;
            return s;
        }

        public static void ForgetFigures()
        {
            foreach (Sprite s in figures.Values) s.Free();
            foreach (Sprite s in older.Values) s.Free();
            figures.Clear(); older.Clear();
        }

        static Sprite MakeFigure(Figure f, int heading)
        {
            RayScene scene = new RayScene();
            scene.Ring = FigureRing;
            scene.Xf = delegate(double u, double v, double z)
            {
                double i, j, up;
                Posing.ToWorld(heading, new P3(u, v, z), out i, out j, out up);
                return new[] { i, j, up };
            };
            Dictionary<long, RMat> paints = new Dictionary<long, RMat>();
            foreach (FigureSolid s in f.Solids)
            {
                long k = s.Rgb * 256L + s.Bias + 8;
                RMat m;
                if (!paints.TryGetValue(k, out m)) { m = RMat.Fix(s.Rgb); m.Bias = s.Bias; m.NoOutline = true; m.Soft = true; paints[k] = m; }
                double[] p = s.Points;
                if (s.Kind == SolidKind.Ball) scene.Sphere(m, p[0], p[1], p[2], s.R0, s.Under);
                else if (s.Kind == SolidKind.Hull) scene.Hull(m, p);
                else
                {
                    // a limb is a row of balls from one end to the other: round from every side, and thinner towards the far end
                    double len = new P3(p[3] - p[0], p[4] - p[1], p[5] - p[2]).Length;
                    int steps = Math.Max(2, (int)Math.Ceiling(len / (Math.Min(s.R0, s.R1) * 0.6)));
                    for (int n = 0; n <= steps; n++)
                    {
                        double t = (double)n / steps;
                        scene.Sphere(m, p[0] + (p[3] - p[0]) * t, p[1] + (p[4] - p[1]) * t, p[2] + (p[5] - p[2]) * t, s.R0 + (s.R1 - s.R0) * t);
                    }
                }
            }
            foreach (P3[] eye in f.Eyes)
            {
                double i, j, z;
                Posing.ToWorld(heading, eye[1], out i, out j, out z);
                if ((i + j + z) / Math.Sqrt(3) > 0.2) scene.Dot(Pal.Shift(FigureBuilder.EyeRgb), eye[0].U, eye[0].V, eye[0].Z);          // an eye that looks away is not seen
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
        public static void DrawFigure(Px p, CharacterLook look, PoseKind pose, int frame, int heading, int fx, int fy, bool shadow)
        {
            if (shadow) FigureShadow(p, look.Body, fx, fy);
            Sprite s = FigureSprite(look, pose, frame, heading);
            p.G.DrawImageUnscaled(s.Bmp, fx - s.Ax, fy - s.Ay);
        }
    }
}
