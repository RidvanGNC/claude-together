// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A thing riding on a belt: which belt, how far along it, and its colour.</summary>
    sealed class Ride
    {
        public int Belt;
        public double I;
        public int Colour;
        public RoomPerson Owner;                    // whose tray it is (at security): it waits at the end of the table for them
    }

    /// <summary>
    /// A day in the main lobby. Travellers come in with their cases, some use a kiosk, queue at a check-in desk where the case goes off on the belt, perhaps sit or have a
    /// coffee, then queue at security with the bag they keep: onto a tray, through the arch, the tray waits at the end of the table, bag back in the hand; then the
    /// passport booth and away through the sliding doors to the gates. Others only ask something, buy a paper or have a coffee; people who have just landed come out of
    /// those doors and leave.
    /// </summary>
    sealed class LobbyLife : InteriorLife
    {
        public const int Traveller = 0, Agent = 1, Screener = 2, Guard = 3, Passport = 4, Barista = 5, Informer = 6;
        public const int MaxTravellers = 40;
        public const int Case = 8, HandBag = 11;                        // what is carried: a case on wheels; the bag one keeps after checking in
        public const double TrayEnd = 25.05, HatchDeep = 0.4;           // where a tray stops after the machine; how far a case rides into the hood before it is gone
        /// <summary>The colour of somebody's luggage (an index the painter knows): the same in the hand, on the belt and on the tray.</summary>
        public static int BagColour(int style) { return (style >> 6) % 5; }
        /// <summary>How far the sliding doors to the gates are open, 0 shut to 1 open.</summary>
        public double GatesOpen;
        int landing; double stepOut;                                    // people off the plane still behind the doors, and when the next one steps out

        /// <summary>Seconds of the day (for the boards).</summary>
        public double Clock;
        /// <summary>Counted for the tests: checked in, through security, off to the gates, arrived and gone.</summary>
        public int CheckedIn, Screened, Boarding, Arrivals, Visitors;

        public readonly List<Ride> Rides = new List<Ride>();             // cases on the check-in belts (belt 0, 1) and trays through the x-ray (2, 3)
        public readonly WaitingLine[] Counters = new WaitingLine[LobbyInterior.Desks * 2];
        public readonly WaitingLine[] Lanes = new WaitingLine[2];
        public readonly WaitingLine[] Booths = new WaitingLine[LobbyInterior.Booths];
        readonly Dictionary<RoomPerson, WaitingLine> lineOf = new Dictionary<RoomPerson, WaitingLine>();
        double lastHour = -1, arrival = 0.3, landed = 20;

        public LobbyLife(int seed) : base(LobbyInterior.Make(), seed)
        {
            List<RoomSpot> check = Room.SpotsOf("check"), queue = Room.SpotsOf("queue");
            for (int k = 0; k < Counters.Length; k++) Counters[k] = new WaitingLine(check[k], queue[k]);
            for (int k = 0; k < 2; k++) Lanes[k] = new WaitingLine(Room.SpotsOf("secbelt")[k], Room.SpotsOf("secwait")[k * 2], Room.SpotsOf("secwait")[k * 2 + 1]);
            for (int k = 0; k < Booths.Length; k++) Booths[k] = new WaitingLine(Room.SpotsOf("passport")[k], Room.SpotsOf("passwait")[k]);
            foreach (RoomSpot s in Room.SpotsOf("agent")) Staff(Agent, 1100 + s.Index * 211, s);
            foreach (RoomSpot s in Room.SpotsOf("screener")) Staff(Screener, 2100 + s.Index * 313, s);
            foreach (RoomSpot s in Room.SpotsOf("guard")) Staff(Guard, 3100 + s.Index * 419, s);
            foreach (RoomSpot s in Room.SpotsOf("officer")) Staff(Passport, 4100 + s.Index * 521, s);
            Staff(Barista, 5100, Room.SpotsOf("barista")[0]);
            Staff(Informer, 6100, Room.SpotsOf("info")[0]);
        }

        /// <summary>True in the hours when most people fly.</summary>
        public static bool Busy(double hour) { return hour >= 5 && hour < 23; }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        protected override void Think(double dt, double hour)
        {
            if (hour != lastHour) { Clock = hour * 3600; lastHour = hour; } else Clock += dt;
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Busy(hour) ? Between(1.6, 4.2) : Between(14, 28);
                if (Count(Traveller) < MaxTravellers) Arrive();
            }
            landed -= dt;
            if (landed <= 0) { landed = Busy(hour) ? Between(18, 34) : Between(60, 120); Landed(); }
            foreach (WaitingLine line in Counters) MoveUp(line, "check");
            foreach (WaitingLine line in Lanes) MoveUp(line, "secbelt");
            foreach (WaitingLine line in Booths) MoveUp(line, "passport");
            MoveRides(dt);
            Doors(dt);
        }

        // cases run into the hood at the end of their belt; trays stop at the end of the table, one behind the other, until their owner takes them
        void MoveRides(double dt)
        {
            Rides.RemoveAll(delegate(Ride q) { return q.Owner != null && (q.Owner.Gone || q.Owner.Leaving); });
            double[] stop = { TrayEnd, TrayEnd };
            for (int k = 0; k < Rides.Count; k++)
            {
                Ride ride = Rides[k];
                if (ride.Belt < 2) { ride.I += dt * 0.8; if (ride.I > LobbyInterior.BeltEnd(ride.Belt) + HatchDeep) { Rides.RemoveAt(k); k--; } continue; }
                int lane = ride.Belt - 2;
                ride.I = Math.Min(stop[lane], ride.I + dt * 0.9);       // the list is in the order the trays were put down
                stop[lane] = ride.I - 0.48;
            }
        }

        // the sliding doors open for whoever is near them; people off a plane step out one after the other once they are open
        void Doors(double dt)
        {
            RoomSpot gates = Room.SpotsOf("gates")[0];
            bool wanted = landing > 0 || People.Exists(delegate(RoomPerson p) { return (p.State == "gates" || p.State == "landed") && p.J < 1.9 && Math.Abs(p.I - gates.I) < 1.7; });
            GatesOpen = wanted ? Math.Min(1, GatesOpen + dt / 0.45) : Math.Max(0, GatesOpen - dt / 0.6);
            stepOut -= dt;
            if (landing <= 0 || GatesOpen < 0.95 || stepOut > 0) return;
            landing--; stepOut = 0.9; Arrivals++;
            RoomPerson one = Come(Traveller, 100 + Rng.Next(1 << 20));
            double i = gates.I + Between(-0.45, 0.45);
            one.I = i; one.J = 0.1; one.Face = Heading.South; one.Carry = Case; one.State = "landed";
            List<double[]> way = new List<double[]>(); way.Add(new[] { i, 0.95 });
            Claim(one, null, way);
        }

        void Arrive()
        {
            RoomPerson p = Come(Traveller, 100 + Rng.Next(1 << 20));
            double roll = Rng.NextDouble();
            if (roll < 0.14)
            {
                // not flying: a question, a paper, a coffee
                Visitors++;
                string[] what = { "ask", "news", "cafebar" };
                if (!To(p, what[Rng.Next(3)], "visit")) Leave(p);
                return;
            }
            p.Carry = Case;
            if (roll < 0.32 && To(p, "kiosk", "kiosk")) return;
            ToCheckIn(p);
        }

        // off the plane: the doors open, they come out and go out of the front door
        void Landed() { landing += 2 + Rng.Next(3); }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        // the shortest of some lines that has room; false when every one is full
        bool Join(RoomPerson p, WaitingLine[] lines, string head)
        {
            WaitingLine best = null;
            foreach (WaitingLine line in lines)
                if (!line.Full && Holder(line.Places[line.People.Count]) == null && (best == null || line.People.Count < best.People.Count || (line.People.Count == best.People.Count && Rng.NextDouble() < 0.4))) best = line;
            if (best == null || !GoTo(p, best.Places[best.People.Count])) return false;
            p.State = best.People.Count == 0 ? head : "line";
            best.People.Add(p); lineOf[p] = best;
            return true;
        }

        void MoveUp(WaitingLine line, string head)
        {
            line.People.RemoveAll(delegate(RoomPerson p) { return p.Gone || p.Leaving; });
            for (int k = 0; k < line.People.Count; k++)
            {
                RoomPerson p = line.People[k];
                RoomSpot want = line.Places[k];
                if (p.Spot == want || Holder(want) != null) continue;
                if (GoTo(p, want)) p.State = k == 0 ? head : "line";
            }
        }

        // out of the line one stands in, so those behind move up
        void Quit(RoomPerson p) { WaitingLine line; if (lineOf.TryGetValue(p, out line)) { line.People.Remove(p); lineOf.Remove(p); } }

        void ToCheckIn(RoomPerson p)
        {
            if (Join(p, Counters, "check")) return;
            if (!To(p, "seat", "rest")) Leave(p);
        }

        void ToSecurity(RoomPerson p)
        {
            if (Join(p, Lanes, "secbelt")) return;
            if (To(p, "seat", "wait-security") || To(p, "cafeseat", "wait-security")) return;
            p.Stood = 0; p.State = "wait-security";
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Traveller) return;
            if (p.Stood > 120) { Quit(p); Leave(p); return; }
            if (p.State == "landed")
            {
                if (p.Walking) return;
                Leave(p);
                return;
            }
            if (p.State == "through")
            {
                if (p.Way.Count > 0) return;
                RoomSpot pick = Room.SpotsOf("secpick")[p.Items];
                if (Holder(pick) == null && GoTo(p, pick)) p.State = "secpick";
                return;
            }
            if (p.State == "gates")
            {
                p.Alpha = Math.Max(0, Math.Min(1, (p.J - 0.1) / 0.55));                 // gone through the doors
                if (p.Way.Count > 0) return;
                Boarding++;
                Remove(p);
                return;
            }
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "visit":
                    if (fresh) { p.Wait = Between(4, 9); return; }
                    if (p.Wait > 0) return;
                    if (p.Spot.Group == "cafebar" && To(p, "cafeseat", "coffee")) return;
                    Leave(p);
                    return;
                case "coffee":
                    if (fresh) { p.Wait = Between(12, 30); return; }
                    if (p.Wait > 0) return;
                    if (p.Carry == Case || p.Items == 0) Leave(p); else ToSecurity(p);
                    return;
                case "kiosk":
                    if (fresh) { p.Wait = Between(4, 8); return; }
                    if (p.Wait > 0) return;
                    ToCheckIn(p);
                    return;
                case "rest":
                    if (fresh) { p.Wait = Between(8, 20); return; }
                    if (p.Wait > 0) return;
                    if (p.Carry == Case) ToCheckIn(p); else ToSecurity(p);
                    return;
                case "check":
                    if (p.Spot.Group != "check") return;
                    if (fresh) { p.Wait = Between(6, 12); return; }
                    if (p.Wait > 0) return;
                    // the case goes off on the belt
                    int counter = p.Spot.Index, island = counter / LobbyInterior.Desks;
                    Ride bag = new Ride(); bag.Belt = island; bag.I = LobbyInterior.DeskI(island, counter % LobbyInterior.Desks) + 0.65; bag.Colour = BagColour(p.Style);
                    Rides.Add(bag);
                    p.Carry = HandBag; p.Items = 1; CheckedIn++;
                    Quit(p);
                    double roll = Rng.NextDouble();
                    if (roll < 0.14 && To(p, "cafeseat", "coffee")) return;
                    if (roll < 0.26 && To(p, "seat", "rest")) return;
                    ToSecurity(p);
                    return;
                case "wait-security":
                    if (fresh) { p.Wait = Between(3, 7); return; }
                    if (p.Wait > 0) return;
                    if (Join(p, Lanes, "secbelt")) return;
                    p.Wait = 4;
                    return;
                case "secbelt":
                    if (p.Spot.Group != "secbelt") return;
                    if (fresh) { p.Wait = Between(2.5, 4); return; }
                    if (p.Wait > 0) return;
                    // the tray goes into the machine, its owner through the arch
                    int lane = p.Spot.Index;
                    Ride tray = new Ride(); tray.Belt = 2 + lane; tray.I = 22.2; tray.Colour = BagColour(p.Style); tray.Owner = p; Rides.Add(tray);
                    Quit(p);
                    p.Carry = 0; p.Items = lane; p.State = "through"; p.Stood = 0;
                    List<double[]> way = new List<double[]>();
                    way.Add(new[] { 22.9, LobbyInterior.LaneJ[lane] + 0.6 }); way.Add(new[] { 24.45, LobbyInterior.LaneJ[lane] + 0.6 });
                    Claim(p, null, way);
                    return;
                case "secpick":
                    if (fresh) { p.Wait = Between(2, 4); Screened++; return; }
                    if (p.Wait > 0) return;
                    Ride mine = Rides.Find(delegate(Ride q) { return q.Owner == p; });
                    if (mine != null)
                    {
                        if (mine.I < 24.6) { p.Wait = 0.5; return; }                 // still on its way out of the machine
                        Rides.Remove(mine); p.Carry = HandBag; p.Wait = 0.8; return;
                    }
                    if (Join(p, Booths, "passport")) return;
                    p.Wait = 3;
                    return;
                case "passport":
                    if (p.Spot.Group != "passport") return;
                    if (fresh) { p.Wait = Between(3, 6); return; }
                    if (p.Wait > 0) return;
                    RoomSpot gates = Room.SpotsOf("gates")[0];
                    List<double[]> through = Room.Path(p.Spot.FromI, p.Spot.FromJ, gates.FromI + Between(-0.5, 0.5), gates.FromJ);
                    Quit(p);
                    if (through == null) { Leave(p); return; }
                    through.Add(new[] { through[through.Count - 1][0], 0.08 });           // on, into the doorway
                    Release(p); Claim(p, null, through);
                    p.State = "gates"; p.Stood = 0;
                    return;
            }
        }
    }
}
