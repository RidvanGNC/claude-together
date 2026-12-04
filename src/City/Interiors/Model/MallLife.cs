// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One thing somebody means to do in the mall: on which floor, and what.</summary>
    sealed class Errand
    {
        public int Floor;
        public string What;
        public Errand(int floor, string what) { Floor = floor; What = what; }
    }

    /// <summary>Somebody who is between two floors: in the lift, or in a cinema hall.</summary>
    sealed class Away
    {
        public RoomPerson Person;
        public int Floor;                           // where they come out
        public double Until;                        // not before this moment (a film)
        public bool Lift;
        public int Hall = -1;
    }

    /// <summary>
    /// The whole mall: its four floors live together. Shoppers come in on the ground floor with a few things in mind, walk to them, ride the escalators or the glass lift
    /// between the floors, look into windows, buy and carry bags, rest on the benches, eat at the food court, let children play, see a film or play a game, and go home.
    /// </summary>
    sealed class MallBuilding
    {
        public const int MaxVisitors = 60;
        public const double LiftStop = 5, LiftRide = 3;

        public readonly MallFloor[] Floors = new MallFloor[MallInterior.Floors];
        public readonly List<Away> Elsewhere = new List<Away>();
        public readonly Dictionary<RoomPerson, List<Errand>> Plans = new Dictionary<RoomPerson, List<Errand>>();
        public double Time;
        /// <summary>Counted for the tests: rides on the escalators and the lift, things bought, meals, films seen, games played, visitors gone home.</summary>
        public int Escalated, Lifted, Bought, Meals, Films, Games, Home;
        readonly Random rng;
        double arrival = 0.2;
        double lastHour = -1;

        public MallBuilding(int seed)
        {
            rng = new Random(seed);
            for (int k = 0; k < Floors.Length; k++) Floors[k] = new MallFloor(this, k, seed * 31 + k);
        }

        public static bool Open(double hour) { return hour >= 10 && hour < 22; }

        /// <summary>Where the lift is: a floor, or between two; and whether its doors are open.</summary>
        public double LiftAt(out bool open)
        {
            int[] order = { 0, 1, 2, 3, 2, 1 };
            double part = LiftStop + LiftRide, t = Time % (part * order.Length);
            int k = (int)(t / part);
            double in_ = t - k * part;
            open = in_ < LiftStop;
            if (open) return order[k];
            double u = (in_ - LiftStop) / LiftRide;
            return order[k] + (order[(k + 1) % order.Length] - order[k]) * u;
        }

        /// <summary>True while the film in a hall lets people in.</summary>
        public bool HallOpen(int hall) { return (Time + hall * 17) % 51 < 14; }

        public int Visitors
        {
            get
            {
                int n = Elsewhere.Count;
                foreach (MallFloor f in Floors) foreach (RoomPerson p in f.People) if (p.Role == MallFloor.Visitor) n++;
                return n;
            }
        }

        public void Step(double dt, double hour)
        {
            Time += dt;
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Open(hour) ? 0.8 + rng.NextDouble() * 1.8 : 25 + rng.NextDouble() * 30;
                if (Visitors < MaxVisitors) Arrive(hour);
            }
            lastHour = hour;
            foreach (MallFloor f in Floors) f.StepRoom(dt, hour);
            // those who come out of the lift or the cinema
            bool open; double at = LiftAt(out open);
            for (int k = Elsewhere.Count - 1; k >= 0; k--)
            {
                Away a = Elsewhere[k];
                if (a.Lift)
                {
                    if (!open || Math.Abs(at - a.Floor) > 0.01 || Time < a.Until) continue;
                    Floors[a.Floor].Adopt(a.Person, MallInterior.LiftDoorI + (rng.NextDouble() - 0.5) * 0.8, MallInterior.LiftDoorJ);
                    a.Person.Face = Heading.South; a.Person.State = "next"; Lifted++;
                }
                else
                {
                    if (Time < a.Until) continue;
                    Floors[a.Floor].Adopt(a.Person, MallInterior.HallI(a.Hall) + 0.9 + (rng.NextDouble() - 0.5), 0.35);
                    a.Person.Face = Heading.South; a.Person.State = "next"; a.Person.Carry = 0;
                }
                a.Person.Alpha = 0;
                Elsewhere.RemoveAt(k);
            }
        }

        void Arrive(double hour)
        {
            MallFloor ground = Floors[0];
            RoomPerson p = ground.Visit(100 + rng.Next(1 << 20));
            List<Errand> plan = new List<Errand>();
            int count = 2 + rng.Next(3), floor = 0;
            if (rng.NextDouble() < 0.1)
            {
                // a child off to the play corner, perhaps for something to eat
                p.Kid = true;
                plan.Add(new Errand(2, "play")); plan.Add(new Errand(2, rng.Next(2) == 0 ? "play" : "food"));
                count = 0;
            }
            for (int k = 0; k < count; k++)
            {
                // mostly a floor or two up, sometimes straight to the top
                if (k > 0 || rng.NextDouble() < 0.55) floor = rng.Next(MallInterior.Floors);
                int here = 1 + rng.Next(2);
                for (int n = 0; n < here; n++) plan.Add(new Errand(floor, Pick(floor)));
            }
            Plans[p] = plan;
            p.State = "next";
        }

        static readonly string[][] What =
        {
            new[] { "window", "browse", "browse", "bench", "info", "stand", "cart" },
            new[] { "window", "browse", "browse", "rail", "stand", "bench" },
            new[] { "food", "food", "food", "rail" },
            new[] { "cinema", "cinema", "arcade", "claw", "hockey", "popcorn" }
        };

        string Pick(int floor) { return What[floor][rng.Next(What[floor].Length)]; }
    }

    /// <summary>One floor of the mall and the people on it.</summary>
    sealed class MallFloor : InteriorLife
    {
        public const int Visitor = 0, Assistant = 1, Cook = 2, Clerk = 3;
        public const int Bag = 2, Tray = 9, Corn = 10;

        public readonly MallBuilding Mall;
        public readonly int Level;

        public MallFloor(MallBuilding mall, int level, int seed) : base(MallInterior.Make(level), seed)
        {
            Mall = mall; Level = level;
            foreach (RoomSpot s in Room.SpotsOf("assistant")) Staff(Assistant, 1000 + level * 77 + s.Index * 211, s);
            foreach (RoomSpot s in Room.SpotsOf("clerk")) Staff(Clerk, 2000 + s.Index * 313, s);
            foreach (RoomSpot s in Room.SpotsOf("cook")) Staff(Cook, 3000 + s.Index * 419, s);
            foreach (RoomSpot s in Room.SpotsOf("cashier")) Staff(Clerk, 4000 + s.Index * 521, s);
        }

        // looking at one floor lets the whole building live
        public override void Step(double dt, double hour) { Mall.Step(dt, hour); }

        public RoomPerson Visit(int style) { return Come(Visitor, style); }

        protected override string[] GuestPlaces { get { return new[] { "window", "browse", "bench", "rail" }; } }

        protected override void Think(double dt, double hour) { }

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        void Done(RoomPerson p)
        {
            List<Errand> plan;
            if (Mall.Plans.TryGetValue(p, out plan) && plan.Count > 0) plan.RemoveAt(0);
            p.State = "next"; p.Stood = 0; p.Wait = 0;
        }

        // what comes next: the next errand here, the way to another floor, or home
        void Next(RoomPerson p)
        {
            List<Errand> plan;
            if (!Mall.Plans.TryGetValue(p, out plan) || plan.Count == 0)
            {
                if (Level == 0) { Mall.Plans.Remove(p); Mall.Home++; Leave(p); return; }
                Travel(p, 0);
                return;
            }
            Errand e = plan[0];
            if (e.Floor != Level) { Travel(p, e.Floor); return; }
            string what = e.What;
            bool ok;
            if (what == "food") ok = To(p, "food", "food") || To(p, "foodq", "foodline");
            else if (what == "cinema") ok = To(p, "ticket", "ticket");
            else ok = To(p, what, what);
            if (!ok) { Done(p); if (p.State == "next" && Rng.NextDouble() < 0.3) To(p, "bench", "pause"); }
        }

        // one floor up or down by the escalator; further, mostly by the lift
        void Travel(RoomPerson p, int floor)
        {
            if (Math.Abs(floor - Level) > 1 && Rng.NextDouble() < 0.65 && To(p, "liftwait", "liftwait")) { p.Items = floor; return; }
            bool up = floor > Level;
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            List<double[]> way = Room.Path(fi, fj, up ? MallInterior.EscFoot : MallInterior.EscExit, up ? MallInterior.EscUpJ : MallInterior.EscDownJ);
            if (way == null) { if (To(p, "liftwait", "liftwait")) p.Items = floor; return; }
            Release(p); p.I = fi; p.J = fj;
            if (up)
            {
                way.Add(new[] { MallInterior.EscLow, MallInterior.EscUpJ, 0 });
                way.Add(new[] { MallInterior.EscHigh, MallInterior.EscUpJ, MallInterior.EscRise });
            }
            Claim(p, null, way);
            p.State = up ? "escup" : "escdown";
        }

        // to the floor next door by the escalator
        void Hand(RoomPerson p, bool up)
        {
            Remove(p);
            MallFloor other = Mall.Floors[Level + (up ? 1 : -1)];
            Mall.Escalated++;
            if (up)
            {
                other.Adopt(p, MallInterior.EscExit, MallInterior.EscUpJ);
                p.Lift = 0; p.State = "next"; p.Alpha = 0.3; p.Face = Heading.East;
                return;
            }
            // down: they come into sight at the top of the escalator below and ride down it
            other.Adopt(p, MallInterior.EscHigh, MallInterior.EscDownJ);
            p.Lift = MallInterior.EscRise; p.Alpha = 0.3; p.State = "landing";
            p.Way.Add(new[] { MallInterior.EscLow, MallInterior.EscDownJ, 0 });
            p.Way.Add(new[] { MallInterior.EscFoot, MallInterior.EscDownJ, 0 });
            p.Walking = true;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Visitor) return;
            switch (p.State)
            {
                case "next": Next(p); return;
                case "escup":
                    if (p.Way.Count > 0) return;
                    Hand(p, true);
                    return;
                case "escdown":
                    if (p.Way.Count > 0) return;
                    Hand(p, false);
                    return;
                case "landing":
                    if (p.Way.Count > 0) return;
                    p.Lift = 0; p.State = "next";
                    return;
            }
            if (p.Stood > 90) { Done(p); return; }                       // nobody stays for ever
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "pause":
                case "bench":
                    if (fresh) { p.Wait = Between(7, 18); return; }
                    if (p.Wait > 0) return;
                    if (p.State == "bench") Done(p); else p.State = "next";
                    return;
                case "window":
                case "info":
                case "stand":
                case "rail":
                case "arcade":
                case "claw":
                case "hockey":
                case "play":
                    if (fresh) { p.Wait = p.State == "arcade" || p.State == "hockey" || p.State == "play" ? Between(10, 22) : Between(4, 9); return; }
                    if (p.Wait > 0) return;
                    if (p.State == "arcade" || p.State == "claw" || p.State == "hockey") Mall.Games++;
                    Done(p);
                    return;
                case "browse":
                    if (fresh) { p.Wait = Between(7, 15); return; }
                    if (p.Wait > 0) return;
                    if (Rng.NextDouble() < 0.55) { p.Carry = Bag; Mall.Bought++; }
                    Done(p);
                    return;
                case "cart":
                case "popcorn":
                    if (fresh) { p.Wait = Between(4, 7); return; }
                    if (p.Wait > 0) return;
                    if (p.State == "popcorn") p.Carry = Corn;
                    Mall.Bought++;
                    Done(p);
                    return;
                case "foodline":
                    if (p.Spot.Group == "foodq")
                    {
                        RoomSpot head = Room.SpotsOf("food")[p.Spot.Index];
                        if (Holder(head) == null && GoTo(p, head)) p.State = "food";
                    }
                    return;
                case "food":
                    if (fresh) { p.Wait = Between(5, 9); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Tray; Mall.Bought++;
                    if (!To(p, "table", "eat")) Done(p);
                    return;
                case "eat":
                    if (fresh) { p.Wait = Between(16, 32); p.Carry = 0; return; }
                    if (p.Wait > 0) return;
                    Mall.Meals++;
                    Done(p);
                    return;
                case "ticket":
                    if (fresh) { p.Wait = Between(3, 5); return; }
                    if (p.Wait > 0) return;
                    int hall = Rng.Next(MallInterior.Halls);
                    p.Items = hall;
                    if (Rng.NextDouble() < 0.4 && To(p, "popcorn", "snack")) return;
                    if (!To(p, "hall" + hall, "queue")) Done(p);
                    return;
                case "snack":
                    if (fresh) { p.Wait = Between(3, 6); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Corn; Mall.Bought++;
                    if (!To(p, "hall" + p.Items, "queue")) Done(p);
                    return;
                case "queue":
                    if (!Mall.HallOpen(p.Items)) return;
                    // into the hall: gone for the length of the film
                    Done(p); Remove(p);
                    Away film = new Away(); film.Person = p; film.Floor = Level; film.Hall = p.Items; film.Until = Mall.Time + Between(28, 50);
                    Mall.Elsewhere.Add(film); Mall.Films++;
                    return;
                case "liftwait":
                    bool open; double at = Mall.LiftAt(out open);
                    if (!open || Math.Abs(at - Level) > 0.01) return;
                    Remove(p);
                    Away ride = new Away(); ride.Person = p; ride.Floor = p.Items; ride.Lift = true; ride.Until = Mall.Time + MallBuilding.LiftStop;
                    Mall.Elsewhere.Add(ride);
                    return;
            }
        }
    }
}
