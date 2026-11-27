// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The lots of the mall.
    static partial class City
    {
        /// <summary>Fills a lot of the mall: the paving, the building in the lot of its back corner, flags and flower tubs by the doors.</summary>
        static void FillMall(CityLot l, int h)
        {
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Plaza;
            CityBuilding m = AirBuilding(15, Mall.BuildI0, Mall.BuildJ0, Mall.BuildW, Mall.BuildD, Mall.Floors, Mall.FloorH, 0xC9C2B0, 0x6A7078, Mall.BuildW / 2, 4);
            if (Holds(l, m.I0, m.J0)) l.Buildings.Add(m);
            double front = Mall.J1 - 0.2, door = Mall.BuildI0 + Mall.BuildW / 2;
            double[][] things = { new[] { door - 2.4, front, 6.0, 1 }, new[] { door + 2.4, front, 6.0, 2 }, new[] { door - 4.6, front, 12.0, 0 }, new[] { door + 4.6, front, 12.0, 1 },
                                  new[] { Mall.I1 - 0.15, -1.9, 6.0, 3 }, new[] { Mall.I1 - 0.15, 3.9, 6.0, 0 } };
            foreach (double[] q in things) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
        }
    }
}
