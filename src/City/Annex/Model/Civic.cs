// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The map of the public buildings (docs/rework/10, map B): the museum on its square with a garden of sculptures, a café terrace and a park with a pond. The hospital comes
    /// to the east half in the next phase (the lawn there is its site). Pure logic; the ground is a grid, the things are boxes. All the art is made up and drawn in code.
    /// </summary>
    sealed class CivicSheet : AnnexSheet
    {
        public const int Dim = 96;
        public const double MuseumI0 = 8, MuseumI1 = 36, MuseumJ0 = 6, MuseumJ1 = 24;
        public const double DoorI = 22.0;                                         // the middle of the museum's way in, on its +j face
        public const double WalkI0 = 20.0, WalkI1 = 24.0;                         // the paved walk from the square to the street
        public const double CurbJ = 46.4;                                         // the pavement edge where the bus stops

        readonly List<AnnexThing> things = new List<AnnexThing>();
        AnnexGround[,] ground;
        List<AnnexWalker> walkers;
        bool built;

        public override string Id { get { return "civic"; } }
        public override string Title { get { return "Museum district"; } }
        public override string Blurb { get { return "A museum with a square, a sculpture garden and a park with a pond"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 47; } }
        public override int PlaceCount { get { return 3; } }
        public override string PlaceName(int place) { return place == 0 ? "Museum" : (place == 1 ? "Sculpture garden" : "Park"); }
        public override void PlaceCentre(int place, out double i, out double j, out double height)
        {
            if (place == 0) { i = 12; j = 24; height = 60; }
            else if (place == 1) { i = 41; j = 17; height = 60; }
            else { i = 23; j = 73; height = 40; }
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
            bool solid = kind == AnnexKind.Tree || kind == AnnexKind.FlowerBed || kind == AnnexKind.Bench || kind == AnnexKind.Cafe || kind == AnnexKind.Sculpture;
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
                    int h = City.Hash((int)i, (int)j, 9100 + seed);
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
            Museum(); SculptureGarden(); Park(); HospitalSite();
        }

        // ---------- the museum and its square (north west) ----------

        void Museum()
        {
            Fill(2, 2, 46, 46, AnnexGround.Lawn);
            Fill(8, 24, 37, 34, AnnexGround.Plaza);                                  // the square before the steps
            Fill((int)WalkI0, 34, (int)WalkI1, 46, AnnexGround.Plaza);               // the walk down to the street
            Fill(4, 6, 6, 40, AnnexGround.Path); Fill(4, 38, 46, 40, AnnexGround.Path);
            Fill(6, 28, 8, 29, AnnexGround.Path); Fill(37, 28, 38, 29, AnnexGround.Path);
            AnnexThing museum = Put(AnnexKind.Museum, MuseumI0, MuseumJ0, MuseumI1, MuseumJ1, 150, 0, true); museum.Enter = "museum:0";
            Put(AnnexKind.Fountain, 12.5, 27.5, 14.5, 29.5, 36, 3, true); Put(AnnexKind.Fountain, 27.5, 27.5, 29.5, 29.5, 36, 3, true);
            for (double i = 10; i < 36; i += 6) { if (Math.Abs(i - DoorI) < 3) continue; Spot(AnnexKind.Lamp, i, 33.4, 0.4, 44, 0); }
            for (double j = 36; j < 45; j += 4) { Spot(AnnexKind.Lamp, 19.3, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 24.7, j, 0.4, 44, 0); }
            foreach (double i in new[] { 10.0, 17.0, 27.0 }) Spot(AnnexKind.Bench, i, 32.4, 1.2, 14, 0);
            foreach (double j in new[] { 37.2, 41.5 }) { Spot(AnnexKind.Bench, 18.0, j, 1.2, 14, 3); Spot(AnnexKind.Bench, 26.0, j, 1.2, 14, 1); }
            // the café terrace beside the square: tables with sunshades
            for (int k = 0; k < 4; k++) Spot(AnnexKind.Cafe, 32.4 + (k % 2) * 2.8, 29.4 + (k / 2) * 3.0, 1.4, 20, k);
            for (double i = 9; i < 20; i += 3.4) { Spot(AnnexKind.FlowerBed, i, 35.2, 1.6, 8, (int)i); }
            for (double i = 27; i < 37; i += 3.4) { Spot(AnnexKind.FlowerBed, i, 35.2, 1.6, 8, (int)i + 1); }
            Trees(3, 3, 7, 36, 4, 1, -1); Trees(8, 2.4, 36, 4.4, 4, 2, 0); Trees(26, 38.5, 44, 45, 4, 3, -1); Trees(8, 42, 17, 45, 3, 4, -1);
        }

        // ---------- the garden of sculptures (east of the museum) ----------

        void SculptureGarden()
        {
            Fill(38, 3, 46, 36, AnnexGround.Lawn);
            Fill(41, 3, 43, 36, AnnexGround.Path); Fill(38, 36, 46, 38, AnnexGround.Path);
            Fill(37, 12, 41, 14, AnnexGround.Path); Fill(37, 24, 41, 26, AnnexGround.Path);
            double[][] at = { new[] { 39.6, 8.0 }, new[] { 44.4, 11.0 }, new[] { 39.6, 17.5 }, new[] { 44.4, 20.5 }, new[] { 39.6, 29.0 }, new[] { 44.4, 30.5 } };
            for (int k = 0; k < at.Length; k++)
            {
                Fill((int)Math.Floor(at[k][0] - 0.6), (int)Math.Floor(at[k][1] - 0.6), (int)Math.Floor(at[k][0] + 0.6) + 1, (int)Math.Floor(at[k][1] + 0.6) + 1, AnnexGround.Plaza);
                Spot(AnnexKind.Sculpture, at[k][0], at[k][1], 1.4, 46, k);
            }
            for (double j = 6; j < 34; j += 7) { Spot(AnnexKind.Lamp, 40.4, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 43.6, j + 3.5, 0.4, 44, 0); }
            Spot(AnnexKind.Bench, 40.4, 14.9, 1.2, 14, 2); Spot(AnnexKind.Bench, 43.6, 22.9, 1.2, 14, 0);
            Spot(AnnexKind.FlowerBed, 39.2, 24.0, 1.6, 8, 3); Spot(AnnexKind.FlowerBed, 44.6, 27.0, 1.6, 8, 4);
            Trees(38.5, 4.2, 45.5, 5.2, 3, 5, -1); Trees(38.5, 33.5, 45.5, 35, 3, 6, -1);
        }

        // ---------- the park with its pond (south west) ----------

        void Park()
        {
            Fill(2, 52, 46, 94, AnnexGround.Lawn);
            Fill(4, 54, 6, 92, AnnexGround.Path); Fill(42, 54, 44, 92, AnnexGround.Path); Fill(4, 54, 44, 56, AnnexGround.Path); Fill(4, 90, 44, 92, AnnexGround.Path);
            Fill(22, 54, 24, 92, AnnexGround.Path); Fill(4, 72, 44, 74, AnnexGround.Path);
            Fill(10, 60, 36, 70, AnnexGround.Water);                                  // the pond, with a deck on its near side
            Fill(14, 70, 32, 72, AnnexGround.Deck); Fill(22, 58, 24, 72, AnnexGround.Deck);                        // a causeway across the pond
            Fill(8, 58, 38, 60, AnnexGround.Path); Fill(8, 58, 10, 71, AnnexGround.Path); Fill(36, 58, 38, 71, AnnexGround.Path);
            Fill(12, 79, 18, 85, AnnexGround.Plaza); Put(AnnexKind.Fountain, 14.0, 81.0, 16.0, 83.0, 36, 3, true);
            for (double j = 58; j < 90; j += 8) { Spot(AnnexKind.Lamp, 21.4, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 24.6, j + 4, 0.4, 44, 0); }
            foreach (double i in new[] { 12.0, 17.0, 29.0, 34.0 }) Spot(AnnexKind.Bench, i, 73.0 + 1.6, 1.2, 14, 1);
            foreach (double i in new[] { 12.0, 18.0, 28.0, 34.0 }) Spot(AnnexKind.Bench, i, 57.2, 1.2, 14, 3);
            for (double i = 8; i < 42; i += 3.6) { if (Math.Abs(i - 23) < 2.5) continue; Spot(AnnexKind.FlowerBed, i, 76.5, 1.6, 8, (int)i); }
            Trees(7, 57, 40, 58, 5, 20, -1); Trees(7, 76, 20, 89, 4, 21, -1); Trees(25, 76, 41, 89, 4, 22, -1); Trees(7, 62, 9, 71, 3, 23, -1); Trees(39, 62, 41, 71, 3, 24, -1);
        }

        // ---------- the site kept free for the hospital (east half) ----------

        void HospitalSite()
        {
            Fill(52, 2, 94, 46, AnnexGround.Lawn); Fill(52, 50, 94, 94, AnnexGround.Lawn);
            Trees(53, 3, 93, 45, 6, 30, -1); Trees(53, 51, 93, 93, 6, 31, -1);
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
            // the square: visitors going to the door and coming out, strollers on the walk, a gardener among the beds
            Walk(l, Way(WalkI0 + 0.7, 45.2, WalkI0 + 0.7, 25.2), 3, 0.7, Casting.Anybody, 7101, 9, 17.6);
            Walk(l, Way(WalkI1 - 0.7, 25.2, WalkI1 - 0.7, 45.2), 3, 0.7, Casting.Anybody, 7111, 9, 17.6);
            Walk(l, Way(10, 31.0, 34, 31.0), 3, 0.45, Casting.Anybody, 7201, 9, 18);
            Walk(l, Way(9.5, 38.6, 36.5, 38.6), 1, 0.4, Casting.Factory, 7301, 7, 16);
            Walk(l, Way(5, 8, 5, 38.5), 2, 0.4, Casting.Anybody, 7401, 9, 19);
            // the garden of sculptures: people who walk from one work to the next
            Walk(l, Way(42, 5, 42, 35), 4, 0.35, Casting.Anybody, 7501, 9, 18);
            Walk(l, Way(39.4, 37.0, 45.0, 37.0), 1, 0.4, Casting.Anybody, 7511, 9, 18);
            // the park: round the pond, along the paths
            Walk(l, Way(9, 59, 37, 59, 37, 71.2, 9, 71.2), 4, 0.5, Casting.Anybody, 7601, 8, 20);
            Walk(l, Way(23, 55, 23, 91), 3, 0.45, Casting.Anybody, 7701, 8, 20);
            Walk(l, Way(5, 73, 43, 73), 2, 0.5, Casting.Anybody, 7801, 8, 20);
            Walk(l, Way(5, 55, 43, 55, 43, 91, 5, 91), 2, 0.55, Casting.Anybody, 7901, 7, 21);
            Walk(l, Way(23.2, 56.0, 23.2, 61.0), 1, 0.4, Casting.Factory, 8001, 7, 16);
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

    /// <summary>One of the children of a school visit: where they are, whether they can be seen, who they look like.</summary>
    struct Excursionist
    {
        public AnnexMover At;
        public bool Visible;
        public int Style, Kind;
    }

    /// <summary>
    /// What moves on the map of the museum, all of it a pure function of the seconds of the day: the cars on the road, and the school bus that now and then stops at the walk to the museum
    /// (a teacher and six children get out, walk up to the door and go in; later they come out and the bus takes them away). The museum is shut at night, so there are none then.
    /// </summary>
    static class CivicShow
    {
        public const double Cycle = 1800, Start = 200, Long = 520;
        public const double FromHour = 9.6, ToHour = 15.6;
        public const int Pupils = 7;                                          // the teacher is number 0
        const double Pace = 0.85;
        public const double LaneJ = 47.5;                                     // the lane next to the museum's walk (the road along i; heading towards -i)
        public const double StopI = 25.8;

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static double Ease(double t) { t = Math.Max(0, Math.Min(1, t)); return 1 - (1 - t) * (1 - t); }
        static double EaseIn(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t; }

        /// <summary>Seconds since the visit of this cycle began, or -1 when there is none now.</summary>
        public static double Visit(double seconds)
        {
            double hour = Mod(seconds, 86400) / 3600.0;
            if (hour < FromHour || hour >= ToHour) return -1;
            double u = Mod(seconds, Cycle) - Start;
            return u >= 0 && u < Long ? u : -1;
        }

        /// <summary>The school bus: arrives, stands, leaves.</summary>
        public static SiteCar Bus(double seconds)
        {
            SiteCar c = new SiteCar();
            double u = Visit(seconds);
            c.Axis = 0; c.Dir = -1; c.J = LaneJ; c.Kind = 5; c.Style = 3;
            if (u < 0) return c;
            double from = CivicSheet.Dim + 8;
            c.Visible = true;
            if (u < 26) c.I = StopI + (from - StopI) * (1 - Ease(u / 24));
            else if (u < 430) c.I = StopI;
            else c.I = StopI - (StopI + 10) * EaseIn((u - 430) / 36.0);
            if (c.I < -9) c.Visible = false;
            return c;
        }

        // the way of pupil k (0 is the teacher): from the bus door up the walk to the door of the museum
        static double[][] Route(int k)
        {
            double side = (k % 2 == 0 ? -0.55 : 0.55) * (0.7 + (k % 3) * 0.2);
            return new[] { new[] { StopI - 1.0 + k * 0.1, 46.2 }, new[] { CivicSheet.DoorI + side, 44.0 }, new[] { CivicSheet.DoorI + side, CivicSheet.MuseumJ1 + 0.4 } };
        }

        static double Length(double[][] way)
        {
            double t = 0;
            for (int k = 1; k < way.Length; k++) t += Math.Sqrt((way[k][0] - way[k - 1][0]) * (way[k][0] - way[k - 1][0]) + (way[k][1] - way[k - 1][1]) * (way[k][1] - way[k - 1][1]));
            return t;
        }

        static double[][] Reverse(double[][] way) { double[][] r = new double[way.Length][]; for (int k = 0; k < way.Length; k++) r[k] = way[way.Length - 1 - k]; return r; }

        /// <summary>Pupil k (0 is the teacher) at a moment of the day: out of sight while in the bus or inside the museum.</summary>
        public static Excursionist Pupil(int k, double seconds)
        {
            Excursionist m = new Excursionist();
            m.Style = City.Hash(9300 + k, 5, 4099); m.Kind = k == 0 ? Casting.Manager : Casting.Kid;
            double u = Visit(seconds);
            if (u < 0) return m;
            double[][] route = Route(k);
            double len = Length(route), walk = len / Pace;
            double out0 = 34 + k * 1.2, back = 292 + k * 1.2;
            if (u >= out0 && u < out0 + walk) { m.Visible = true; m.At = AnnexShow.Along(route, (u - out0) / walk); m.At.Moving = true; m.At.Walked = (u - out0) * Pace; }
            else if (u >= back && u < back + walk) { m.Visible = true; m.At = AnnexShow.Along(Reverse(route), (u - back) / walk); m.At.Moving = true; m.At.Walked = (u - back) * Pace + 30; }
            return m;
        }

        public const int RoadCars = 3;
        static readonly int[] roadKinds = { 0, 4, 1 };

        /// <summary>A car on the road along i, in the lane next to the one the bus uses (they never meet: the bus stands in its own lane and the road is two lanes wide).</summary>
        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = 1;
            int lo = -5, hi = CivicSheet.Dim + 5;
            double lap = hi - lo + 8, s = Mod(seconds * SiteShow.CarSpeed + k * 41.3, lap);
            c.I = lo + s; c.J = 48.5;
            c.Kind = roadKinds[k]; c.Style = k * 5 + 4;
            return c;
        }
    }
}
