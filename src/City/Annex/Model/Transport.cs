// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The map of transport (docs/rework/10, map D): in the north west the central railway station with its great arched front, clock tower, canopy and taxi rank; the platforms
    /// are below the hall (StationInterior), so no rails are seen outside. The south half is filled by the next phase. Pure logic.
    /// </summary>
    sealed partial class TransportSheet : AnnexSheet
    {
        public const int Dim = 64;
        public const double HallI0 = 3, HallI1 = 27, HallJ0 = 10, HallJ1 = 23, HallDoor = 15;
        public const double TowerI0 = 27.2, TowerI1 = 29.8, TowerJ0 = 19.6, TowerJ1 = 22.6;
        public const double CanopyI0 = 9, CanopyI1 = 21, CanopyJ1 = 25.4;
        public const double RankJ = 28.5;                                                        // the middle of the lane of the taxis
        public static readonly double[] ColumnI = { 9.3, 12.4, 17.6, 20.7 };

        readonly List<AnnexThing> things = new List<AnnexThing>();
        readonly List<string> placeName = new List<string>();
        readonly List<double[]> placeAt = new List<double[]>();
        AnnexGround[,] ground;
        List<AnnexWalker> walkers;
        bool built;

        public override string Id { get { return "transport"; } }
        public override string Title { get { return "Transport"; } }
        public override string Blurb { get { return "The central railway station with its platforms below, and a coach terminal"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 31; } }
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
                    int h = City.Hash((int)i, (int)j, 9600 + seed);
                    double a = i + (h % 5) * 0.2, b = j + ((h / 5) % 5) * 0.2;
                    if (FreeFor(a, b)) Spot(AnnexKind.Tree, a, b, 0.8, 40, h % 3 == 0 ? 1 : 0);
                }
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
            StationSquare();
            BuildMore();
        }

        // the south half
        void BuildMore() { CoachTerminal(); }

        void StationSquare()
        {
            Fill(1, 23, 30, 31, AnnexGround.Pavement);                                  // the square in front of the station
            Fill(0, 28, 31, 29, AnnexGround.Asphalt); Fill(33, 28, Dim, 29, AnnexGround.Asphalt);       // the lane of the taxis, right across the map and over the road


            AnnexThing hall = Put(AnnexKind.StationHouse, HallI0, HallJ0, HallI1, HallJ1, 150, 0, true); hall.Enter = "station:0";
            Put(AnnexKind.StationTower, TowerI0, TowerJ0, TowerI1, TowerJ1, 214, 0, true);
            Put(AnnexKind.StationCanopy, CanopyI0, HallJ1, CanopyI1, CanopyJ1, 34, 0, false);
            foreach (double i in ColumnI) Put(AnnexKind.CanopyPost, i - 0.1, CanopyJ1 - 0.3, i + 0.1, CanopyJ1 - 0.1, 30, 0, true);
            Put(AnnexKind.TaxiSign, 17.4, 27.25, 17.8, 27.65, 34, 0, true);
            foreach (double i in new[] { 2.2, 6.4, 23.6, 29.0 }) Spot(AnnexKind.Lamp, i, 27.4, 0.4, 44, 0);
            foreach (double i in new[] { 4.4, 24.8 }) Spot(AnnexKind.Bench, i, 25.2, 1.2, 14, 3);
            foreach (double i in new[] { 2.4, 6.6, 22.8, 26.6 }) Spot(AnnexKind.FlowerBed, i, 23.9, 1.4, 8, (int)i);

            // the garden beside the station and the park across the road to the north
            Fill(2, 2, 30, 9, AnnexGround.Lawn);
            Trees(3, 3, 28, 8, 4, 1);
            Fill(34, 2, 62, 27, AnnexGround.Lawn);
            Fill(47, 2, 49, 28, AnnexGround.Path); Fill(34, 14, 62, 16, AnnexGround.Path);
            Spot(AnnexKind.Fountain, 48, 15, 3.0, 20, 0);
            foreach (double i in new[] { 42.0, 54.0 }) { Spot(AnnexKind.Bench, i, 13.4, 1.2, 14, 3); Spot(AnnexKind.Bench, i, 16.8, 1.2, 14, 3); }
            foreach (double i in new[] { 36.0, 45.0, 51.0, 60.0 }) Spot(AnnexKind.Lamp, i, 13.6, 0.4, 44, 0);
            Trees(36, 4, 60, 25, 4, 2);
            Place("Central Station", 15, 20, 168);
            Place("Station park", 48, 15, 40);
        }

        public override bool LaneBeyond(int i, int j) { return (j == (int)RankJ || j == (int)CoachShow.LaneJ) && (i < 0 || i >= Dim); }

        public override AnnexGround GroundAt(int i, int j)
        {
            Build();
            if (i < 0 || j < 0 || i >= Dim || j >= Dim)
            {
                double ci = i + 0.5, cj = j + 0.5;
                if (LaneBeyond(i, j)) return AnnexGround.Asphalt;
                return OnRoad(ci, cj) ? AnnexGround.Road : AnnexGround.Grass;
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
            Walk(l, Way(2, 26.4, 29, 26.4), 4, 0.6, Casting.Anybody, 9601, 6, 23);                  // across the square
            Walk(l, Way(2, 29.6, 29.5, 29.6), 3, 0.7, Casting.Anybody, 9611, 6, 23);                // the pavement by the road
            Walk(l, Way(35, 14.6, 61, 14.6), 3, 0.35, Casting.Anybody, 9621, 8, 20);               // the park
            Walk(l, Way(47.4, 3, 47.4, 12.4), 2, 0.3, Casting.Anybody, 9631, 8, 20);
            Walk(l, Way(23.4, 25.9, 27.6, 25.9), 1, 0.25, Casting.Guard, 9641, 5, 24);             // a guard by the tower
            Walk(l, Way(3, 34.2, 28.5, 34.2), 4, 0.6, Casting.Anybody, 9651, 0, 24);               // the street side of the terminal
            Walk(l, Way(36, 43.8, 61, 43.8), 3, 0.55, Casting.Anybody, 9661, 6, 23);               // to the minibuses and taxis
            Walk(l, Way(52, 44.4, 58, 44.4), 1, 0.3, Casting.Mechanic, 9671, 6, 22);               // at the depot
            return l;
        }

        /// <summary>True when somebody may stand at (i, j): on the map, not on a road, not inside something solid.</summary>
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
    /// What moves on the map of transport, all of it a pure function of the seconds of the day: the road cars, the queue of taxis before the station (they move up one place at a
    /// time and the first one drives off with a passenger), and the travellers who go in and out of the doors.
    /// </summary>
    static class TransportShow
    {
        public const int RoadCars = 3;
        static readonly int[] roadKinds = { 0, 5, 8 };
        public const double Period = 18, Move = 7;                   // a taxi leaves every Period seconds; the queue moves during the first Move seconds
        public static readonly double[] Slot = { 15.0, 11.0, 7.0 };   // the first place (by the door), the second, the third
        public const double From = -9, To = TransportSheet.Dim + 9;
        public const int Taxi = 3;                                    // the kind of car

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static double Ease(double u) { u = u < 0 ? 0 : (u > 1 ? 1 : u); return u * u * (3 - 2 * u); }

        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = 1;
            double lap = TransportSheet.Dim + 18, s = Mod(seconds * SiteShow.CarSpeed + k * 29.3, lap);
            c.I = -5 + s; c.J = 32.5;
            c.Kind = roadKinds[k]; c.Style = k * 5 + 3;
            return c;
        }

        /// <summary>
        /// Taxi number n at a time: it drives up to the third place during period n, moves up at the start of the next two periods and drives off at the start of period n + 3.
        /// </summary>
        public static SiteCar Cab(long n, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Axis = 0; c.Dir = 1; c.Kind = Taxi; c.J = TransportSheet.RankJ;
            c.Style = (int)(((n % 5) + 5) % 5);
            double age = seconds - n * Period;
            if (age < 0 || age >= 3 * Period + Move) return c;
            c.Visible = true;
            int stage = (int)(age / Period);
            double u = Ease((age - stage * Period) / Move);
            if (stage == 0) c.I = From + (Slot[2] - From) * u;
            else if (stage == 1) c.I = Slot[2] + (Slot[1] - Slot[2]) * u;
            else if (stage == 2) c.I = Slot[1] + (Slot[0] - Slot[1]) * u;
            else c.I = Slot[0] + (To - Slot[0]) * u * u;                // pulls away, faster and faster
            return c;
        }

        public static long FirstCab(double seconds) { return (long)Math.Floor(seconds / Period) - 3; }

        /// <summary>
        /// The passenger of the first taxi: out of the doors and down to it once it stands in the first place. False when nobody is to be seen.
        /// </summary>
        public static bool Passenger(long n, double seconds, out double i, out double j)
        {
            i = TransportSheet.HallDoor + 0.4; j = TransportSheet.HallJ1 + 0.1;
            double age = seconds - n * Period - 2 * Period - Move;
            double hour = Mod(seconds, 86400) / 3600.0;
            if (!StationShow.Running(hour) || age < 0) return false;
            double way = (TransportSheet.RankJ - 0.55) - j, takes = way / 0.75;
            if (age >= takes) return false;                            // got in
            j += age * 0.75;
            return true;
        }

        // ---------- the travellers at the doors ----------

        public const int Goers = 10;
        const double Pace = 0.8;

        /// <summary>
        /// Traveller k: from the doors to the end of the square or the other way round, then gone for a while. <paramref name="di"/>/<paramref name="dj"/> say which way they walk.
        /// </summary>
        public static bool Goer(int k, double seconds, out double i, out double j, out double di, out double dj, out double walked, out int style)
        {
            i = j = di = dj = walked = 0; style = 0;
            double hour = Mod(seconds, 86400) / 3600.0;
            if (!StationShow.Running(hour)) return false;
            bool west = k % 2 == 0, leaving = (k / 2) % 2 == 0;
            double lane = 25.9 + (k % 5) * 0.22;
            double doorI = TransportSheet.HallDoor - 1.4 + (k % 4) * 0.55;
            double[][] way = { new[] { doorI, TransportSheet.HallJ1 + 0.1 }, new[] { doorI, lane }, new[] { west ? 1.2 : 29.4, lane } };
            double first = way[1][1] - way[0][1], second = Math.Abs(way[2][0] - way[1][0]), total = first + second;
            double cycle = total / Pace + 7 + (k % 3) * 5;
            double t = Mod(seconds + k * 9.7, cycle);
            long round = (long)Math.Floor((seconds + k * 9.7) / cycle);
            style = City.Hash(k, (int)(((round % 1000) + 1000) % 1000), 9650);
            double along = t * Pace;
            if (along >= total) return false;
            walked = along;
            if (!leaving) along = total - along;                       // towards the doors
            if (along < first) { i = doorI; j = way[0][1] + along; dj = leaving ? 1 : -1; }
            else { double rest = along - first; i = doorI + (west ? -rest : rest); j = lane; di = (west ? -1 : 1) * (leaving ? 1 : -1); }
            return true;
        }
    }
}
