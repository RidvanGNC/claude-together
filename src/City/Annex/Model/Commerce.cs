// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The map of trade and food (docs/rework/10, map C): in the north west the shopping street with the barber's shop and the car gallery; the other quarters are filled by the
    /// next phases (restaurants, the drive-through, the fuel stations, the great buildings). Pure logic; the ground is a grid, the things are boxes. Every name is made up.
    /// </summary>
    sealed partial class CommerceSheet : AnnexSheet
    {
        public const int Dim = 96;
        // the barber's shop and its pole; the car gallery with its forecourt
        public const double BarberI0 = 8, BarberI1 = 18, BarberJ0 = 35, BarberJ1 = 44, BarberDoor = 13.0;
        public const double GalleryI0 = 22, GalleryI1 = 44, GalleryJ0 = 26, GalleryJ1 = 40, GalleryDoor = 33.0;
        public const double CurbJ = 46.4;

        readonly List<AnnexThing> things = new List<AnnexThing>();
        readonly List<string> placeName = new List<string>();
        readonly List<double[]> placeAt = new List<double[]>();
        AnnexGround[,] ground;
        List<AnnexWalker> walkers;
        bool built;

        public override string Id { get { return "commerce"; } }
        public override string Title { get { return "Trade and food"; } }
        public override string Blurb { get { return "A barber's shop and a car gallery, restaurants, fuel stations and great buildings"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 47; } }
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
            bool solid = kind == AnnexKind.Tree || kind == AnnexKind.FlowerBed || kind == AnnexKind.Bench || kind == AnnexKind.Cafe;
            return Put(kind, i - size / 2, j - size / 2, i + size / 2, j + size / 2, height, seed, solid);
        }

        bool FreeFor(double i, double j, double r)
        {
            for (double a = i - r / 2; a <= i + r / 2 + 1e-6; a += r / 2)
                for (double b = j - r / 2; b <= j + r / 2 + 1e-6; b += r / 2)
                {
                    int ti = (int)Math.Floor(a), tj = (int)Math.Floor(b);
                    if (ti < 0 || tj < 0 || ti >= Dim || tj >= Dim) return false;
                    AnnexGround g = ground[ti, tj];
                    if (g != AnnexGround.Lawn && g != AnnexGround.Grass) return false;
                }
            foreach (AnnexThing t in things)
                if (t.Solid && i > t.I0 - 0.6 && i < t.I1 + 0.6 && j > t.J0 - 0.6 && j < t.J1 + 0.6) return false;
            return true;
        }

        void Trees(double i0, double j0, double i1, double j1, int step, int seed, int kind)
        {
            for (double i = i0; i <= i1; i += step)
                for (double j = j0; j <= j1; j += step)
                {
                    int h = City.Hash((int)i, (int)j, 9300 + seed);
                    double a = i + (h % 5) * 0.2, b = j + ((h / 5) % 5) * 0.2;
                    if (!FreeFor(a, b, 1.2)) continue;
                    Spot(AnnexKind.Tree, a, b, 0.8, 40, kind >= 0 ? kind : (h % 3 == 0 ? 1 : 0));
                }
        }

        void Build()
        {
            if (built) return;
            built = true;
            ground = new AnnexGround[Dim, Dim];
            Fill(0, 0, Dim, Dim, AnnexGround.Grass);
            Fill(46, 0, 47, Dim, AnnexGround.Pavement); Fill(49, 0, 50, Dim, AnnexGround.Pavement);
            Fill(0, 46, Dim, 47, AnnexGround.Pavement); Fill(0, 49, Dim, 50, AnnexGround.Pavement);
            Fill(47, 0, 49, Dim, AnnexGround.Road); Fill(0, 47, Dim, 49, AnnexGround.Road);
            ShoppingStreet();
            BuildMore();
        }

        // later phases add the other quarters here (restaurants, the drive-through, fuel stations, great buildings)
        partial void MoreQuarters();
        void BuildMore() { MoreQuarters(); }

        // ---------- the shopping street (north west): the barber's shop, the car gallery ----------

        void ShoppingStreet()
        {
            Fill(2, 2, 46, 26, AnnexGround.Lawn);
            Fill(2, 26, 46, 46, AnnexGround.Pavement);                               // the paved block with the shops
            Fill((int)GalleryI0, 40, 46, 45, AnnexGround.Asphalt);                   // the gallery's forecourt
            Fill(2, 24, 46, 26, AnnexGround.Path);

            AnnexThing barber = Put(AnnexKind.Barber, BarberI0, BarberJ0, BarberI1, BarberJ1, 84, 0, true); barber.Enter = "barber:0";
            Put(AnnexKind.BarberPole, 16.4, 44.0, 16.8, 44.5, 38, 0, true);
            AnnexThing gallery = Put(AnnexKind.Gallery, GalleryI0, GalleryJ0, GalleryI1, GalleryJ1, 96, 0, true); gallery.Enter = "gallery:0";
            Put(AnnexKind.Pylon, 20.6, 42.6, 21.4, 43.4, 86, 0, true);
            for (int k = 0; k < 6; k++) { double ci = 25.2 + k * 3.7; Put(AnnexKind.ShowCar, ci - 0.4, 43.15, ci + 0.4, 44.65, 18, k, true); }
            for (double i = 4; i < 46; i += 7) { if (i > 7 && i < 21 && Math.Abs(i - BarberDoor) < 3) continue; Spot(AnnexKind.Lamp, i, 45.4, 0.4, 44, 0); }
            foreach (double i in new[] { 10.0, 19.6 }) Spot(AnnexKind.Bench, i, 45.2, 1.2, 14, 3);
            foreach (double i in new[] { 3.5, 5.7, 21.0 }) Spot(AnnexKind.Tree, i, 44.6, 0.8, 40, 0);
            for (double i = 2.6; i < 7.5; i += 2.2) Spot(AnnexKind.FlowerBed, i, 41.0, 1.6, 8, (int)i);
            Trees(3, 3, 45, 22, 4, 1, -1);
            Place("Barber", 13, 40, 70);
            Place("Car gallery", 33, 33, 100);
        }

        public override AnnexGround GroundAt(int i, int j)
        {
            Build();
            if (i < 0 || j < 0 || i >= Dim || j >= Dim)
            {
                double ci = i + 0.5, cj = j + 0.5;
                return OnRoad(ci, cj) ? AnnexGround.Road : AnnexGround.Grass;
            }
            return ground[i, j];
        }

        // ---------- the people who walk about ----------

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
            Walk(l, Way(3, 46.15, 44, 46.15), 4, 0.55, Casting.Anybody, 9101, 8, 21);                 // the pavement along the shops
            Walk(l, Way(3.5, 46.55, 44.5, 46.55), 2, 0.7, Casting.Anybody, 9111, 7, 22);
            Walk(l, Way(23.6, 41.7, 44.2, 41.7), 3, 0.3, Casting.Anybody, 9201, 9, 19);            // looking at the cars on the forecourt
            Walk(l, Way(25.5, 41.2, 41.5, 41.2), 1, 0.25, Casting.Salesman, 9301, 9, 19);          // the salesman who shows them
            Walk(l, Way(14.0, 45.0, 15.6, 45.0), 1, 0.05, Casting.Barber, 9401, 9, 20);            // the barber in front of his door
            Walk(l, Way(10, 24.8, 40, 24.8), 2, 0.4, Casting.Anybody, 9501, 8, 20);               // the path behind the shops
            MoreWalkers(l);
            return l;
        }

        partial void MoreWalkers(List<AnnexWalker> list);

        /// <summary>True when somebody may stand at (i, j): not in water, on a road, or inside something solid.</summary>
        public bool CanStand(double i, double j)
        {
            Build();
            int ti = (int)Math.Floor(i), tj = (int)Math.Floor(j);
            if (ti < 0 || tj < 0 || ti >= Dim || tj >= Dim) return false;
            AnnexGround g = ground[ti, tj];
            if (g == AnnexGround.Water || g == AnnexGround.Road) return false;
            foreach (AnnexThing t in things)
                if (t.Solid && i > t.I0 - 0.05 && i < t.I1 + 0.05 && j > t.J0 - 0.05 && j < t.J1 + 0.05) return false;
            return true;
        }
    }

    /// <summary>What moves on the map of trade and food, all of it a pure function of the seconds of the day: the cars on the road, the barber's pole.</summary>
    static class CommerceShow
    {
        public const int RoadCars = 3;
        static readonly int[] roadKinds = { 1, 0, 8 };

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }

        /// <summary>A car on the road along i, driving towards +i.</summary>
        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = 1;
            int lo = -5, hi = CommerceSheet.Dim + 5;
            double lap = hi - lo + 8, s = Mod(seconds * SiteShow.CarSpeed + k * 37.9, lap);
            c.I = lo + s; c.J = 48.5;
            c.Kind = roadKinds[k]; c.Style = k * 5 + 2;
            return c;
        }

        /// <summary>How far the stripes of the barber's pole have turned (0 to 1, once round in 6 seconds, stopped when the shop is shut).</summary>
        public static double Pole(double seconds)
        {
            double hour = Mod(seconds, 86400) / 3600.0;
            if (hour < 9.0 || hour >= 20.0) return 0;
            return Mod(seconds, 6.0) / 6.0;
        }

        /// <summary>The car on the turntable of the gallery: which way it faces, 0 to 3, a quarter every 3.5 seconds.</summary>
        public static int Turn(double seconds) { return (int)Mod(Math.Floor(seconds / 3.5), 4); }
    }
}
