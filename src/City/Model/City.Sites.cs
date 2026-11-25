// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The two big special lots: the building site and the funfair.
    static partial class City
    {
        /// <summary>
        /// A building site at the edge of the city: one of four kinds, all fenced: a pit with an excavator and a dump truck; a tower that is only a concrete
        /// frame with a crane; foundations with a concrete mixer and a crane; a yard with containers, pipes, sand and a bulldozer. (Props: 29 excavator, 30 dump
        /// truck, 31 bulldozer, 32 tower crane, 33 container, 34 mixer truck, 35 fence, 36 heap of sand, 37 pipes, 38 cones, 39 site cabin.)
        /// </summary>
        static void MakeSite(CityLot l, int a, int b, int h)
        {
            int v = (h >> 2) % 4;
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Dirt;
            for (int x = 0; x < 5; x++) AddProp(l, a + x + 0.5, b + 4.78, 35, 0);
            for (int y = 0; y < 4; y++) { AddProp(l, a + 5.0, b + y + 0.5, 35, 1); }
            switch (v)
            {
                case 0:
                    for (int x = 1; x < 4; x++) for (int y = 0; y < 4; y++) l.Tiles[x, y] = Ground.Pit;
                    AddProp(l, a + 0.7, b + 1.2, 29, h); AddProp(l, a + 4.1, b + 3.6, 30, h); AddProp(l, a + 0.6, b + 4.2, 38, 0); AddProp(l, a + 4.4, b + 0.5, 36, h);
                    break;
                case 1:
                    {
                        for (int x = 1; x < 4; x++) for (int y = 0; y < 3; y++) l.Tiles[x, y] = Ground.Slab;
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 1.0; f.J0 = b + 0.3; f.W = 3.0; f.D = 2.6; f.Floors = 3 + (h >> 4) % 7; f.FloorH = 9; f.Kind = 14; f.Wall = 0xA8A8A0; f.Roof = 0x6A7078; f.Trim = 0xE8ECEE; f.Seed = h; f.DoorI = f.I0 + 1.5;
                        l.Buildings.Add(f);
                        AddProp(l, a + 4.4, b + 1.6, 32, h); AddProp(l, a + 0.5, b + 3.9, 33, h); AddProp(l, a + 3.2, b + 3.8, 36, h); AddProp(l, a + 0.4, b + 0.6, 38, 1);
                        break;
                    }
                case 2:
                    for (int x = 0; x < 3; x++) for (int y = 1; y < 4; y++) l.Tiles[x, y] = (x + y) % 2 == 0 ? Ground.Slab : Ground.Pit;
                    AddProp(l, a + 4.0, b + 0.9, 32, h); AddProp(l, a + 3.2, b + 3.8, 34, h); AddProp(l, a + 3.7, b + 1.9, 37, h); AddProp(l, a + 0.4, b + 0.4, 38, 0);
                    break;
                default:
                    AddProp(l, a + 0.9, b + 0.9, 33, h); AddProp(l, a + 2.6, b + 0.9, 33, h >> 3); AddProp(l, a + 3.8, b + 1.0, 39, h); AddProp(l, a + 1.0, b + 2.6, 31, h);
                    AddProp(l, a + 2.5, b + 2.6, 36, h); AddProp(l, a + 3.8, b + 3.0, 37, h); AddProp(l, a + 2.0, b + 4.0, 38, 1);
                    break;
            }
        }

        /// <summary>
        /// The funfair of two lots (bj = -1 and 0, one behind the other across a walk): a gate with an arch, a big wheel, a carousel, a roller coaster, a big top, stalls.
        /// (Props: 41 big wheel, 42 carousel, 43 roller coaster, 44 stall, 45 gate arch, 46 big top.)
        /// </summary>
        static void MakeFunfair(CityLot l, int a, int b, int bj, int h)
        {
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = (x + y) % 2 == 0 ? Ground.Plaza : Ground.Path;
            if (bj == -1)
            {
                AddProp(l, a + 2.5, b + 2.2, 41, 0); AddProp(l, a + 0.7, b + 0.8, 42, 0); AddProp(l, a + 4.2, b + 0.9, 44, h); AddProp(l, a + 4.3, b + 3.3, 44, h >> 2);
                AddProp(l, a + 0.7, b + 3.7, 44, h >> 4); AddTree(l, a + 4.7, b + 4.6, 4, h); AddTree(l, a + 0.3, b + 4.6, 4, h >> 3);
            }
            else
            {
                AddProp(l, a + 2.5, b + 1.8, 43, 0); AddProp(l, a + 0.9, b + 3.9, 46, 0); AddProp(l, a + 4.2, b + 3.9, 44, h); AddProp(l, a + 2.6, b + 4.6, 45, 0);
                AddTree(l, a + 4.7, b + 0.4, 4, h); AddProp(l, a + 0.4, b + 0.5, 1, 0);
            }
        }
    }
}
