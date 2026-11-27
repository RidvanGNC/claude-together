// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The lots of the school campus.
    static partial class City
    {
        /// <summary>Fills a lot of the campus: the buildings, the fence, the gates and the things whose back corner (or middle) lies in it.</summary>
        static void FillCampus(CityLot l)
        {
            List<CityBuilding> b = new List<CityBuilding>();
            b.Add(AirBuilding(20, -5.2, 1.6, 12.0, 3.4, 3, 12, 0xB05642, 0x5A5560, 6.2, 2));            // the school, two blocks wide
            b.Add(AirBuilding(21, -5.3, -5.3, 4.6, 3.8, 1, 28, 0xC9C2B0, 0x3F68CC, 2.3, 5));            // the sports hall
            b.Add(AirBuilding(31, 2.4, -5.3, 4.8, 3.0, 1, 20, 0xE8DCC0, 0xB8342E, 2.3, 8));             // the cafeteria
            foreach (CityBuilding x in b) if (Holds(l, x.I0, x.J0)) l.Buildings.Add(x);
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            // the fence all round, open only for the two gates and the guard house
            for (double i = Campus.I0 + 0.5; i < Campus.I1; i += 1.0)
            {
                p.Add(new double[] { i, Campus.FenceNorth, CityMap.FenceKind, 0 });
                if (i < Campus.PedFrom || i > Campus.CarTo) p.Add(new double[] { i, Campus.FenceSouth, CityMap.FenceKind, 0 });
            }
            for (double j = Campus.J0 + 0.5; j < Campus.J1; j += 1.0) { p.Add(new double[] { Campus.FenceWest, j, CityMap.FenceKind, 1 }); p.Add(new double[] { Campus.FenceEast, j, CityMap.FenceKind, 1 }); }
            p.Add(new double[] { (Campus.PedFrom + Campus.PedTo) / 2, Campus.FenceSouth, CityMap.PedGateKind, 0 });
            p.Add(new double[] { (Campus.CarFrom + Campus.CarTo) / 2, Campus.FenceSouth, CityMap.CarGateKind, 0 });
            p.Add(new double[] { Campus.GuardI, Campus.FenceSouth - 0.45, CityMap.GuardKind, 0 });
            p.Add(new double[] { 5.6, 5.9, CityMap.ParkedCarKind, 3 }); p.Add(new double[] { 6.7, 5.9, CityMap.ParkedCarKind, 11 });
            p.Add(new double[] { -1.2, 5.6, 12, 1 }); p.Add(new double[] { -3.4, 5.8, 0, 0 }); p.Add(new double[] { -0.6, 7.0, 6, 3 });
            p.Add(new double[] { -4.7, 0.0, 49, 0 }); p.Add(new double[] { -1.3, 0.0, 49, 1 });                 // the basketball court
            p.Add(new double[] { 3.6, 0.5, 50, 0 }); p.Add(new double[] { 6.0, 0.5, 51, 0 });                   // the playground
            p.Add(new double[] { 3.0, -1.4, 8, 0 }); p.Add(new double[] { 4.7, -1.1, 8, 1 }); p.Add(new double[] { 6.4, -1.4, 8, 2 });   // tables before the cafeteria
            p.Add(new double[] { -0.3, -3.0, 0, 2 }); p.Add(new double[] { 1.9, -4.4, 5, 0 });
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
            double[][] trees = { new[] { -5.3, 5.8, 0 }, new[] { -4.2, 7.0, 3 }, new[] { -2.4, 7.1, 3 }, new[] { 7.35, 1.4, 6 }, new[] { 7.35, 3.6, 4 }, new[] { 7.35, -0.9, 0 }, new[] { -0.35, -5.2, 4 },
                                 new[] { 1.9, -5.2, 4 }, new[] { -5.45, -0.9, 6 }, new[] { 7.3, 7.1, 0 } };
            foreach (double[] q in trees) if (Holds(l, q[0], q[1])) AddTree(l, q[0], q[1], (int)q[2], Hash((int)(q[0] * 3), (int)(q[1] * 3), 79));
        }
    }
}
