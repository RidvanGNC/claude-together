// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    static partial class HomeInterior
    {
        // ---------- the entrance of a block ----------

        public const int EntranceW = 12, EntranceD = 8;

        /// <summary>The entrance hall of a block: mailboxes, the stair, the lift, the porter's desk, a bench and the doors of the flats on the ground floor.</summary>
        public static Interior Entrance(int design)
        {
            ApartmentDesign d = Apartments.Get(design);
            Interior r = new Interior();
            r.Kind = InteriorKind.Entrance; r.Variant = design; r.W = EntranceW; r.D = EntranceD; r.DoorFrom = 4.8; r.DoorTo = 7.2;
            HomeLayout lay = new HomeLayout(); lay.Design = design; lay.Entrance = true; lay.Seed = design * 31 + 7; r.Data = lay;
            HomeRoom floor = new HomeRoom(); floor.Kind = PlanRoomKind.Lobby; floor.Name = "Entrance"; floor.I0 = 0; floor.J0 = 0; floor.I1 = EntranceW; floor.J1 = EntranceD; lay.Rooms.Add(floor);
            // the mailboxes on the left wall, the notice board beside them
            HomePieces.Put(r, HomeThing.Mailboxes, 0.05, 1.2, Heading.East, d.Id);
            r.Wall(HomeThing.Notice, false, 5.0, 6.4, HomeScale.Px(HomeScale.NoticeLowCm), HomeScale.Px(HomeScale.NoticeTopCm));
            // the stair and the lift on the far wall
            RoomThing stairs = r.Add(HomeThing.Stairs, 3.0, 0.05, 6.4, 1.8, 28);
            RoomThing lift = r.Add(HomeThing.Lift, 7.4, 0.05, 9.0, 0.7, 36);
            r.Spot("stairs", 4.7, 2.5, 4.7, 2.5, Heading.North, false);
            r.Spot("lift", 8.2, 1.4, 8.2, 1.4, Heading.North, false);
            // the porter's desk and a bench for the waiting
            HomePieces.Put(r, HomeThing.Reception, 9.4, 3.2, Heading.West, d.Id);
            r.Spot("porter", 10.5, 4.0, 10.5, 4.0, Heading.West, false);
            HomePieces.Put(r, HomeThing.Bench, 2.0, 6.4, Heading.North, d.Id);
            HomePieces.Put(r, HomeThing.Plant, 0.15, 6.6, Heading.South, 1);
            HomePieces.Put(r, HomeThing.Plant, 11.0, 0.2, Heading.South, 2);
            // the doors of the two flats on the ground floor, on the far wall
            for (int side = 0; side < 2; side++)
            {
                WallThing door = new WallThing(); door.Kind = HomeThing.Door; door.North = true; door.A = side == 0 ? 1.0 : 10.0; door.B = door.A + 1.0; door.Z0 = 0; door.Z1 = HomeScale.Px(205); door.Seed = side; r.Walls.Add(door);
                r.Portal(door, InteriorKind.Home, Apartments.Key(design, side));
            }
            r.Portal(stairs, InteriorKind.Home, Apartments.Key(design, 2));
            r.Portal(lift, InteriorKind.Home, Apartments.Key(design, (d.Plan.Floors - 1) * 2));
            r.Wall(HomeThing.SignBoard, false, 2.0, 3.6, HomeScale.Px(HomeScale.SignLowCm), HomeScale.Px(HomeScale.SignTopCm));
            return r;
        }
    }
}
