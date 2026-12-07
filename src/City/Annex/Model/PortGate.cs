// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The landward side of the port (docs/rework/10, phase 18c): the lorries' road with its gate, weighbridge, customs scanner, loading dock and way out, the forklift at the dock.
    // A pure function of the seconds of the day. Pure logic.

    /// <summary>A lorry at a moment: the cab and what it draws, each with its middle and its heading (0 towards -i, 1 towards +j, 2 towards +i).</summary>
    struct PortLorry
    {
        public bool Visible, Moving;
        public double I, J, TrailerI, TrailerJ;
        public int Heading, TrailerHeading;
        public bool Container;                  // else a closed body
        public int Colour;
    }

    /// <summary>
    /// The lorries come from beyond the east edge, drive west past the gate and over the weighbridge, turn south through the customs scanner, turn east to the loading dock and leave.
    /// They stand at places twelve tiles apart and all move on together, so none ever meets another.
    /// </summary>
    static class PortGate
    {
        public const double Period = 24, Dwell = 15, Step = 12;
        public const int Stations = 8;                                  // a lorry is seen while its age is 0 .. 7
        public const double InJ = 30, OutJ = 39, TurnI = 61, StartI = 103;
        public const double CabLong = 1.1, TrailerLong = 3.6, Wide = 0.84, Behind = 2.4;
        public const double GateI = 77.6, ExitI = 87.5, ScannerJ = 33.5, DockJ = 37.7;
        const double Bend1 = StartI - TurnI, Bend2 = Bend1 + (OutJ - InJ);

        static double Clamp(double u) { return u < 0 ? 0 : u > 1 ? 1 : u; }
        static double Ease(double u) { u = Clamp(u); return u * u * (3 - 2 * u); }

        /// <summary>Where s tiles along the road is, and which way it runs there.</summary>
        public static void Road(double s, out double i, out double j, out int heading)
        {
            if (s <= Bend1) { i = StartI - s; j = InJ; heading = 0; }
            else if (s <= Bend2) { i = TurnI; j = InJ + (s - Bend1); heading = 1; }
            else { i = TurnI + (s - Bend2); j = OutJ; heading = 2; }
        }

        static void Time(double seconds, out long n, out double t)
        {
            n = (long)Math.Floor(seconds / Period);
            t = seconds - n * Period;
        }

        /// <summary>The lorry that came `age` periods ago (0 the newest).</summary>
        public static PortLorry Lorry(int age, double seconds)
        {
            long n; double t;
            Time(seconds, out n, out t);
            long day = (long)(86400 / Period);
            int one = (int)((((n - age) % day) + day) % day);
            double go = Ease((t - Dwell) / (Period - Dwell));
            double s = Step * (age + go);
            PortLorry l = new PortLorry();
            l.Visible = age >= 0 && age < Stations;
            l.Moving = t > Dwell;
            Road(s, out l.I, out l.J, out l.Heading);
            Road(s - Behind, out l.TrailerI, out l.TrailerJ, out l.TrailerHeading);
            l.Container = one % 3 != 2;
            l.Colour = City.Hash(one, 3, 8171) % PortYard.Colours;
            return l;
        }

        /// <summary>The ground a part of a lorry takes: i0, i1, j0, j1.</summary>
        public static double[] Footprint(double i, double j, int heading, double length)
        {
            double a = heading == 1 ? Wide / 2 : length / 2, b = heading == 1 ? length / 2 : Wide / 2;
            return new[] { i - a, i + a, j - b, j + b };
        }

        // raised before the lorry at the barrier sets off, lowered when it has gone through
        static double Lift(double seconds, double down, double shut)
        {
            long n; double t;
            Time(seconds, out n, out t);
            return Math.Min(Ease((t - (Dwell - 2)) / 2), 1 - Ease((t - down) / (shut - down)));
        }

        public static double InBarrier(double seconds) { return Lift(seconds, 21, 23); }
        public static double OutBarrier(double seconds) { return Lift(seconds, 22.5, 24); }

        public const double ForkNear = 66, ForkFar = 72.6, ForkCycle = 14;

        /// <summary>The forklift at the loading dock: where it is, which way it goes (+1 or -1) and whether it carries a pallet.</summary>
        public static void Forklift(double seconds, out double i, out int way, out bool loaded)
        {
            double t = seconds % ForkCycle;
            if (t < 0) t += ForkCycle;
            if (t < 5.5) { i = ForkFar + (ForkNear - ForkFar) * Ease(t / 5.5); way = -1; loaded = true; }
            else if (t < 7) { i = ForkNear; way = -1; loaded = t < 6.25; }
            else if (t < 12.5) { i = ForkNear + (ForkFar - ForkNear) * Ease((t - 7) / 5.5); way = 1; loaded = false; }
            else { i = ForkFar; way = 1; loaded = t >= 13.25; }
        }
    }

    sealed partial class SeaSheet
    {
        // the buildings and the fence between the lorries' two lanes and round them
        void PortLandward()
        {
            Put(AnnexKind.PortWarehouse, 64, 32.2, 73.5, 36.8, 62, 1, true);
            Put(AnnexKind.PortWarehouse, 77, 32.2, 86, 36.8, 62, 2, true);
            Put(AnnexKind.PortTower, 89, 32.0, 91.4, 34.4, 178, 0, true);
            Put(AnnexKind.PortOffice, 88, 34.8, 95.4, 37.2, 66, 0, true);
            Put(AnnexKind.PortOffice, 57, 33, 59.4, 37.4, 48, 1, true);                     // customs
            Put(AnnexKind.PortBooth, 78.0, 28.0, 79.6, 29.2, 34, 0, true);                  // the guard at the way in
            Put(AnnexKind.PortBooth, 71.6, 28.0, 73.2, 29.2, 34, 1, true);                  // the weighbridge
            Put(AnnexKind.PortBooth, 85.6, 40.0, 87.2, 41.2, 34, 2, true);                  // the guard at the way out
            foreach (double i in new[] { 59.8, 62.2 }) Put(AnnexKind.PortScanner, i - 0.18, PortGate.ScannerJ - 0.3, i + 0.18, PortGate.ScannerJ + 0.3, 58, 0, true);
            Put(AnnexKind.Pallets, 73.8, 37.2, 74.8, 38.2, 20, 0, true);
            Put(AnnexKind.Pallets, 63.4, 37.2, 64.4, 38.2, 20, 1, true);
            for (double i = PortI0; i < PortI1; i += 5) Put(AnnexKind.PortFence, i, 27.15, Math.Min(PortI1, i + 5), 27.35, 22, 0, true);
            for (double j = 27.4; j < 39.6; j += 4) Put(AnnexKind.PortFence, PortI0 + 0.1, j, PortI0 + 0.3, Math.Min(39.8, j + 4), 22, 1, true);
        }

        /// <summary>The people who work on the quay and in the yard; none of them has to cross a lane.</summary>
        void PortWalkers(List<AnnexWalker> l)
        {
            Walk(l, Way(63, 31.4, 87, 31.4), 3, 0.5, Casting.Docker, 9841, 0, 24);            // between the lorries and the warehouses
            Walk(l, Way(58.2, 44.5, 58.2, 76.5), 4, 0.4, Casting.Docker, 9851, 0, 24);        // the lashers on the quay
            Walk(l, Way(78.4, 45, 78.4, 70), 2, 0.45, Casting.Docker, 9861, 0, 24);           // in the yard
            Walk(l, Way(58.7, 52, 58.7, 67), 2, 0.25, Casting.Seafarer, 9871, 6, 22);         // officers from the ships
        }
    }
}
