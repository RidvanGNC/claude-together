// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The cargo port in the east of the sea front (docs/rework/10, phase 18): a broad quay built out into the water. Ships lie along its west side, so that the quay and everything on it
    // stands in front of them. Pure logic.
    sealed partial class SeaSheet
    {
        public const int PortI0 = 56, PortI1 = Dim, PortJ0 = 27, PortJ1 = 82;       // the west side is where the ships lie

        /// <summary>True on the made ground of the port.</summary>
        public static bool OnPort(double i, double j) { return i >= PortI0 && i < PortI1 && j >= PortJ0 && j < PortJ1; }

        void PortGround()
        {
            Fill(PortI0, PortJ0, PortI1, PortJ1, AnnexGround.Concrete);
            // the bollards the ships make fast to, the floodlights, and the arm that fills the tankers
            for (double j = PortShow.StopJ - 15; j <= PortShow.StopJ + 15.1; j += 5) Put(AnnexKind.Bollard, PortI0 + 0.25, j - 0.2, PortI0 + 0.65, j + 0.2, 9, 1, true);
            foreach (double j in new[] { 53.0, 78.0 }) Put(AnnexKind.FloodMast, 79.2, j - 0.3, 79.8, j + 0.3, 160, 0, true);
            Put(AnnexKind.FloodMast, 75.1, 34.2, 75.7, 34.8, 160, 0, true);
            Put(AnnexKind.LoadingArm, PortI0 + 0.9, PortShow.StopJ + 1.9, PortI0 + 1.9, PortShow.StopJ + 2.9, 70, 0, true);
            // the stacks that wait: two rows of blocks east of the yard, and the one the reach stacker works at in the south
            for (int block = 0; block < 8; block++)
                for (int side = 0; side < 2; side++)
                    Put(AnnexKind.ContainerStack, 83 + side * 6, 44 + block * 4.6, 87.8 + side * 6, 47.6 + block * 4.6, 54, 11 + block * 2 + side, true);
            Put(AnnexKind.ContainerStack, 62, PortYard.StackerJ - 1.8, 66, PortYard.StackerJ + 1.8, 54, 71, true);
            Place("Cargo port", 74, 56, 90);
        }
    }

    /// <summary>One of the ships of the port at a moment.</summary>
    struct Ship
    {
        public bool Visible, Moored, Working;
        public double I, J;                            // its middle; its bow points towards -j, into the harbour
        public double Speed;
        public double Ropes;                           // 0 none .. 1 made fast
        public int Kind, Line;                         // PortShow.Container, Bulk or Tanker; which made-up shipping line
        public double Work;                            // how far through its cargo, 0 .. 1
    }

    /// <summary>A tug or the pilot's boat at a moment.</summary>
    struct Tug
    {
        public bool Visible, Pushing;
        public double I, J;
        public int Heading;                            // 0 bow towards -j, 1 towards +j, 2 towards +i (its nose against the ship)
        public double Speed;
    }

    /// <summary>
    /// What moves in the port, all of it a pure function of the seconds of the day. One berth, one ship: every <see cref="Period"/> seconds a ship comes up from the south with two tugs
    /// beside it and the pilot's boat, slows, is pushed to the quay and made fast; the tugs draw off and go; the cargo is worked; the tugs come back, the ropes are let go and the ship
    /// backs out. A container ship, a bulk carrier, another container ship and a tanker take turns.
    /// </summary>
    static class PortShow
    {
        public const double Period = 480, Long = 28, Beam = 7;
        public const double BerthI = SeaSheet.PortI0 - Beam / 2 - 0.3, StopJ = 60, From = 118;
        public const double Arrive = 70, RopesDone = 90, WorkEnd = 380, Leave = 400, Gone = 70;
        public const int Container = 0, Bulk = 1, Tanker = 2, Lines = 4;
        public const int Tugs = 3;                     // two tugs and the pilot's boat (number 2)
        public const double TugLong = 3.6, TugBeam = 1.7;

        public static readonly string[] Line = { "marnova", "corvessa", "talvenor", "ostravel" };

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static long Index(long n) { long day = (long)(86400 / Period); return ((n % day) + day) % day; }
        static double Clamp(double u) { return u < 0 ? 0 : u > 1 ? 1 : u; }
        static double Ease(double u) { u = Clamp(u); return u * u * (3 - 2 * u); }

        public static long Current(double seconds) { return (long)Math.Floor(seconds / Period); }
        public static int KindOf(long n) { int k = (int)(Index(n) % 4); return k == 1 ? Bulk : (k == 3 ? Tanker : Container); }
        public static int LineOf(long n) { return (int)((Index(n) * 3 + Index(n) / 4) % Lines); }

        public static Ship At(double seconds)
        {
            long n = Current(seconds);
            double t = seconds - n * Period;
            Ship s = new Ship();
            s.Kind = KindOf(n); s.Line = LineOf(n);
            if (t >= Leave + Gone) return s;
            s.Visible = true;
            s.I = BerthI;
            double d = From - StopJ;
            if (t < Arrive)
            {
                double u = 1 - t / Arrive;
                s.J = StopJ + d * u * u;
                s.Speed = 2 * d * u / Arrive;
            }
            else if (t < Leave) { s.J = StopJ; s.Moored = true; }
            else
            {
                double u = (t - Leave) / Gone;
                s.J = StopJ + d * u * u;
                s.Speed = 2 * d * u / Gone;
            }
            if (s.Moored)
            {
                s.Ropes = Clamp(Math.Min((t - Arrive) / (RopesDone - Arrive), (Leave - t) / (Leave - WorkEnd)));
                s.Working = t >= RopesDone && t < WorkEnd;
                s.Work = Clamp((t - RopesDone) / (WorkEnd - RopesDone));
            }
            return s;
        }

        // how long a tug takes to draw off from the ship and to go (and the same the other way round)
        const double Wait = 6, Draw = 14, Run = 56, TugLane = 39.8, PilotLane = 43.2;      // where they go up and down, clear of the lighthouse

        /// <summary>Tug 0 (aft), tug 1 (forward) or the pilot's boat (2).</summary>
        public static Tug TugAt(int k, double seconds)
        {
            long n = Current(seconds);
            double t = seconds - n * Period;
            Tug g = new Tug();
            Ship s = At(seconds);
            bool pilot = k == 2;
            double side = pilot ? Beam / 2 + 1.5 : Beam / 2 + TugLong / 2 + 0.1;
            double along = pilot ? 0 : (k == 0 ? 8.5 : -8.5);
            // how it goes away after the ship has come, and comes back before the ship leaves
            double leaveAt = pilot ? Arrive + 2 : Arrive + Wait, backAt = Leave - Draw - Run - Wait;
            if (t < leaveAt)
            {
                if (!s.Visible) return g;
                g.Visible = true; g.I = s.I - side; g.J = s.J + along;
                g.Pushing = !pilot; g.Heading = pilot ? 0 : 2; g.Speed = s.Speed;
                return g;
            }
            double out_ = t - leaveAt, home = BerthI - side, far = From + Long / 2 + 6 + along - StopJ, lane = pilot ? PilotLane : TugLane;
            if (out_ < Draw + Run) { Away(ref g, out_, home, lane, StopJ + along, far, false); return g; }
            if (pilot) return g;                        // the pilot is not needed to leave
            double in_ = t - backAt;
            if (in_ >= 0 && t < Leave - Wait) { Away(ref g, Draw + Run - in_, home, lane, StopJ + along, far, true); return g; }
            if (t >= Leave - Wait && s.Visible)
            {
                g.Visible = true; g.I = s.I - side; g.J = s.J + along;
                g.Pushing = true; g.Heading = 2; g.Speed = s.Speed;
            }
            return g;
        }

        // `time` seconds after leaving the ship's side (or before getting back to it): first straight out to the west, then away to the south
        static void Away(ref Tug g, double time, double home, double lane, double j, double far, bool coming)
        {
            if (time > Draw + Run) return;
            g.Visible = true;
            if (time < Draw)
            {
                g.I = home + (lane - home) * Ease(time / Draw); g.J = j;
                g.Heading = 2; g.Speed = (home - lane) / Draw;
                return;
            }
            double u = (time - Draw) / Run;
            g.I = lane; g.J = j + far * u * u;
            g.Heading = coming ? 0 : 1; g.Speed = 2 * far * u / Run;
        }
    }
}
