// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>The animals drawn from their bodies, like the people: turned to one of eight headings, drawn by the ray tracer of the city and kept as small pictures.</summary>
    static partial class WorldArt
    {
        const int AnimalRoom = 4000;                                // pictures of one generation
        static Dictionary<string, Sprite> beasts = new Dictionary<string, Sprite>(), olderBeasts = new Dictionary<string, Sprite>();

        /// <summary>The picture of an animal; the anchor is the ground below the middle of its body (the water line when it swims).</summary>
        public static Sprite AnimalSprite(AnimalLook look, AnimalPose pose, int frame, int heading)
        {
            if (pose == AnimalPose.Swim && !look.Spec.CanSwim) pose = AnimalPose.Stand;
            int n = AnimalMotion.Frames(pose);
            frame = ((frame % n) + n) % n;
            heading &= 7;
            string key = look.Key + "/" + (int)pose + "." + frame + "." + heading + "/" + (int)(Pal.Level * 50) + "." + (int)(Pal.Warmth * 50);
            Sprite s;
            if (beasts.TryGetValue(key, out s)) return s;
            if (beasts.Count >= AnimalRoom)
            {
                foreach (Sprite old in olderBeasts.Values) old.Free();
                olderBeasts = beasts;
                beasts = new Dictionary<string, Sprite>();
            }
            if (olderBeasts.TryGetValue(key, out s)) olderBeasts.Remove(key);
            else s = MakeAnimal(AnimalBuilder.Build(look, pose, frame), heading);
            beasts[key] = s;
            return s;
        }

        public static void ForgetAnimals()
        {
            foreach (Sprite s in beasts.Values) s.Free();
            foreach (Sprite s in olderBeasts.Values) s.Free();
            beasts.Clear(); olderBeasts.Clear();
        }

        static Sprite MakeAnimal(AnimalBody body, int heading)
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
            double water = body.Swimming ? 0 : -1e9;
            foreach (FigureSolid s in body.Figure.Solids)
            {
                long k = s.Rgb * 256L + s.Bias + 8;
                RMat m;
                if (!paints.TryGetValue(k, out m)) { m = RMat.Fix(s.Rgb); m.Bias = s.Bias; m.NoOutline = true; m.Soft = true; paints[k] = m; }
                double[] p = s.Points;
                double under = Math.Max(s.Under, water);
                if (s.Kind == SolidKind.Ball) scene.Sphere(m, p[0], p[1], p[2], s.R0, under);
                else
                {
                    double len = new P3(p[3] - p[0], p[4] - p[1], p[5] - p[2]).Length;
                    int steps = Math.Max(2, (int)Math.Ceiling(len / Math.Max(0.3, Math.Min(s.R0, s.R1) * 0.55)));
                    for (int n = 0; n <= steps; n++)
                    {
                        double t = (double)n / steps;
                        scene.Sphere(m, p[0] + (p[3] - p[0]) * t, p[1] + (p[4] - p[1]) * t, p[2] + (p[5] - p[2]) * t, s.R0 + (s.R1 - s.R0) * t, under);
                    }
                }
            }
            foreach (P3[] eye in body.Figure.Eyes)
            {
                double i, j, z;
                Posing.ToWorld(heading, eye[1], out i, out j, out z);
                if ((i + j + z) / Math.Sqrt(3) > 0.2) scene.Dot(Pal.Shift(FigureBuilder.EyeRgb), eye[0].U, eye[0].V, eye[0].Z);
            }
            return scene.Render(false);
        }

        /// <summary>The soft shadow under an animal that stands with the middle of its body at a point: an oval along it.</summary>
        public static void AnimalShadow(Px p, AnimalLook look, int heading, int fx, int fy)
        {
            AnimalSpec spec = look.Spec;
            double hl = (spec.Length / 2 + spec.Chest * 0.6) * look.Size, hw = (spec.Width + spec.Chest * 0.5) * look.Size;
            if (spec.Class == AnimalBodyClass.Crawler) { hl = spec.Length * 0.75 * look.Size; hw = spec.Width * 1.2 * look.Size; }
            PointF[] ring = new PointF[16];
            for (int n = 0; n < ring.Length; n++)
            {
                double a = n * 2 * Math.PI / ring.Length, i, j, z;
                Posing.ToWorld(heading, new P3(Math.Cos(a) * hl, Math.Sin(a) * hw, 0), out i, out j, out z);
                ring[n] = new PointF((float)(fx + i - j), (float)(fy + (i + j) / 2));
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(52, 0, 0, 0))) p.G.FillPolygon(b, ring);
        }

        /// <summary>Draws an animal with the ground below the middle of its body at (fx, fy).</summary>
        public static void DrawAnimal(Px p, AnimalLook look, AnimalPose pose, int frame, int heading, int fx, int fy, bool shadow)
        {
            if (shadow && !(pose == AnimalPose.Swim && look.Spec.CanSwim)) AnimalShadow(p, look, heading, fx, fy);
            Sprite s = AnimalSprite(look, pose, frame, heading);
            p.G.DrawImageUnscaled(s.Bmp, fx - s.Ax, fy - s.Ay);
        }
    }
}
