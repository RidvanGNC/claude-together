// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The lots of the airport's forecourt.
    static partial class City
    {
        /// <summary>
        /// Fills a lot of the forecourt with the things whose anchor lies in it: lamps and benches along the pavement of the wall, flags by the entrance, the tram platform, the bus shelter,
        /// trees and flower beds on the lawns and flower tubs on the square. Nothing stands on the tracks or in front of the doors.
        /// </summary>
        static void FillForecourt(CityLot l)
        {
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            // along the wall: lamps and, between them, benches that look at the city
            foreach (double i in new[] { -7.5, 0.5, 9.0, 15.0, 21.0, 36.0, 43.0, 50.0 }) p.Add(new double[] { i, -25.6, 1, 0 });
            foreach (double i in new[] { 12.0, 18.0, 40.0, 46.5 }) p.Add(new double[] { i, -26.2, 0, 0 });
            // flags on both sides of the entrance, bins beside them
            p.Add(new double[] { Forecourt.EntranceI0 - 1.2, -26.4, 12, 1 }); p.Add(new double[] { Forecourt.EntranceI1 + 1.2, -26.4, 12, 2 });
            p.Add(new double[] { Forecourt.EntranceI0 - 0.4, -25.8, 5, 0 }); p.Add(new double[] { Forecourt.EntranceI1 + 0.4, -25.8, 5, 0 });
            // the platform of the tram and the shelter of the buses
            p.Add(new double[] { Forecourt.PlatformI, Forecourt.PlatformJ, 47, 0 });
            p.Add(new double[] { Forecourt.ShelterI, Forecourt.ShelterJ, CityMap.BusStopKind, 0 });
            // the square: flower tubs and trees round its edges, away from the ways to the stops
            foreach (double[] q in new[] { new[] { 17.6, -24.4 }, new[] { 17.6, -20.6 }, new[] { 43.2, -20.4 }, new[] { 34.0, -19.8 }, new[] { 40.5, -19.8 } }) p.Add(new double[] { q[0], q[1], 6, (int)q[0] });
            p.Add(new double[] { 31.5, -20.6, 14, 2 }); p.Add(new double[] { 37.2, -20.6, 14, 3 });
            // lamps along the road
            foreach (double i in new[] { -6.0, 3.0, 14.0, 27.0, 41.0, 52.0 }) p.Add(new double[] { i, -18.4, 1, 0 });
            // in front of the gates: cones and a flower tub each side of the apron, benches on the lawn paths
            p.Add(new double[] { -6.6, -22.5, 38, 0 }); p.Add(new double[] { 6.4, -22.5, 38, 0 });
            p.Add(new double[] { 10.2, -22.8, 0, 2 }); p.Add(new double[] { 13.8, -22.8, 0, 3 }); p.Add(new double[] { 49.2, -22.6, 0, 2 });
            foreach (double[] q in new[] { new[] { 8.2, -24.0 }, new[] { 14.8, -24.4 }, new[] { 47.5, -20.4 }, new[] { 52.6, -21.6 } }) p.Add(new double[] { q[0], q[1], 16, (int)(q[0] * 3) });
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
            double[][] trees = { new[] { -8.2, -22.6, 0 }, new[] { -8.3, -20.0, 3 }, new[] { 8.6, -20.6, 6 }, new[] { 9.2, -24.3, 4 }, new[] { 14.6, -20.4, 5 }, new[] { 15.8, -21.8, 0 },
                new[] { 47.2, -24.4, 4 }, new[] { 49.0, -20.2, 0 }, new[] { 52.4, -24.2, 3 }, new[] { 53.2, -19.9, 6 }, new[] { 45.0, -24.6, 6 } };
            foreach (double[] q in trees) if (Holds(l, q[0], q[1])) AddTree(l, q[0], q[1], (int)q[2], Hash((int)q[0], (int)q[1], 77));
        }
    }
}
