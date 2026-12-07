// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The map of the sea front (docs/rework/10, phases 17 and 18): the land in the north with its road and park, the quay, and the water to the south. In the west the ferry house
    /// and its pier, tea tables, a simit cart, anglers, a lighthouse on a rock out at sea. The ferry itself and everything that moves is a pure function of the time
    /// (<see cref="FerryShow"/>, <see cref="SeaShow"/>). Pure logic.
    /// </summary>
    sealed partial class SeaSheet : AnnexSheet
    {
        public const int Dim = 96;
        public const double Quay = 40;                                                      // where the land ends
        public const double HouseI0 = 7, HouseI1 = 21, HouseJ0 = 33.4, HouseJ1 = 39.2, HouseDoor = 15.6;
        public const int DeckI0 = 13, DeckI1 = 19, DeckJ1 = 55;                             // the pier that runs out to sea; the ferry lies along its west side
        public const double LightI = 36, LightJ = 66;

        readonly List<AnnexThing> things = new List<AnnexThing>();
        readonly List<string> placeName = new List<string>();
        readonly List<double[]> placeAt = new List<double[]>();
        AnnexGround[,] ground;
        List<AnnexWalker> walkers;
        bool built;

        public override string Id { get { return "sea"; } }
        public override string Title { get { return "Sea front"; } }
        public override string Blurb { get { return "A ferry pier with its hall, a lighthouse and a great cargo port where ships come and go"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 24; } }
        public override double ShoreJ { get { return Quay; } }
        public override int PlaceCount { get { Build(); return placeName.Count; } }
        public override string PlaceName(int place) { Build(); return placeName[place]; }
        public override void PlaceCentre(int place, out double i, out double j, out double height) { Build(); double[] a = placeAt[place]; i = a[0]; j = a[1]; height = a[2]; }
        public override IList<AnnexThing> Things { get { Build(); return things; } }
        public override IList<AnnexWalker> Walkers { get { if (walkers == null) walkers = MakeWalkers(); return walkers; } }

        void Place(string name, double i, double j, double height) { placeName.Add(name); placeAt.Add(new[] { i, j, height }); }

        void Fill(int i0, int j0, int i1, int j1, AnnexGround kind)
        {
            for (int i = Math.Max(0, i0); i < Math.Min(Dim, i1); i++)
                for (int j = Math.Max(0, j0); j < Math.Min(Dim, j1); j++) ground[i, j] = kind;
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
            bool solid = kind == AnnexKind.Tree || kind == AnnexKind.FlowerBed || kind == AnnexKind.Bench;
            return Put(kind, i - size / 2, j - size / 2, i + size / 2, j + size / 2, height, seed, solid);
        }

        bool FreeFor(double i, double j)
        {
            for (double a = i - 0.6; a <= i + 0.61; a += 0.6)
                for (double b = j - 0.6; b <= j + 0.61; b += 0.6)
                {
                    int ti = (int)Math.Floor(a), tj = (int)Math.Floor(b);
                    if (ti < 0 || tj < 0 || ti >= Dim || tj >= Dim) return false;
                    if (ground[ti, tj] != AnnexGround.Lawn && ground[ti, tj] != AnnexGround.Grass) return false;
                }
            foreach (AnnexThing t in things)
                if (t.Solid && i > t.I0 - 0.7 && i < t.I1 + 0.7 && j > t.J0 - 0.7 && j < t.J1 + 0.7) return false;
            return true;
        }

        void Trees(double i0, double j0, double i1, double j1, int step, int seed)
        {
            for (double i = i0; i <= i1; i += step)
                for (double j = j0; j <= j1; j += step)
                {
                    int h = City.Hash((int)i, (int)j, 9800 + seed);
                    double a = i + (h % 5) * 0.2, b = j + ((h / 5) % 5) * 0.2;
                    if (FreeFor(a, b)) Spot(AnnexKind.Tree, a, b, 0.8, 40, h % 3 == 0 ? 1 : 0);
                }
        }

        void Build()
        {
            if (built) return;
            built = true;
            ground = new AnnexGround[Dim, Dim];
            Fill(0, 0, Dim, (int)Quay, AnnexGround.Lawn);
            Fill(0, (int)Quay, Dim, Dim, AnnexGround.Water);
            Fill(23, 0, 24, (int)Quay, AnnexGround.Pavement); Fill(26, 0, 27, (int)Quay, AnnexGround.Pavement);
            Fill(0, 23, Dim, 24, AnnexGround.Pavement); Fill(0, 26, Dim, 27, AnnexGround.Pavement);
            Fill(24, 0, 26, (int)Quay, AnnexGround.Road); Fill(0, 24, Dim, 26, AnnexGround.Road);
            PierSide();
            BuildMore();
        }

        // the east half: the promenade along the water and the cargo port
        void BuildMore()
        {
            Fill(27, 32, PortI0, (int)Quay, AnnexGround.Pavement);
            PortGround();
            PortLandward();
            Trees(30, 3, 94, 20, 4, 3);
        }

        void PierSide()
        {
            Fill(0, 27, 23, (int)Quay, AnnexGround.Pavement);                                    // the square before the ferry house and the promenade
            Fill(DeckI0, (int)Quay, DeckI1, DeckJ1, AnnexGround.Deck);

            Put(AnnexKind.FerryHouse, HouseI0, HouseJ0, HouseI1, HouseJ1, 96, 0, true).Enter = "pier:0";
            for (double j = Quay + 1.2; j < DeckJ1; j += 2.6) if (Math.Abs(j - FerryShow.StopJ) > 1.4) Put(AnnexKind.Bollard, DeckI0 + 0.15, j - 0.15, DeckI0 + 0.45, j + 0.15, 8, 0, true);
            foreach (double j in new[] { 41.0, 46.0, 51.0, 54.4 }) Spot(AnnexKind.Lamp, DeckI1 - 0.4, j, 0.4, 44, 0);
            foreach (double j in new[] { 43.4, 49.4 }) Spot(AnnexKind.Bench, DeckI1 - 0.9, j, 1.2, 14, 1);

            // tea tables and carts west of the house, the square in front of the road
            foreach (double[] at in new[] { new[] { 0.9, 34.6 }, new[] { 3.4, 34.6 }, new[] { 0.9, 37.4 }, new[] { 3.4, 37.4 } }) Put(AnnexKind.TableSet, at[0] - 0.7, at[1] - 0.7, at[0] + 0.7, at[1] + 0.7, 30, 0, true);
            Put(AnnexKind.Stall, 3.0, 30.0, 5.0, 31.4, 36, 1, true);                             // simit
            Put(AnnexKind.Stall, 19.0, 29.6, 21.0, 31.0, 36, 2, true);                           // fish in bread
            foreach (double i in new[] { 8.0, 11.0, 17.0 }) Spot(AnnexKind.Bench, i, 28.4, 1.2, 14, 3);
            foreach (double i in new[] { 1.4, 6.4, 13.8, 22.0 }) Spot(AnnexKind.Lamp, i, 27.6, 0.4, 44, 0);
            foreach (double i in new[] { 9.4, 12.4, 15.6, 18.6 }) Spot(AnnexKind.FlowerBed, i, 32.4, 1.4, 8, (int)i);
            // the promenade east of the road, along the water
            foreach (double i in new[] { 30.0, 36.0, 42.0 }) { Spot(AnnexKind.Bench, i, 37.0, 1.2, 14, 3); Spot(AnnexKind.Lamp, i + 3.0, 38.6, 0.4, 44, 0); }
            Spot(AnnexKind.Cat, 6.2, 31.6, 0.5, 8, 0);
            Spot(AnnexKind.Cat, 22.2, 38.8, 0.5, 8, 1);

            Put(AnnexKind.Lighthouse, LightI - 1.4, LightJ - 1.4, LightI + 1.4, LightJ + 1.4, 130, 0, true);
            Trees(2, 3, 20, 20, 4, 1);

            Place("Landing stage", 16.0, 54.4, 26);
            Place("Lighthouse", LightI, LightJ, 150);
        }

        public override AnnexGround GroundAt(int i, int j)
        {
            Build();
            if (i < 0 || j < 0 || i >= Dim || j >= Dim)
            {
                if (j + 0.5 >= Quay) return AnnexGround.Water;
                if (LaneBeyond(i, j)) return AnnexGround.Asphalt;
                return OnRoad(i + 0.5, j + 0.5) ? AnnexGround.Road : AnnexGround.Grass;
            }
            return ground[i, j];
        }

        static double[][] Way(params double[] flat)
        {
            double[][] w = new double[flat.Length / 2][];
            for (int k = 0; k < w.Length; k++) w[k] = new[] { flat[k * 2], flat[k * 2 + 1] };
            return w;
        }

        static void Walk(List<AnnexWalker> list, double[][] way, int count, double speed, int kind, int style, double from, double to)
        {
            double total = 0;
            for (int k = 0; k < way.Length; k++)
            {
                double[] a = way[k], b = way[(k + 1) % way.Length];
                total += Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]));
            }
            for (int n = 0; n < count; n++)
            {
                AnnexWalker w = new AnnexWalker();
                w.Way = way; w.Kind = kind; w.Style = City.Hash(style, n, 4099);
                w.Speed = speed * (1 + 0.04 * (n % 3));
                w.Offset = total * n / count + n * 0.7;
                w.From = from; w.To = to;
                list.Add(w);
            }
        }

        List<AnnexWalker> MakeWalkers()
        {
            Build();
            List<AnnexWalker> l = new List<AnnexWalker>();
            Walk(l, Way(1.4, 29.2, 22.4, 29.2), 4, 0.55, Casting.Anybody, 9801, 6, 23);             // across the square
            Walk(l, Way(28, 35.2, 54.6, 35.2), 5, 0.4, Casting.Anybody, 9811, 7, 23);                 // the promenade
            Walk(l, Way(28, 27.5, 54.6, 27.5), 3, 0.7, Casting.Anybody, 9821, 6, 23);                 // the pavement
            Walk(l, Way(17.4, 40.6, 17.4, 52.0), 2, 0.3, Casting.Anybody, 9831, 7, 22);              // strolling on the pier
            PortWalkers(l);
            return l;
        }

        // the lorries' road goes on beyond the east edge
        public override bool LaneBeyond(int i, int j) { return i >= Dim && (j == 29 || j == 30 || j == 38 || j == 39); }

        /// <summary>True when somebody may stand at (i, j): on the map, on land or the pier, not inside something solid.</summary>
        public bool CanStand(double i, double j)
        {
            Build();
            int ti = (int)Math.Floor(i), tj = (int)Math.Floor(j);
            if (ti < 0 || tj < 0 || ti >= Dim || tj >= Dim) return false;
            if (ground[ti, tj] == AnnexGround.Water || ground[ti, tj] == AnnexGround.Road) return false;
            foreach (AnnexThing t in things)
                if (t.Solid && i > t.I0 - 0.05 && i < t.I1 + 0.05 && j > t.J0 - 0.05 && j < t.J1 + 0.05) return false;
            return true;
        }
    }

    /// <summary>
    /// What moves on the sea front, besides the ferry: its passengers on the pier, the gulls, the anglers on the quay and the little boats that bob.
    /// </summary>
    static class SeaShow
    {
        public const int Off = 8, On = 8, Gulls = 11, Anglers = 5, Boats = 4, RoadCars = 3;
        const double Walk = 0.95;
        static readonly int[] roadKinds = { 0, 2, 4 };

        /// <summary>The cars that pass on the road behind the square.</summary>
        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = 1;
            double lap = SeaSheet.Dim + 18, s = (seconds * SiteShow.CarSpeed + k * 33.1) % lap;
            if (s < 0) s += lap;
            c.I = -5 + s; c.J = 25.5;
            c.Kind = roadKinds[k]; c.Style = k * 5 + 1;
            return c;
        }

        // from the door of the house along the pier and over the gangway
        static double[][] Way(int k)
        {
            double side = (k % 3 - 1) * 0.35;
            return new[] { new[] { SeaSheet.HouseDoor + side, SeaSheet.HouseJ1 + 0.1 }, new[] { SeaSheet.HouseDoor + side * 1.4, 44.8 }, new[] { SeaSheet.DeckI0 + 0.8, FerryShow.StopJ + side * 0.5 },
                new[] { FerryShow.BerthI + FerryShow.Beam / 2 - 0.2, FerryShow.StopJ + side * 0.5 } };
        }

        /// <summary>Passenger k of boat n: those who land walk off while the gangway is down; those who board follow them. False when not to be seen.</summary>
        public static bool Passenger(long n, int k, bool boards, double seconds, out double i, out double j, out double di, out double dj, out double walked, out double lift)
        {
            i = j = di = dj = walked = lift = 0;
            if (!FerryShow.Runs(n)) return false;
            double[][] way = Way(k);
            if (!boards) Array.Reverse(way);
            double total = 0;
            for (int a = 1; a < way.Length; a++) total += Math.Sqrt(Sq(way[a][0] - way[a - 1][0]) + Sq(way[a][1] - way[a - 1][1]));
            double begin = n * FerryShow.Period + (boards ? FerryShow.OffEnd + 1 + k * 1.8 : FerryShow.GangwayDown + 0.4 + k * 0.9);
            double t = seconds - begin;
            if (t < 0 || t * Walk >= total) return false;
            walked = t * Walk;
            double gone = walked;
            for (int a = 1; a < way.Length; a++)
            {
                double x = way[a][0] - way[a - 1][0], y = way[a][1] - way[a - 1][1], d = Math.Sqrt(x * x + y * y);
                if (gone <= d && d > 1e-6)
                {
                    double u = gone / d;
                    i = way[a - 1][0] + x * u; j = way[a - 1][1] + y * u; di = x / d; dj = y / d;
                    // up the gangway onto the deck of the boat
                    lift = i >= SeaSheet.DeckI0 ? 0 : 8 * Math.Min(1, (SeaSheet.DeckI0 - i) / 0.5);
                    return true;
                }
                gone -= d;
            }
            return false;
        }

        static double Sq(double a) { return a * a; }

        /// <summary>Gull k: round and round over the water, and now and then low over the quay.</summary>
        public static void Gull(int k, double seconds, out double i, out double j, out double height, out double flap, out double di, out double dj)
        {
            double ci = 4 + (City.Hash(k, 1, 9901) % 380) / 10.0, cj = 40 + (City.Hash(k, 2, 9901) % 220) / 10.0;
            double radius = 2.5 + (City.Hash(k, 3, 9901) % 40) / 10.0, speed = (0.9 + (City.Hash(k, 4, 9901) % 8) / 10.0) / radius * (k % 2 == 0 ? 1 : -1);
            double a = seconds * speed + k * 1.7;
            i = ci + Math.Cos(a) * radius; j = cj + Math.Sin(a) * radius * 0.7;
            height = 60 + (City.Hash(k, 5, 9901) % 50) + 12 * Math.Sin(seconds * 0.23 + k);
            flap = Math.Sin(seconds * 7 + k * 2.1);
            di = -Math.Sin(a) * Math.Sign(speed); dj = Math.Cos(a) * Math.Sign(speed);
        }

        /// <summary>Where angler k sits on the quay, and how far the float is under.</summary>
        public static void Angler(int k, double seconds, out double i, out double j, out double bite)
        {
            i = 29.0 + k * 3.4 + (City.Hash(k, 6, 9902) % 10) / 10.0; j = SeaSheet.Quay - 0.35;
            double t = (seconds + k * 13.7) % 47.0;
            bite = t < 1.6 ? Math.Sin(t / 1.6 * Math.PI) : 0;
        }

        /// <summary>A little boat at anchor, bobbing.</summary>
        public static void Boat(int k, double seconds, out double i, out double j, out double bob)
        {
            double[][] at = { new[] { 31.0, 43.5 }, new[] { 36.5, 45.0 }, new[] { 3.0, 62.0 }, new[] { 27.0, 70.0 } };
            i = at[k % at.Length][0]; j = at[k % at.Length][1];
            bob = Math.Sin(seconds * 1.3 + k * 2.0);
        }
    }
}
