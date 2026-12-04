// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The world outside: a small isometric city with our office in it, the dumpster beside the office and the garbage truck.
    // Plain data and functions of time (no drawing), so that the rules can be tested with Mono. WorldArt.cs draws it.
    // Places are in tiles: i grows to the lower right of the picture, j to the lower left.

    /// <summary>Where our things stand in the city (tiles).</summary>
    static class WorldScene
    {
        // our office: a building of 4.5 x 3 tiles; its front (and its door) looks towards +j
        public const double OfficeI0 = 12, OfficeJ0 = 12, OfficeW = 4.5, OfficeD = 3;
        public const double DoorI = 13.5;
        public const int OfficeFloors = 2;
        public const double FloorHeight = 26;
        // the dumpster stands on the paving in front of the office, east of the path to the door; it is 0.8 tiles long (along j) and 0.55 deep
        public const double BinI = 15.4, BinJ = 16.1, BinLen = 0.9, BinDep = 0.6;
        // the road in front of the office: the lane next to the kerb runs towards -i; the truck stops in it
        public const double LaneJ = 17.5;
        public const double TruckLength = 2.7, TruckWidth = 0.8;
    }

    /// <summary>
    /// The garbage truck (a rear loader): twice a day it comes down the road and stops. Two men get out, wheel the dumpster to the back of
    /// the truck, the lifting arms take it, raise it and tip it over the hopper so that the rubbish falls in, put it down and the men wheel it
    /// back. Everything is a function of the seconds since it arrived.
    /// </summary>
    sealed class TruckPose
    {
        public bool Active;
        public double X;                    // the i of the front of the truck (it drives towards -i)
        public double CabDoor;              // 0 shut, 1 open
        public bool Beacon;                 // the amber light on the cab flashes while it works
        public bool Brake;                  // the brake lights are on
        public bool LoadersShown;
        public double AI, AJ, BI, BJ;       // the two loaders (feet)
        public Facing AFace, BFace;
        public double ADi, ADj, BDi, BDj;   // the way each loader looks, along i and j
        public bool AWalk, BWalk;
        public double BinI, BinJ;           // the middle of the dumpster on the ground
        public double BinZ;                 // how high the arms have raised it (pixels)
        public double BinTilt;              // how far it is tipped, in radians (0 upright, about 2.3 emptying)
        public double Lid;                  // 0 shut, 1 open
        public double Arms;                 // 0 folded, 1 holding the dumpster
        public bool Pouring;                // the rubbish falls into the truck
        public double PourT;                // 0 to 1 while it falls
    }

    static class GarbageTruck
    {
        public const double Seconds = 56;
        public const double StopX = 11.5, FromX = 36, ToX = -6;
        public const double EmptyAt = 28.2;                       // the moment the dumpster is empty
        public static readonly double[] Hours = { 7.0 + 40.0 / 60.0, 15.0 + 20.0 / 60.0 };   // twenty to eight in the morning and twenty past three in the afternoon
        public const double MaxTilt = 2.3;

        static double Clamp(double t) { return Math.Max(0.0, Math.Min(1.0, t)); }
        static double Ease(double t) { t = Clamp(t); return t * t * (3.0 - 2.0 * t); }
        static double Lerp(double a, double b, double t) { return a + (b - a) * Clamp(t); }
        static double Seg(double age, double from, double to) { return Clamp((age - from) / (to - from)); }

        /// <summary>The number of the pickup (0 or 1) that is going on at this time of day, or -1; <paramref name="age"/> is the seconds since it began.</summary>
        public static int Slot(double hour, out double age)
        {
            age = 0;
            for (int i = 0; i < Hours.Length; i++)
            {
                double a = (hour - Hours[i]) * 3600.0;
                if (a >= 0 && a < Seconds) { age = a; return i; }
            }
            return -1;
        }

        /// <summary>The place at a part (0 to 1) of the way along a line of points, and which way one looks walking it.</summary>
        public static void Along(double[][] pts, double u, out double i, out double j, out Facing face)
        {
            double total = 0;
            for (int k = 1; k < pts.Length; k++) total += Dist(pts[k - 1], pts[k]);
            double at = Clamp(u) * total, acc = 0;
            i = pts[0][0]; j = pts[0][1]; face = Facing.Right;
            for (int k = 1; k < pts.Length; k++)
            {
                double d = Dist(pts[k - 1], pts[k]);
                double di = pts[k][0] - pts[k - 1][0], dj = pts[k][1] - pts[k - 1][1];
                face = (di - dj) >= 0 ? Facing.Right : Facing.Left;
                if (at <= acc + d || k == pts.Length - 1)
                {
                    double t = d > 0 ? Clamp((at - acc) / d) : 1;
                    i = pts[k - 1][0] + di * t; j = pts[k - 1][1] + dj * t;
                    return;
                }
                acc += d;
            }
        }

        static double Dist(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

        static double[][] Reverse(double[][] pts)
        {
            double[][] r = new double[pts.Length][];
            for (int k = 0; k < pts.Length; k++) r[k] = pts[pts.Length - 1 - k];
            return r;
        }

        /// <summary>Where the dumpster is when the truck's arms hold it: just behind the back of the truck, in the middle of its lane.</summary>
        public static double DockI { get { return StopX + WorldScene.TruckLength + 0.14 + WorldScene.BinDep / 2; } }

        /// <summary>The way along a line of points at a part of it (as <see cref="Along"/> goes it).</summary>
        public static void WayAt(double[][] pts, double u, out double di, out double dj)
        {
            double total = 0;
            for (int k = 1; k < pts.Length; k++) total += Dist(pts[k - 1], pts[k]);
            double at = Clamp(u) * total, acc = 0;
            di = 1; dj = 0;
            for (int k = 1; k < pts.Length; k++)
            {
                double d = Dist(pts[k - 1], pts[k]);
                if (d < 1e-9) continue;
                di = (pts[k][0] - pts[k - 1][0]) / d; dj = (pts[k][1] - pts[k - 1][1]) / d;
                if (at <= acc + d) return;
                acc += d;
            }
        }

        public static TruckPose At(double age)
        {
            TruckPose p = Poses(age);
            if (!p.Active) return p;
            // which way they look: along the way they go; pushing the dumpster they face it, waiting they face the truck
            double homeI = WorldScene.BinI, homeJ = WorldScene.BinJ, rear = StopX + WorldScene.TruckLength;
            double[][] pa = { new[] { StopX + 0.55, 19.05 }, new[] { rear + 0.9, 19.2 }, new[] { homeI + 1.0, 17.0 }, new[] { homeI + 1.0, 15.3 }, new[] { homeI - 0.1, homeJ - 0.72 } };
            double[][] pb = { new[] { StopX + 0.95, 19.05 }, new[] { rear + 1.3, 19.2 }, new[] { homeI + 1.4, 17.0 }, new[] { homeI + 1.4, 15.3 }, new[] { homeI + 0.32, homeJ - 0.72 } };
            if (age >= 10.2 && age < 15) { WayAt(pa, Seg(age, 10.2, 15), out p.ADi, out p.ADj); WayAt(pb, Seg(age, 10.9, 15), out p.BDi, out p.BDj); }
            else if (age >= 44 && age < 49.5) { WayAt(Reverse(pa), Seg(age, 44, 49.4), out p.ADi, out p.ADj); WayAt(Reverse(pb), Seg(age, 44.6, 49.5), out p.BDi, out p.BDj); }
            else { p.ADi = p.BDi = 0; p.ADj = p.BDj = 1; }
            return p;
        }

        static TruckPose Poses(double age)
        {
            TruckPose p = new TruckPose();
            if (age < 0 || age >= Seconds) return p;
            p.Active = true;
            if (age < 8) p.X = Lerp(FromX, StopX, 1.0 - Math.Pow(1.0 - Seg(age, 0, 8), 2));
            else if (age < 51) p.X = StopX;
            else p.X = Lerp(StopX, ToX, Math.Pow(Seg(age, 51, Seconds), 2));
            p.Brake = (age > 5.5 && age < 9) || (age >= 49.5 && age < 51);
            p.Beacon = age >= 7 && age < 52;
            p.CabDoor = age < 8 ? 0 : age < 9.5 ? Seg(age, 8, 9.5) : age < 49.5 ? 1 : age < 51 ? 1.0 - Seg(age, 49.5, 51) : 0;
            double homeI = WorldScene.BinI, homeJ = WorldScene.BinJ, dockI = DockI, dockJ = WorldScene.LaneJ;

            // the dumpster: wheeled to the back of the truck, taken by the arms, raised and tipped, put down, wheeled back
            double push = Ease(Seg(age, 15, 20.5)) - Ease(Seg(age, 38.5, 44));
            p.BinI = Lerp(homeI, dockI, push); p.BinJ = Lerp(homeJ, dockJ, push);
            p.Lid = Ease(Seg(age, 20.5, 22)) - Ease(Seg(age, 38, 39));
            p.Arms = Ease(Seg(age, 21.5, 22.5)) - Ease(Seg(age, 37.5, 38.5));
            double lift = Ease(Seg(age, 22.5, 28.5));
            double lower = Ease(Seg(age, 32, 37.5));
            double tilt = Ease(Seg(age, 22.5, 28.5)) - Ease(Seg(age, 32, 37.5));
            p.BinTilt = GarbageTruck.MaxTilt * tilt;
            p.BinZ = 6 * Ease(Seg(age, 21.5, 22.5)) + 30 * (lift - lower) - 6 * Ease(Seg(age, 37.5, 38.5));
            p.Pouring = age >= 27.2 && age < 31.2;
            p.PourT = Seg(age, 27.2, 31.2);

            p.LoadersShown = age >= 9.5 && age < 50;
            double rear = StopX + WorldScene.TruckLength;
            double[][] pa = { new[] { StopX + 0.55, 19.05 }, new[] { rear + 0.9, 19.2 }, new[] { homeI + 1.0, 17.0 }, new[] { homeI + 1.0, 15.3 }, new[] { homeI - 0.1, homeJ - 0.72 } };
            double[][] pb = { new[] { StopX + 0.95, 19.05 }, new[] { rear + 1.3, 19.2 }, new[] { homeI + 1.4, 17.0 }, new[] { homeI + 1.4, 15.3 }, new[] { homeI + 0.32, homeJ - 0.72 } };
            bool pushingOut = age >= 15 && age < 20.5, pushingBack = age >= 38.5 && age < 44;
            if (age < 10.2) { Along(pa, 0, out p.AI, out p.AJ, out p.AFace); Along(pb, 0, out p.BI, out p.BJ, out p.BFace); }
            else if (age < 15)
            {
                Along(pa, Seg(age, 10.2, 15), out p.AI, out p.AJ, out p.AFace);
                Along(pb, Seg(age, 10.9, 15), out p.BI, out p.BJ, out p.BFace);
                p.AWalk = p.BWalk = true;
            }
            else if (age < 20.5)                                     // push it from the north side
            {
                p.AI = p.BinI - 0.1; p.AJ = p.BinJ - 0.72; p.BI = p.BinI + 0.32; p.BJ = p.BinJ - 0.72;
                p.AFace = p.BFace = Facing.Left; p.AWalk = p.BWalk = pushingOut;
            }
            else if (age < 38.5)                                     // stand clear on the pavement while the arms work
            {
                double u = Ease(Seg(age, 20.5, 22)), back = Ease(Seg(age, 36.5, 38.5));
                p.AI = Lerp(dockI - 0.1, dockI - 0.6, u); p.AJ = dockJ - 0.72;
                p.BI = Lerp(dockI + 0.32, dockI + 0.65, u); p.BJ = dockJ - 0.72;
                p.AI = Lerp(p.AI, dockI - 0.1, back); p.BI = Lerp(p.BI, dockI + 0.32, back);
                p.AFace = Facing.Right; p.BFace = Facing.Left;
                p.AWalk = p.BWalk = (age < 22) || (age >= 36.5);
            }
            else if (age < 44)                                       // wheel it back
            {
                p.AI = p.BinI - 0.1; p.AJ = p.BinJ - 0.72; p.BI = p.BinI + 0.32; p.BJ = p.BinJ - 0.72;
                p.AFace = p.BFace = Facing.Right; p.AWalk = p.BWalk = pushingBack;
            }
            else if (age < 49.5)
            {
                Along(Reverse(pa), Seg(age, 44, 49.4), out p.AI, out p.AJ, out p.AFace);
                Along(Reverse(pb), Seg(age, 44.6, 49.5), out p.BI, out p.BJ, out p.BFace);
                p.AWalk = p.BWalk = true;
            }
            else { Along(pa, 0, out p.AI, out p.AJ, out p.AFace); Along(pb, 0, out p.BI, out p.BJ, out p.BFace); p.AFace = p.BFace = Facing.Left; }
            return p;
        }
    }

    /// <summary>
    /// The cleaner taking the rubbish out: she steps out of the front door, walks to the dumpster, lifts the lid, throws the bag in and
    /// walks back. A function of the seconds since she left the office.
    /// </summary>
    sealed class TripPose
    {
        public bool Shown;
        public double I, J;
        public Facing Face;
        public double Di, Dj;       // the way she looks, along i and j
        public bool Walking;
        public double Lid;          // 0 shut, 1 open
        public bool HasBag;
        public double BagI, BagJ, BagZ;   // the bag in flight (when it is thrown)
        public bool Throwing;
    }

    static class DumpsterTrip
    {
        public const double Seconds = 15.5;
        public const double TossAt = 7.2;                         // the bag lands in the dumpster
        static readonly double[][] Way = { new[] { WorldScene.DoorI, 15.1 }, new[] { WorldScene.DoorI, 17.0 }, new[] { 16.5, 17.0 }, new[] { 16.45, 16.3 } };

        static double Clamp(double t) { return Math.Max(0.0, Math.Min(1.0, t)); }
        static double Seg(double age, double from, double to) { return Clamp((age - from) / (to - from)); }
        static double Lerp(double a, double b, double t) { return a + (b - a) * Clamp(t); }

        public static TripPose At(double age)
        {
            TripPose p = new TripPose();
            if (age < 0 || age >= Seconds) return p;
            p.Shown = true;
            Facing f;
            if (age < 5.2)                                          // out of the door, down the path, along the pavement
            {
                GarbageTruck.Along(Way, Seg(age, 0.4, 5.2), out p.I, out p.J, out f);
                GarbageTruck.WayAt(Way, Seg(age, 0.4, 5.2), out p.Di, out p.Dj);
                p.Face = f; p.Walking = age >= 0.4; p.HasBag = true;
            }
            else if (age < 8.8)                                     // lift the lid, throw the bag, close the lid
            {
                p.I = Way[3][0]; p.J = Way[3][1]; p.Face = Facing.Left;
                p.Di = WorldScene.BinI - p.I; p.Dj = WorldScene.BinJ - p.J;
                p.Lid = age < 6.0 ? Seg(age, 5.2, 6.0) : age < 8.0 ? 1.0 : 1.0 - Seg(age, 8.0, 8.8);
                p.HasBag = age < 6.6;
                if (age >= 6.6 && age < TossAt)
                {
                    double t = Seg(age, 6.6, TossAt);
                    p.Throwing = true;
                    p.BagI = Lerp(Way[3][0], WorldScene.BinI, t); p.BagJ = Lerp(Way[3][1], WorldScene.BinJ, t);
                    p.BagZ = Lerp(12, 22, t) + 12 * Math.Sin(Math.PI * t);
                }
            }
            else if (age < 14.0)                                    // back the same way
            {
                double[][] back = { Way[3], Way[2], Way[1], Way[0] };
                GarbageTruck.Along(back, Seg(age, 8.8, 14.0), out p.I, out p.J, out f);
                GarbageTruck.WayAt(back, Seg(age, 8.8, 14.0), out p.Di, out p.Dj);
                p.Face = f; p.Walking = true;
            }
            else { p.I = Way[0][0]; p.J = Way[0][1]; p.Face = Facing.Left; p.Di = 0; p.Dj = -1; p.Shown = age < 14.8; }
            return p;
        }
    }

    /// <summary>What the dumpster holds, and the pickups of the garbage truck.</summary>
    sealed class WorldLife
    {
        public const int Capacity = 12;
        public int Bags;                       // bags of rubbish in the dumpster
        int emptiedSlot = -1;

        public void Add(int bags) { Bags = Math.Min(Capacity, Bags + bags); }

        /// <summary>Called with the time of day and a number for the day; the dumpster is empty from the moment the truck has emptied it.</summary>
        public void Step(double hour, int dayKey)
        {
            double age;
            int slot = GarbageTruck.Slot(hour, out age);
            if (slot < 0) return;
            int key = dayKey * 4 + slot;
            if (age >= GarbageTruck.EmptyAt && emptiedSlot != key) { emptiedSlot = key; Bags = 0; }
        }
    }
}
