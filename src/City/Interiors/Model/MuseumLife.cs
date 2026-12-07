// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the museum. It is open from nine to six: two clerks at the ticket desk, somebody at the cloakroom, the shop and the café, and guards on their rounds. Visitors
    /// buy a ticket (and sometimes leave a coat), walk from work to work, rest on a bench, and on the way out perhaps have a coffee or buy a small gift. Now and then a class
    /// comes with its teacher: they stand round the skeleton and then before the sculptures while the teacher tells them about it. At night the doors are shut and one guard walks the halls.
    /// </summary>
    sealed class MuseumLife : InteriorLife
    {
        public const int Visitor = 0, Clerk = 1, Guard = 2, Guide = 3, Pupil = 4, Barista = 5, Seller = 6, Cloak = 7;
        public const int Gift = 12, Tray = 9;                              // what is carried
        public const int MaxVisitors = 16;

        /// <summary>Counted for the tests: tickets bought, works looked at, coffees, gifts bought, classes that came and went.</summary>
        public int Tickets, Views, Coffees, Gifts, Classes;

        double arrival = 1.0, groupGap = 500;
        bool primed;
        sealed class Group { public RoomPerson Teacher; public readonly List<RoomPerson> Kids = new List<RoomPerson>(); public int Stage, Spawned; public double Timer; }
        Group group;

        public MuseumLife(int seed) : base(MuseumInterior.Make(), seed) { }

        /// <summary>True while the doors are open to visitors.</summary>
        public static bool Open(double hour) { return hour >= 9.0 && hour < 18.0; }
        /// <summary>True while the staff are in the building.</summary>
        public static bool Staffed(double hour) { return hour >= 8.7 && hour < 18.4; }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        protected override string[] GuestPlaces { get { return new[] { "case", "art", "plinth", "skeleton", "bench", "machine" }; } }

        // ---------- the staff ----------

        static readonly object[][] posts =
        {
            new object[] { Clerk, "clerk", 2, 4101 }, new object[] { Cloak, "cloakstaff", 1, 4201 }, new object[] { Seller, "seller", 1, 4301 }, new object[] { Barista, "barista", 1, 4401 }
        };

        void Post(int role, string group, int style)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null) return;
            if (Time < 1.0) { Staff(role, style + Count(role) * 311, s); return; }
            RoomPerson p = Come(role, style + Count(role) * 311);
            if (!GoTo(p, s)) Leave(p);
        }

        void KeepStaff(double hour)
        {
            if (Staffed(hour))
            {
                foreach (object[] post in posts)
                    while (Count((int)post[0]) < (int)post[2]) { int before = Count((int)post[0]); Post((int)post[0], (string)post[1], (int)post[3]); if (Count((int)post[0]) == before) break; }
            }
            else foreach (RoomPerson p in People) if ((p.Role == Clerk || p.Role == Cloak || p.Role == Seller || p.Role == Barista) && !p.Leaving) Leave(p);
            // one guard all night, a second by day
            int want = Open(hour) ? 2 : 1;
            while (Count(Guard) < want)
            {
                RoomSpot s = FreeSpot("guard");
                if (s == null) break;
                if (Time < 1.0) { RoomPerson g = Staff(Guard, 4501 + Count(Guard) * 97, s); g.Wait = Between(4, 30); }
                else { RoomPerson g = Come(Guard, 4501 + Count(Guard) * 97); if (GoTo(g, s)) g.Wait = Between(4, 30); else Leave(g); }
            }
        }

        // ---------- visitors ----------

        // to a free place of a group; false when there is none
        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        static readonly string[] works = { "case", "case", "art", "art", "art", "plinth", "plinth", "skeleton", "skeleton", "machine" };

        bool NextWork(RoomPerson p)
        {
            for (int tries = 0; tries < 8; tries++)
            {
                string group = works[Rng.Next(works.Length)];
                if (To(p, group, "view")) return true;
            }
            return false;
        }

        void Arrive()
        {
            RoomPerson p = Come(Visitor, 100 + Rng.Next(1 << 20));
            if (!To(p, "ticket", "ticket")) Leave(p);
        }

        // somebody who is already inside when the room is first looked at
        void Prime(double hour)
        {
            primed = true;
            if (!Open(hour)) return;
            int n = hour >= 10 && hour < 16.5 ? 6 : 3;
            for (int k = 0; k < n; k++)
            {
                RoomSpot s = FreeSpot(works[Rng.Next(works.Length)]) ?? FreeSpot("bench");
                if (s == null) break;
                RoomPerson p = Staff(Visitor, 100 + Rng.Next(1 << 20), s);
                p.Ticket = 1; p.State = s.Sit ? "rest" : "view"; p.Wait = Between(4, 26); p.Items = Rng.Next(3);
            }
        }

        // ---------- the class ----------

        void StartGroup()
        {
            group = new Group(); group.Timer = 0.5;
            group.Teacher = Come(Guide, 4601); group.Teacher.State = "lead";
            if (!GoTo(group.Teacher, Room.SpotsOf("guide")[0])) Leave(group.Teacher);
        }

        void StepGroup(double dt, double hour)
        {
            group.Kids.RemoveAll(delegate(RoomPerson p) { return p.Gone; });
            if (group.Teacher != null && group.Teacher.Gone) group.Teacher = null;
            group.Timer -= dt;
            switch (group.Stage)
            {
                case 0:                                                        // they come in one after the other
                    if (group.Spawned < 7 && group.Timer <= 0)
                    {
                        group.Timer = Between(0.7, 1.2);
                        RoomPerson k = Come(Pupil, 4700 + group.Spawned * 53); k.Kid = true;
                        RoomSpot s = Room.SpotsOf("groupA")[group.Spawned];
                        if (GoTo(k, s)) { k.State = "listen"; group.Kids.Add(k); } else Leave(k);
                        group.Spawned++;
                    }
                    if (group.Spawned >= 7 && Everyone(true)) { group.Stage = 1; group.Timer = Between(60, 90); }
                    break;
                case 1:
                    if (group.Timer <= 0)
                    {
                        group.Stage = 2;
                        RoomSpot gb = Room.SpotsOf("guideB")[0];
                        if (group.Teacher != null && !GoTo(group.Teacher, gb)) { Leave(group.Teacher); group.Teacher = null; }
                        for (int i = 0; i < group.Kids.Count; i++) if (!GoTo(group.Kids[i], Room.SpotsOf("groupB")[i % 7])) Leave(group.Kids[i]);
                    }
                    break;
                case 2:
                    if (Everyone(false)) { group.Stage = 3; group.Timer = Between(50, 80); }
                    break;
                case 3:
                    if (group.Timer <= 0)
                    {
                        group.Stage = 4; group.Timer = 0;
                    }
                    break;
                case 4:                                                        // they go, a few at a time
                    if (group.Timer <= 0)
                    {
                        group.Timer = Between(0.6, 1.1);
                        RoomPerson next = group.Kids.Find(delegate(RoomPerson p) { return !p.Leaving; });
                        if (next != null) { Leave(next); group.Kids.Remove(next); }
                        else if (group.Teacher != null && !group.Teacher.Leaving) { Leave(group.Teacher); group.Teacher = null; }
                        else if (group.Kids.Count == 0) { Classes++; group = null; }
                    }
                    break;
            }
            if (group != null && !Open(hour) && group.Stage < 4) { group.Stage = 4; group.Timer = 0; }
        }

        // everybody of the class is at the place it was sent to (the teacher too)
        bool Everyone(bool first)
        {
            if (group.Teacher != null && !group.Teacher.Arrived) return false;
            foreach (RoomPerson k in group.Kids) if (!k.Arrived) return false;
            return true;
        }

        // ---------- the day ----------

        protected override void Think(double dt, double hour)
        {
            if (!primed) Prime(hour);
            KeepStaff(hour);
            arrival -= dt;
            if (arrival <= 0)
            {
                bool busy = hour >= 10 && hour < 16.5;
                arrival = Open(hour) && hour < 17.5 ? (busy ? Between(5, 11) : Between(10, 22)) : Between(60, 120);
                if (Open(hour) && hour < 17.5 && Count(Visitor) < (busy ? MaxVisitors : MaxVisitors / 2)) Arrive();
            }
            groupGap -= dt;
            if (group != null) StepGroup(dt, hour);
            else if (groupGap <= 0)
            {
                groupGap = Between(1100, 1800);
                if (hour >= 9.8 && hour < 15.5) StartGroup();
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            switch (p.Role)
            {
                case Guard: ActGuard(p, hour); return;
                case Visitor: ActVisitor(p, dt, hour); return;
                case Guide: case Pupil: ActClass(p); return;
            }
        }

        // a guard stands a while at one place, then walks to another
        void ActGuard(RoomPerson p, double hour)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.Arrived && p.Wait > 0) return;
            if (Count(Guard) > (Open(hour) ? 2 : 1) && Rng.Next(3) == 0) { Leave(p); return; }
            RoomSpot s = FreeSpot("guard");
            if (s != null && GoTo(p, s)) p.Wait = Between(18, 45);
            else p.Wait = 6;
        }

        void ActClass(RoomPerson p)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.Arrived && p.Spot != null) { p.Sitting = false; }
        }

        void ActVisitor(RoomPerson p, double dt, double hour)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (!p.Arrived) return;
            if (!Open(hour) && p.State != "leave") { p.Carry = 0; Leave(p); return; }
            if (p.Stood > 200) { Leave(p); return; }                         // nobody stays for ever in one state
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "ticket":
                    if (fresh) { p.Wait = Between(3, 6); return; }
                    if (p.Wait > 0) return;
                    p.Ticket = 1; Tickets++;
                    if (Rng.Next(100) < 28 && To(p, "cloak", "cloak")) return;
                    if (!NextWork(p)) Leave(p);
                    return;
                case "cloak":
                    if (fresh) { p.Wait = Between(3, 5); return; }
                    if (p.Wait > 0) return;
                    if (!NextWork(p)) Leave(p);
                    return;
                case "view":
                    if (fresh) { p.Wait = Between(9, 24); return; }
                    if (p.Wait > 0) return;
                    p.Items++; Views++;
                    Next(p);
                    return;
                case "rest":
                    if (fresh) { p.Wait = Between(14, 34); return; }
                    if (p.Wait > 0) return;
                    if (!NextWork(p)) Leave(p);
                    return;
                case "order":
                    if (fresh) { p.Wait = Between(3, 5); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Tray; Coffees++;
                    if (!To(p, "cafe", "cafe")) { p.Carry = 0; Leave(p); }
                    return;
                case "cafe":
                    if (fresh) { p.Wait = Between(30, 70); return; }
                    if (p.Wait > 0) return;
                    p.Carry = 0;
                    if (Rng.Next(100) < 30 && To(p, "browse", "browse")) return;
                    Leave(p);
                    return;
                case "browse":
                    if (fresh) { p.Wait = Between(8, 18); return; }
                    if (p.Wait > 0) return;
                    if (Rng.Next(100) < 55 && To(p, "pay", "pay")) return;
                    Leave(p);
                    return;
                case "pay":
                    if (fresh) { p.Wait = Between(3, 5); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Gift; Gifts++;
                    Leave(p);
                    return;
            }
        }

        // after a work: another, a rest, or the way out (by the café or the shop)
        void Next(RoomPerson p)
        {
            int target = 3 + (p.Style & 3);
            if (p.Items < target)
            {
                if (Rng.Next(100) < 16 && To(p, "bench", "rest")) return;
                if (NextWork(p)) return;
            }
            int roll = Rng.Next(100);
            if (roll < 34 && To(p, "order", "order")) return;
            if (roll < 62 && To(p, "browse", "browse")) return;
            Leave(p);
        }

        // a worker of the office who visits looks at the works and sits on a bench
        protected override void ActGuest(RoomPerson p, double dt)
        {
            base.ActGuest(p, dt);
        }
    }
}
