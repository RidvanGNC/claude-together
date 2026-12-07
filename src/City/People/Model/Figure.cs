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
        public bool Legs;                        // it hangs from the legs and stays where they are when the upper body is tipped
    }

    /// <summary>A figure ready to be drawn: its solids and the eyes (places with the way they look).</summary>
    sealed class Figure
    {
        public readonly List<FigureSolid> Solids = new List<FigureSolid>();
        public readonly List<P3[]> Eyes = new List<P3[]>();      // place and the way it looks
        public bool OnLegs;                                      // what is added now hangs from the legs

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
            s.Part = part; s.Rgb = rgb; s.Kind = kind; s.R0 = r0; s.R1 = r1; s.Points = points; s.Legs = OnLegs;
            Solids.Add(s);
            return s;
        }

        /// <summary>
        /// Tips everything from the solid and the eye numbered so, forward round a point (back when the angle is negative). A ball that was cut below
        /// stays cut below, a little nearer its middle.
        /// </summary>
        public void Tip(int fromSolid, int fromEye, P3 about, double degrees)
        {
            double a = degrees * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            Move(fromSolid, fromEye, delegate(double u, double v, double z)
            {
                double du = u - about.U, dz = z - about.Z;
                return new P3(about.U + du * c + dz * s, v, about.Z - du * s + dz * c);
            }, delegate(P3 g) { return new P3(g.U * c + g.Z * s, g.V, -g.U * s + g.Z * c); });
        }

        /// <summary>Turns everything from the solid and the eye numbered so, about the upright line through a point: to the right when the angle is positive.</summary>
        public void Swing(int fromSolid, int fromEye, P3 about, double degrees)
        {
            double a = degrees * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
            Move(fromSolid, fromEye, delegate(double u, double v, double z)
            {
                double du = u - about.U, dv = v - about.V;
                return new P3(about.U + du * c - dv * s, about.V + du * s + dv * c, z);
            }, delegate(P3 g) { return new P3(g.U * c - g.V * s, g.U * s + g.V * c, g.Z); });
        }

        void Move(int fromSolid, int fromEye, Func<double, double, double, P3> point, Func<P3, P3> way)
        {
            for (int k = fromSolid; k < Solids.Count; k++)
            {
                FigureSolid q = Solids[k];
                if (q.Legs) continue;
                double[] p = q.Points;
                double[] n = new double[p.Length];
                for (int i = 0; i + 2 < p.Length; i += 3) { P3 m = point(p[i], p[i + 1], p[i + 2]); n[i] = m.U; n[i + 1] = m.V; n[i + 2] = m.Z; }
                if (q.Kind == SolidKind.Ball && q.Under > -1e8) q.Under = n[2] + (q.Under - p[2]) * 0.35;
                q.Points = n;
            }
            for (int k = fromEye; k < Eyes.Count; k++)
                Eyes[k] = new[] { point(Eyes[k][0].U, Eyes[k][0].V, Eyes[k][0].Z), way(Eyes[k][1]) };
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
            f.OnLegs = true;
            if (!k.InWater) { Legs(f, b, k, look, d); Hips(f, b, k, look, d); }
            f.OnLegs = false;
            Trunk(f, b, k, look, d);
            Arms(f, b, k, look, d);
            bool onBack = k.Bend <= -60;
            int head = f.Solids.Count, eyes = f.Eyes.Count;
            HeadOf(f, b, k, look, d, onBack);
            WearHead(f, b, k, look);
            if (k.Turn != 0) f.Swing(head, eyes, k.Head, k.Turn);
            WearTop(f, b, k, look);
            if (!k.InWater)
            {
                f.OnLegs = true;
                WearBottom(f, b, k, look);
                WearShoes(f, b, k, look);
                f.OnLegs = false;
            }
            Extras(f, b, k, look, pose);
            if (pose == PoseKind.Carry) Burden(f, b, k);
            if (k.Bend != 0) f.Tip(0, 0, k.Pelvis, k.Bend);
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

        static void Hips(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            P3 pelvis = k.Pelvis, waist = pelvis + (k.Chest - pelvis) * 0.38;
            // when the upper body is tipped far, the hips are round; when it lies, they lie with it
            if (k.Bend > 30) f.Ball("hips", d.Seat >= 0 ? d.Seat : Under, pelvis + new P3(0.2, 0, 0.2), b.Hip * 0.92);
            else if (k.Bend <= -60) f.Slab("hips", d.Seat >= 0 ? d.Seat : Under, pelvis + new P3(0.6, 0, -b.Depth * 0.8), b.Hip * 0.9, b.Hip * 0.94, pelvis + new P3(-0.4, 0, b.Depth * 0.5), b.Hip * 0.9, b.Waist);
            else f.Slab("hips", d.Seat >= 0 ? d.Seat : Under, pelvis + new P3(0, 0, -0.55), b.Depth * 0.92, b.Hip * 0.94, waist, b.Depth, b.Waist);
        }

        static void Trunk(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d)
        {
            int skin = look.SkinColour;
            P3 pelvis = k.Pelvis, chest = k.Chest, waist = pelvis + (chest - pelvis) * 0.38;
            int body = d.Body >= 0 ? d.Body : skin;
            if (!k.InWater) f.Slab("trunk", body, waist, b.Depth, b.Waist, chest + new P3(0, 0, -0.5), b.Depth * 1.04, b.Shoulder);
            f.Slab("shoulders", body, chest + new P3(0, 0, -0.5), b.Depth * 1.04, b.Shoulder, chest + new P3(0, 0, 0.25), b.Depth * 0.75, b.Shoulder * 0.72);
            if (d.Body < 0 && look.Body == BodyKind.Woman && !k.InWater)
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

        static void HeadOf(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d, bool onBack)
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
            if (d.HidesHair) return;
            if (!onBack) { HairOf(f, b, h, look, d.CoversCrown); return; }
            if (look.Hair == HairStyle.None) return;
            // on the back the crown of the head points away from the feet and the face up: the hair lies behind and above the crown
            f.Ball("hair", look.HairRgb, h + new P3(r * 0.02, 0, r * 0.58), r * 0.98);
            if (look.Hair == HairStyle.Long || look.Hair == HairStyle.Ponytail || look.Hair == HairStyle.Bob) f.Ball("hair", look.HairRgb, h + new P3(-r * 0.55, 0, r * 0.95), r * 0.68);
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

        // what is no garment of the wardrobe: a scarf in the colour of a side, a pack on the back
        static void Extras(Figure f, BodyShape b, Skeleton k, CharacterLook look, PoseKind pose)
        {
            if (look.Scarf >= 0)
            {
                if (pose == PoseKind.Scarf)
                {
                    P3 l = k.Hand[0] + (k.Hand[0] - k.Elbow[0]) * 0.25, r = k.Hand[1] + (k.Hand[1] - k.Elbow[1]) * 0.25;
                    // held up between the hands and never before the face: short arms (a child) swing it over the head
                    P3 mid = (l + r) * 0.5;
                    double over = k.Head.Z + b.Head + 1.5;
                    if (mid.Z < over) mid = new P3(mid.U, mid.V, over);
                    P3 stripe = new P3(0.1, 0, 0.45);
                    f.Limb("scarf", look.Scarf, l, mid, 0.62, 0.62); f.Limb("scarf", look.Scarf, mid, r, 0.62, 0.62);
                    f.Limb("scarf", 0xF2F2EC, l + stripe, mid + stripe, 0.28, 0.28); f.Limb("scarf", 0xF2F2EC, mid + stripe, r + stripe, 0.28, 0.28);
                }
                else
                {
                    Band(f, b, k, "scarf", look.Scarf, 0.86, 0.75, 0.82);
                    OnTrunk(f, b, k, "scarf", look.Scarf, 1, 0.42, 0.9, b.Waist * 0.3, 0.38, 0.2);
                }
            }
            if (pose == PoseKind.Whistle) f.Ball("whistle", 0xF2C84A, k.Hand[0] + new P3(0.35, 0.35, 0.35), 0.48);
            if (pose == PoseKind.Scissors)
            {
                f.Limb("blade", 0xD4D8DE, k.Hand[1], k.Hand[1] + new P3(0.9, 0.12, 0.7), 0.16, 0.1); f.Limb("blade", 0xC0C4CA, k.Hand[1], k.Hand[1] + new P3(0.9, -0.12, 0.7), 0.16, 0.1);
                f.Limb("comb", 0x2A2A30, k.Hand[0], k.Hand[0] + new P3(0.7, 0, 0.1), 0.2, 0.2);
            }
            if (pose == PoseKind.Razor) f.Limb("blade", 0xE4E8EE, k.Hand[1], k.Hand[1] + new P3(0.8, 0, 0.3), 0.18, 0.12);
            if (pose == PoseKind.Stir)
            {
                f.Limb("spoon", 0x8A6A3A, k.Hand[1], k.Hand[1] + new P3(0.5, 0, -0.45), 0.12, 0.12);
                f.Limb("pan", 0x3A3C42, k.Hand[0] + new P3(0.1, 0, 0), k.Hand[0] + new P3(0.75, 0, 0), 0.6, 0.6);
            }
            if (pose == PoseKind.Towel) f.Limb("towel", 0xF4F4F0, k.Hand[0] + new P3(0.3, 0, 0), k.Hand[1] + new P3(0.3, 0, 0), 0.8, 0.8);
            if (look.Pack >= 0) f.Slab("pack", look.Pack, k.Pelvis + (k.Chest - k.Pelvis) * 0.42 + new P3(-b.Depth * 1.45, 0, 0), b.Depth * 0.55, b.Shoulder * 0.72, k.Chest + new P3(-b.Depth * 1.45, 0, -0.3), b.Depth * 0.5, b.Shoulder * 0.66);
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
