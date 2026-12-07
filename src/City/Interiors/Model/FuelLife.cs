// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the shop of a fuel station, open round the clock: people take things from the shelves and the fridges and pay; in the big shop some have a coffee at a table or go to the
    /// toilets; one or two at the tills, a barista in the day, somebody who fills the shelves. Counted for the tests: payments, coffees, visits to the toilets, boxes put away.
    /// </summary>
    sealed class FuelLife : InteriorLife
    {
        public const int Customer = 0, Cashier = 1, Barista = 2, Stocker = 3;
        public const int Bag = 2, Cup = 9, Box = 3;

        public readonly int Variant;
        public int Payments, Coffees, Toilets, Stocked;

        readonly RoomPerson[] tills;
        RoomPerson barista, stocker;
        double arrival = 1.5;
        int stockStep;
        bool primed;

        public FuelLife(int variant, int seed) : base(FuelInterior.Make(variant), seed)
        {
            Variant = variant == 0 ? 0 : 1;
            tills = new RoomPerson[Room.SpotsOf("till").Count];
        }

        public int Most { get { return Variant == 0 ? 4 : 11; } }
        protected override string[] GuestPlaces { get { return new[] { "coffee", "shelf" }; } }

        static bool Dead(RoomPerson p) { return p == null || p.Gone || p.Leaving; }
        static bool Night(double hour) { return hour >= 23 || hour < 6; }
        int Customers() { return People.FindAll(delegate(RoomPerson p) { return p.Role == Customer && p.Guest == null && !p.Leaving; }).Count; }

        RoomPerson Keep(RoomPerson p, bool on, int role, RoomSpot s, int style)
        {
            if (Dead(p)) p = null;
            if (!on) { if (p != null) { p.Carry = 0; Leave(p); } return null; }
            if (p != null) return p;
            if (s == null || Holder(s) != null) return null;
            if (Time < 1.0) return Staff(role, style, s);
            RoomPerson q = Come(role, style);
            if (!GoTo(q, s)) { Leave(q); return null; }
            return q;
        }

        void KeepStaff(double hour)
        {
            for (int k = 0; k < tills.Length; k++) tills[k] = Keep(tills[k], k == 0 || !Night(hour) && hour >= 7 && hour < 21, Cashier, Room.SpotsOf("till")[k], 7800 + Variant * 41 + k);
            if (Variant == 0) return;
            barista = Keep(barista, hour >= 6.5 && hour < 22, Barista, Room.SpotsOf("barista")[0], 7901);
            bool shift = hour >= 9 && hour < 17;
            if (Dead(stocker)) { stocker = null; stockStep = 0; }
            if (shift && stocker == null) { stocker = Come(Stocker, 7911); stockStep = 0; stocker.Wait = 2; }
            else if (!shift && stocker != null) { stocker.Carry = 0; Leave(stocker); stocker = null; }
        }

        // the one who fills the shelves: takes a box at the door, carries it to a shelf, puts the things out
        void Stock(RoomPerson p)
        {
            if (p.Wait > 0) return;
            if (stockStep == 0)
            {
                RoomSpot s = FreeSpot("shelf");
                if (s == null) { p.Wait = 3; return; }
                p.Carry = Box;
                if (GoTo(p, s)) stockStep = 1; else p.Wait = 3;
            }
            else if (stockStep == 1)
            {
                if (!p.Arrived) return;
                p.Wait = Between(6, 12); stockStep = 2;
            }
            else { p.Carry = 0; Stocked++; stockStep = 0; p.Wait = Between(10, 30); }
        }

        void Arrive()
        {
            if (Customers() >= Most) return;
            RoomPerson p = Come(Customer, 300 + Rng.Next(1 << 20));
            p.Items = Rng.Next(100) < 35 ? 0 : 1 + Rng.Next(Variant == 0 ? 2 : 3);          // how many things they take before paying
            p.State = "next"; p.Wait = 0.4;
        }

        protected override void Think(double dt, double hour)
        {
            KeepStaff(hour);
            if (!primed)
            {
                primed = true;
                int n = Night(hour) ? 0 : (Variant == 0 ? 1 : 5);
                for (int k = 0; k < n; k++)
                {
                    RoomSpot s = FreeSpot(k % 3 == 2 && Variant == 1 ? "seat" : "shelf");
                    if (s == null) continue;
                    RoomPerson p = Staff(Customer, 300 + Rng.Next(1 << 20), s);
                    p.State = s.Group == "seat" ? "sit" : "look"; p.Wait = Between(3, 20); p.Items = 1;
                }
            }
            arrival -= dt;
            if (arrival > 0) return;
            bool rush = hour >= 7 && hour < 9.5 || hour >= 16.5 && hour < 19.5;
            arrival = Night(hour) ? Between(40, 90) : (rush ? Between(4, 10) : Between(8, 18));
            if (Variant == 0) arrival *= 1.8;
            Arrive();
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        void Out(RoomPerson p) { p.State = "gone"; Leave(p); }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Stocker) { Stock(p); return; }
            if (p.Role != Customer) return;
            switch (p.State)
            {
                case "next":
                    if (p.Wait > 0) return;
                    if (p.Items > 0)
                    {
                        if (To(p, Rng.Next(3) == 0 ? "fridge" : "shelf", "toshelf")) return;
                        p.Wait = 1.5; if (p.Stood > 30) p.Items = 0;
                    }
                    else if (!To(p, "pay", "topay")) { p.Wait = 1.5; if (p.Stood > 40) Out(p); }
                    break;
                case "toshelf":
                    if (p.Arrived) { p.State = "look"; p.Wait = Between(3, 8); }
                    break;
                case "look":
                    if (p.Wait > 0) return;
                    p.Items--; p.State = "next"; p.Wait = 0.2;
                    break;
                case "topay":
                    if (p.Arrived) { p.State = "paying"; p.Wait = Between(3, 6); }
                    break;
                case "paying":
                    if (p.Wait > 0) return;
                    Payments++;
                    if (Variant == 0)
                    {
                        if (Rng.Next(100) < 25 && To(p, "coffee", "tocoffee")) return;
                        p.Carry = Bag; Out(p); return;
                    }
                    {
                        int roll = Rng.Next(100);
                        if (roll < 30 && barista != null && To(p, "coffee", "tocoffee")) return;
                        if (roll < 45 && To(p, "wc", "towc")) return;
                        p.Carry = Bag; Out(p);
                    }
                    break;
                case "tocoffee":
                    if (p.Arrived) { p.State = "coffee"; p.Wait = Between(4, 8); }
                    break;
                case "coffee":
                    if (p.Wait > 0) return;
                    Coffees++; p.Carry = Cup;
                    if (Variant == 1 && Rng.Next(100) < 70 && To(p, "seat", "toseat")) return;
                    Out(p);
                    break;
                case "toseat":
                    if (p.Arrived) { p.State = "sit"; p.Wait = Between(14, 40); }
                    break;
                case "sit":
                    if (p.Wait > 0) return;
                    p.Carry = 0; Out(p);
                    break;
                case "towc":
                    if (p.Arrived) { p.State = "wc"; p.Wait = Between(8, 18); Toilets++; }
                    break;
                case "wc":
                    p.Alpha = 0;                                           // behind the door
                    if (p.Wait <= 0) Out(p);
                    break;
                case "visit": case "walk": break;
                default:
                    if (p.Stood > 60) Out(p);
                    break;
            }
        }
    }
}
