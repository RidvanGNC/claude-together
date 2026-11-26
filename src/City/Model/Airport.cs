// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The airport: a walled compound that fills the seven by two lots at the top of the map (see docs/rework/04-havalimani.md). It has a runway along i with a parallel taxiway, an apron, the
    /// terminal on the south side (landside faces the city), hangars in the west, the tower and a car park in the east. Pure rules: where every kind of ground lies. The streets that reach the
    /// compound go in through portals in its south wall (row <see cref="WallJ"/>); what happens behind the wall is never drawn.
    /// </summary>
    static class Airport
    {
        /// <summary>The compound, in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including).</summary>
        public const int I0 = -9, I1 = 54, J0 = -36, J1 = -18;
        /// <summary>The row of the south wall.</summary>
        public const int WallJ = -19;
        /// <summary>Where the south face of the wall stands (tiles): the wall is 0.45 tile thick and fills the north part of the row.</summary>
        public const double FaceJ = -18.55;

        /// <summary>The lots of the airport: the blocks i = -1 to 5 in the rows j = -4 and -3.</summary>
        public static bool LotIn(int bi, int bj) { return bi >= -1 && bi <= 5 && (bj == -4 || bj == -3); }

        public static bool Inside(int i, int j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        public static bool Inside(double i, double j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        // the runway lies along i (landing towards +i, take-off towards -i)
        public const int RunwayI0 = -6, RunwayI1 = 43, RunwayJ0 = -35, RunwayJ1 = -33;       // tiles, both ends included
        public const int TaxiI0 = -7, TaxiI1 = 43, TaxiJ0 = -31, TaxiJ1 = -30;
        public const int ConnectJ = -32;                                                       // the row between the runway and the taxiway: the exits cross it
        public static readonly int[] ExitI = { 3, 4, 30, 31, 41, 42 };                         // the columns of the exit taxiways (west, east, and the line-up one at the east end)
        /// <summary>The columns of the stands on the apron (the aircraft park there nose to the terminal, in the middle of the tile).</summary>
        public static readonly int[] StandColumns = { 14, 21, 28, 35 };
        public const int ApronI0 = -7, ApronI1 = 41, ApronJ0 = -29, ApronJ1 = -24;
        public const int PlazaI0 = 6, PlazaI1 = 41, PlazaJ0 = -23, PlazaJ1 = -20;           // landside, under and in front of the terminal
        public const int ParkI0 = 44, ParkI1 = 52, ParkJ0 = -28, ParkJ1 = -20;
        public const int FuelI0 = 44, FuelI1 = 52, FuelJ0 = -35, FuelJ1 = -30;

        /// <summary>The ground of a tile of the compound (what the map model stores there).</summary>
        public static Ground GroundAt(int i, int j)
        {
            if (j == WallJ) return Ground.Slab;                                               // the foot of the wall
            bool onTaxiRows = j >= TaxiJ0 && j <= TaxiJ1;
            if (j >= RunwayJ0 && j <= RunwayJ1 && i >= RunwayI0 && i <= RunwayI1) return Ground.Runway;
            if (j == ConnectJ)
            {
                foreach (int e in ExitI) if (i == e) return Ground.Taxiway;
                return Ground.Grass;
            }
            if (onTaxiRows && i >= TaxiI0 && i <= TaxiI1) return Ground.Taxiway;
            if (j >= ApronJ0 && j <= ApronJ1 && i >= ApronI0 && i <= ApronI1) return Ground.Apron;
            if (j >= PlazaJ0 && j <= PlazaJ1 && i >= PlazaI0 && i <= PlazaI1) return Ground.Plaza;
            if (j >= PlazaJ0 && j <= PlazaJ1 && i >= -8 && i <= 5) return Ground.Slab;       // round the hangars
            if (j >= -26 && j <= -24 && i >= 42 && i <= 43) return Ground.Slab;               // under the tower
            if (j >= ParkJ0 && j <= ParkJ1 && i >= ParkI0 && i <= ParkI1) return Ground.Parking;
            if (j >= FuelJ0 && j <= FuelJ1 && i >= FuelI0 && i <= FuelI1) return Ground.Slab;
            return Ground.Grass;
        }

        /// <summary>One lamp of the airfield: where it stands (tiles), its kind (0 runway edge, white; 1 threshold, green; 2 runway end, red; 3 centre line, white; 4 taxiway edge, blue; 5 taxiway centre, green).</summary>
        public sealed class Lamp { public double I, J; public int Kind; }

        static List<Lamp> lamps;

        /// <summary>The lamps of the runway and the taxiways (they burn at night, brighter while an aircraft uses the runway).</summary>
        public static List<Lamp> Lamps()
        {
            if (lamps != null) return lamps;
            List<Lamp> l = new List<Lamp>();
            double rI0 = RunwayI0, rI1 = RunwayI1 + 1, rJ0 = RunwayJ0, rJ1 = RunwayJ1 + 1, cj = (rJ0 + rJ1) / 2;
            Action<double, double, int> add = delegate(double i, double j, int k) { Lamp a = new Lamp(); a.I = i; a.J = j; a.Kind = k; l.Add(a); };
            for (double i = rI0 + 1; i < rI1; i += 2) { add(i, rJ0 + 0.16, 0); add(i, rJ1 - 0.16, 0); }          // the edges
            for (double i = rI0 + 2; i < rI1 - 1; i += 1.6) add(i, cj, 3);                                       // the centre line
            for (double j = rJ0 + 0.3; j < rJ1; j += 0.5) { add(rI0 + 0.12, j, 1); add(rI1 - 0.12, j, 2); }       // the green threshold lights, the red lights of the end
            for (double i = TaxiI0 + 1; i < TaxiI1 + 1; i += 3) { add(i, TaxiJ0 + 0.12, 4); add(i, TaxiJ1 + 0.88, 4); }
            for (double i = TaxiI0 + 1.5; i < TaxiI1 + 1; i += 2.5) add(i, TaxiJ0 + 1.0, 5);
            lamps = l;
            return l;
        }

        /// <summary>True for the ground aircraft use (the compound's locked ground: nothing may be built on it).</summary>
        public static bool IsAirfield(Ground g) { return g == Ground.Runway || g == Ground.Taxiway || g == Ground.Apron; }
    }
}
