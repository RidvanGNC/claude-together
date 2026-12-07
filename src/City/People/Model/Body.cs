// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>The three bodies everybody is built on.</summary>
    enum BodyKind { Man, Woman, Child }

    /// <summary>
    /// What a body is doing. Every pose is a short loop of frames. Prayer: Fold (standing, hands folded), Bow, Prostrate, Kneel and its two greetings. The beach: Lie
    /// (on the back), SitUp (on the ground, legs out), Dig, Swim (only what is above the water). The stands of a game: Clap and Scarf (both on a seat), ArmsUp, Whistle. The cook: Stir (a spoon in a pan). The barber: Scissors (scissors and a comb at the customer's head), Razor, Towel (a towel held in both hands).
    /// </summary>
    enum PoseKind { Stand, Walk, Run, Sit, Carry, Cheer, Fold, Bow, Prostrate, Kneel, KneelRight, KneelLeft, Lie, SitUp, Dig, Swim, Clap, Scarf, ArmsUp, Whistle, Scissors, Razor, Towel, Stir }

    /// <summary>A place in the frame of a body, in the pixels of the city: u forward, v to its right, z up from the ground under it.</summary>
    struct P3
    {
        public double U, V, Z;
        public P3(double u, double v, double z) { U = u; V = v; Z = z; }
        public static P3 operator +(P3 a, P3 b) { return new P3(a.U + b.U, a.V + b.V, a.Z + b.Z); }
        public static P3 operator -(P3 a, P3 b) { return new P3(a.U - b.U, a.V - b.V, a.Z - b.Z); }
        public static P3 operator *(P3 a, double k) { return new P3(a.U * k, a.V * k, a.Z * k); }
        public double Length { get { return Math.Sqrt(U * U + V * V + Z * Z); } }
    }

    /// <summary>The measures of a body. A tile of the city is 24 wide, a door 18 high.</summary>
    sealed class BodyShape
    {
        public BodyKind Kind;
        public double Thigh, Shin, Foot;                 // the lengths of the leg and the height of the ankle over the ground
        public double Torso, Neck, Head;                 // pelvis to shoulders, shoulders to the head, and the radius of the head
        public double Shoulder, Waist, Hip, Depth;       // half widths, and half the depth of the body from front to back
        public double Leg, Arm;                          // how thick the limbs are
        public double Upper, Fore;                       // the lengths of the arm
        public double Seat;                              // how high it sits

        public static BodyShape Of(BodyKind kind)
        {
            BodyShape b = new BodyShape();
            b.Kind = kind;
            if (kind == BodyKind.Man)
            {
                b.Thigh = 2.35; b.Shin = 2.25; b.Foot = 0.65; b.Torso = 4.2; b.Neck = 0.35; b.Head = 2.37;
                b.Shoulder = 2.1; b.Waist = 1.65; b.Hip = 1.65; b.Depth = 1.3; b.Leg = 0.85; b.Arm = 0.66; b.Upper = 2.05; b.Fore = 1.95;
            }
            else if (kind == BodyKind.Woman)
            {
                b.Thigh = 2.3; b.Shin = 2.2; b.Foot = 0.6; b.Torso = 3.85; b.Neck = 0.35; b.Head = 2.33;
                b.Shoulder = 1.8; b.Waist = 1.28; b.Hip = 1.78; b.Depth = 1.15; b.Leg = 0.76; b.Arm = 0.56; b.Upper = 1.9; b.Fore = 1.8;
            }
            else
            {
                b.Thigh = 1.55; b.Shin = 1.45; b.Foot = 0.55; b.Torso = 2.9; b.Neck = 0.2; b.Head = 2.28;
                b.Shoulder = 1.55; b.Waist = 1.35; b.Hip = 1.35; b.Depth = 1.05; b.Leg = 0.68; b.Arm = 0.52; b.Upper = 1.4; b.Fore = 1.35;
            }
            b.Seat = b.Foot + b.Shin + b.Thigh * Math.Cos(Posing.SitThigh * Math.PI / 180);     // so that the feet rest on the ground
            return b;
        }

        /// <summary>How high the pelvis is when it stands straight.</summary>
        public double StandHip { get { return Foot + Thigh + Shin; } }

        /// <summary>How tall it stands, to the crown of the head.</summary>
        public double Height { get { return StandHip + Torso + Neck + Head * 1.9; } }
    }

    /// <summary>Where the joints of a body are in one frame of a pose. Index 0 is the left side, 1 the right.</summary>
    sealed class Skeleton
    {
        public P3 Pelvis, Chest, Head;
        public P3[] Hip = new P3[2], Knee = new P3[2], Ankle = new P3[2];
        public P3[] Shoulder = new P3[2], Elbow = new P3[2], Hand = new P3[2];
        public double Hop;                 // how high both feet are off the ground
        public double Bend;                // degrees the whole upper body is tipped forward round the pelvis (back when negative); the joints above it are given upright
        public double Turn;                // degrees the head is turned to its right (left when negative)
        public bool InWater;               // only head, shoulders and arms are above the water
    }

    /// <summary>The poses: the joints as pure functions of the frame. Bones keep their lengths; the lower foot rests on the ground unless it jumps.</summary>
    static class Posing
    {
        public const double SitThigh = 84;              // degrees: how far the thighs come forward when sitting

        public static int Frames(PoseKind pose)
        {
            switch (pose)
            {
                case PoseKind.Walk: case PoseKind.Run: case PoseKind.Carry: return 8;
                case PoseKind.Cheer: return 6;
                case PoseKind.Stand: case PoseKind.Swim: return 4;
                case PoseKind.Dig: case PoseKind.Clap: case PoseKind.Scarf: case PoseKind.Scissors: case PoseKind.Stir: return 2;
                default: return 1;
            }
        }

        /// <summary>True for the poses that go on the spot, by the clock; the others go by the way walked.</summary>
        public static bool ByTime(PoseKind pose) { return pose != PoseKind.Walk && pose != PoseKind.Run && pose != PoseKind.Carry; }

        /// <summary>True for the poses on a seat: the pelvis is at the height a body sits at.</summary>
        public static bool Seated(PoseKind pose) { return pose == PoseKind.Sit || pose == PoseKind.Clap || pose == PoseKind.Scarf; }

        // how long one round of a pose that goes by the clock takes, in seconds
        static double Round(PoseKind pose)
        {
            switch (pose)
            {
                case PoseKind.Cheer: return 0.72;
                case PoseKind.Swim: return 1.3;
                case PoseKind.Dig: return 0.52;
                case PoseKind.Clap: return 0.44;
                case PoseKind.Scarf: return 0.66;
                case PoseKind.Scissors: case PoseKind.Stir: return 0.5;
                default: return 2.6;
            }
        }

        /// <summary>The frame to show: for a walking pose after a way walked (tiles), for the others at a time (seconds).</summary>
        public static int FrameAt(PoseKind pose, double walked, double seconds)
        {
            int n = Frames(pose);
            if (n == 1) return 0;
            double turns = ByTime(pose) ? seconds / Round(pose) : walked / (pose == PoseKind.Run ? 1.5 : 0.95);
            double part = turns - Math.Floor(turns);
            return Math.Min(n - 1, (int)(part * n));
        }

        /// <summary>The eight ways to face: 0 along +i (down to the right on the screen), then every eighth of a turn towards +j. 1 looks at the viewer, 5 away.</summary>
        public static int Heading(double di, double dj)
        {
            if (Math.Abs(di) < 1e-9 && Math.Abs(dj) < 1e-9) return 1;
            return ((int)Math.Round(Math.Atan2(dj, di) / (Math.PI / 4)) + 8) % 8;
        }

        /// <summary>A place of the body's frame turned to a heading: along i, along j and up.</summary>
        public static void ToWorld(int heading, P3 p, out double i, out double j, out double z)
        {
            double a = heading * Math.PI / 4, c = Math.Cos(a), s = Math.Sin(a);
            i = p.U * c - p.V * s; j = p.U * s + p.V * c; z = p.Z;
        }

        public static Skeleton Of(BodyShape b, PoseKind pose, int frame)
        {
            double t = (double)(((frame % Frames(pose)) + Frames(pose)) % Frames(pose)) / Frames(pose);
            double wave = Math.Sin(t * 2 * Math.PI), swing = Math.Cos(t * 2 * Math.PI);
            double[] thigh = new double[2], bend = new double[2], raise = new double[2], fold = new double[2], out_ = new double[2];     // degrees
            double lean = 0, hop = 0, breath = 0, bend0 = 0, turn = 0, seatAt = -1;         // bend0: the tip of the upper body; seatAt: a fixed height of the pelvis
            out_[0] = out_[1] = 9;
            fold[0] = fold[1] = 10;
            switch (pose)
            {
                case PoseKind.Stand:
                    breath = frame % 4 == 1 || frame % 4 == 2 ? 0.2 : 0;
                    break;
                case PoseKind.Walk:
                case PoseKind.Carry:
                    for (int s = 0; s < 2; s++)
                    {
                        double sign = s == 0 ? 1 : -1;
                        thigh[s] = 30 * wave * sign;
                        bend[s] = 48 * Math.Max(0, swing * sign);           // the leg that comes forward folds to clear the ground
                        raise[s] = -26 * wave * sign;
                        fold[s] = 16;
                    }
                    if (pose == PoseKind.Carry) { raise[0] = raise[1] = 30; fold[0] = fold[1] = 70; out_[0] = out_[1] = 2; }
                    break;
                case PoseKind.Run:
                    for (int s = 0; s < 2; s++)
                    {
                        double sign = s == 0 ? 1 : -1;
                        thigh[s] = 46 * wave * sign;
                        bend[s] = 18 + 72 * Math.Max(0, swing * sign);
                        raise[s] = -52 * wave * sign;
                        fold[s] = 82;
                        out_[s] = 11;
                    }
                    lean = 13;
                    hop = 0.9 * Math.Abs(swing);
                    break;
                case PoseKind.Sit:
                    thigh[0] = thigh[1] = SitThigh; bend[0] = bend[1] = SitThigh;
                    raise[0] = raise[1] = 24; fold[0] = fold[1] = 52; out_[0] = out_[1] = 4;
                    break;
                case PoseKind.Clap:
                    thigh[0] = thigh[1] = SitThigh; bend[0] = bend[1] = SitThigh;
                    raise[0] = raise[1] = 46; fold[0] = fold[1] = 66; out_[0] = out_[1] = t < 0.5 ? -24 : 8;
                    break;
                case PoseKind.Scarf:
                    thigh[0] = thigh[1] = SitThigh; bend[0] = bend[1] = SitThigh;
                    raise[0] = raise[1] = t < 0.5 ? 150 : 162; fold[0] = fold[1] = 14; out_[0] = out_[1] = 22;
                    break;
                case PoseKind.ArmsUp:
                    raise[0] = raise[1] = 152; fold[0] = fold[1] = 12; out_[0] = out_[1] = 40;
                    break;
                case PoseKind.Whistle:
                    raise[1] = 172; fold[1] = 0; out_[1] = 8;                    // one arm straight up,
                    raise[0] = 54; fold[0] = 104; out_[0] = -22;                 // the other hand with the whistle at the mouth
                    break;
                case PoseKind.Scissors:                                          // the right hand with the scissors by the head, the left with the comb; the blades open and close
                    raise[1] = 82; fold[1] = t < 0.5 ? 74 : 66; out_[1] = 10;
                    raise[0] = 70; fold[0] = 84; out_[0] = -12;
                    break;
                case PoseKind.Razor:                                             // the razor at the cheek, the other hand holding the face
                    raise[1] = 88; fold[1] = 92; out_[1] = 6;
                    raise[0] = 62; fold[0] = 70; out_[0] = -16;
                    break;
                case PoseKind.Stir:                                              // the right hand stirs a pan held out by the left
                    raise[1] = 58; fold[1] = t < 0.5 ? 66 : 82; out_[1] = t < 0.5 ? 4 : 14;
                    raise[0] = 50; fold[0] = 60; out_[0] = -10;
                    break;
                case PoseKind.Towel:                                             // both hands hold a towel up before the chest
                    raise[0] = raise[1] = 66; fold[0] = fold[1] = 88; out_[0] = out_[1] = -8;
                    break;
                case PoseKind.Fold:
                    raise[0] = raise[1] = 14; fold[0] = fold[1] = 82; out_[0] = out_[1] = -15;
                    break;
                case PoseKind.Bow:                                               // the back level, the hands on the knees
                    bend0 = 84; raise[0] = raise[1] = 20; fold[0] = fold[1] = 0; out_[0] = out_[1] = 5;
                    break;
                case PoseKind.Prostrate:                                         // on knees, forearms and forehead
                    thigh[0] = thigh[1] = 26; bend[0] = bend[1] = 116; bend0 = 100;
                    raise[0] = raise[1] = 172; fold[0] = fold[1] = 18; out_[0] = out_[1] = 28;
                    break;
                case PoseKind.Kneel: case PoseKind.KneelRight: case PoseKind.KneelLeft:       // sitting back on the heels, the hands on the thighs
                    thigh[0] = thigh[1] = 72; bend[0] = bend[1] = 160;
                    raise[0] = raise[1] = 24; fold[0] = fold[1] = 42; out_[0] = out_[1] = 3;
                    turn = pose == PoseKind.KneelRight ? 78 : (pose == PoseKind.KneelLeft ? -78 : 0);
                    break;
                case PoseKind.Dig:                                               // kneeling and working in the sand, one hand after the other
                    thigh[0] = thigh[1] = 72; bend[0] = bend[1] = 160; bend0 = 28;
                    raise[0] = t < 0.5 ? 86 : 66; raise[1] = t < 0.5 ? 66 : 86; fold[0] = fold[1] = 14;
                    break;
                case PoseKind.SitUp:                                             // on the ground, legs out, propped on the hands behind
                    thigh[0] = thigh[1] = 90; bend[0] = bend[1] = 8; bend0 = -16;
                    raise[0] = raise[1] = -22; fold[0] = fold[1] = 8; out_[0] = out_[1] = 14;
                    break;
                case PoseKind.Lie:                                               // on the back, the head towards -u
                    thigh[0] = thigh[1] = 90; bend0 = -90; seatAt = b.Depth;
                    raise[0] = raise[1] = -2; fold[0] = fold[1] = 0; out_[0] = out_[1] = 12;
                    break;
                case PoseKind.Swim:
                {
                    double[] reach = { 108, 82, 38, 76 };
                    int n = ((frame % 4) + 4) % 4;
                    raise[0] = reach[n]; raise[1] = reach[(n + 2) % 4]; fold[0] = fold[1] = 8; out_[0] = out_[1] = 34;
                    seatAt = 0.9 - b.Torso;                                      // the shoulders just above the water
                    break;
                }
                case PoseKind.Cheer:
                {
                    double[] up = { 0, 0.4, 1.5, 2.2, 1.5, 0.4 };
                    hop = up[frame % 6];
                    double crouch = frame % 6 == 0 ? 1 : (frame % 6 == 1 || frame % 6 == 5 ? 0.4 : 0);
                    thigh[0] = thigh[1] = 26 * crouch; bend[0] = bend[1] = 52 * crouch;
                    raise[0] = raise[1] = 146 + (frame % 2) * 14; fold[0] = fold[1] = 12; out_[0] = out_[1] = 40;
                    break;
                }
            }

            Skeleton k = new Skeleton();
            // the legs first, hung from a pelvis at height nought; then the pelvis is put so that the lower foot stands on the ground
            P3[] knee = new P3[2], ankle = new P3[2];
            double lowest = 0;
            for (int s = 0; s < 2; s++)
            {
                double side = s == 0 ? -1 : 1, a = Rad(thigh[s]), c = Rad(thigh[s] - bend[s]);
                P3 hip = new P3(0, side * b.Hip * 0.56, 0);
                knee[s] = hip + new P3(Math.Sin(a), 0, -Math.Cos(a)) * b.Thigh;
                ankle[s] = knee[s] + new P3(Math.Sin(c), 0, -Math.Cos(c)) * b.Shin;
                k.Hip[s] = hip;
                lowest = Math.Min(lowest, ankle[s].Z);
            }
            double pelvis = Seated(pose) ? b.Seat : seatAt != -1 ? seatAt : b.Foot - lowest + hop;
            P3 at = new P3(0, 0, pelvis);
            for (int s = 0; s < 2; s++) { k.Hip[s] = k.Hip[s] + at; k.Knee[s] = knee[s] + at; k.Ankle[s] = ankle[s] + at; }
            k.Pelvis = at;
            k.Hop = hop;
            k.Bend = bend0; k.Turn = turn; k.InWater = pose == PoseKind.Swim;
            double l = Rad(lean);
            P3 spine = new P3(Math.Sin(l), 0, Math.Cos(l));
            k.Chest = at + spine * (b.Torso + breath);
            k.Head = k.Chest + new P3(Math.Sin(l) * b.Head * 0.5, 0, b.Neck + b.Head * 0.86);
            for (int s = 0; s < 2; s++)
            {
                double side = s == 0 ? -1 : 1, o = Rad(out_[s]);
                P3 shoulder = k.Chest + new P3(0, side * (b.Shoulder + b.Arm * 0.35), -b.Arm - 0.1);
                double a = Rad(raise[s]), c = Rad(raise[s] + fold[s]);
                k.Shoulder[s] = shoulder;
                k.Elbow[s] = shoulder + new P3(Math.Sin(a) * Math.Cos(o), side * Math.Sin(o), -Math.Cos(a) * Math.Cos(o)) * b.Upper;
                double inner = o * 0.4;
                k.Hand[s] = k.Elbow[s] + new P3(Math.Sin(c) * Math.Cos(inner), side * Math.Sin(inner), -Math.Cos(c) * Math.Cos(inner)) * b.Fore;
            }
            return k;
        }

        static double Rad(double degrees) { return degrees * Math.PI / 180; }
    }
}
