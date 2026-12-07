// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A swimming pool of a site: its water (tiles), the site it belongs to and the loungers round it.</summary>
    sealed class SitePool
    {
        public int Site;
        public double I0, J0, I1, J1;
        public readonly List<double[]> Loungers = new List<double[]>();        // i, j of the middle, the way it lies (0 along i, 1 along j)
    }

    /// <summary>The way a car takes into a site and out of it, and where the barrier of the gate is.</summary>
    sealed class SiteRoute
    {
        public int Site;
        public double[][] In;                       // from the road to the door of the garage
        public double GateI, GateJ;                 // the middle of the barrier
        public bool GateAlongJ;                     // the arm lies along j (the gate is in a wall that runs along j)
    }

    /// <summary>
    /// The map of the gated sites (docs/rework/10, phase 3): a villa park, a garden residence with blocks of flats and a townhouse court, each inside its own wall with a gate,
    /// a guard and a barrier, inner roads, houses with garages, swimming pools with decks, a tennis court, a playground and gardens. Pure logic; the ground is a grid made
    /// from rectangles, the things are boxes.
    /// </summary>
    sealed partial class SitesSheet : AnnexSheet
    {
        public const int Dim = 96;
        readonly List<AnnexThing> things = new List<AnnexThing>();
        readonly List<SitePool> pools = new List<SitePool>();
        readonly List<SiteRoute> routes = new List<SiteRoute>();
        readonly List<double[]> courts = new List<double[]>();
        AnnexGround[,] ground;
        bool built;

        public override string Id { get { return "sites"; } }
        public override string Title { get { return "Gated sites"; } }
        public override string Blurb { get { return "Villas, blocks of flats, pools, garages and tennis courts behind gates"; } }
        public override int Size { get { return Dim; } }
        public override int Margin { get { return 5; } }
        public override double RoadA { get { return 47; } }
        public override int PlaceCount { get { return 3; } }
        public override string PlaceName(int place) { return place == 0 ? "Villa park" : (place == 1 ? "Garden residence" : "Townhouse court"); }
        public override void PlaceCentre(int place, out double i, out double j, out double height)
        {
            i = place == 0 ? 25 : (place == 1 ? 71 : 71); j = place == 0 ? 25 : (place == 1 ? 71 : 25); height = 70;
        }

        public override IList<AnnexThing> Things { get { Build(); return things; } }
        public IList<SitePool> Pools { get { Build(); return pools; } }
        public IList<SiteRoute> Routes { get { Build(); return routes; } }
        public IList<double[]> Courts { get { Build(); return courts; } }

        /// <summary>The wall of a site: its rectangle (tiles) and where the gate is (a side and the stretch of the wall that is open).</summary>
        public static double[] Walls(int site)
        {
            // i0, j0, i1, j1, gate side (0 west, 1 east), gate from, gate to
            if (site == 0) return new double[] { 4, 4, 45, 45, 1, 22, 24 };
            if (site == 1) return new double[] { 51, 51, 92, 92, 0, 69, 71 };
            return new double[] { 51, 4, 92, 45, 0, 24, 26 };
        }

        // ---------- making the map ----------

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

        void Trees(double i0, double j0, double i1, double j1, int step, int seed)
        {
            for (double i = i0; i <= i1; i += step)
                for (double j = j0; j <= j1; j += step)
                {
                    int h = City.Hash((int)i, (int)j, 7000 + seed);
                    double a = i + (h % 5) * 0.2, b = j + ((h / 5) % 5) * 0.2;
                    if (!FreeFor(a, b, 1.2)) continue;
                    Spot(AnnexKind.Tree, a, b, 0.8, 40, h % 3 == 0 ? 1 : 0);
                }
        }

        // nothing is put on a road, in water, on a court or inside something solid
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

        void Wall(int site)
        {
            double[] w = Walls(site);
            double i0 = w[0], j0 = w[1], i1 = w[2], j1 = w[3];
            bool east = w[4] == 1;
            double g0 = w[5], g1 = w[6];
            Put(AnnexKind.SiteWall, i0 - 0.25, j0 - 0.25, i1 + 0.25, j0 + 0.25, 30, site * 2, true);                       // north (low j)
            Put(AnnexKind.SiteWall, i0 - 0.25, j1 - 0.25, i1 + 0.25, j1 + 0.25, 30, site * 2, true);                       // south
            // the wall with the gate: two pieces and the gate between them
            double wi = east ? i1 : i0;
            Put(AnnexKind.SiteWall, wi - 0.25, j0 + 0.25, wi + 0.25, g0, 30, site * 2 + 1, true);
            Put(AnnexKind.SiteWall, wi - 0.25, g1, wi + 0.25, j1 - 0.25, 30, site * 2 + 1, true);
            double other = east ? i0 : i1;
            Put(AnnexKind.SiteWall, other - 0.25, j0 + 0.25, other + 0.25, j1 - 0.25, 30, site * 2 + 1, true);
            // the guard house beside the gate and the barrier across it
            Put(AnnexKind.Gatehouse, east ? wi - 3.2 : wi + 0.6, g1 + 0.3, east ? wi - 0.6 : wi + 3.2, g1 + 2.0, 40, east ? 1 : 0, true);
            Put(AnnexKind.Barrier, wi - 0.15, g0, wi + 0.15, g1, 12, site * 2 + (east ? 1 : 0), false);
        }

        void Block(int design, double i, double j)
        {
            ApartmentDesign d = Apartments.Get(design);
            AnnexThing b = Put(AnnexKind.Apartment, i, j, i + d.Plan.Width, j + d.Plan.Depth, d.Plan.Height + 8, design, true);
            b.Enter = "entrance:" + design;
        }

        void Villa(int site, int style, double i, double j)
        {
            AnnexThing v = Put(AnnexKind.Villa, i, j, i + 10, j + 8, 50, style, true);
            v.Enter = "home:" + Apartments.Key(Apartments.VillaBase + style, 0);
        }

        AnnexThing Garage(double i, double j, double w, double d, int bays, string enter)
        {
            AnnexThing g = Put(AnnexKind.Garage, i, j, i + w, j + d, 36, bays, true);
            g.Enter = enter;
            return g;
        }

        SitePool Pool(int site, int i0, int j0, int i1, int j1, int loungers)
        {
            SitePool p = new SitePool(); p.Site = site; p.I0 = i0; p.J0 = j0; p.I1 = i1; p.J1 = j1;
            Fill(i0 - 2, j0 - 2, i1 + 2, j1 + 2, AnnexGround.Deck);
            Fill(i0, j0, i1, j1, AnnexGround.Water);
            Put(AnnexKind.Pool, i0, j0, i1, j1, 2, site, false);
            double step = loungers > 1 ? (i1 - i0 - 3.0) / (loungers - 1) : 0;
            for (int k = 0; k < loungers; k++)
            {
                double a = i0 + 1.5 + k * step;
                p.Loungers.Add(new[] { a, j0 - 1.05, 0 });
                Put(AnnexKind.Loungers, a - 0.95, j0 - 1.45, a + 0.95, j0 - 0.65, 10, k % 3, false);
                if (k % 2 == 0 && k < loungers - 1) Spot(AnnexKind.Umbrella, a + step / 2, j0 - 1.05, 0.4, 34, k);
            }
            pools.Add(p);
            return p;
        }

        void Build()
        {
            if (built) return;
            built = true;
            ground = new AnnexGround[Dim, Dim];
            Fill(0, 0, Dim, Dim, AnnexGround.Grass);
            Fill(46, 0, 50, Dim, AnnexGround.Pavement); Fill(0, 46, Dim, 50, AnnexGround.Pavement);
            Fill(47, 0, 49, Dim, AnnexGround.Road); Fill(0, 47, Dim, 49, AnnexGround.Road);
            for (int site = 0; site < 3; site++)
            {
                double[] w = Walls(site);
                Fill((int)w[0], (int)w[1], (int)w[2] + 1, (int)w[3] + 1, AnnexGround.Lawn);
                Wall(site);
            }
            SiteA(); SiteB(); SiteC();
        }

        // ---------- the villa park ----------

        void SiteA()
        {
            // the apron before the gate, the spine drive, the drives of the garages and the paths from the front doors
            Fill(45, 22, 47, 24, AnnexGround.Asphalt);
            Fill(5, 22, 45, 24, AnnexGround.Asphalt);
            double[] lots = { 7, 23 };
            for (int k = 0; k < 2; k++)
            {
                int vi = (int)lots[k];
                Fill(vi + 11, 15, vi + 15, 22, AnnexGround.Asphalt);                       // the drive of the garage
                Fill(vi + 10, 13, vi + 11, 22, AnnexGround.Path);                          // from the front door down to the spine
                Fill(vi + 1, 15, vi + 10, 16, AnnexGround.Path);                           // the way along the front of the house
                Pool(0, vi + 1, 17, vi + 7, 20, 0);
                Villa(0, k == 0 ? 0 : 1, vi, 7);
                Garage(vi + 11, 9, 4, 6, 1, "garage:1");
            }
            // the tennis court
            Fill(39, 7, 44, 19, AnnexGround.Court); courts.Add(new double[] { 39, 7, 44, 19, 0 });
            Put(AnnexKind.Court, 39, 7, 44, 19, 14, 0, false);
            // the common pool with its deck, loungers and umbrellas, the pool house and the playground
            Pool(0, 10, 29, 24, 36, 5);
            Put(AnnexKind.PoolHouse, 29, 29, 38, 35, 46, 0, true);
            Fill(26, 25, 28, 41, AnnexGround.Path); Fill(28, 36, 40, 38, AnnexGround.Path); Fill(24, 25, 28, 27, AnnexGround.Path);
            Fill(31, 40, 41, 44, AnnexGround.Dirt);
            Put(AnnexKind.Playground, 31, 40, 41, 44, 24, 0, false);
            Fill(6, 41, 22, 44, AnnexGround.Path);
            for (double i = 8; i < 22; i += 6) Spot(AnnexKind.FlowerBed, i, 42.5, 1.6, 8, (int)i);
            for (double i = 12; i < 40; i += 9) Spot(AnnexKind.Lamp, i, 24.4, 0.4, 44, 0);
            Spot(AnnexKind.Bench, 25.4, 33, 1.2, 14, 3); Spot(AnnexKind.Bench, 27.2, 41.5, 1.2, 14, 1);
            Trees(6, 6, 6, 21, 3, 1); Trees(5.5, 25.5, 8, 44, 3, 2); Trees(41, 26, 44, 44, 3, 3);
            // the way of the car: in through the gate, along the spine to the first garage, and its way out is the same turned round
            SiteRoute r = new SiteRoute(); r.Site = 0; r.GateI = 45; r.GateJ = 23; r.GateAlongJ = true;
            r.In = new[] { new[] { 48.0, -5.0 }, new[] { 48.0, 23.0 }, new[] { 20.0, 23.0 }, new[] { 20.0, 15.8 } };
            routes.Add(r);
        }

        // ---------- the garden residence ----------

        void SiteB()
        {
            Fill(49, 69, 51, 71, AnnexGround.Asphalt);
            Fill(51, 69, 91, 71, AnnexGround.Asphalt);
            Fill(89, 69, 91, 86, AnnexGround.Asphalt);
            Fill(74, 81, 91, 86, AnnexGround.Asphalt);
            // two blocks of flats north of the spine, their ways in on the +j face
            Block(3, 56, 54); Block(1, 74, 54);
            Fill(62, 62, 64, 69, AnnexGround.Path); Fill(80, 62, 82, 69, AnnexGround.Path); Fill(56, 62, 88, 63, AnnexGround.Path);
            Pool(1, 60, 76, 72, 82, 5);
            Garage(76, 74, 12, 7, 4, "garage:4").Seed = 4;
            Fill(53, 74, 59, 86, AnnexGround.Court); courts.Add(new double[] { 53, 74, 59, 86, 1 });
            Put(AnnexKind.Court, 53, 74, 59, 86, 14, 1, false);
            Fill(60, 86, 72, 90, AnnexGround.Dirt); Put(AnnexKind.Playground, 60, 86, 72, 90, 24, 1, false);
            for (double i = 56; i < 90; i += 9) Spot(AnnexKind.Lamp, i, 68.4, 0.4, 44, 0);
            Spot(AnnexKind.Bench, 75.3, 79, 1.2, 14, 2);
            Trees(53, 53, 54, 66, 3, 5); Trees(70, 63, 90, 66, 4, 6); Trees(53, 87, 58, 91, 3, 7); Trees(75, 88, 90, 91, 3, 8);
            for (double i = 58; i < 70; i += 4) Spot(AnnexKind.FlowerBed, i, 63.8, 1.6, 8, (int)i);
            SiteRoute r = new SiteRoute(); r.Site = 1; r.GateI = 51; r.GateJ = 70; r.GateAlongJ = true;
            r.In = new[] { new[] { 48.0, 101.0 }, new[] { 48.0, 70.0 }, new[] { 90.0, 70.0 }, new[] { 90.0, 83.5 }, new[] { 82.0, 83.5 }, new[] { 82.0, 81.8 } };
            routes.Add(r);
        }

        // ---------- the townhouse court ----------

        void SiteC()
        {
            Fill(49, 24, 51, 26, AnnexGround.Asphalt);
            Fill(51, 24, 86, 26, AnnexGround.Asphalt);
            Fill(84, 24, 86, 38, AnnexGround.Asphalt);
            Fill(72, 35, 86, 38, AnnexGround.Asphalt);
            int[] at = { 54, 66, 78 };
            for (int k = 0; k < 3; k++)
            {
                Villa(2, k, at[k], 8);
                Fill(at[k] + 10, 14, at[k] + 12, 24, AnnexGround.Path);                    // from the front door to the spine, in the gap between two houses
                Fill(at[k] + 1, 16, at[k] + 10, 17, AnnexGround.Path);
                for (double i = at[k] + 1.5; i < at[k] + 9; i += 3) Spot(AnnexKind.FlowerBed, i, 18.4, 1.6, 8, k * 7 + (int)i);
            }
            Garage(72, 29, 10, 6, 3, "garage:3");
            Pool(2, 57, 32, 65, 37, 3);
            Fill(54, 40, 66, 44, AnnexGround.Dirt); Put(AnnexKind.Playground, 54, 40, 66, 44, 24, 2, false);
            for (double i = 55; i < 90; i += 9) Spot(AnnexKind.Lamp, i, 26.4, 0.4, 44, 0);
            Spot(AnnexKind.Bench, 68, 33, 1.2, 14, 2);
            Trees(52.5, 5.5, 90, 6, 3, 9); Trees(52.5, 28, 55, 44, 3, 10); Trees(86, 28, 90, 44, 3, 11); Trees(68, 38, 84, 44, 4, 12);
            SiteRoute r = new SiteRoute(); r.Site = 2; r.GateI = 51; r.GateJ = 25; r.GateAlongJ = true;
            r.In = new[] { new[] { 48.0, -5.0 }, new[] { 48.0, 25.0 }, new[] { 85.0, 25.0 }, new[] { 85.0, 36.5 }, new[] { 77.0, 36.5 }, new[] { 77.0, 35.8 } };
            routes.Add(r);
        }

        public override AnnexGround GroundAt(int i, int j)
        {
            Build();
            if (i < 0 || j < 0 || i >= Dim || j >= Dim)
            {
                double ci = i + 0.5, cj = j + 0.5;
                if (OnRoad(ci, cj)) return AnnexGround.Road;
                return AnnexGround.Grass;
            }
            return ground[i, j];
        }

        /// <summary>True when a tile is water, a court or something else people do not walk on.</summary>
        public static bool NoWalk(AnnexGround g) { return g == AnnexGround.Water || g == AnnexGround.Road; }
    }
}
