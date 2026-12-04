// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day at the gates, by the same schedule the aircraft outside fly. Passengers come from the lobby and sit before the gate of their flight, perhaps after the buffet,
    /// the shop or the toilets; when their aircraft comes to the gate they line up at the desk, and once boarding begins they show their ticket and go through to it. Those who
    /// have just landed come out of the door and go. Whoever is not through when the door shuts, some time before the aircraft leaves, goes back to the lobby.
    /// </summary>
    sealed class GatesLife : InteriorLife
    {
        public const int Passenger = 0, Agent = 1, Seller = 2;
        public const int PerFlight = 8, Bag = 2, Case = 8;

        /// <summary>Seconds of the day: the boards and the windows read the schedule with it.</summary>
        public double Clock;
        /// <summary>Counted for the tests: boarded, came off an aircraft, missed their flight.</summary>
        public int Boarded, Deplaned, Missed;

        public readonly WaitingLine[] Lines = new WaitingLine[GatesInterior.Gates];
        /// <summary>How far the door of each gate is open, 0 shut to 1 open.</summary>
        public readonly double[] DoorOpen = new double[GatesInterior.Gates];
        readonly Dictionary<RoomPerson, int> flightOf = new Dictionary<RoomPerson, int>();
        readonly Dictionary<int, FlightStatus> seen = new Dictionary<int, FlightStatus>();
        double lastHour = -1, arrival = 0.5;
        int landing, landingGate;
        double landingIn;

        public GatesLife(int seed) : base(GatesInterior.Make(), seed)
        {
            List<RoomSpot> head = Room.SpotsOf("boardhead"), queue = Room.SpotsOf("boardq");
            int each = GatesInterior.QueuePlaces;
            for (int k = 0; k < Lines.Length; k++)
            {
                Lines[k] = new WaitingLine(head[k]);
                Lines[k].Places.AddRange(queue.GetRange(k * each, each));
            }
            foreach (RoomSpot s in Room.SpotsOf("agent")) Staff(Agent, 1300 + s.Index * 227, s);
            foreach (RoomSpot s in Room.SpotsOf("seller")) Staff(Seller, 2300 + s.Index * 331, s);
        }

        int Waiting(int flight) { int n = 0; foreach (int f in flightOf.Values) if (f == flight) n++; return n; }

        /// <summary>The flight a passenger waits for, or -1.</summary>
        public int FlightOf(RoomPerson p) { int f; return flightOf.TryGetValue(p, out f) ? f : -1; }

        RoomSpot SeatAt(int gate)
        {
            List<RoomSpot> seats = Room.SpotsOf("seat").GetRange(gate * GatesInterior.SeatsPerGate, GatesInterior.SeatsPerGate).FindAll(delegate(RoomSpot s) { return Holder(s) == null; });
            return seats.Count == 0 ? null : seats[Rng.Next(seats.Count)];
        }

        protected override void Think(double dt, double hour)
        {
            bool first = lastHour < 0;
            if (hour != lastHour) { Clock = hour * 3600; lastHour = hour; } else Clock += dt;
            List<FlightLine> flights = FlightBoard.At(Clock);
            if (first)
                foreach (FlightLine f in flights)
                {
                    // those already waiting when one looks in
                    bool atGate = (f.Status == FlightStatus.Arrived || f.Status == FlightStatus.Boarding) && f.ToDeparture > FlightBoard.LastCall + 4;
                    int n = atGate || f.Status == FlightStatus.CheckIn ? 6 : (f.Status == FlightStatus.Landing ? 4 : 0);
                    for (int k = 0; k < n; k++)
                    {
                        RoomSpot s = SeatAt(f.Gate);
                        if (s == null) break;
                        RoomPerson p = Staff(Passenger, 100 + Rng.Next(1 << 20), s); p.State = "wait"; flightOf[p] = f.Flight;
                    }
                }
            arrival -= dt;
            if (arrival <= 0) { arrival = Between(1.4, 3.6); Arrive(flights); }
            foreach (FlightLine f in flights)
            {
                FlightStatus before;
                bool changed = !seen.TryGetValue(f.Flight, out before) || before != f.Status;
                seen[f.Flight] = f.Status;
                if (f.Status == FlightStatus.Arrived && changed) { landing = 5 + Rng.Next(4); landingGate = f.Gate; landingIn = 1.5; }
                if (f.Status == FlightStatus.Arrived || f.Status == FlightStatus.Boarding) { if (f.ToDeparture > FlightBoard.LastCall) Board(f); }          // the line forms while people still get off
                else if (f.Status == FlightStatus.Closed || f.Status == FlightStatus.Departed) TooLate(f.Flight);
            }
            if (landing > 0)
            {
                landingIn -= dt;
                if (landingIn <= 0) { landingIn = 1.1; landing--; ComeOff(landingGate); }
            }
            foreach (WaitingLine line in Lines) MoveUp(line);
            Doors(dt);
        }

        // the door of a gate opens for whoever goes through it and stays open while people come off the aircraft
        void Doors(double dt)
        {
            for (int k = 0; k < DoorOpen.Length; k++)
            {
                double c = GatesInterior.GateI(k);
                int gate = k;                                                          // not for those who only walk past it
                bool wanted = (landing > 0 && landingGate == k) || People.Exists(delegate(RoomPerson p) { return (p.State == "through" || p.State == "landed") && p.Items == gate && p.J < 1.6 && Math.Abs(p.I - c) < 1.0; });
                DoorOpen[k] = wanted ? Math.Min(1, DoorOpen[k] + dt / 0.4) : Math.Max(0, DoorOpen[k] - dt / 0.6);
            }
        }

        // somebody from the lobby (or in by the front door) for a flight that leaves before long
        void Arrive(List<FlightLine> flights)
        {
            FlightLine best = null;
            foreach (FlightLine f in flights)
            {
                if (f.Status != FlightStatus.CheckIn && f.Status != FlightStatus.OnTime && f.Status != FlightStatus.Landing) continue;
                if (f.ToDeparture < 55 || f.ToDeparture > 300 || Waiting(f.Flight) >= PerFlight) continue;
                if (best == null || Waiting(f.Flight) < Waiting(best.Flight)) best = f;
            }
            if (best == null) return;
            RoomPerson p = Come(Passenger, 100 + Rng.Next(1 << 20));
            p.Carry = Rng.NextDouble() < 0.5 ? Case : Bag;
            flightOf[p] = best.Flight; p.Items = best.Gate;
            double roll = Rng.NextDouble();
            if (best.ToDeparture > 90 && roll < 0.14 && To(p, "buffet", "buffet")) return;
            if (best.ToDeparture > 90 && roll < 0.28 && To(p, "shop", "shop")) return;
            if (roll < 0.36 && To(p, "wc", "wc")) return;
            TakeSeat(p, best.Gate);
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        void TakeSeat(RoomPerson p, int gate)
        {
            for (int k = 0; k < GatesInterior.Gates; k++)
            {
                RoomSpot s = SeatAt((gate + k) % GatesInterior.Gates);
                if (s != null && GoTo(p, s)) { p.State = "wait"; return; }
            }
            Gone_(p);
            Leave(p);
        }

        void Board(FlightLine f)
        {
            WaitingLine line = Lines[f.Gate];
            // the seated first, then those still on their way or at the buffet or the shop
            foreach (bool seated in new[] { true, false })
                foreach (RoomPerson p in People)
                {
                    if (line.Full) return;
                    if (p.Role != Passenger || p.Leaving || (p.State != "wait" && p.State != "buffet" && p.State != "shop" && p.State != "wc") || (p.State == "wait" && p.Arrived) != seated || FlightOf(p) != f.Flight) continue;
                    RoomSpot place = line.Places[line.People.Count];
                    if (Holder(place) != null || !GoTo(p, place)) return;
                    p.State = line.People.Count == 0 ? "ticket" : "line";
                    line.People.Add(p);
                }
        }

        void MoveUp(WaitingLine line)
        {
            line.People.RemoveAll(delegate(RoomPerson p) { return p.Gone || p.Leaving; });
            for (int k = 0; k < line.People.Count; k++)
            {
                RoomPerson p = line.People[k];
                RoomSpot want = line.Places[k];
                if (p.Spot == want || Holder(want) != null) continue;
                if (GoTo(p, want)) p.State = k == 0 ? "ticket" : "line";
            }
        }

        // the door shuts: whoever is not through it is too late
        void TooLate(int flight)
        {
            foreach (RoomPerson p in People.FindAll(delegate(RoomPerson q) { return q.Role == Passenger && !q.Leaving && q.State != "through" && q.State != "landed" && FlightOf(q) == flight; }))
            {
                Missed++;
                foreach (WaitingLine line in Lines) line.People.Remove(p);
                Gone_(p);
                Leave(p);
            }
        }

        void Gone_(RoomPerson p) { flightOf.Remove(p); }

        // off the aircraft: out of the door of the gate and away to the lobby
        void ComeOff(int gate)
        {
            RoomPerson p = Come(Passenger, 100 + Rng.Next(1 << 20));
            p.I = GatesInterior.GateI(gate) + Between(-0.35, 0.35); p.J = 0.15; p.Face = Heading.South; p.Carry = Rng.NextDouble() < 0.5 ? Case : Bag;
            List<double[]> way = Room.Path(p.I, p.J, Room.InI, Room.InJ + Between(-0.4, 0.4));
            if (way == null) { Remove(p); return; }
            Claim(p, null, way);
            p.State = "landed"; p.Items = gate;
            Deplaned++;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Passenger) return;
            if (p.State == "landed")
            {
                if (p.Way.Count > 0) return;
                Leave(p);                                                              // out by the door to the lobby
                return;
            }
            if (p.State == "through")
            {
                p.Alpha = Math.Max(0, Math.Min(1, (p.J - 0.08) / 0.5));                 // gone through the door
                if (p.Way.Count > 0) return;
                Boarded++;
                Gone_(p);
                Remove(p);
                return;
            }
            if (p.State != "wait" && p.Stood > 60) { foreach (WaitingLine line in Lines) line.People.Remove(p); TakeSeat(p, p.Items); return; }
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "buffet":
                case "shop":
                    if (fresh) { p.Wait = Between(4, 10); return; }
                    if (p.Wait > 0) return;
                    TakeSeat(p, p.Items);
                    return;
                case "wc":
                    if (fresh) { p.Wait = Between(5, 10); return; }
                    if (p.Wait > 0) { p.Alpha = Math.Max(0, Math.Min(1, Math.Max(1 - p.Stood * 2, 1 - p.Wait * 2))); return; }     // in at the door and out again
                    TakeSeat(p, p.Items);
                    return;
                case "ticket":
                    if (p.Spot.Group != "boardhead") return;
                    if (fresh) { p.Wait = 0.4; return; }
                    FlightStatus now;
                    if (p.Wait > 0 || !seen.TryGetValue(FlightOf(p), out now) || now != FlightStatus.Boarding) return;
                    double c = p.Spot.I;
                    p.Items = p.Spot.Index;                                            // the gate they go through
                    foreach (WaitingLine line in Lines) line.People.Remove(p);
                    List<double[]> way = new List<double[]>();
                    way.Add(new[] { c, 1.0 }); way.Add(new[] { c, 0.08 });
                    Release(p); Claim(p, null, way);
                    p.State = "through";
                    return;
            }
        }
    }
}
