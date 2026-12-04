// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in a bank and hangs on its walls (the numbers the painter knows).</summary>
    static class BankThing
    {
        public const int Counter = 1, Atm = 2, Seat = 3, SeatBack = 4, Kiosk = 5, Desk = 6, Chair = 7, GlassI = 8, GlassJ = 9, VaultWallI = 10, VaultWallJ = 11, VaultDoor = 12,
                         Boxes = 13, VaultTable = 14, Booth = 15, BossDesk = 16, Cabinet = 17, Plant = 18, Water = 19, Gate = 20,
                         SteelFiles = 21, Sideboard = 22, BinderShelf = 23, GlassCabinet = 24, Copier = 25, ArchiveBoxes = 26, PaperDesk = 27, PaperPile = 28, GlassDoor = 29;
        public const int Window = 101, Sign = 102, Display = 103, Clock = 104, Poster = 105, AtmSign = 106, Camera = 107;
    }

    /// <summary>
    /// The bank branch (docs/rework/08-ic-mekanlar.md), 16 by 12 tiles. The way in is in the front wall; the cash machines stand along the left wall, rows of seats and the
    /// ticket machine before the glass counter with its four windows, the advisers' desks on the right, the manager's glass room with its glass door in the near right
    /// corner, and the vault behind its high wall with the round door in the far right corner, the booth for looking into a safe deposit box beside it.
    /// </summary>
    static class BankInterior
    {
        public const double DoorFrom = 6.6, DoorTo = 8.8;
        public const double VaultFrontJ = 4.35, VaultDoorFrom = 13.0, VaultDoorTo = 14.8;
        public const int VaultHigh = 40;
        public const double OfficeDoorFrom = 14.35, OfficeDoorTo = 15.45, OfficeDoorJ = 8.4;      // the glass door of the manager's room
        public static readonly double[] WindowI = { 2.6, 4.6, 6.6, 8.6 };

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Bank; r.W = 16; r.D = 12; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the counter and its windows, the little gate to the staff's side of it
            r.Add(BankThing.Counter, 1.6, 3.55, 9.8, 4.35, 24);
            r.Add(BankThing.Gate, 0.0, 3.8, 1.6, 4.0, 9);
            for (int k = 0; k < 4; k++)
            {
                double i = WindowI[k];
                r.Add(BankThing.Chair, i - 0.28, 2.62, i + 0.28, 2.74, 15).Solid = false;       // its box is the back, behind whoever sits
                r.Spot("teller", i, 2.98, i, 2.4, Heading.South, true);
                r.Spot("window", i, 4.95, i, 5.3, Heading.North, false);
            }
            // the back office behind the tellers: different cabinets along the two far walls, two desks heaped with papers, bundles on the floor
            r.Add(BankThing.SteelFiles, 0.1, 0.05, 1.0, 0.6, 28);
            r.Add(BankThing.Sideboard, 1.1, 0.05, 2.75, 0.55, 15);
            r.Add(BankThing.BinderShelf, 2.85, 0.05, 3.8, 0.55, 31);
            r.Add(BankThing.SteelFiles, 3.9, 0.05, 4.65, 0.6, 22).Seed = 1;
            r.Add(BankThing.GlassCabinet, 4.75, 0.05, 6.0, 0.55, 30);
            r.Add(BankThing.Copier, 6.15, 0.05, 7.05, 0.65, 17);
            r.Add(BankThing.SteelFiles, 7.2, 0.05, 8.3, 0.6, 21).Seed = 2;      // low: the number display hangs above it
            r.Add(BankThing.ArchiveBoxes, 8.4, 0.05, 9.35, 0.65, 24);
            r.Add(BankThing.BinderShelf, 0.05, 0.75, 0.55, 1.95, 27).Seed = 1;
            r.Add(BankThing.SteelFiles, 0.05, 2.05, 0.6, 2.75, 20).Seed = 3;
            r.Add(BankThing.ArchiveBoxes, 0.05, 2.85, 0.6, 3.55, 16).Seed = 1;
            r.Add(BankThing.PaperDesk, 1.45, 1.1, 3.25, 1.85, 12);
            r.Add(BankThing.PaperDesk, 6.0, 1.15, 7.75, 1.9, 12).Seed = 1;
            r.Add(BankThing.PaperPile, 3.45, 1.2, 3.85, 1.6, 12);
            r.Add(BankThing.PaperPile, 8.1, 1.45, 8.5, 1.85, 9).Seed = 1;
            r.Add(BankThing.PaperPile, 4.9, 0.75, 5.3, 1.1, 7).Seed = 2;
            // the cash machines along the left wall
            for (int k = 0; k < 3; k++)
            {
                double j = 6.1 + k * 1.5;
                r.Add(BankThing.Atm, 0.0, j, 0.7, j + 0.8, 27).Seed = k;
                r.Spot("atm", 1.15, j + 0.4, 1.3, j + 0.4, Heading.West, false);
            }
            // two rows of seats facing the counter
            for (int row = 0; row < 2; row++)
                for (int k = 0; k < 6; k++)
                {
                    double i = 3.0 + k * 1.0, j = 7.0 + row * 1.35;
                    r.Add(BankThing.Seat, i - 0.3, j - 0.25, i + 0.3, j + 0.12, 6);
                    RoomThing back = r.Add(BankThing.SeatBack, i - 0.3, j + 0.14, i + 0.3, j + 0.25, 13); back.Z0 = 0;
                    r.Spot("wait", i, j - 0.02, i, j + 0.68, Heading.North, true);
                }
            // the ticket machine by the door, and places to stand when every seat is taken
            r.Add(BankThing.Kiosk, 9.35, 9.3, 9.9, 9.8, 22);
            r.Spot("ticket", 9.62, 10.3, 9.62, 10.45, Heading.North, false);
            r.Spot("stand", 2.0, 6.0, 2.0, 6.0, Heading.North, false);
            r.Spot("stand", 9.8, 6.0, 9.8, 6.0, Heading.North, false);
            r.Spot("stand", 10.4, 7.8, 10.4, 7.8, Heading.North, false);
            r.Spot("stand", 2.0, 10.0, 2.0, 10.0, Heading.North, false);

            // two advisers' desks: the adviser behind, the visitor before it
            for (int k = 0; k < 2; k++)
            {
                double i = 11.6 + k * 2.4;
                r.Add(BankThing.Desk, i, 5.75, i + 1.4, 6.45, 13).Seed = k;
                r.Add(BankThing.Chair, i + 0.42, 5.05, i + 0.98, 5.17, 15).Solid = false;
                RoomThing seat = r.Add(BankThing.Seat, i + 0.4, 6.73, i + 1.0, 7.1, 6); seat.Solid = false; seat.Seed = 1;
                RoomThing seatBack = r.Add(BankThing.SeatBack, i + 0.4, 7.12, i + 1.0, 7.23, 13); seatBack.Solid = false; seatBack.Seed = 1;
                r.Spot("adviser", i + 0.7, 5.4, i + 0.7, 5.0, Heading.South, true);
                r.Spot("advice", i + 0.7, 6.95, i + 0.7, 7.6, Heading.North, true);
            }

            // the manager's room behind glass in the near right corner (its glass door near the right end of its far wall)
            r.Add(BankThing.GlassJ, 11.15, 8.4, 11.3, 12.0, 30);
            r.Add(BankThing.GlassI, 11.3, OfficeDoorJ, OfficeDoorFrom, OfficeDoorJ + 0.15, 30);
            r.Add(BankThing.GlassI, OfficeDoorTo, OfficeDoorJ, 16.0, OfficeDoorJ + 0.15, 30);
            r.Add(BankThing.GlassDoor, OfficeDoorFrom, OfficeDoorJ, OfficeDoorTo, OfficeDoorJ + 0.15, 30).Solid = false;
            r.Spot("look", 13.45, 7.7, 13.45, 7.7, Heading.North, false);             // where the manager stands to look over the advisers
            r.Add(BankThing.BossDesk, 12.5, 9.9, 14.4, 10.7, 14);
            r.Add(BankThing.Chair, 13.15, 9.1, 13.75, 9.22, 18).Solid = false;
            r.Add(BankThing.Cabinet, 15.35, 9.2, 15.95, 10.9, 24);
            r.Add(BankThing.Plant, 15.3, 11.3, 15.85, 11.85, 22);
            r.Spot("boss", 13.45, 9.45, 14.9, 9.45, Heading.South, true);

            // the vault: concrete walls, the round door in its front, the boxes, a table, the booth outside
            r.Add(BankThing.VaultWallJ, 11.0, 0.0, 11.2, VaultFrontJ + 0.15, VaultHigh);
            r.Add(BankThing.VaultWallI, 11.2, VaultFrontJ, VaultDoorFrom, VaultFrontJ + 0.15, VaultHigh);
            r.Add(BankThing.VaultWallI, VaultDoorTo, VaultFrontJ, 16.0, VaultFrontJ + 0.15, VaultHigh);
            r.Add(BankThing.VaultDoor, VaultDoorFrom, VaultFrontJ, VaultDoorTo, VaultFrontJ + 0.15, VaultHigh);
            r.Add(BankThing.Boxes, 11.3, 0.05, 15.9, 0.6, 38);
            r.Add(BankThing.VaultTable, 12.1, 1.7, 13.3, 2.4, 11);
            r.Add(BankThing.Booth, 9.55, 0.4, 10.75, 1.9, 34);
            r.Spot("officer", 10.35, 2.7, 10.35, 2.7, Heading.South, false);

            // the near wall's things: plants by the way in, a water dispenser
            r.Add(BankThing.Plant, 0.15, 11.2, 0.7, 11.75, 22);
            r.Add(BankThing.Plant, 5.4, 11.35, 5.9, 11.85, 22).Seed = 1;
            r.Add(BankThing.Water, 10.45, 6.55, 10.95, 7.05, 20);

            // the guard's round
            r.Spot("guard", 9.5, 11.35, 9.5, 11.35, Heading.North, false);
            r.Spot("guard", 4.4, 10.7, 4.4, 10.7, Heading.North, false);
            r.Spot("guard", 1.5, 5.2, 1.5, 5.2, Heading.East, false);
            r.Spot("guard", 10.3, 5.1, 10.3, 5.1, Heading.South, false);

            // on the far wall: a window, the name, the number display, the clock; on the left wall: windows, a poster, the signs over the machines, a camera
            r.Wall(BankThing.Window, true, 1.0, 2.9, 20, 46);
            r.Wall(BankThing.Sign, true, 3.2, 5.2, 32, 48);
            r.Wall(BankThing.Display, true, 5.6, 8.2, 31, 47);
            r.Wall(BankThing.Clock, true, 8.55, 9.25, 32, 46);
            r.Wall(BankThing.Window, false, 0.6, 2.8, 18, 46);
            r.Wall(BankThing.Poster, false, 4.3, 5.4, 18, 40);
            r.Wall(BankThing.AtmSign, false, 6.4, 9.6, 34, 44);
            r.Wall(BankThing.Window, false, 10.3, 11.6, 18, 46);
            r.Wall(BankThing.Camera, false, 5.7, 6.0, 42, 48);
            return r;
        }
    }
}
