// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The ground of every tile of the city.
    static partial class City
    {
        /// <summary>The ground of a tile: read from the model of the map (made once), or worked out from the rules outside what the model stores.</summary>
        public static Ground GroundAt(int i, int j)
        {
            MapModel m = MapGenerator.Current;
            return m.Has(i, j) ? m.At(i, j) : GroundAtRaw(i, j);
        }

        /// <summary>The ground of a tile worked out from the rules of the city (what the model is made from).</summary>
        public static Ground GroundAtRaw(int i, int j)
        {
            CityMap.Ensure();
            if (j >= CityMap.JMax) return Ground.Sea;                                                       // the sea goes on beyond the coast
            if (i < CityMap.IMin || i >= CityMap.IMax) return j >= (int)CityMap.ShoreJ ? Ground.Sea : (j >= CityMap.PromJ ? Ground.Sand : Ground.Rock);       // the mountains round the map, sand and then the sea at the coast
            if (j >= CityMap.PavJ) return CityMap.BeachGround(i, j);                                         // the coast
            if (Airport.Inside(i, j)) return Airport.GroundAt(i, j);                                          // the airport fills the top of the map
            if (Forecourt.Inside(i, j)) return Forecourt.GroundAt(i, j);                                      // and its forecourt lies between it and the city
            if (Campus.Inside(i, j)) return Campus.GroundAt(i, j);                                            // the school campus, walks and all
            if (Funfair.Inside(i, j)) return Funfair.GroundAt(i, j);                                          // and the funfair
            if (Mall.Inside(i, j)) return Ground.Plaza;                                                       // the paving round the mall
            if (i < CityMap.IMin || i >= CityMap.IMax || j < CityMap.JMin) return Ground.Rock;
            int li = Loc(i), lj = Loc(j), bi = Block(i), bj = Block(j);
            if (CityMap.AvenueRow(j))                                                                         // the main avenue: lanes, the tracks of the tram between them
            {
                if (li < 2) return Ground.Road;
                return (j == 18 || j == 19) && i < CityFlow.TramStripA ? Ground.Tram : Ground.Road;          // the tracks end where the line turns into its street
            }
            if (i >= CityFlow.TramStripA && i < CityFlow.TramStripB)                                          // the tram street, as wide as the avenue: a lane at each side, between them the gravel with the two tracks
            {
                if (lj < 2 || lj == 2 || lj == 8) return Ground.Road;                                         // the junctions with the streets along i and the crossings of the people
                return i == CityFlow.TramStripA || i == CityFlow.TramStripB - 1 ? Ground.Road : Ground.Tram;
            }
            bool stripI = li < 2, stripJ = lj < 2;
            if (stripI && stripJ) return CityMap.IsCarLine(1, bi) || CityMap.IsCarLine(0, bj) ? Ground.Road : Ground.Walk;
            if (stripI) return CityMap.IsCarLine(1, bi) ? Ground.Road : Ground.Walk;
            if (stripJ) return CityMap.IsCarLine(0, bj) ? Ground.Road : Ground.Walk;                       // (over the river it is a bridge)
            if (i >= CityMap.RiverI0 && i <= CityMap.RiverI1) return lj == 2 || lj == 8 || j == 16 || j == 21 ? Ground.Sidewalk : Ground.Water;
            if (li == 2 || li == 8 || lj == 2 || lj == 8) return Ground.Sidewalk;
            CityLot l = Lot(bi, bj);
            Ground tg = l.Tiles[li - 3, lj - 3];
            if ((j == 16 || j == 21 || i == CityFlow.TramStripA - 1 || i == CityFlow.TramStripB) && (tg == Ground.Grass || tg == Ground.Flowers || tg == Ground.Dirt)) return Ground.Sidewalk;       // the pavements of the avenue and of the tram street
            return tg;
        }

        /// <summary>Is a place closed to the streets (the fenced campus and funfair, the ground of the mall): no walker of the streets goes there.</summary>
        public static bool Fenced(double i, double j) { return Campus.Inside(i, j) || Funfair.Inside(i, j) || Mall.Inside(i, j); }

        public static bool IsIntersection(int i, int j) { return Loc(i) < 2 && Loc(j) < 2; }
    }
}
