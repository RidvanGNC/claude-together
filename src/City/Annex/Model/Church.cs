// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The kinds of gravestone (the seed of an <see cref="AnnexKind.Grave"/>): shapes only, no names, no text.</summary>
    static class GraveKind
    {
        public const int Rounded = 0, Slab = 1, Obelisk = 2, Ledger = 3, Cross = 4, Double = 5, Fresh = 6, Kerb = 7, Count = 8;
        public static double Height(int kind)
        {
            switch (kind) { case Rounded: return 16; case Slab: return 14; case Obelisk: return 32; case Ledger: return 4; case Cross: return 22; case Double: return 18; case Fresh: return 5; default: return 7; }
        }
    }

    /// <summary>One mourner of a funeral: where they are, whether they can be seen, and who they look like.</summary>
    struct Mourner
    {
        public AnnexMover At;
        public bool Visible;
        public int Style, Kind;
    }

    /// <summary>
    /// The church and the cemetery (docs/rework/10, phase 7): a church with a bell tower in its churchyard, a cemetery behind a railed wall with a gate, a fountain, paths,
    /// cypresses and a maintenance building, a car park and a memorial garden. Pure logic; the ground is a grid of rectangles, the things are boxes. Everything here is calm:
    /// no figures, no text, no jokes. The stones are shapes only.
    /// </summary>
    sealed class ChurchSheet : AnnexSheet
    {
        public const int Dim = 64;
        public const double GateI0 = 46, GateI1 = 48, WallJ = 29;               // the gate of the cemetery, in its south wall
        public const double PlotI = 56.2, PlotJ = 10.0;                          // the fresh grave, and the path beside it where the mourners stand (PathI)
        public const double PathI = 55.0;
        public const double TowerI = 11, TowerJ = 29;                            // the middle of the front door of the church, on the +j face of the tower

        readonly List<AnnexThing> things = new List<AnnexThing>();
        AnnexGround[,] ground;
        List<AnnexWalker> walkers;
        bool built;

        public override string Id { get { return "church"; } }
        public override string Title { get { return "Church and cemetery"; } }
        public override string Blurb { get { return "A church with a bell tower, a cemetery with a fountain, a memorial garden"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 31; } }
        public override int PlaceCount { get { return 3; } }
        public override string PlaceName(int place) { return place == 0 ? "Church" : (place == 1 ? "Cemetery" : "Memorial garden"); }
        public override void PlaceCentre(int place, out double i, out double j, out double height)
        {
            if (place == 0) { i = 15; j = 16; height = 100; }
            else if (place == 1) { i = 48; j = 16; height = 40; }
            else { i = 16; j = 48; height = 40; }
        }

        public override IList<AnnexThing> Things { get { Build(); return things; } }
        public override IList<AnnexWalker> Walkers { get { if (walkers == null) walkers = MakeWalkers(); return walkers; } }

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

        // nothing is put on a road, a path, in water or inside something solid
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
                    int h = City.Hash((int)i, (int)j, 7400 + seed);
                    double a = i + (h % 5) * 0.2, b = j + ((h / 5) % 5) * 0.2;
                    if (!FreeFor(a, b, 1.2)) continue;
                    Spot(AnnexKind.Tree, a, b, 0.8, 40, kind >= 0 ? kind : (h % 3 == 0 ? 1 : 0));
                }
        }

        void Wall(double i0, double j0, double i1, double j1)
        {
            bool alongJ = j1 - j0 > i1 - i0;
            Put(AnnexKind.SiteWall, i0 - (alongJ ? 0.25 : 0), j0 - (alongJ ? 0 : 0.25), i1 + (alongJ ? 0.25 : 0), j1 + (alongJ ? 0 : 0.25), 30, alongJ ? 3 : 2, true);
        }

        void Build()
        {
            if (built) return;
            built = true;
            ground = new AnnexGround[Dim, Dim];
            Fill(0, 0, Dim, Dim, AnnexGround.Grass);
            Fill(30, 0, 31, Dim, AnnexGround.Pavement); Fill(33, 0, 34, Dim, AnnexGround.Pavement);
            Fill(0, 30, Dim, 31, AnnexGround.Pavement); Fill(0, 33, Dim, 34, AnnexGround.Pavement);
            Fill(31, 0, 33, Dim, AnnexGround.Road); Fill(0, 31, Dim, 33, AnnexGround.Road);
            Churchyard(); Cemetery(); Garden(); CarPark();
        }

        // ---------- the church and its yard (north west) ----------

        void Churchyard()
        {
            Fill(2, 2, 30, 30, AnnexGround.Lawn);
            Fill(10, 29, 12, 30, AnnexGround.Path);                                  // from the pavement to the door in the tower
            Fill(14, 24, 30, 26, AnnexGround.Path); Fill(24, 6, 26, 24, AnnexGround.Path);
            Fill(4, 24, 8, 26, AnnexGround.Path); Fill(4, 6, 6, 24, AnnexGround.Path); Fill(4, 26, 6, 30, AnnexGround.Path);
            Fill(6, 4, 26, 6, AnnexGround.Path);                                     // round the back of the church
            AnnexThing church = Put(AnnexKind.Church, 8, 6, 22, 23, 176, 0, true); church.Enter = "church:0";
            AnnexThing tower = Put(AnnexKind.BellTower, 8, 23, 14, 29, 252, 0, true); tower.Enter = "church:0";
            for (double j = 8; j < 24; j += 5) { Spot(AnnexKind.Lamp, 25.2, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 6.8, j, 0.4, 44, 0); }
            Spot(AnnexKind.Bench, 23.3, 12, 1.2, 14, 1); Spot(AnnexKind.Bench, 23.3, 18, 1.2, 14, 1); Spot(AnnexKind.Bench, 7.0, 15, 1.2, 14, 3);
            for (double j = 8; j < 22; j += 4) Spot(AnnexKind.FlowerBed, 27.5, j, 1.6, 8, (int)j);
            for (double i = 16; i < 24; i += 4) Spot(AnnexKind.FlowerBed, i, 27.4, 1.6, 8, (int)i);
            Trees(3, 3, 5, 29, 3, 1, 4);                                              // cypresses along the west edge
            Trees(26.5, 3, 29, 28, 3, 2, -1); Trees(6, 27.2, 8, 29, 2, 3, -1); Trees(16, 6.5, 24, 8, 3, 4, -1); Trees(26.5, 27, 29, 29, 2, 5, -1);
        }

        // ---------- the cemetery (north east) ----------

        void Cemetery()
        {
            Fill(35, 3, 62, 30, AnnexGround.Lawn);
            Wall(35, 3, 61, 3); Wall(35, 3, 35, 29); Wall(61, 3, 61, 29);
            Wall(35, WallJ, GateI0, WallJ); Wall(GateI1, WallJ, 61, WallJ);
            Put(AnnexKind.CemeteryGate, GateI0 - 0.4, WallJ - 0.4, GateI1 + 0.4, WallJ + 0.4, 46, 0, false);
            Fill(46, 8, 48, 29, AnnexGround.Path);                                    // the main path from the gate to the fountain
            Fill(36, 14, 61, 16, AnnexGround.Path);                                   // across
            Fill(54, 4, 56, 14, AnnexGround.Path);                                    // to the fresh grave
            Fill(44, 4, 50, 8, AnnexGround.Plaza);
            AnnexThing fountain = Put(AnnexKind.Fountain, 46, 4.6, 48, 6.6, 36, 0, true); fountain.Seed = 3;
            Put(AnnexKind.Maintenance, 52, 21.5, 59, 27, 44, 0, true);
            for (double j = 10; j < 29; j += 6) { Spot(AnnexKind.Lamp, 45.4, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 48.6, j, 0.4, 44, 0); }
            Spot(AnnexKind.Bench, 45.1, 12.4, 1.2, 14, 2); Spot(AnnexKind.Bench, 48.9, 12.4, 1.2, 14, 0); Spot(AnnexKind.Bench, 45.1, 20, 1.2, 14, 2); Spot(AnnexKind.Bench, 48.9, 26, 1.2, 14, 0);
            // cypresses along the walls, round trees at the corners
            for (double i = 36.5; i < 60.5; i += 3.2) { Spot(AnnexKind.Tree, i, 3.9, 0.8, 40, 4); }
            for (double j = 6.5; j < 28; j += 4.2) { Spot(AnnexKind.Tree, 36.0, j, 0.8, 40, 4); Spot(AnnexKind.Tree, 60.2, j, 0.8, 40, 4); }
            Spot(AnnexKind.Tree, 44.2, 5, 0.8, 40, 0); Spot(AnnexKind.Tree, 50.0, 18.4, 0.8, 40, 0);
            // the fresh grave first, then the stones where they fit
            Put(AnnexKind.Grave, PlotI, PlotJ, PlotI + 0.9, PlotJ + 1.8, GraveKind.Height(GraveKind.Fresh), GraveKind.Fresh, true);
            int placed = 0;
            double[][] blocks =
            {
                new[] { 36.4, 5.0, 1.5, 2.2, 6.0, 4.0 }, new[] { 49.6, 8.6, 1.5, 2.2, 6.0, 4.0 },
                new[] { 36.4, 17.4, 1.5, 2.2, 6.0, 5.0 }, new[] { 49.6, 17.4, 1.5, 2.2, 6.0, 5.0 }
            };
            int b = 0;
            foreach (double[] blk in blocks)
            {
                b++;
                for (int r = 0; r < (int)blk[5]; r++)
                    for (int c = 0; c < (int)blk[4]; c++)
                    {
                        double i = blk[0] + c * blk[2], j = blk[1] + r * blk[3];
                        int h = City.Hash((int)(i * 10), (int)(j * 10), 7777 + b);
                        if (h % 11 == 0) continue;                                     // an empty plot now and then
                        if (!FreeFor(i + 0.45, j + 0.9, 1.4)) continue;
                        if (i + 0.9 > 60.4 || j + 1.8 > 28.4) continue;
                        int[] shapes = { GraveKind.Rounded, GraveKind.Slab, GraveKind.Obelisk, GraveKind.Ledger, GraveKind.Cross, GraveKind.Double, GraveKind.Kerb };
                        int kind = shapes[(h / 7) % shapes.Length];                   // not the fresh one
                        Put(AnnexKind.Grave, i, j, i + 0.9, j + 1.8, GraveKind.Height(kind), kind, true);
                        placed++;
                    }
            }
            Graves = placed + 1;
        }

        /// <summary>How many graves there are.</summary>
        public int Graves { get; private set; }

        // ---------- the memorial garden (south west) ----------

        void Garden()
        {
            Fill(2, 35, 30, 62, AnnexGround.Lawn);
            Fill(4, 36, 6, 61, AnnexGround.Path); Fill(26, 36, 28, 61, AnnexGround.Path); Fill(4, 36, 28, 38, AnnexGround.Path); Fill(4, 59, 28, 61, AnnexGround.Path);
            Fill(14, 36, 16, 61, AnnexGround.Path); Fill(4, 47, 28, 49, AnnexGround.Path);
            Fill(11, 44, 19, 52, AnnexGround.Plaza);
            Put(AnnexKind.Fountain, 14.5, 47, 16.5, 49, 36, 0, true).Seed = 3;
            foreach (double i in new[] { 7.0, 11.2, 19.8, 23.5 }) { Spot(AnnexKind.Bench, i, 46.0, 1.2, 14, 1); Spot(AnnexKind.Bench, i, 50.6, 1.2, 14, 3); }
            for (double i = 7; i < 26; i += 3)
            {
                if (Math.Abs(i - 15) < 2.5) continue;
                Spot(AnnexKind.FlowerBed, i, 40.2, 1.6, 8, (int)i); Spot(AnnexKind.FlowerBed, i, 56.2, 1.6, 8, (int)i + 1);
            }
            for (double j = 40; j < 60; j += 6) { Spot(AnnexKind.Lamp, 13.4, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 16.6, j, 0.4, 44, 0); }
            Trees(7, 39, 13, 45, 3, 6, -1); Trees(17, 39, 25, 45, 3, 7, -1); Trees(7, 51, 13, 58, 3, 8, -1); Trees(17, 51, 25, 58, 3, 9, -1);
            Trees(2.5, 62, 29, 63, 3, 10, 4);
        }

        // ---------- the car park (south east) ----------

        void CarPark()
        {
            Fill(36, 37, 61, 52, AnnexGround.Asphalt);
            Fill(36, 36, 61, 37, AnnexGround.Pavement);
            for (double i = 38; i < 60; i += 7) Spot(AnnexKind.Lamp, i, 36.6, 0.4, 44, 0);
            Trees(35.5, 53.5, 61, 61, 3, 11, -1); Trees(61.5, 37, 62.5, 52, 3, 12, -1);
            Spot(AnnexKind.Bench, 44, 54.5, 1.2, 14, 3);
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
            // the churchyard: the caretaker along the east path, two visitors on the west one, people going to the door before each service
            Walk(l, Way(25, 7, 25, 25), 1, 0.45, Casting.Factory, 4101, 8, 17);
            Walk(l, Way(5, 8, 5, 25), 2, 0.4, Casting.Anybody, 4201, 9, 18);
            foreach (double h in ChurchShow.ServiceHours)
            {
                Walk(l, Way(7, 30.5, TowerI, 30.5, TowerI, TowerJ + 0.4), 5, 0.9, Casting.Anybody, 4301 + (int)h, h - 0.6, h + 0.05);
                Walk(l, Way(TowerI, TowerJ + 0.4, TowerI, 30.5, 17, 30.5), 3, 0.9, Casting.Anybody, 4401 + (int)h, h + 0.9, h + 1.4);
            }
            // the cemetery: the gardener along the cross path, visitors with flowers on the paths
            Walk(l, Way(37, 15.6, 53, 15.6), 1, 0.4, Casting.Factory, 5101, 7, 16);
            Walk(l, Way(46.5, 28.4, 46.5, 9.0), 2, 0.4, Casting.Anybody, 5201, 9, 18);
            Walk(l, Way(47.5, 28.4, 47.5, 9.0), 2, 0.35, Casting.Anybody, 5301, 10, 17);
            Walk(l, Way(38.5, 14.5, 58.5, 14.5), 2, 0.4, Casting.Anybody, 5401, 9, 18);
            Walk(l, Way(55.0, 5, 55.0, 13), 1, 0.35, Casting.Anybody, 5501, 10, 17);
            // the memorial garden
            Walk(l, Way(5, 37, 27, 37, 27, 60, 5, 60), 3, 0.45, Casting.Anybody, 6101, 8, 20);
            Walk(l, Way(15.4, 37, 15.4, 44), 1, 0.4, Casting.Anybody, 6201, 9, 19);
            Walk(l, Way(15.4, 52, 15.4, 60), 1, 0.4, Casting.Anybody, 6211, 9, 19);
            Walk(l, Way(5, 37.4, 27, 37.4), 1, 0.4, Casting.Factory, 6301, 7, 16);
            return l;
        }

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

    /// <summary>
    /// What moves on the church map, all of it a pure function of the seconds of the day: the bell, the cars on the road, and now and then a simple funeral (a hearse and a car come
    /// to the gate, six people in dark clothes walk to the fresh grave, stand a while and go back).
    /// </summary>
    static class ChurchShow
    {
        public static readonly double[] ServiceHours = { 9.0, 12.0, 18.0 };
        public const double Cycle = 2700, FuneralStart = 300, FuneralLong = 270;
        public const double FromHour = 10, ToHour = 16;                       // funerals are held in these hours
        public const int Mourners = 6;
        const double Pace = 0.8;                                              // tiles a second
        public const double RoadLaneJ = 31.5;                                 // the lane of the road along i that is next to the cemetery

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }

        /// <summary>How hard the bell swings (0 still, 1 full): before each service, and at the hour from eight to eighteen.</summary>
        public static double Bell(double seconds)
        {
            double hour = Mod(seconds, 86400) / 3600.0;
            foreach (double s in ServiceHours) if (hour >= s - 0.09 && hour < s) return Math.Min(1, (hour - (s - 0.09)) * 3600 / 8.0) * Math.Min(1, (s - hour) * 3600 / 6.0 + 0.6);
            double into = (hour - Math.Floor(hour)) * 3600;
            if (hour >= 8 && hour < 19 && into < 14) return Math.Min(1, into / 3.0) * Math.Min(1, (14 - into) / 3.0);
            return 0;
        }

        /// <summary>The angle of the bell in radians at a moment.</summary>
        public static double BellAngle(double seconds) { return Bell(seconds) * 0.55 * Math.Sin(seconds * Math.PI * 2 / 1.7); }

        /// <summary>Seconds since the funeral of this cycle began, or -1 when there is none now.</summary>
        public static double Funeral(double seconds)
        {
            double hour = Mod(seconds, 86400) / 3600.0;
            if (hour < FromHour || hour >= ToHour) return -1;
            double u = Mod(seconds, Cycle) - FuneralStart;
            return u >= 0 && u < FuneralLong ? u : -1;
        }

        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return 1 - (1 - t) * (1 - t); }
        static double EaseIn(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t; }

        /// <summary>The two cars of a funeral: 0 the hearse and 1 the car of the family. Visible only while the funeral lasts.</summary>
        public static SiteCar FuneralCar(int which, double seconds)
        {
            SiteCar c = new SiteCar();
            double u = Funeral(seconds);
            c.Axis = 0; c.Dir = -1; c.J = RoadLaneJ; c.Kind = which == 0 ? 9 : 0; c.Style = which == 0 ? 7 : 5;
            if (u < 0) return c;
            double stop = which == 0 ? 47.8 : 52.6, from = 76 + which * 3;
            c.Visible = true;
            if (u < 28) c.I = stop + (from - stop) * (1 - Ease(u / 26));
            else if (u < 232) c.I = stop;
            else c.I = stop - (stop + 8) * EaseIn((u - 232 - which * 3) / 30.0);
            if (c.I < -6.5) c.Visible = false;                                   // gone out of the map
            return c;
        }

        // the way of mourner k: from the gate along the main path, across, and up the side path to a place beside the fresh grave
        static double[][] Route(int k)
        {
            return new[] { new[] { 47.0, 30.3 }, new[] { 47.0, 15.5 }, new[] { ChurchSheet.PathI + 0.3, 15.5 }, new[] { ChurchSheet.PathI + 0.3, 13.4 - 0.8 * (Mourners - 1 - k) } };
        }

        static double Length(double[][] way)
        {
            double t = 0;
            for (int k = 1; k < way.Length; k++) t += Math.Sqrt((way[k][0] - way[k - 1][0]) * (way[k][0] - way[k - 1][0]) + (way[k][1] - way[k - 1][1]) * (way[k][1] - way[k - 1][1]));
            return t;
        }

        static double[][] Reverse(double[][] way) { double[][] r = new double[way.Length][]; for (int k = 0; k < way.Length; k++) r[k] = way[way.Length - 1 - k]; return r; }

        /// <summary>Mourner k (0 is the first, nearest the grave) at a moment of the day.</summary>
        public static Mourner Mourn(int k, double seconds)
        {
            Mourner m = new Mourner();
            m.Style = City.Hash(8800 + k, 3, 4099); m.Kind = k == 0 ? Casting.Manager : (k % 2 == 0 ? Casting.Staff : Casting.Assistant);
            double u = Funeral(seconds);
            if (u < 0) return m;
            double[][] route = Route(k);
            double len = Length(route), walkTime = len / Pace;
            double start = 34 + 1.1 * k, back = 176 + 1.1 * (Mourners - 1 - k);
            if (u < start) return m;
            if (u < start + walkTime)
            {
                m.Visible = true; m.At = AnnexShow.Along(route, (u - start) / walkTime); m.At.Moving = true; m.At.Walked = (u - start) * Pace;
            }
            else if (u < back)
            {
                m.Visible = true; m.At = AnnexShow.Along(route, 1); m.At.I = route[route.Length - 1][0]; m.At.J = route[route.Length - 1][1]; m.At.Di = 1; m.At.Dj = 0; m.At.Moving = false;
            }
            else if (u < back + walkTime)
            {
                m.Visible = true; m.At = AnnexShow.Along(Reverse(route), (u - back) / walkTime); m.At.Moving = true; m.At.Walked = (u - back) * Pace + 40;
            }
            return m;
        }

        // ---------- the cars of the road ----------

        public const int RoadCars = 3;
        static readonly int[] roadKinds = { 0, 1, 8 };

        /// <summary>A car on the road along i, in the lane next to the one the funeral uses (they never meet: all go the same way).</summary>
        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = 1;
            int lo = -5, hi = ChurchSheet.Dim + 5;
            double lap = hi - lo + 8, s = Mod(seconds * SiteShow.CarSpeed + k * 31.7, lap);
            c.I = lo + s; c.J = 32.5;
            c.Kind = roadKinds[k]; c.Style = k * 5 + 2;
            return c;
        }

        /// <summary>The cars standing in the car park (their middles).</summary>
        public static readonly double[][] Parked = { new[] { 39.0, 41.0 }, new[] { 42.0, 41.0 }, new[] { 48.0, 41.0 }, new[] { 45.0, 47.0 }, new[] { 53.0, 47.0 }, new[] { 56.5, 41.0 } };
    }
}
