// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the hall of the pier, by the same timetable as the ferry outside (<see cref="FerryShow"/>): people buy a token, go through the turnstiles and wait with tea, a simit or
    /// a paper, or just look at the water; while the gangway is down those who came by boat walk out through the hall, and then those who wait go aboard.
    /// </summary>
    sealed class PierLife : InteriorLife
    {
        public const int Traveller = 0, Clerk = 1, Barista = 2, Seller = 3, Simitci = 4, Guard = 5;
        public const int Bag = 2, Cup = 9;
        public const int Most = 34;

        /// <summary>Counted for the tests.</summary>
        public int Tokens, Teas, Simits, Boarded, Landed, Looked;
        readonly List<Away> away = new List<Away>();
        double time, arrival = 0.5, landing;
        double now;

        public PierLife(int seed) : base(PierInterior.Make(), seed)
        {
            foreach (RoomSpot s in Room.SpotsOf("clerk")) Staff(Clerk, 800 + s.Index * 131, s);
            foreach (RoomSpot s in Room.SpotsOf("barista")) Staff(Barista, 1800 + s.Index * 151, s);
            Staff(Seller, 2800, Room.SpotsOf("seller")[0]);
            Staff(Simitci, 3800, Room.SpotsOf("simitman")[0]);
            Staff(Guard, 4800, Room.SpotsOf("guard")[0]);
        }

        public int Travellers
        {
            get
            {
                int n = away.Count;
                foreach (RoomPerson p in People) if (p.Role == Traveller && !p.Leaving) n++;
                return n;
            }
        }

        protected override string[] GuestPlaces { get { return new[] { "bench", "teaseat" }; } }

        /// <summary>The boat that is at the pier or on its way to it, and how far into its visit it is.</summary>
        public double Visit { get { return now - FerryShow.Current(now) * FerryShow.Period; } }
        bool BoatToday { get { return FerryShow.Runs(FerryShow.Current(now)); } }
        public bool Landing { get { return BoatToday && Visit >= FerryShow.GangwayDown && Visit < FerryShow.OffEnd; } }
        public bool Boarding { get { return BoatToday && Visit >= FerryShow.OffEnd && Visit < FerryShow.BoardEnd - 10; } }

        protected override void Think(double dt, double hour)
        {
            time += dt; now = hour * 3600.0;
            bool open = hour >= 5.75 && hour < 23.5;
            arrival -= dt;
            if (arrival <= 0)
            {
                bool rush = hour >= 7 && hour < 10 || hour >= 17 && hour < 20;
                arrival = rush ? Between(1.0, 3.0) : Between(2.5, 6.0);
                if (open && Travellers < (rush ? Most : Most * 2 / 3)) Newcomer();
            }
            landing -= dt;
            if (Landing && landing <= 0)
            {
                landing = Between(0.8, 1.6);
                // somebody off the boat comes in by the door of the gangway and goes through the hall
                RoomPerson p = Come(Traveller, 100 + Rng.Next(1 << 20));
                p.I = PierInterior.BoardI + Between(-0.5, 0.5); p.J = 0.8; p.Face = Heading.South;
                p.Kid = Rng.NextDouble() < 0.08; p.Carry = Rng.NextDouble() < 0.4 ? Bag : 0;
                p.State = "landed"; Landed++;
                Leave(p);
            }
            for (int k = away.Count - 1; k >= 0; k--)
            {
                Away a = away[k];
                if (time < a.Until) continue;
                RoomSpot door = Room.SpotsOf("wc")[0];
                if (Holder(door) != null) continue;
                Adopt(a.Person, door.I, door.J);
                a.Person.Alpha = 0; a.Person.Face = Heading.East; a.Person.State = "waiting";
                away.RemoveAt(k);
            }
        }

        void Newcomer()
        {
            RoomPerson p = Come(Traveller, 100 + Rng.Next(1 << 20));
            p.Kid = Rng.NextDouble() < 0.08;
            p.Carry = Rng.NextDouble() < 0.35 ? Bag : 0;
            p.State = "token";
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        // to the door of the gangway and aboard
        void Aboard(RoomPerson p)
        {
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            List<double[]> way = Room.Path(fi, fj, PierInterior.BoardI + Between(-0.5, 0.5), 0.8);
            if (way == null) return;
            Claim(p, null, way);
            p.I = fi; p.J = fj;
            if (p.Carry == Cup) p.Carry = 0;
            p.State = "boarding";
        }

        void Pass(RoomPerson p)
        {
            double roll = Rng.NextDouble();
            if (roll < 0.42 && To(p, "bench", "resting")) { p.Wait = Between(20, 70); return; }
            if (roll < 0.60 && To(p, "teaq", "ordering")) return;
            if (roll < 0.72 && To(p, "look", "looking")) { p.Wait = Between(6, 20); Looked++; return; }
            if (roll < 0.80 && To(p, "simit", "buying-simit")) return;
            if (roll < 0.86 && To(p, "kiosk", "looking")) { p.Wait = Between(3, 8); return; }
            if (roll < 0.90 && To(p, "wc", "washing")) return;
            if (To(p, "bench", "resting")) { p.Wait = Between(20, 70); return; }
            p.Wait = 3; p.State = "waiting";
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Guard)
            {
                if (p.Way.Count > 0 || p.Wait > 0 || (p.Spot != null && !p.Arrived)) return;
                RoomSpot next = FreeSpot("guard");
                if (next != null) GoTo(p, next);
                p.Wait = Between(10, 30);
                return;
            }
            if (p.Role != Traveller || p.Guest != null) return;
            bool moving = p.Way.Count > 0 || (p.Spot != null && !p.Arrived);
            if (p.State == "boarding")
            {
                if (p.Way.Count == 0) { Boarded++; Remove(p); }
                return;
            }
            bool through = p.State != "token" && p.State != "queued" && p.State != "buying";
            // the boat takes whoever waits beyond the turnstiles; not those who have only just sat down to their tea
            if (through && Boarding && !moving && p.State != "washing" && Rng.NextDouble() < dt * 0.8) { Aboard(p); return; }
            // late at night, after the last boat, those still here give up and go home
            if (hour >= 23.6 || hour < 5.75) { if (!moving) Leave(p); return; }
            switch (p.State)
            {
                case "token":
                    if (Rng.NextDouble() < 0.4 && To(p, "machine", "buying")) return;
                    if (To(p, "window", "buying")) return;
                    if (To(p, "queue", "queued")) return;
                    if (To(p, "machine", "buying")) return;
                    if (p.Stood > 20) Leave(p);
                    return;
                case "queued":
                    if (moving) return;
                    if (p.Stood > 2 && To(p, "window", "buying")) return;
                    if (p.Stood > 40) p.State = "token";
                    return;
                case "buying":
                    if (moving || p.Stood < 2.5 + p.Style % 4) return;
                    Tokens++; p.Ticket = 1; p.State = "waiting";
                    return;
                case "waiting":
                    if (moving || p.Wait > 0) return;
                    p.Ticket = 0;
                    Pass(p);
                    return;
                case "ordering":
                    if (moving || p.Stood < 3.5) return;
                    Teas++;
                    if (To(p, "teaseat", "tea")) { if (p.Carry == 0) p.Carry = Cup; p.Wait = Between(15, 50); return; }
                    p.State = "waiting";
                    return;
                case "buying-simit":
                    if (moving || p.Stood < 3) return;
                    Simits++; p.State = "waiting"; p.Wait = 0;
                    return;
                case "tea":
                case "resting":
                case "looking":
                    if (moving || p.Wait > 0) return;
                    if (p.Carry == Cup) p.Carry = 0;
                    p.State = "waiting";
                    return;
                case "washing":
                    {
                        if (moving) return;
                        Away a = new Away(); a.Person = p; a.Until = time + Between(8, 20);
                        Remove(p);
                        away.Add(a);
                        return;
                    }
            }
        }
    }
}
