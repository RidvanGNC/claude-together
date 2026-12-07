// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in a garage and what hangs on its far walls (the numbers the painter knows; the window, clock and notice are those of <see cref="HomeThing"/>).</summary>
    static class GarageThing
    {
        public const int Car = 1, Bench = 2, Shelf = 3, Chest = 4, Bike = 5, Boxes = 6, Washer = 7, Freezer = 8, Mower = 9, Barrel = 10;
        public const int Window = 101, Pegboard = 102, Clock = 104, Notice = 106;
    }

    /// <summary>What the painter keeps for a garage: where the cars stand.</summary>
    sealed class GarageLayout
    {
        public int Bays;
        public readonly List<double> CarI = new List<double>();
    }

    /// <summary>
    /// The inside of a garage of a gated site (docs/rework/10, phase 3): one to four cars side by side along the far wall, a workshop beside them (a bench with a vice, a tool
    /// trolley, steel shelves, boxes), a washing machine and a freezer, a bicycle and a lawn mower. The variant is the number of bays.
    /// </summary>
    static class GarageInterior
    {
        public static Interior Make(int bays)
        {
            bays = Math.Max(1, Math.Min(4, bays));
            Interior r = new Interior();
            r.Kind = InteriorKind.Garage; r.Variant = bays;
            double lastCar = 1.6 + (bays - 1) * 2.2, wsI = lastCar + 1.8;
            r.W = (int)Math.Ceiling(wsI + 6.5); r.D = bays > 1 ? 9 : 8;
            r.DoorFrom = r.W / 2.0 - 1.5; r.DoorTo = r.W / 2.0 + 1.5;
            GarageLayout lay = new GarageLayout(); lay.Bays = bays; r.Data = lay;
            for (int k = 0; k < bays; k++)
            {
                double ci = 1.6 + k * 2.2;
                lay.CarI.Add(ci);
                RoomThing car = r.Add(GarageThing.Car, ci - 0.55, 1.4, ci + 0.55, 3.3, 14); car.Seed = k;
                r.Spot("car", ci + 0.95, 2.4, ci + 1.15, 2.4, Heading.West, false);
            }
            RoomThing bench = r.Add(GarageThing.Bench, wsI, 0.05, wsI + 3.0, 0.95, 14); bench.Seed = bays;
            r.Spot("bench", wsI + 0.7, 1.3, wsI + 0.7, 1.6, Heading.North, false);
            r.Spot("bench", wsI + 2.1, 1.3, wsI + 2.1, 1.6, Heading.North, false);
            r.Add(GarageThing.Chest, wsI + 3.15, 0.1, wsI + 3.9, 0.8, 16).Seed = 1;
            r.Spot("chest", wsI + 3.55, 1.25, wsI + 3.55, 1.5, Heading.North, false);
            r.Add(GarageThing.Shelf, 0.05, 3.9, 0.55, 6.5, 38);
            r.Spot("shelf", 1.05, 4.5, 1.3, 4.5, Heading.West, false);
            r.Spot("shelf", 1.05, 5.9, 1.3, 5.9, Heading.West, false);
            r.Add(GarageThing.Boxes, 0.15, r.D - 1.1, 0.95, r.D - 0.25, 12).Seed = 2;
            r.Add(GarageThing.Barrel, 1.2, r.D - 0.95, 1.7, r.D - 0.45, 12);
            double w = r.W;
            r.Add(GarageThing.Washer, w - 2.35, 0.1, w - 1.55, 0.9, 14);
            r.Spot("washer", w - 1.95, 1.3, w - 1.95, 1.55, Heading.North, false);
            r.Add(GarageThing.Freezer, w - 1.35, 0.1, w - 0.15, 0.95, 20);
            r.Spot("freezer", w - 0.75, 1.35, w - 0.75, 1.6, Heading.North, false);
            r.Add(GarageThing.Mower, w - 1.9, 3.6, w - 0.9, 4.8, 10);
            r.Add(GarageThing.Bike, w - 2.4, r.D - 1.5, w - 0.6, r.D - 0.8, 12);
            r.Spot("bike", w - 1.5, r.D - 2.0, w - 1.5, r.D - 1.75, Heading.South, false);
            // the walls: a window over the first car and the bench, a pegboard of tools over the bench, a clock and a notice
            r.Wall(GarageThing.Window, true, 1.0, 2.4, 13, 33);
            r.Wall(GarageThing.Window, true, wsI + 0.3, wsI + 1.6, 18, 34);
            WallThing peg = new WallThing(); peg.Kind = GarageThing.Pegboard; peg.North = true; peg.A = wsI + 1.9; peg.B = wsI + 3.7; peg.Z0 = 16; peg.Z1 = 36; r.Walls.Add(peg);
            r.Wall(GarageThing.Clock, true, w - 3.6, w - 3.2, 28, 35);
            WallThing notice = new WallThing(); notice.Kind = GarageThing.Notice; notice.North = false; notice.A = 2.4; notice.B = 3.4; notice.Z0 = 16; notice.Z1 = 30; r.Walls.Add(notice);
            return r;
        }
    }

    /// <summary>
    /// The people of a garage: somebody who potters about in the morning and in the evening: at the bench with a tool, at a shelf, washing or polishing a car, at the washing
    /// machine or the freezer, with the bicycle. Nobody in the working day or at night.
    /// </summary>
    sealed class GarageLife : InteriorLife
    {
        public const int Owner = 0;
        public readonly int Bays;
        double arrival = 1.0;
        public int Jobs;

        public GarageLife(int bays, int seed) : base(GarageInterior.Make(bays), seed) { Bays = Math.Max(1, Math.Min(4, bays)); }

        /// <summary>How many people are in at an hour.</summary>
        public int Wanted(double hour)
        {
            bool busy = (hour >= 7.5 && hour < 9.2) || (hour >= 17.0 && hour < 21.5) || (hour >= 10 && hour < 12.5);
            return busy ? Math.Min(3, 1 + Bays / 2) : 0;
        }

        static readonly string[] Jobs3 = { "bench", "bench", "shelf", "car", "chest", "washer", "freezer", "bike" };

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival > 0) return;
            arrival = Between(6, 20);
            int here = People.FindAll(delegate(RoomPerson q) { return q.Role == Owner && !q.Leaving; }).Count;
            if (here < Wanted(hour))
            {
                RoomPerson p = Come(Owner, 200 + Rng.Next(1 << 20));
                if (!Next(p)) Leave(p);
            }
        }

        bool Next(RoomPerson p)
        {
            for (int tries = 0; tries < 6; tries++)
            {
                string group = Jobs3[Rng.Next(Jobs3.Length)];
                RoomSpot s = FreeSpot(group);
                if (s != null && GoTo(p, s)) { p.State = group; p.Wait = Between(15, 70); return true; }
            }
            return false;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.Arrived && p.Wait > 0) return;
            if (p.Arrived) Jobs++;
            if (Wanted(hour) == 0) { Leave(p); return; }
            if (Rng.Next(4) == 0 || !Next(p)) Leave(p);
        }
    }
}
