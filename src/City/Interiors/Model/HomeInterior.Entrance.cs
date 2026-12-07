// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The numbers of what stands in the entrance of a block and on its landings, and of what hangs there.
    static partial class HomeThing
    {
        // things
        public const int StairHitUp = 340, StairHitDown = 341, StairRail = 342, Bicycle = 343, Stroller = 344, Umbrellas = 345, Shoes = 346, ShoeRack = 347;
        // on the walls
        public const int KeyBoard = 540, MeterBox = 541, Extinguisher = 542, Sconce = 543, FloorSign = 544, CallPanel = 545, HallClock = 546;
    }

    static partial class HomeInterior
    {
        // ---------- the entrance of a block and the landings above it ----------
        //
        // One layout for every floor of every block. The stair stands in a recess BEHIND the far wall on the right (j < 0): a first flight that goes away from the hall,
        // a half landing, a second flight right of it that climbs away again, and on the floors above the ground a well with the flight to the floor
        // below. The lift is a recess beside it. The flats of a floor are read from the plan (one to four of them).

        public const int EntranceW = 13, EntranceD = 8, LandingW = 10, LandingD = 4;          // a landing above is small: the doors, the stair, the lift and room to pass

        /// <summary>The recess of the stair along the far wall (tiles), how deep it is behind the wall and how high its walls stand (pixels).</summary>
        public const double StairA = 2.0, StairB = 5.6, StairDepth = 3.4, StairWallH = 64;
        /// <summary>The wall on the right of the recess is cut low (pixels), so that the flight that climbs to the right is seen.</summary>
        public const double StairSideH = 34;
        /// <summary>The first flight: its width, where it starts and ends behind the wall, and the height of the half landing (pixels).</summary>
        public const double FlightWide = 1.5, FlightFrom = 0.1, FlightTo = 2.1, LandingZ = 28.8;
        public const int FlightSteps = 8;
        /// <summary>The second flight, right of the half landing, goes away again like the first: from where along the far wall to the right end of the recess, from
        /// how far behind the wall to its back (tiles), the number of its steps and the height of one (pixels).</summary>
        public const double SecondA = StairA + FlightWide + 0.42, SecondFrom = FlightTo - 0.2, SecondRise = 6;
        public const int SecondSteps = 5;
        public const double SecondRun = (StairDepth - SecondFrom) / SecondSteps;
        /// <summary>The well of the flight down: from (WellA, WellFrom) to (WellB, WellTo) behind the wall.</summary>
        public const double WellA = 3.6, WellB = 5.5, WellFrom = 0.25, WellTo = 1.9;
        /// <summary>The middle of the way up and of the way down (along the far wall).</summary>
        public const double UpI = StairA + 0.74, DownI = 4.35;
        /// <summary>The lift: its opening in the far wall (tiles) and the height of the doors (pixels).</summary>
        public const double LiftA = 6.1, LiftB = 7.3, LiftDoorH = 34, LiftHeadH = 46;

        /// <summary>The floor numbers are hidden in the number of an entrance: the ground floor is the design itself.</summary>
        public static int EntranceKey(int design, int floor) { return floor * 100 + design; }
        public static int EntranceDesignOf(int variant) { return variant % 100; }
        public static int EntranceFloorOf(int variant) { return variant / 100; }
        public static int EntranceFloors(int design) { return Math.Max(1, Apartments.Get(design).Plan.Floors); }

        /// <summary>The flats of a floor of a block, as the plan has them.</summary>
        public static List<int> UnitsOn(int design, int floor)
        {
            BuildingPlan plan = Apartments.Get(design).Plan;
            List<int> units = new List<int>();
            foreach (int k in plan.RoomsOn(floor))
                if (plan.Rooms[k].Unit >= 0 && !units.Contains(plan.Rooms[k].Unit)) units.Add(plan.Rooms[k].Unit);
            units.Sort();
            return units;
        }

        /// <summary>The entrance (the number of the room) one comes out on when leaving a flat: the landing of its floor.</summary>
        public static int LandingOf(int flatKey)
        {
            int design = Apartments.DesignOf(flatKey), unit = Apartments.UnitOf(flatKey);
            BuildingPlan plan = Apartments.Get(design).Plan;
            for (int f = 0; f < plan.Floors; f++)
                if (UnitsOn(design, f).Contains(unit)) return EntranceKey(design, f);
            return EntranceKey(design, 0);
        }

        /// <summary>Where the doors of the flats are, one after the other: on the far wall on the right (true) or on the left, from where to where.</summary>
        static readonly double[][] HallDoors = { new[] { 1, 0.45, 1.3 }, new[] { 1, 7.75, 8.6 }, new[] { 0, 0.55, 1.4 }, new[] { 0, 4.95, 5.8 } };
        static readonly double[][] LandingDoors = { new[] { 1, 0.45, 1.3 }, new[] { 1, 7.75, 8.6 }, new[] { 0, 0.5, 1.35 }, new[] { 0, 2.55, 3.4 } };

        /// <summary>The entrance hall of a block (floor 0) or the landing of a floor above: the stair, the lift and the doors of the flats of that floor.</summary>
        public static Interior Entrance(int variant)
        {
            int design = EntranceDesignOf(variant), floor = EntranceFloorOf(variant);
            ApartmentDesign d = Apartments.Get(design);
            int floors = EntranceFloors(design);
            floor = Math.Max(0, Math.Min(floors - 1, floor));
            bool ground = floor == 0, top = floor == floors - 1;
            Interior r = new Interior();
            r.Kind = InteriorKind.Entrance; r.Variant = EntranceKey(design, floor); r.W = ground ? EntranceW : LandingW; r.D = ground ? EntranceD : LandingD;
            r.DoorFrom = ground ? 6.0 : LandingW / 2.0; r.DoorTo = ground ? 8.4 : LandingW / 2.0;
            r.Behind = StairDepth;
            HomeLayout lay = new HomeLayout(); lay.Design = design; lay.Entrance = true; lay.Seed = design * 31 + 7 + floor; r.Data = lay;
            HomeRoom hall = new HomeRoom(); hall.Kind = PlanRoomKind.Lobby; hall.Name = "Entrance"; hall.I0 = 0; hall.J0 = 0; hall.I1 = r.W; hall.J1 = r.D; lay.Rooms.Add(hall);

            Stair(r, design, floor, floors);
            LiftAndPanel(r, design, floor, floors);

            // the doors of the flats of this floor
            List<int> units = UnitsOn(design, floor);
            double[][] slots = ground ? HallDoors : LandingDoors;
            for (int k = 0; k < units.Count && k < slots.Length; k++)
            {
                bool north = slots[k][0] > 0;
                WallThing door = r.Wall(HomeThing.Door, north, slots[k][1], slots[k][2], 0, HomeScale.Px(HomeScale.DoorTopCm));
                door.Seed = units[k];
                r.Portal(door, InteriorKind.Home, Apartments.Key(design, units[k]));
                double mid = (door.A + door.B) / 2;
                RoomSpot s = north ? r.Spot("flat", mid, 0.4, mid, 0.4, Heading.North, false) : r.Spot("flat", 0.45, mid, 0.45, mid, Heading.West, false);
                s.Side = units[k];
            }

            if (ground) GroundHall(r, d);
            else Landing(r, d, floor);
            return r;
        }

        // the stair in its recess: the places people step on and off, the banisters (things, so that somebody on the stair is behind them) and where to click
        static void Stair(Interior r, int design, int floor, int floors)
        {
            bool up = floor < floors - 1, down = floor > 0;
            if (down)
            {
                RoomThing hit = r.Add(HomeThing.StairHitDown, WellA, -WellTo, StairB, -0.02, 6); hit.Solid = false;
                r.Portal(hit, InteriorKind.Entrance, EntranceKey(design, floor - 1));
                r.Spot("down", DownI, 0.4, DownI, 0.4, Heading.North, false);
            }
            if (up)
            {
                RoomThing hit = r.Add(HomeThing.StairHitUp, StairA, -FlightTo, StairA + FlightWide, -0.02, 30); hit.Solid = false;
                r.Portal(hit, InteriorKind.Entrance, EntranceKey(design, floor + 1));
                r.Spot("up", UpI, 0.4, UpI, 0.4, Heading.North, false);
            }
            // the banister between the first flight and the well (or the floor beside it)
            RoomThing rail = r.Add(HomeThing.Stairs, StairA + FlightWide - 0.02, -FlightTo, StairA + FlightWide + 0.08, -0.06, up ? LandingZ + 17 : 17);
            rail.Solid = false; rail.Style = up ? (down ? 1 : 0) : 2; rail.Seed = rail.Style;
            if (up)
            {
                // the banister of the second flight, on its left side
                RoomThing second = r.Add(HomeThing.StairRail, SecondA - 0.1, -StairDepth + 0.04, SecondA - 0.01, -SecondFrom, LandingZ + SecondRise * SecondSteps + 16);
                second.Z0 = LandingZ; second.Solid = false;
            }
        }

        static void LiftAndPanel(Interior r, int design, int floor, int floors)
        {
            RoomThing lift = r.Add(HomeThing.Lift, LiftA, 0.0, LiftB, 0.1, LiftHeadH);
            lift.Solid = false;
            if (floors > 1) r.Portal(lift, InteriorKind.Entrance, EntranceKey(design, floor == 0 ? floors - 1 : 0));
            r.Wall(HomeThing.CallPanel, true, 5.76, 6.0, 13, 24);
            r.Spot("lift", (LiftA + LiftB) / 2, 0.55, (LiftA + LiftB) / 2, 0.55, Heading.North, false);
            r.Spot("lift", LiftA + 0.15, 1.1, LiftA + 0.15, 1.1, Heading.North, false);
            r.Spot("lift", LiftB - 0.05, 1.2, LiftB - 0.05, 1.2, Heading.North, false);
            r.Wall(HomeThing.Extinguisher, true, 7.4, 7.65, 6, 23);
        }

        // the entrance hall: mailboxes, the porter behind a desk, a bench, the notice board, the bells and the things people leave
        static void GroundHall(Interior r, ApartmentDesign d)
        {
            RoomThing boxes = r.Add(HomeThing.Mailboxes, 0.0, 2.0, 0.16, 4.5, 40);
            boxes.Z0 = 10; boxes.Style = d.Id; boxes.Seed = d.Units;
            r.Spot("mail", 0.65, 2.6, 0.65, 2.6, Heading.West, false);
            r.Spot("mail", 0.65, 3.8, 0.65, 3.8, Heading.West, false);

            r.Wall(HomeThing.Notice, false, 6.25, 7.25, HomeScale.Px(HomeScale.NoticeLowCm), HomeScale.Px(HomeScale.NoticeTopCm));
            r.Wall(HomeThing.Intercom, false, 7.45, 7.85, HomeScale.Px(HomeScale.IntercomLowCm), HomeScale.Px(HomeScale.IntercomTopCm));
            HomePieces.Put(r, HomeThing.Bench, 0.08, 6.25, Heading.East, d.Id);

            // the porter's corner at the right end
            HomePieces.Put(r, HomeThing.Reception, 10.3, 0.35, Heading.South, d.Id);
            r.Wall(HomeThing.KeyBoard, true, 9.95, 10.75, 20, 34);
            r.Wall(HomeThing.HallClock, true, 11.05, 11.65, 20, 35);                 // under the name of the house
            r.Wall(HomeThing.SignBoard, true, 9.7, 11.9, 38, 47);
            r.Wall(HomeThing.MeterBox, true, 12.0, 12.75, 12, 32);

            r.Wall(HomeThing.Sconce, true, 8.95, 9.25, 31, 40);
            r.Wall(HomeThing.Sconce, false, 4.6, 4.8, 31, 40);

            HomePieces.Put(r, HomeThing.Plant, 9.3, 0.15, Heading.South, 1);
            HomePieces.Put(r, HomeThing.Plant, 0.15, 7.35, Heading.South, 2);
            RoomThing bike = r.Add(HomeThing.Bicycle, 12.35, 2.9, 12.85, 4.5, 23); bike.Style = d.Id; bike.Seed = d.Id;
            RoomThing pram = r.Add(HomeThing.Stroller, 12.0, 5.25, 12.85, 6.05, 23); pram.Style = d.Id; pram.Seed = d.Id;
            RoomThing stand = r.Add(HomeThing.Umbrellas, 8.65, 7.45, 9.0, 7.8, 14); stand.Style = d.Id; stand.Seed = d.Id;
        }

        // a small landing above the ground: the number of the floor, a window where the left wall is free, the cupboard of the meters over a shoe rack, plants,
        // shoes beside some of the doors, and on some floors a pushchair or a bicycle at the side
        static void Landing(Interior r, ApartmentDesign d, int floor)
        {
            List<int> units = UnitsOn(d.Id, floor);
            int doors = Math.Min(units.Count, LandingDoors.Length);
            // the left wall: its doors (the third and the fourth flat), else a window
            double signAt = doors >= 4 ? 1.55 : doors == 3 ? 1.65 : 2.6;
            WallThing sign = r.Wall(HomeThing.FloorSign, false, signAt, signAt + (doors >= 4 ? 0.65 : 0.8), 22, 40); sign.Seed = floor;
            if (doors <= 2) r.Wall(HomeThing.Window, false, 0.55, 2.15, HomeScale.Px(HomeScale.SillCm), HomeScale.Px(HomeScale.WindowTopCm));
            else if (doors == 3) r.Wall(HomeThing.Window, false, 2.7, 3.75, HomeScale.Px(HomeScale.SillCm), HomeScale.Px(HomeScale.WindowTopCm));

            // the right end of the far wall
            r.Wall(HomeThing.MeterBox, true, 8.95, 9.7, 17, 33);
            r.Wall(HomeThing.Sconce, true, 9.18, 9.48, 36, 45);
            RoomThing rack = r.Add(HomeThing.ShoeRack, 8.95, 0.08, 9.85, 0.45, 14); rack.Style = d.Id + floor; rack.Seed = rack.Style;

            if (doors < 4) HomePieces.Put(r, HomeThing.Plant, 0.15, 3.35, Heading.East, 1 + floor % 3);          // else the fourth door is there
            HomePieces.Put(r, HomeThing.Plant, 9.35, 3.35, Heading.South, 2 + floor % 2);

            // shoes left beside some of the doors (the second door has the rack)
            for (int k = 0; k < doors; k++)
            {
                if (k == 1 || (units[k] * 5 + d.Id) % 3 == 0) continue;
                bool north = LandingDoors[k][0] > 0;
                double after = LandingDoors[k][2] + 0.1;
                RoomThing shoes = north ? r.Add(HomeThing.Shoes, after, 0.08, after + 0.5, 0.38, 4) : r.Add(HomeThing.Shoes, 0.08, after, 0.38, after + 0.5, 4);
                shoes.Solid = false; shoes.Seed = units[k]; shoes.Style = north ? 0 : 1;
            }
            if (floor % 2 == 1) { RoomThing pram = r.Add(HomeThing.Stroller, 9.05, 1.45, 9.9, 2.25, 23); pram.Style = d.Id + floor; pram.Seed = pram.Style; }
            else { RoomThing bike = r.Add(HomeThing.Bicycle, 9.4, 1.3, 9.9, 2.9, 23); bike.Style = d.Id + floor; bike.Seed = bike.Style; }
        }
    }
}
