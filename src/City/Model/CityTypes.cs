// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    enum Ground { Grass, Road, Sidewalk, Path, Plaza, Water, Flowers, Walk, Parking, Boardwalk, Sand, WetSand, Sea, Rock, Dirt, Pit, Slab, Tram, Court, Runway, Taxiway, Apron }

    enum LotKind { Ours, House, Houses, Apartment, Office, Shop, Park, Pond, Bank, Mosque, Police, Doner, Coffee, Wing, Plaza, Beach, Part, Site, Mall, Garage, Funfair, Library, River, School, Yard, Gym, Fire, Hospital, Post, Station, Airport, Forecourt }

    /// <summary>A building. (I0, J0) is its back corner (the smallest i and j), W along i, D along j; its front and door look towards +j.</summary>
    sealed class CityBuilding
    {
        public double I0, J0, W, D;
        public int Floors;
        public double FloorH;
        public int Kind;                 // 0 house, 1 flats, 2 office, 3 shop, 4 ours, 5 bank, 6 mosque, 7 police station, 8 doner place, 9 coffee house, 10 wing of a long complex of flats, 11 glass tower, 12 glass pavilion, 13 sky bridge
        public double Z0;                // a building that is raised (a sky bridge) starts this high above the ground (pixels)
        public int Wall, Roof, Trim;
        public bool RidgeAlongI;
        public int Seed;
        public string Name;              // set for the buildings one can click
        public double DoorI;
    }

    sealed class CityTree { public double I, J; public int Kind, Seed; }

    /// <summary>Something small on the ground: 0 bench, 1 street lamp, 2 hedge along i (one tile), 3 hedge along j, 4 bush, 5 bin, 6 flower tub, 7 stop sign, 8 table with a sunshade, 9 speed limit sign, 10 crossing sign, 11 parked police car, 12 flag pole, 13 fountain, 14 flower bed, 16 row of shrubs, 17 flowering shrub, 18 reeds; on the coast 19 sunshade, 20 lounger, 21 lifeguard chair, 22 lifeguard hut, 24 towel, 25 beach shower, 26 kiosk, 27 volleyball net, 28 car park sign.</summary>
    sealed class CityProp { public double I, J; public int Kind, Seed; }

    sealed class CityLot
    {
        public LotKind Kind;
        public int Bi, Bj, A, B;         // the lot covers a..a+4 and b..b+4
        public List<CityBuilding> Buildings = new List<CityBuilding>();
        public List<CityTree> Trees = new List<CityTree>();
        public List<CityProp> Props = new List<CityProp>();
        public Ground[,] Tiles = new Ground[5, 5];
    }
}
