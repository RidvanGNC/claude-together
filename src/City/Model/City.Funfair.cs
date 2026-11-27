// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The lots of the funfair.
    static partial class City
    {
        /// <summary>Fills a lot of the funfair: the fence, the gates with their ticket booths, the rides, stalls, trees and lamps whose middle lies in it.</summary>
        static void FillFunfair(CityLot l)
        {
            List<double[]> p = new List<double[]>();                         // i, j, kind, seed
            for (double i = Funfair.I0 + 0.5; i < Funfair.I1; i += 1.0)
                if (Math.Abs(i - Funfair.GateI) > Funfair.GateHalf) { p.Add(new double[] { i, Funfair.FenceNorth, CityMap.FunFenceKind, 0 }); p.Add(new double[] { i, Funfair.FenceSouth, CityMap.FunFenceKind, 0 }); }
            for (double j = Funfair.J0 + 0.5; j < Funfair.J1; j += 1.0)
                if (Math.Abs(j - Funfair.GateJ) > Funfair.GateHalf) { p.Add(new double[] { Funfair.FenceWest, j, CityMap.FunFenceKind, 1 }); p.Add(new double[] { Funfair.FenceEast, j, CityMap.FunFenceKind, 1 }); }
            foreach (double gi in new[] { Funfair.FenceWest, Funfair.FenceEast })              // the paths lie between two tiles: a piece closes up to the gate on each side
            {
                p.Add(new double[] { gi, Funfair.GateJ - 2.0, CityMap.FunFenceKind, 1 }); p.Add(new double[] { gi, Funfair.GateJ + 2.0, CityMap.FunFenceKind, 1 });
            }
            // the four gates, each with a ticket booth on either side just inside
            foreach (double gj in new[] { Funfair.FenceNorth, Funfair.FenceSouth })
            {
                p.Add(new double[] { Funfair.GateI, gj, 45, 0 });
                double inside = gj < 0 ? gj + 0.75 : gj - 0.75;
                p.Add(new double[] { Funfair.GateI - 1.9, inside, CityMap.TicketKind, 0 }); p.Add(new double[] { Funfair.GateI + 1.9, inside, CityMap.TicketKind, 1 });
            }
            foreach (double gi in new[] { Funfair.FenceWest, Funfair.FenceEast })
            {
                p.Add(new double[] { gi, Funfair.GateJ, 45, 1 });
                double inside = gi < -20 ? gi + 0.75 : gi - 0.75;
                p.Add(new double[] { inside, Funfair.GateJ - 1.9, CityMap.TicketKind, 2 }); p.Add(new double[] { inside, Funfair.GateJ + 1.9, CityMap.TicketKind, 3 });
            }
            // the rides: north-west the roller coaster and the drop tower, north-east the big wheel and the pirate ship,
            // south-west the big top, the teacups and the haunted house, south-east the carousel, the swings and the bumper cars
            p.Add(new double[] { -29.5, -2.9, 43, 0 }); p.Add(new double[] { -25.2, -3.4, CityMap.DropTowerKind, 0 });
            p.Add(new double[] { -18.3, -3.0, 41, 0 }); p.Add(new double[] { -13.4, -3.0, CityMap.PirateKind, 0 });
            p.Add(new double[] { -30.2, 4.8, 46, 0 }); p.Add(new double[] { -26.4, 5.2, CityMap.TeacupKind, 0 }); p.Add(new double[] { -25.0, 3.0, CityMap.HauntedKind, 0 });
            p.Add(new double[] { -18.7, 4.8, 42, 0 }); p.Add(new double[] { -15.6, 4.2, CityMap.SwingRideKind, 0 }); p.Add(new double[] { -12.5, 5.0, CityMap.BumperKind, 0 });
            // stalls along the paths, benches, bins and lamps
            double[][] stalls = { new[] { -29.9, -0.6 }, new[] { -26.8, -0.6 }, new[] { -16.4, -0.6 }, new[] { -13.2, -0.6 }, new[] { -29.4, 2.6 }, new[] { -20.0, 2.6 }, new[] { -13.4, 2.6 } };
            for (int k = 0; k < stalls.Length; k++) p.Add(new double[] { stalls[k][0], stalls[k][1], 44, k });
            foreach (double bi in new[] { -27.8, -24.2, -18.6, -15.0 }) p.Add(new double[] { bi, 2.25, 0, 1 });
            foreach (double bi in new[] { -28.0, -14.8 }) p.Add(new double[] { bi, -0.4, 5, 0 });
            foreach (double li in new[] { -28.0, -23.8, -19.2, -14.2 }) { p.Add(new double[] { li, -0.2, 1, 0 }); p.Add(new double[] { li, 2.05, 1, 0 }); }
            foreach (double[] q in p) if (Holds(l, q[0], q[1])) AddProp(l, q[0], q[1], (int)q[2], (int)q[3]);
            double[][] trees = { new[] { -32.4, -5.3, 4 }, new[] { -32.4, 7.2, 0 }, new[] { -10.7, -5.3, 4 }, new[] { -10.7, 7.2, 0 }, new[] { -26.0, -5.4, 3 }, new[] { -16.0, -5.4, 3 }, new[] { -27.8, 7.3, 3 }, new[] { -14.5, 7.3, 3 } };
            foreach (double[] q in trees) if (Holds(l, q[0], q[1])) AddTree(l, q[0], q[1], (int)q[2], Hash((int)(q[0] * 3), (int)(q[1] * 3), 80));
        }
    }
}
