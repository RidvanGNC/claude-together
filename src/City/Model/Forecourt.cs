// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The forecourt of the airport: the row of seven lots between the airport and the city (see docs/rework/06-ana-lobi.md). The main lobby stands in the wall; the pavement of its canopy
    /// runs along its front, and before it lies the drop-off lane where cars come in from the road, let people out and drive back. The two tracks of the tram end here against their buffer
    /// stops with the platform between them; the buses stop on the road at the south side; in the west the roads to the hangar gates go past their police barriers. Pure rules.
    /// </summary>
    static class Forecourt
    {
        /// <summary>The forecourt in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including). South of it lies the road along i with index <see cref="RoadK"/>.</summary>
        public const int I0 = Airport.I0, I1 = Airport.I1, J0 = Airport.J1, J1 = -18;
        public const int Bj = -3;                                              // the row of lots
        public const int RoadK = -2;                                           // the road along its south side (j = -18 and -17)

        public static bool LotIn(int bi, int bj) { return bi >= -1 && bi <= 5 && bj == Bj; }
        public static bool Inside(int i, int j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        // ---------- the main lobby and its doors (tiles) ----------

        /// <summary>The columns of the lobby along i: it fills the wall there.</summary>
        public const int LobbyI0 = 9, LobbyI1 = 31;
        public static double LobbyCentre { get { return (LobbyI0 + LobbyI1) / 2.0; } }
        /// <summary>Where people go in and out of the lobby (its doors), and where the kerb of the drop-off lane is.</summary>
        public const double DoorJ = Airport.FaceJ + 0.1, CurbJ = -25.2;
        /// <summary>The doors the people of the tram and of the bus use, and the columns they walk along between their stop and the doors.</summary>
        public const double TramDoorI = 29.0, BusDoorI = 21.5, TramWalkI = 31.8, BusWalkI = 22.0;

        // ---------- the drop-off lane ----------

        /// <summary>Cars come in northwards in column <see cref="DropInI"/>, drive west along the lane at <see cref="DropLaneJ"/>, and leave southwards in column <see cref="DropOutI"/>.</summary>
        public const double DropInI = 30.5, DropOutI = 16.5, DropLaneJ = -24.5;      // both ways in and out lie clear of the junctions of the road
        /// <summary>Where cars stop to let people out (their middles), from the west to the east.</summary>
        public static readonly double[] DropSpots = { 19.0, 24.6, 27.6 };

        // ---------- the hangar roads ----------

        /// <summary>The wire gates for vehicles in the wall before the two hangars, the middle of the road to each, and where the police barrier stands across it.</summary>
        public static readonly int[] GateI = { -5, 1 };
        public const int GateWidth = 4;
        public static readonly int[] HangarRoadI = { -3, 3 };                  // the middle of each road (a road is two tiles wide)
        public const double BarrierJ = -22.5;

        // ---------- the tram ----------

        /// <summary>The two tracks along the forecourt (they never join): each ends at <see cref="TrackEndI"/> against a buffer stop.</summary>
        public const double TrackNorth = -23.4, TrackSouth = -22.2, PlatformJ = -22.8;
        public const double TrackEndI = 33.0;
        /// <summary>The middle of a tram that stands at the platform, and where the platform thing stands (its island runs from about 2 tiles west of it to 3 east, clear of the buffer stops).</summary>
        public const double TramStopI = 36.0, PlatformI = 36.3;

        // ---------- the buses ----------

        /// <summary>The middle of a bus that stands at the stop (the north lane of the road, which runs towards -i), and the shelter on the pavement beside it.</summary>
        public const double BusStopI = 23.0, ShelterI = 23.0, ShelterJ = -18.6;

        /// <summary>True for a tile of a road a car or a vehicle may drive on in the forecourt (the drop-off lane, its way in and out, the hangar roads).</summary>
        public static bool IsRoad(int i, int j)
        {
            foreach (int r in HangarRoadI) if (i >= r - 1 && i < r + 1) return true;
            if (j == -25 && i >= (int)DropOutI && i <= (int)DropInI) return true;
            return j >= -25 && (i == (int)DropOutI || i == (int)DropInI);
        }

        /// <summary>The ground of a tile of the forecourt.</summary>
        public static Ground GroundAt(int i, int j)
        {
            if (IsRoad(i, j)) return Ground.Road;
            if (j <= J0 + 1) return Ground.Sidewalk;                                                  // the wide pavement along the wall and under the canopy
            if (j == J1 - 1) return Ground.Sidewalk;                                                  // the pavement of the road
            if ((j == -24 || j == -23) && i >= (int)TrackEndI && i < CityFlow.TramStripB - 1) return Ground.Tram;           // the tracks along the forecourt
            if (j > -23 && i >= (int)CityFlow.TramStripA + 1 && i < CityFlow.TramStripB - 1) return Ground.Tram;           // and down to the street
            if (j == -22 && i == (int)CityFlow.TramStripA) return Ground.Tram;                          // the inside of the curve of the west track
            if (i >= LobbyI0 && i < 44) return Ground.Plaza;                                      // the square between the drop-off lane and the road
            if (i >= -8 && i < 8) return Ground.Slab;                                                  // the aprons beside the hangar roads
            if (i == 50) return Ground.Path;                                                           // a path across the lawn in the east
            if (j == -22 && i >= 45) return Ground.Flowers;
            return Ground.Grass;
        }
    }
}
