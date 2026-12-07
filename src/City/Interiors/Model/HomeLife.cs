// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The people of a flat and their day (docs/rework/10): they sleep at night, have breakfast, go out (to work, to school) and come back, cook, eat, watch television, wash,
    /// and go to bed. An old person stays at home. When the room is first looked at, everybody who should be in is already where the hour puts them.
    /// </summary>
    sealed class HomeLife : InteriorLife
    {
        public const int Adult = 0, Child = 1, Elder = 2;
        public readonly int Key;
        public readonly int Count;
        readonly int[] roles;
        readonly double[] shift;                   // minutes each person is early or late
        readonly bool[] started;

        public HomeLife(int key, int seed) : base(HomeInterior.Flat(key), seed)
        {
            Key = key; Count = Apartments.Residents(key);
            roles = new int[Count]; shift = new double[Count]; started = new bool[Count];
            for (int k = 0; k < Count; k++)
            {
                bool family = Count == 4;
                roles[k] = Count == 1 ? (key % 8 == 3 ? Elder : Adult) : (family && k >= 2 ? Child : Adult);
                shift[k] = Between(-25, 25) / 60.0;
            }
        }

        /// <summary>True when somebody of this role should be at home at the hour.</summary>
        public static bool Home(int role, double hour, double shiftHours)
        {
            double h = hour + shiftHours;
            if (role == Elder) return true;
            if (role == Child) return h < 7.7 || h >= 15.2;
            return h < 8.2 || h >= 17.8;
        }

        /// <summary>True when somebody is asleep at the hour.</summary>
        public static bool Asleep(int role, double hour, double shiftHours)
        {
            double h = hour + shiftHours;
            return role == Elder ? (h < 7.0 || h >= 21.5) : (role == Child ? (h < 6.8 || h >= 21.0) : (h < 6.9 || h >= 23.2));
        }

        RoomPerson Resident(int k) { return People.Find(delegate(RoomPerson p) { return p.Role >= 0 && p.Id > 0 && p.Style == StyleOf(k) && !p.Leaving; }); }
        int StyleOf(int k) { return Key * 977 + k * 313 + 11; }

        // somebody from the office who lives here sits on the sofa, reads at the shelf or eats
        protected override string[] GuestPlaces { get { return new[] { "sofa", "shelf", "eat" }; } }

        protected override void Think(double dt, double hour)
        {
            for (int k = 0; k < Count; k++)
            {
                RoomPerson p = Resident(k);
                bool should = Home(roles[k], hour, shift[k]);
                if (should && p == null)
                {
                    if (!started[k] && Time < 1.0) Place(k, hour);          // already there when the room is first made
                    else { p = Come(roles[k], StyleOf(k)); p.Kid = roles[k] == Child; p.State = "back"; started[k] = true; Next(p, hour); }
                }
                else if (!should && p != null && !p.Leaving) Leave(p);
                started[k] = true;
            }
        }

        // somebody who is in from the start: asleep, or at the place the hour puts them
        void Place(int k, double hour)
        {
            string group = Asleep(roles[k], hour, shift[k]) ? "bed" : Want(roles[k], hour, shift[k]);
            RoomSpot s = FreeSpot(group) ?? FreeSpot("sofa") ?? FreeSpot("eat");
            if (s == null) return;
            RoomPerson p = Staff(roles[k], StyleOf(k), s);
            p.Kid = roles[k] == Child; p.State = group; p.Wait = Between(20, 90);
        }

        // what somebody wants to do at an hour: the name of a group of places
        string Want(int role, double hour, double shiftHours)
        {
            double h = hour + shiftHours;
            if (Asleep(role, hour, shiftHours)) return "bed";
            double roll = Rng.NextDouble();
            if (h < 8.3) return roll < 0.5 ? "eat" : (roll < 0.7 ? "wash" : (roll < 0.85 ? "dress" : "cook"));
            if (role == Elder) return roll < 0.35 ? "sofa" : roll < 0.55 ? "eat" : roll < 0.7 ? "cook" : roll < 0.85 ? "shelf" : "wash";
            if (h >= 17.8 && h < 19.0) return roll < 0.45 ? "cook" : (roll < 0.7 ? "wash" : "sofa");
            if (h >= 19.0 && h < 20.5) return roll < 0.7 ? "eat" : "cook";
            if (role == Child && h < 19) return roll < 0.5 ? "desk" : (roll < 0.8 ? "sofa" : "eat");
            if (h >= 22) return roll < 0.4 ? "wash" : (roll < 0.6 ? "dress" : "sofa");
            return roll < 0.55 ? "sofa" : (roll < 0.7 ? "eat" : (roll < 0.8 ? "desk" : (roll < 0.9 ? "wash" : "shelf")));
        }

        void Next(RoomPerson p, double hour)
        {
            int k = IndexOf(p);
            string group = Want(p.Role, hour, k >= 0 ? shift[k] : 0);
            RoomSpot s = FreeSpot(group) ?? FreeSpot("sofa") ?? FreeSpot("eat");
            if (s != null && GoTo(p, s)) { p.State = group; p.Wait = group == "bed" ? Between(120, 400) : group == "wash" || group == "dress" ? Between(8, 20) : Between(25, 110); }
            else p.Wait = 5;
        }

        int IndexOf(RoomPerson p) { for (int k = 0; k < Count; k++) if (p.Style == StyleOf(k)) return k; return -1; }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            int k = IndexOf(p);
            bool sleepy = k >= 0 && Asleep(p.Role, hour, shift[k]);
            if (p.Arrived && p.Wait > 0 && !(sleepy && p.State != "bed") && !(p.State == "bed" && !sleepy)) return;
            Next(p, hour);
        }

        public bool Sleeping(RoomPerson p) { return p.Arrived && p.State == "bed" && p.Spot != null && p.Spot.Group == "bed"; }
    }

    /// <summary>The entrance of a block: neighbours come in, look in their mailbox, go to the stair or the lift, or wait on the bench; the porter is at the desk.</summary>
    sealed class EntranceLife : InteriorLife
    {
        public const int Neighbour = 0, Porter = 1;
        double arrival = 1.0;
        public int Mails;

        public EntranceLife(int design, int seed) : base(HomeInterior.Entrance(design), seed)
        {
            Staff(Porter, 8800 + design * 71, Room.SpotsOf("porter")[0]).State = "porter";
        }

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival > 0) return;
            bool busy = (hour >= 7 && hour < 9.5) || (hour >= 17 && hour < 20);
            arrival = busy ? Between(5, 12) : Between(20, 50);
            if (People.FindAll(delegate(RoomPerson q) { return q.Role == Neighbour; }).Count >= 6) return;
            RoomPerson p = Come(Neighbour, 100 + Rng.Next(1 << 20));
            RoomSpot s = FreeSpot("mail");
            if (s != null && GoTo(p, s)) { p.State = "mail"; return; }
            Leave(p);
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role == Porter || p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.Arrived && p.Wait > 0) return;
            if (p.State == "mail" && !p.Leaving) { if (p.Wait <= 0 && p.Carry == 0) { p.Carry = 2; Mails++; p.Wait = 3; return; } }
            if (p.State == "stairs" || p.State == "lift") { Release(p); p.Leaving = true; p.State = "up"; return; }          // goes up to a flat: gone from sight
            if (p.State == "mail" || p.State == "wait")
            {
                RoomSpot s = FreeSpot(Rng.Next(3) == 0 ? "wait" : (Rng.Next(2) == 0 ? "stairs" : "lift"));
                if (s != null && GoTo(p, s)) { p.State = s.Group; p.Wait = s.Group == "wait" ? Between(8, 25) : 1.5; return; }
                p.Wait = 3; return;
            }
            p.Carry = 0; Leave(p);
        }
    }
}
