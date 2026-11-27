// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day at the station. People come to the duty counter or wait on the benches; some give a statement in the room for it, where an officer sits down with them. The
    /// officers work at their desks and get up for papers, the evidence shelves, a coffee, a report to the chief or a look at the cells; the radio operator talks to the
    /// patrol; the two of the patrol get ready by the lockers, leave when the car outside drives off (<see cref="Patrol"/>) and come back with it. The cells stay empty.
    /// </summary>
    sealed class PoliceLife : InteriorLife
    {
        public const int Citizen = 0, Officer = 1, Duty = 2, Chief = 3, Operator = 4, Rounds = 5;
        public const int MaxCitizens = 8;
        public const int Papers = 7;                                   // what is carried: a file

        /// <summary>The time of day in seconds, as the patrol car outside knows it.</summary>
        public double Clock;
        /// <summary>Counted for the tests: people helped at the counter, statements taken, errands of the officers, departures of the patrol.</summary>
        public int Helped, Statements, Errands, Departures;

        double lastHour = -1, arrival = 2, errandIn = 6;
        RoomPerson asker, witness;                                     // the officer and the one who gives a statement

        public PoliceLife(int seed) : base(PoliceInterior.Make(), seed)
        {
            foreach (RoomSpot s in Room.SpotsOf("desk")) { RoomPerson p = Staff(Officer, 1700 + s.Index * 389, s); p.State = "desk"; p.Wait = Between(4, 30); }
            foreach (RoomSpot s in Room.SpotsOf("duty")) Staff(Duty, 2600 + s.Index * 151, s);
            Staff(Chief, 4100, Room.SpotsOf("chief")[0]).State = "desk";
            Staff(Operator, 5300, Room.SpotsOf("radio")[0]);
        }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        /// <summary>True while the radio operator speaks (now and then, and more while the patrol is out).</summary>
        public bool OnTheRadio { get { return Time % (Patrol.Out(Clock) ? 11 : 23) < 4; } }

        protected override void Think(double dt, double hour)
        {
            if (hour != lastHour) { Clock = hour * 3600; lastHour = hour; } else Clock += dt;
            PatrolStep();
            arrival -= dt;
            if (arrival <= 0)
            {
                bool day = hour >= 7 && hour < 22;
                arrival = day ? Between(9, 22) : Between(45, 90);
                if (Count(Citizen) < MaxCitizens) Arrive();
            }
            errandIn -= dt;
            if (errandIn <= 0) { errandIn = Between(5, 12); SendOne(); }
        }

        // the two of the patrol: there while the car stands outside, gone with it
        void PatrolStep()
        {
            bool outNow = Patrol.Out(Clock);
            List<RoomPerson> two = People.FindAll(delegate(RoomPerson p) { return p.Role == Rounds; });
            if (!outNow && two.Count == 0)
            {
                bool fromDoor = Time > 0.5;
                for (int k = 0; k < 2; k++)
                {
                    RoomSpot s = Room.SpotsOf("ready")[k];
                    if (fromDoor) { RoomPerson p = Come(Rounds, 6400 + k * 977); p.State = "ready"; if (!GoTo(p, s)) Leave(p); }
                    else Staff(Rounds, 6400 + k * 977, s).State = "ready";
                }
                return;
            }
            if (!outNow) return;
            foreach (RoomPerson p in two)
                if (p.State != "out" && !p.Leaving) { p.State = "out"; Leave(p); Departures++; }
        }

        void Arrive()
        {
            RoomPerson p = Come(Citizen, 100 + Rng.Next(1 << 20));
            if (!To(p, "counter", "counter") && !To(p, "bench", "bench")) Leave(p);
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        // an officer who has sat long enough gets up for something
        void SendOne()
        {
            List<RoomPerson> free = People.FindAll(delegate(RoomPerson q) { return (q.Role == Officer || q.Role == Chief) && q.State == "desk" && q.Arrived && q.Wait <= 0 && q != asker; });
            if (free.Count == 0) return;
            RoomPerson p = free[Rng.Next(free.Count)];
            RoomSpot home = p.Spot;
            if (p.Role == Chief)
            {
                // the chief looks in on the desks
                if (To(p, "evidence", "errand")) { desks[p] = home; p.Carry = 0; }
                return;
            }
            string[] where = { "evidence", "printer", "coffee", "report", "cell" };
            string group = where[Rng.Next(where.Length)];
            if (To(p, group, "errand")) { desks[p] = home; p.Carry = group == "report" || group == "evidence" ? Papers : 0; }
        }

        readonly Dictionary<RoomPerson, RoomSpot> desks = new Dictionary<RoomPerson, RoomSpot>();          // the place one comes back to

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            switch (p.Role)
            {
                case Citizen: Visit(p, dt); return;
                case Officer:
                case Chief: Work(p, dt); return;
            }
        }

        void Visit(RoomPerson p, double dt)
        {
            if (p.Stood > 120) { Finish(p); return; }
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "counter":
                    if (fresh) { p.Wait = Between(8, 18); return; }
                    if (p.Wait > 0) return;
                    Helped++;
                    double roll = Rng.NextDouble();
                    if (roll < 0.35 && witness == null && Holder(Room.SpotsOf("witness")[0]) == null && To(p, "witness", "witness")) { witness = p; return; }
                    if (roll < 0.55 && p.Items == 0 && To(p, "bench", "bench")) { p.Items++; return; }
                    Leave(p);
                    return;
                case "bench":
                    if (fresh) { p.Wait = Between(10, 28); return; }
                    if (p.Wait > 0) return;
                    if (To(p, "counter", "counter")) return;
                    if (p.Stood > 50) Leave(p);
                    return;
                case "witness":                                           // waits for an officer, then gives the statement
                    if (asker == null) { CallOfficer(); return; }
                    if (!asker.Arrived || asker.State != "asking") return;
                    if (p.Wait <= 0) { p.Wait = Between(22, 40); p.State = "telling"; }
                    return;
                case "telling":
                    p.Stood = 0;
                    if (p.Wait > 0) return;
                    Statements++;
                    Finish(p);
                    return;
            }
        }

        void Finish(RoomPerson p)
        {
            if (p == witness)
            {
                witness = null;
                if (asker != null) { RoomPerson a = asker; asker = null; Home(a); }
            }
            Leave(p);
        }

        void CallOfficer()
        {
            List<RoomPerson> free = People.FindAll(delegate(RoomPerson q) { return q.Role == Officer && q.State == "desk" && q.Arrived; });
            if (free.Count == 0) return;
            RoomPerson p = free[Rng.Next(free.Count)];
            RoomSpot home = p.Spot;
            if (To(p, "asker", "asking")) { desks[p] = home; asker = p; p.Carry = Papers; }
        }

        void Home(RoomPerson p)
        {
            RoomSpot home;
            if (desks.TryGetValue(p, out home) && Holder(home) == null && GoTo(p, home)) { desks.Remove(p); p.State = "back"; p.Carry = 0; }
        }

        void Work(RoomPerson p, double dt)
        {
            if (!p.Arrived) return;
            switch (p.State)
            {
                case "errand":
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(4, 9); return; }
                    if (p.Wait > 0) return;
                    Errands++;
                    Home(p);
                    return;
                case "back":
                    p.State = "desk"; p.Wait = Between(12, 40); p.Carry = 0;
                    return;
                case "asking":
                    if (witness == null) Home(p);
                    return;
            }
        }
    }
}
