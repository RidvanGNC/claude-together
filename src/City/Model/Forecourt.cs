// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The forecourt of the airport: the row of seven lots between the wall of the airport and the city (see docs/rework/05-hata-ve-on-alan.md). A wide pavement runs along the wall; the main
    /// entrance for people stands in the wall; the tram comes up its street, runs along the forecourt to a stop in front of the entrance and turns round; the buses stop on the road at the
    /// south side. No car comes in here, and none goes into the airport. Pure rules.
    /// </summary>
    static class Forecourt
    {
        /// <summary>The forecourt in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including). South of it lies the road along i with index <see cref="RoadK"/>.</summary>
        public const int I0 = Airport.I0, I1 = Airport.I1, J0 = Airport.J1, J1 = -18;
        public const int Bj = -3;                                              // the row of lots
        public const int RoadK = -2;                                           // the road along its south side (j = -18 and -17)

        public static bool LotIn(int bi, int bj) { return bi >= -1 && bi <= 5 && bj == Bj; }
        public static bool Inside(int i, int j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        // ---------- what is in the wall (tiles along i) ----------

        /// <summary>The main entrance for people.</summary>
        public const int EntranceI0 = 25, EntranceI1 = 32;
        public static double EntranceCentre { get { return (EntranceI0 + EntranceI1) / 2.0; } }
        /// <summary>Where people go in and out of the entrance (the doors).</summary>
        public const double DoorJ = -26.3;
        /// <summary>The wire gates for vehicles in front of the two hangars (shut: no traffic uses them).</summary>
        public static readonly int[] GateI = { -5, 1 };
        public const int GateWidth = 4;

        // ---------- the tram ----------

        /// <summary>The two tracks along the forecourt: the tram runs west on the north one, turns round at <see cref="TramEndI"/> and comes back on the south one.</summary>
        public const double TrackNorth = -23.4, TrackSouth = -22.2, PlatformJ = -22.8;
        public const double TramEndI = 33.0;
        /// <summary>The middle of a tram that stands at the platform, and where the platform thing stands (its island runs from about 2 tiles west of it to 3 east).</summary>
        public const double TramStopI = 36.2, PlatformI = 35.5;

        // ---------- the buses ----------

        /// <summary>The middle of a bus that stands at the stop (the north lane of the road, which runs towards -i), and the shelter on the pavement beside it.</summary>
        public const double BusStopI = 23.0, ShelterI = 23.0, ShelterJ = -18.6;

        /// <summary>The ground of a tile of the forecourt.</summary>
        public static Ground GroundAt(int i, int j)
        {
            if (j <= J0 + 1) return Ground.Sidewalk;                                                  // the wide pavement along the wall
            if (j == J1 - 1) return Ground.Sidewalk;                                                  // the pavement of the road
            if ((j == -24 || j == -23) && i >= (int)TramEndI - 1 && i < CityFlow.TramStripB - 1) return Ground.Tram;        // the tracks along the forecourt
            if (j > -23 && i >= (int)CityFlow.TramStripA + 1 && i < CityFlow.TramStripB - 1) return Ground.Tram;           // and down to the street
            if (j == -22 && i == (int)CityFlow.TramStripA) return Ground.Tram;                          // the inside of the curve of the way back
            if (i >= 17 && i < 44) return Ground.Plaza;                                                // the square in front of the entrance, from the bus stop to the tram
            if (i >= -7 && i < 7) return Ground.Slab;                                                  // the apron in front of the hangar gates
            if (i == 11 || i == 12 || i == 50) return Ground.Path;                                     // paths across the lawns
            if (j == -22 && i >= 8) return Ground.Flowers;
            return Ground.Grass;
        }
    }
}
