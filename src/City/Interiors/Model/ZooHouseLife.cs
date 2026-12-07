// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in one of the houses of the zoo: visitors come in while the zoo is open, look at one thing after another, rest and go; now and then a teacher brings a class that stands
    /// together at two places. In the clinic the vet and the assistants work, in the shop people browse, pay, drink and sit. A keeper goes about; at night only the keeper stays.
    /// </summary>
    sealed class ZooHouseLife : InteriorLife
    {
        public const int Visitor = 0, Keeper = 1, Vet = 2, Helper = 3, Cashier = 4, Barista = 5, Teacher = 6, Pupil = 7;
        public const int Bag = 2, Bucket = 3, Cup = 9;
        public const int Most = 20;
        public const double OpenFrom = 9, OpenTo = 18, FeedPeriod = 300, FeedLong = 70;

        public readonly int Variant;
        /// <summary>Counted for the tests.</summary>
        public int Looks, Sales, Drinks, Classes, Rounds;
        /// <summary>The time of day, seconds: the painter and the life read the same feeding times from it.</summary>
        public double Now;
        double arrival = 1, nextClass, classWait;
        int station = -1;
        readonly List<RoomPerson> pupils = new List<RoomPerson>();
        RoomPerson teacher;

        public ZooHouseLife(int variant, int seed) : base(ZooHouseInterior.Make(variant), seed)
        {
            Variant = Room.Variant;
            nextClass = Between(5, 60);
        }

        public static bool Feeding(double seconds, double hour) { return hour >= OpenFrom && hour < OpenTo && seconds % FeedPeriod < FeedLong; }

        protected override string[] GuestPlaces { get { return Variant == ZooHouseInterior.Shop ? new[] { "seat", "browse" } : new[] { "look", "bench" }; } }

        public int Visitors
        {
            get
            {
                int n = 0;
                foreach (RoomPerson p in People) if (p.Role == Visitor && !p.Leaving) n++;
                return n;
            }
        }

        int Count(int role)
        {
            int n = 0;
            foreach (RoomPerson p in People) if (p.Role == role && !p.Leaving) n++;
            return n;
        }

        // brings somebody who works here: already at the place at the start of a day, through the door later
        void Hire(int role, string group, int style)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null) return;
            if (Time < 1) { Staff(role, style, s).State = "work"; return; }
            RoomPerson p = Come(role, style);
            p.State = "work";
            if (!GoTo(p, s)) Remove(p);
        }

        void Crew(bool working)
        {
            if (Count(Keeper) == 0) Hire(Keeper, "work", 900 + Variant * 61);
            if (!working) return;
            if (Variant == ZooHouseInterior.Clinic)
            {
                if (Count(Vet) == 0) Hire(Vet, "vet", 1700);
                if (Count(Helper) == 0) { Hire(Helper, "help", 1800); Hire(Helper, "food", 1900); }
            }
            else if (Variant == ZooHouseInterior.Shop)
            {
                if (Count(Cashier) == 0) Hire(Cashier, "cashier", 2100);
                if (Count(Barista) == 0) { Hire(Barista, "barista", 2200); Hire(Barista, "barista", 2300); }
            }
        }

        protected override void Think(double dt, double hour)
        {
            Now = hour * 3600.0;
            bool open = hour >= OpenFrom && hour < OpenTo, working = hour >= OpenFrom - 1 && hour < OpenTo + 0.5;
            Crew(working);
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Between(2.5, 7);
                if (open && Visitors < Most)
                {
                    RoomPerson p = Come(Visitor, 100 + Rng.Next(1 << 20));
                    p.Kid = Rng.NextDouble() < 0.3; p.State = "next";
                    p.Items = 2 + Rng.Next(5);
                    p.Carry = Rng.NextDouble() < 0.15 ? Bag : 0;
                }
            }
            Class(dt, hour);
        }

        // a class: the teacher leads, the pupils follow to the same station; when all have arrived they listen a while, then go on
        void Class(double dt, double hour)
        {
            if (Variant > ZooHouseInterior.Aviary) return;
            if (teacher == null)
            {
                nextClass -= dt;
                if (nextClass > 0 || hour < 9.5 || hour >= 16.5) return;
                teacher = Come(Teacher, 300 + Rng.Next(1000)); teacher.State = "class";
                pupils.Clear();
                for (int k = 0; k < ZooHouseInterior.ClassSize; k++)
                {
                    RoomPerson c = Come(Pupil, 4000 + Rng.Next(1 << 16));
                    c.Kid = true; c.State = "class";
                    pupils.Add(c);
                }
                station = -1; classWait = 0; Classes++;
                Onward();
                return;
            }
            bool moving = teacher.Way.Count > 0 || (teacher.Spot != null && !teacher.Arrived);
            foreach (RoomPerson c in pupils) if (c.Way.Count > 0 || (c.Spot != null && !c.Arrived)) moving = true;
            if (moving) return;
            classWait -= dt;
            if (classWait > 0 && hour < OpenTo) return;
            Onward();
        }

        void Onward()
        {
            station++;
            if (station >= ZooHouseInterior.Stations)
            {
                Leave(teacher);
                foreach (RoomPerson c in pupils) Leave(c);
                teacher = null; pupils.Clear();
                nextClass = Between(90, 240);
                return;
            }
            // the second station is the other of the two
            List<RoomSpot> lead = Room.SpotsOf("lead" + station), group = Room.SpotsOf("group" + station);
            if (!GoTo(teacher, lead[0])) teacher.Wait = 1;
            for (int k = 0; k < pupils.Count && k < group.Count; k++) GoTo(pupils[k], group[k]);
            classWait = Between(18, 30);
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            bool moving = p.Way.Count > 0 || (p.Spot != null && !p.Arrived);
            bool open = hour >= OpenFrom && hour < OpenTo, working = hour >= OpenFrom - 1 && hour < OpenTo + 0.5;
            if (p.Role == Teacher || p.Role == Pupil)
            {
                // looked after by Class; whoever has somehow been left behind goes
                if (p != teacher && !pupils.Contains(p)) Leave(p);
                return;
            }
            if (p.Role != Visitor)
            {
                if (moving) return;
                if (!working && p.Role != Keeper) { Leave(p); return; }
                if (p.Wait > 0) return;
                if (p.Role == Keeper)
                {
                    p.Carry = Rng.NextDouble() < 0.4 ? Bucket : 0;
                    if (To(p, "work", "work")) Rounds++;
                    p.Wait = Between(8, 22);
                }
                else if (p.Role == Vet) { if (Rng.NextDouble() < 0.7 || !To(p, "desk", "work")) To(p, "vet", "work"); p.Wait = Between(25, 60); }
                else if (p.Role == Helper) { if (!To(p, Rng.NextDouble() < 0.5 ? "help" : "food", "work")) p.Wait = 2; else p.Wait = Between(10, 30); }
                else p.Wait = 10;
                return;
            }
            if (p.Guest != null) return;
            if (!open) { if (!moving) Leave(p); return; }
            if (moving) return;
            if (Variant == ZooHouseInterior.Shop) { Shop(p); return; }
            if (p.Wait > 0) return;
            if (p.State == "looking") { Looks++; p.Items--; }
            if (p.Items <= 0) { Leave(p); return; }
            if (Rng.NextDouble() < 0.12 && To(p, "bench", "resting")) { p.Wait = Between(10, 30); return; }
            if (To(p, "look", "looking")) { p.Wait = Between(5, 15); return; }
            p.State = "next"; p.Wait = 2;
            if (p.Stood > 20) Leave(p);
        }

        void Shop(RoomPerson p)
        {
            switch (p.State)
            {
                case "next":
                    if (p.Style % 2 == 0) { if (To(p, "browse", "browsing")) { p.Wait = Between(4, 10); return; } }
                    else if (To(p, "barq", "ordering")) return;
                    if (p.Stood > 25) Leave(p);
                    return;
                case "browsing":
                    if (p.Wait > 0) return;
                    p.Items--;
                    if (p.Items > 2 && To(p, "browse", "browsing")) { p.Wait = Between(4, 10); return; }
                    if (Rng.NextDouble() < 0.65) { if (To(p, "till", "paying")) return; p.Wait = 3; return; }
                    Leave(p);
                    return;
                case "paying":
                    if (p.Stood < 3.5) return;
                    Sales++; p.Carry = Bag;
                    Leave(p);
                    return;
                case "ordering":
                    if (p.Stood < 4) return;
                    if (To(p, "seat", "drinking")) { Drinks++; p.Carry = Cup; p.Wait = Between(20, 60); return; }
                    if (p.Stood > 30) Leave(p);
                    return;
                case "drinking":
                    if (p.Wait > 0) return;
                    p.Carry = 0;
                    if (Rng.NextDouble() < 0.3 && To(p, "browse", "browsing")) { p.Wait = Between(4, 10); return; }
                    Leave(p);
                    return;
                default:
                    p.State = "next";
                    return;
            }
        }
    }
}
