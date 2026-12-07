// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The street of food (docs/rework/10, phase 12): the north east quarter of the map of trade and food. Three restaurants stand along a plaza, each of its own kind (Aurelle, a fine-dining
    /// hall; Hanabe, a sushi counter; Sofra, a lokanta with tables outside), and in front of them five street stalls (döner, simit, fish in bread, grilled offal, corn and chestnuts) with their
    /// vendors and queues. Every name is made up (Brands).
    /// </summary>
    sealed partial class CommerceSheet
    {
        public static readonly double[] RestaurantI0 = { 52.5, 68.5, 82.0 }, RestaurantI1 = { 66.5, 80.0, 94.0 }, RestaurantJ0 = { 28.0, 30.0, 32.0 }, RestaurantDoor = { 59.5, 74.0, 88.0 };
        public const double RestaurantJ1 = 39.0;
        public static readonly double[] StallI = { 55.5, 63.5, 69.5, 78.5, 91.5 };
        public const double StallJ0 = 41.0, StallJ1 = 43.2;
        public static readonly double[] TableSetI = { 81.6, 84.0 };
        public const int Stalls = 5;

        void FoodStreet()
        {
            Fill(52, 2, 94, 26, AnnexGround.Lawn);
            Fill(52, 24, 94, 26, AnnexGround.Path);
            Fill(52, 26, 94, 46, AnnexGround.Pavement);
            Fill(52, 39, 94, 46, AnnexGround.Plaza);                                  // the plaza in front of the doors

            for (int k = 0; k < 3; k++)
            {
                AnnexThing r = Put(AnnexKind.Restaurant, RestaurantI0[k], RestaurantJ0[k], RestaurantI1[k], RestaurantJ1, k == 0 ? 80 : (k == 1 ? 72 : 62), k, true);
                r.Enter = "restaurant:" + k;
            }
            for (int k = 0; k < Stalls; k++) Put(AnnexKind.Stall, StallI[k] - 1.5, StallJ0, StallI[k] + 1.5, StallJ1, 30, k, true);
            foreach (double i in TableSetI) Put(AnnexKind.TableSet, i - 0.9, 40.6, i + 0.9, 42.4, 30, 0, true);
            for (double i = 53; i < 94; i += 6.5) Spot(AnnexKind.Lamp, i, 45.4, 0.4, 44, 0);
            foreach (double i in new[] { 53.0, 66.0, 81.0, 93.4 }) Spot(AnnexKind.Tree, i, 44.8, 0.8, 40, 0);
            for (double i = 53.4; i < 60; i += 2.2) Spot(AnnexKind.FlowerBed, i, 26.8, 1.6, 8, (int)i);
            Trees(53, 3, 93, 22, 4, 2, -1);
            Place("Aurelle", 59.5, 36, 80);
            Place("Hanabe", 74, 36, 70);
            Place("Sofra", 88, 38, 60);
            Place("Street food", 73, 42, 20);
        }

        static void FoodWalkers(List<AnnexWalker> l)
        {
            Walk(l, Way(54, 45.8, 93, 45.8), 5, 0.5, Casting.Anybody, 9601, 11, 23);                    // strolling along the plaza
            Walk(l, Way(54, 46.35, 93, 46.35), 3, 0.65, Casting.Anybody, 9611, 9, 22);
            for (int k = 0; k < Stalls; k++)
                Walk(l, Way(StallI[k] - 0.5, 43.9, StallI[k] + 0.5, 43.9), 2, 0.04, Casting.Anybody, 9700 + k * 10, 10, 22);   // the queue at a stall
            Walk(l, Way(80.4, 43.6, 85.2, 43.6), 1, 0.12, Casting.Waiter, 9801, 8, 22);                // the waiter of the lokanta between its tables
            Walk(l, Way(58.8, 39.6, 60.4, 39.6), 1, 0.05, Casting.Waiter, 9811, 12, 23);              // the doorman of Aurelle
            Walk(l, Way(56, 24.8, 92, 24.8), 2, 0.4, Casting.Anybody, 9821, 8, 20);                    // the path behind
        }

        /// <summary>The hours a stall is open, and what its vendor does (the cook sort for the stalls with a fire).</summary>
        public static bool StallOpen(int k, double hour) { return hour >= 9.5 && hour < 22.0; }
        public static int VendorSort(int k) { return k == 1 || k == 4 ? Casting.Anybody : Casting.Cook; }
    }
}
