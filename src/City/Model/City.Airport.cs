// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The lots of the airport.
    static partial class City
    {
        static bool Holds(CityLot l, double i, double j) { return Block((int)Math.Floor(i)) == l.Bi && Block((int)Math.Floor(j)) == l.Bj; }

        static CityBuilding AirBuilding(int kind, double i0, double j0, double w, double d, int floors, double floorH, int wall, int roof, double doorAt, int seed)
        {
            CityBuilding b = new CityBuilding();
            b.Kind = kind; b.I0 = i0; b.J0 = j0; b.W = w; b.D = d; b.Floors = floors; b.FloorH = floorH; b.Wall = wall; b.Roof = roof; b.Trim = 0xF2EEE6; b.Seed = seed; b.DoorI = i0 + doorAt;
            return b;
        }

        /// <summary>
        /// Fills a lot of the airport: the buildings and things whose back corner lies in it (see <see cref="Airport"/> for where the ground lies). The terminal stands on the south side facing the city,
        /// the jet bridges leave its back towards the stands, the hangars are in the west, the tower and the fuel tanks in the east.
        /// </summary>
        static void FillAirport(CityLot l)
        {
            List<CityBuilding> b = new List<CityBuilding>();
            b.Add(AirBuilding(26, 10, -23, 28, 3, 1, 18, 0xE6E8EA, 0x6A7078, 14, 7));
            b.Add(AirBuilding(27, 42, -26, 2, 2, 1, 78, 0xE6E8EA, 0x6A7078, 1, 3));
            b.Add(AirBuilding(28, -7, -23, 6, 3, 1, 22, 0xB4BCC6, 0x6A7078, 3, 5));
            b.Add(AirBuilding(28, 0, -23, 5, 3, 1, 22, 0xB4BCC6, 0x6A7078, 2.5, 6));
            foreach (CityBuilding x in b) if (Holds(l, x.I0, x.J0)) l.Buildings.Add(x);
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            p.Add(new double[] { 22.5, -31.5, 54, 0 }); p.Add(new double[] { -3.5, -31.5, 54, 0 });
            foreach (double fi in new[] { 46.0, 49.0, 52.0 }) foreach (double fj in new[] { -33.5, -31.5 }) p.Add(new double[] { fi, fj, 55, 0 });
            foreach (int c in Airport.StandColumns) p.Add(new double[] { c + 0.5, -23.0, 56, 0 });
            p.Add(new double[] { 8.0, -26.6, 57, 0 }); p.Add(new double[] { 38.0, -27.4, 57, 0 });
            foreach (double li in new[] { 12.0, 20.0, 28.0, 36.0, -3.0, 2.0 }) p.Add(new double[] { li, -20.4, 1, 0 });
            foreach (double li in new[] { 46.0, 50.0 }) foreach (double lj in new[] { -22.0, -26.0 }) p.Add(new double[] { li, lj, 1, 0 });
            p.Add(new double[] { 16.0, -20.3, 0, 0 }); p.Add(new double[] { 32.0, -20.3, 0, 0 });
            p.Add(new double[] { 11.0, -20.3, 12, 1 }); p.Add(new double[] { 37.0, -20.3, 12, 2 });
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
        }

    }
}
