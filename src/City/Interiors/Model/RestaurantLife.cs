// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in one of the three restaurants. A party (one to four people) comes in, is led to a free table, reads the menu, and a waiter comes and takes the order (a pair of waiters share
    /// the room); the order goes to the kitchen where a cook works the pans or the knife for a while; the waiter fetches the plates from the pass and brings them; the party eats, asks for the bill,
    /// pays and leaves. Single guests sit at the bar (or the sushi counter) and are given a drink. In the evening a pianist plays in the fine-dining hall. Counted for the tests:
    /// orders taken, meals served, bills paid, drinks, tunes.
    /// </summary>
    sealed class RestaurantLife : InteriorLife
    {
        public const int Guest = 0, Waiter = 1, Cook = 2, Host = 3, Musician = 4, Barman = 5, Chef = 6;
        public const int PostureStir = 1;
        public const int Tray = 9, Drink = 9;
        public const int MaxGuests = 26;

        public readonly int Variant;
        public int Orders, Meals, Bills, Drinks, Tunes;

        // stages of a party: 1 on the way to the table, 2 reading the menu, 3 waiting for a waiter, 4 ordering, 5 waiting in the kitchen, 6 waiting for the plates to come,
        // 7 eating, 8 waiting for the bill, 9 paying; for somebody at the bar: 11 waiting for the drink, 12 drinking
        sealed class Party
        {
            public readonly List<RoomPerson> Members = new List<RoomPerson>();
            public int Table = -1, Stage;
            public double Timer;
            public bool Bar, Ready, Claimed;
        }
        sealed class Task { public Party Party; public int Kind; }                 // Kind: 0 take the order, 1 bring the plates, 2 bring the bill
        sealed class Ticket { public Party Party; public bool Taken; }
        sealed class Waiting { public RoomPerson Person; public Task Task; public int Step; public double Timer; }
        sealed class Cooking { public RoomPerson Person; public Ticket Ticket; }

        readonly List<Party> parties = new List<Party>();
        readonly List<Task> tasks = new List<Task>();
        readonly List<Ticket> kitchen = new List<Ticket>();
        readonly List<Waiting> waiters = new List<Waiting>();
        readonly List<Cooking> cooks = new List<Cooking>();
        readonly double[] cleaning;
        RoomPerson host, chef, barman, pianist;
        double arrival = 1.0, tuneTimer;
        bool primed;

        public RestaurantLife(int variant, int seed) : base(RestaurantInterior.Make(variant), seed)
        {
            Variant = Math.Max(0, Math.Min(RestaurantInterior.Variants - 1, variant));
            cleaning = new double[RestaurantInterior.TableCount(Variant)];
        }

        public static double OpenFrom(int variant) { return variant == 2 ? 8.0 : 12.0; }
        public static double OpenTo(int variant) { return variant == 2 ? 22.0 : 23.0; }
        public bool Open(double hour) { return hour >= OpenFrom(Variant) && hour < OpenTo(Variant); }
        public bool Staffed(double hour) { return hour >= OpenFrom(Variant) - 0.8 && hour < OpenTo(Variant) + 0.4; }
        bool Evening(double hour) { return hour >= 18.0 && hour < 23.0; }

        protected override string[] GuestPlaces { get { return new[] { "bar", "pass" }; } }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }
        int Guests() { return Count(Guest); }

        /// <summary>What lies on the table: 0 nothing, 1 the menu and water, 2 the meal, 3 empty plates and the bill.</summary>
        public int Course(int table)
        {
            foreach (Party p in parties)
                if (p.Table == table && !p.Bar) return p.Stage <= 6 ? 1 : (p.Stage == 7 ? 2 : 3);
            return 0;
        }

        /// <summary>How many people sit at a table now.</summary>
        public int SeatedAt(int table)
        {
            foreach (Party p in parties) if (p.Table == table && !p.Bar) return p.Members.Count;
            return 0;
        }

        // ---------- the staff ----------

        RoomPerson Post(int role, string group, int index, int style)
        {
            List<RoomSpot> list = Room.SpotsOf(group);
            if (index >= list.Count) return null;
            RoomSpot s = list[index];
            if (Holder(s) != null) return null;
            if (Time < 1.0) return Staff(role, style, s);
            RoomPerson p = Come(role, style);
            if (!GoTo(p, s)) { Leave(p); return null; }
            return p;
        }

        static bool Dead(RoomPerson p) { return p == null || p.Gone || p.Leaving; }

        int Wanted(string group) { return Room.SpotsOf(group).Count; }

        void KeepStaff(double hour)
        {
            bool on = Staffed(hour);
            int cookCount = Math.Min(Wanted("cook"), 3);
            for (int k = cooks.Count - 1; k >= 0; k--) if (Dead(cooks[k].Person)) { if (cooks[k].Ticket != null) cooks[k].Ticket.Taken = false; cooks.RemoveAt(k); }
            for (int k = 0; k < cookCount; k++)
            {
                RoomSpot sp = Room.SpotsOf("cook")[k];
                bool mine = cooks.Exists(delegate(Cooking c) { return c.Person.Spot == sp; });
                if (on && !mine) { RoomPerson p = Post(Cook, "cook", k, 6100 + Variant * 311 + k * 17); if (p != null) { Cooking c = new Cooking(); c.Person = p; cooks.Add(c); } }
            }
            if (!on) foreach (Cooking c in cooks) if (c.Ticket == null && !Dead(c.Person)) { Leave(c.Person); }
            waiters.RemoveAll(delegate(Waiting w) { if (!Dead(w.Person)) return false; if (w.Task != null) { tasks.Insert(0, w.Task); } return true; });
            int waiterCount = Math.Min(Wanted("waiter"), Variant == 0 ? 2 : (Variant == 1 ? 2 : 1));
            if (on && waiters.Count < waiterCount)
            {
                for (int k = 0; k < Wanted("waiter") && waiters.Count < waiterCount; k++)
                {
                    RoomSpot sp = Room.SpotsOf("waiter")[k];
                    if (Holder(sp) != null || waiters.Exists(delegate(Waiting w) { return w.Person.Spot == sp; })) continue;
                    RoomPerson p = Post(Waiter, "waiter", k, 6200 + Variant * 313 + k * 19);
                    if (p != null) { Waiting w = new Waiting(); w.Person = p; waiters.Add(w); }
                }
            }
            else if (!on) foreach (Waiting w in waiters) if (w.Task == null) Leave(w.Person);
            if (Dead(host)) host = null;
            if (on && host == null) host = Post(Host, "host", 0, 6300 + Variant);
            else if (!on && host != null) { Leave(host); host = null; }
            if (Dead(chef)) chef = null;
            if (on && chef == null && Wanted("chef") > 0) chef = Post(Chef, "chef", 0, 6400 + Variant);
            else if (!on && chef != null) { Leave(chef); chef = null; }
            if (Dead(barman)) barman = null;
            if (on && barman == null && Wanted("barman") > 0) barman = Post(Barman, "barman", 0, 6500 + Variant);
            else if (!on && barman != null) { Leave(barman); barman = null; }
            if (Dead(pianist)) pianist = null;
            bool play = Variant == 0 && Evening(hour);
            if (play && pianist == null) pianist = Post(Musician, "music", 0, 6600);
            else if (!play && pianist != null) { Leave(pianist); pianist = null; }
        }

        // ---------- the guests ----------

        int FreeTable()
        {
            List<int> free = new List<int>();
            for (int k = 0; k < cleaning.Length; k++)
            {
                if (cleaning[k] > 0) continue;
                bool taken = false;
                foreach (Party p in parties) if (p.Table == k && !p.Bar) taken = true;
                if (!taken) free.Add(k);
            }
            return free.Count == 0 ? -1 : free[Rng.Next(free.Count)];
        }

        void Arrive()
        {
            bool bar = Wanted("bar") > 0 && Rng.Next(100) < 22;
            if (bar)
            {
                RoomSpot s = FreeSpot("bar");
                if (s != null)
                {
                    RoomPerson g = Come(Guest, 300 + Rng.Next(1 << 20));
                    if (GoTo(g, s)) { Party p = new Party(); p.Bar = true; p.Stage = 11; p.Members.Add(g); parties.Add(p); g.State = "bar"; return; }
                    Leave(g);
                    return;
                }
            }
            int table = FreeTable();
            if (table < 0) return;
            int roll = Rng.Next(100), size = roll < 22 ? 1 : (roll < 70 ? 2 : (roll < 85 ? 3 : 4));
            if (Variant != 2 && size == 1) size = 2;
            if (Guests() + size > MaxGuests) return;
            int[] order = { 0, 2, 1, 3 };
            List<RoomSpot> seats = Room.SpotsOf("t" + table);
            Party party = new Party(); party.Table = table; party.Stage = 1;
            for (int n = 0; n < size; n++)
            {
                RoomPerson g = Come(Guest, 300 + Rng.Next(1 << 20));
                if (!GoTo(g, seats[order[n]])) { Leave(g); continue; }
                g.State = "seat"; party.Members.Add(g);
            }
            if (party.Members.Count == 0) return;
            parties.Add(party);
        }

        void Prime(double hour)
        {
            primed = true;
            if (!Open(hour)) return;
            int[] order = { 0, 2, 1, 3 };
            for (int table = 0; table < cleaning.Length; table++)
            {
                if (Rng.Next(100) >= (hour >= 12.5 && hour < 15 || hour >= 19 && hour < 22 ? 55 : 28)) continue;
                int size = Variant == 2 && Rng.Next(100) < 30 ? 1 : 2 + (Rng.Next(100) < 35 ? 1 : 0) + (Rng.Next(100) < 10 ? 1 : 0);
                Party party = new Party(); party.Table = table; party.Stage = Rng.Next(100) < 70 ? 7 : 2; party.Timer = Between(8, 60);
                List<RoomSpot> seats = Room.SpotsOf("t" + table);
                for (int n = 0; n < size; n++)
                {
                    RoomPerson g = Staff(Guest, 300 + Rng.Next(1 << 20), seats[order[n]]);
                    g.State = "seat"; party.Members.Add(g);
                    if (party.Stage == 7) g.Carry = 0;
                }
                parties.Add(party);
            }
            for (int k = 0; k < Wanted("bar"); k++)
            {
                if (Rng.Next(100) >= 30) continue;
                RoomSpot s = Room.SpotsOf("bar")[k];
                if (Holder(s) != null) continue;
                RoomPerson g = Staff(Guest, 300 + Rng.Next(1 << 20), s);
                g.State = "bar"; g.Carry = Drink;
                Party p = new Party(); p.Bar = true; p.Stage = 12; p.Timer = Between(20, 100); p.Members.Add(g); parties.Add(p);
            }
        }

        void Done(Party p)
        {
            foreach (RoomPerson m in p.Members) if (!Dead(m)) { m.Carry = 0; Leave(m); }
            if (p.Table >= 0 && !p.Bar) cleaning[p.Table] = Between(14, 24);
            parties.Remove(p);
            tasks.RemoveAll(delegate(Task t) { return t.Party == p; });
            kitchen.RemoveAll(delegate(Ticket t) { return t.Party == p; });
        }

        bool AllSeated(Party p)
        {
            foreach (RoomPerson m in p.Members) if (!Dead(m) && !(m.Arrived && m.Sitting)) return false;
            return true;
        }

        void StepParty(Party p, double dt)
        {
            p.Members.RemoveAll(delegate(RoomPerson m) { return m.Gone; });
            if (p.Members.Count == 0) { parties.Remove(p); return; }
            if (p.Bar)
            {
                RoomPerson g = p.Members[0];
                if (Dead(g)) { parties.Remove(p); return; }
                if (!(g.Arrived && g.Sitting)) return;
                p.Timer -= dt;
                if (p.Stage == 11) { if (p.Timer < -4 && barman != null && barman.Arrived) { g.Carry = Drink; Drinks++; p.Stage = 12; p.Timer = Between(50, 140); } return; }
                if (p.Timer <= 0) { Bills++; Done(p); }
                return;
            }
            switch (p.Stage)
            {
                case 1: if (AllSeated(p)) { p.Stage = 2; p.Timer = Between(8, 18); } return;
                case 2: p.Timer -= dt; if (p.Timer <= 0) { p.Stage = 3; Task t = new Task(); t.Party = p; t.Kind = 0; tasks.Add(t); } return;
                case 4: p.Timer -= dt; if (p.Timer <= 0) { Orders++; p.Stage = 5; Ticket k = new Ticket(); k.Party = p; kitchen.Add(k); } return;
                case 7: p.Timer -= dt; if (p.Timer <= 0) { p.Stage = 8; Task t = new Task(); t.Party = p; t.Kind = 2; tasks.Add(t); } return;
                case 9: p.Timer -= dt; if (p.Timer <= 0) { Bills++; Done(p); } return;
            }
        }

        // ---------- the kitchen: a cook takes the oldest ticket and works the pans for a while ----------

        void StepCook(Cooking c, double dt)
        {
            RoomPerson p = c.Person;
            if (Dead(p) || !p.Arrived) return;
            if (c.Ticket == null)
            {
                p.Posture = 0;
                foreach (Ticket t in kitchen) if (!t.Taken) { t.Taken = true; c.Ticket = t; p.Posture = PostureStir; p.Wait = Variant == 1 ? Between(12, 20) : Between(18, 32); break; }
                return;
            }
            if (p.Wait > 0) return;
            p.Posture = 0;
            Party party = c.Ticket.Party;
            kitchen.Remove(c.Ticket); c.Ticket = null;
            if (parties.Contains(party)) { party.Ready = true; party.Stage = 6; Task t = new Task(); t.Party = party; t.Kind = 1; tasks.Add(t); }
        }

        // ---------- the waiters ----------

        void StepWaiter(Waiting w, double dt)
        {
            RoomPerson p = w.Person;
            if (Dead(p)) return;
            if (w.Task == null)
            {
                if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
                foreach (Task t in tasks)
                {
                    if (t.Party.Claimed) continue;
                    if (t.Kind == 1 && !t.Party.Ready) continue;
                    w.Task = t; t.Party.Claimed = true; w.Step = 0; w.Timer = 0;
                    tasks.Remove(t);
                    Begin(w);
                    return;
                }
                if (p.Spot != null && p.Spot.Group != "waiter" && p.Arrived && p.Stood > 3) { RoomSpot free = FreeSpot("waiter"); if (free != null) GoTo(p, free); }
                return;
            }
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            Party party = w.Task.Party;
            if (!parties.Contains(party)) { Finish(w); return; }
            RoomSpot svc = Room.SpotsOf("svc" + party.Table)[0];
            switch (w.Task.Kind)
            {
                case 0:                                                       // at the table: takes the order
                    if (w.Step == 0) { w.Step = 1; party.Stage = 4; party.Timer = Between(9, 16); return; }
                    if (party.Stage == 4) return;
                    Finish(w); return;
                case 1:                                                       // plates from the pass, then to the table
                    if (w.Step == 0) { w.Step = 1; w.Timer = 2.5; return; }
                    if (w.Step == 1) { w.Timer -= dt; if (w.Timer > 0) return; p.Carry = Tray; if (GoTo(p, svc)) w.Step = 2; else { p.Carry = 0; Finish(w); } return; }
                    if (w.Step == 2) { w.Step = 3; w.Timer = 3.0; return; }
                    w.Timer -= dt; if (w.Timer > 0) return;
                    p.Carry = 0; party.Stage = 7; party.Timer = Variant == 2 ? Between(40, 90) : Between(60, 130); Meals++;
                    Finish(w); return;
                default:                                                      // the bill
                    if (w.Step == 0) { w.Step = 1; party.Stage = 9; party.Timer = Between(6, 10); return; }
                    if (party.Stage == 9) return;
                    Finish(w); return;
            }
        }

        void Begin(Waiting w)
        {
            Party party = w.Task.Party;
            RoomPerson p = w.Person;
            if (w.Task.Kind == 1)
            {
                RoomSpot pass = FreeSpot("pass");
                if (pass == null) pass = Room.SpotsOf("pass")[0];
                if (!GoTo(p, pass)) { tasks.Insert(0, w.Task); w.Task.Party.Claimed = false; w.Task = null; }
                return;
            }
            RoomSpot svc = Room.SpotsOf("svc" + party.Table)[0];
            if (!GoTo(p, svc)) { tasks.Insert(0, w.Task); party.Claimed = false; w.Task = null; }
        }

        void Finish(Waiting w)
        {
            if (w.Task != null) w.Task.Party.Claimed = false;
            w.Task = null; w.Step = 0;
            RoomSpot home = FreeSpot("waiter");
            if (home != null) GoTo(w.Person, home);
        }

        // ---------- the day ----------

        protected override void Think(double dt, double hour)
        {
            if (!primed) { KeepStaff(hour); Prime(hour); }
            KeepStaff(hour);
            for (int k = 0; k < cleaning.Length; k++) if (cleaning[k] > 0) cleaning[k] -= dt;
            foreach (Party p in parties.ToArray()) StepParty(p, dt);
            foreach (Cooking c in cooks.ToArray()) StepCook(c, dt);
            foreach (Waiting w in waiters.ToArray()) StepWaiter(w, dt);
            if (pianist != null && pianist.Arrived) { tuneTimer -= dt; if (tuneTimer <= 0) { Tunes++; tuneTimer = 12; } }
            arrival -= dt;
            if (arrival <= 0)
            {
                bool busy = hour >= 12.5 && hour < 15 || hour >= 19 && hour < 22;
                bool receiving = Open(hour) && hour < OpenTo(Variant) - 1.0;
                arrival = receiving ? (busy ? Between(22, 50) : Between(45, 100)) : Between(60, 120);
                if (receiving) Arrive();
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour) { }

        protected override void ActGuest(RoomPerson p, double dt) { base.ActGuest(p, dt); }
    }
}
