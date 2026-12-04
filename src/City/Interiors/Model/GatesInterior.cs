// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the hall of the gates and hangs on its walls (the numbers the painter knows).</summary>
    static class GateThing
    {
        public const int Podium = 1, Seat = 2, SeatBack = 3, Board = 4, Buffet = 5, Shelf = 6, Till = 7, LobbySign = 8, Water = 9, Plant = 10;
        public const int Window = 101, Door = 102, WcDoor = 103, WcSign = 104;
    }

    /// <summary>
    /// The hall where the passengers wait (docs/rework/08-ic-mekanlar.md), 32 by 11 tiles: along the far wall four gates with their desks and between them the great
    /// windows onto the apron; rows of seats facing the windows before each gate; in front a screen of departures, a buffet and the duty free shop; the toilets are
    /// behind two doors in the left wall. The way back to the lobby is the glass door in the right near wall; the doors of the gates lead out into the city.
    /// </summary>
    static class GatesInterior
    {
        public const double DoorFrom = 4.2, DoorTo = 6.6;                  // the door to the lobby, along j in the right near wall
        public static readonly double[] WcJ = { 4.65, 5.95 };               // the middles of the two toilet doors in the left wall
        public const int Gates = 4, SeatsPerGate = 15, QueuePlaces = 4;     // places in the line behind its head

        /// <summary>The middle of a gate's door.</summary>
        public static double GateI(int k) { return 5.0 + k * 7.5; }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Gates; r.W = 32; r.D = 11; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo; r.SideDoor = true;
            for (int k = 0; k < Gates; k++)
            {
                double c = GateI(k);
                r.Add(GateThing.Podium, c + 1.1, 1.35, c + 2.2, 2.0, 13).Seed = k;
                r.Spot("agent", c + 1.65, 1.0, c + 1.65, 1.0, Heading.South, false);
                r.Spot("boardhead", c, 1.75, c, 1.75, Heading.North, false);
                r.Spot("boardq", c, 2.45, c, 2.45, Heading.North, false);
                r.Spot("boardq", c, 3.15, c, 3.15, Heading.North, false);
                r.Spot("boardq", c - 0.75, 3.25, c - 0.75, 3.25, Heading.East, false);        // round the corner, along the front of the seats
                r.Spot("boardq", c - 1.5, 3.25, c - 1.5, 3.25, Heading.East, false);
            }
            // the seats, a block before each gate, listed gate by gate
            for (int k = 0; k < Gates; k++)
                for (int row = 0; row < 3; row++)
                    for (int m = 0; m < 5; m++)
                    {
                        double i = GateI(k) - 2.0 + m * 0.8, j = 4.1 + row * 1.4;
                        r.Add(GateThing.Seat, i - 0.32, j - 0.25, i + 0.32, j + 0.12, 6).Seed = m;
                        r.Add(GateThing.SeatBack, i - 0.32, j + 0.14, i + 0.32, j + 0.25, 13).Seed = m;
                        r.Spot("seat", i, j - 0.02, i, j - 0.65, Heading.North, true);
                    }
            // in front: the screen, the buffet, the duty free shop and its till
            r.Add(GateThing.Board, 12.9, 8.9, 17.1, 9.15, 31);
            r.Add(GateThing.Buffet, 19.0, 9.1, 21.8, 9.75, 14);
            r.Spot("seller", 20.4, 8.65, 20.4, 8.65, Heading.South, false);
            r.Spot("buffet", 19.6, 10.35, 19.6, 10.35, Heading.North, false);
            r.Spot("buffet", 21.2, 10.35, 21.2, 10.35, Heading.North, false);
            r.Add(GateThing.Shelf, 23.2, 8.25, 27.6, 8.8, 17);
            r.Add(GateThing.Shelf, 23.2, 10.15, 27.6, 10.7, 15).Seed = 1;
            r.Spot("shop", 23.9, 9.45, 23.9, 9.45, Heading.North, false);
            r.Spot("shop", 25.4, 9.45, 25.4, 9.45, Heading.South, false);
            r.Spot("shop", 26.9, 9.45, 26.9, 9.45, Heading.North, false);
            r.Add(GateThing.Till, 28.2, 9.1, 29.4, 9.7, 13);
            r.Spot("seller", 28.8, 8.65, 28.8, 8.65, Heading.South, false);
            RoomThing sign = r.Add(GateThing.LobbySign, 31.84, DoorFrom - 0.1, 32.0, DoorTo + 0.1, 40);         // over the door to the lobby
            sign.Z0 = 28; sign.Solid = false;
            foreach (double j in WcJ) r.Spot("wc", 0.65, j, 0.65, j, Heading.West, false);
            r.Add(GateThing.Water, 0.2, 9.6, 0.75, 10.15, 20);
            r.Add(GateThing.Plant, 0.15, 0.15, 0.7, 0.7, 22);
            r.Add(GateThing.Plant, 8.2, 10.2, 8.75, 10.75, 22).Seed = 1;
            r.Add(GateThing.Plant, 31.2, 10.2, 31.8, 10.8, 22);

            // on the far wall: the windows onto the one apron (through the one right of each gate its stand is seen) and the doors; on the left wall the toilets
            foreach (double[] w in new[] { new[] { 0.7, 3.7 }, new[] { 6.4, 10.9 }, new[] { 13.9, 18.4 }, new[] { 21.4, 25.9 }, new[] { 28.7, 31.7 } })
            {
                r.Wall(GateThing.Window, true, w[0], w[1], 11, 47);
                r.Walls[r.Walls.Count - 1].Seed = r.Walls.Count - 1;
            }
            for (int k = 0; k < Gates; k++) { r.Wall(GateThing.Door, true, GateI(k) - 0.75, GateI(k) + 0.75, 0, 36); r.Walls[r.Walls.Count - 1].Seed = k; r.StreetPortal(r.Walls[r.Walls.Count - 1]); }
            r.Wall(GateThing.Window, false, 0.8, 3.2, 14, 44);
            r.Walls[r.Walls.Count - 1].Seed = -1;
            for (int k = 0; k < WcJ.Length; k++) { r.Wall(GateThing.WcDoor, false, WcJ[k] - 0.5, WcJ[k] + 0.5, 0, 34); r.Walls[r.Walls.Count - 1].Seed = k; }
            r.Wall(GateThing.WcSign, false, 4.15, 6.45, 37, 47);
            r.DoorPortal(InteriorKind.Lobby);
            r.Wall(GateThing.Window, false, 7.4, 10.2, 14, 44);
            r.Walls[r.Walls.Count - 1].Seed = -1;
            return r;
        }
    }
}
