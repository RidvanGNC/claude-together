// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Small pieces the lots are made of: trees, props, public buildings, houses, yards, the paving in front of a door.
    static partial class City
    {
        /// <summary>The trees along the pavements: mostly the street tree, now and then a poplar or a flowering tree.</summary>
        static int StreetKind(int a, int b, int k) { int h = Hash(a, b, 80 + k) % 10; return h < 6 ? 3 : (h < 8 ? 4 : 5); }

        static void AddTree(CityLot l, double i, double j, int kind, int seed)
        {
            foreach (CityBuilding b in l.Buildings)                                  // never inside a building
                if (i > b.I0 - 0.3 && i < b.I0 + b.W + 0.3 && j > b.J0 - 0.3 && j < b.J0 + b.D + 0.3) return;
            CityTree t = new CityTree(); t.I = i; t.J = j; t.Kind = kind; t.Seed = seed & 0xffff;
            l.Trees.Add(t);
        }

        static void AddProp(CityLot l, double i, double j, int kind, int seed)
        {
            CityProp p = new CityProp(); p.I = i; p.J = j; p.Kind = kind; p.Seed = seed & 0xffff;
            l.Props.Add(p);
        }

        /// <summary>A public building (bank, mosque, police station, doner place, coffee house) with paving in front of it and a path to its door.</summary>
        static void AddPublic(CityLot l, int kind, double i0, double j0, double w, double d, int floors, double floorH, int wall, int roof, int h, double doorAt)
        {
            CityBuilding f = new CityBuilding();
            f.I0 = i0; f.J0 = j0; f.W = w; f.D = d; f.Floors = floors; f.FloorH = floorH; f.Kind = kind;
            f.Wall = wall; f.Roof = roof; f.Trim = 0xF2EEE6; f.Seed = h; f.DoorI = i0 + doorAt;
            l.Buildings.Add(f);
            int front = (int)Math.Ceiling(j0 + d) - l.B;
            for (int y = Math.Max(0, front); y < 5; y++) for (int x = 0; x < 5; x++) l.Tiles[x, y] = Ground.Plaza;
            int ti = (int)Math.Floor(f.DoorI) - l.A;
            if (ti >= 0 && ti < 5) for (int y = Math.Max(0, front); y < 5; y++) l.Tiles[ti, y] = Ground.Path;
        }

        /// <summary>A new ordinary building (0 house, 1 flats, 2 office block, 3 shop) with its back corner at (i0, j0): what the editor places. The seed picks colours and floors like the map generator does.</summary>
        public static CityBuilding NewBuilding(int kind, double i0, double j0, int h)
        {
            h = Math.Abs(h);
            CityBuilding f = new CityBuilding();
            f.I0 = i0; f.J0 = j0; f.Kind = kind; f.Seed = h; f.Trim = 0xF2EEE6;
            switch (kind)
            {
                case 1: f.W = 3; f.D = 3; f.Floors = 5 + h % 3; f.FloorH = 9; f.Wall = FlatWalls[(h >> 3) % FlatWalls.Length]; f.Roof = 0x5A5560; f.Trim = 0xDDD6C8; break;
                case 2: f.W = 4; f.D = 3; f.Floors = 3 + h % 2; f.FloorH = 10; f.Wall = OfficeWalls[(h >> 3) % OfficeWalls.Length]; f.Roof = 0x6A7078; f.Trim = 0xE8ECEE; break;
                case 3: f.W = 5; f.D = 2; f.Floors = 1 + h % 2; f.FloorH = 12; f.Wall = ShopWalls[(h >> 3) % ShopWalls.Length]; f.Roof = 0x7A5A4A; f.Trim = 0xF0E8D8; break;
                default: f.Kind = 0; f.W = 2; f.D = 2; f.Floors = 2; f.FloorH = 9; f.Wall = HouseWalls[(h >> 3) % HouseWalls.Length]; f.Roof = HouseRoofs[(h >> 5) % HouseRoofs.Length]; f.RidgeAlongI = ((h >> 7) & 1) == 0; break;
            }
            f.DoorI = i0 + f.W / 2;
            return f;
        }

        static void AddHouse(CityLot l, double i0, double j0, double w, double d, int h, int salt)
        {
            CityBuilding f = new CityBuilding();
            f.I0 = i0; f.J0 = j0; f.W = w; f.D = d; f.Floors = 2; f.FloorH = 9; f.Kind = 0;
            f.Wall = HouseWalls[(h >> (3 + salt)) % HouseWalls.Length]; f.Roof = HouseRoofs[(h >> (5 + salt)) % HouseRoofs.Length]; f.Trim = 0xF2EEE6;
            f.RidgeAlongI = ((h >> (7 + salt)) & 1) == 0; f.Seed = h + salt * 31; f.DoorI = i0 + w / 2;
            l.Buildings.Add(f);
        }

        /// <summary>The yard of a house: grass, a path from each door to the pavement, some flowers, a hedge along the front, trees.</summary>
        static void AddYard(CityLot l, int h)
        {
            foreach (CityBuilding f in l.Buildings)
            {
                int ti = (int)Math.Floor(f.DoorI) - l.A, tj = (int)Math.Ceiling(f.J0 + f.D) - l.B;
                for (int y = Math.Max(0, tj); y < 5; y++) if (ti >= 0 && ti < 5) l.Tiles[ti, y] = Ground.Path;
            }
            for (int x = 0; x < 5; x++)
                for (int y = 0; y < 5; y++)
                    if (l.Tiles[x, y] == Ground.Grass && Hash(x + l.A, y + l.B, 40) % 100 < 28) l.Tiles[x, y] = Ground.Flowers;
            for (int x = 0; x < 5; x++)
                if (l.Tiles[x, 4] != Ground.Path) AddProp(l, l.A + x, l.B + 4.72, 2, h + x);
            AddTree(l, l.A + 0.35, l.B + 3.6, h % 3 == 0 ? 2 : 0, h); AddTree(l, l.A + 4.55, l.B + 3.2, 1, h >> 4); AddTree(l, l.A + 0.5, l.B + 0.3, 3, h >> 6);
            AddProp(l, l.A + 4.6, l.B + 0.2, 4, h);
        }

        static void FrontPlaza(CityLot l, CityBuilding f)
        {
            int ti = (int)Math.Floor(f.DoorI) - l.A;
            for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
            if (ti >= 0 && ti < 5) { l.Tiles[ti, 3] = Ground.Path; l.Tiles[ti, 4] = Ground.Path; }
        }
    }
}
