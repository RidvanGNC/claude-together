// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the car gallery. It is open from nine to seven: a salesman at the desk of the sales office, another who walks the floor, a receptionist, and a mechanic in the
    /// service corner. A customer comes in, perhaps asks at the reception, looks at one car after the other (the salesman on the floor comes over to the one who looks for long and
    /// they talk about it), reads the price, and some sit down at the desk of the office to talk about buying; some have a coffee. At night the showroom is dark and empty.
    /// </summary>
    sealed class GalleryLife : InteriorLife
    {
        public const int Customer = 0, Sales = 1, Reception = 2, Mechanic = 3;
        public const int Tray = 9;
        public const int MaxCustomers = 12;

        /// <summary>Counted for the tests: cars looked at, prices read, talks with a salesman on the floor, deals talked over at the desk, coffees.</summary>
        public int Looks, Reads, Talks, Deals, Coffees;

        RoomPerson desk, floorman, receptionist, mechanic;
        double arrival = 1.0, toolsIn = 30;
        bool primed;

        public GalleryLife(int seed) : base(GalleryInterior.Make(), seed) { }

        public static bool Open(double hour) { return hour >= 9.0 && hour < 19.0; }
        public static bool Staffed(double hour) { return hour >= 8.7 && hour < 19.3; }

        protected override string[] GuestPlaces { get { return new[] { "look", "read", "lounge" }; } }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        // ---------- the staff ----------

        RoomPerson Post(int role, string group, int style, int index)
        {
            RoomSpot s = Room.SpotsOf(group)[index];
            if (Holder(s) != null) return null;
            if (Time < 1.0) return Staff(role, style, s);
            RoomPerson p = Come(role, style);
            if (!GoTo(p, s)) { Leave(p); return null; }
            return p;
        }

        static bool Absent(RoomPerson p) { return p == null || p.Gone || p.Leaving; }

        void KeepStaff(double hour)
        {
            bool on = Staffed(hour);
            if (Absent(desk)) desk = null; if (Absent(floorman)) floorman = null; if (Absent(receptionist)) receptionist = null; if (Absent(mechanic)) mechanic = null;
            if (on)
            {
                if (desk == null) desk = Post(Sales, "salesdesk", 6101, 0);
                if (floorman == null) { floorman = Post(Sales, "sfloor", 6211, 0); if (floorman != null) floorman.State = ""; }
                if (receptionist == null) receptionist = Post(Reception, "receptstaff", 6301, 0);
                if (mechanic == null) { mechanic = Post(Mechanic, "mech", 6401, 0); if (mechanic != null) mechanic.State = ""; }
            }
            else
            {
                if (desk != null) { Leave(desk); desk = null; }
                if (floorman != null) { Leave(floorman); floorman = null; }
                if (receptionist != null) { Leave(receptionist); receptionist = null; }
                if (mechanic != null) { Leave(mechanic); mechanic = null; }
            }
        }

        // ---------- the customers ----------

        void Arrive()
        {
            RoomPerson p = Come(Customer, 300 + Rng.Next(1 << 20));
            p.Items = 0; p.Ticket = 0;
            if (Rng.Next(100) < 35 && To(p, "recept", "recept")) return;
            if (!NextLook(p)) Leave(p);
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state; p.Ticket = 0;
            return true;
        }

        bool NextLook(RoomPerson p)
        {
            for (int tries = 0; tries < 6; tries++) if (To(p, "look", "view")) return true;
            return false;
        }

        void Prime(double hour)
        {
            primed = true;
            if (!Open(hour)) return;
            int n = hour >= 10 && hour < 18 ? 4 : 2;
            for (int k = 0; k < n; k++)
            {
                RoomSpot s = FreeSpot("look");
                if (s == null) break;
                RoomPerson p = Staff(Customer, 300 + Rng.Next(1 << 20), s);
                p.State = "view"; p.Wait = Between(4, 22); p.Items = Rng.Next(2);
            }
        }

        // ---------- the day ----------

        protected override void Think(double dt, double hour)
        {
            if (!primed) { KeepStaff(hour); Prime(hour); }
            KeepStaff(hour);
            arrival -= dt;
            if (arrival <= 0)
            {
                bool busy = hour >= 10.5 && hour < 17.5;
                arrival = Open(hour) && hour < 18.4 ? (busy ? Between(14, 32) : Between(30, 70)) : Between(60, 120);
                if (Open(hour) && hour < 18.4 && Count(Customer) < MaxCustomers) Arrive();
            }
            StepFloorman();
            StepMechanic(dt);
        }

        // the salesman on the floor goes to the one who has looked at a car for a while
        void StepFloorman()
        {
            RoomPerson f = floorman;
            if (f == null || f.Leaving) return;
            if (f.Way.Count > 0 || (f.Spot != null && !f.Arrived)) return;
            if (f.State == "guide")
            {
                if (f.Wait > 0) return;
                f.State = ""; GoTo(f, FreeSpot("sfloor") ?? Room.SpotsOf("sfloor")[0]);
                return;
            }
            if (f.State == "toguide") { f.State = "guide"; f.Wait = Between(16, 26); Talks++; return; }
            if (!f.Arrived) return;
            foreach (RoomPerson p in People)
            {
                if (p.Role != Customer || p.Leaving || p.State != "view" || !p.Arrived || p.Ticket != 0 || p.Stood < 5) continue;
                int idx = Room.SpotsOf("look").IndexOf(p.Spot);
                if (idx < 0) continue;
                RoomSpot s = Room.SpotsOf("sales")[idx];
                if (Holder(s) != null) continue;
                if (GoTo(f, s)) { f.State = "toguide"; p.Ticket = 1; p.Wait = Math.Max(p.Wait, 22); return; }
            }
        }

        void StepMechanic(double dt)
        {
            RoomPerson m = mechanic;
            if (m == null || m.Leaving) return;
            if (m.Way.Count > 0 || (m.Spot != null && !m.Arrived)) return;
            toolsIn -= dt;
            if (m.State == "tools") { if (m.Wait > 0) return; m.State = ""; GoTo(m, Room.SpotsOf("mech")[0]); toolsIn = Between(25, 50); return; }
            if (toolsIn <= 0 && m.Arrived && GoTo(m, Room.SpotsOf("tools")[0])) { m.State = "tools"; m.Wait = Between(5, 8); }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Customer) return;
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (!p.Arrived) return;
            if (!Open(hour) && p.State != "leave") { p.Carry = 0; Leave(p); return; }
            if (p.Stood > 260) { Leave(p); return; }
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "recept":
                    if (fresh) { p.Wait = Between(3, 6); return; }
                    if (p.Wait > 0) return;
                    if (!NextLook(p)) Leave(p);
                    return;
                case "view":
                    if (fresh) { p.Wait = Between(10, 26); return; }
                    if (p.Wait > 0) return;
                    Looks++;
                    if (Rng.Next(100) < 62 && To(p, "read", "read")) return;
                    Next(p);
                    return;
                case "read":
                    if (fresh) { p.Wait = Between(5, 10); return; }
                    if (p.Wait > 0) return;
                    Reads++;
                    Next(p);
                    return;
                case "deal":
                    if (fresh) { p.Wait = Between(40, 85); return; }
                    if (p.Wait > 0) return;
                    Deals++;
                    if (Rng.Next(100) < 30 && To(p, "coffee", "coffee")) return;
                    Leave(p);
                    return;
                case "coffee":
                    if (fresh) { p.Wait = Between(4, 7); p.Carry = Tray; return; }
                    if (p.Wait > 0) return;
                    Coffees++; p.Carry = 0;
                    Leave(p);
                    return;
                case "lounge":
                    if (fresh) { p.Wait = Between(14, 30); return; }
                    if (p.Wait > 0) return;
                    Next(p);
                    return;
            }
        }

        // after a car: another one, a rest on the bench, a talk at the office desk, a coffee or the way out
        void Next(RoomPerson p)
        {
            p.Items++; p.Ticket = 0;
            int target = 1 + (p.Style & 3) % 3;
            if (p.Items < target)
            {
                if (Rng.Next(100) < 14 && To(p, "lounge", "lounge")) return;
                if (NextLook(p)) return;
            }
            int roll = Rng.Next(100);
            if (roll < 30 && desk != null && desk.Arrived && To(p, "client", "deal")) return;
            if (roll < 48 && To(p, "coffee", "coffee")) return;
            Leave(p);
        }
    }
}
