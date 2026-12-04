// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    enum BState { InCar, Walk, Swim, Lie, Sit, Build, Gone }

    /// <summary>A person on the coast. Places are in tiles (i grows to the lower right, j to the lower left; the sea is at large j).</summary>
    sealed class BeachPerson
    {
        public int Id, Group, Style, Plan;       // Plan: 0 swim, 1 lie in the sun, 2 build a sand castle, 3 stroll along the water
        public bool Kid;
        public double X, Y, FaceI, FaceJ, Walked, Timer, Speed, Phase;
        public BState State;
        public List<double[]> Way = new List<double[]>();
        public bool Returning, Arrived, HomeIsCar;
        public double Delay;                      // seconds before it gets out of the car
        public CityProp Seat;                     // the lounger or towel it lies on
        public bool AlongJ, OnOwnTowel;           // the way it lies; true when it spreads a towel of its own
        public double TowelI, TowelJ;
        public Castle Castle;
        public double SwimTx, SwimTy, SitUp;      // where it swims to; how long it has been sitting up while lying
        public double Wade;                       // 0 on the sand to 1 in deep water: how far the water comes up the body
    }

    sealed class BeachGroup
    {
        public int Id;
        public readonly List<BeachPerson> People = new List<BeachPerson>();
        public CityCar Car;                       // null for people who came on foot
        public Bay Bay;
        public int Edge = -1;                     // 0 west, 1 east for people on foot
        public bool Leaving;
        public double Age;
    }

    /// <summary>A castle of sand: a child builds it (Built from 0 to 1); when everybody has gone it is washed away.</summary>
    sealed class Castle
    {
        public double I, J, Built, Age, Gone;
        public BeachPerson Builder;
    }

    /// <summary>
    /// The life on the coast, simulated. People come in cars (which park in the car park, see <see cref="CityFlow"/>) or on foot along the boardwalk;
    /// each one then does something: swims, lies in the sun on a lounger or a towel, builds a sand castle (children), or strolls along the water; after
    /// a few minutes they go back to their car (the whole family leaves together) or to where they came from.
    /// </summary>
    sealed class BeachLife
    {
        public const int MaxPeople = 64, MaxGroups = 18;
        public const double GateB = 51.9, GateA = 50.1;            // where people step out on the aisle side of the bays (row B / row A)
        static readonly double[] Boulevards = { 19.0, 28.0, 37.0, 46.0 };      // the middles of the walks between the blocks of bays

        public readonly List<BeachGroup> Groups = new List<BeachGroup>();
        public readonly List<Castle> Castles = new List<Castle>();
        public readonly List<CityCar> Parked = new List<CityCar>();
        readonly Dictionary<int, BeachGroup> bayGroup = new Dictionary<int, BeachGroup>();
        readonly HashSet<CityProp> taken = new HashSet<CityProp>();
        readonly HashSet<int> reserved = new HashSet<int>();
        readonly Random rng;
        public double Time;
        double walkInTimer = 6;
        int nextId = 1;
        public int Arrivals, Departures;

        public BeachLife(int seed)
        {
            rng = new Random(seed ^ 0x5bd1e995);
            foreach (double[] s in CityMap.CastleSites) { Castle c = new Castle(); c.I = s[0]; c.J = s[1]; Castles.Add(c); }
        }

        public int PeopleCount { get { int n = 0; foreach (BeachGroup g in Groups) foreach (BeachPerson p in g.People) if (p.State != BState.InCar && p.State != BState.Gone) n++; return n; } }

        double Between(double a, double b) { return a + (b - a) * rng.NextDouble(); }

        // ---------- the car park ----------

        /// <summary>True when a car may be let in: there is a bay and the beach is not too full.</summary>
        public bool WantsCar()
        {
            return Groups.Count < MaxGroups && PeopleCount < MaxPeople - 4 && reserved.Count < CityMap.Bays.Length - 2;
        }

        /// <summary>Takes a bay for a car on its way in (null when there is none).</summary>
        public Bay Reserve()
        {
            Bay[] bays = CityMap.Bays;
            List<Bay> free = new List<Bay>();
            foreach (Bay b in bays) if (!reserved.Contains(b.Id)) free.Add(b);
            if (free.Count == 0) return null;
            // not the one in the corner every time: choose at random, a little more often the ones near the way in
            Bay pick = free[rng.Next(free.Count)];
            reserved.Add(pick.Id);
            return pick;
        }

        public void Release(Bay b) { reserved.Remove(b.Id); }

        /// <summary>The car has taken its bay: the family gets out.</summary>
        public void Park(CityCar car, Bay bay)
        {
            Parked.Add(car);
            BeachGroup g = new BeachGroup(); g.Id = nextId++; g.Car = car; g.Bay = bay;
            bayGroup[bay.Id] = g;
            int n = 1 + rng.Next(4);
            int kids = n >= 3 ? 1 + rng.Next(2) : (n == 2 && rng.Next(4) == 0 ? 1 : 0);
            for (int k = 0; k < n; k++)
            {
                BeachPerson p = NewPerson(g, k >= n - kids);
                p.HomeIsCar = true; p.State = BState.InCar; p.Delay = 0.8 + k * Between(0.6, 1.4);
                g.People.Add(p);
            }
            Groups.Add(g);
            Arrivals++;
        }

        BeachPerson NewPerson(BeachGroup g, bool kid)
        {
            BeachPerson p = new BeachPerson();
            p.Id = nextId++; p.Group = g.Id; p.Kid = kid; p.Style = rng.Next(1 << 24); p.Phase = rng.NextDouble() * 6.28;
            p.Speed = kid ? 0.62 : 0.5;
            return p;
        }

        /// <summary>A family whose car is ready to go (everybody is in), or null; the car park takes it out of its bay.</summary>
        public BeachGroup TakeDeparture()
        {
            foreach (BeachGroup g in Groups)
                if (g.Car != null && g.Leaving && Parked.Contains(g.Car)) return g;
            return null;
        }

        public void Departed(BeachGroup g)
        {
            Parked.Remove(g.Car);
            bayGroup.Remove(g.Bay.Id);                                  // the bay stays taken until the car is out of it
            Groups.Remove(g);
            Departures++;
        }

        // ---------- choosing what to do ----------

        static double Dist(double ax, double ay, double bx, double by) { double dx = bx - ax, dy = by - ay; return Math.Sqrt(dx * dx + dy * dy); }

        CityProp FreeSeat(double nearI, double nearJ)
        {
            List<CityProp> free = new List<CityProp>();
            foreach (CityProp l in CityMap.Loungers) if (!taken.Contains(l)) free.Add(l);
            foreach (CityProp l in CityMap.Towels) if (!taken.Contains(l)) free.Add(l);
            if (free.Count == 0) return null;
            free.Sort(delegate(CityProp a, CityProp b) { return Dist(a.I, a.J, nearI, nearJ).CompareTo(Dist(b.I, b.J, nearI, nearJ)); });
            return free[rng.Next(Math.Min(free.Count, 6))];
        }

        Castle FreeCastle()
        {
            List<Castle> free = new List<Castle>();
            foreach (Castle c in Castles) if (c.Builder == null && c.Built < 0.05 && c.Gone <= 0) free.Add(c);
            return free.Count == 0 ? null : free[rng.Next(free.Count)];
        }

        /// <summary>Gives a person something to do and the way to it, from its first place (where it steps out of the car, or comes in along the boardwalk).</summary>
        void Choose(BeachGroup g, BeachPerson p)
        {
            double r = rng.NextDouble();
            if (p.Kid) p.Plan = r < 0.55 ? 2 : (r < 0.8 ? 0 : 3);
            else p.Plan = r < 0.33 ? 0 : (r < 0.76 ? 1 : 3);
            if (p.Plan == 2) { p.Castle = FreeCastle(); if (p.Castle == null) p.Plan = 0; }
            double ci = g.Car != null ? g.Bay.Cx : (g.Edge == 0 ? CityMap.IMin + 1 : CityMap.IMax - 1);
            if (p.Plan == 1)
            {
                p.Seat = FreeSeat(ci, 62);
                if (p.Seat != null) { taken.Add(p.Seat); p.AlongJ = p.Seat.Kind == 20 || (p.Seat.Seed % 10) % 2 == 0; }
                else { p.OnOwnTowel = true; p.AlongJ = rng.Next(2) == 0; p.TowelI = Between(CityMap.IMin + 3, CityMap.RiverI0 - 2); p.TowelJ = Between(60, 67); }
            }
            double tx, ty;
            switch (p.Plan)
            {
                case 0: tx = Math.Max(CityMap.IMin + 2, Math.Min(CityMap.RiverI0 - 2, ci + Between(-10, 10))); ty = CityMap.ShoreJ - 0.6; break;
                case 1: if (p.Seat != null) { tx = p.Seat.I; ty = p.Seat.J; } else { tx = p.TowelI; ty = p.TowelJ; } break;
                case 2: tx = p.Castle.I - 0.2; ty = p.Castle.J + 0.55; break;              // in front of it, so that it is seen
                default: tx = Math.Max(CityMap.IMin + 3, Math.Min(CityMap.RiverI0 - 2, ci + Between(-18, 18))); ty = CityMap.ShoreJ - 2.2; break;
            }
            p.Way.Clear();
            RouteOut(g, p, tx, ty);
        }

        /// <summary>The way from the door of the car (or from the edge of the boardwalk) to a place on the beach: through the nearest walk between the bays.</summary>
        void RouteOut(BeachGroup g, BeachPerson p, double tx, double ty)
        {
            if (g.Car != null)
            {
                Bay b = g.Bay;
                double gate = b.Row == 1 ? GateB : GateA;
                double ig = Boulevard(b.Cx) + (p.Id % 3 - 1) * 0.5;
                p.X = b.Cx + (p.Id % 2 == 0 ? 0.45 : -0.45); p.Y = gate;
                p.Way.Add(new[] { ig, gate });
                p.Way.Add(new[] { ig, 55.4 });
            }
            else
            {
                p.X = g.Edge == 0 ? CityMap.IMin + 0.5 : CityMap.IMax - 0.5; p.Y = 55.4 + (p.Id % 3) * 0.4;
            }
            p.Way.Add(new[] { tx, ty });
            p.State = BState.Walk; p.Arrived = false;
        }

        static double Boulevard(double i)
        {
            double best = Boulevards[0];
            foreach (double b in Boulevards) if (Math.Abs(b - i) < Math.Abs(best - i)) best = b;
            return best;
        }

        /// <summary>The way back to the car or the edge, from wherever the person is.</summary>
        void GoHome(BeachGroup g, BeachPerson p)
        {
            p.Returning = true;
            p.Way.Clear();
            if (p.State == BState.Swim || p.Y > CityMap.ShoreJ - 0.5) p.Way.Add(new[] { p.X, CityMap.ShoreJ - 0.7 });
            if (g.Car != null)
            {
                Bay b = g.Bay;
                double gate = b.Row == 1 ? GateB : GateA;
                double ig = Boulevard(p.X) + (p.Id % 3 - 1) * 0.5;
                p.Way.Add(new[] { p.X, 55.4 });
                p.Way.Add(new[] { ig, 55.4 });
                p.Way.Add(new[] { ig, gate });
                p.Way.Add(new[] { b.Cx + (p.Id % 2 == 0 ? 0.45 : -0.45), gate });
            }
            else
            {
                double ex = g.Edge == 0 ? CityMap.IMin + 0.5 : CityMap.IMax - 0.5;
                p.Way.Add(new[] { p.X, 55.6 });
                p.Way.Add(new[] { ex, 55.6 });
            }
            p.State = BState.Walk;
            if (p.Seat != null) { taken.Remove(p.Seat); p.Seat = null; }
            if (p.Castle != null && p.Castle.Builder == p) p.Castle.Builder = null;
        }

        // ---------- time ----------

        public void Step(double dt)
        {
            Time += dt;
            // people on foot come along the boardwalk now and then
            walkInTimer -= dt;
            if (walkInTimer <= 0)
            {
                walkInTimer = Between(14, 38);
                if (Groups.Count < MaxGroups && PeopleCount < MaxPeople - 3) WalkIn();
            }
            for (int gi = Groups.Count - 1; gi >= 0; gi--)
            {
                BeachGroup g = Groups[gi];
                g.Age += dt;
                bool allHome = true;
                foreach (BeachPerson p in g.People)
                {
                    StepPerson(g, p, dt);
                    if (p.State != BState.InCar && p.State != BState.Gone) allHome = false;
                    else if (p.State == BState.InCar && !p.Returning && p.Delay > -1) allHome = false;      // not out yet
                }
                if (allHome && g.People.Count > 0)
                {
                    if (g.Car != null) g.Leaving = true;
                    else { Groups.RemoveAt(gi); }
                }
            }
            foreach (Castle c in Castles)
            {
                c.Age += dt;
                if (c.Builder == null && c.Built > 0)
                {
                    c.Gone += dt;                                             // nobody is there: a wave takes it after a while
                    if (c.Gone > 55) { c.Built = Math.Max(0, c.Built - dt * 0.12); if (c.Built <= 0) { c.Built = 0; c.Gone = 0; } }
                }
            }
        }

        void WalkIn()
        {
            BeachGroup g = new BeachGroup(); g.Id = nextId++; g.Edge = rng.Next(2);
            int n = 1 + rng.Next(3);
            for (int k = 0; k < n; k++)
            {
                BeachPerson p = NewPerson(g, n >= 2 && k == n - 1 && rng.Next(3) == 0);
                p.Delay = k * Between(0.8, 1.8);
                p.State = BState.InCar;                                         // waits at the edge
                g.People.Add(p);
            }
            Groups.Add(g);
            Arrivals++;
        }

        void StepPerson(BeachGroup g, BeachPerson p, double dt)
        {
            switch (p.State)
            {
                case BState.InCar:
                    if (p.Returning || p.Delay <= -1) return;
                    p.Delay -= dt;
                    if (p.Delay <= 0) { p.Delay = -1; Choose(g, p); }
                    return;
                case BState.Gone: return;
                case BState.Walk: StepWalk(g, p, dt); return;
                case BState.Swim:
                    {
                        p.Timer -= dt;
                        double dx = p.SwimTx - p.X, dy = p.SwimTy - p.Y, d = Math.Sqrt(dx * dx + dy * dy);
                        if (d < 0.2) { p.SwimTx = Math.Max(CityMap.IMin + 2, Math.Min(CityMap.RiverI0 - 2, p.X + Between(-3, 3))); p.SwimTy = Between(CityMap.ShoreJ + 1.6, CityMap.BuoyJ - 0.8); }
                        else { double sp = 0.3 * dt; p.X += dx / d * sp; p.Y += dy / d * sp; p.FaceI = dx / d; p.FaceJ = dy / d; p.Walked += sp; }
                        p.Wade = Math.Min(1.0, Math.Max(0.0, (p.Y - CityMap.ShoreJ) / 1.5));
                        if (p.Timer <= 0) GoHome(g, p);
                        return;
                    }
                case BState.Lie:
                case BState.Sit:
                    p.Timer -= dt;
                    if (p.State == BState.Lie && rng.NextDouble() < dt * 0.012) { p.State = BState.Sit; p.SitUp = Between(4, 9); }
                    else if (p.State == BState.Sit) { p.SitUp -= dt; if (p.SitUp <= 0) p.State = BState.Lie; }
                    if (p.Timer <= 0) GoHome(g, p);
                    return;
                case BState.Build:
                    {
                        Castle c = p.Castle;
                        p.Timer -= dt;
                        if (c != null && c.Builder == p && c.Built < 1.0) c.Built = Math.Min(1.0, c.Built + dt / 55.0);
                        if (p.Timer <= 0) GoHome(g, p);
                        return;
                    }
            }
        }

        void StepWalk(BeachGroup g, BeachPerson p, double dt)
        {
            if (p.Way.Count == 0) { Arrive(g, p); return; }
            double[] w = p.Way[0];
            double dx = w[0] - p.X, dy = w[1] - p.Y, d = Math.Sqrt(dx * dx + dy * dy);
            double step = p.Speed * dt;
            if (p.Y > CityMap.ShoreJ - 0.2) { p.Wade = Math.Min(1.0, Math.Max(0.0, (p.Y - CityMap.ShoreJ + 0.2) / 1.5)); step *= 1.0 - 0.4 * p.Wade; }
            else p.Wade = 0;
            if (d <= step) { p.X = w[0]; p.Y = w[1]; p.Way.RemoveAt(0); p.Walked += d; return; }
            p.X += dx / d * step; p.Y += dy / d * step; p.Walked += step;
            p.FaceI = dx / d; p.FaceJ = dy / d;
        }

        void Arrive(BeachGroup g, BeachPerson p)
        {
            if (p.Returning)
            {
                p.State = g.Car != null ? BState.InCar : BState.Gone;
                p.Returning = true;
                if (g.Car != null) p.Delay = -1;
                return;
            }
            p.Arrived = true;
            switch (p.Plan)
            {
                case 0:
                    p.State = BState.Swim; p.Timer = Between(60, 180); p.SwimTx = p.X; p.SwimTy = Between(CityMap.ShoreJ + 1.4, CityMap.BuoyJ - 1.0);
                    break;
                case 1:
                    p.State = BState.Lie; p.Timer = Between(90, 280);
                    p.FaceI = 0; p.FaceJ = 1;
                    break;
                case 2:
                    if (p.Castle != null && p.Castle.Builder == null) { p.Castle.Builder = p; p.State = BState.Build; p.Timer = Between(90, 190); p.FaceI = 0.2; p.FaceJ = -0.55; }
                    else { p.Plan = 3; p.Way.Add(new[] { Math.Max(CityMap.IMin + 3, Math.Min(CityMap.RiverI0 - 2, p.X + Between(-8, 8))), CityMap.ShoreJ - 2.0 }); }
                    break;
                default:
                    if (p.Timer > 0) { GoHome(g, p); break; }                // the second end of the stroll: back
                    p.Way.Add(new[] { Math.Max(CityMap.IMin + 3, Math.Min(CityMap.RiverI0 - 2, p.X + Between(-12, 12))), CityMap.ShoreJ - 1.8 });
                    p.Timer = 0.5;
                    break;
            }
        }
    }
}
