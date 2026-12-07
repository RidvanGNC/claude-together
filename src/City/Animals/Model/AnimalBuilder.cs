// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The bodies of the animals in every pose, frame by frame: balls and limbs in the body's frame (u forward, v to its right, z up). A leg is two bones that never change their
    // length; a foot that bears weight is on the ground. Pure logic.

    /// <summary>One leg at a moment: its three joints and whether its foot is on the ground.</summary>
    sealed class AnimalLeg
    {
        public P3 Hip, Knee, Foot;
        public bool Down;
        public double Upper, Lower;
    }

    sealed class AnimalBody
    {
        public readonly Figure Figure = new Figure();
        public readonly List<AnimalLeg> Legs = new List<AnimalLeg>();
        public P3 Head;                              // the middle of the head
        public bool Swimming;                        // only what is above z = 0 is to be seen
    }

    static class AnimalBuilder
    {
        const double Deg = Math.PI / 180;

        // everything a build needs, scaled to the animal
        sealed class Make
        {
            public AnimalLook L;
            public AnimalSpec S;
            public AnimalPose Pose;
            public int Frame;
            public double T, Wave;                   // how far through the loop, and its sine
            public double K;                         // scale
            public double Chest, Rump, Width, L1, L2, Reach, Neck, Head, Half;
            public int Coat, Dark, Belly, Accent;
            public AnimalBody B = new AnimalBody();
            public Figure F { get { return B.Figure; } }
        }

        public static AnimalBody Build(AnimalLook look, AnimalPose pose, int frame)
        {
            AnimalSpec s = look.Spec;
            if (pose == AnimalPose.Swim && !s.CanSwim) pose = AnimalPose.Stand;
            int n = AnimalMotion.Frames(pose);
            frame = ((frame % n) + n) % n;
            Make m = new Make();
            m.L = look; m.S = s; m.Pose = pose; m.Frame = frame;
            m.T = (double)frame / n; m.Wave = Math.Sin(m.T * 2 * Math.PI);
            double k = look.Size;
            m.K = k;
            // the young have larger heads and shorter necks for their size
            m.Chest = s.Chest * k; m.Rump = s.Rump * k; m.Width = s.Width * k; m.L1 = s.Upper * k; m.L2 = s.Lower * k; m.Reach = m.L1 + m.L2;
            m.Neck = s.Neck * k * (look.Young ? 0.8 : 1); m.Head = s.Head * k * (look.Young ? 1.25 : 1); m.Half = s.Length * k / 2;
            m.Coat = look.Tint(s.Coat); m.Dark = look.Tint(s.Dark); m.Belly = look.Tint(s.Belly); m.Accent = s.Accent;
            m.B.Swimming = pose == AnimalPose.Swim;

            switch (s.Class)
            {
                case AnimalBodyClass.Penguin: Penguin(m); break;
                case AnimalBodyClass.Wader: Flamingo(m); break;
                case AnimalBodyClass.Crawler: Crocodile(m); break;
                case AnimalBodyClass.Shell: Tortoise(m); break;
                default: FourLegs(m); break;
            }
            return m.B;
        }

        // ---------- legs ----------

        // the knee of two bones from the hip to the foot, bent towards `pole`; the foot is drawn in if it is out of reach, so the bones keep their length
        static AnimalLeg Solve(P3 hip, P3 foot, double l1, double l2, P3 pole)
        {
            P3 way = foot - hip;
            double d = way.Length;
            double most = l1 + l2 - 0.001, least = Math.Abs(l1 - l2) + 0.05;
            if (d < 1e-6) { way = new P3(0, 0, -1); d = 1; }
            P3 e = way * (1 / d);
            if (d > most) { d = most; foot = hip + e * d; }
            if (d < least) { d = least; foot = hip + e * d; }
            double a = (l1 * l1 - l2 * l2 + d * d) / (2 * d), b = Math.Sqrt(Math.Max(0, l1 * l1 - a * a));
            double along = pole.U * e.U + pole.V * e.V + pole.Z * e.Z;
            P3 side = pole - e * along;
            double len = side.Length;
            if (len < 1e-6) { side = new P3(-e.Z, 0, e.U); len = side.Length; if (len < 1e-6) { side = new P3(1, 0, 0); len = 1; } }
            AnimalLeg g = new AnimalLeg();
            g.Hip = hip; g.Foot = foot; g.Upper = l1; g.Lower = l2;
            g.Knee = hip + e * a + side * (b / len);
            return g;
        }

        // where a foot is in its round: on the ground going back for the share `duty`, then lifted and swung forward
        static void Step(double p, double duty, double half, double lift, out double u, out double z, out bool down)
        {
            if (p < duty) { u = half - 2 * half * (p / duty); z = 0; down = true; return; }
            double q = (p - duty) / (1 - duty);
            u = -half + 2 * half * (q * q * (3 - 2 * q));
            z = lift * Math.Sin(q * Math.PI);
            down = false;
        }

        // the four legs: 0 left hind, 1 left fore, 2 right hind, 3 right fore
        static readonly double[] walkPhase = { 0, 0.25, 0.5, 0.75 }, pacePhase = { 0, 0.12, 0.5, 0.62 }, trotPhase = { 0, 0.5, 0.5, 0 };

        static double LegRadius(Make m)
        {
            switch (m.S.Class)
            {
                case AnimalBodyClass.Big: return m.Chest * 0.34;
                case AnimalBodyClass.Cat: return m.Chest * 0.34;
                case AnimalBodyClass.LongNeck: return m.Chest * 0.22;
                case AnimalBodyClass.Primate: return m.Chest * 0.36;
                default: return m.Chest * 0.24;
            }
        }

        static void DrawLeg(Make m, AnimalLeg g, double r, int upper, int lower, int foot, bool striped)
        {
            P3 end = g.Foot + new P3(0, 0, r * 0.6);
            m.F.Limb("leg", upper, g.Hip, g.Knee, r * 1.15, r * 0.82);
            if (striped)
            {
                for (int k = 0; k < 4; k++)
                {
                    P3 a = g.Knee + (end - g.Knee) * (k / 4.0), b = g.Knee + (end - g.Knee) * ((k + 1) / 4.0);
                    m.F.Limb("shank", k % 2 == 0 ? lower : m.Dark, a, b, r * 0.72, r * 0.66);
                }
            }
            else m.F.Limb("shank", lower, g.Knee, end, r * 0.8, r * 0.66);
            m.F.Ball("foot", foot, g.Foot + new P3(r * 0.2, 0, r * 0.72), r * 0.74);
            m.B.Legs.Add(g);
        }

        // ---------- the ones that go on four legs ----------

        static void FourLegs(Make m)
        {
            AnimalBodyClass cls = m.S.Class;
            AnimalKind kind = m.S.Kind;
            AnimalPose pose = m.Pose;
            bool upright = pose == AnimalPose.Sit && (cls == AnimalBodyClass.Primate || kind == AnimalKind.Bear) || cls == AnimalBodyClass.Primate && (pose == AnimalPose.Eat);
            bool lying = pose == AnimalPose.Sleep || pose == AnimalPose.Sit && (cls == AnimalBodyClass.Hoofed || cls == AnimalBodyClass.LongNeck || cls == AnimalBodyClass.Big);
            bool sitting = pose == AnimalPose.Sit && !lying && !upright;
            bool moving = pose == AnimalPose.Walk || pose == AnimalPose.Run;
            double bob = !moving ? 0 : m.Reach * (pose == AnimalPose.Walk ? 0.012 : 0.03) * (1 - Math.Cos(m.T * 4 * Math.PI));
            double hz = m.Reach * 0.92 - bob;                          // how high the hips are
            double uF = m.Half, uR = -m.Half;
            P3 front = new P3(uF, 0, hz + m.Chest * 0.18), rear = new P3(uR, 0, hz + m.Rump * 0.18);
            if (pose == AnimalPose.Swim) { front = new P3(uF, 0, m.Chest * 0.1); rear = new P3(uR, 0, -m.Rump * 0.15); }
            else if (lying)
            {
                double breathe = pose == AnimalPose.Sleep && m.Frame == 1 ? 0.35 : 0;
                front = new P3(uF, 0, m.Chest * 0.98 + breathe); rear = new P3(uR, 0, m.Rump * 0.98 + breathe);
            }
            else if (upright)
            {
                rear = new P3(uR * 0.35, 0, m.Rump * 1.0);
                front = new P3(uR * 0.35 + m.Half * 0.35, 0, m.Rump * 1.0 + m.Half * 1.45);
            }
            else if (sitting) rear = new P3(uR * 0.75, 0, m.Rump * 0.95);
            // a giraffe's back falls from the shoulders to the hips
            if (kind == AnimalKind.Giraffe && pose != AnimalPose.Swim && !lying && !sitting) front = front + new P3(0, 0, m.Chest * 0.55);
            // an animal that drinks low spreads or bends its forelegs
            if (pose == AnimalPose.Drink && cls == AnimalBodyClass.LongNeck) front = new P3(uF, 0, hz * 0.72 + m.Chest * 0.18);

            Torso(m, rear, front);

            // legs
            double r = LegRadius(m), w = m.Width;
            double duty = pose == AnimalPose.Run ? 0.45 : 0.7, half = m.Reach * (pose == AnimalPose.Run ? 0.32 : 0.24), lift = m.Reach * (pose == AnimalPose.Run ? 0.28 : 0.14);
            double[] phase = pose == AnimalPose.Run ? trotPhase : (kind == AnimalKind.Giraffe || kind == AnimalKind.Camel ? pacePhase : walkPhase);
            bool zebra = kind == AnimalKind.Zebra;
            for (int leg = 0; leg < 4 && pose != AnimalPose.Swim; leg++)
            {
                bool fore = leg % 2 == 1;
                double side = leg < 2 ? -1 : 1, u = fore ? uF * 0.84 : uR * 0.84;
                P3 body = fore ? front : rear;
                double pole = cls == AnimalBodyClass.Big ? 1 : cls == AnimalBodyClass.Cat ? -1 : cls == AnimalBodyClass.Primate ? (fore ? -1 : 1) : (fore ? 1 : -1);
                P3 hip = new P3(u, side * w, body.Z - (fore ? m.Chest : m.Rump) * 0.18);
                P3 foot; bool down = true; P3 bend = new P3(pole, 0, 0);
                if (lying)
                {
                    hip = new P3(u, side * w, (fore ? m.Chest : m.Rump) * 0.5);
                    if (cls == AnimalBodyClass.Cat || cls == AnimalBodyClass.Primate)
                    {
                        // the forelegs lie out in front, the hind legs beside the body
                        double far = Math.Sqrt(Math.Max(1, m.Reach * m.Reach * 0.9 - hip.Z * hip.Z));
                        foot = new P3(u + (fore ? far : m.Reach * 0.55), side * w * (fore ? 1.05 : 1.25), 0);
                        bend = new P3(0, side * 0.5, 1);
                    }
                    else
                    {
                        // the others fold their legs under them, knees to the front
                        foot = new P3(u + m.Reach * 0.1, side * w * 1.15, 0);
                        bend = new P3(1, 0, 0);
                    }
                }
                else if (upright)
                {
                    if (!fore)
                    {
                        hip = new P3(rear.U + 0.3 * m.K, side * w, Math.Max(r, rear.Z - m.Rump * 0.5));
                        foot = new P3(hip.U + m.Reach * 0.62, side * w * 1.5, 0);
                        bend = new P3(0, side * 0.4, 1);
                    }
                    else
                    {
                        hip = new P3(front.U, side * (w + 0.2), front.Z);
                        // eating, the hands go up to the mouth and down again
                        double up = pose == AnimalPose.Eat && m.Frame % 4 >= 2 ? 1 : 0;
                        foot = up > 0 ? new P3(front.U + m.Reach * 0.45, side * w * 0.35, front.Z + m.Head * 0.7) : new P3(front.U + m.Reach * 0.4, side * w * 0.8, front.Z - m.Reach * 0.6);
                        bend = new P3(-0.4, side, -0.4);
                        down = false;
                    }
                }
                else if (sitting && !fore)
                {
                    hip = new P3(rear.U, side * (w + 0.4), rear.Z * 0.8);
                    foot = new P3(rear.U + m.Reach * 0.55, side * (w + 0.8), 0);
                    bend = new P3(0, side * 0.3, 1);
                }
                else
                {
                    double fu = 0, fz = 0;
                    if (moving) Step((m.T + phase[leg]) % 1.0, duty, half, lift, out fu, out fz, out down);
                    foot = new P3(u + fu, side * w * (pose == AnimalPose.Drink && cls == AnimalBodyClass.LongNeck && fore ? 2.3 : 1), fz);
                    hip = new P3(hip.U, hip.V, Math.Min(hip.Z, hz));             // high shoulders do not lift the feet off the ground
                }
                AnimalLeg g = Solve(hip, foot, m.L1, m.L2, bend);
                g.Down = down;
                int paw = cls == AnimalBodyClass.Hoofed || cls == AnimalBodyClass.LongNeck ? m.Accent : m.Dark;
                if (kind == AnimalKind.Lion || kind == AnimalKind.Tiger) paw = m.Coat;
                DrawLeg(m, g, r, m.Coat, kind == AnimalKind.Giraffe ? m.Belly : m.Coat, paw, zebra);
            }

            // neck and head
            P3 root = new P3(front.U + m.Chest * (kind == AnimalKind.Elephant ? 0.55 : 0.4), 0, front.Z + m.Chest * (kind == AnimalKind.Elephant ? 0.42 : cls == AnimalBodyClass.Big ? 0.12 : 0.42));
            if (upright) root = front + new P3(m.Chest * 0.25, 0, m.Chest * 0.65);
            double angle = cls == AnimalBodyClass.LongNeck ? 62 : cls == AnimalBodyClass.Hoofed ? 50 : cls == AnimalBodyClass.Primate ? 55 : cls == AnimalBodyClass.Cat ? 26 : kind == AnimalKind.Elephant ? 18 : 4;
            if (kind == AnimalKind.Camel) angle = 42;
            if (pose == AnimalPose.Run) angle *= 0.72;
            if (pose == AnimalPose.Walk) angle += 3 * Math.Sin(m.T * 4 * Math.PI);
            if (pose == AnimalPose.Stand && m.Frame == 1) angle += 4;
            if (pose == AnimalPose.Swim) angle = Math.Max(angle, 24);
            if (upright) angle = 78;
            P3 mid, head;
            double bite = m.Frame % 4 < 2 ? 1 : 0.82;                    // down for a mouthful, then a little up to chew
            if ((pose == AnimalPose.Eat || pose == AnimalPose.Drink) && !upright && cls != AnimalBodyClass.Big)
            {
                if (cls == AnimalBodyClass.LongNeck && pose == AnimalPose.Eat) Bend(root, root + new P3(Math.Cos((70 + 6 * m.Wave) * Deg) * m.Neck, 0, Math.Sin((70 + 6 * m.Wave) * Deg) * m.Neck), m.Neck / 2, new P3(-1, 0, 0), out mid, out head);
                else
                {
                    double low = m.Head * 0.95 + (1 - bite) * m.Neck * 0.6;
                    Bend(root, new P3(root.U + m.Neck * 0.75 + m.Head * 0.6, 0, low), m.Neck / 2, new P3(1, 0, 0.4), out mid, out head);
                }
            }
            else if (pose == AnimalPose.Sleep) Bend(root, new P3(root.U + m.Neck * 0.85, 0, m.Head * 0.9), m.Neck / 2, new P3(0, 0, 1), out mid, out head);
            else
            {
                P3 e = new P3(Math.Cos(angle * Deg), 0, Math.Sin(angle * Deg));
                mid = root + e * (m.Neck / 2);
                head = mid + e * (m.Neck / 2);
            }
            double thick = cls == AnimalBodyClass.LongNeck ? m.Chest * 0.34 : cls == AnimalBodyClass.Big ? m.Chest * 0.66 : cls == AnimalBodyClass.Primate ? m.Chest * 0.45 : m.Chest * 0.52;
            if (kind == AnimalKind.Zebra)
            {
                Striped(m, "neck", root, mid, thick, thick * 0.78, 3);
                Striped(m, "neck", mid, head, thick * 0.78, m.Head * 0.7, 3);
            }
            else
            {
                m.F.Limb("neck", m.Coat, root, mid, thick, thick * 0.78);
                m.F.Limb("neck", m.Coat, mid, head, thick * 0.78, m.Head * 0.72);
            }
            Head(m, root, mid, head);
            Tail(m, rear);
            Extras(m, rear, front, root, mid, head);
        }

        // two equal bones from `root` towards `target`
        static void Bend(P3 root, P3 target, double bone, P3 pole, out P3 mid, out P3 end)
        {
            AnimalLeg g = Solve(root, target, bone, bone, pole);
            mid = g.Knee; end = g.Foot;
        }

        static void Striped(Make m, string part, P3 a, P3 b, double r0, double r1, int bands)
        {
            for (int k = 0; k < bands * 2; k++)
            {
                double t0 = k / (bands * 2.0), t1 = (k + 1) / (bands * 2.0);
                m.F.Limb(part, k % 2 == 0 ? m.Coat : m.Dark, a + (b - a) * t0, a + (b - a) * t1, r0 + (r1 - r0) * t0, r0 + (r1 - r0) * t1);
            }
        }

        static void Torso(Make m, P3 rear, P3 front)
        {
            AnimalKind kind = m.S.Kind;
            if (kind == AnimalKind.Zebra || kind == AnimalKind.Tiger)
            {
                int bands = 11;
                for (int k = 0; k < bands; k++)
                {
                    double t0 = k / (double)bands, t1 = (k + 1) / (double)bands;
                    // a tiger's stripes are thinner than the orange between them
                    int colour = k % 2 == 0 ? m.Coat : m.Dark;
                    double a = t0, b = t1;
                    if (kind == AnimalKind.Tiger && k % 2 == 1) { a = t0 + 0.02; b = t1 - 0.02; m.F.Limb("body", m.Coat, rear + (front - rear) * t0, rear + (front - rear) * t1, Radius(m, t0) * 0.98, Radius(m, t1) * 0.98); }
                    m.F.Limb("body", colour, rear + (front - rear) * a, rear + (front - rear) * b, Radius(m, a), Radius(m, b));
                }
            }
            else m.F.Limb("body", m.Coat, rear, front, m.Rump, m.Chest);
            // the paler belly
            m.F.Limb("belly", m.Belly, rear + new P3(m.Rump * 0.3, 0, -m.Rump * 0.34), front + new P3(-m.Chest * 0.3, 0, -m.Chest * 0.34), m.Rump * 0.72, m.Chest * 0.72);
        }

        static double Radius(Make m, double t) { return m.Rump + (m.Chest - m.Rump) * t; }

        static void Head(Make m, P3 root, P3 mid, P3 head)
        {
            AnimalKind kind = m.S.Kind;
            Figure f = m.F;
            double h = m.Head;
            m.B.Head = head;
            f.Ball("head", m.Coat, head, h);
            double droop = m.Pose == AnimalPose.Eat || m.Pose == AnimalPose.Drink ? 0.7 : 0.25;
            switch (kind)
            {
                case AnimalKind.Elephant:
                    {
                        // the trunk: six bones of one length, hanging, or feeling for food and bringing it to the mouth
                        double bone = m.S.Neck * m.K * 0.82;
                        double[] hang = { -52, -78, -90, -92, -86, -66 };
                        double[] reach = { -56, -80, -92, -96, -84, -50 };
                        double[] toMouth = { -48, -84, -112, -152, -196, -232 };
                        double[] up = { -20, 8, 34, 58, 74, 80 };
                        double[] a = m.Pose == AnimalPose.Swim ? up : m.Pose == AnimalPose.Eat || m.Pose == AnimalPose.Drink ? (m.Frame % 4 < 2 ? reach : toMouth) : hang;
                        P3 p = head + new P3(h * 0.72, 0, -h * 0.15);
                        for (int k = 0; k < 6; k++)
                        {
                            double sway = m.Pose == AnimalPose.Stand ? (m.Frame == 1 ? 7 : -3) * k / 5.0 : m.Pose == AnimalPose.Walk ? 8 * m.Wave * k / 5.0 : 0;
                            P3 q = p + new P3(Math.Cos((a[k] + sway) * Deg) * bone * 0.62, 0, Math.Sin((a[k] + sway) * Deg) * bone * 0.62);
                            if (q.Z < 0.8) q = new P3(q.U + (0.8 - q.Z), q.V, 0.8);
                            f.Limb("trunk", m.Coat, p, q, h * (0.42 - k * 0.045), h * (0.375 - k * 0.045));
                            p = q;
                        }
                        // the great ears, flapping now and then
                        double flap = m.Pose == AnimalPose.Stand && m.Frame == 1 || m.Pose == AnimalPose.Walk && m.Frame % 4 == 0 ? 1.4 * m.K : 0;
                        foreach (double s in new[] { -1.0, 1.0 })
                        {
                            P3 at = head + new P3(-h * 0.55, s * (h * 0.92 + flap), h * 0.05);
                            f.Limb("ear", m.Dark, at + new P3(0, 0, h * 0.35), at + new P3(-h * 0.15, s * h * 0.1, -h * 0.55), h * 0.52, h * 0.38);
                            f.Limb("tusk", m.Accent, head + new P3(h * 0.7, s * h * 0.42, -h * 0.55), head + new P3(h * 1.45, s * h * 0.55, -h * (m.L.Young ? 0.75 : 1.15)), h * 0.13, h * 0.07);
                        }
                        break;
                    }
                case AnimalKind.Hippo:
                    {
                        bool yawn = m.Pose == AnimalPose.Stand && m.Frame == 1 && m.L.Seed % 3 == 0;
                        P3 nose = head + new P3(h * 1.05, 0, -h * droop);
                        f.Limb("snout", m.Coat, head + new P3(h * 0.3, 0, -h * 0.2), nose + new P3(0, 0, yawn ? h * 0.5 : 0), h * 0.72, h * 0.66);
                        if (yawn) { f.Limb("jaw", m.Accent, head + new P3(h * 0.3, 0, -h * 0.55), nose + new P3(0, 0, -h * 0.55), h * 0.5, h * 0.42); }
                        foreach (double s in new[] { -1.0, 1.0 })
                        {
                            f.Ball("nostril", m.Dark, nose + new P3(h * 0.3, s * h * 0.34, h * 0.5), h * 0.17);
                            f.Ball("ear", m.Dark, head + new P3(-h * 0.45, s * h * 0.62, h * 0.82), h * 0.22);
                        }
                        break;
                    }
                case AnimalKind.Giraffe:
                case AnimalKind.Zebra:
                case AnimalKind.Deer:
                case AnimalKind.Camel:
                    {
                        P3 nose = head + new P3(h * 1.45, 0, -h * (droop + 0.35));
                        f.Limb("snout", kind == AnimalKind.Zebra ? m.Dark : m.Coat, head, nose, h * 0.74, h * 0.46);
                        f.Ball("nose", m.Accent, nose + new P3(h * 0.12, 0, 0), h * 0.4);
                        foreach (double s in new[] { -1.0, 1.0 })
                        {
                            double flick = m.Pose == AnimalPose.Stand && m.Frame == 1 ? h * 0.25 : 0;
                            f.Limb("ear", m.Coat, head + new P3(-h * 0.25, s * h * 0.6, h * 0.6), head + new P3(-h * 0.55 - flick, s * h * 1.05, h * 1.3), h * 0.28, h * 0.12);
                        }
                        break;
                    }
                case AnimalKind.Monkey:
                    {
                        f.Ball("face", m.Accent, head + new P3(h * 0.42, 0, -h * 0.08), h * 0.74);
                        f.Ball("muzzle", m.Belly, head + new P3(h * 0.9, 0, -h * 0.35), h * 0.42);
                        foreach (double s in new[] { -1.0, 1.0 }) f.Ball("ear", m.Accent, head + new P3(-h * 0.1, s * h * 1.05, 0), h * 0.34);
                        break;
                    }
                default:
                    {
                        // cats and the bear
                        bool bear = kind == AnimalKind.Bear;
                        P3 nose = head + new P3(h * (bear ? 1.15 : 0.85), 0, -h * (droop + 0.05));
                        f.Limb("snout", bear ? m.Belly : m.Coat, head + new P3(h * 0.3, 0, -h * 0.12), nose, h * 0.55, h * 0.42);
                        if (!bear) f.Ball("muzzle", m.Belly, nose + new P3(-h * 0.1, 0, -h * 0.16), h * 0.42);
                        f.Ball("nose", m.Accent, nose + new P3(h * 0.38, 0, h * 0.12), h * 0.18);
                        foreach (double s in new[] { -1.0, 1.0 }) f.Ball("ear", kind == AnimalKind.Tiger ? m.Dark : m.Coat, head + new P3(-h * 0.2, s * h * 0.7, h * 0.78), h * (bear ? 0.34 : 0.3));
                        if (kind == AnimalKind.Tiger)
                            foreach (double s in new[] { -1.0, 1.0 })
                            {
                                f.Ball("cheek", m.Belly, head + new P3(h * 0.35, s * h * 0.62, -h * 0.3), h * 0.45);
                                f.Limb("stripe", m.Dark, head + new P3(h * 0.5, s * h * 0.35, h * 0.82), head + new P3(-h * 0.2, s * h * 0.2, h * 1.0), h * 0.12, h * 0.1);
                            }
                        break;
                    }
            }
            if (m.Pose != AnimalPose.Sleep)
            {
                double eye = kind == AnimalKind.Monkey ? 1.12 : 0.86;
                foreach (double s in new[] { -1.0, 1.0 }) f.Eyes.Add(new[] { head + new P3(h * eye * 0.84, s * h * 0.5, h * 0.3), new P3(1, s * 0.8, 0) });
            }
        }

        static void Tail(Make m, P3 rear)
        {
            AnimalKind kind = m.S.Kind;
            Figure f = m.F;
            double r = m.Rump, k = m.K;
            P3 root = rear + new P3(-r * 0.86, 0, r * 0.34);
            double swish = m.Pose == AnimalPose.Walk || m.Pose == AnimalPose.Run ? m.Wave * 1.2 * k : m.Frame % 2 == 1 ? 1.1 * k : -0.4 * k;
            double low = Math.Max(0.6, root.Z - r * 1.5);
            switch (kind)
            {
                case AnimalKind.Monkey:
                    {
                        P3 a = root + new P3(-r * 1.2, swish * 0.4, r * 0.2), b = a + new P3(-r * 0.5, swish * 0.5, r * 1.5), c = b + new P3(r * 0.9, 0, r * 0.5);
                        f.Limb("tail", m.Coat, root, a, 0.55 * k, 0.5 * k); f.Limb("tail", m.Coat, a, b, 0.5 * k, 0.45 * k); f.Limb("tail", m.Coat, b, c, 0.45 * k, 0.4 * k);
                        break;
                    }
                case AnimalKind.Bear: f.Ball("tail", m.Coat, root, r * 0.22); break;
                case AnimalKind.Deer: f.Limb("tail", m.Belly, root, root + new P3(-r * 0.35, 0, -r * 0.25), r * 0.22, r * 0.18); break;
                case AnimalKind.Hippo: f.Limb("tail", m.Dark, root, root + new P3(-r * 0.2, swish * 0.3, -r * 0.5), r * 0.14, r * 0.1); break;
                case AnimalKind.Lion:
                case AnimalKind.Tiger:
                    {
                        P3 a = root + new P3(-r * 1.0, swish * 0.5, -r * 0.7), b = a + new P3(-r * 1.2, swish, -r * 0.2);
                        if (a.Z < 0.8) a = new P3(a.U, a.V, 0.8);
                        if (b.Z < 0.8) b = new P3(b.U, b.V, 0.8);
                        if (kind == AnimalKind.Tiger) { Striped(m, "tail", root, a, r * 0.2, r * 0.17, 3); Striped(m, "tail", a, b, r * 0.17, r * 0.15, 3); }
                        else
                        {
                            f.Limb("tail", m.Coat, root, a, r * 0.18, r * 0.14); f.Limb("tail", m.Coat, a, b, r * 0.14, r * 0.12);
                            f.Ball("tuft", m.Dark, b + new P3(-0.3 * k, 0, 0.2 * k), r * 0.28);
                        }
                        break;
                    }
                default:
                    {
                        P3 end = new P3(root.U - r * 0.35, swish, low);
                        f.Limb("tail", kind == AnimalKind.Zebra ? m.Coat : m.Dark, root, end, r * 0.14, r * 0.1);
                        f.Ball("tuft", kind == AnimalKind.Zebra || kind == AnimalKind.Elephant ? m.Dark : m.Accent, new P3(end.U, end.V, Math.Max(r * 0.26, end.Z - r * 0.2)), r * 0.24);
                        break;
                    }
            }
        }

        static void Extras(Make m, P3 rear, P3 front, P3 root, P3 mid, P3 head)
        {
            AnimalKind kind = m.S.Kind;
            Figure f = m.F;
            double h = m.Head;
            if (kind == AnimalKind.Lion && m.L.Male && !m.L.Young)
            {
                int mane = m.Dark;
                // with the head down the mane spreads on the ground instead of going into it
                f.Ball("mane", mane, new P3(head.U - h * 0.62, 0, Math.Max(head.Z, h * 1.3)), h * 1.34);
                f.Limb("mane", mane, new P3(head.U - h * 0.8, 0, Math.Max(head.Z - h * 0.3, h * 1.1)), new P3(root.U, 0, Math.Max(root.Z, h * 0.95)), h * 1.12, h * 0.95);
            }
            else if (kind == AnimalKind.Giraffe)
            {
                // the patches, on the body and up the neck
                Dice d = new Dice(m.L.Seed, 71);
                for (int k = 0; k < 40; k++)
                {
                    double t = d.Next(100) / 100.0, a = (d.Next(300) - 150) * Deg, rad = Radius(m, t);
                    P3 at = rear + (front - rear) * t + new P3(0, Math.Sin(a) * rad * 0.86, Math.Cos(a) * rad * 0.86);
                    f.Ball("patch", m.Dark, at, m.K * (0.8 + d.Next(60) / 100.0));
                }
                for (int k = 0; k < 14; k++)
                {
                    double t = (k % 7) / 7.0 + 0.05;
                    P3 a = k < 7 ? root : mid, b = k < 7 ? mid : head;
                    double rad = m.Chest * 0.3 - (k < 7 ? 0 : 0.35 * m.K);
                    double side = k % 2 == 0 ? 1 : -1;
                    f.Ball("patch", m.Dark, a + (b - a) * t + new P3((d.Next(3) - 1) * 0.3, side * rad * 0.8, (d.Next(3) - 1) * 0.4), m.K * 0.8);
                }
                foreach (double s in new[] { -1.0, 1.0 })
                {
                    P3 tip = head + new P3(-h * 0.35, s * h * 0.42, h * 1.65);
                    f.Limb("horn", m.Coat, head + new P3(-h * 0.2, s * h * 0.35, h * 0.7), tip, h * 0.16, h * 0.13);
                    f.Ball("horn", m.Accent, tip, h * 0.22);
                }
            }
            else if (kind == AnimalKind.Zebra)
            {
                // the short upright mane
                for (int k = 0; k <= 6; k++)
                {
                    double t = k / 6.0;
                    P3 at = t < 0.5 ? root + (mid - root) * (t * 2) : mid + (head - mid) * (t * 2 - 1);
                    f.Ball("mane", m.Dark, at + new P3(-m.Chest * 0.32, 0, m.Chest * 0.32), m.K * 0.9);
                }
            }
            else if (kind == AnimalKind.Deer && m.L.Male && !m.L.Young)
            {
                foreach (double s in new[] { -1.0, 1.0 })
                {
                    P3 a = head + new P3(-h * 0.3, s * h * 0.4, h * 0.75), b = a + new P3(-h * 0.5, s * h * 0.8, h * 1.2), c = b + new P3(h * 0.4, s * h * 0.4, h * 1.0);
                    f.Limb("antler", m.Accent, a, b, 0.5 * m.K, 0.4 * m.K);
                    f.Limb("antler", m.Accent, b, c, 0.4 * m.K, 0.3 * m.K);
                    f.Limb("antler", m.Accent, b, b + new P3(h * 0.9, s * h * 0.1, h * 0.4), 0.35 * m.K, 0.28 * m.K);
                }
            }
            else if (kind == AnimalKind.Camel)
            {
                P3 low = rear + (front - rear) * 0.46 + new P3(0, 0, m.Chest * 0.4), top = low + new P3(0, 0, m.Chest * 1.05);
                f.Limb("hump", m.Coat, low, top, m.Chest * 0.82, m.Chest * 0.34);
                f.Ball("hump", m.Dark, top + new P3(0, 0, m.Chest * 0.2), m.Chest * 0.26);
                f.Limb("beard", m.Dark, mid + new P3(m.Chest * 0.2, 0, -m.Chest * 0.3), head + new P3(0, 0, -h * 0.5), 0.8 * m.K, 0.6 * m.K);
            }
            else if (kind == AnimalKind.Deer && m.L.Young)
            {
                // a fawn's white spots
                Dice d = new Dice(m.L.Seed, 73);
                for (int k = 0; k < 10; k++)
                {
                    double t = d.Next(100) / 100.0, a = (d.Next(160) - 80) * Deg, rad = Radius(m, t);
                    f.Ball("spot", 0xF2EADA, rear + (front - rear) * t + new P3(0, Math.Sin(a) * rad * 0.92, Math.Cos(a) * rad * 0.92), 0.55 * m.K);
                }
            }
        }

        // ---------- the penguin ----------

        static void Penguin(Make m)
        {
            Figure f = m.F;
            double k = m.K;
            AnimalPose pose = m.Pose;
            bool moving = pose == AnimalPose.Walk || pose == AnimalPose.Run;
            bool flat = pose == AnimalPose.Swim || pose == AnimalPose.Sit;
            double waddle = moving ? m.Wave * 0.7 * k : 0;
            double h = m.Head;
            P3 low, high, head;
            if (flat)
            {
                double z = pose == AnimalPose.Swim ? 0.4 * k : 2.8 * k;
                low = new P3(-2.8 * k, 0, z); high = new P3(2.4 * k, 0, z + 0.3 * k);
                head = high + new P3(2.1 * k, 0, 0.9 * k);
            }
            else
            {
                low = new P3(0, waddle * 0.5, 3.4 * k); high = new P3(0.2 * k, waddle, 7.2 * k);
                head = high + new P3(0.3 * k, 0, 2.3 * k);
                if (pose == AnimalPose.Sleep) head = high + new P3(0.8 * k, 0, 1.2 * k);
                if (pose == AnimalPose.Eat && m.Frame % 4 < 2) head = high + new P3(-0.3 * k, 0, 2.5 * k);          // head back to swallow
                if (pose == AnimalPose.Drink) head = high + new P3(2.2 * k, 0, (m.Frame % 4 < 2 ? -1.6 : 0.4) * k);
                if (pose == AnimalPose.Stand && m.Frame == 1) head = head + new P3(0, 0.5 * k, 0);
            }
            m.B.Head = head;
            f.Limb("body", m.Coat, low, high, m.Rump * 0.92, m.Chest * 0.8);
            P3 out_ = flat ? new P3(0, 0, -0.75 * k) : new P3(0.9 * k, 0, 0);
            f.Limb("belly", m.Belly, low + out_, high + out_ * 0.9, m.Rump * 0.74, m.Chest * 0.6);
            f.Limb("neck", m.Coat, high, head, m.Chest * 0.6, h * 0.85);
            f.Ball("head", m.Coat, head, h);
            P3 beak = pose == AnimalPose.Eat && m.Frame % 4 < 2 ? new P3(0.5, 0, 0.9) : pose == AnimalPose.Sleep ? new P3(0.7, 0, -0.7) : new P3(1, 0, -0.12);
            f.Limb("beak", m.Accent, head + new P3(h * 0.75, 0, 0), head + new P3(h * 0.75, 0, 0) + beak * (1.7 * k), 0.55 * k, 0.25 * k);
            if (pose == AnimalPose.Eat && m.Frame % 4 < 2) f.Limb("fish", 0xB8C4D0, head + new P3(h * 1.2, 0, 1.8 * k), head + new P3(h * 1.5, 0, 3.2 * k), 0.5 * k, 0.3 * k);
            foreach (double s in new[] { -1.0, 1.0 })
            {
                f.Ball("patch", 0xF4C040, head + new P3(-h * 0.1, s * h * 0.74, -h * 0.35), h * 0.4);
                double flap = pose == AnimalPose.Swim ? m.Wave * 1.4 * k : pose == AnimalPose.Run ? (1 + m.Wave) * k : pose == AnimalPose.Stand && m.Frame == 1 ? 0.5 * k : 0;
                P3 shoulder = high + new P3(flat ? -0.6 * k : 0, s * m.Chest * 0.82, flat ? 0 : -0.6 * k);
                P3 tip = flat ? shoulder + new P3(-2.4 * k, s * 1.6 * k, flap) : shoulder + new P3(-0.7 * k, s * (0.7 * k + flap), -3.2 * k);
                f.Limb("flipper", m.Dark, shoulder, tip, 0.75 * k, 0.35 * k);
                f.Eyes.Add(new[] { head + new P3(h * 0.66, s * h * 0.62, h * 0.2), new P3(1, s, 0) });
            }
            // the feet, under short legs that are mostly hidden in the body
            for (int leg = 0; leg < 2 && !flat; leg++)
            {
                double s = leg == 0 ? -1 : 1, u = 0, z = 0; bool down = true;
                if (moving) Step((m.T + leg * 0.5) % 1.0, pose == AnimalPose.Run ? 0.55 : 0.65, m.Reach * 0.34, m.Reach * 0.3, out u, out z, out down);
                P3 hip = new P3(0, s * m.Width + waddle * 0.4, m.Reach * 0.92);
                AnimalLeg g = Solve(hip, new P3(u, s * m.Width, z), m.L1, m.L2, new P3(1, 0, 0));
                g.Down = down;
                m.B.Legs.Add(g);
                f.Limb("leg", m.Accent, g.Hip, g.Knee, 0.5 * k, 0.45 * k);
                f.Limb("foot", m.Accent, g.Foot + new P3(-0.3 * k, 0, 0.45 * k), g.Foot + new P3(1.5 * k, s * 0.3 * k, 0.4 * k), 0.45 * k, 0.4 * k);
            }
        }

        // ---------- the flamingo ----------

        static void Flamingo(Make m)
        {
            Figure f = m.F;
            double k = m.K;
            AnimalPose pose = m.Pose;
            bool moving = pose == AnimalPose.Walk || pose == AnimalPose.Run;
            bool lying = pose == AnimalPose.Sleep && m.L.Seed % 2 == 1 || pose == AnimalPose.Sit;
            double hz = m.Reach * 0.92;
            double bodyZ = pose == AnimalPose.Swim ? 0.7 * k : lying ? 2.2 * k : hz + 1.3 * k;
            P3 back = new P3(-2.0 * k, 0, bodyZ), chest = new P3(1.6 * k, 0, bodyZ + 0.4 * k);
            f.Limb("body", m.Coat, back, chest, m.Rump, m.Chest);
            f.Limb("tail", m.Dark, back, back + new P3(-2.4 * k, 0, -0.8 * k), m.Rump * 0.7, 0.35 * k);
            foreach (double s in new[] { -1.0, 1.0 })
            {
                double open = pose == AnimalPose.Run ? (1 + m.Wave) * 1.5 * k : 0;
                f.Limb("wing", m.Dark, chest + new P3(-0.6 * k, s * (m.Chest * 0.8), 0.4 * k), back + new P3(-0.6 * k, s * (m.Rump * 0.8 + open), open * 0.6), 1.0 * k, 0.55 * k);
            }
            // the neck in three equal bones: an S when it stands, down to the water to feed, laid back to sleep
            double[] angle = { 62, 104, 28 };
            if (pose == AnimalPose.Eat || pose == AnimalPose.Drink) angle = new double[] { -18, -72 - (m.Frame % 2) * 6, -92 };
            else if (pose == AnimalPose.Sleep) angle = new double[] { 100, 175, 215 };
            else if (pose == AnimalPose.Run) angle = new double[] { 30, 36, -8 };
            else if (pose == AnimalPose.Walk) angle = new double[] { 58 + 6 * m.Wave, 96, 20 };
            else if (pose == AnimalPose.Stand && m.Frame == 1) angle = new double[] { 70, 94, 8 };
            double bone = m.Neck / 3;
            P3 p = chest + new P3(m.Chest * 0.5, 0, m.Chest * 0.4);
            for (int n = 0; n < 3; n++)
            {
                P3 q = p + new P3(Math.Cos(angle[n] * Deg) * bone, pose == AnimalPose.Sleep && n > 0 ? 0.9 * k : 0, Math.Sin(angle[n] * Deg) * bone);
                if (q.Z < 1.0 * k) q = new P3(q.U, q.V, 1.0 * k);
                f.Limb("neck", m.Coat, p, q, 0.8 * k, 0.7 * k);
                p = q;
            }
            double h = m.Head;
            m.B.Head = p;
            f.Ball("head", m.Coat, p, h);
            double tip = pose == AnimalPose.Eat || pose == AnimalPose.Drink ? 200 : pose == AnimalPose.Sleep ? 190 : -25;
            P3 bend = p + new P3(Math.Cos(tip * Deg) * h * 1.3, 0, Math.Sin(tip * Deg) * h * 1.3);
            f.Limb("beak", 0xF6E4D0, p + new P3(Math.Cos(tip * Deg) * h * 0.7, 0, 0), bend, h * 0.5, h * 0.4);
            f.Limb("beak", m.Accent, bend, new P3(bend.U + Math.Cos((tip - 60) * Deg) * h * 0.9, bend.V, Math.Max(0.4, bend.Z + Math.Sin((tip - 60) * Deg) * h * 0.9)), h * 0.4, h * 0.2);
            if (pose != AnimalPose.Sleep) foreach (double s in new[] { -1.0, 1.0 }) f.Eyes.Add(new[] { p + new P3(h * 0.5, s * h * 0.7, h * 0.3), new P3(0.6, s, 0) });

            for (int leg = 0; leg < 2 && pose != AnimalPose.Swim && !lying; leg++)
            {
                double s = leg == 0 ? -1 : 1, u = 0, z = 0; bool down = true;
                if (moving) Step((m.T + leg * 0.5) % 1.0, pose == AnimalPose.Run ? 0.45 : 0.65, m.Reach * 0.28, m.Reach * 0.34, out u, out z, out down);
                P3 hip = new P3(-0.2 * k, s * m.Width, hz);
                P3 foot = new P3(hip.U + u, hip.V, z);
                // standing about, it draws one leg up under itself
                if (leg == 1 && (pose == AnimalPose.Stand && m.L.Seed % 3 != 0 || pose == AnimalPose.Sleep)) { foot = new P3(hip.U - 1.4 * k, hip.V, hz - m.Reach * 0.42); down = false; }
                AnimalLeg g = Solve(hip, foot, m.L1, m.L2, new P3(-1, 0, 0));
                g.Down = down;
                m.B.Legs.Add(g);
                f.Limb("leg", m.Dark, g.Hip, g.Knee, 0.45 * k, 0.4 * k);
                f.Ball("knee", m.Dark, g.Knee, 0.6 * k);
                f.Limb("leg", m.Dark, g.Knee, g.Foot + new P3(0, 0, 0.4 * k), 0.4 * k, 0.38 * k);
                f.Limb("foot", m.Dark, g.Foot + new P3(0, 0, 0.4 * k), g.Foot + new P3(1.4 * k, 0, 0.4 * k), 0.4 * k, 0.32 * k);
            }
        }

        // ---------- the crocodile ----------

        static void Crocodile(Make m)
        {
            Figure f = m.F;
            double k = m.K;
            AnimalPose pose = m.Pose;
            bool moving = pose == AnimalPose.Walk || pose == AnimalPose.Run;
            bool flat = pose == AnimalPose.Sleep || pose == AnimalPose.Sit;
            double hz = pose == AnimalPose.Swim ? 0.1 * k : flat ? 2.1 * k : 2.9 * k;
            double uF = m.Half * 0.55, uR = -m.Half * 0.35;
            foreach (double s in new[] { -1.0, 1.0 }) f.Limb("body", m.Coat, new P3(uR, s * 1.3 * k, hz), new P3(uF, s * 1.1 * k, hz), 2.1 * k, 2.0 * k);
            f.Limb("belly", m.Belly, new P3(uR, 0, hz - 0.8 * k), new P3(uF, 0, hz - 0.8 * k), 1.9 * k, 1.8 * k);
            for (double u = uR; u <= uF; u += 2.1 * k)
                foreach (double s in new[] { -0.9, 0.9 }) f.Ball("ridge", m.Dark, new P3(u, s * k, hz + 1.9 * k), 0.62 * k);

            // the tail: six bones, a wave running down it
            P3 p = new P3(uR - 0.8 * k, 0, hz);
            double bone = 2.6 * k, amp = pose == AnimalPose.Swim ? 34 : moving ? 20 : 0;
            for (int n = 0; n < 6; n++)
            {
                double a = amp > 0 ? amp * Math.Sin(m.T * 2 * Math.PI - n * 0.9) : flat ? 9 * n : 3 * n * (m.Frame % 2 == 0 ? 1 : -1);
                P3 q = p + new P3(-Math.Cos(a * Deg) * bone, Math.Sin(a * Deg) * bone, 0);
                q = new P3(q.U, q.V, pose == AnimalPose.Swim ? 0.1 * k : Math.Max(0.9 * k, hz - n * 0.45 * k));
                double r0 = (2.3 - n * 0.34) * k, r1 = (2.3 - (n + 1) * 0.34) * k;
                f.Limb("tail", m.Coat, p, q, r0, Math.Max(0.35 * k, r1));
                if (n < 4) f.Ball("ridge", m.Dark, (p + q) * 0.5 + new P3(0, 0, r0 * 0.82), 0.5 * k);
                p = q;
            }

            // the head: a long flat snout whose upper jaw opens to bask or to snap
            P3 head = new P3(uF + 2.6 * k, 0, hz + 0.2 * k);
            m.B.Head = head;
            f.Ball("head", m.Coat, head, m.Head * k / m.L.Size * m.L.Size);
            double open = pose == AnimalPose.Sit ? 26 : pose == AnimalPose.Eat ? (m.Frame % 4 < 2 ? 30 : 4) : 0;
            P3 hinge = head + new P3(1.0 * k, 0, 0);
            P3 upper = hinge + new P3(Math.Cos(open * Deg) * 6.6 * k, 0, Math.Sin(open * Deg) * 6.6 * k);
            f.Limb("snout", m.Coat, hinge, upper, 1.7 * k, 0.95 * k);
            f.Limb("jaw", m.Belly, hinge + new P3(0, 0, -1.0 * k), hinge + new P3(6.2 * k, 0, -1.15 * k), 1.25 * k, 0.7 * k);
            if (open > 8) for (int n = 1; n <= 4; n++) f.Ball("tooth", m.Accent, hinge + (upper - hinge) * (n / 4.6) + new P3(0, (n % 2 == 0 ? 1 : -1) * 0.9 * k, -1.0 * k), 0.35 * k);
            f.Ball("nostril", m.Dark, upper + new P3(-0.2 * k, 0, 0.8 * k), 0.55 * k);
            foreach (double s in new[] { -1.0, 1.0 })
            {
                P3 eye = head + new P3(0.2 * k, s * 1.3 * k, 2.0 * k);
                f.Ball("brow", m.Coat, eye, 0.95 * k);
                if (pose != AnimalPose.Sleep) f.Eyes.Add(new[] { eye + new P3(0.5 * k, s * 0.5 * k, 0.5 * k), new P3(0.5, s, 0.5) });
            }

            // short legs that stand out to the sides
            double r = 1.1 * k;
            for (int leg = 0; leg < 4 && pose != AnimalPose.Swim; leg++)
            {
                bool fore = leg % 2 == 1;
                double s = leg < 2 ? -1 : 1, u = fore ? uF * 0.85 : uR * 0.9, fu = 0, fz = 0; bool down = true;
                if (moving) Step((m.T + walkPhase[leg]) % 1.0, pose == AnimalPose.Run ? 0.55 : 0.75, m.Reach * 0.24, m.Reach * 0.16, out fu, out fz, out down);
                P3 hip = new P3(u, s * m.Width * 0.8, Math.Min(hz, 2.6 * k));
                P3 foot = new P3(u + fu + (fore ? 0.5 : -0.3) * k, s * (m.Width + m.Reach * (flat ? 0.66 : 0.52)), fz);
                AnimalLeg g = Solve(hip, foot, m.L1, m.L2, new P3(0, s * 0.6, 1));
                g.Down = down;
                m.B.Legs.Add(g);
                f.Limb("leg", m.Coat, g.Hip, g.Knee, r, r * 0.8);
                f.Limb("shank", m.Coat, g.Knee, g.Foot + new P3(0, 0, r * 0.5), r * 0.75, r * 0.6);
                f.Limb("foot", m.Dark, g.Foot + new P3(0, 0, r * 0.5), g.Foot + new P3(1.4 * k, 0, r * 0.45), r * 0.55, r * 0.45);
            }
        }

        // ---------- the tortoise ----------

        static void Tortoise(Make m)
        {
            Figure f = m.F;
            double k = m.K;
            AnimalPose pose = m.Pose;
            bool moving = pose == AnimalPose.Walk || pose == AnimalPose.Run;
            bool in_ = pose == AnimalPose.Sleep || pose == AnimalPose.Sit && m.Frame == 1;
            double hz = in_ ? 1.5 * k : 2.5 * k;
            double rad = m.Chest;
            P3 middle = new P3(0, 0, hz);
            FigureSolid dome = f.Ball("shell", m.Coat, middle, rad);
            dome.Under = hz - 0.5 * k;
            double rim = Math.Max(hz - 0.4 * k, rad * 0.58);
            f.Limb("rim", m.Dark, new P3(-m.Half * 0.55, 0, rim), new P3(m.Half * 0.55, 0, rim), rad * 0.66, rad * 0.66);
            // the plates of the shell
            f.Ball("plate", m.Dark, middle + new P3(0, 0, rad * 0.86), rad * 0.24);
            for (int n = 0; n < 6; n++)
            {
                double a = n * Math.PI / 3;
                f.Ball("plate", m.Dark, middle + new P3(Math.Cos(a) * rad * 0.66, Math.Sin(a) * rad * 0.66, rad * 0.6), rad * 0.2);
            }
            double h = m.Head;
            P3 neck = new P3(rad * 0.8, 0, hz);
            P3 head = in_ ? neck + new P3(0.3 * k, 0, -0.2 * k) : neck + new P3(m.Neck, 0, 1.0 * k);
            if (!in_ && (pose == AnimalPose.Eat || pose == AnimalPose.Drink)) head = new P3(neck.U + m.Neck, 0, m.Frame % 4 < 2 ? h * 0.9 : h * 1.3);
            if (pose == AnimalPose.Stand && m.Frame == 1) head = head + new P3(0, 0.5 * k, 0.3 * k);
            m.B.Head = head;
            f.Limb("neck", m.Accent, neck, head, h * 0.72, h * 0.66);
            f.Ball("head", m.Accent, head, h);
            if (!in_) foreach (double s in new[] { -1.0, 1.0 }) f.Eyes.Add(new[] { head + new P3(h * 0.7, s * h * 0.65, h * 0.3), new P3(1, s, 0) });
            f.Limb("tail", m.Accent, new P3(-rad * 0.82, 0, hz - 0.3 * k), new P3(-rad * 1.2, 0, Math.Max(0.5, hz - 1.0 * k)), 0.7 * k, 0.35 * k);

            double r = 1.2 * k;
            for (int leg = 0; leg < 4; leg++)
            {
                bool fore = leg % 2 == 1;
                double s = leg < 2 ? -1 : 1, u = (fore ? 1 : -1) * m.Half * 0.7, fu = 0, fz = 0; bool down = true;
                if (moving) Step((m.T + walkPhase[leg]) % 1.0, 0.75, m.Reach * 0.26, m.Reach * 0.2, out fu, out fz, out down);
                P3 hip = new P3(u, s * m.Width * 0.85, hz);
                P3 foot = new P3(u * 1.15 + fu, s * (m.Width + (in_ ? 1.4 : 0.7) * k), fz);
                AnimalLeg g = Solve(hip, foot, m.L1, m.L2, new P3(0, s, 0.4));
                g.Down = down;
                m.B.Legs.Add(g);
                f.Limb("leg", m.Accent, g.Hip, g.Knee, r, r * 0.9);
                f.Limb("shank", m.Accent, g.Knee, g.Foot + new P3(0, 0, r * 0.75), r * 0.9, r * 0.8);
                f.Ball("foot", m.Accent, g.Foot + new P3(0.2 * k, 0, r * 0.75), r * 0.82);
            }
        }
    }
}
