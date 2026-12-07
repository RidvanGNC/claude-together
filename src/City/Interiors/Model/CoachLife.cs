// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the hall of the coach terminal. Travellers come in for a coach of the same timetable as the platforms outside (<see cref="CoachShow"/>), buy a ticket at the office of its
    /// company or at a machine, wait on a bench or over tea, leave a bag, use the toilets or the prayer room, and go out to the platform before their coach leaves. Others have just
    /// arrived and pass through. Clerks, the left-luggage keeper, the tea bar, the newsstand, information and a guard work there.
    /// </summary>
    sealed class CoachHallLife : InteriorLife
    {
        public const int Traveller = 0, Clerk = 1, Info = 2, Barista = 3, Keeper = 4, Seller = 5, Guard = 6;
        public const int Bag = 2, Case = 8, Cup = 9;
        public const double GoBefore = 55;                              // seconds before the coach leaves that one goes out to it

        /// <summary>Counted for the tests.</summary>
        public int Tickets, Teas, Washed, Prayed, Left, Boarded, Passed;
        readonly List<Away> away = new List<Away>();
        readonly Dictionary<RoomPerson, double> departs = new Dictionary<RoomPerson, double>();
        double time, arrival = 0.4, now;

        public CoachHallLife(int seed) : base(CoachInterior.Make(), seed)
        {
            foreach (RoomSpot s in Room.SpotsOf("clerk")) Staff(Clerk, 700 + s.Index * 131, s);
            foreach (RoomSpot s in Room.SpotsOf("barista")) Staff(Barista, 1700 + s.Index * 151, s);
            Staff(Seller, 2700, Room.SpotsOf("seller")[0]);
            Staff(Info, 3700, Room.SpotsOf("info")[0]);
            Staff(Keeper, 4700, Room.SpotsOf("keeper")[0]);
            Staff(Guard, 5700, Room.SpotsOf("guard")[0]);
        }

        public int Most { get { double hour = now / 3600.0; return hour >= 0.5 && hour < 5.5 ? 8 : (hour >= 17 && hour < 22 ? 40 : 30); } }

        public int Travellers
        {
            get
            {
                int n = away.Count;
                foreach (RoomPerson p in People) if (p.Role == Traveller && !p.Leaving) n++;
                return n;
            }
        }

        public int OutOfSight { get { return away.Count; } }

        protected override string[] GuestPlaces { get { return new[] { "bench", "teaseat" }; } }

        protected override void Think(double dt, double hour)
        {
            time += dt; now = hour * 3600.0;
            arrival -= dt;
            if (arrival <= 0)
            {
                double h = hour;
                arrival = h >= 0.5 && h < 5.5 ? Between(8, 20) : (h >= 17 && h < 22 ? Between(1.2, 3.2) : Between(2.0, 5.0));
                if (Travellers < Most) Newcomer();
            }
            for (int k = away.Count - 1; k >= 0; k--)
            {
                Away a = away[k];
                if (time < a.Until) continue;
                RoomSpot door = Room.SpotsOf(a.Hall == 0 ? "wc" : "prayer")[0];
                if (Holder(door) != null) continue;
                Adopt(a.Person, door.I, door.J);
                a.Person.Alpha = 0; a.Person.Face = Heading.East; a.Person.State = "idle";
                away.RemoveAt(k);
            }
            if (departs.Count > People.Count + away.Count + 12)
            {
                List<RoomPerson> gone = new List<RoomPerson>();
                foreach (RoomPerson p in departs.Keys) if (p.Gone && !away.Exists(delegate(Away a) { return a.Person == p; })) gone.Add(p);
                foreach (RoomPerson p in gone) departs.Remove(p);
            }
        }

        void Newcomer()
        {
            RoomPerson p = Come(Traveller, 100 + Rng.Next(1 << 20));
            p.Kid = Rng.NextDouble() < 0.08;
            p.Carry = Rng.NextDouble() < 0.4 ? Case : (Rng.NextDouble() < 0.4 ? Bag : 0);
            // a quarter have just got off a coach and only pass through; the others travel with one that leaves in a few minutes
            List<CoachRow> rows = CoachShow.Board(now, 12);
            rows = rows.FindAll(delegate(CoachRow r) { return r.Departs - now > GoBefore + 40; });
            if (rows.Count == 0 || Rng.NextDouble() < 0.25) { p.State = "idle"; p.Items = -1; return; }
            CoachRow row = rows[Rng.Next(Math.Min(rows.Count, 8))];
            p.Items = row.Company; departs[p] = row.Departs;
            p.State = "ticket";
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        // a free window of the office of one's own company
        bool ToWindow(RoomPerson p)
        {
            List<RoomSpot> counters = Room.SpotsOf("counter");
            for (int side = 0; side < 2; side++)
            {
                RoomSpot s = counters[p.Items * 2 + side];
                if (Holder(s) == null && GoTo(p, s)) { p.State = "buying"; return true; }
            }
            return false;
        }

        // the window, or else a place in the line before it
        bool ToOffice(RoomPerson p)
        {
            if (ToWindow(p)) return true;
            List<RoomSpot> queue = Room.SpotsOf("queue");
            for (int place = 0; place < 2; place++)
            {
                RoomSpot s = queue[p.Items * 2 + place];
                if (Holder(s) == null && GoTo(p, s)) { p.State = "queued"; return true; }
            }
            return false;
        }

        // how long until one's coach leaves; a very large number when one has none
        double Time0(RoomPerson p)
        {
            double d;
            if (!departs.TryGetValue(p, out d)) return 1e9;
            double left = d - now;
            if (left < -43200) left += 86400; else if (left > 43200) left -= 86400;          // round midnight
            return left;
        }

        void GoOut(RoomPerson p)
        {
            if (departs.ContainsKey(p)) Boarded++; else Passed++;
            departs.Remove(p);
            Leave(p);
        }

        // something to do while there is time: sit, have tea, buy a paper, leave a bag, wash, pray, ask
        void Pass(RoomPerson p)
        {
            double left = Time0(p), roll = Rng.NextDouble();
            bool passing = left > 1e8;
            if (passing && p.Items == -2) { GoOut(p); return; }
            if (passing) p.Items = -2;                      // one thing and then out
            if (left < GoBefore + 12) { GoOut(p); return; }
            if (roll < 0.40 && !passing && To(p, "bench", "resting")) { p.Wait = Between(15, 60); return; }
            if (roll < 0.55 && To(p, "teaq", "ordering")) return;
            if (roll < 0.63 && To(p, "kiosk", "looking")) { p.Wait = Between(3, 8); return; }
            if (roll < 0.70 && To(p, "wc", "washing")) return;
            if (roll < 0.75 && To(p, "prayer", "praying")) return;
            if (roll < 0.81 && p.Carry == Case && To(p, "luggage", "leaving-bag")) return;
            if (roll < 0.86 && To(p, "ask", "looking")) { p.Wait = Between(3, 8); return; }
            if (roll < 0.90 && To(p, "vending", "looking")) { p.Wait = Between(2, 5); return; }
            if (!passing && To(p, "bench", "resting")) { p.Wait = Between(15, 60); return; }
            if (passing) { GoOut(p); return; }
            p.Wait = 3; p.State = "idle";
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Guard)
            {
                if (p.Way.Count > 0 || p.Wait > 0 || (p.Spot != null && !p.Arrived)) return;
                RoomSpot next = FreeSpot("guard");
                if (next != null) GoTo(p, next);
                p.Wait = Between(8, 22);
                return;
            }
            if (p.Role != Traveller || p.Guest != null) return;
            bool moving = p.Way.Count > 0 || (p.Spot != null && !p.Arrived);
            // nobody misses their coach: whatever they do, they get up in time
            if (Time0(p) < GoBefore && !moving) { GoOut(p); return; }
            switch (p.State)
            {
                case "idle":
                    if (moving || p.Wait > 0) return;
                    Pass(p);
                    return;
                case "ticket":
                    if (Rng.NextDouble() < 0.25 && To(p, "machine", "buying")) return;
                    if (ToOffice(p)) return;
                    if (To(p, "machine", "buying")) return;
                    if (p.Stood > 6) p.State = "idle";
                    return;
                case "queued":
                    if (moving) return;
                    if (p.Stood > 2.5 && ToWindow(p)) return;
                    if (p.Stood > 40) p.State = "idle";
                    return;
                case "buying":
                    if (moving) return;
                    if (p.Stood < 4 + p.Style % 5) return;
                    Tickets++; p.Ticket = 1; p.State = "idle";
                    return;
                case "ordering":
                    if (moving) return;
                    if (p.Stood < 4) return;
                    Teas++;
                    if (To(p, "teaseat", "tea")) { if (p.Carry == 0) p.Carry = Cup; p.Wait = Between(12, 40); return; }
                    p.State = "idle";
                    return;
                case "tea":
                case "resting":
                case "looking":
                    if (moving || p.Wait > 0) return;
                    if (p.Carry == Cup) p.Carry = 0;
                    p.State = "idle";
                    return;
                case "leaving-bag":
                    if (moving || p.Stood < 3) return;
                    Left++; p.Carry = 0; p.State = "idle";
                    return;
                case "washing":
                case "praying":
                    {
                        if (moving) return;
                        bool wash = p.State == "washing";
                        Away a = new Away(); a.Person = p; a.Hall = wash ? 0 : 1; a.Until = time + (wash ? Between(8, 20) : Between(15, 40));
                        if (wash) Washed++; else Prayed++;
                        Remove(p);
                        away.Add(a);
                        return;
                    }
            }
        }
    }
}
