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
        /// The south wall of the airport, from end to end, with the gates before the hangars and the main lobby standing in it, the east wall along the river side and the west wall. Plain pieces are two
        /// tiles long (the odd tile at an end is one pier wide); most are blank; now and then one carries graffiti, never two next to each other.
        /// </summary>
        static void AddWall(List<double[]> p)
        {
            List<double[]> openings = new List<double[]>();
            foreach (int g in Forecourt.GateI) openings.Add(new double[] { g, g + Forecourt.GateWidth, CityMap.GateKind });
            openings.Add(new double[] { Forecourt.LobbyI0, Forecourt.LobbyI1, -1 });             // the lobby itself closes the wall there
            AddWallRun(p, Airport.I0, Airport.I1, openings, Airport.WallJ + (Airport.FaceJ - Airport.WallJ) / 2, false, 311);
            AddWallRun(p, Airport.J0, Airport.WallJ, new List<double[]>(), Airport.EastFaceI - (Airport.FaceJ - Airport.WallJ) / 2, true, 331);
            AddWallRun(p, Airport.J0, Airport.WallJ, new List<double[]>(), Airport.WestWallAcross, true, 353);
        }

        /// <summary>One straight run of wall from <paramref name="from"/> to <paramref name="to"/> along i (or along j, then <paramref name="across"/> is its place along i).</summary>
        static void AddWallRun(List<double[]> p, int from, int to, List<double[]> openings, double across, bool alongJ, int salt)
        {
            double at = from;
            bool painted = false;
            int n = 0, art = Hash(7, 4, salt + 1) % 3;
            while (at < to - 0.01)
            {
                double[] open = null;
                foreach (double[] o in openings) if (Math.Abs(o[0] - at) < 0.01) open = o;
                if (open != null)
                {
                    if (open[2] >= 0) p.Add(new double[] { (open[0] + open[1]) / 2, across, open[2], 0 });
                    at = open[1]; painted = false; continue;
                }
                double next = to;
                foreach (double[] o in openings) if (o[0] > at && o[0] < next) next = o[0];
                double len = next - at < 1.5 ? 1 : 2;
                int kind;
                if (len < 1.5) { kind = CityMap.PierKind; painted = false; }
                else
                {
                    int roll = Hash(n++, 4, salt) % 100;
                    if (!painted && roll < 26) { kind = CityMap.WallKind + 2 + art++ % 3; painted = true; }       // the three pictures take turns
                    else { kind = CityMap.WallKind + (roll % 2); painted = false; }
                }
                if (alongJ) p.Add(new double[] { across, at + len / 2, kind, 1 });
                else p.Add(new double[] { at + len / 2, across, kind, 0 });
                at += len;
            }
        }

        /// <summary>
        /// Fills a lot of the airport: the buildings and things whose back corner lies in it (see <see cref="Airport"/> for where the ground lies). The main lobby stands on the landside in
        /// the south wall, linked to the hall of the waiting passengers behind it; the jet bridges leave that hall towards the stands, the hangars are in the west, the tower and the fuel
        /// tanks in the east.
        /// </summary>
        static void FillAirport(CityLot l)
        {
            List<CityBuilding> b = new List<CityBuilding>();
            b.Add(AirBuilding(26, 10, Airport.PlazaJ0, 28, 3, 1, 18, 0xE6E8EA, 0x6A7078, 14, 7));
            b.Add(AirBuilding(29, Forecourt.LobbyI0, -36, Forecourt.LobbyI1 - Forecourt.LobbyI0, Airport.FaceJ + 36, 1, 64, 0xE6E8EA, 0x8A94A4, 11, 9));
            b.Add(AirBuilding(30, 15, -38, 10, 2, 1, 22, 0xE6E8EA, 0x6A7078, 5, 4));
            b.Add(AirBuilding(27, 42, -44, 2, 2, 1, 78, 0xE6E8EA, 0x6A7078, 1, 3));
            b.Add(AirBuilding(28, -7, Airport.PlazaJ0, 6, 3, 1, 22, 0xB4BCC6, 0x6A7078, 3, 5));
            b.Add(AirBuilding(28, 0, Airport.PlazaJ0, 5, 3, 1, 22, 0xB4BCC6, 0x6A7078, 2.5, 6));
            foreach (CityBuilding x in b) if (Holds(l, x.I0, x.J0)) l.Buildings.Add(x);
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            p.Add(new double[] { 22.5, -49.5, 54, 0 }); p.Add(new double[] { -3.5, -49.5, 54, 0 });
            foreach (double fi in new[] { 46.0, 49.0, 52.0 }) foreach (double fj in new[] { -51.5, -49.5 }) p.Add(new double[] { fi, fj, 55, 0 });
            foreach (int c in Airport.StandColumns) p.Add(new double[] { c + 0.5, Airport.PlazaJ0, 56, 0 });
            p.Add(new double[] { 8.0, -44.6, 57, 0 }); p.Add(new double[] { 38.0, -45.4, 57, 0 });
            foreach (double li in new[] { 46.0, 50.0 }) foreach (double lj in new[] { -32.0, -40.0, -44.0 }) p.Add(new double[] { li, lj, 1, 0 });
            foreach (double li in new[] { 34.0, 39.0 }) { p.Add(new double[] { li, -33.0, 1, 0 }); }
            AddWall(p);
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
            double[][] trees = { new[] { 33.5, -35.4, 0 }, new[] { 36.5, -31.0, 3 }, new[] { 40.0, -35.0, 6 }, new[] { 41.5, -30.5, 0 } };
            foreach (double[] q in trees) if (Holds(l, q[0], q[1])) AddTree(l, q[0], q[1], (int)q[2], Hash((int)q[0], (int)q[1], 78));
        }

    }
}
