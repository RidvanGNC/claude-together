// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the sports hall and hangs on its walls (the numbers the painter knows).</summary>
    static class GymThing
    {
        public const int Court = 1, Stand = 2, HoopPost = 3, Board = 4, Rim = 5, NetPost = 6, Net = 7, Ladder = 8, Bench = 9, Table = 10, Fence = 11, BallRack = 12,
                         Mats = 13, Vault = 14, Water = 15, Chair = 16, ChairBack = 17;
        public const int Scoreboard = 101, Window = 102, Pennants = 103, Door = 104, Clock = 105;
    }

    /// <summary>
    /// The school's sports hall (docs/rework/08-ic-mekanlar.md), 20 by 14 tiles. The court lies along the hall with a hoop at each end and posts for a volleyball net in
    /// the middle; three rows of seats rise along the far wall, with the doors of the changing rooms beside them; wall bars on the left wall under high windows and the
    /// scoreboard; along the front the benches of the two sides, the scorer's table by the way in and a fenced corner for the equipment.
    /// </summary>
    static class GymInterior
    {
        public const double DoorFrom = 6.9, DoorTo = 8.5;
        public const double CourtI0 = 3.0, CourtI1 = 17.0, CourtJ0 = 3.9, CourtJ1 = 11.3, MidI = 10.0, MidJ = 7.6;
        public const double HoopWI = 3.6, HoopEI = 16.4;          // the middle of each ring
        public const int RimHigh = 30, NetHigh = 22, Rows = 3;

        /// <summary>Where a side's changing room door is on the far wall (its middle along i), and how near the wall one steps into it.</summary>
        public static double ChangingDoor(int side) { return side == 0 ? 17.9 : 19.25; }
        public const double ChangingFoot = 0.35;

        /// <summary>The middle of a row of seats (0 the highest, against the wall) and how high one sits there.</summary>
        public static double RowJ(int row) { return 0.5 + 0.8 * row; }
        public static int RowHigh(int row) { return 6 * (Rows - row); }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Gym; r.W = 20; r.D = 14; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the floor of the game: only the players go there (nobody else walks across it)
            r.Add(GymThing.Court, CourtI0, CourtJ0, CourtI1, CourtJ1, 0);

            // the three rows of seats, in pieces two tiles long
            for (int row = 0; row < Rows; row++)
                for (int k = 0; k < 7; k++)
                    r.Add(GymThing.Stand, 3.0 + k * 2.0, 0.1 + row * 0.8, 5.0 + k * 2.0, 0.9 + row * 0.8, RowHigh(row)).Seed = row;
            for (int row = 0; row < Rows; row++)
                for (int k = 0; k < 19; k++)
                {
                    double i = 3.5 + k * 0.72;
                    r.Spot("seat", i, RowJ(row), i, 2.9, Heading.South, true);
                }

            // the hoops: a post behind each end, the board and the ring above the floor
            foreach (bool east in new[] { false, true })
            {
                double post = east ? 17.15 : 2.35, board = east ? 16.75 : 3.17, rim = east ? HoopEI : HoopWI;
                RoomThing p = r.Add(GymThing.HoopPost, post, MidJ - 0.25, post + 0.5, MidJ + 0.25, 36); p.Seed = east ? 1 : 0;
                RoomThing b = r.Add(GymThing.Board, board, MidJ - 0.7, board + 0.08, MidJ + 0.7, 44); b.Z0 = 27; b.Solid = false; b.Seed = east ? 1 : 0;
                RoomThing ring = r.Add(GymThing.Rim, rim - 0.2, MidJ - 0.2, rim + 0.2, MidJ + 0.2, RimHigh + 1); ring.Z0 = RimHigh - 7; ring.Solid = false; ring.Seed = east ? 1 : 0;
            }
            // the posts of the volleyball net, and the net in pieces (drawn only while it is up)
            r.Add(GymThing.NetPost, MidI - 0.1, CourtJ0 - 0.35, MidI + 0.1, CourtJ0 - 0.15, NetHigh + 3);
            r.Add(GymThing.NetPost, MidI - 0.1, CourtJ1 + 0.15, MidI + 0.1, CourtJ1 + 0.35, NetHigh + 3);
            for (int k = 0; k < 8; k++)
            {
                double j = CourtJ0 - 0.15 + k * (CourtJ1 - CourtJ0 + 0.3) / 8;
                RoomThing net = r.Add(GymThing.Net, MidI - 0.03, j, MidI + 0.03, j + (CourtJ1 - CourtJ0 + 0.3) / 8, NetHigh); net.Z0 = NetHigh - 10; net.Solid = false; net.Seed = k;
            }

            // wall bars on the left wall
            for (int k = 0; k < 3; k++) r.Add(GymThing.Ladder, 0.05, 1.0 + k * 1.1, 0.35, 2.0 + k * 1.1, 32).Seed = k;
            for (int k = 0; k < 3; k++) r.Add(GymThing.Ladder, 0.05, 10.0 + k * 1.1, 0.35, 11.0 + k * 1.1, 32).Seed = k + 1;

            // the benches of the two sides, six places each (four on the bench, two standing beside it)
            r.Add(GymThing.Bench, 3.5, 12.45, 6.4, 12.9, 6);
            r.Add(GymThing.Bench, 13.6, 12.45, 16.5, 12.9, 6).Seed = 1;
            foreach (double start in new[] { 3.9, 14.0 })
            {
                string group = start < 10 ? "benchA" : "benchB";
                for (int k = 0; k < 4; k++) r.Spot(group, start + k * 0.7, 12.68, start + k * 0.7, 12.1, Heading.North, true);
                for (int k = 0; k < 2; k++) r.Spot(group, start + 0.35 + k * 1.4, 11.85, start + 0.35 + k * 1.4, 11.85, Heading.North, false);
            }

            // the scorer's table by the way in, the scorer behind it
            r.Add(GymThing.Table, 9.0, 12.15, 11.2, 12.75, 11);
            RoomThing seat = r.Add(GymThing.Chair, 9.84, 13.15, 10.36, 13.52, 6); seat.Solid = false;
            RoomThing back = r.Add(GymThing.ChairBack, 9.84, 13.54, 10.36, 13.65, 14); back.Solid = false;
            r.Spot("scorer", 10.1, 13.28, 11.6, 13.3, Heading.North, true);

            // the fenced corner of the equipment
            r.Add(GymThing.Fence, 17.8, 11.5, 17.95, 12.6, 11).Seed = 1;
            r.Add(GymThing.Fence, 18.8, 11.35, 20.0, 11.5, 11);
            r.Add(GymThing.BallRack, 18.2, 11.7, 19.8, 12.25, 14);
            r.Add(GymThing.Mats, 18.3, 12.7, 19.9, 13.85, 8);
            r.Add(GymThing.Vault, 17.95, 13.2, 18.25, 13.9, 13);
            r.Add(GymThing.Water, 0.5, 13.2, 1.05, 13.75, 20);

            // where the referee stands and goes along the side, and where a late one waits before going up to the seats
            r.Spot("referee", 9.2, 11.95, 9.2, 11.95, Heading.North, false);
            r.Spot("door", 7.7, 13.55, 7.7, 13.55, Heading.North, false);

            // on the far wall: high windows, pennants, a clock, the doors of the changing rooms; on the left wall: the scoreboard and windows
            foreach (double i in new[] { 4.4, 9.0, 13.6 }) r.Wall(GymThing.Window, true, i, i + 2.0, 32, 47);
            r.Wall(GymThing.Pennants, true, 6.6, 8.8, 34, 48);
            r.Wall(GymThing.Pennants, true, 11.2, 13.4, 34, 48);
            r.Wall(GymThing.Clock, true, 1.4, 2.1, 33, 45);
            for (int side = 0; side < 2; side++)
            {
                r.Wall(GymThing.Door, true, ChangingDoor(side) - 0.55, ChangingDoor(side) + 0.55, 0, 34);
                r.Walls[r.Walls.Count - 1].Seed = side;
                r.Portal(r.Walls[r.Walls.Count - 1], InteriorKind.Changing, side);
            }
            r.Wall(GymThing.Scoreboard, false, 5.2, 10.0, 27, 50);
            r.Wall(GymThing.Window, false, 1.2, 3.8, 36, 48);
            r.Wall(GymThing.Window, false, 11.2, 13.4, 36, 48);
            return r;
        }
    }
}
