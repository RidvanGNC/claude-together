// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The entrance of a block and its landings: neighbours come in from the street, look in their mailbox, wait on the bench, climb the stair, take the lift or go
    /// into a flat; others come down the stair, up from below, out of the lift or out of a flat. The porter is at the desk of the entrance hall. The doors of the lift
    /// open for whoever called it and for whoever comes out of it.
    /// </summary>
    sealed class EntranceLife : InteriorLife
    {
        public const int Neighbour = 0, Porter = 1;
        const int Cap = 5;
        public const double LiftWait = 1.6, LiftMove = 0.45;          // seconds until the car comes, and until the doors are open or shut
        const double LiftStays = 3.2;

        double arrival = 1.0;
        public int Mails;
        public int Climbed, Rode, CameDown;                           // how many have gone up or down the stair, used the lift, and come in from a stair or the lift

        public readonly int Floor, Floors;

        // the lift: when the car is here with its doors opening, until when they are held open, and where the car came from (for the floor shown above the doors)
        double liftHere = -100, liftUntil = -100;
        int liftFrom;
        int riders;                                                   // people in the car who step out when the doors are open

        public EntranceLife(int variant, int seed) : base(HomeInterior.Entrance(variant), seed)
        {
            Floor = HomeInterior.EntranceFloorOf(Room.Variant);
            Floors = HomeInterior.EntranceFloors(HomeInterior.EntranceDesignOf(Room.Variant));
            List<RoomSpot> desk = Room.SpotsOf("porter");
            if (desk.Count > 0) Staff(Porter, 8800 + HomeInterior.EntranceDesignOf(Room.Variant) * 71, desk[0]).State = "porter";
        }

        /// <summary>How far the doors of the lift are open now: 0 shut, 1 open.</summary>
        public double LiftOpen
        {
            get
            {
                double opening = (Time - liftHere) / LiftMove, shutting = (liftUntil + LiftMove - Time) / LiftMove;
                return Math.Max(0, Math.Min(1, Math.Min(opening, shutting)));
            }
        }

        /// <summary>The floor the lift shows above its doors, and which way the car is going (1 up, -1 down, 0 standing).</summary>
        public int LiftShows(out int going)
        {
            going = 0;
            if (Time >= liftHere || liftHere - Time > LiftWait) return Floor;
            double k = 1 - (liftHere - Time) / LiftWait;
            going = liftFrom < Floor ? 1 : (liftFrom > Floor ? -1 : 0);
            return liftFrom + (int)Math.Round((Floor - liftFrom) * k);
        }

        void CallLift()
        {
            if (Time <= liftUntil + LiftMove) { liftUntil = Math.Max(liftUntil, Math.Max(Time, liftHere) + LiftStays); return; }
            liftFrom = Floors > 1 ? (Floor + 1 + Rng.Next(Floors - 1)) % Floors : Floor;
            liftHere = Time + LiftWait; liftUntil = liftHere + LiftStays;
        }

        List<RoomPerson> Neighbours { get { return People.FindAll(delegate(RoomPerson q) { return q.Role == Neighbour && q.Guest == null; }); } }

        protected override void Think(double dt, double hour)
        {
            // those who ride the lift to this floor step out when its doors are open
            if (riders > 0 && LiftOpen > 0.95)
            {
                riders--;
                RoomPerson q = Newcomer((HomeInterior.LiftA + HomeInterior.LiftB) / 2, -0.4, 0);
                Claim(q, null, new List<double[]> { new[] { (HomeInterior.LiftA + HomeInterior.LiftB) / 2, 0.15, 0.0 }, new[] { 6.75, 0.8, 0.0 } });
                q.State = "arrive"; q.Face = Heading.South; q.Alpha = 1; CameDown++;        // seen at once in the open car
                liftUntil = Math.Max(liftUntil, Time + 1.4);
            }
            arrival -= dt;
            if (arrival > 0) return;
            bool busy = (hour >= 7 && hour < 9.5) || (hour >= 17 && hour < 20), night = hour >= 23 || hour < 6;
            arrival = night ? Between(60, 140) : busy ? Between(4, 10) : Between(9, 22);
            if (Neighbours.Count + riders >= Cap) return;
            Arrive();
        }

        // somebody new: from the street, a flat, the stair above or below, or the lift
        void Arrive()
        {
            List<string> from = new List<string>();
            if (Floor == 0) { from.Add("street"); from.Add("street"); }
            if (Room.SpotsOf("up").Count > 0) from.Add("above");
            if (Room.SpotsOf("down").Count > 0) from.Add("below");
            if (Room.SpotsOf("flat").Count > 0) from.Add("flat");
            if (Floors > 1) from.Add("lift");
            if (from.Count == 0) return;
            string way = from[Rng.Next(from.Count)];
            if (way == "lift") { riders++; CallLift(); return; }
            RoomPerson p;
            if (way == "street")
            {
                p = Come(Neighbour, 100 + Rng.Next(1 << 20));
                RoomSpot box = FreeSpot("mail");
                if (box != null && Rng.Next(3) > 0 && GoTo(p, box)) { p.State = "mail"; return; }
                p.State = "arrive";
                return;
            }
            if (way == "flat")
            {
                RoomSpot s = FreeSpot("flat");
                if (s == null) return;
                p = Newcomer(s.I, s.J, 0); p.State = "arrive"; p.Face = s.Face == Heading.North ? Heading.South : Heading.East;
                return;
            }
            if (Neighbours.Exists(delegate(RoomPerson q) { return q.State == "up" || q.State == "down" || q.State == "arrive-stair"; })) return;        // one at a time on the stair
            if (way == "above")
            {
                List<double[]> path = UpPath();
                path.Reverse();
                p = Newcomer(path[0][0], path[0][1], path[0][2]);
                path.RemoveAt(0); path.Add(new[] { HomeInterior.UpI, 0.4, 0.0 });
                Claim(p, null, path);
            }
            else
            {
                p = Newcomer(HomeInterior.DownI, -0.8, -9);
                Claim(p, null, new List<double[]> { new[] { HomeInterior.DownI, -0.2, 0.0 }, new[] { HomeInterior.DownI, 0.4, 0.0 } });
            }
            p.State = "arrive-stair"; CameDown++;
        }

        // a person who appears at a place inside (not at the way in)
        RoomPerson Newcomer(double i, double j, double lift)
        {
            RoomPerson p = Come(Neighbour, 100 + Rng.Next(1 << 20));
            p.I = i; p.J = j; p.Lift = lift;
            return p;
        }

        // from the foot of the first flight over the half landing to somewhere up the second, where one goes out of sight
        static List<double[]> UpPath()
        {
            double i = HomeInterior.UpI, turn = -(HomeInterior.FlightTo + 0.3), second = (HomeInterior.SecondA + HomeInterior.StairB) / 2;
            return new List<double[]>
            {
                new[] { i, -HomeInterior.FlightFrom, 0.0 }, new[] { i, -HomeInterior.FlightTo, HomeInterior.LandingZ }, new[] { i, turn, HomeInterior.LandingZ },
                new[] { second, -HomeInterior.SecondFrom, HomeInterior.LandingZ },
                new[] { second, -(HomeInterior.SecondFrom + 3 * HomeInterior.SecondRun), HomeInterior.LandingZ + 3 * HomeInterior.SecondRise }
            };
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Role == Porter) return;
            if (p.Leaving)
            {
                // fading away up the stair, down the well or into the lift
                if (p.State == "up" && p.Way.Count <= 1) p.Alpha = Math.Max(0.02, p.Alpha - dt * 1.1);
                if (p.State == "down" && p.J < -0.1) p.Alpha = Math.Max(0.02, p.Alpha - dt * 1.6);
                if (p.State == "into-lift") liftUntil = Math.Max(liftUntil, Time + 0.4);          // the doors wait
                return;
            }
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.State == "arrive-stair") { p.Lift = 0; p.State = "arrive"; }
            if (p.State == "wait-lift")
            {
                CallLift();
                if (LiftOpen < 0.95) return;
                Release(p);
                double mid = (HomeInterior.LiftA + HomeInterior.LiftB) / 2;
                Claim(p, null, new List<double[]> { new[] { mid, 0.2, 0.0 }, new[] { mid, -0.45, 0.0 } });
                p.Leaving = true; p.State = "into-lift"; Rode++;
                return;
            }
            if (p.Wait > 0) return;
            switch (p.State)
            {
                case "mail":
                    if (p.Carry == 0) { p.Carry = 5; Mails++; p.Wait = 3; return; }
                    break;
                case "lift":
                    p.State = "wait-lift"; CallLift(); return;
                case "up":
                case "down":
                {
                    bool up = p.State == "up";
                    Release(p);
                    List<double[]> way = up ? UpPath() : new List<double[]> { new[] { HomeInterior.DownI, -0.2, 0.0 }, new[] { HomeInterior.DownI, -0.85, -10.0 } };
                    Claim(p, null, way);
                    p.Leaving = true; p.State = up ? "up" : "down"; Climbed++;
                    return;
                }
                case "flat":
                    Release(p); p.Leaving = true; p.State = "home"; return;
                case "bench":
                    if (p.Sitting) { p.State = "arrive"; return; }
                    break;
                case "street":
                    return;
            }
            Next(p);
        }

        // where to next
        void Next(RoomPerson p)
        {
            List<string> to = new List<string>();
            if (Room.SpotsOf("up").Count > 0) to.Add("up");
            if (Room.SpotsOf("down").Count > 0) { to.Add("down"); to.Add("down"); }
            if (Floors > 1) { to.Add("lift"); to.Add("lift"); }
            if (Room.SpotsOf("flat").Count > 0) to.Add("flat");
            if (Floor == 0 && p.State == "mail") to.Add("wait");
            if (Floor == 0 && p.State == "arrive") { to.Add("street"); to.Add("street"); }
            for (int tries = 0; tries < 4 && to.Count > 0; tries++)
            {
                string pick = to[Rng.Next(to.Count)];
                if (pick == "street") { p.Carry = 0; Leave(p); return; }
                RoomSpot s = FreeSpot(pick);
                if (s == null || !GoTo(p, s)) continue;
                p.State = pick == "wait" ? "bench" : pick;
                p.Wait = pick == "wait" ? Between(8, 22) : pick == "flat" ? 0.8 : 0.2;
                return;
            }
            if (p.Stood > 30) { Release(p); p.Leaving = true; p.State = "home"; return; }
            p.Wait = 2;
        }
    }
}
