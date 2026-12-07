// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The four places of the map of new places, which is apart from the city.</summary>
    enum AnnexPlace { Clock, Shuttle, Factory, Military }

    /// <summary>What the ground of the map of new places is made of.</summary>
    enum AnnexGround { Grass, Road, Pavement, Plaza, PlazaRing, Concrete, Gravel, Dirt, Asphalt, Trench, Drill, Water, Deck, Court, Path, Lawn, Savanna, Sand, Ice }

    /// <summary>What stands on the map of new places (the numbers the painter knows).</summary>
    static class AnnexKind
    {
        // the plaza of the clock tower
        public const int ClockTower = 1, Shop = 2, Fountain = 3, Bench = 4, Lamp = 5, FlowerBed = 6, Cafe = 7, Tree = 8;
        // the shuttle station
        public const int Assembly = 20, ServiceTower = 21, Mast = 22, WaterTower = 23, FuelSphere = 24, Control = 25, CountdownBoard = 26, Pipes = 27;
        // the factories
        public const int BrickHall = 40, Chimney = 41, SawtoothHall = 42, Column = 43, Tank = 44, Sphere = 45, Flare = 46, PipeRack = 47, Silo = 48, Elevator = 49, PackingHall = 50, Belt = 51, Crates = 52, ParkedTruck = 53;
        // the military zone
        // the homes
        public const int Apartment = 80, House = 81, Pool = 82, Church = 83, Grave = 84;
        // the gated sites
        public const int SiteWall = 85, Gatehouse = 86, Barrier = 87, Villa = 88, Garage = 89, PoolHouse = 90, Loungers = 91, Court = 92, Playground = 93, Umbrella = 94, GardenPool = 95;
        // the church and the cemetery
        public const int BellTower = 96, CemeteryGate = 97, Maintenance = 98;
        // the museum district
        public const int Museum = 99, Sculpture = 100;
        public const int Hospital = 101, Wing = 102, Canopy = 103, Helipad = 104, CarPark = 105, ParkedCar = 106;
        // trade and food (map C)
        public const int Barber = 107, BarberPole = 108, Gallery = 109, ShowCar = 110, Pylon = 111, Restaurant = 112, Stall = 113, TableSet = 114, DriveThru = 115, DriveCanopy = 116, OrderBoard = 117, DriveSign = 118, FuelShop = 119, PumpIsland = 120, FuelRoof = 121, WashBack = 122, WashFront = 123, PriceSign = 124, Charger = 125, Tower = 126, SkyBridge = 127, StationHouse = 128, StationTower = 129, StationCanopy = 130, CanopyPost = 131, TaxiSign = 132, CoachTerminal = 133, CoachCanopy = 134, CoachPost = 135, CoachDepot = 136, ParkedCoach = 137, FerryHouse = 138, Bollard = 139, Lighthouse = 140, Cat = 141, FloodMast = 142, LoadingArm = 143, ContainerStack = 144, PortFence = 145, PortWarehouse = 146, PortTower = 147, PortOffice = 148, PortBooth = 149, PortScanner = 150, Pallets = 151;
        // the zoo (map E)
        public const int ZooWall = 152, ZooGatePost = 153, ZooArch = 154, ZooRockWall = 155, ZooFence = 156, ZooGlass = 157, ZooLowWall = 158, ZooRail = 159, ZooBoard = 160, ZooHut = 161, ZooRock = 162, ZooAcacia = 163, ZooIce = 164, ZooFrame = 165, ZooCave = 166, ZooHouse = 167, ZooMap = 168, ZooStation = 169;
        public const int Fence = 60, Gate = 61, Watchtower = 62, Barracks = 63, Command = 64, Hangar = 65, Radome = 66, RadarHut = 67, ArmyTruck = 68, Jeep = 69, SentryBox = 70, Sandbags = 71;
    }

    /// <summary>One thing that stands on the map of new places: its kind, the ground it takes (tiles), its height (pixels) and which of its looks it is.</summary>
    sealed class AnnexThing
    {
        public int Kind, Seed;
        public double I0, J0, I1, J1, Height;
        public bool Solid = true;                 // nothing else may stand where it does
        public string Enter;                      // the room one comes into when it is clicked ("entrance:2"), or null

        public double CentreI { get { return (I0 + I1) / 2; } }
        public double CentreJ { get { return (J0 + J1) / 2; } }
    }

    /// <summary>
    /// The map of new places: 44 by 44 tiles, apart from the city. Two roads cross in the middle; the shuttle station is at the top of the picture (low i and low j),
    /// the military zone on the right, the factories on the left, and the square of the clock tower at the bottom, nearest to the one who looks.
    /// </summary>
    static class AnnexMap
    {
        public const int Size = 44;
        public const int Margin = 4;                                       // the ground goes on this far beyond the map
        public const double RoadA = 21, RoadB = 23;                        // both roads take the tiles from RoadA to RoadB
        public const double ClockI = 33.5, ClockJ = 33.5;                  // the middle of the clock tower
        public const double PlazaR = 8.6;
        public const double PadI = 14.6, PadJ = 11.8;                      // where the shuttle stands on its platform
        public const double HeliI = 39.8, HeliJ = 14.2, HeliR = 2.1;       // the landing place of the helicopter
        public const double GateI = 31.8, FenceJ = 19.2;                   // the way into the military zone
        public const double FenceI0 = 24.8, FenceI1 = 43.4, FenceJ0 = 0.6;

        static List<AnnexThing> things;

        public static IList<AnnexThing> Things { get { if (things == null) things = Build(); return things; } }

        /// <summary>The place a tile belongs to (the quarter of the map it is in), whether it is a road or not.</summary>
        public static AnnexPlace PlaceAt(double i, double j)
        {
            bool right = i >= (RoadA + RoadB) / 2, front = j >= (RoadA + RoadB) / 2;
            if (right) return front ? AnnexPlace.Clock : AnnexPlace.Military;
            return front ? AnnexPlace.Factory : AnnexPlace.Shuttle;
        }

        /// <summary>The middle of a place: where the view goes when its sign is clicked, and where its sign stands.</summary>
        public static void Centre(AnnexPlace place, out double i, out double j, out double height)
        {
            if (place == AnnexPlace.Clock) { i = ClockI; j = ClockJ; height = 262; }
            else if (place == AnnexPlace.Shuttle) { i = 11; j = 10; height = 205; }
            else if (place == AnnexPlace.Factory) { i = 9.5; j = 33.5; height = 150; }
            else { i = 34; j = 9.5; height = 95; }
        }

        public static string Name(AnnexPlace place)
        {
            switch (place)
            {
                case AnnexPlace.Clock: return "Clock tower";
                case AnnexPlace.Shuttle: return "Shuttle station";
                case AnnexPlace.Factory: return "Factories";
                default: return "Military zone";
            }
        }

        public static bool OnRoad(double i, double j) { return (i >= RoadA && i < RoadB) || (j >= RoadA && j < RoadB); }

        /// <summary>The ground of a tile (given by its lower corner). Beyond the map there is grass, and the roads go on.</summary>
        public static AnnexGround GroundAt(int i, int j)
        {
            double ci = i + 0.5, cj = j + 0.5;
            if (OnRoad(ci, cj)) return AnnexGround.Road;
            if (i < 0 || j < 0 || i >= Size || j >= Size) return AnnexGround.Grass;
            if ((ci >= RoadA - 1 && ci < RoadB + 1) || (cj >= RoadA - 1 && cj < RoadB + 1)) return AnnexGround.Pavement;
            AnnexPlace place = PlaceAt(ci, cj);
            if (place == AnnexPlace.Clock)
            {
                double d = Math.Sqrt((ci - ClockI) * (ci - ClockI) + (cj - ClockJ) * (cj - ClockJ));
                if (d < PlazaR) return d >= 4.4 && d < 5.4 ? AnnexGround.PlazaRing : AnnexGround.Plaza;
                if (Math.Abs(ci - ClockI) < 1 || Math.Abs(cj - ClockJ) < 1) return AnnexGround.Plaza;       // the four ways to the square
                if (i >= 25 && i < 29 && j >= 25 && j < 42) return AnnexGround.Pavement;
                return AnnexGround.Grass;
            }
            if (place == AnnexPlace.Shuttle)
            {
                if (i >= 14 && i < 15 && j >= 12 && j < 18) return AnnexGround.Trench;
                if (i >= 10 && i < 19 && j >= 8 && j < 16) return AnnexGround.Concrete;
                if (i >= 6 && i < 10 && j >= 10 && j < 14) return AnnexGround.Gravel;                       // the way of the crawler
                if (i >= 1 && i < 20 && j >= 1 && j < 20) return AnnexGround.Dirt;
                return AnnexGround.Grass;
            }
            if (place == AnnexPlace.Factory)
            {
                if (j >= 30 && j < 34 && i >= 1 && i < 20) return AnnexGround.Gravel;                       // the yard road between the two rows
                if (i >= 1 && i < 20 && j >= 24 && j < 43) return AnnexGround.Concrete;
                return AnnexGround.Grass;
            }
            if (ci > FenceI0 && ci < FenceI1 && cj > FenceJ0 && cj < FenceJ)
            {
                if (Math.Abs(ci - HeliI) < 2.6 && Math.Abs(cj - HeliJ) < 2.6) return AnnexGround.Asphalt;
                if (i >= 31 && i < 33 && j >= 12) return AnnexGround.Asphalt;                               // the road from the gate
                if (i >= 26 && i < 31 && j >= 13 && j < 19) return AnnexGround.Asphalt;                     // where the vehicles stand
                if (i >= 33 && i < 37 && j >= 9 && j < 17) return AnnexGround.Drill;
                return AnnexGround.Dirt;
            }
            if (i >= 31 && i < 33 && j >= 19 && j < 20) return AnnexGround.Asphalt;
            return AnnexGround.Grass;
        }

        static List<AnnexThing> Build()
        {
            List<AnnexThing> list = new List<AnnexThing>();
            ClockSquare(list);
            Station(list);
            Industry(list);
            Base(list);
            return list;
        }

        static AnnexThing Add(List<AnnexThing> list, int kind, double i0, double j0, double i1, double j1, double height)
        {
            AnnexThing t = new AnnexThing();
            t.Kind = kind; t.I0 = i0; t.J0 = j0; t.I1 = i1; t.J1 = j1; t.Height = height;
            list.Add(t);
            return t;
        }

        static AnnexThing Round(List<AnnexThing> list, int kind, double i, double j, double half, double height) { return Add(list, kind, i - half, j - half, i + half, j + half, height); }

        static void ClockSquare(List<AnnexThing> list)
        {
            Round(list, AnnexKind.ClockTower, ClockI, ClockJ, 1.5, 250);
            Round(list, AnnexKind.Fountain, 39.6, 29.0, 1.0, 28);
            Round(list, AnnexKind.Fountain, 29.4, 38.8, 1.0, 28).Seed = 1;
            // the row of little shops along the side of the square, and two behind it
            for (int k = 0; k < 3; k++) Add(list, AnnexKind.Shop, 25.0, 28.0 + k * 3.6, 27.0, 31.0 + k * 3.6, 42).Seed = k;
            Add(list, AnnexKind.Shop, 35.6, 25.0, 38.6, 26.9, 42).Seed = 3;
            Add(list, AnnexKind.Shop, 28.4, 25.0, 31.4, 26.9, 42).Seed = 4;
            // benches round the tower, lamps further out
            double[][] benches = { new[] { 33.5, 37.4, 1.0 }, new[] { 33.5, 29.6, 0.0 }, new[] { 37.4, 33.5, 3.0 }, new[] { 29.6, 33.5, 2.0 } };
            foreach (double[] b in benches)
                foreach (double side in new[] { -1.7, 1.7 })
                {
                    bool alongI = b[2] < 2;
                    double i = b[0] + (alongI ? side : 0), j = b[1] + (alongI ? 0 : side);
                    Add(list, AnnexKind.Bench, i - (alongI ? 0.4 : 0.17), j - (alongI ? 0.17 : 0.4), i + (alongI ? 0.4 : 0.17), j + (alongI ? 0.17 : 0.4), 12).Seed = (int)b[2];
                }
            for (int k = 0; k < 8; k++)
            {
                double an = k * Math.PI / 4 + Math.PI / 8;
                Round(list, AnnexKind.Lamp, ClockI + Math.Cos(an) * 6.4, ClockJ + Math.Sin(an) * 6.4, 0.15, 50);
            }
            for (int k = 0; k < 4; k++)
            {
                double an = k * Math.PI / 2 + Math.PI / 4;
                Round(list, AnnexKind.FlowerBed, ClockI + Math.Cos(an) * 3.5, ClockJ + Math.Sin(an) * 3.5, 0.5, 7).Seed = k;
            }
            double[][] cafe = { new[] { 38.4, 38.2 }, new[] { 40.6, 37.2 }, new[] { 37.4, 40.6 }, new[] { 40.0, 40.2 } };
            for (int k = 0; k < cafe.Length; k++) Round(list, AnnexKind.Cafe, cafe[k][0], cafe[k][1], 0.55, 26).Seed = k;
            // trees round the edge
            for (int k = 0; k < 9; k++) { Round(list, AnnexKind.Tree, 43.2, 24.9 + k * 2.2, 0.35, 40).Seed = k % 3 == 0 ? 5 : 0; }
            for (int k = 0; k < 8; k++) { Round(list, AnnexKind.Tree, 24.9 + k * 2.3, 43.2, 0.35, 40).Seed = k % 3 == 1 ? 2 : 0; }
            double[][] groves = { new[] { 41.2, 25.2 }, new[] { 33.0, 25.4 }, new[] { 25.2, 41.0 }, new[] { 41.6, 32.0 }, new[] { 32.0, 41.8 } };
            for (int k = 0; k < groves.Length; k++) Round(list, AnnexKind.Tree, groves[k][0], groves[k][1], 0.35, 40).Seed = 6;
        }

        static void Station(List<AnnexThing> list)
        {
            Add(list, AnnexKind.Assembly, 0.8, 8.0, 6.4, 15.6, 138);
            Add(list, AnnexKind.ServiceTower, 14.0, 8.8, 15.4, 10.2, 196);
            Round(list, AnnexKind.Mast, 10.5, 8.5, 0.3, 190).Seed = 0;
            Round(list, AnnexKind.Mast, 18.4, 8.5, 0.3, 190).Seed = 1;
            Round(list, AnnexKind.Mast, 13.7, 17.2, 0.3, 190).Seed = 2;         // clear of the view of the shuttle
            Round(list, AnnexKind.WaterTower, 17.8, 3.2, 1.0, 130);
            Round(list, AnnexKind.FuelSphere, 3.4, 3.4, 1.3, 62);
            Round(list, AnnexKind.FuelSphere, 7.4, 3.4, 1.3, 62).Seed = 1;
            Add(list, AnnexKind.Pipes, 9.0, 3.2, 12.6, 3.6, 12);
            Add(list, AnnexKind.Control, 1.4, 17.0, 8.2, 19.2, 34);
            Add(list, AnnexKind.CountdownBoard, 9.6, 17.9, 12.4, 18.2, 40);
            for (int k = 0; k < 6; k++) Round(list, AnnexKind.Tree, 0.7 + k * 3.3, 0.6, 0.3, 40).Seed = 1;
        }

        static void Industry(List<AnnexThing> list)
        {
            Add(list, AnnexKind.BrickHall, 1.2, 25.0, 7.2, 29.4, 52);
            Round(list, AnnexKind.Chimney, 8.6, 25.9, 0.55, 150);
            Round(list, AnnexKind.Chimney, 8.6, 28.4, 0.55, 128).Seed = 1;
            Add(list, AnnexKind.SawtoothHall, 11.0, 24.8, 19.4, 29.4, 56);
            Add(list, AnnexKind.Crates, 1.6, 30.2, 2.8, 30.9, 14);
            Add(list, AnnexKind.Crates, 6.4, 30.1, 7.4, 30.8, 14).Seed = 1;
            Add(list, AnnexKind.ParkedTruck, 16.6, 32.4, 18.8, 33.3, 28);
            // the refinery
            Round(list, AnnexKind.Column, 2.2, 35.4, 0.55, 150);
            Round(list, AnnexKind.Column, 4.1, 35.4, 0.5, 122).Seed = 1;
            Round(list, AnnexKind.Column, 5.8, 35.4, 0.45, 96).Seed = 2;
            Round(list, AnnexKind.Flare, 8.9, 35.0, 0.4, 168);
            Add(list, AnnexKind.PipeRack, 1.4, 37.0, 9.6, 37.9, 30);
            Round(list, AnnexKind.Sphere, 3.0, 40.4, 1.2, 54);
            Round(list, AnnexKind.Tank, 6.4, 40.2, 1.0, 46);
            Round(list, AnnexKind.Tank, 8.7, 40.2, 1.0, 38).Seed = 1;
            // the silos of the food factory and its packing hall
            for (int k = 0; k < 3; k++) Round(list, AnnexKind.Silo, 11.9 + k * 1.75, 35.4, 0.8, 112).Seed = k;
            Add(list, AnnexKind.Elevator, 16.4, 34.8, 17.6, 36.0, 140);
            Add(list, AnnexKind.PackingHall, 11.2, 37.6, 16.4, 40.6, 40);
            Add(list, AnnexKind.Belt, 12.0, 41.2, 18.0, 41.8, 12);
            Add(list, AnnexKind.ParkedTruck, 18.1, 40.9, 19.8, 42.1, 28).Seed = 1;
            for (int k = 0; k < 9; k++) Round(list, AnnexKind.Tree, 0.6 + k * 2.4, 43.4, 0.3, 40).Seed = 4;
        }

        static void Base(List<AnnexThing> list)
        {
            // the fence round the zone, open at the gate
            for (double i = FenceI0; i < FenceI1 - 0.05; i += 1.0)
            {
                double b = Math.Min(FenceI1, i + 1.0);
                Add(list, AnnexKind.Fence, i, FenceJ0 - 0.05, b, FenceJ0 + 0.05, 16).Solid = false;
                if (b <= GateI - 1.0 || i >= GateI + 1.0) Add(list, AnnexKind.Fence, i, FenceJ - 0.05, b, FenceJ + 0.05, 16).Solid = false;
                else
                {
                    if (i < GateI - 1.0) Add(list, AnnexKind.Fence, i, FenceJ - 0.05, GateI - 1.0, FenceJ + 0.05, 16).Solid = false;
                    if (b > GateI + 1.0) Add(list, AnnexKind.Fence, GateI + 1.0, FenceJ - 0.05, b, FenceJ + 0.05, 16).Solid = false;
                }
            }
            for (double j = FenceJ0; j < FenceJ - 0.05; j += 1.0)
            {
                double b = Math.Min(FenceJ, j + 1.0);
                Add(list, AnnexKind.Fence, FenceI0 - 0.05, j, FenceI0 + 0.05, b, 16).Seed = 1;
                list[list.Count - 1].Solid = false;
                Add(list, AnnexKind.Fence, FenceI1 - 0.05, j, FenceI1 + 0.05, b, 16).Seed = 1;
                list[list.Count - 1].Solid = false;
            }
            Add(list, AnnexKind.Gate, GateI - 1.0, FenceJ - 0.05, GateI + 1.0, FenceJ + 0.05, 20).Solid = false;
            double[][] towers = { new[] { 25.8, 1.7 }, new[] { 42.4, 1.7 }, new[] { 25.8, 18.2 }, new[] { 42.4, 18.2 } };
            for (int k = 0; k < towers.Length; k++) Round(list, AnnexKind.Watchtower, towers[k][0], towers[k][1], 0.6, 84).Seed = k;
            for (int k = 0; k < 2; k++) Add(list, AnnexKind.Barracks, 27.2, 3.0 + k * 3.0, 32.8, 5.0 + k * 3.0, 32).Seed = k;
            Add(list, AnnexKind.Command, 26.4, 9.2, 30.4, 11.8, 50);
            Add(list, AnnexKind.Hangar, 34.6, 1.8, 40.6, 6.6, 58);
            Round(list, AnnexKind.Radome, 41.8, 9.0, 1.1, 66);
            Add(list, AnnexKind.RadarHut, 37.0, 8.0, 38.6, 9.4, 58);
            for (int k = 0; k < 3; k++) Add(list, AnnexKind.ArmyTruck, 26.4, 13.4 + k * 1.5, 28.2, 14.3 + k * 1.5, 24).Seed = k;
            for (int k = 0; k < 2; k++) Add(list, AnnexKind.Jeep, 29.1, 13.5 + k * 1.5, 30.4, 14.2 + k * 1.5, 16).Seed = k;
            Add(list, AnnexKind.SentryBox, 33.3, 18.0, 34.0, 18.7, 28);
            Add(list, AnnexKind.Sandbags, 29.2, 18.2, 30.5, 18.7, 9);
        }
    }
}
