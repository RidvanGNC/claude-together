// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>Where the launch of the shuttle stands in a moment.</summary>
    sealed class LaunchPose
    {
        public double Into;               // seconds into the cycle
        public double ToLaunch;           // seconds until the next lift off
        public double Arm;                // the crew arm of the service tower: 0 at the shuttle, 1 swung away
        public double Cap;                // the vent hood over the tank: 0 on it, 1 lifted off
        public bool Venting;              // white vapour from the tank
        public double Engines, Boosters;  // how strongly the main engines and the boosters burn, 0 to 1
        public bool Standing;             // there is a shuttle to be seen (on the pad, climbing or rolling out)
        public double Altitude;           // how high it has climbed (pixels)
        public double UnitI;              // where the launch platform stands along the way of the crawler (its middle, tiles)
        public bool Moving;               // the platform rolls
        public double Smoke, Spread;      // the cloud at the pad: how thick (0 to 1) and how far it has spread (0 to 1)
        public double Trail;              // the trail of smoke left in the sky, 0 to 1
        public double Door;               // the great door of the assembly building: 0 shut, 1 open
        public bool Lifted { get { return Altitude > 0.5; } }
    }

    /// <summary>One thing that moves along: where it is, and which way it looks.</summary>
    struct AnnexMover
    {
        public double I, J, Z;
        public double Di, Dj;
        public double Walked;
        public bool Moving;
    }

    /// <summary>A car on one of the two roads of the new places.</summary>
    struct AnnexCar
    {
        public double I, J;
        public int Axis, Dir, Kind, Style;
    }

    /// <summary>
    /// Everything that happens in the new places, as pure functions of the time (seconds of the day): the launch, the clock and its strikes, the traffic of the two
    /// roads, the helicopter, the radar, the truck at the gate of the base, the soldiers at drill, the forklift, the boxes on the belt and the people.
    /// </summary>
    static class AnnexShow
    {
        public const double LaunchEvery = 300, LiftOff = 200, Climb = 30, Gone = 230, RollFrom = 240, RollTo = 282;
        public const double RollStart = 8.2;                    // where the platform comes out of the assembly building
        public const double Accel = 7.0;

        static double Clamp(double v) { return v < 0 ? 0 : (v > 1 ? 1 : v); }
        static double Ramp01(double u, double a, double b) { return Clamp((u - a) / (b - a)); }
        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }

        public static LaunchPose Launch(double seconds)
        {
            LaunchPose p = new LaunchPose();
            double u = Mod(seconds, LaunchEvery);
            p.Into = u;
            p.ToLaunch = u < LiftOff ? LiftOff - u : LaunchEvery - u + LiftOff;
            // the arm and the hood go before the engines start and come back when the next shuttle stands there
            if (u < 182) p.Arm = Ramp01(u, 170, 182); else p.Arm = 1 - Ramp01(u, 285, 297);
            if (u < 190) p.Cap = Ramp01(u, 180, 188); else p.Cap = 1 - Ramp01(u, 288, 296);
            p.Venting = (u >= 60 && u < 194) || u >= 297 || u < 4;
            p.Engines = u < Gone ? Ramp01(u, 194, 197) : 0;
            p.Boosters = u >= LiftOff && u < Gone ? 1 : 0;
            p.Altitude = u >= LiftOff && u < Gone ? 0.5 * Accel * (u - LiftOff) * (u - LiftOff) : 0;
            p.Standing = u < Gone || u >= RollFrom;
            // the platform: at the pad, back to the building when empty, and out again with the next shuttle on it
            double pad = AnnexMap.PadI;
            if (u < Gone) p.UnitI = pad;
            else if (u < RollFrom) { p.UnitI = pad + (RollStart - pad) * Ramp01(u, Gone, RollFrom - 1); p.Moving = u < RollFrom - 1; }
            else { p.UnitI = RollStart + (pad - RollStart) * Ramp01(u, RollFrom + 1, RollTo); p.Moving = u > RollFrom + 1 && u < RollTo; }
            p.Door = u < RollFrom + 14 ? Ramp01(u, Gone - 4, Gone + 3) : 1 - Ramp01(u, RollFrom + 14, RollFrom + 22);
            if (u >= 195 && u < 252) { p.Smoke = Math.Min(Ramp01(u, 195, 200), 1 - Ramp01(u, 222, 252)); p.Spread = Ramp01(u, 195, 226); }
            if (u >= LiftOff + 2 && u < 262) p.Trail = Math.Min(Ramp01(u, LiftOff + 2, LiftOff + 9), 1 - Ramp01(u, 232, 262));
            return p;
        }

        /// <summary>The countdown as the board shows it: "T-03:20", and after the lift off "T+00:12" until the pad is clear.</summary>
        public static string Countdown(LaunchPose p)
        {
            bool after = p.Into >= LiftOff && p.Into < Gone;
            int s = after ? (int)(p.Into - LiftOff) : (int)Math.Ceiling(p.ToLaunch - 1e-6);
            return (after ? "T+" : "T-") + (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }

        // ---------- the clock tower ----------

        /// <summary>The hands of the clock as parts of a turn from twelve, clockwise.</summary>
        public static void Hands(double seconds, out double hour, out double minute, out double second)
        {
            double s = Mod(seconds, 86400);
            second = Math.Floor(s % 60) / 60.0;
            minute = (s % 3600) / 3600.0;
            hour = (s % 43200) / 43200.0;
        }

        public const double StrokeLong = 2.0, QuarterLong = 3.0;

        /// <summary>
        /// The bell: how long ago the stroke it swings with began (negative when it is quiet) and which stroke of how many it is. On the full hour it strikes the hour,
        /// one stroke every two seconds; on the quarters it swings once.
        /// </summary>
        public static double Bell(double seconds, out int stroke, out int strokes)
        {
            double s = Mod(seconds, 86400), into = s % 900;
            stroke = 0; strokes = 0;
            if (s % 3600 < 900)
            {
                int hour = (int)(s / 3600) % 12; if (hour == 0) hour = 12;
                double t = s % 3600;
                if (t < hour * StrokeLong) { strokes = hour; stroke = (int)(t / StrokeLong) + 1; return t % StrokeLong; }
                return -1;
            }
            if (into < QuarterLong) { strokes = 1; stroke = 1; return into; }
            return -1;
        }

        public const double FlightLong = 9.0;

        /// <summary>The pigeons of the square: how long they have been in the air (negative while they sit). They fly up when the bell begins.</summary>
        public static double Pigeons(double seconds)
        {
            double into = Mod(seconds, 900);
            return into < FlightLong ? into : -1;
        }

        // ---------- the roads ----------

        public const double CarSpeed = 2.5;
        public const double Lap = 52;                           // from -4 to 48 and round again
        static readonly double[] Phase = { 0, 26, 0, 26, 13, 39, 13, 39 };
        static readonly int[] CarKinds = { 0, 12, 7, 1, 8, 2, 3, 9 };

        /// <summary>
        /// The eight cars: two in each lane. Both lanes of a road pass the crossing at the same moments, and the other road's a quarter of the way round later, so
        /// that no two ever meet in the middle.
        /// </summary>
        public static AnnexCar Car(int k, double seconds)
        {
            AnnexCar c = new AnnexCar();
            c.Axis = k < 4 ? 0 : 1;
            c.Dir = (k / 2) % 2 == 0 ? 1 : -1;
            double s = Mod(seconds * CarSpeed + Phase[k], Lap);
            double along = c.Dir > 0 ? -AnnexMap.Margin + s : AnnexMap.Size + AnnexMap.Margin - s;
            // the traffic keeps to the right
            if (c.Axis == 0) { c.I = along; c.J = c.Dir > 0 ? AnnexMap.RoadB - 0.5 : AnnexMap.RoadA + 0.5; }
            else { c.J = along; c.I = c.Dir > 0 ? AnnexMap.RoadA + 0.5 : AnnexMap.RoadB - 0.5; }
            c.Kind = CarKinds[k]; c.Style = k * 3 + 1;
            return c;
        }

        public const int Cars = 8;

        // ---------- the base ----------

        public const double HeliEvery = 80;
        public const double HeliHigh = 78;
        const double CircleI = 35.8, CircleJ = 11.2;

        /// <summary>The helicopter: it stands, starts its rotor, climbs, flies a circle over the base, comes down and stops.</summary>
        public static AnnexMover Heli(double seconds, out double rotor)
        {
            double u = Mod(seconds, HeliEvery);
            AnnexMover m = new AnnexMover();
            double r = Math.Sqrt((AnnexMap.HeliI - CircleI) * (AnnexMap.HeliI - CircleI) + (AnnexMap.HeliJ - CircleJ) * (AnnexMap.HeliJ - CircleJ));
            double a0 = Math.Atan2(AnnexMap.HeliJ - CircleJ, AnnexMap.HeliI - CircleI);
            rotor = u < 22 ? 0 : u < 30 ? Ramp01(u, 22, 28) : u < 70 ? 1 : 1 - Ramp01(u, 70, 77);
            m.I = AnnexMap.HeliI; m.J = AnnexMap.HeliJ;
            double turn = Smooth(Ramp01(u, 36, 62));
            if (u >= 36 && u < 62) { double a = a0 + turn * 2 * Math.PI; m.I = CircleI + Math.Cos(a) * r; m.J = CircleJ + Math.Sin(a) * r; }
            double heading = a0 + turn * 2 * Math.PI + Math.PI / 2;
            m.Di = Math.Cos(heading); m.Dj = Math.Sin(heading);
            m.Z = u < 30 ? 0 : u < 36 ? HeliHigh * Smooth(Ramp01(u, 30, 36)) : u < 62 ? HeliHigh : u < 70 ? HeliHigh * (1 - Smooth(Ramp01(u, 62, 70))) : 0;
            m.Moving = m.Z > 0.5;
            return m;
        }

        static double Smooth(double t) { return t * t * (3 - 2 * t); }

        /// <summary>Which way the radar dish looks (radians).</summary>
        public static double Radar(double seconds) { return Mod(seconds * 0.9, 2 * Math.PI); }

        public const double GateEvery = 46;

        /// <summary>A truck goes from the vehicle park out to the gate, waits for the barrier, noses out, and backs in again. <paramref name="barrier"/>: 0 down, 1 up.</summary>
        public static AnnexMover GateTruck(double seconds, out double barrier)
        {
            double u = Mod(seconds, GateEvery);
            const double home = 13.4, stop = 17.4, outside = 19.9;
            AnnexMover m = new AnnexMover();
            m.I = AnnexMap.GateI; m.Di = 0; m.Dj = 1;
            if (u < 6) m.J = home;
            else if (u < 12) { m.J = home + (stop - home) * Smooth(Ramp01(u, 6, 12)); m.Moving = true; }
            else if (u < 16) m.J = stop;
            else if (u < 21) { m.J = stop + (outside - stop) * Smooth(Ramp01(u, 16, 21)); m.Moving = true; }
            else if (u < 27) m.J = outside;
            else if (u < 40) { m.J = outside + (home - outside) * Smooth(Ramp01(u, 27, 40)); m.Moving = true; }
            else m.J = home;
            barrier = u < 12 ? 0 : u < 33 ? Ramp01(u, 12, 15) : 1 - Ramp01(u, 33, 36);
            return m;
        }

        public const int Soldiers = 12;
        const double MarchSpeed = 0.75, MarchFrom = 9.6, MarchTo = 14.4, Halt = 3;

        /// <summary>The squad of twelve at drill: three files marching up and down the square, with a halt and an about turn at each end.</summary>
        public static AnnexMover Soldier(int k, double seconds)
        {
            double leg = (MarchTo - MarchFrom) / MarchSpeed, u = Mod(seconds, 2 * (leg + Halt));
            AnnexMover m = new AnnexMover();
            double front; bool down;
            if (u < leg) { front = MarchFrom + u * MarchSpeed; down = true; m.Moving = true; }
            else if (u < leg + Halt) { front = MarchTo; down = u < leg + Halt / 2; }
            else if (u < 2 * leg + Halt) { front = MarchTo - (u - leg - Halt) * MarchSpeed; down = false; m.Moving = true; }
            else { front = MarchFrom; down = u >= 2 * leg + Halt * 1.5; }
            int file = k % 3, rank = k / 3;
            m.I = 34.0 + file * 0.85;
            m.J = front + rank * 0.6;
            m.Di = 0; m.Dj = down ? 1 : -1;
            m.Walked = u * MarchSpeed;
            return m;
        }

        // ---------- the factories ----------

        public const double ForkEvery = 26;

        /// <summary>The forklift: it takes a load at the door of the long hall, drives it to the truck, puts it down and comes back empty.</summary>
        public static AnnexMover Forklift(double seconds, out bool loaded)
        {
            double u = Mod(seconds, ForkEvery);
            double[][] way = { new[] { 14.2, 30.0 }, new[] { 14.2, 31.4 }, new[] { 17.6, 31.4 }, new[] { 17.6, 32.1 } };
            AnnexMover m;
            if (u < 3) { m = Along(way, 0); loaded = u > 1.2; }
            else if (u < 12) { m = Along(way, Ramp01(u, 3, 12)); m.Moving = true; loaded = true; }
            else if (u < 15) { m = Along(way, 1); loaded = u < 13.6; }
            else if (u < 24) { m = Along(way, 1 - Ramp01(u, 15, 24)); m.Di = -m.Di; m.Dj = -m.Dj; m.Moving = true; loaded = false; }
            else { m = Along(way, 0); loaded = false; }
            return m;
        }

        public const int Boxes = 5;

        /// <summary>A box on the belt of the food factory: how far along it is (tiles of i), going into the truck at its end.</summary>
        public static double Box(int k, double seconds) { return 12.2 + Mod(seconds * 0.55 + k * 1.2, Boxes * 1.2); }

        // ---------- people ----------

        /// <summary>A way somebody walks round and round: corner points, in tiles.</summary>
        public static AnnexMover Along(double[][] way, double part)
        {
            double total = 0;
            for (int k = 1; k < way.Length; k++) total += Length(way[k - 1], way[k]);
            double left = Clamp(part) * total;
            AnnexMover m = new AnnexMover();
            for (int k = 1; k < way.Length; k++)
            {
                double len = Length(way[k - 1], way[k]);
                if (left <= len || k == way.Length - 1)
                {
                    double t = len < 1e-9 ? 0 : Math.Min(1, left / len);
                    m.I = way[k - 1][0] + (way[k][0] - way[k - 1][0]) * t; m.J = way[k - 1][1] + (way[k][1] - way[k - 1][1]) * t;
                    m.Di = len < 1e-9 ? 0 : (way[k][0] - way[k - 1][0]) / len; m.Dj = len < 1e-9 ? 0 : (way[k][1] - way[k - 1][1]) / len;
                    return m;
                }
                left -= len;
            }
            return m;
        }

        static double Length(double[] a, double[] b) { return Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])); }

        /// <summary>Somebody who walks a closed way at a steady pace, <paramref name="offset"/> tiles ahead, standing a while at its first corner.</summary>
        public static AnnexMover Round(double[][] way, double speed, double offset, double seconds)
        {
            double total = 0;
            for (int k = 1; k < way.Length; k++) total += Length(way[k - 1], way[k]);
            total += Length(way[way.Length - 1], way[0]);
            double[][] closed = new double[way.Length + 1][];
            for (int k = 0; k < way.Length; k++) closed[k] = way[k];
            closed[way.Length] = way[0];
            double walked = Mod(seconds * speed + offset, total);
            AnnexMover m = Along(closed, walked / total);
            m.Moving = true; m.Walked = walked;
            return m;
        }

        /// <summary>The strollers of the square (an octagon round the tower, or a wider one the other way), the workers of the factories, the guards and the technicians.</summary>
        public static double[][] Ring(double ci, double cj, double r, int corners, bool backwards)
        {
            double[][] way = new double[corners][];
            for (int k = 0; k < corners; k++)
            {
                double an = (backwards ? -k : k) * 2 * Math.PI / corners;
                way[k] = new[] { ci + Math.Cos(an) * r, cj + Math.Sin(an) * r };
            }
            return way;
        }
    }
}
