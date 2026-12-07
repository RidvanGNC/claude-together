// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The one place that makes the life of a room from its kind and number, for the window, the asset manager and the tests, so a new kind of room is added once.
    /// The mall, the hospital and the railway station are buildings whose floors live together: <see cref="Make"/> gives one floor of a new building (the window keeps
    /// the building itself, so that its floors stay one).
    /// </summary>
    static class RoomLives
    {
        /// <summary>The seed the window gives the room of this kind and number.</summary>
        public static int Seed(InteriorKind kind, int variant)
        {
            switch (kind)
            {
                case InteriorKind.Market: return 20261 + variant % 100000;
                case InteriorKind.Library: return 20262;
                case InteriorKind.Mosque: return 20263;
                case InteriorKind.Police: return 20264;
                case InteriorKind.Gym: return 20265;
                case InteriorKind.Lobby: return 20266;
                case InteriorKind.Gates: return 20267;
                case InteriorKind.Mall: return 20268;
                case InteriorKind.Home: return 20300 + variant;
                case InteriorKind.Entrance: return 40000 + variant;      // the floor is in the variant (floor * 100 + design)
                case InteriorKind.Garage: return 20310 + variant;
                case InteriorKind.Church: return 20320;
                case InteriorKind.Museum: return 20330;
                case InteriorKind.Hospital: return 20340;
                case InteriorKind.School: return 20350;
                case InteriorKind.Barber: return 20360;
                case InteriorKind.Gallery: return 20370;
                case InteriorKind.Restaurant: return 20380 + variant;
                case InteriorKind.DriveThru: return 20390;
                case InteriorKind.FuelShop: return 20400 + variant;
                case InteriorKind.Station: return 20410;
                case InteriorKind.CoachHall: return 20420;
                case InteriorKind.Pier: return 20430;
                case InteriorKind.ZooHouse: return 20440 + variant;
                default: return 20260;
            }
        }

        static int Within(int n, int count) { return Math.Max(0, Math.Min(count - 1, n)); }

        public static InteriorLife Make(InteriorKind kind, int variant, int seed)
        {
            switch (kind)
            {
                case InteriorKind.Bank: return new BankLife(seed);
                case InteriorKind.Market: return new MarketLife(variant, seed);
                case InteriorKind.Library: return new LibraryLife(seed);
                case InteriorKind.Mosque: return new MosqueLife(seed);
                case InteriorKind.Police: return new PoliceLife(seed);
                case InteriorKind.Gym: return new GymLife(seed);
                case InteriorKind.Lobby: return new LobbyLife(seed);
                case InteriorKind.Gates: return new GatesLife(seed);
                case InteriorKind.Mall: return new MallBuilding(seed).Floors[Within(variant, MallInterior.Floors)];
                case InteriorKind.Changing: return new GymLife(seed).Rooms[variant == 1 ? 1 : 0];
                case InteriorKind.Home: return new HomeLife(variant, seed);
                case InteriorKind.Entrance: return new EntranceLife(variant, seed);
                case InteriorKind.Garage: return new GarageLife(variant, seed);
                case InteriorKind.Church: return new ChurchLife(seed);
                case InteriorKind.Museum: return new MuseumLife(seed);
                case InteriorKind.Hospital: return new HospitalBuilding(seed).Floors[Within(variant, HospitalPlan.Floors)];
                case InteriorKind.School: return new SchoolLife(seed);
                case InteriorKind.Barber: return new BarberLife(seed);
                case InteriorKind.Gallery: return new GalleryLife(seed);
                case InteriorKind.Restaurant: return new RestaurantLife(variant, seed);
                case InteriorKind.DriveThru: return new DriveLife(seed);
                case InteriorKind.FuelShop: return new FuelLife(variant, seed);
                case InteriorKind.Station: return new StationBuilding(seed).Floors[Within(variant, StationInterior.Floors)];
                case InteriorKind.CoachHall: return new CoachHallLife(seed);
                case InteriorKind.Pier: return new PierLife(seed);
                case InteriorKind.ZooHouse: return new ZooHouseLife(variant, seed);
                default: throw new ArgumentException("no life for the room " + kind);
            }
        }
    }
}
