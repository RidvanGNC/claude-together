// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The whole station: the ground floor and the platforms live together. Travellers come in through the security arch, buy a ticket at a window or a machine, perhaps wait
    /// or have a coffee, go through a turnstile and down by an escalator, the stair or a lift, wait at the edge of their track and get on when the doors open. Those who arrive
    /// by train come up the same way and go out into the street. Time only moves forward.
    /// </summary>
    sealed class StationBuilding
    {
        public const int MaxTravellers = 42;

        public readonly StationFloor[] Floors = new StationFloor[StationInterior.Floors];
        public readonly List<Away> Elsewhere = new List<Away>();
        public double Time, Hour = 12;
        /// <summary>Counted for the tests: tickets, turnstiles passed, rides on a moving stair or the stair, rides in a lift, boardings, arrivals by train, coffees, people gone home.</summary>
        public int Tickets, Gated, Rode, Lifted, Boarded, Alighted, Coffees, Home;
        readonly Random rng;
        double arrival = 0.3;
        readonly int[] seenRun = { int.MinValue, int.MinValue };

        public StationBuilding(int seed)
        {
            rng = new Random(seed);
            for (int k = 0; k < Floors.Length; k++) Floors[k] = new StationFloor(this, k, seed * 31 + k);
        }

        public static bool Busy(double hour) { return (hour >= 7 && hour < 9.5) || (hour >= 16.5 && hour < 19.5); }

        public int Travellers
        {
            get
            {
                int n = Elsewhere.Count;
                foreach (StationFloor f in Floors) foreach (RoomPerson p in f.People) if (p.Role == StationFloor.Traveller && !p.Leaving) n++;
                return n;
            }
        }

        public StationTrain Train(int track) { return StationShow.Train(track, Time, Hour); }

        public void Step(double dt, double hour)
        {
            Time += dt; Hour = hour;
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = !StationShow.Running(hour) ? 60 : (Busy(hour) ? 0.8 + rng.NextDouble() * 2.0 : 2.0 + rng.NextDouble() * 5.0);
                if (StationShow.Running(hour) && Travellers < (Busy(hour) ? MaxTravellers : MaxTravellers * 2 / 3)) Floors[0].Newcomer(100 + rng.Next(1 << 20), rng);
            }
            // a train that has just opened its doors lets its passengers out
            for (int track = 0; track < 2; track++)
            {
                StationTrain t = Train(track);
                if (!t.Boarding || t.Run == seenRun[track]) continue;
                seenRun[track] = t.Run;
                int n = Busy(hour) ? 3 + rng.Next(5) : 1 + rng.Next(3);
                for (int k = 0; k < n && Travellers < MaxTravellers + 8; k++) Floors[1].Alight(track, rng.Next(StationShow.Doors), 100 + rng.Next(1 << 20), k * 0.8);
            }
            foreach (StationFloor f in Floors) f.StepRoom(dt, hour);
            for (int k = Elsewhere.Count - 1; k >= 0; k--)               // those who come out of a lift
            {
                Away a = Elsewhere[k];
                if (Time < a.Until || !StationShow.LiftOpen(a.Hall, Time)) continue;
                double i, j; StationInterior.LiftSpot(a.Floor, a.Hall, out i, out j);
                Floors[a.Floor].Adopt(a.Person, i, j);
                a.Person.Alpha = 0; a.Person.State = a.Floor == 1 ? "toplatform" : "exit";
                a.Person.Face = a.Floor == 0 ? Heading.South : Heading.East;
                Lifted++;
                Elsewhere.RemoveAt(k);
            }
        }
    }

    /// <summary>One floor of the station.</summary>
    sealed class StationFloor : InteriorLife
    {
        public const int Traveller = 0, Clerk = 1, Guard = 2, Barista = 3, Seller = 4, Attendant = 5, Info = 6;
        public const int Bag = 2, Case = 8, Cup = 9;
        public const double RideSpeed = 0.75;

        public readonly StationBuilding Station;
        public readonly int Level;

        public StationFloor(StationBuilding station, int level, int seed) : base(StationInterior.Make(level), seed)
        {
            Station = station; Level = level;
            foreach (RoomSpot s in Room.SpotsOf("clerk")) Staff(Clerk, 900 + s.Index * 131, s);
            foreach (RoomSpot s in Room.SpotsOf("barista")) Staff(Barista, 1900 + s.Index * 151, s);
            foreach (RoomSpot s in Room.SpotsOf("seller")) Staff(Seller, 2900, s);
            foreach (RoomSpot s in Room.SpotsOf("guard")) Staff(Guard, 3900, s);
            foreach (RoomSpot s in Room.SpotsOf("info")) Staff(Info, 4900, s);
            List<RoomSpot> edge = Room.SpotsOf("edge");
            if (edge.Count > 1) Staff(Attendant, 5900, edge[0]);
        }

        // looking at one floor lets the whole station live
        public override void Step(double dt, double hour) { Station.Step(dt, hour); }

        protected override string[] GuestPlaces { get { return new[] { "bench", "cafeseat" }; } }

        protected override void Think(double dt, double hour) { }

        // people stand still on a moving stair and are carried
        protected override double SpeedOf(RoomPerson p) { return p.State == "ride" || p.State == "landing" ? RideSpeed : Speed; }

        // what a traveller keeps: Items is the track they travel on (0 or 1)

        public void Newcomer(int style, Random rng)
        {
            RoomPerson p = Come(Traveller, style);
            p.Carry = rng.NextDouble() < 0.3 ? Case : (rng.NextDouble() < 0.35 ? Bag : 0);
            p.Kid = rng.NextDouble() < 0.07;
            p.Items = rng.Next(2);
            p.State = "arch";
        }

        public void Alight(int track, int door, int style, double delay)
        {
            double j = track == 0 ? StationInterior.TrackAJ1 + 0.45 : StationInterior.TrackBJ0 - 0.45;
            RoomPerson p = Come(Traveller, style);
            p.I = StationShow.DoorI(door); p.J = j; p.Face = track == 0 ? Heading.South : Heading.North;
            p.Carry = Rng.NextDouble() < 0.3 ? Case : (Rng.NextDouble() < 0.3 ? Bag : 0);
            p.Items = track; p.State = "off"; p.Wait = delay; p.Alpha = 0;
            Station.Alighted++;
        }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        // where somebody walks from: the place beside their seat when they are at one
        void From(RoomPerson p, out double i, out double j)
        {
            i = p.I; j = p.J;
            if (p.Spot != null && p.Arrived) { i = p.Spot.FromI; j = p.Spot.FromJ; }
        }

        // down (from the hall) or up (from the platforms): the lift for some, the stair for some, else a moving stair
        void Travel(RoomPerson p)
        {
            bool down = Level == 0;
            double lift = p.Carry == Case ? 0.5 : 0.12;
            if (Rng.NextDouble() < lift)
            {
                List<RoomSpot> free = Room.SpotsOf("lift").FindAll(delegate(RoomSpot s) { return Holder(s) == null; });
                if (free.Count > 0)
                {
                    RoomSpot near = free[0];
                    foreach (RoomSpot s in free) if (Math.Abs(s.I - p.I) + Math.Abs(s.J - p.J) < Math.Abs(near.I - p.I) + Math.Abs(near.J - p.J)) near = s;
                    if (GoTo(p, near)) { p.State = "liftwait"; return; }
                }
            }
            double fi, fj; From(p, out fi, out fj);
            List<double[]> way;
            if (Rng.NextDouble() < 0.3)
            {
                // the stair: walked, down on one half and up on the other
                if (Level == 0)
                {
                    double i = (down ? StationInterior.StairI0 + 0.6 : StationInterior.StairI0 + 4.6) + Rng.NextDouble() * 2.6;
                    way = Room.Path(fi, fj, i, StationInterior.MouthJ);
                    if (way == null) return;
                    way.Add(new[] { i, StationInterior.PitJ, 0 }); way.Add(new[] { i, 0.5, -StationInterior.Deep });
                }
                else
                {
                    double j = StationInterior.StairJ0 + 0.25 + Rng.NextDouble() * (StationInterior.StairJ1 - StationInterior.StairJ0 - 0.5);
                    way = Room.Path(fi, fj, StationInterior.RunMouthI, j);
                    if (way == null) return;
                    way.Add(new[] { StationInterior.RunI, j, 0 }); way.Add(new[] { 0.5, j, StationInterior.Deep });
                }
                Release(p); p.I = fi; p.J = fj;
                Claim(p, null, way);
                p.State = "stairs";
                return;
            }
            // a moving stair that goes the right way, the nearer one
            int best = -1;
            double dist = 1e9;
            for (int k = 0; k < 4; k++)
            {
                if (StationInterior.EscDownWay[k] != down) continue;
                double d = Level == 0 ? Math.Abs(StationInterior.EscI[k] - fi) : Math.Abs(StationInterior.RunJ[k] - fj);
                if (d < dist) { dist = d; best = k; }
            }
            if (Level == 0)
            {
                double i = StationInterior.EscI[best];
                way = Room.Path(fi, fj, i, StationInterior.MouthJ);
                if (way == null) return;
                way.Add(new[] { i, StationInterior.PitJ, 0 }); way.Add(new[] { i, 0.5, -StationInterior.Deep });
            }
            else
            {
                double j = StationInterior.RunJ[best];
                way = Room.Path(fi, fj, StationInterior.RunMouthI, j);
                if (way == null) return;
                way.Add(new[] { StationInterior.RunI, j, 0 }); way.Add(new[] { 0.5, j, StationInterior.Deep });
            }
            Release(p); p.I = fi; p.J = fj;
            Claim(p, null, way);
            p.State = "ride-to";
        }

        // out of sight on one floor, into sight on the other, coming the rest of the way
        void Hand(RoomPerson p, bool stairs)
        {
            double wasI = p.I, wasJ = p.J;
            int k = 0;                                          // which moving stair they were on: the nearest of those going their way
            for (int n = 0; n < 4; n++)
            {
                if (StationInterior.EscDownWay[n] != (Level == 0)) continue;
                if (StationInterior.EscDownWay[k] != (Level == 0) || (Level == 0 ? Math.Abs(StationInterior.EscI[n] - wasI) < Math.Abs(StationInterior.EscI[k] - wasI) : Math.Abs(StationInterior.RunJ[n] - wasJ) < Math.Abs(StationInterior.RunJ[k] - wasJ))) k = n;
            }
            Remove(p);
            StationFloor other = Station.Floors[1 - Level];
            Station.Rode++;
            List<double[]> way = new List<double[]>();
            if (Level == 0)
            {
                // down: they appear high at the left end of the platforms
                double j = stairs ? StationInterior.StairJ0 + 0.25 + (wasI - StationInterior.StairI0) % 1.0 * 0.9 : StationInterior.RunJ[k];
                other.Adopt(p, 0.5, j);
                p.Lift = StationInterior.Deep; p.Face = Heading.East;
                way.Add(new[] { StationInterior.RunI, j, 0.0 }); way.Add(new[] { StationInterior.RunMouthI, j, 0.0 });
            }
            else
            {
                // up: they appear low in the pit of the hall
                double i = stairs ? StationInterior.StairI0 + 4.6 + (wasJ - StationInterior.StairJ0) * 1.6 : StationInterior.EscI[k];
                other.Adopt(p, i, 0.5);
                p.Lift = -StationInterior.Deep; p.Face = Heading.South;
                way.Add(new[] { i, StationInterior.PitJ, 0.0 }); way.Add(new[] { i, StationInterior.MouthJ, 0.0 });
            }
            p.Alpha = 0.3;
            p.Way.AddRange(way); p.Walking = true;
            p.State = stairs ? "stairsend" : "landing";
        }

        void BoardTrain(RoomPerson p, int door)
        {
            double edge = p.Items == 0 ? StationInterior.TrackAJ1 + 0.3 : StationInterior.TrackBJ0 - 0.3;
            double i = StationShow.DoorI(door), fi, fj; From(p, out fi, out fj);
            List<double[]> way = Room.Path(fi, fj, i, edge);
            if (way == null) return;
            way.Add(new[] { i, p.Items == 0 ? StationInterior.TrackAJ1 - 0.35 : StationInterior.TrackBJ0 + 0.35 });
            Release(p); p.I = fi; p.J = fj;
            Claim(p, null, way);
            p.State = "board";
        }

        int NearestDoor(double i)
        {
            int best = 0;
            for (int n = 1; n < StationShow.Doors; n++) if (Math.Abs(StationShow.DoorI(n) - i) < Math.Abs(StationShow.DoorI(best) - i)) best = n;
            return best;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Attendant)
            {
                if (p.Way.Count > 0 || p.Wait > 0 || (p.Spot != null && !p.Arrived)) return;
                RoomSpot next = FreeSpot("edge");
                if (next != null) GoTo(p, next);
                p.Wait = Between(6, 16);
                return;
            }
            if (p.Role != Traveller || p.Guest != null) return;
            bool moving = p.Way.Count > 0 || (p.Spot != null && !p.Arrived);
            switch (p.State)
            {
                // ---------- the hall, on the way to a train ----------
                case "arch":
                    if (To(p, "arch", "archgo")) return;
                    if (p.Stood > 4) p.State = "ticket";
                    return;
                case "archgo":
                    if (moving) return;
                    if (p.Stood < 1.2) return;
                    p.State = Rng.NextDouble() < 0.75 ? "ticket" : "gate";
                    return;
                case "ticket":
                    {
                        bool window = Rng.NextDouble() < 0.4;
                        if (To(p, window ? "counter" : "machine", "buying")) return;
                        if (To(p, window ? "machine" : "counter", "buying")) return;
                        To(p, "queue", "queued");
                        return;
                    }
                case "queued":
                    if (moving) return;
                    if (p.Stood > 2 && (To(p, "counter", "buying") || To(p, "machine", "buying"))) return;
                    if (p.Stood > 45) p.State = "gate";
                    return;
                case "buying":
                    if (moving) return;
                    if (p.Stood > 3.5 + p.Style % 4)
                    {
                        Station.Tickets++;
                        double roll = Rng.NextDouble();
                        if (roll < 0.18 && To(p, "cafeq", "ordering")) return;
                        if (roll < 0.34 && To(p, "bench", "resting")) { p.Wait = Between(8, 24); return; }
                        if (roll < 0.42 && To(p, "kiosk", "kiosk")) { p.Wait = Between(3, 7); return; }
                        if (roll < 0.47 && To(p, "ask", "asking")) { p.Wait = Between(3, 8); return; }
                        p.State = "gate";
                    }
                    return;
                case "ordering":
                    if (moving) return;
                    if (p.Stood < 5) return;
                    Station.Coffees++; p.Carry = p.Carry == Case ? Case : Cup;
                    if (To(p, "cafeseat", "resting")) { p.Wait = Between(10, 26); return; }
                    p.State = "gate";
                    return;
                case "resting":
                case "kiosk":
                case "asking":
                    if (moving) return;
                    if (p.Wait > 0) return;
                    if (p.Carry == Cup) p.Carry = 0;
                    p.State = "gate";
                    return;
                case "gate":
                    {
                        // through the turnstiles to the head of the way down
                        double fi, fj; From(p, out fi, out fj);
                        double i = 8.0 + Rng.NextDouble() * 14.0;
                        List<double[]> way = Room.Path(fi, fj, i, 5.4);
                        if (way == null) { p.Wait = 2; return; }
                        Release(p); p.I = fi; p.J = fj;
                        Claim(p, null, way);
                        p.State = "through";
                        return;
                    }
                case "through":
                    if (p.Way.Count > 0) return;
                    Station.Gated++;
                    Travel(p);
                    return;

                // ---------- between the floors ----------
                case "liftwait":
                    if (moving) return;
                    if (StationShow.LiftOpen(p.Spot.Index, Station.Time))
                    {
                        Away ride = new Away(); ride.Person = p; ride.Floor = 1 - Level; ride.Lift = true; ride.Hall = p.Spot.Index; ride.Until = Station.Time + 5;
                        Remove(p);
                        Station.Elsewhere.Add(ride);
                    }
                    return;
                case "ride-to":
                    // walking to the head of the moving stair; once on it one stands
                    if (p.Way.Count <= 1) p.State = "ride";
                    return;
                case "ride":
                    if (p.Way.Count > 0) return;
                    Hand(p, false);
                    return;
                case "stairs":
                    if (p.Way.Count > 0) return;
                    Hand(p, true);
                    return;
                case "landing":
                case "stairsend":
                    if (p.Way.Count > 0) return;
                    p.Lift = 0;
                    p.State = Level == 1 ? "toplatform" : "exit";
                    return;

                // ---------- the platforms ----------
                case "toplatform":
                    if (To(p, p.Items == 0 ? "wait0" : "wait1", "waiting")) return;
                    if (To(p, "bench", "waiting")) return;
                    p.Wait = 3;
                    return;
                case "waiting":
                    {
                        if (moving) return;
                        if (Station.Train(p.Items).Boarding) { p.Wait = 0.2 + (p.Id % 9) * 0.35; p.State = "ready"; }       // not all at once
                        else if (!StationShow.Running(hour) && p.Stood > 30) p.State = "leaveplatform";
                        return;
                    }
                case "ready":
                    if (p.Wait > 0) return;
                    if (Station.Train(p.Items).Boarding) BoardTrain(p, NearestDoor(p.I));
                    else p.State = "waiting";
                    return;
                case "board":
                    if (p.Way.Count > 0)
                    {
                        // the doors have shut before they got there: back to waiting
                        if (Station.Train(p.Items).Doors < 0.4 && p.Way.Count > 1) { p.Way.Clear(); p.Walking = false; p.State = "toplatform"; }
                        return;
                    }
                    Station.Boarded++;
                    Remove(p);
                    return;
                case "off":
                    if (p.Wait > 0) return;
                    p.State = "leaveplatform";
                    return;
                case "leaveplatform":
                    Travel(p);
                    return;

                // ---------- the hall, on the way out ----------
                case "exit":
                    {
                        double fi, fj; From(p, out fi, out fj);
                        double i = 9.0 + Rng.NextDouble() * 12.0;
                        List<double[]> way = Room.Path(fi, fj, i, 8.6);
                        if (way == null) { p.Wait = 2; return; }
                        Release(p); p.I = fi; p.J = fj;
                        Claim(p, null, way);
                        p.State = "out";
                        return;
                    }
                case "out":
                    if (p.Way.Count > 0) return;
                    Station.Gated++; Station.Home++;
                    Leave(p);
                    return;
            }
        }
    }
}
