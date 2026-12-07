// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The drive-through (docs/rework/10, phase 13): the south west quarter of the map of trade and food. A small red house of the made-up chain Burgalo, two order lanes with a menu board
    /// each, the lanes joining into one before the pay window and the pickup window, a way out round the back, a car park for those who go in and a few tables. Pure logic.
    /// </summary>
    sealed partial class CommerceSheet
    {
        public const double DriveI0 = 11.0, DriveI1 = 20.4, DriveJ0 = 60.4, DriveJ1 = 70.6, DriveDoor = 15.5;
        public const double CanopyI1 = 24.4, CanopyJ0 = 62.0, CanopyJ1 = 70.0;
        public static readonly double[] ParkI = { 3.2, 4.9, 6.6 };

        void DriveStreet()
        {
            Fill(2, 50, 46, 94, AnnexGround.Lawn);
            Fill(2, 57, 8, 75, AnnexGround.Asphalt);                                    // the car park
            Fill(8, 57, 21, 76, AnnexGround.Pavement);                                  // round the house
            Fill(2, 72, 8, 74, AnnexGround.Pavement);
            Fill(21, 50, 29, 75, AnnexGround.Asphalt);                                  // the two lanes
            Fill(29, 50, 47, 52, AnnexGround.Asphalt);                                  // the way in from the road
            Fill(21, 72, 47, 75, AnnexGround.Asphalt);                                  // the way out, to the road
            Fill(2, 77, 46, 78, AnnexGround.Path);

            AnnexThing house = Put(AnnexKind.DriveThru, DriveI0, DriveJ0, DriveI1, DriveJ1, 56, 0, true); house.Enter = "drivethru:0";
            Put(AnnexKind.DriveCanopy, DriveI1, CanopyJ0, CanopyI1, CanopyJ1, 30, 0, false);
            Put(AnnexKind.OrderBoard, 27.2, 56.6, 27.9, 58.0, 30, 0, true);
            Put(AnnexKind.OrderBoard, 20.9, 56.6, 21.6, 58.0, 30, 1, true);
            Put(AnnexKind.DriveSign, 31.0, 53.6, 32.0, 54.6, 96, 0, true);
            for (int k = 0; k < ParkI.Length; k++) Put(AnnexKind.ShowCar, ParkI[k] - 0.4, 60.4, ParkI[k] + 0.4, 61.9, 18, k + 2, true);
            foreach (double i in new[] { 10.4, 17.6 }) Spot(AnnexKind.Cafe, i, 74.2, 1.4, 22, 0);
            foreach (double j in new[] { 55.0, 65.0, 76.0 }) Spot(AnnexKind.Lamp, 30.2, j, 0.4, 44, 0);
            Spot(AnnexKind.Lamp, 2.6, 72.9, 0.4, 44, 0);
            foreach (double i in new[] { 33.0, 37.0, 41.0 }) Spot(AnnexKind.FlowerBed, i, 56.0, 1.6, 8, (int)i);
            Trees(3, 51, 18, 55, 4, 3, -1);
            Trees(33, 58, 44, 70, 4, 4, -1);
            Trees(21, 80, 45, 92, 4, 5, -1);
            Place("Burgalo", 20, 64, 56);
        }

        static void DriveWalkers(List<AnnexWalker> l)
        {
            Walk(l, Way(5.2, 66.0, 5.2, 72.4, 15.0, 72.4, 5.2, 72.4), 2, 0.35, Casting.Anybody, 9901, 7, 23);   // from the car park to the door and back
            Walk(l, Way(11, 75.6, 19, 75.6), 1, 0.2, Casting.Waiter, 9911, 8, 22);                            // somebody who clears the tables
            Walk(l, Way(4, 77.5, 44, 77.5), 2, 0.45, Casting.Anybody, 9921, 8, 20);                           // the path behind
        }
    }

    /// <summary>
    /// The queue of the drive-through, a pure function of the seconds of the day. A car comes every <see cref="Period"/> seconds (fewer out of the meal hours), takes the left or the right
    /// order lane in turn, and moves up one place at a time, all cars together at the start of a period: the waiting place, the order board (two periods: ordering is the slow part, hence two
    /// boards), the place where the lanes join, the pay window, the pickup window, then out round the back to the road, where it stops before it joins the traffic.
    /// </summary>
    static class DriveShow
    {
        public const double Period = 11.0, Move = 3.0;
        public const double Speed = 3.0, Accel = 8.0 / 3.0;                          // seconds to reach the speed, over four tiles
        public const double LaneA = 25.8, LaneB = 22.8, InI = 47.5, OutI = 48.5, EntryJ = 51.0;
        public const double HoldJ = 54.0, OrderJ = 57.4, MergeJ = 60.6, PayJ = 63.8, PickJ = 68.0, LoopJ = 73.5, StopI = 44.4, FarJ = 101.0;
        public const int Pay = 0, Pickup = 1;

        static readonly int[] kinds = { 0, 1, 7, 8, 9, 10, 1, 0 };

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static double Ease(double u) { u = u < 0 ? 0 : (u > 1 ? 1 : u); return u * u * (3 - 2 * u); }

        public static bool Open(double hour) { return hour >= 7.0 && hour < 23.9; }

        /// <summary>Whether there is a car number n: the shop is open when it comes, and out of the meal hours some numbers are left out.</summary>
        public static bool Comes(long n)
        {
            double hour = n * Period / 3600.0;
            if (n < 0 || !Open(hour)) return false;
            if (hour >= 11.5 && hour < 14.5 || hour >= 17.5 && hour < 21.5) return true;
            return City.Hash((int)n, 3, 5119) % 10 >= 4;
        }

        /// <summary>The order lane of car n: 0 the outer (right) one, 1 the inner one beside the house.</summary>
        public static int Lane(long n) { return (int)(n & 1); }
        static double LaneI(long n) { return Lane(n) == 0 ? LaneA : LaneB; }

        /// <summary>The distance covered after t seconds from standing, speeding up over four tiles.</summary>
        static double From(double t) { return t <= 0 ? 0 : (t < Accel ? 4.0 * (t / Accel) * (t / Accel) : 4.0 + (t - Accel) * Speed); }

        /// <summary>When car n leaves the stop before the road: at the same point of the period every time, so it never meets one that comes in.</summary>
        static double GoTime(long n) { return (n + 8) * Period + 2.65; }

        // the point s tiles along a way of straight pieces
        static void Along(double[] way, double s, ref SiteCar c)
        {
            for (int k = 0; k + 3 < way.Length; k += 2)
            {
                double di = way[k + 2] - way[k], dj = way[k + 3] - way[k + 1], len = Math.Abs(di) + Math.Abs(dj);
                if (s <= len || k + 5 >= way.Length)
                {
                    double u = len < 1e-9 ? 0 : Math.Max(0, Math.Min(1, s / len));
                    c.I = way[k] + di * u; c.J = way[k + 1] + dj * u;
                    c.Axis = Math.Abs(di) > Math.Abs(dj) ? 0 : 1;
                    c.Dir = (c.Axis == 0 ? di : dj) >= 0 ? 1 : -1;
                    return;
                }
                s -= len;
            }
        }

        /// <summary>Car number n at a time; not visible before it comes and after it has gone.</summary>
        public static SiteCar Car(long n, double seconds)
        {
            SiteCar c = new SiteCar();
            if (!Comes(n)) return c;
            double lane = LaneI(n);
            c.Kind = kinds[City.Hash((int)n, 1, 5101) % kinds.Length]; c.Style = City.Hash((int)n, 2, 5107) % 997;
            c.Axis = 1; c.Dir = 1; c.I = lane;
            double arrive = n * Period + Move;
            if (seconds < arrive)
            {
                double[] way = { InI, FarJ, InI, EntryJ, lane, EntryJ, lane, HoldJ };
                double length = (FarJ - EntryJ) + (InI - lane) + (HoldJ - EntryJ);
                double left = arrive - seconds, rest = left <= Accel ? 4.0 * (left / Accel) * (left / Accel) : 4.0 + (left - Accel) * Speed;
                if (rest > length) return c;
                Along(way, length - rest, ref c);
                c.Visible = true;
                return c;
            }
            double k = seconds / Period - n;                                        // periods since it came
            c.Visible = true;
            if (k < 2) { c.J = HoldJ; return c; }
            if (k < 4) { c.J = HoldJ + (OrderJ - HoldJ) * Ease((k - 2) * Period / Move); return c; }
            if (k < 5)
            {
                double u = Ease((k - 4) * Period / Move);
                c.I = lane + (LaneB - lane) * u; c.J = OrderJ + (MergeJ - OrderJ) * u;
                return c;
            }
            c.I = LaneB;
            if (k < 6) { c.J = MergeJ + (PayJ - MergeJ) * Ease((k - 5) * Period / Move); return c; }
            if (k < 7) { c.J = PayJ + (PickJ - PayJ) * Ease((k - 6) * Period / Move); return c; }
            // away from the window to the stop before the road
            double since = seconds - (n + 7) * Period, go = seconds - GoTime(n);
            if (go < 0)
            {
                double[] way = { LaneB, PickJ, LaneB, LoopJ, StopI, LoopJ };
                double length = (LoopJ - PickJ) + (StopI - LaneB), total = 2 * Accel + (length - 8.0) / Speed;
                double s = since >= total ? length : (since > total - Accel ? length - From(total - since) : From(since));
                Along(way, s, ref c);
                return c;
            }
            double[] away = { StopI, LoopJ, OutI, LoopJ, OutI, FarJ };
            double gone = From(go);
            if (gone > (OutI - StopI) + (FarJ - LoopJ)) { c.Visible = false; return c; }
            Along(away, gone, ref c);
            return c;
        }

        /// <summary>Every car of the drive-through that is to be seen at a time.</summary>
        public static List<SiteCar> Cars(double seconds)
        {
            List<SiteCar> list = new List<SiteCar>();
            long from = (long)Math.Floor((seconds - 110) / Period), to = (long)Math.Ceiling((seconds + 32) / Period);
            for (long n = Math.Max(0, from); n <= to; n++)
            {
                SiteCar c = Car(n, seconds);
                if (c.Visible) list.Add(c);
            }
            return list;
        }

        // whether a car stands at the place it reaches `place` periods after it comes
        static long Resting(int place, double seconds)
        {
            double k = seconds / Period;
            long n = (long)Math.Floor(k) - place;
            if ((k - Math.Floor(k)) * Period < Move) return -1;                       // everybody is moving up
            return Comes(n) ? n : -1;
        }

        /// <summary>The number of the car that stands at the pay window (0) or the pickup window (1), or -1.</summary>
        public static long AtWindow(int window, double seconds) { return Resting(window == Pay ? 5 : 6, seconds); }

        /// <summary>The number of the car at an order board (lane 0 or 1), or -1: it stands there for two periods.</summary>
        public static long AtBoard(int lane, double seconds)
        {
            double k = seconds / Period;
            for (int place = 2; place <= 3; place++)
            {
                long n = (long)Math.Floor(k) - place;
                if (!Comes(n) || Lane(n) != lane) continue;
                if (place == 2 && (k - Math.Floor(k)) * Period < Move) continue;
                return n;
            }
            return -1;
        }

        /// <summary>How many cars have ordered and not yet been given their bag: what the kitchen is busy with.</summary>
        public static int Waiting(double seconds)
        {
            long now = (long)Math.Floor(seconds / Period);
            int count = 0;
            for (long n = now - 6; n <= now - 3; n++) if (Comes(n)) count++;
            return count;
        }
    }
}
