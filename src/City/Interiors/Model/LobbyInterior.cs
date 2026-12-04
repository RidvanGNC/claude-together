// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the main lobby of the airport and hangs on its walls (the numbers the painter knows).</summary>
    static class LobbyThing
    {
        public const int Belt = 1, Desk = 2, Chair = 3, Rope = 4, News = 5, Seat = 6, SeatBack = 7, Trolleys = 8, Info = 9, Kiosk = 10, Table = 11, XRay = 12, Arch = 13,
                         Rail = 14, Booth = 15, Screen = 16, Vending = 17, CafeBar = 18, CafeTable = 19, Stool = 20, Plant = 21, Hatch = 22;
        public const int Board = 101, SmallBoard = 102, Window = 103, Sign = 104, Gates = 105;
        public const int CheckInSign = 0, SecuritySign = 1, PassportSign = 2, ExitSign = 3;
    }

    /// <summary>
    /// The main lobby of the airport (docs/rework/08-ic-mekanlar.md), 32 by 14 tiles: from left to right the landside windows, the waiting seats and the news stand, two
    /// islands of check-in desks with their baggage belts, the kiosks, the information desk and the café; then two security lanes with their x-ray machines and
    /// detector arches, the passport booths and, behind glass, the way to the gates. A gap in the front of the barrier lets those who arrive out.
    /// </summary>
    static class LobbyInterior
    {
        public const double DoorFrom = 8.0, DoorTo = 11.0;
        public const int Desks = 6, Booths = 3;
        /// <summary>How long the closed hood is that a check-in belt runs into, and where its mouth is.</summary>
        public const double HatchLong = 0.9;
        public static double BeltEnd(int island) { return DeskI(island, Desks - 1) + 1.5; }
        public static readonly double[] LaneJ = { 4.2, 8.2 };
        public const double BarrierI = 23.55, GatesFrom = 29.7, GatesTo = 31.4;

        /// <summary>The left end of a desk of an island (0 the far one, 1 the near one).</summary>
        public static double DeskI(int island, int k) { return (island == 0 ? 7.0 : 5.0) + k * 1.8; }
        public static double BoothJ(int k) { return 2.0 + k * 2.9; }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Lobby; r.W = 32; r.D = 14; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the two islands: the belt, the agents, the desks and the lines before them
            for (int island = 0; island < 2; island++)
            {
                double belt = island == 0 ? 1.4 : 5.55, desk = island == 0 ? 2.7 : 6.85;
                r.Add(LobbyThing.Belt, DeskI(island, 0) - 0.2, belt, BeltEnd(island), belt + 0.55, 7).Seed = island;
                // the belt ends in a closed hood that goes down into the floor: the cases ride in and are carried away below
                r.Add(LobbyThing.Hatch, BeltEnd(island), belt - 0.08, BeltEnd(island) + HatchLong, belt + 0.63, 18).Seed = island;
                for (int k = 0; k < Desks; k++)
                {
                    double i = DeskI(island, k), mid = i + 0.65;
                    r.Add(LobbyThing.Desk, i, desk, i + 1.3, desk + 0.8, 13).Seed = island * Desks + k;
                    r.Add(LobbyThing.Chair, mid - 0.24, desk - 0.62, mid + 0.24, desk - 0.5, 14).Solid = false;
                    r.Spot("agent", mid, desk - 0.32, mid, desk - 0.32, Heading.South, true);
                    r.Spot("check", mid, desk + 1.25, mid, desk + 1.25, Heading.North, false);
                    r.Spot("queue", mid, desk + 2.0, mid, desk + 2.0, Heading.North, false);
                }
            }
            // ropes between the lines of the near island
            for (int k = 0; k < Desks - 1; k++) r.Add(LobbyThing.Rope, DeskI(1, k) + 1.5, 8.0, DeskI(1, k) + 1.6, 9.4, 9).Solid = false;

            // by the left wall: the news stand, the waiting seats, the luggage trolleys
            r.Add(LobbyThing.News, 1.2, 0.1, 3.8, 0.9, 27);
            r.Spot("news", 1.9, 1.45, 1.9, 1.45, Heading.North, false);
            r.Spot("news", 3.1, 1.45, 3.1, 1.45, Heading.North, false);
            for (int row = 0; row < 2; row++)
                for (int k = 0; k < 3; k++)
                {
                    double i = 1.4 + k * 0.85, j = 8.5 + row * 1.7;
                    r.Add(LobbyThing.Seat, i - 0.3, j - 0.25, i + 0.3, j + 0.12, 6);
                    r.Add(LobbyThing.SeatBack, i - 0.3, j + 0.14, i + 0.3, j + 0.25, 13);
                    r.Spot("seat", i, j - 0.02, i, j - 0.65, Heading.North, true);
                }
            r.Add(LobbyThing.Trolleys, 4.0, 12.75, 5.8, 13.45, 11);

            // the information desk, the kiosks and the café
            r.Add(LobbyThing.Info, 12.0, 11.0, 14.0, 11.7, 13);
            r.Spot("info", 13.0, 10.55, 13.0, 10.55, Heading.South, false);
            r.Spot("ask", 12.5, 12.15, 12.5, 12.15, Heading.North, false);
            r.Spot("ask", 13.5, 12.15, 13.5, 12.15, Heading.North, false);
            for (int k = 0; k < 3; k++)
            {
                double i = 16.3 + k * 1.35;
                r.Add(LobbyThing.Kiosk, i, 10.15, i + 0.5, 10.65, 22).Seed = k;
                r.Spot("kiosk", i + 0.25, 11.15, i + 0.25, 11.15, Heading.North, false);
            }
            r.Add(LobbyThing.CafeBar, 17.4, 12.15, 20.0, 12.95, 14);
            r.Spot("barista", 18.7, 11.75, 18.7, 11.75, Heading.South, false);
            r.Spot("cafebar", 18.1, 13.4, 18.1, 13.4, Heading.North, false);
            r.Spot("cafebar", 19.3, 13.4, 19.3, 13.4, Heading.North, false);
            int table = 0;
            foreach (double j in new[] { 11.5, 13.0 })
            {
                r.Add(LobbyThing.CafeTable, 21.1, j - 0.3, 21.7, j + 0.3, 10).Seed = table++;
                foreach (double i in new[] { 20.65, 22.15 })
                {
                    r.Add(LobbyThing.Stool, i - 0.18, j - 0.18, i + 0.18, j + 0.18, 5).Solid = false;
                    r.Spot("cafeseat", i, j, i < 21 ? 20.35 : 22.55, j, i < 21 ? Heading.East : Heading.West, true);
                }
            }

            // the barrier between landside and airside, open at the two lanes and, near the front, as the way out
            r.Add(LobbyThing.Rail, BarrierI, 0.0, BarrierI + 0.2, 1.5, 10);
            r.Add(LobbyThing.Rail, BarrierI, 1.5, BarrierI + 0.2, LaneJ[0] - 1.05, 10);
            r.Add(LobbyThing.Rail, BarrierI, LaneJ[0] + 1.05, BarrierI + 0.2, LaneJ[1] - 1.05, 10);
            r.Add(LobbyThing.Rail, BarrierI, LaneJ[1] + 1.05, BarrierI + 0.2, 12.4, 10);
            r.Add(LobbyThing.Rail, BarrierI, 13.5, BarrierI + 0.2, 14.0, 10);
            for (int lane = 0; lane < 2; lane++)
            {
                double j = LaneJ[lane];
                r.Add(LobbyThing.Table, 21.6, j - 0.9, 22.85, j - 0.25, 9).Seed = lane * 2;
                r.Add(LobbyThing.XRay, 22.85, j - 1.05, 24.35, j - 0.15, 19).Seed = lane;
                r.Add(LobbyThing.Table, 24.35, j - 0.9, 25.6, j - 0.25, 9).Seed = lane * 2 + 1;
                // the arch bars the walking grid: only the screening walks through it (by a way of its own)
                r.Add(LobbyThing.Arch, BarrierI - 0.05, j + 0.12, BarrierI + 0.25, j + 1.05, 27).Seed = lane;
                r.Spot("secbelt", 22.2, j + 0.4, 22.2, j + 0.4, Heading.North, false);
                r.Spot("secwait", 21.2, j + 0.6, 21.2, j + 0.6, Heading.East, false);
                r.Spot("secwait", 20.4, j + 0.6, 20.4, j + 0.6, Heading.East, false);
                r.Spot("secpick", 25.0, j + 0.4, 25.0, j + 0.4, Heading.North, false);
                r.Spot("screener", 24.8, j - 1.45, 24.8, j - 1.45, Heading.South, false);
                r.Spot("guard", 24.4, j + 1.35, 24.4, j + 1.35, Heading.West, false);
            }

            // the passport booths and the glass before the way to the gates
            for (int k = 0; k < Booths; k++)
            {
                double j = BoothJ(k);
                r.Add(LobbyThing.Booth, 26.6, j, 27.9, j + 0.75, 20).Seed = k;
                r.Spot("officer", 27.25, j - 0.35, 27.25, j - 0.35, Heading.South, true);
                r.Spot("passport", 27.25, j + 1.3, 27.25, j + 1.3, Heading.North, false);
                r.Spot("passwait", 26.2, j + 1.35, 26.2, j + 1.35, Heading.East, false);
            }
            for (int k = 0; k < 8; k++) r.Add(LobbyThing.Screen, 29.4, 1.6 + k * 1.3, 29.55, 2.9 + k * 1.3, 24).Seed = k;
            r.Add(LobbyThing.Vending, 31.2, 9.0, 31.9, 10.2, 24);
            r.Add(LobbyThing.Plant, 31.2, 12.9, 31.8, 13.5, 22);
            r.Spot("gates", (GatesFrom + GatesTo) / 2, 0.75, (GatesFrom + GatesTo) / 2, 0.75, Heading.North, false);
            r.Spot("door", 9.5, 13.6, 9.5, 13.6, Heading.South, false);

            r.Add(LobbyThing.Plant, 0.15, 0.15, 0.7, 0.7, 22).Seed = 1;
            r.Add(LobbyThing.Plant, 0.15, 13.2, 0.7, 13.75, 22);
            r.Add(LobbyThing.Plant, 6.9, 13.15, 7.5, 13.75, 22).Seed = 1;

            // on the far wall: the departure boards and the signs, the way to the gates; the landside windows on the left wall
            r.Wall(LobbyThing.Board, true, 7.2, 15.6, 20, 49);
            r.Wall(LobbyThing.Sign, true, 4.6, 6.8, 36, 45);
            r.Walls[r.Walls.Count - 1].Seed = LobbyThing.CheckInSign;
            r.Wall(LobbyThing.SmallBoard, true, 16.4, 19.6, 24, 46);
            r.Wall(LobbyThing.Sign, true, 20.8, 23.2, 36, 45);
            r.Walls[r.Walls.Count - 1].Seed = LobbyThing.SecuritySign;
            r.Wall(LobbyThing.Sign, true, 25.9, 28.3, 36, 45);
            r.Walls[r.Walls.Count - 1].Seed = LobbyThing.PassportSign;
            r.Wall(LobbyThing.Gates, true, GatesFrom, GatesTo, 0, 40);
            r.Portal(r.Walls[r.Walls.Count - 1], InteriorKind.Gates);
            for (int k = 0; k < 4; k++) r.Wall(LobbyThing.Window, false, 0.9 + k * 3.2, 3.7 + k * 3.2, 9, 46);
            return r;
        }
    }
}
