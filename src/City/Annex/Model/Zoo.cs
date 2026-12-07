// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>How a habitat is closed on the two sides one looks over (the back is always a rock wall).</summary>
    enum ZooBarrier { Fence, Glass, Moat, Wall }

    /// <summary>One habitat: its ground rectangle, what lives there, its water, how it is closed and when its animals are fed.</summary>
    sealed class Habitat
    {
        public int Number;
        public string Name;                              // English; the interface translates it
        public double I0, J0, I1, J1;
        public ZooBarrier Front;
        public AnnexGround Floor;
        public double PoolI0, PoolJ0, PoolI1, PoolJ1;    // nothing when PoolI1 <= PoolI0
        public bool Shallow;                             // one wades in it and does not swim
        public AnimalKind[] Kinds;                       // one entry for each animal, from the west
        public bool Predator;                            // the keeper does not go in: the food is thrown over
        public double FeedAt;                            // seconds into the cycle of the habitats at which the feeding begins

        public bool HasPool { get { return PoolI1 > PoolI0; } }
        public bool InPool(double i, double j) { return HasPool && i >= PoolI0 && i < PoolI1 && j >= PoolJ0 && j < PoolJ1; }
        public bool Holds(double i, double j) { return i >= I0 && i <= I1 && j >= J0 && j <= J1; }

        /// <summary>The line along which the food lies, near the front.</summary>
        public double FeedJ { get { return J1 - 2.2; } }
    }

    /// <summary>
    /// The zoo (docs/rework/10, phase 20a), a map of its own: a walled park with twelve habitats between its paths, an avenue from the gate, a little train round three sides
    /// and houses for those who need a roof. The two roads of the map run outside the wall, along the near sides. Pure logic.
    /// </summary>
    sealed partial class ZooSheet : AnnexSheet
    {
        public const int Dim = 104;
        public const double Wall0 = 3, Wall1 = 94;                        // the wall stands round the park
        public const double GateI = 48, GateHalf = 5;                     // the middle of the gate in the south wall, and half its width
        public const double AvenueI0 = 46, AvenueI1 = 50;
        public const double PathA = 34, PathB = 63;                       // the two cross paths take three tiles from these
        public const double RailWest = 6, RailEast = 91, RailNorth = 6, RailEnd = 86;

        readonly List<AnnexThing> things = new List<AnnexThing>();
        AnnexGround[,] ground;
        bool built;

        public override string Id { get { return "zoo"; } }
        public override string Title { get { return "Zoo"; } }
        public override string Blurb { get { return "A wide park of habitats with herds, keepers at feeding time and a little train"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 98; } }
        public override int PlaceCount { get { return 6; } }

        static readonly string[] placeNames = { "Zoo gate", "Savanna", "Big cats", "Monkeys", "Penguins", "Animal houses" };
        static readonly double[][] placeAt = { new[] { GateI, 93.0, 70.0 }, new[] { 27.0, 22.0, 50.0 }, new[] { 61.0, 22.0, 40.0 }, new[] { 17.5, 50.0, 40.0 }, new[] { 17.5, 77.0, 36.0 }, new[] { 71.0, 79.0, 60.0 } };
        public override string PlaceName(int place) { return placeNames[place]; }
        public override void PlaceCentre(int place, out double i, out double j, out double height) { i = placeAt[place][0]; j = placeAt[place][1]; height = placeAt[place][2]; }

        public override IList<AnnexThing> Things { get { Build(); return things; } }
        public override AnnexGround GroundAt(int i, int j)
        {
            Build();
            double ci = i + 0.5, cj = j + 0.5;
            if (OnRoad(ci, cj)) return AnnexGround.Road;
            if (!Inside(ci, cj)) return AnnexGround.Grass;
            return ground[i, j];
        }

        // ---------- the habitats ----------

        static List<Habitat> habitats;

        public static IList<Habitat> Habitats
        {
            get
            {
                if (habitats == null) habitats = MakeHabitats();
                return habitats;
            }
        }

        static Habitat H(List<Habitat> list, string name, double i0, double j0, double i1, double j1, ZooBarrier front, AnnexGround floor, bool predator, params AnimalKind[] kinds)
        {
            Habitat h = new Habitat();
            h.Number = list.Count; h.Name = name; h.I0 = i0; h.J0 = j0; h.I1 = i1; h.J1 = j1; h.Front = front; h.Floor = floor; h.Predator = predator; h.Kinds = kinds;
            // the habitats are fed one after another, so that there is always something to see somewhere
            h.FeedAt = (list.Count * 5 % 12) * 75;
            list.Add(h);
            return h;
        }

        static void Pool(Habitat h, double i0, double j0, double i1, double j1, bool shallow)
        {
            h.PoolI0 = i0; h.PoolJ0 = j0; h.PoolI1 = i1; h.PoolJ1 = j1; h.Shallow = shallow;
        }

        static List<Habitat> MakeHabitats()
        {
            List<Habitat> list = new List<Habitat>();
            const AnimalKind El = AnimalKind.Elephant, Gi = AnimalKind.Giraffe, Ze = AnimalKind.Zebra, Mo = AnimalKind.Monkey, Fl = AnimalKind.Flamingo, Pe = AnimalKind.Penguin, De = AnimalKind.Deer;
            Habitat savanna = H(list, "Savanna", 9, 11, 45, 33, ZooBarrier.Fence, AnnexGround.Savanna, false, El, El, El, Gi, Gi, Gi, Ze, Ze, Ze, Ze);
            Pool(savanna, 11, 15, 43, 18, true);
            Habitat lions = H(list, "Lions", 52, 11, 69, 33, ZooBarrier.Moat, AnnexGround.Dirt, true, AnimalKind.Lion, AnimalKind.Lion, AnimalKind.Lion);
            Pool(lions, 55, 14.5, 66, 17, true);
            Habitat hippos = H(list, "Hippos", 72, 11, 88, 33, ZooBarrier.Glass, AnnexGround.Dirt, false, AnimalKind.Hippo, AnimalKind.Hippo, AnimalKind.Hippo);
            Pool(hippos, 73, 15, 87, 25, false);
            H(list, "Monkeys", 9, 38, 26, 62, ZooBarrier.Moat, AnnexGround.Lawn, false, Mo, Mo, Mo, Mo, Mo, Mo);
            Habitat lagoon = H(list, "Flamingos", 29, 38, 45, 49.5, ZooBarrier.Fence, AnnexGround.Sand, false, Fl, Fl, Fl, Fl, Fl, Fl, Fl, Fl);
            Pool(lagoon, 30, 41, 44, 47, true);
            Habitat swamp = H(list, "Crocodiles", 29, 51.5, 45, 62, ZooBarrier.Glass, AnnexGround.Dirt, true, AnimalKind.Crocodile, AnimalKind.Crocodile, AnimalKind.Crocodile);
            Pool(swamp, 30, 55, 44, 59, false);
            Habitat tigers = H(list, "Tigers", 52, 38, 69, 62, ZooBarrier.Glass, AnnexGround.Lawn, true, AnimalKind.Tiger, AnimalKind.Tiger);
            Pool(tigers, 53.5, 43, 67.5, 48, false);
            Habitat bears = H(list, "Bears", 72, 38, 88, 62, ZooBarrier.Moat, AnnexGround.Gravel, true, AnimalKind.Bear, AnimalKind.Bear);
            Pool(bears, 73.5, 43, 86.5, 47, false);
            Habitat penguins = H(list, "Penguins", 9, 68, 26, 87, ZooBarrier.Glass, AnnexGround.Ice, false, Pe, Pe, Pe, Pe, Pe, Pe, Pe, Pe, Pe, Pe);
            Pool(penguins, 10, 74, 25, 80, false);
            H(list, "Camels", 29, 68, 45, 77, ZooBarrier.Fence, AnnexGround.Sand, false, AnimalKind.Camel, AnimalKind.Camel, AnimalKind.Camel);
            H(list, "Deer", 29, 79, 45, 90, ZooBarrier.Fence, AnnexGround.Lawn, false, De, De, De, De);
            H(list, "Tortoises", 83.5, 68, 89, 77, ZooBarrier.Wall, AnnexGround.Sand, false, AnimalKind.Tortoise, AnimalKind.Tortoise, AnimalKind.Tortoise);
            return list;
        }

        // ---------- making the map ----------

        void Fill(double i0, double j0, double i1, double j1, AnnexGround kind)
        {
            for (int i = Math.Max(0, (int)Math.Floor(i0)); i < Math.Min(Dim, (int)Math.Ceiling(i1)); i++)
                for (int j = Math.Max(0, (int)Math.Floor(j0)); j < Math.Min(Dim, (int)Math.Ceiling(j1)); j++) ground[i, j] = kind;
        }

        AnnexThing Put(int kind, double i0, double j0, double i1, double j1, double height, int seed, bool solid)
        {
            AnnexThing t = new AnnexThing();
            t.Kind = kind; t.Seed = seed; t.I0 = i0; t.J0 = j0; t.I1 = i1; t.J1 = j1; t.Height = height; t.Solid = solid;
            things.Add(t);
            return t;
        }

        AnnexThing Spot(int kind, double i, double j, double size, double height, int seed)
        {
            return Put(kind, i - size / 2, j - size / 2, i + size / 2, j + size / 2, height, seed, true);
        }

        // a run of wall or fence in pieces of at most four tiles, so that it sorts among what stands beside it
        void Run(int kind, double i0, double j0, double i1, double j1, double height, int seed)
        {
            bool along = i1 - i0 > j1 - j0;
            double from = along ? i0 : j0, to = along ? i1 : j1;
            int n = Math.Max(1, (int)Math.Ceiling((to - from) / 4.0));
            for (int k = 0; k < n; k++)
            {
                double a = from + (to - from) * k / n, b = from + (to - from) * (k + 1) / n;
                if (along) Put(kind, a, j0, b, j1, height, seed, true);
                else Put(kind, i0, a, i1, b, height, seed, true);
            }
        }

        void Build()
        {
            if (built) return;
            built = true;
            ground = new AnnexGround[Dim, Dim];
            Fill(0, 0, Dim, Dim, AnnexGround.Grass);
            // the street with its pavements outside the wall
            Fill(RoadA - 1, 0, RoadA, Dim, AnnexGround.Pavement); Fill(RoadB, 0, RoadB + 1, Dim, AnnexGround.Pavement);
            Fill(0, RoadA - 1, Dim, RoadA, AnnexGround.Pavement); Fill(0, RoadB, Dim, RoadB + 1, AnnexGround.Pavement);
            Fill(RoadA, 0, RoadB, Dim, AnnexGround.Road); Fill(0, RoadA, Dim, RoadB, AnnexGround.Road);
            Fill(Wall0, Wall0, Wall1, Wall1, AnnexGround.Lawn);

            // the paths: the avenue from the gate, two across, one along the north, and the square inside and outside the gate
            Fill(AvenueI0, 8, AvenueI1, Wall1, AnnexGround.Path);
            Fill(9, PathA, 89, PathA + 3, AnnexGround.Path); Fill(9, PathB, 89, PathB + 3, AnnexGround.Path);
            Fill(9, 8, 89, 10, AnnexGround.Path);
            Fill(26, 10, 29, 90, AnnexGround.Path); Fill(69, 10, 72, 66, AnnexGround.Path);
            Fill(9, 87.5, 29, 90, AnnexGround.Path); Fill(45, 37, 52, 63, AnnexGround.Path); Fill(88, 10, 89, 66, AnnexGround.Path);
            Fill(36, 90, 62, Wall1, AnnexGround.Plaza);
            Fill(26, 90, 36, 93, AnnexGround.Path);
            Fill(36, Wall1, 62, RoadA - 1, AnnexGround.Plaza);
            // the south east, where the houses stand
            Fill(50, 66, 90, 92, AnnexGround.Plaza);

            // the track of the little train: gravel round three sides, and its three platforms
            Fill(RailWest - 1, RailNorth - 1, RailWest + 1, RailEnd + 3, AnnexGround.Gravel);
            Fill(RailWest - 1, RailNorth - 1, RailEast + 1, RailNorth + 1, AnnexGround.Gravel);
            Fill(RailEast - 1, RailNorth - 1, RailEast + 1, RailEnd + 3, AnnexGround.Gravel);
            Fill(RailWest + 1, RailEnd - 5, RailWest + 3, RailEnd + 2, AnnexGround.Deck); Fill(RailWest + 3, 87.5, 9, 90, AnnexGround.Path);
            Fill(RailEast - 3, RailEnd - 5, RailEast - 1, RailEnd + 2, AnnexGround.Deck);
            Fill(44, RailNorth + 1, 52, RailNorth + 2, AnnexGround.Deck);

            foreach (Habitat h in Habitats) BuildHabitat(h);

            // the wall round the park and the gate house in it
            Run(AnnexKind.ZooWall, Wall0 - 0.4, Wall0 - 0.4, Wall1 + 0.4, Wall0, 22, 0);
            Run(AnnexKind.ZooWall, Wall0 - 0.4, Wall0, Wall0, Wall1, 22, 1);
            Run(AnnexKind.ZooWall, Wall1, Wall0, Wall1 + 0.4, Wall1, 22, 1);
            Run(AnnexKind.ZooWall, Wall0 - 0.4, Wall1, GateI - GateHalf, Wall1 + 0.4, 22, 0);
            Run(AnnexKind.ZooWall, GateI + GateHalf, Wall1, Wall1 + 0.4, Wall1 + 0.4, 22, 0);
            Put(AnnexKind.ZooGatePost, GateI - GateHalf, Wall1 - 1.0, GateI - GateHalf + 2.2, Wall1 + 0.4, 84, 0, true);
            Put(AnnexKind.ZooGatePost, GateI + GateHalf - 2.2, Wall1 - 1.0, GateI + GateHalf, Wall1 + 0.4, 84, 1, true);
            Put(AnnexKind.ZooArch, GateI - GateHalf + 2.2, Wall1 - 0.5, GateI + GateHalf - 2.2, Wall1 - 0.1, 80, 0, false).Solid = false;

            // lamps along the avenue and the cross paths, benches that look at the habitats
            for (double j = 14; j < 88; j += 8)
            {
                if (Math.Abs(j - PathA - 1.5) < 3 || Math.Abs(j - PathB - 1.5) < 3) continue;
                Spot(AnnexKind.Lamp, AvenueI0 + 0.25, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, AvenueI1 - 0.25, j + 4, 0.4, 44, 0);
            }
            for (double i = 14; i < 88; i += 11)
            {
                if (i > 44 && i < 52) continue;
                Spot(AnnexKind.Bench, i, PathA + 2.5, 1.2, 14, 2); Spot(AnnexKind.Bench, i + 4, PathB + 2.5, 1.2, 14, 2);
            }
            foreach (double i in new[] { 38.0, 58.0 }) { Spot(AnnexKind.FlowerBed, i, 95.4, 1.6, 8, (int)i); Spot(AnnexKind.Lamp, i + 2, 96.2, 0.4, 44, 0); }
            Spot(AnnexKind.ZooMap, 52.6, 91.0, 1.0, 26, 0);
            // platforms: a small roof at each station of the train
            Put(AnnexKind.ZooStation, RailWest + 1.25, RailEnd - 4, RailWest + 2.4, RailEnd - 1, 34, 0, true);
            Put(AnnexKind.ZooStation, RailEast - 2.8, RailEnd - 4, RailEast - 1.6, RailEnd - 1, 34, 1, true);

            Houses();
            Trees();
        }

        // the barriers of a habitat, what stands at its back, and the keeper's hut
        void BuildHabitat(Habitat h)
        {
            Fill(h.I0, h.J0, h.I1, h.J1, h.Floor);
            if (h.HasPool) Fill(h.PoolI0, h.PoolJ0, h.PoolI1, h.PoolJ1, AnnexGround.Water);
            // the back: a rock wall on the two far sides
            Run(AnnexKind.ZooRockWall, h.I0 - 0.35, h.J0 - 0.35, h.I1 + 0.35, h.J0, 20, h.Number);
            Run(AnnexKind.ZooRockWall, h.I0 - 0.35, h.J0, h.I0, h.J1, 20, h.Number + 50);
            int front = h.Front == ZooBarrier.Fence ? AnnexKind.ZooFence : h.Front == ZooBarrier.Glass ? AnnexKind.ZooGlass : h.Front == ZooBarrier.Wall ? AnnexKind.ZooLowWall : AnnexKind.ZooRail;
            if (h.Front == ZooBarrier.Moat)
            {
                Fill(h.I0, h.J1 - 1, h.I1, h.J1, AnnexGround.Water);
                Fill(h.I1 - 1, h.J0, h.I1, h.J1, AnnexGround.Water);
            }
            double tall = h.Front == ZooBarrier.Glass ? 16 : h.Front == ZooBarrier.Fence ? 14 : 9;
            Run(front, h.I0 - 0.35, h.J1, h.I1 + 0.35, h.J1 + 0.3, tall, 0);
            Run(front, h.I1, h.J0, h.I1 + 0.3, h.J1, tall, 1);
            Put(AnnexKind.ZooBoard, h.I0 + 0.4, h.J1 + 0.45, h.I0 + 1.4, h.J1 + 0.75, 16, (int)h.Kinds[0], false);

            // what stands at the back of the habitat, where no animal goes
            double back = h.J0 + 1.4, wide = h.I1 - h.I0;
            bool ice = h.Floor == AnnexGround.Ice;
            for (double i = h.I0 + 1.8; i < h.I1 - 1.2; i += 4.2)
            {
                int pick = City.Hash((int)i, h.Number, 7711) % 3;
                if (h.Kinds[0] == AnimalKind.Bear && Math.Abs(i - h.I0 - wide / 2) < 3.2) continue;          // the cave is there
                if (ice) Spot(AnnexKind.ZooIce, i, back, 1.8, 30, pick);
                else if (h.Kinds[0] == AnimalKind.Elephant || h.Kinds[0] == AnimalKind.Camel) Spot(pick == 0 ? AnnexKind.ZooRock : AnnexKind.ZooAcacia, i, back, pick == 0 ? 1.8 : 1.2, pick == 0 ? 22 : 56, pick);
                else if (h.Kinds[0] == AnimalKind.Monkey) { if (pick != 1) Spot(AnnexKind.ZooFrame, i, back + 0.2, 2.2, 46, pick); else Spot(AnnexKind.Tree, i, back, 1.0, 40, 1); }
                else if (h.Kinds[0] == AnimalKind.Lion || h.Kinds[0] == AnimalKind.Bear) Spot(pick == 1 ? AnnexKind.ZooAcacia : AnnexKind.ZooRock, i, back, pick == 1 ? 1.2 : 2.0, pick == 1 ? 56 : 28, pick);
                else Spot(pick == 0 ? AnnexKind.ZooRock : AnnexKind.Tree, i, back, pick == 0 ? 1.6 : 1.0, pick == 0 ? 20 : 40, pick == 0 ? pick : City.Hash((int)i, h.Number, 5) % 2);
            }
            if (h.Kinds[0] == AnimalKind.Bear) Put(AnnexKind.ZooCave, h.I0 + wide / 2 - 2, h.J0 + 0.1, h.I0 + wide / 2 + 2, h.J0 + 2.8, 40, 0, true);
            // the keeper's hut outside the near corner
            Put(AnnexKind.ZooHut, h.I1 - 1.6, h.J1 + 0.45, h.I1 - 0.2, h.J1 + 1.15, 22, h.Number, true);
        }

        void Houses()
        {
            // the houses of the south east; what is inside them comes with the second half of the zoo
            string[] names = { "Reptile house", "Aquarium", "Aviary", "Animal clinic", "Zoo shop and café" };
            double[][] at = { new[] { 53.0, 68.0, 64.0, 75.0, 52.0 }, new[] { 68.0, 68.0, 82.0, 76.0, 58.0 }, new[] { 74.0, 80.0, 86.0, 90.0, 64.0 }, new[] { 53.0, 80.0, 62.0, 86.0, 44.0 }, new[] { 64.0, 80.0, 71.0, 88.0, 40.0 } };
            for (int k = 0; k < names.Length; k++)
                Put(AnnexKind.ZooHouse, at[k][0], at[k][1], at[k][2], at[k][3], at[k][4], k, true);
            // the tortoise garden sits among them; tables outside the café
            for (int k = 0; k < 4; k++) Spot(AnnexKind.Cafe, 64.8 + (k % 2) * 2.6, 89.0 + (k / 2) * 1.8, 1.2, 20, k);
            foreach (double i in new[] { 66.0, 85.0 }) Spot(AnnexKind.Lamp, i, 66.8, 0.4, 44, 0);
            for (double i = 54; i < 63; i += 3.2) Spot(AnnexKind.FlowerBed, i, 66.8, 1.2, 8, (int)i);
        }

        bool FreeForTree(double i, double j)
        {
            for (double a = i - 0.7; a <= i + 0.71; a += 0.7)
                for (double b = j - 0.7; b <= j + 0.71; b += 0.7)
                {
                    int ti = (int)Math.Floor(a), tj = (int)Math.Floor(b);
                    if (ti < 0 || tj < 0 || ti >= Dim || tj >= Dim) return false;
                    if (ground[ti, tj] != AnnexGround.Lawn && ground[ti, tj] != AnnexGround.Grass) return false;
                }
            foreach (Habitat h in Habitats) if (i > h.I0 - 1 && i < h.I1 + 1 && j > h.J0 - 1 && j < h.J1 + 1.6) return false;
            foreach (AnnexThing t in things) if (i > t.I0 - 0.7 && i < t.I1 + 0.7 && j > t.J0 - 0.7 && j < t.J1 + 0.7) return false;
            return true;
        }

        void Trees()
        {
            for (int a = 1; a < Dim - 6; a += 2)
                for (int b = 1; b < Dim - 6; b += 2)
                {
                    int h = City.Hash(a, b, 9311);
                    if (h % 3 == 0) continue;
                    double i = a + 0.4 + (h % 7) * 0.1, j = b + 0.4 + ((h / 7) % 7) * 0.1;
                    if (FreeForTree(i, j)) Spot(AnnexKind.Tree, i, j, 0.8, 40, (h / 49) % 3 == 0 ? 1 : 0);
                }
        }
    }
}
