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
        /// The south wall of the airport, from end to end: plain pieces two tiles long (the odd tile at an end is one pier wide), the gates for vehicles in front of the hangars and the main
        /// entrance for people. Most pieces are blank; now and then one carries graffiti, never two next to each other.
        /// </summary>
        static void AddWall(List<double[]> p)
        {
            double j = Airport.WallJ + (Airport.FaceJ - Airport.WallJ) / 2;
            List<double[]> openings = new List<double[]>();
            foreach (int g in Forecourt.GateI) openings.Add(new double[] { g, g + Forecourt.GateWidth, CityMap.GateKind });
            openings.Add(new double[] { Forecourt.EntranceI0, Forecourt.EntranceI1, CityMap.EntranceKind });
            double at = Airport.I0;
            bool painted = false;
            int n = 0, art = Hash(7, 4, 312) % 3;
            while (at < Airport.I1 - 0.01)
            {
                double[] open = null;
                foreach (double[] o in openings) if (Math.Abs(o[0] - at) < 0.01) open = o;
                if (open != null) { p.Add(new double[] { (open[0] + open[1]) / 2, j, open[2], 0 }); at = open[1]; painted = false; continue; }
                double next = Airport.I1;
                foreach (double[] o in openings) if (o[0] > at && o[0] < next) next = o[0];
                if (next - at < 1.5) { p.Add(new double[] { at + 0.5, j, CityMap.PierKind, 0 }); at += 1; painted = false; continue; }
                int roll = Hash(n++, 4, 311) % 100;
                int kind;
                if (!painted && roll < 26) { kind = CityMap.WallKind + 2 + art++ % 3; painted = true; }       // the three pictures take turns
                else { kind = CityMap.WallKind + (roll % 2); painted = false; }
                p.Add(new double[] { at + 1, j, kind, 0 });
                at += 2;
            }
        }

        /// <summary>
        /// Fills a lot of the airport: the buildings and things whose back corner lies in it (see <see cref="Airport"/> for where the ground lies). The terminal stands on the south side facing the city,
        /// the jet bridges leave its back towards the stands, the hangars are in the west, the tower and the fuel tanks in the east.
        /// </summary>
        static void FillAirport(CityLot l)
        {
            List<CityBuilding> b = new List<CityBuilding>();
            b.Add(AirBuilding(26, 10, Airport.PlazaJ0, 28, 3, 1, 18, 0xE6E8EA, 0x6A7078, 14, 7));
            b.Add(AirBuilding(27, 42, -35, 2, 2, 1, 78, 0xE6E8EA, 0x6A7078, 1, 3));
            b.Add(AirBuilding(28, -7, Airport.PlazaJ0, 6, 3, 1, 22, 0xB4BCC6, 0x6A7078, 3, 5));
            b.Add(AirBuilding(28, 0, Airport.PlazaJ0, 5, 3, 1, 22, 0xB4BCC6, 0x6A7078, 2.5, 6));
            foreach (CityBuilding x in b) if (Holds(l, x.I0, x.J0)) l.Buildings.Add(x);
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            p.Add(new double[] { 22.5, -40.5, 54, 0 }); p.Add(new double[] { -3.5, -40.5, 54, 0 });
            foreach (double fi in new[] { 46.0, 49.0, 52.0 }) foreach (double fj in new[] { -42.5, -40.5 }) p.Add(new double[] { fi, fj, 55, 0 });
            foreach (int c in Airport.StandColumns) p.Add(new double[] { c + 0.5, Airport.PlazaJ0, 56, 0 });
            p.Add(new double[] { 8.0, -35.6, 57, 0 }); p.Add(new double[] { 38.0, -36.4, 57, 0 });
            foreach (double li in new[] { 46.0, 50.0 }) foreach (double lj in new[] { -31.0, -35.0 }) p.Add(new double[] { li, lj, 1, 0 });
            AddWall(p);
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
        }

    }
}
