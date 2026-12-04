// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the market. Shoppers come in, most take a basket, go to a few places (shelves, cold shelves, the greengrocer with its scales, the bakery, the butcher), wait
    /// in line at a till, pay and leave with a bag. The cashiers sit at the tills, the baker and the butchers are behind their counters, and a worker carries boxes from the
    /// store room to the shelves.
    /// </summary>
    sealed class MarketLife : InteriorLife
    {
        public const int Customer = 0, Cashier = 1, Baker = 2, Butcher = 3, Stocker = 4;
        public const int MaxCustomers = 14, LaneLength = 3;
        public const int Basket = 1, Bag = 2, Box = 3;              // what is carried
        public const double PutDown = 1.2, PerItem = 1.1, PayTime = 2.4;          // at a till: the things go on the belt, one passes the scanner every so often, then one pays

        /// <summary>How many of the things of somebody who is paying have passed the scanner.</summary>
        public static int Scanned(RoomPerson p) { return Math.Max(0, Math.Min(p.Items, (int)((p.Stood - PutDown) / PerItem))); }

        /// <summary>Counted for the tests: customers who have paid, boxes put on the shelves.</summary>
        public int Served, Restocked;

        // who stands in line at each till, the one who pays first
        readonly List<RoomPerson>[] lanes = new List<RoomPerson>[MarketInterior.Lanes];
        readonly Dictionary<RoomPerson, int> errands = new Dictionary<RoomPerson, int>();          // how many places a shopper still wants to visit
        static readonly string[] Groups = { "shelf", "fridge", "veg", "bakery", "deli", "freezer", "promo" };
        static readonly int[] Weights = { 38, 18, 18, 9, 8, 5, 4 };
        double arrival = 0.5;

        public MarketLife(int variant, int seed) : base(MarketInterior.Make(variant), seed)
        {
            for (int k = 0; k < lanes.Length; k++) lanes[k] = new List<RoomPerson>();
            foreach (RoomSpot s in Room.SpotsOf("cashier")) Staff(Cashier, 6100 + s.Index * 211 + variant % 997, s);
            Staff(Baker, 2750 + variant % 991, Room.SpotsOf("baker")[0]);
            Staff(Butcher, 8800 + variant % 983, Room.SpotsOf("butcher")[0]);
            Staff(Butcher, 1290 + variant % 977, Room.SpotsOf("butcher")[2]);
            Staff(Stocker, 4040 + variant % 971, Room.SpotsOf("depot")[0]).State = "depot";
        }

        /// <summary>True while the market is open (more people come then).</summary>
        public static bool Open(double hour) { return hour >= 8.0 && hour < 22.0; }

        /// <summary>Who is paying at a till right now, or null.</summary>
        public RoomPerson Paying(int lane)
        {
            if (lanes[lane].Count == 0) return null;
            RoomPerson p = lanes[lane][0];
            return p.State == "pay" && p.Arrived ? p : null;
        }

        protected override string[] GuestPlaces { get { return new[] { "shelf", "veg", "fridge", "freezer", "promo" }; } }

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Open(hour) ? Between(2.5, 6.0) : Between(25, 45);
                if (People.FindAll(delegate(RoomPerson p) { return p.Role == Customer; }).Count < MaxCustomers) Arrive();
            }
            for (int k = 0; k < lanes.Length; k++) MoveUp(k);
        }

        void Arrive()
        {
            RoomPerson c = Come(Customer, 100 + Rng.Next(1 << 20));
            errands[c] = 2 + Rng.Next(4);
            if (Rng.NextDouble() < 0.7)
            {
                RoomSpot b = FreeSpot("basket");
                if (b != null && GoTo(c, b)) { c.State = "basket"; return; }
            }
            NextPlace(c);
        }

        /// <summary>The next thing on a shopper's list: another place, or the line at a till when the list is done.</summary>
        void NextPlace(RoomPerson c)
        {
            int left;
            errands.TryGetValue(c, out left);
            if (left <= 0 && c.Items > 0 && JoinLine(c)) return;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                RoomSpot s = FreeSpot(AGroup());
                if (s != null && s != c.Spot && GoTo(c, s)) { c.State = "shop"; return; }
            }
            if (c.Items == 0 || !JoinLine(c)) Drop(c);
        }

        string AGroup()
        {
            int total = 0;
            foreach (int w in Weights) total += w;
            int roll = Rng.Next(total);
            for (int k = 0; k < Groups.Length; k++) { roll -= Weights[k]; if (roll < 0) return Groups[k]; }
            return Groups[0];
        }

        /// <summary>Stands at the end of the shortest line; false when all of them are full.</summary>
        bool JoinLine(RoomPerson c)
        {
            int best = -1;
            for (int k = 0; k < lanes.Length; k++)
                if (lanes[k].Count < LaneLength && Holder(PlaceInLine(k, lanes[k].Count)) == null          // the one before may not have moved up yet
                    && (best < 0 || lanes[k].Count < lanes[best].Count)) best = k;
            if (best < 0) return false;
            if (!GoTo(c, PlaceInLine(best, lanes[best].Count))) return false;
            lanes[best].Add(c);
            c.State = lanes[best].Count == 1 ? "pay" : "line";
            return true;
        }

        RoomSpot PlaceInLine(int lane, int at) { return at == 0 ? Room.SpotsOf("pay")[lane] : Room.SpotsOf("queue")[lane * 2 + at - 1]; }

        /// <summary>The line closes up: everybody goes to the place before them as soon as it is free.</summary>
        void MoveUp(int lane)
        {
            List<RoomPerson> line = lanes[lane];
            line.RemoveAll(delegate(RoomPerson p) { return p.Gone || p.Leaving; });
            for (int k = 0; k < line.Count; k++)
            {
                RoomSpot want = PlaceInLine(lane, k);
                if (line[k].Spot == want || Holder(want) != null) continue;
                if (GoTo(line[k], want)) line[k].State = k == 0 ? "pay" : "line";
            }
        }

        void Drop(RoomPerson c) { errands.Remove(c); Leave(c); }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Baker) { Bake(p); return; }
            if (p.Role == Butcher) { Serve(p); return; }
            if (p.Role == Stocker) { Stock(p); return; }
            if (p.Role != Customer) return;
            if (p.Stood > 150) { Drop(p); return; }                   // nobody stays for ever
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "basket":
                    if (fresh) { p.Wait = 1.2; return; }
                    if (p.Wait > 0) return;
                    p.Carry = Basket;
                    NextPlace(p);
                    return;
                case "shop":
                    if (fresh) { p.Wait = Between(3, 7); return; }
                    if (p.Wait > 0) return;
                    p.Items += p.Spot.Group != "veg" && Rng.NextDouble() < 0.3 ? 2 : 1;          // now and then two of a thing
                    int left;
                    errands.TryGetValue(p, out left);
                    errands[p] = left - 1;
                    if (p.Spot.Group == "veg" && Rng.NextDouble() < 0.6)                  // loose fruit is weighed
                    {
                        RoomSpot scale = FreeSpot("scale");
                        if (scale != null && GoTo(p, scale)) { p.State = "weigh"; return; }
                    }
                    NextPlace(p);
                    return;
                case "weigh":
                    if (fresh) { p.Wait = Between(2, 3.5); return; }
                    if (p.Wait > 0) return;
                    NextPlace(p);
                    return;
                case "pay":
                    if (p.Spot.Group != "pay") return;
                    if (fresh) { p.Wait = PutDown + p.Items * PerItem + PayTime + Between(0, 0.8); p.Carry = 0; return; }
                    if (p.Wait > 0) return;
                    Served++;
                    p.Carry = Bag;
                    foreach (List<RoomPerson> line in lanes) line.Remove(p);
                    Drop(p);
                    return;
            }
        }

        void Bake(RoomPerson b)
        {
            if (b.Wait > 0) return;
            b.Face = b.Face == Heading.South ? Heading.North : Heading.South;            // turns to the rack and back
            b.Wait = b.Face == Heading.South ? Between(9, 18) : Between(3, 6);
        }

        void Serve(RoomPerson b)
        {
            if (!b.Arrived) return;
            if (b.Wait <= 0 && b.Stood < 0.25) { b.Wait = Between(10, 25); return; }
            if (b.Wait > 0) return;
            RoomSpot s = FreeSpot("butcher");
            if (s != null) GoTo(b, s);
        }

        void Stock(RoomPerson p)
        {
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < 0.25;
            if (p.State == "restock")
            {
                if (fresh) { p.Wait = Between(6, 10); return; }
                if (p.Wait > 0) return;
                Restocked++;
                p.Carry = 0;
                if (GoTo(p, Room.SpotsOf("depot")[0])) p.State = "depot";
                return;
            }
            if (fresh) { p.Wait = Between(5, 12); return; }
            if (p.Wait > 0) return;
            double roll = Rng.NextDouble();
            RoomSpot s = FreeSpot(roll < 0.6 ? "shelf" : (roll < 0.8 ? "fridge" : "veg"));
            if (s == null) return;
            p.Carry = Box;
            if (GoTo(p, s)) p.State = "restock"; else p.Carry = 0;
        }
    }
}
