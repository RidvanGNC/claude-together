// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The coach terminal (docs/rework/10, phase 16), the south half of the map of transport: the long terminal hall with the ticket offices of four made-up coach companies, a
    /// covered platform with ten numbered bays that coaches nose into, the apron where they turn, and across the road the depot with its wash, parked coaches, the shuttle
    /// minibuses and a taxi stand. Pure logic.
    /// </summary>
    sealed partial class TransportSheet
    {
        public const double CoachHallI0 = 3, CoachHallI1 = 28, CoachHallJ0 = 36.4, CoachHallJ1 = 42.4;
        public const double PlatformJ1 = 44.9;                                               // the edge of the platform, where the noses of the coaches stop
        public static readonly double[] CoachDoorI = { 6.2, 11.0, 15.8, 20.6, 25.4 };

        void CoachTerminal()
        {
            Fill(1, 34, 30, 62, AnnexGround.Pavement);
            Fill(1, 45, 30, 62, AnnexGround.Asphalt);                                         // the apron: the bays and the lane where coaches turn
            Fill(35, 45, 63, 62, AnnexGround.Asphalt);
            Fill(33, 54, 35, 55, AnnexGround.Asphalt); Fill(30, 54, 31, 55, AnnexGround.Asphalt);       // the way out over the road
            Fill(0, 54, 1, 55, AnnexGround.Asphalt); Fill(63, 54, 64, 55, AnnexGround.Asphalt);

            Put(AnnexKind.CoachTerminal, CoachHallI0, CoachHallJ0, CoachHallI1, CoachHallJ1, 78, 0, true).Enter = "coachhall:0";
            Put(AnnexKind.CoachCanopy, CoachShow.BayI(0) - 1.4, CoachHallJ1, CoachShow.BayI(CoachShow.Bays - 1) + 1.4, PlatformJ1, 38, 0, false);
            for (int k = 0; k <= CoachShow.Bays; k++)
            {
                double i = CoachShow.BayI(0) - CoachShow.BayWide / 2 + k * CoachShow.BayWide;
                Put(AnnexKind.CoachPost, i - 0.1, PlatformJ1 - 0.25, i + 0.1, PlatformJ1 - 0.05, 36, k, true);
            }
            foreach (double i in new[] { 2.0, 29.2 }) Spot(AnnexKind.Lamp, i, 43.6, 0.4, 44, 0);
            foreach (double i in new[] { 3.0, 9.0, 15.0, 21.0, 27.0 }) Spot(AnnexKind.Lamp, i, 59.5, 0.4, 44, 0);
            foreach (double i in new[] { 8.6, 18.2 }) Spot(AnnexKind.Bench, i, 35.2, 1.2, 14, 3);
            foreach (double i in new[] { 4.0, 13.4, 23.0 }) Spot(AnnexKind.FlowerBed, i, 35.2, 1.4, 8, (int)i);
            Fill(1, 61, 30, 63, AnnexGround.Lawn); Trees(2, 61, 28, 62, 4, 7);

            // across the road: the depot with the wash, coaches that rest, the minibuses to town and taxis
            Fill(35, 34, 63, 45, AnnexGround.Pavement);
            Put(AnnexKind.CoachDepot, 50, 36, 61, 43, 62, 0, true);
            for (int k = 0; k < 4; k++) { double i = 40.0 + k * 3.0; Put(AnnexKind.ParkedCoach, i - 0.36, 56.4, i + 0.36, 59.6, 32, k, true); }
            for (int k = 0; k < 4; k++) { double i = 37.4 + k * 2.6; Put(AnnexKind.ShowCar, i - 0.35, 36.2, i + 0.35, 37.8, 20, 20 + k, true); }       // minibuses to town
            for (int k = 0; k < 3; k++) { double j = 36.6 + k * 2.4; Put(AnnexKind.ShowCar, 47.2, j - 0.35, 48.8, j + 0.35, 18, 30 + k, true); }      // taxis
            foreach (double i in new[] { 36.0, 46.0, 62.0 }) Spot(AnnexKind.Lamp, i, 44.4, 0.4, 44, 0);
            Trees(36, 60, 61, 62, 4, 8);
            Place("Coach platforms", 15.8, 49.5, 40);
            Place("Coach depot", 55.5, 39.5, 70);
        }
    }

    /// <summary>One coach of the terminal at a moment.</summary>
    struct Coach
    {
        public bool Visible, Parked;                   // Parked: standing in its bay with the doors and the luggage hold open
        public double I, J;                            // its middle
        public int Axis, Dir;                          // which way its nose points: along i or j, up or down
        public int Company, Bay;
        public double Departs;                         // the seconds of the day it backs out
    }

    /// <summary>
    /// The coaches of the terminal, a pure function of the seconds of the day. Every <see cref="Period"/> seconds one bay changes: the coach that stands there backs out and drives off
    /// to the east, and then the next one drives in from the west, turns and noses into the bay; so only one coach ever moves on the apron. Passengers get off after it has come and
    /// walk into the hall, others come out of the hall before it leaves, and the attendant stands at the luggage hold while they board.
    /// </summary>
    static class CoachShow
    {
        public const int Bays = 10, Companies = 4;
        public const double Period = 36, BayWide = 2.4, Long = 3.2;
        public const double LaneJ = 54.5, StopJ = TransportSheet.PlatformJ1 + 0.1 + Long / 2;
        public const double From = -9, To = TransportSheet.Dim + 9;
        const double InSpeed = 5.5, OutSpeed = 8, TurnSpeed = 2.2, BackSpeed = 2.0;
        static readonly int[] order = { 0, 5, 2, 7, 4, 9, 1, 6, 3, 8 };
        public static readonly string[] Brand = { "tavro", "yelvora", "menzora", "karvelin" };
        public static readonly string[] Towns = { "ANKARA", "İZMİR", "ANTALYA", "TRABZON", "BURSA", "KONYA", "SİVAS", "EDİRNE" };

        public static double BayI(int bay) { return 5.0 + bay * BayWide; }
        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static long Index(long n) { long day = (long)(86400 / Period); return ((n % day) + day) % day; }

        public static int BayOf(long n) { return order[(int)(Index(n) % Bays)]; }
        public static int CompanyOf(long n) { return (int)(City.Hash((int)Index(n), 3, 9701) % Companies); }
        public static string TownOf(long n) { return Towns[City.Hash((int)Index(n), 5, 9702) % Towns.Length]; }

        /// <summary>Whether coach n runs at all: in the small hours only some do.</summary>
        public static bool Runs(long n)
        {
            double hour = Index(n) * Period / 3600.0;
            return !(hour >= 0.5 && hour < 5.5) || City.Hash((int)Index(n), 7, 9703) % 10 < 3;
        }

        // the time to cover a way from standing or to standing, with a short pull away
        static double Takes(double d, double speed) { return d / speed + 1.0; }
        static double Along(double t, double d, double speed)
        {
            // speed up in the first second, hold, slow down in the last second
            double total = Takes(d, speed);
            if (t <= 0) return 0;
            if (t >= total) return d;
            double ramp = Math.Min(1.0, total / 2), v = d / (total - ramp);
            if (t < ramp) return v * t * t / (2 * ramp);
            if (t > total - ramp) return d - v * (total - t) * (total - t) / (2 * ramp);
            return v * (t - ramp / 2);
        }

        /// <summary>When coach n stands in its bay, and when it backs out.</summary>
        public static void Stay(long n, out double arrives, out double departs)
        {
            double begin = n * Period + Period / 2;
            arrives = begin + Takes(BayI(BayOf(n)) - From, InSpeed) + Takes(LaneJ - StopJ, TurnSpeed);
            departs = (n + Bays) * Period;
        }

        public static Coach At(long n, double seconds)
        {
            Coach c = new Coach();
            c.Company = CompanyOf(n); c.Bay = BayOf(n);
            double arrives, departs; Stay(n, out arrives, out departs);
            c.Departs = departs;
            if (!Runs(n)) return c;
            double bay = BayI(c.Bay), begin = n * Period + Period / 2;
            double east = Takes(bay - From, InSpeed);
            if (seconds < begin) return c;
            if (seconds < begin + east)                                   // along the lane from the west
            {
                c.Visible = true; c.Axis = 0; c.Dir = 1; c.J = LaneJ;
                c.I = From + Along(seconds - begin, bay - From, InSpeed);
            }
            else if (seconds < arrives)                                   // nosing into the bay
            {
                c.Visible = true; c.Axis = 1; c.Dir = -1; c.I = bay;
                c.J = LaneJ - Along(seconds - begin - east, LaneJ - StopJ, TurnSpeed);
            }
            else if (seconds < departs) { c.Visible = true; c.Parked = true; c.Axis = 1; c.Dir = -1; c.I = bay; c.J = StopJ; }
            else
            {
                double back = Takes(LaneJ - StopJ, BackSpeed), t = seconds - departs;
                if (t < back) { c.Visible = true; c.Axis = 1; c.Dir = -1; c.I = bay; c.J = StopJ + Along(t, LaneJ - StopJ, BackSpeed); }
                else if (t < back + Takes(To - bay, OutSpeed)) { c.Visible = true; c.Axis = 0; c.Dir = 1; c.J = LaneJ; c.I = bay + Along(t - back, To - bay, OutSpeed); }
            }
            return c;
        }

        /// <summary>The first and last number of the coaches that can be seen at a moment.</summary>
        public static void Range(double seconds, out long from, out long to)
        {
            to = (long)Math.Floor(seconds / Period) + 1;
            from = to - Bays - 3;
        }

        // ---------- the passengers ----------

        public const int Getting = 4, Boarding = 5;
        const double Walk = 0.9;

        static double[][] ToBus(long n, int k, double bay)
        {
            double door = TransportSheet.CoachDoorI[0];
            foreach (double d in TransportSheet.CoachDoorI) if (Math.Abs(d - bay) < Math.Abs(door - bay)) door = d;
            double lane = 43.0 + (k % 4) * 0.24;
            return new[] { new[] { door + (k % 3 - 1) * 0.25, TransportSheet.CoachHallJ1 + 0.1 }, new[] { door + (k % 3 - 1) * 0.25, lane }, new[] { bay + 0.72, lane }, new[] { bay + 0.72, 45.3 } };
        }

        static double Length(double[][] way)
        {
            double d = 0;
            for (int k = 1; k < way.Length; k++) d += Math.Abs(way[k][0] - way[k - 1][0]) + Math.Abs(way[k][1] - way[k - 1][1]);
            return d;
        }

        static bool OnWay(double[][] way, double gone, out double i, out double j, out double di, out double dj)
        {
            i = way[0][0]; j = way[0][1]; di = dj = 0;
            for (int k = 1; k < way.Length; k++)
            {
                double a = way[k][0] - way[k - 1][0], b = way[k][1] - way[k - 1][1], d = Math.Abs(a) + Math.Abs(b);
                if (gone <= d && d > 1e-6) { double u = gone / d; i = way[k - 1][0] + a * u; j = way[k - 1][1] + b * u; di = Math.Sign(a); dj = Math.Sign(b); return true; }
                gone -= d;
            }
            return false;
        }

        /// <summary>
        /// Passenger k of coach n: those who get off (<paramref name="leaving"/> false) walk from its door into the hall after it has stopped; those who board come out of the hall and
        /// reach the door before it backs out. False when they are not to be seen.
        /// </summary>
        public static bool Passenger(long n, int k, bool boards, double seconds, out double i, out double j, out double di, out double dj, out double walked, out bool bag)
        {
            i = j = di = dj = walked = 0; bag = false;
            if (!Runs(n)) return false;
            double arrives, departs; Stay(n, out arrives, out departs);
            double[][] way = ToBus(n, k, BayI(BayOf(n)));
            double total = Length(way), takes = total / Walk;
            bag = City.Hash((int)Index(n), k * 2 + (boards ? 1 : 0), 9704) % 3 != 0;
            double begin;
            if (boards) begin = departs - 9 - takes - (Boarding - 1 - k) * 8.5;
            else
            {
                begin = arrives + 2 + k * 3.5;
                double[][] back = new double[way.Length][];
                for (int a = 0; a < way.Length; a++) back[a] = way[way.Length - 1 - a];
                way = back;
            }
            double t = seconds - begin;
            if (t < 0 || t >= takes) return false;
            walked = t * Walk;
            return OnWay(way, walked, out i, out j, out di, out dj);
        }

        /// <summary>The attendant at the luggage hold: there while the passengers board.</summary>
        public static bool Attendant(long n, double seconds, out double i, out double j)
        {
            double arrives, departs; Stay(n, out arrives, out departs);
            i = BayI(BayOf(n)) + 0.72; j = 46.7;
            return Runs(n) && seconds > Math.Max(arrives + 20, departs - 100) && seconds < departs - 4;
        }

        /// <summary>The next departures at a moment, soonest first: when, from which bay, whose coach and where to.</summary>
        public static List<CoachRow> Board(double seconds, int rows)
        {
            List<CoachRow> list = new List<CoachRow>();
            long first = (long)Math.Ceiling(seconds / Period) - Bays;
            for (long n = first; list.Count < rows && n < first + 400; n++)
            {
                double departs = (n + Bays) * Period;
                if (departs < seconds || !Runs(n)) continue;
                CoachRow row = new CoachRow();
                row.Number = n; row.Departs = departs; row.Bay = BayOf(n); row.Company = CompanyOf(n); row.Town = TownOf(n);
                list.Add(row);
            }
            return list;
        }

        public static string Clock(double seconds)
        {
            int minutes = (int)Math.Floor(Mod(seconds, 86400) / 60.0);
            return (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
        }
    }

    struct CoachRow
    {
        public long Number;
        public double Departs;
        public int Bay, Company;
        public string Town;
    }
}
