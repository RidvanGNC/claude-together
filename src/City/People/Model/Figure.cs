// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    enum SolidKind { Ball, Limb, Hull }

    /// <summary>One piece of a figure in the frame of its body (pixels): a ball, a limb that thins from one end to the other, or the solid round some points.</summary>
    sealed class FigureSolid
    {
        public SolidKind Kind;
        public double[] Points;                  // u, v, z one after the other: the middle of a ball, the two ends of a limb, the corners of a hull
        public double R0, R1;                    // the radius of a ball, or at the two ends of a limb
        public double Under = -1e9;              // a ball is cut away below this height
        public int Rgb, Bias;
        public string Part;                      // what it is, for the tests and for those who dress the figure
    }

    /// <summary>A figure ready to be drawn: its solids and the eyes (places with the way they look).</summary>
    sealed class Figure
    {
        public readonly List<FigureSolid> Solids = new List<FigureSolid>();
        public readonly List<P3[]> Eyes = new List<P3[]>();      // place and the way it looks

        public FigureSolid Ball(string part, int rgb, P3 at, double r)
        {
            return Add(part, rgb, SolidKind.Ball, r, r, at.U, at.V, at.Z);
        }

        public FigureSolid Limb(string part, int rgb, P3 a, P3 b, double r0, double r1)
        {
            return Add(part, rgb, SolidKind.Limb, r0, r1, a.U, a.V, a.Z, b.U, b.V, b.Z);
        }

        public FigureSolid Hull(string part, int rgb, params double[] points)
        {
            return Add(part, rgb, SolidKind.Hull, 0, 0, points);
        }

        /// <summary>A rounded slab between two heights: an eight-cornered ring below and one above, each with its own half depth (u), half width (v) and middle.</summary>
        public FigureSolid Slab(string part, int rgb, P3 low, double du0, double dv0, P3 high, double du1, double dv1)
        {
            List<double> p = new List<double>();
            Ring(p, low, du0, dv0);
            Ring(p, high, du1, dv1);
            return Add(part, rgb, SolidKind.Hull, 0, 0, p.ToArray());
        }

        static void Ring(List<double> p, P3 c, double du, double dv)
        {
            const double cut = 0.55;
            double[][] corners = { new[] { 1, cut }, new[] { cut, 1 }, new[] { -cut, 1 }, new[] { -1, cut }, new[] { -1, -cut }, new[] { -cut, -1 }, new[] { cut, -1 }, new[] { 1, -cut } };
            foreach (double[] k in corners) { p.Add(c.U + k[0] * du); p.Add(c.V + k[1] * dv); p.Add(c.Z); }
        }

        FigureSolid Add(string part, int rgb, SolidKind kind, double r0, double r1, params double[] points)
        {
            FigureSolid s = new FigureSolid();
            s.Part = part; s.Rgb = rgb; s.Kind = kind; s.R0 = r0; s.R1 = r1; s.Points = points;
            Solids.Add(s);
            return s;
        }
    }

    /// <summary>Builds the figure of a person in a pose: the body from the joints, the face, the hair, and whatever the wardrobe puts on it.</summary>
    static partial class FigureBuilder
    {
        public const int Under = 0x9498A4;          // the grey under things of the mannequin
        public const int EyeRgb = 0x241C20;

        public static Figure Build(CharacterLook look, PoseKind pose, int frame)
        {
            BodyShape b = BodyShape.Of(look.Body);
            Skeleton k = Posing.Of(b, pose, frame);
            Figure f = new Figure();
            Dressing d = DressingOf(look);
            Legs(f, b, k, look, d);
            Trunk(f, b, k, look, d);
            Arms(f, b, k, look, d);
            HeadOf(f, b, k, look, d);
            Wear(f, b, k, look, d);
            if (pose == PoseKind.Carry) Burden(f, b, k);
            return f;
        }

        static void Legs(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            int skin = look.SkinColour;
            for (int s = 0; s < 2; s++)
            {
                f.Limb("thigh", d.Thigh >= 0 ? d.Thigh : skin, k.Hip[s], k.Knee[s], b.Leg * (d.Thigh >= 0 ? d.LegRoom : 1.0), b.Leg * 0.92 * (d.Thigh >= 0 ? d.LegRoom : 1.0));
                f.Limb("shin", d.Shin >= 0 ? d.Shin : skin, k.Knee[s], k.Ankle[s], b.Leg * 0.9 * (d.Shin >= 0 ? d.LegRoom : 1.0), b.Leg * 0.78 * (d.Shin >= 0 ? d.LegRoom : 1.0));
                P3 a = k.Ankle[s];
                double w = b.Leg * 0.95, low = a.Z - b.Foot;
                f.Slab("foot", d.Shoe >= 0 ? d.Shoe : skin, new P3(a.U + 0.35, a.V, low), b.Leg * 1.35, w, new P3(a.U + 0.15, a.V, low + b.Foot + 0.15), b.Leg, w * 0.85);
            }
        }

        static void Trunk(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            int skin = look.SkinColour;
            P3 pelvis = k.Pelvis, chest = k.Chest, waist = pelvis + (chest - pelvis) * 0.38;
            int hips = d.Seat >= 0 ? d.Seat : Under, body = d.Body >= 0 ? d.Body : skin;
            f.Slab("hips", hips, pelvis + new P3(0, 0, -0.55), b.Depth * 0.92, b.Hip * 0.94, waist, b.Depth, b.Waist);
            f.Slab("trunk", body, waist, b.Depth, b.Waist, chest + new P3(0, 0, -0.5), b.Depth * 1.04, b.Shoulder);
            f.Slab("shoulders", body, chest + new P3(0, 0, -0.5), b.Depth * 1.04, b.Shoulder, chest + new P3(0, 0, 0.25), b.Depth * 0.75, b.Shoulder * 0.72);
            if (d.Body < 0 && look.Body == BodyKind.Woman)
                f.Slab("band", Under, waist + (chest - waist) * 0.42, b.Depth * 1.09, b.Waist * 1.22, waist + (chest - waist) * 0.78, b.Depth * 1.12, b.Shoulder * 1.0);
        }

        static void Arms(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            int skin = look.SkinColour;
            for (int s = 0; s < 2; s++)
            {
                FigureSolid up = f.Limb("upperarm", d.UpperArm >= 0 ? d.UpperArm : skin, k.Shoulder[s], k.Elbow[s], b.Arm * 1.08, b.Arm * 0.95);
                FigureSolid fore = f.Limb("forearm", d.ForeArm >= 0 ? d.ForeArm : skin, k.Elbow[s], k.Hand[s], b.Arm * 0.92, b.Arm * 0.8);
                up.Bias = d.UpperArm >= 0 ? -1 : 0; fore.Bias = d.ForeArm >= 0 ? -1 : 0;         // a sleeve a tone darker than the body, so that the arm is seen
                f.Ball("hand", skin, k.Hand[s] + (k.Hand[s] - k.Elbow[s]) * 0.18, b.Arm * 0.92);
            }
        }

        static void HeadOf(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            int skin = look.SkinColour;
            P3 h = k.Head;
            double r = b.Head;
            f.Limb("neck", skin, k.Chest, h + new P3(0, 0, -r * 0.6), r * 0.34, r * 0.34);
            f.Ball("head", skin, h, r);
            for (int s = -1; s <= 1; s += 2)
            {
                P3 gaze = new P3(0.84, s * 0.43, -0.12);
                f.Eyes.Add(new[] { h + gaze * r, gaze });
            }
            if (!d.HidesHair) HairOf(f, b, h, look, d.CoversCrown);
        }

        // the hair: a cap that sits back on the head, so that the face stays free, and what hangs or is tied behind it
        static void HairOf(Figure f, BodyShape b, P3 h, CharacterLook look, bool covered)
        {
            if (look.Hair == HairStyle.None) return;
            int c = look.HairRgb;
            double r = b.Head;
            FigureSolid cap = f.Ball("hair", c, h + new P3(-r * 0.1, 0, r * 0.13), r * 1.01);
            cap.Under = h.Z + r * 0.38;
            FigureSolid back = f.Ball("hair", c, h + new P3(-r * 0.28, 0, r * 0.03), r * 0.94);
            back.Under = h.Z - r * (look.Hair == HairStyle.Short || look.Hair == HairStyle.Parted ? 0.25 : 0.55);
            HairStyle style = look.Hair;
            if (covered && (style == HairStyle.Parted || style == HairStyle.Curly || style == HairStyle.Bun)) return;       // under a hat nothing stands up
            switch (style)
            {
                case HairStyle.Parted:
                    f.Ball("hair", c, h + new P3(r * 0.3, -r * 0.34, r * 0.72), r * 0.42);
                    break;
                case HairStyle.Curly:
                    for (int n = 0; n < 7; n++)
                    {
                        double a = n * 0.9 - 2.7;
                        f.Ball("hair", c, h + new P3(-Math.Cos(a) * r * 0.55, Math.Sin(a) * r * 0.78, r * (0.55 + (n % 2) * 0.22)), r * 0.46);
                    }
                    break;
                case HairStyle.Bob:
                    f.Slab("hair", c, h + new P3(-r * 0.45, 0, -r * 0.72), r * 0.62, r * 1.08, h + new P3(-r * 0.3, 0, r * 0.4), r * 0.72, r * 1.06);
                    break;
                case HairStyle.Long:
                    f.Slab("hair", c, h + new P3(-r * 0.62, 0, -r * 1.75), r * 0.4, r * 0.9, h + new P3(-r * 0.35, 0, r * 0.35), r * 0.72, r * 1.06);
                    break;
                case HairStyle.Bun:
                    f.Ball("hair", c, h + new P3(-r * 0.85, 0, r * 0.74), r * 0.52);
                    break;
                case HairStyle.Ponytail:
                    f.Ball("hair", c, h + new P3(-r * 1.05, 0, r * 0.3), r * 0.36);
                    f.Limb("hair", c, h + new P3(-r * 1.1, 0, r * 0.2), h + new P3(-r * 1.35, 0, -r * 1.2), r * 0.38, r * 0.22);
                    break;
                case HairStyle.Pigtails:
                    for (int s = -1; s <= 1; s += 2)
                    {
                        f.Ball("hair", c, h + new P3(-r * 0.35, s * r * 0.98, r * 0.1), r * 0.3);
                        f.Limb("hair", c, h + new P3(-r * 0.4, s * r * 1.05, 0), h + new P3(-r * 0.45, s * r * 1.15, -r * 0.85), r * 0.28, r * 0.16);
                    }
                    break;
            }
        }

        // the box somebody carries in both hands
        static void Burden(Figure f, BodyShape b, Skeleton k)
        {
            double w = b.Shoulder * 0.8, h = b.Torso * 0.22, deep = b.Depth * 0.75;
            P3 m = (k.Hand[0] + k.Hand[1]) * 0.5 + new P3(deep * 0.75, 0, -0.25);
            f.Slab("burden", 0x9C6A34, m + new P3(0, 0, -h), deep, w, m + new P3(0, 0, h), deep, w);
            f.Slab("burden", 0xE0C48C, m + new P3(0, 0, h), deep * 1.02, w * 0.28, m + new P3(0, 0, h + 0.25), deep * 1.02, w * 0.28);
        }
    }
}
