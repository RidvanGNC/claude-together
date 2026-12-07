// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The fuel stations (docs/rework/10, phase 14a): the big one of the made-up brand Kalyra in the south east quarter of the map of trade and food (six pump places under a roof, a lane for
    /// lorries, a car wash, chargers, a large shop) and the small one of Orvane Oil in the south west corner (two pumps, a small shop). Pure logic.
    /// </summary>
    sealed partial class CommerceSheet
    {
        public const double ShopI0 = 66.0, ShopI1 = 80.0, ShopJ0 = 52.0, ShopJ1 = 59.0, ShopDoor = 73.0;
        public const double KioskI0 = 5.0, KioskI1 = 13.0, KioskJ0 = 78.2, KioskJ1 = 81.0, KioskDoor = 9.7;
        public const double WashI0 = 54.4, WashI1 = 57.6, WashJ0 = 64.4, WashJ1 = 70.8;
        public static readonly double[] IslandI = { 63.7, 70.5, 77.3 };

        void FuelStations()
        {
            // the big station
            Fill(50, 50, 94, 94, AnnexGround.Lawn);
            Fill(52, 51, 82, 61, AnnexGround.Pavement);                       // round the shop
            Fill(82, 51, 94, 61, AnnexGround.Asphalt);
            Fill(52, 61, 96, 76, AnnexGround.Asphalt);                        // the forecourt, the way in and the way out to the east edge
            Fill(52, 51, 64, 59, AnnexGround.Asphalt);                        // the charging places
            AnnexThing shop = Put(AnnexKind.FuelShop, ShopI0, ShopJ0, ShopI1, ShopJ1, 52, 1, true); shop.Enter = "fuelshop:1";
            foreach (double i in IslandI) Put(AnnexKind.PumpIsland, i - 0.5, 65.6, i + 0.5, 69.4, 24, 0, true);
            Put(AnnexKind.PumpIsland, 86.3, 65.6, 87.3, 69.4, 30, 1, true);               // diesel for the lorries
            Put(AnnexKind.FuelRoof, 61.0, 64.6, 80.0, 70.6, 46, 0, false);
            Put(AnnexKind.WashBack, WashI0, WashJ0, WashI0 + 0.4, WashJ1, 34, 0, true);
            Put(AnnexKind.WashFront, WashI1 - 0.4, WashJ0, WashI1, WashJ1, 34, 0, true);
            Put(AnnexKind.PriceSign, 91.0, 55.6, 92.2, 56.6, 98, 0, true);
            for (int k = 0; k < 3; k++)
            {
                double ci = 54.0 + k * 3.2;
                Put(AnnexKind.Charger, ci + 0.7, 53.0, ci + 1.1, 53.6, 20, k, true);
                if (k < 2) Put(AnnexKind.ShowCar, ci - 0.4, 52.8, ci + 0.4, 54.3, 18, k + 7, true);
            }
            foreach (double i in new[] { 51.0, 65.0, 81.0, 93.4 }) Spot(AnnexKind.Lamp, i, 77.0, 0.4, 44, 0);
            Trees(53, 79, 93, 92, 4, 6, -1);

            // the small station
            Fill(2, 78, 19, 94, AnnexGround.Asphalt);
            Fill(0, 82, 2, 85, AnnexGround.Asphalt); Fill(0, 90, 2, 93, AnnexGround.Asphalt);
            Fill(3, 78, 15, 82, AnnexGround.Pavement);
            AnnexThing kiosk = Put(AnnexKind.FuelShop, KioskI0, KioskJ0, KioskI1, KioskJ1, 34, 0, true); kiosk.Enter = "fuelshop:0";
            Put(AnnexKind.PumpIsland, 9.2, 85.2, 10.2, 89.0, 24, 2, true);
            Put(AnnexKind.FuelRoof, 6.4, 84.8, 13.0, 89.4, 40, 1, false);
            Put(AnnexKind.PriceSign, 16.4, 80.2, 17.4, 81.2, 70, 1, true);
            Place("Kalyra", 73, 66, 52);
            Place("Orvane Oil", 10, 86, 34);
        }
    }

    /// <summary>One station as the cars and their drivers see it.</summary>
    sealed class FuelStation
    {
        public double Far;                      // where the cars come from and go back to (an i beyond the map)
        public double EntryJ, PumpJ, ExitJ;     // the lane in, where cars stand, the lane out
        public double Period, Round;            // seconds between cars; seconds from coming to being gone again
        public double[] Lane;                   // the i of each lane
        public int[] What;                      // 0 a pump, 1 diesel for a lorry, 2 the car wash
        public int[] Order;                     // the lanes in the order cars take them
        public double[] Side;                   // where the driver stands beside the car (an offset along i)
        public double DoorI, DoorJ, WalkJ;      // the shop's door and the way along its front
    }

    /// <summary>
    /// The cars at the fuel stations and their drivers, a pure function of the seconds of the day. A car comes every <see cref="FuelStation.Period"/> seconds and takes the lanes in turn; it
    /// stands at its pump (or creeps through the wash), and leaves so that the cars on the way out follow one another at the same distance as on the way in. The driver of a car at a pump
    /// fills up, walks to the shop to pay, and comes back; they cross the way in only between the cars.
    /// </summary>
    static class FuelShow
    {
        public const double Speed = 3.0, Accel = 8.0 / 3.0, Walk = 1.6;
        public const double WashTo = 70.0, WashFrom = 65.0;

        public static readonly FuelStation Big = MakeBig(), Small = MakeSmall();

        static FuelStation MakeBig()
        {
            FuelStation s = new FuelStation();
            s.Far = 101; s.EntryJ = 62.0; s.PumpJ = 67.5; s.ExitJ = 73.5; s.Period = 9; s.Round = 80;
            s.Lane = new[] { 62.0, 65.4, 68.8, 72.2, 75.6, 79.0, 84.6, 56.0 };
            s.What = new[] { 0, 0, 0, 0, 0, 0, 1, 2 };
            s.Side = new[] { 0.75, -0.75, 0.75, -0.75, 0.75, -0.75, 1.0, 0 };
            s.Order = new[] { 0, 3, 6, 1, 4, 7, 2, 5 };
            s.DoorI = CommerceSheet.ShopDoor; s.DoorJ = CommerceSheet.ShopJ1; s.WalkJ = 60.2;
            return s;
        }

        static FuelStation MakeSmall()
        {
            FuelStation s = new FuelStation();
            s.Far = -7; s.EntryJ = 83.5; s.PumpJ = 87.0; s.ExitJ = 91.5; s.Period = 20; s.Round = 47;
            s.Lane = new[] { 8.0, 11.4 };
            s.What = new[] { 0, 0 };
            s.Side = new[] { 0.75, -0.75 };
            s.Order = new[] { 0, 1 };
            s.DoorI = CommerceSheet.KioskDoor; s.DoorJ = CommerceSheet.KioskJ1; s.WalkJ = 81.6;
            return s;
        }

        static readonly int[] kinds = { 0, 1, 7, 8, 9, 10, 1, 0 };

        static double Ease(double u) { u = u < 0 ? 0 : (u > 1 ? 1 : u); return u * u * (3 - 2 * u); }
        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static int Index(FuelStation s, long n) { long day = (long)(86400 / s.Period); return (int)(((n % day) + day) % day); }

        /// <summary>The time a way of a length takes from standing (or to standing).</summary>
        static double Takes(double d) { return d <= 4.0 ? Accel * Math.Sqrt(Math.Max(0, d) / 4.0) : Accel + (d - 4.0) / Speed; }
        static double Covers(double t) { return t <= 0 ? 0 : (t < Accel ? 4.0 * (t / Accel) * (t / Accel) : 4.0 + (t - Accel) * Speed); }

        /// <summary>Whether car number n comes at all: at night fewer do.</summary>
        public static bool Comes(FuelStation s, long n)
        {
            int k = Index(s, n);
            double hour = k * s.Period / 3600.0;
            int roll = City.Hash(k, (int)s.Period, 6101) % 10;
            if (hour >= 23 || hour < 5.5) return roll < 2;
            if (hour >= 7 && hour < 9.5 || hour >= 16.5 && hour < 19.5) return roll < 9;
            return roll < 7;
        }

        public static int LaneOf(FuelStation s, long n) { return s.Order[Index(s, n) % s.Order.Length]; }

        static double StopFrom(FuelStation s, int lane) { return s.What[lane] == 2 ? WashFrom : s.PumpJ; }
        static double StopTo(FuelStation s, int lane) { return s.What[lane] == 2 ? WashTo : s.PumpJ; }

        /// <summary>When car n has come to a stand, and when it drives off.</summary>
        public static void Stay(FuelStation s, long n, out double arrive, out double leave)
        {
            int lane = LaneOf(s, n);
            double along = Math.Abs(s.Far - s.Lane[lane]);
            double into = along + (StopFrom(s, lane) - s.EntryJ), away = (s.ExitJ - StopTo(s, lane)) + along;
            arrive = n * s.Period + Takes(into);
            leave = n * s.Period + s.Round - Takes(away);
        }

        public static SiteCar Car(FuelStation s, long n, double seconds)
        {
            SiteCar c = new SiteCar();
            if (!Comes(s, n)) return c;
            double since = seconds - n * s.Period;
            if (since < 0 || since > s.Round) return c;
            int lane = LaneOf(s, n), k = Index(s, n);
            double x = s.Lane[lane], arrive, leave;
            Stay(s, n, out arrive, out leave);
            c.Visible = true;
            c.Kind = s.What[lane] == 1 ? 12 : kinds[City.Hash(k, 1, 6107) % kinds.Length];
            c.Style = City.Hash(k, 2, 6113) % 997;
            c.I = x; c.Axis = 1; c.Dir = 1;
            if (seconds >= arrive && seconds < leave)
            {
                double u = (seconds - arrive) / Math.Max(1, leave - arrive);
                c.J = StopFrom(s, lane) + (StopTo(s, lane) - StopFrom(s, lane)) * Ease(u * 1.1);
                return c;
            }
            double along = Math.Abs(s.Far - x);
            if (seconds < arrive)
            {
                double down = StopFrom(s, lane) - s.EntryJ;
                double rest = Covers(arrive - seconds);                                       // the way still to go, slowing at the end
                if (rest > down) { c.Axis = 0; c.Dir = s.Far > x ? -1 : 1; c.J = s.EntryJ; c.I = x + (s.Far > x ? 1 : -1) * Math.Min(along, rest - down); }
                else c.J = StopFrom(s, lane) - rest;
                return c;
            }
            double gone = Covers(seconds - leave), south = s.ExitJ - StopTo(s, lane);
            if (gone <= south) c.J = StopTo(s, lane) + gone;
            else { c.Axis = 0; c.Dir = s.Far > x ? 1 : -1; c.J = s.ExitJ; c.I = x + (s.Far > x ? 1 : -1) * Math.Min(along, gone - south); }
            return c;
        }

        /// <summary>The numbers of the cars that may be about at a time.</summary>
        public static void Range(FuelStation s, double seconds, out long from, out long to)
        {
            from = (long)Math.Floor((seconds - s.Round) / s.Period);
            to = (long)Math.Floor(seconds / s.Period);
        }

        public static List<SiteCar> Cars(FuelStation s, double seconds)
        {
            List<SiteCar> list = new List<SiteCar>();
            long from, to;
            Range(s, seconds, out from, out to);
            for (long n = from; n <= to; n++) { SiteCar c = Car(s, n, seconds); if (c.Visible) list.Add(c); }
            return list;
        }

        // when somebody who is ready at a time may set out across the way in (from `ahead` tiles before its middle): not within a second of the moment a car passes there
        static double Crossing(FuelStation s, double x, double ready, double ahead)
        {
            double rel = Mod(ready + ahead / Walk - Math.Abs(x - s.Far) / Speed, s.Period);
            if (rel < 1.2) return ready + 1.2 - rel;
            if (rel > s.Period - 1.6) return ready + s.Period - rel + 1.2;
            return ready;
        }

        /// <summary>The driver of car n at a time: where they are, whether they walk, whether they are to be seen; true while they are out of the car.</summary>
        public static bool Driver(FuelStation s, long n, double seconds, out double i, out double j, out bool walking, out bool seen, out int heading)
        {
            i = 0; j = 0; walking = false; seen = false; heading = 0;
            if (!Comes(s, n)) return false;
            int lane = LaneOf(s, n);
            if (s.What[lane] == 2) return false;
            double arrive, leave;
            Stay(s, n, out arrive, out leave);
            double x = s.Lane[lane] + s.Side[lane], start = arrive + 1.5;
            if (seconds < start || seconds >= leave - 0.5) return false;
            seen = true;
            i = x; j = s.PumpJ; heading = s.Side[lane] > 0 ? 4 : 0;                  // beside the car, looking at it
            if (s.What[lane] == 1) return true;                      // the lorry driver stays with the lorry
            double t = start + 4.0;                                                  // filling up
            if (seconds < t) return true;
            double north = s.EntryJ + 1.0, south = s.EntryJ - 1.0;
            walking = true;
            // to the way in, wait there, across, along the front of the shop, in at the door
            if (Leg(seconds, ref t, x, s.PumpJ, x, north, ref i, ref j, ref heading)) return true;
            double go = Crossing(s, x, t, 1.0);
            if (seconds < go) { i = x; j = north; walking = false; heading = 6; return true; }
            t = go;
            if (Leg(seconds, ref t, x, north, x, south, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, x, south, x, s.WalkJ, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, x, s.WalkJ, s.DoorI, s.WalkJ, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, s.DoorI, s.WalkJ, s.DoorI, s.DoorJ + 0.2, ref i, ref j, ref heading)) return true;
            if (seconds < t + 2.5) { seen = false; walking = false; return true; }       // at the till
            t += 2.5;
            if (Leg(seconds, ref t, s.DoorI, s.DoorJ + 0.2, s.DoorI, s.WalkJ, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, s.DoorI, s.WalkJ, x, s.WalkJ, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, x, s.WalkJ, x, south, ref i, ref j, ref heading)) return true;
            go = Crossing(s, x, t, 1.0);
            if (seconds < go) { i = x; j = south; walking = false; heading = 2; return true; }
            t = go;
            if (Leg(seconds, ref t, x, south, x, north, ref i, ref j, ref heading)) return true;
            if (Leg(seconds, ref t, x, north, x, s.PumpJ, ref i, ref j, ref heading)) return true;
            i = x; j = s.PumpJ; walking = false; heading = s.Side[lane] > 0 ? 4 : 0;
            return true;
        }

        /// <summary>When the driver of car n is back at the car (for the tests: it must be before the car leaves).</summary>
        public static double BackAt(FuelStation s, long n)
        {
            int lane = LaneOf(s, n);
            double arrive, leave;
            Stay(s, n, out arrive, out leave);
            double x = s.Lane[lane] + s.Side[lane], north = s.EntryJ + 1.0, south = s.EntryJ - 1.0, along = Math.Abs(x - s.DoorI), door = s.WalkJ - s.DoorJ - 0.2;
            double t = arrive + 5.5 + (s.PumpJ - north) / Walk;
            t = Crossing(s, x, t, 1.0) + (north - south + south - s.WalkJ + along + door) / Walk + 2.5 + (door + along + south - s.WalkJ) / Walk;
            return Crossing(s, x, t, 1.0) + (north - south + s.PumpJ - north) / Walk;
        }

        static bool Leg(double now, ref double t, double ai, double aj, double bi, double bj, ref double i, ref double j, ref int heading)
        {
            double d = Math.Abs(bi - ai) + Math.Abs(bj - aj), takes = d / Walk;
            if (now < t + takes)
            {
                double u = takes < 1e-9 ? 1 : (now - t) / takes;
                i = ai + (bi - ai) * u; j = aj + (bj - aj) * u;
                heading = Posing.Heading(bi - ai, bj - aj);
                return true;
            }
            t += takes;
            return false;
        }

        /// <summary>Whether a car is in the wash, and where, for the brushes.</summary>
        public static bool Washing(double seconds, out double j)
        {
            j = 0;
            foreach (SiteCar c in Cars(Big, seconds))
                if (Math.Abs(c.I - Big.Lane[7]) < 0.1 && c.J > CommerceSheet.WashJ0 - 0.4 && c.J < CommerceSheet.WashJ1 + 0.4) { j = c.J; return true; }
            return false;
        }
    }
}
