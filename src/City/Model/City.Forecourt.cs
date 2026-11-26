// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The lots of the airport's forecourt.
    static partial class City
    {
        /// <summary>
        /// Fills a lot of the forecourt with the things whose anchor lies in it: the police barriers on the hangar roads, the buffer stops at the ends of the tracks, the tram platform and
        /// the bus shelter, lamps, benches, trees and flower beds. Nothing stands on a road or a track or before the doors.
        /// </summary>
        static void FillForecourt(CityLot l)
        {
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            foreach (int r in Forecourt.HangarRoadI) p.Add(new double[] { r, Forecourt.BarrierJ, CityMap.CheckpointKind, 0 });
            foreach (double t in new[] { Forecourt.TrackNorth, Forecourt.TrackSouth }) p.Add(new double[] { Forecourt.TrackEndI + 0.35, t, CityMap.BufferKind, 0 });
            p.Add(new double[] { Forecourt.PlatformI, Forecourt.PlatformJ, 47, 0 });
            p.Add(new double[] { Forecourt.ShelterI, Forecourt.ShelterJ, CityMap.BusStopKind, 0 });
            // along the wall beside the lobby: lamps and benches
            foreach (double i in new[] { -7.5, -0.5, 6.5, 36.0, 43.0, 50.0 }) p.Add(new double[] { i, -25.6, 1, 0 });
            foreach (double i in new[] { 6.4, 39.0, 46.5 }) p.Add(new double[] { i, -26.2, 0, 0 });
            // flags at the two ends of the lobby
            p.Add(new double[] { Forecourt.LobbyI0 - 0.9, -26.4, 12, 1 }); p.Add(new double[] { Forecourt.LobbyI1 + 1.4, -26.4, 12, 2 });
            // the square between the drop-off lane and the road: flower tubs, beds, trees, lamps
            foreach (double[] q in new[] { new[] { 12.5, -22.6 }, new[] { 15.5, -20.6 }, new[] { 27.5, -22.6 }, new[] { 43.2, -20.4 } }) p.Add(new double[] { q[0], q[1], 6, (int)q[0] });
            foreach (double[] q in new[] { new[] { 15.0, -22.8 }, new[] { 25.0, -22.8 }, new[] { 37.2, -20.4 } }) p.Add(new double[] { q[0], q[1], 14, (int)q[0] });
            p.Add(new double[] { 17.0, -22.6, 0, 0 }); p.Add(new double[] { 23.8, -22.6, 0, 0 });
            // lamps along the road
            foreach (double i in new[] { -6.0, 0.0, 6.0, 14.0, 26.5, 34.0, 41.0, 52.0 }) p.Add(new double[] { i, -18.4, 1, 0 });
            p.Add(new double[] { 12.0, -25.6, 5, 0 }); p.Add(new double[] { 29.2, -25.7, 5, 0 });
            // beside the hangar roads: cones, and flower tubs on the lawns
            p.Add(new double[] { -6.3, -20.4, 38, 0 }); p.Add(new double[] { 6.3, -20.4, 38, 0 });
            foreach (double[] q in new[] { new[] { 47.5, -20.4 }, new[] { 52.6, -21.6 } }) p.Add(new double[] { q[0], q[1], 16, (int)(q[0] * 3) });
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
            double[][] trees = { new[] { -8.3, -22.6, 0 }, new[] { -8.3, -20.0, 3 }, new[] { 0.0, -21.6, 6 }, new[] { 8.8, -20.4, 4 }, new[] { 8.6, -23.4, 0 }, new[] { 13.2, -20.4, 5 }, new[] { 28.4, -20.4, 5 },
                new[] { 47.2, -24.4, 4 }, new[] { 49.0, -20.2, 0 }, new[] { 52.4, -24.2, 3 }, new[] { 53.2, -19.9, 6 }, new[] { 45.0, -24.6, 6 } };
            foreach (double[] q in trees) if (Holds(l, q[0], q[1])) AddTree(l, q[0], q[1], (int)q[2], Hash((int)q[0], (int)q[1], 77));
        }
    }
}
