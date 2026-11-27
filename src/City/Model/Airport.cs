// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The airport: a walled compound that fills the seven by two lots at the top of the map (see docs/rework/04-havalimani.md). It has a runway along i with a parallel taxiway, an apron, the
    /// hall of the waiting passengers behind it, the main lobby on the landside (it stands in the south wall), hangars in the west, the tower and a car park in the east. Pure rules: where
    /// every kind of ground lies. A flat wall closes the south side (row <see cref="WallJ"/>), the east side (column <see cref="EastWallI"/>) and the west side; in front of the south wall lies the
    /// <see cref="Forecourt"/>. No street goes into the compound.
    /// </summary>
    static class Airport
    {
        /// <summary>The compound, in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including).</summary>
        public const int I0 = -9, I1 = 54, J0 = -54, J1 = -27;
        /// <summary>The row of the south wall.</summary>
        public const int WallJ = -28;
        /// <summary>Where the south face of the wall stands (tiles): the wall is 0.45 tile thick and fills the north part of the row.</summary>
        public const double FaceJ = -27.55;

        /// <summary>The column of the east wall (it runs along j from the north edge to the south wall), and where its east face stands.</summary>
        public const int EastWallI = 53;
        public const double EastFaceI = 54;
        /// <summary>Where the west wall stands (tiles along i): it runs along j in the westmost column, its outer face on the edge of the compound.</summary>
        public const double WestWallAcross = I0 + 0.225;

        /// <summary>The lots of the airport: the blocks i = -1 to 5 in the rows j = -6 to -4.</summary>
        public static bool LotIn(int bi, int bj) { return bi >= -1 && bi <= 5 && bj >= -6 && bj <= -4; }

        public static bool Inside(int i, int j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        public static bool Inside(double i, double j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        // the runway lies along i (landing towards +i, take-off towards -i)
        public const int RunwayI0 = -6, RunwayI1 = 43, RunwayJ0 = -53, RunwayJ1 = -51;       // tiles, both ends included
        public const int TaxiI0 = -7, TaxiI1 = 43, TaxiJ0 = -49, TaxiJ1 = -48;
        public const int ConnectJ = -50;                                                       // the row between the runway and the taxiway: the exits cross it
        public static readonly int[] ExitI = { 3, 4, 30, 31, 41, 42 };                         // the columns of the exit taxiways (west, east, and the line-up one at the east end)
        /// <summary>The columns of the stands on the apron (the aircraft park there nose to the terminal, in the middle of the tile).</summary>
        public static readonly int[] StandColumns = { 14, 21, 28, 35 };
        public const int ApronI0 = -7, ApronI1 = 41, ApronJ0 = -47, ApronJ1 = -42;
        public const int PlazaI0 = 6, PlazaI1 = 41, PlazaJ0 = -41, PlazaJ1 = -38;               // the passengers' hall (the old terminal) stands here
        /// <summary>The landside between the passengers' hall and the south wall: the main lobby stands there, linked to it.</summary>
        public const int LandJ0 = -37, LandJ1 = -29;           // landside, under and in front of the terminal
        public const int ParkI0 = 44, ParkI1 = 52, ParkJ0 = -46, ParkJ1 = -29;
        public const int FuelI0 = 44, FuelI1 = 52, FuelJ0 = -53, FuelJ1 = -48;

        /// <summary>The ground of a tile of the compound (what the map model stores there).</summary>
        public static Ground GroundAt(int i, int j)
        {
            if (j == WallJ || i == EastWallI || i == I0) return Ground.Slab;                  // the foot of the walls
            if (j >= LandJ0 && j <= LandJ1)
            {
                foreach (int r in Forecourt.HangarRoadI) if (i >= r - 1 && i < r + 1) return Ground.Road;        // from the gates to the hangars
                if (i >= Forecourt.LobbyI0 - 1 && i <= Forecourt.LobbyI1) return Ground.Plaza;                  // round the lobby
            }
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
            if (j >= PlazaJ0 && j <= LandJ1 && i >= -8 && i <= 7) return Ground.Slab;           // round the hangars
            if (j >= -44 && j <= -42 && i >= 42 && i <= 43) return Ground.Slab;               // under the tower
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
