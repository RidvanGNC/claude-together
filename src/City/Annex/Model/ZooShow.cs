// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Everything that moves in the zoo, as pure functions of the seconds of the day: the animals in their habitats, the keepers at feeding time and in the morning, the little
    // train and the visitors on the paths.

    /// <summary>One piece of an animal's round: from one place to another (the same when it stays), between two moments of the cycle.</summary>
    struct ZooLeg
    {
        public double T0, T1, I0, J0, I1, J1;
        public AnimalPose Pose;                          // what it does while it stays (Walk while it goes)
        public double Di, Dj;                            // the way it looks
        public double Walked;                            // tiles gone in the cycle before this piece
    }

    /// <summary>One animal of the zoo: who it is, where it may go and its round.</summary>
    sealed class ZooAnimal
    {
        public Habitat Home;
        public AnimalLook Look;
        public double Radius;                            // how much room it takes round its middle (tiles)
        public double MinI, MaxI, MinJ, MaxJ;            // where its middle may be: a strip of its own, so that no two ever touch
        public double FeedI, FeedJ, Speed;
        public readonly List<ZooLeg> Legs = new List<ZooLeg>();
    }

    struct ZooBeast
    {
        public double I, J, Di, Dj, Walked;
        public AnimalPose Pose;
        public bool Moving, InWater;
    }

    /// <summary>Somebody of the zoo at a moment.</summary>
    struct ZooPerson
    {
        public double I, J, Di, Dj, Walked;
        public bool Shown, Moving;
        public int Doing;                                // 0 nothing special, 1 carries a bucket, 2 throws food, 3 rakes, 4 watches, 5 cheers
        public int Style, Sort;
    }

    static class ZooShow
    {
        public const double Cycle = 900, FeedLong = 120;          // the round of the animals, and how long they eat when fed (seconds)
        public const double Wake = 6 * 3600, Sleep = 20 * 3600;
        public const double Open = 9 * 3600, Close = 18 * 3600;
        public const double BackBand = 3.0;                       // the strip at the back of a habitat with trees and rocks, where no animal goes

        static double Mod(double a, double b) { double r = a % b; return r < 0 ? r + b : r; }

        static double DayClock(double seconds) { return Mod(seconds, 86400); }

        // the clock of the animals stands still at night; the day is a whole number of rounds, so morning goes on where evening stopped
        static double AnimalClock(double seconds, out bool awake)
        {
            double t = DayClock(seconds);
            awake = t >= Wake && t < Sleep;
            return awake ? t - Wake : 0;
        }

        /// <summary>Where the habitat is in its round: 0 when its feeding begins.</summary>
        public static double Phase(Habitat h, double seconds)
        {
            bool awake;
            return Mod(AnimalClock(seconds, out awake) - h.FeedAt, Cycle);
        }

        public static bool Feeding(Habitat h, double seconds)
        {
            bool awake;
            AnimalClock(seconds, out awake);
            return awake && Phase(h, seconds) < FeedLong;
        }

        // ---------- the animals ----------

        static List<ZooAnimal> animals;

        public static IList<ZooAnimal> Animals
        {
            get
            {
                if (animals == null) animals = MakeAnimals();
                return animals;
            }
        }

        /// <summary>How much room an animal takes round its middle, in tiles.</summary>
        public static double RadiusOf(AnimalLook look)
        {
            AnimalSpec s = look.Spec;
            double px = s.Length / 2 + s.Chest * 0.8 + s.Head * 0.6;
            if (s.Class == AnimalBodyClass.Crawler) px = s.Length * 1.15;
            if (s.Class == AnimalBodyClass.Penguin) px = 4.5;
            return px * look.Size / 24.0;
        }

        static double SpeedOf(AnimalKind kind)
        {
            switch (kind)
            {
                case AnimalKind.Elephant: return 0.45;
                case AnimalKind.Giraffe: return 0.5;
                case AnimalKind.Lion: return 0.5;
                case AnimalKind.Zebra: return 0.6;
                case AnimalKind.Hippo: return 0.3;
                case AnimalKind.Monkey: return 0.8;
                case AnimalKind.Penguin: return 0.3;
                case AnimalKind.Flamingo: return 0.25;
                case AnimalKind.Crocodile: return 0.18;
                case AnimalKind.Tiger: return 0.55;
                case AnimalKind.Bear: return 0.38;
                case AnimalKind.Camel: return 0.4;
                case AnimalKind.Deer: return 0.55;
                default: return 0.07;                 // the tortoise
            }
        }

        static List<ZooAnimal> MakeAnimals()
        {
            List<ZooAnimal> list = new List<ZooAnimal>();
            foreach (Habitat h in ZooSheet.Habitats)
            {
                // a moat takes the last tile of the two near sides
                double edge = h.Front == ZooBarrier.Moat ? 1.15 : 0.2;
                double i0 = h.I0 + 0.2, i1 = h.I1 - edge, j0 = h.J0 + BackBand, j1 = h.J1 - edge;
                List<AnimalLook> looks = new List<AnimalLook>();
                double all = 0;
                for (int k = 0; k < h.Kinds.Length; k++)
                {
                    AnimalKind kind = h.Kinds[k];
                    int same = 0;
                    for (int n = 0; n < k; n++) if (h.Kinds[n] == kind) same++;
                    bool male = same == 0, young = same >= 2 && same % 2 == 0 && kind != AnimalKind.Penguin && kind != AnimalKind.Flamingo;
                    looks.Add(AnimalLook.Of(kind, h.Number * 5 + k * 3 + 1, male, young));
                    all += RadiusOf(AnimalLook.Of(kind, 1, true, false));
                }
                double at = i0;
                for (int k = 0; k < looks.Count; k++)
                {
                    ZooAnimal a = new ZooAnimal();
                    a.Home = h; a.Look = looks[k]; a.Radius = RadiusOf(looks[k]); a.Speed = SpeedOf(looks[k].Kind);
                    double wide = (i1 - i0) * RadiusOf(AnimalLook.Of(looks[k].Kind, 1, true, false)) / all;
                    a.MinI = at + a.Radius; a.MaxI = Math.Max(a.MinI, at + wide - a.Radius);
                    at += wide;
                    a.MinJ = j0 + a.Radius; a.MaxJ = j1 - a.Radius;
                    // who does not swim stays on the near side of the water
                    if (h.HasPool && !MayEnter(h, looks[k].Kind)) a.MinJ = Math.Max(a.MinJ, h.PoolJ1 + a.Radius * 0.7);
                    a.FeedI = (a.MinI + a.MaxI) / 2;
                    a.FeedJ = Math.Min(a.MaxJ, Math.Max(a.MinJ, h.FeedJ));
                    Round(a, list.Count);
                    list.Add(a);
                }
            }
            return list;
        }

        /// <summary>Whether a kind goes into the water of its habitat: flamingos wade, the swimmers swim.</summary>
        public static bool MayEnter(Habitat h, AnimalKind kind)
        {
            if (!h.HasPool) return false;
            if (h.Shallow) return kind == AnimalKind.Flamingo;
            return AnimalSpec.Of(kind).CanSwim;
        }

        // makes the round of an animal: it eats where the food is put, then goes about its strip, and is back when the round ends
        static void Round(ZooAnimal a, int number)
        {
            Habitat h = a.Home;
            Dice d = new Dice(number * 17 + 3, 811);
            double t = 0, walked = 0, i = a.FeedI, j = a.FeedJ, di = 0, dj = -1;
            Add(a, ref t, ref walked, i, j, i, j, FeedLong, AnimalPose.Eat, 0, 1);
            di = 0; dj = 1;
            bool swims = h.HasPool && !h.Shallow && AnimalSpec.Of(a.Look.Kind).CanSwim;
            for (int tries = 0; tries < 60; tries++)
            {
                int what = d.Next(100);
                double ni = a.MinI + (a.MaxI - a.MinI) * d.Next(101) / 100.0, nj = a.MinJ + (a.MaxJ - a.MinJ) * d.Next(101) / 100.0;
                AnimalPose pose = what < 30 ? AnimalPose.Stand : what < 55 ? AnimalPose.Eat : what < 72 ? AnimalPose.Sit : what < 84 ? AnimalPose.Sleep : AnimalPose.Drink;
                if (swims && d.Next(100) < 40)
                {
                    nj = h.PoolJ0 + a.Radius * 0.5 + Math.Max(0, h.PoolJ1 - h.PoolJ0 - a.Radius) * d.Next(101) / 100.0;
                    nj = Math.Min(a.MaxJ, Math.Max(a.MinJ, nj));
                    pose = AnimalPose.Swim;
                }
                double face = 0, faceJ = 1;
                if (pose == AnimalPose.Drink)
                {
                    // at the edge of the water, looking over it; without water it grazes instead
                    if (h.HasPool && !h.InPool(ni, a.MinJ + 0.01) && !swims && !MayEnter(h, a.Look.Kind)) { nj = a.MinJ; face = 0; faceJ = -1; }
                    else if (!h.HasPool) pose = AnimalPose.Eat;
                }
                if (h.InPool(ni, nj) && !h.Shallow) pose = AnimalPose.Swim;
                else if (pose == AnimalPose.Swim) pose = AnimalPose.Stand;
                double stay = 20 + d.Next(71);
                double go = Distance(i, j, ni, nj) / a.Speed, back = Distance(ni, nj, a.FeedI, a.FeedJ) / a.Speed;
                if (t + go + stay + back > Cycle) continue;
                if (go > 0.01)
                {
                    di = ni - i; dj = nj - j;
                    Add(a, ref t, ref walked, i, j, ni, nj, go, AnimalPose.Walk, di, dj);
                    i = ni; j = nj;
                }
                if (pose != AnimalPose.Drink) { face = di; faceJ = dj; }
                Add(a, ref t, ref walked, i, j, i, j, stay, pose, face, faceJ);
            }
            double home = Distance(i, j, a.FeedI, a.FeedJ) / a.Speed;
            double rest = Cycle - t - home;
            if (rest > 0) Add(a, ref t, ref walked, i, j, i, j, rest, h.InPool(i, j) && !h.Shallow ? AnimalPose.Swim : AnimalPose.Stand, di, dj);
            if (home > 0.001) Add(a, ref t, ref walked, i, j, a.FeedI, a.FeedJ, home, AnimalPose.Walk, a.FeedI - i, a.FeedJ - j);
        }

        static void Add(ZooAnimal a, ref double t, ref double walked, double i0, double j0, double i1, double j1, double lasts, AnimalPose pose, double di, double dj)
        {
            ZooLeg l = new ZooLeg();
            l.T0 = t; l.T1 = t + lasts; l.I0 = i0; l.J0 = j0; l.I1 = i1; l.J1 = j1; l.Pose = pose; l.Di = di; l.Dj = dj; l.Walked = walked;
            a.Legs.Add(l);
            t += lasts;
            walked += Distance(i0, j0, i1, j1);
        }

        static double Distance(double i0, double j0, double i1, double j1) { return Math.Sqrt((i1 - i0) * (i1 - i0) + (j1 - j0) * (j1 - j0)); }

        public static ZooBeast At(ZooAnimal a, double seconds)
        {
            bool awake;
            double phase = Mod(AnimalClock(seconds, out awake) - a.Home.FeedAt, Cycle);
            ZooLeg l = a.Legs[a.Legs.Count - 1];
            foreach (ZooLeg k in a.Legs) if (phase < k.T1) { l = k; break; }
            double f = l.T1 > l.T0 ? Math.Max(0, Math.Min(1, (phase - l.T0) / (l.T1 - l.T0))) : 0;
            ZooBeast b = new ZooBeast();
            b.I = l.I0 + (l.I1 - l.I0) * f; b.J = l.J0 + (l.J1 - l.J0) * f;
            b.Di = l.Di; b.Dj = l.Dj;
            if (b.Di == 0 && b.Dj == 0) b.Dj = 1;
            b.InWater = a.Home.InPool(b.I, b.J);
            bool deep = b.InWater && !a.Home.Shallow;
            if (!awake) { b.Pose = deep ? AnimalPose.Swim : AnimalPose.Sleep; return b; }
            b.Moving = l.Pose == AnimalPose.Walk;
            b.Walked = l.Walked + Distance(l.I0, l.J0, b.I, b.J);
            b.Pose = deep ? AnimalPose.Swim : l.Pose;
            return b;
        }

        // ---------- the keepers ----------

        public const double KeeperWalk = 30;                       // seconds from the hut to the feeding place

        /// <summary>The keeper of a habitat at feeding time: out of the hut, along the front, throwing food over, and back.</summary>
        public static ZooPerson Feeder(Habitat h, double seconds)
        {
            ZooPerson p = new ZooPerson();
            p.Style = h.Number * 7 + 2; p.Sort = Casting.Keeper;
            bool awake;
            AnimalClock(seconds, out awake);
            if (!awake) return p;
            double phase = Phase(h, seconds);
            double door = h.I1 - 1.8, line = h.J1 + 0.8, spot = (h.I0 + h.I1) / 2;
            p.J = line;
            if (phase >= Cycle - KeeperWalk)
            {
                double f = (phase - (Cycle - KeeperWalk)) / KeeperWalk;
                p.Shown = true; p.Moving = true; p.Doing = 1; p.I = door + (spot - door) * f; p.Di = -1; p.Walked = (door - spot) * f;
            }
            else if (phase < FeedLong - KeeperWalk)
            {
                p.Shown = true; p.I = spot; p.Dj = -1; p.Doing = ((int)(phase / 1.6) & 1) == 0 ? 2 : 1;
            }
            else if (phase < FeedLong)
            {
                double f = (phase - (FeedLong - KeeperWalk)) / KeeperWalk;
                p.Shown = true; p.Moving = true; p.I = spot + (door - spot) * f; p.Di = 1; p.Walked = (door - spot) * f;
            }
            return p;
        }

        /// <summary>Whether a keeper rakes the back of a habitat in the morning: not where the animals could hunt him.</summary>
        public static bool Raked(Habitat h) { return !h.Predator; }

        public static ZooPerson Raker(Habitat h, double seconds)
        {
            ZooPerson p = new ZooPerson();
            p.Style = h.Number * 11 + 5; p.Sort = Casting.Keeper;
            double t = DayClock(seconds);
            if (!Raked(h) || t < 7 * 3600 || t >= 9 * 3600) return p;
            double from = h.I0 + 1.0, to = h.I1 - 1.0, long_ = to - from, speed = 0.12;
            double s = Mod((t - 7 * 3600) * speed, long_ * 2);
            p.Shown = true; p.Moving = true; p.Doing = 3;
            p.I = s < long_ ? from + s : to - (s - long_);
            p.J = h.J0 + BackBand - 0.22;
            p.Di = s < long_ ? 1 : -1; p.Walked = s;
            return p;
        }

        // ---------- the little train ----------

        public const double TrainPeriod = 300, CarGap = 1.5;
        public const int Cars = 5;                                  // an engine, three wagons and an engine at the other end

        static readonly double west = ZooSheet.RailEnd - ZooSheet.RailNorth, across = ZooSheet.RailEast - ZooSheet.RailWest;
        public static double RailLength { get { return west * 2 + across; } }

        /// <summary>A place along the track, from the west platform; with the way the track goes there.</summary>
        public static void Rail(double s, out double i, out double j, out double di, out double dj)
        {
            s = Math.Max(0, Math.Min(RailLength, s));
            if (s <= west) { i = ZooSheet.RailWest; j = ZooSheet.RailEnd - s; di = 0; dj = -1; }
            else if (s <= west + across) { i = ZooSheet.RailWest + (s - west); j = ZooSheet.RailNorth; di = 1; dj = 0; }
            else { i = ZooSheet.RailEast; j = ZooSheet.RailNorth + (s - west - across); di = 0; dj = 1; }
        }

        public static bool TrainRuns(double seconds) { double t = DayClock(seconds); return t >= Open && t < Close; }

        // the stops of the train: where its front is, and how long it waits there
        static readonly double[] stops = { CarGap * (Cars - 1), west + (48 - ZooSheet.RailWest) + CarGap * (Cars - 1) / 2, west * 2 + across };
        static readonly int[] order = { 0, 1, 2, 1 };
        static readonly double[] waits = { 32, 15, 20, 15 };
        static readonly double[] runs = { 54, 55, 55, 54 };

        /// <summary>Where the front of the train is, and the station it stands at (-1 on the way). Out of hours it stands at the west platform.</summary>
        public static double TrainAt(double seconds, out int station)
        {
            double t = TrainRuns(seconds) ? Mod(DayClock(seconds) - Open, TrainPeriod) : 0;
            for (int k = 0; k < 4; k++)
            {
                int here = order[k], next = order[(k + 1) % 4];
                if (t < waits[k]) { station = here; return stops[here]; }
                t -= waits[k];
                if (t < runs[k])
                {
                    double f = t / runs[k];
                    station = -1;
                    return stops[here] + (stops[next] - stops[here]) * (f * f * (3 - 2 * f));
                }
                t -= runs[k];
            }
            station = 0;
            return stops[0];
        }

        /// <summary>The place of one car of the train (0 the engine in front when it goes east).</summary>
        public static void TrainCar(int car, double seconds, out double i, out double j, out double di, out double dj)
        {
            int station;
            double front = TrainAt(seconds, out station);
            Rail(front - car * CarGap, out i, out j, out di, out dj);
        }

        // ---------- the visitors ----------

        /// <summary>A way through the park from the gate and back: places one after another; at some one stops and looks.</summary>
        public sealed class Tour
        {
            public double[][] At;                          // i, j, seconds of standing there, and the way one looks then
            public double Length;                          // the whole of it in seconds
        }

        public const double VisitorSpeed = 1.15, VisitorEvery = 600;
        static List<Tour> tours;

        public static IList<Tour> Tours
        {
            get
            {
                if (tours == null) tours = MakeTours();
                return tours;
            }
        }

        static double[] V(double i, double j) { return new[] { i, j, 0.0, 0, 0 }; }
        static double[] Look(double i, double j, double stay, double di, double dj) { return new[] { i, j, stay, di, dj }; }

        static List<Tour> MakeTours()
        {
            const double up = 47.2, down = 48.8, north = ZooSheet.PathA + 1.2, south = ZooSheet.PathB + 1.2, gate = 96.2;
            List<Tour> list = new List<Tour>();
            // the west: monkeys, the savanna, the lagoon
            Add(list, V(up, gate), V(up, south), Look(36, south, 22, 0, -1), V(27.5, south), Look(27.5, 50, 26, -1, 0), V(27.5, north), Look(18, north, 30, 0, -1), Look(36, north, 24, 0, -1),
                V(down, north), Look(down, 44, 20, -1, 0), V(down, gate));
            // the east: lions, hippos, tigers and bears
            Add(list, V(up, gate), V(up, north), Look(61, north, 30, 0, -1), V(70.5, north), Look(79, north, 22, 0, -1), V(70.5, north), Look(70.5, 49, 24, -1, 0), Look(70.5, 55, 22, 1, 0),
                V(70.5, south), Look(61, south, 24, 0, -1), V(down, south), V(down, gate));
            // the south west: camels, deer, penguins, the crocodiles
            Add(list, V(up, gate), V(up, 92.4), Look(37, 92.4, 18, 0, -1), V(27.5, 92.4), V(27.5, 88.8), Look(17, 88.8, 34, 0, -1), V(27.5, 88.8), Look(27.5, 73, 22, 1, 0),
                V(27.5, south), Look(37, south, 24, 0, -1), V(down, south), V(down, gate));
            // the houses
            Add(list, V(up, gate), V(up, 78.9), Look(58, 78.9, 24, 0, -1), Look(75, 78.9, 28, 0, -1), Look(86, 78.9, 22, 0, -1), Look(80, 78.9, 18, 0, 1), V(down, 78.9), V(down, gate));
            return list;
        }

        static void Add(List<Tour> list, params double[][] at)
        {
            Tour t = new Tour();
            t.At = at;
            for (int k = 0; k < at.Length; k++)
            {
                t.Length += at[k][2];
                if (k > 0) t.Length += Distance(at[k - 1][0], at[k - 1][1], at[k][0], at[k][1]) / VisitorSpeed;
            }
            list.Add(t);
        }

        public const int Parties = 40;

        /// <summary>How many walk together in a party.</summary>
        public static int PartySize(int party) { return 1 + (party * 7 + 2) % 3; }

        /// <summary>One visitor: of a party, which of its people (0 the grown one in front).</summary>
        public static ZooPerson Visitor(int party, int member, double seconds)
        {
            ZooPerson p = new ZooPerson();
            Tour tour = Tours[party % Tours.Count];
            p.Style = City.Hash(party, member, 6203);
            p.Sort = member > 0 && (party + member) % 3 != 0 ? Casting.Kid : Casting.Anybody;
            // the others of a party come a step behind and a little aside
            double t = DayClock(seconds) - Open - member * 0.9;
            double offset = Mod(party * 233.0, VisitorEvery);
            if (t < offset) return p;
            double local = Mod(t - offset, VisitorEvery), start = t - local;
            if (local >= tour.Length || start + tour.Length > Close - Open) return p;
            // everybody of a party keeps one place beside the way, walking or standing, so that nobody hops when the way turns
            double asideI = ((party % 3) - 1) * 0.12 + (member == 0 ? 0 : member == 1 ? 0.34 : -0.34);
            double asideJ = ((party % 2) * 2 - 1) * 0.1 + (member == 0 ? 0 : member == 1 ? 0.24 : -0.24);
            Along(ref p, tour, local, asideI, asideJ);
            if (p.Shown && !p.Moving) p.Doing = p.Sort == Casting.Kid && ((int)(local / 3.0) + party) % 3 == 0 ? 5 : 4;
            return p;
        }

        // where one is who has walked a tour for some seconds: on the way, or standing at one of its places
        static void Along(ref ZooPerson p, Tour tour, double local, double asideI, double asideJ)
        {
            double gone = 0;
            for (int k = 0; k < tour.At.Length; k++)
            {
                double[] a = tour.At[k];
                if (k > 0)
                {
                    double[] from = tour.At[k - 1];
                    double len = Distance(from[0], from[1], a[0], a[1]), lasts = len / VisitorSpeed;
                    if (local < lasts)
                    {
                        double f = len > 0 ? local / lasts : 0;
                        p.Shown = true; p.Moving = true;
                        p.Di = len > 0 ? (a[0] - from[0]) / len : 0; p.Dj = len > 0 ? (a[1] - from[1]) / len : 1;
                        p.I = from[0] + (a[0] - from[0]) * f + asideI; p.J = from[1] + (a[1] - from[1]) * f + asideJ;
                        p.Walked = gone + len * f;
                        return;
                    }
                    local -= lasts;
                    gone += len;
                }
                if (local < a[2])
                {
                    p.Shown = true; p.I = a[0] + asideI; p.J = a[1] + asideJ; p.Di = a[3]; p.Dj = a[4];
                    p.Doing = 4;
                    return;
                }
                local -= a[2];
            }
        }

        // ---------- the school trips ----------

        public const int ClassSize = 8;                    // pupils; with the teacher in front one more walk
        public const double SchoolFrom = 9.5 * 3600, SchoolUntil = 14 * 3600, SchoolEvery = 900;

        /// <summary>One of a class on a school trip (0 the teacher). They keep together as a block of three by three, so that nobody stands in anybody; each class takes the next of the tours.</summary>
        public static ZooPerson Pupil(int member, double seconds)
        {
            ZooPerson p = new ZooPerson();
            p.Style = City.Hash(31, member, 6211);
            p.Sort = member == 0 ? Casting.Manager : Casting.Kid;
            double t = DayClock(seconds) - SchoolFrom;
            if (t < 0) return p;
            double local = Mod(t, SchoolEvery), start = t - local;
            Tour tour = Tours[(int)Math.Round(start / SchoolEvery) % Tours.Count];
            if (local >= tour.Length || SchoolFrom + start + tour.Length > SchoolUntil) return p;
            // each has one place in the block, a little out of line; the teacher is at its corner
            double nudgeI = (City.Hash(member, 1, 6217) % 9 - 4) * 0.015, nudgeJ = (City.Hash(member, 2, 6217) % 9 - 4) * 0.015;
            Along(ref p, tour, local, (member % 3 - 1) * 0.55 + nudgeI, (member / 3 - 1) * 0.55 + nudgeJ);
            if (p.Shown && !p.Moving)
            {
                // the teacher turns round to the class and tells; now and then one of the pupils is delighted
                if (member == 0) { p.Di = 0.7; p.Dj = 0.7; }
                else if (((int)(local / 2.5) + member) % 5 == 0) p.Doing = 5;
            }
            return p;
        }
    }
}
