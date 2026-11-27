// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>Somebody in a room.</summary>
    sealed class RoomPerson
    {
        public int Id, Role, Style;
        public double I, J;
        public Heading Face = Heading.South;
        public bool Sitting, Walking, Leaving, Gone;
        public bool Kid;                            // a child: smaller
        public double Lift;                         // how high above the floor they stand (a stair, a gallery), pixels
        public int Posture;                         // at prayer or at rest (the mosque): 0 for the usual
        public bool Socks;                          // the shoes are off
        public double Walked;                       // tiles walked (the step of the picture)
        public double Alpha = 1;                    // people fade in at the door and out when they leave
        public readonly List<double[]> Way = new List<double[]>();
        public RoomSpot Spot;                       // the place they are at or going to
        public bool Arrived;                        // at the place (and seated, if it is a seat)
        public string State = "";
        public double Wait;                         // seconds left of what they do
        public int Ticket;                          // a number in a queue, 0 for none
        public int Carry;                           // what is in the hand: 0 nothing, 1 a shopping basket, 2 a bag, 3 a box of goods, 4 a book, 5 a newspaper
        public int Items;                           // how many things have been collected
        public double Stood;                        // seconds in the same state (a guard against anybody standing for ever)
    }

    /// <summary>
    /// The life in a room: people come in, walk to places, stay there and leave. A subclass says who comes and what they do. Time only moves forward, and the same seed
    /// always gives the same day.
    /// </summary>
    abstract class InteriorLife
    {
        public const double Speed = 0.9;            // tiles per second

        public readonly Interior Room;
        public readonly List<RoomPerson> People = new List<RoomPerson>();
        public double Time;
        protected readonly Random Rng;
        int nextId = 1;
        readonly Dictionary<RoomSpot, RoomPerson> taken = new Dictionary<RoomSpot, RoomPerson>();

        protected InteriorLife(Interior room, int seed) { Room = room; Rng = new Random(seed); }

        protected double Between(double a, double b) { return a + Rng.NextDouble() * (b - a); }

        /// <summary>Runs some of the life before the room is first looked at, so it is not empty.</summary>
        public void WarmUp(double seconds, double hour) { for (double t = 0; t < seconds; t += 0.1) Step(0.1, hour); }

        public virtual void Step(double dt, double hour) { StepRoom(dt, hour); }

        /// <summary>One moment of this room alone (a building of several rooms steps them together).</summary>
        public void StepRoom(double dt, double hour)
        {
            Time += dt;
            Think(dt, hour);
            for (int k = People.Count - 1; k >= 0; k--)
            {
                RoomPerson p = People[k];
                p.Stood += dt;
                if (p.Alpha < 1 && !p.Leaving) p.Alpha = Math.Min(1, p.Alpha + dt * 2);
                if (p.Way.Count > 0) Walk(p, dt);
                else if (p.Leaving) { p.Alpha -= dt * 2; if (p.Alpha <= 0) { Free(p); p.Gone = true; People.RemoveAt(k); } continue; }
                else if (p.Spot != null && !p.Arrived) Settle(p);
                if (!p.Walking && p.Wait > 0) p.Wait -= dt;
                Act(p, dt, hour);
            }
        }

        /// <summary>What the room itself does in a moment (new visitors, doors).</summary>
        protected abstract void Think(double dt, double hour);

        /// <summary>How fast somebody walks (tiles a second): players run.</summary>
        protected virtual double SpeedOf(RoomPerson p) { return Speed; }

        /// <summary>What one person does next; called every step.</summary>
        protected abstract void Act(RoomPerson p, double dt, double hour);

        void Walk(RoomPerson p, double dt)
        {
            double left = SpeedOf(p) * dt;
            while (left > 0 && p.Way.Count > 0)
            {
                double[] to = p.Way[0];                      // a place to walk to, with a height on the way up or down a stair
                double di = to[0] - p.I, dj = to[1] - p.J, d = Math.Sqrt(di * di + dj * dj);
                if (d > 1e-6) p.Face = Math.Abs(di) >= Math.Abs(dj) ? (di > 0 ? Heading.East : Heading.West) : (dj > 0 ? Heading.South : Heading.North);
                double go = Math.Min(left, d);
                if (to.Length > 2) p.Lift = d > go + 1e-6 ? p.Lift + (to[2] - p.Lift) * go / d : to[2];
                if (d > 1e-6) { p.I += di / d * go; p.J += dj / d * go; }
                left -= go; p.Walked += go;
                if (d - go < 1e-6) p.Way.RemoveAt(0);
            }
            p.Walking = p.Way.Count > 0;
        }

        /// <summary>The last step to a place: from where one walks to it, onto the seat or the spot, turned the right way.</summary>
        void Settle(RoomPerson p)
        {
            p.I = p.Spot.I; p.J = p.Spot.J; p.Face = p.Spot.Face; p.Sitting = p.Spot.Sit; p.Arrived = true; p.Walking = false; p.Stood = 0;
        }

        // ---------- places ----------

        /// <summary>Gives up the place one has (or is going to), without walking anywhere.</summary>
        protected void Release(RoomPerson p) { Free(p); p.Spot = null; p.Arrived = false; }

        /// <summary>Takes somebody in from another room of the building, at a place.</summary>
        public void Adopt(RoomPerson p, double i, double j)
        {
            p.Gone = false; p.Leaving = false; p.Spot = null; p.Arrived = false; p.Sitting = false; p.Walking = false; p.Wait = 0; p.Stood = 0;
            p.Way.Clear(); p.I = i; p.J = j;
            People.Add(p);
        }

        /// <summary>Takes somebody out of the room at once (when time has moved on while nobody was looking).</summary>
        protected void Remove(RoomPerson p) { Free(p); p.Gone = true; People.Remove(p); }

        /// <summary>Walks a way laid out by hand (up a stair, say) to a place that is taken at once; with no place, just along the way.</summary>
        protected void Claim(RoomPerson p, RoomSpot s, List<double[]> way)
        {
            Free(p);
            p.Spot = s; p.Arrived = false; p.Sitting = false; p.Walking = true; p.Stood = 0;
            if (s != null) taken[s] = p;
            p.Way.Clear(); p.Way.AddRange(way);
        }

        public RoomPerson Holder(RoomSpot s) { RoomPerson p; return taken.TryGetValue(s, out p) ? p : null; }

        /// <summary>A free place of a group, any of them, or null.</summary>
        protected RoomSpot FreeSpot(string group)
        {
            List<RoomSpot> free = Room.SpotsOf(group).FindAll(delegate(RoomSpot s) { return !taken.ContainsKey(s); });
            return free.Count == 0 ? null : free[Rng.Next(free.Count)];
        }

        void Free(RoomPerson p) { if (p.Spot != null && Holder(p.Spot) == p) taken.Remove(p.Spot); }

        /// <summary>Sends somebody to a place (they leave the one they have). False when there is no way there.</summary>
        protected bool GoTo(RoomPerson p, RoomSpot s)
        {
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            List<double[]> way = Room.Path(fi, fj, s.FromI, s.FromJ);
            if (way == null) return false;
            Free(p);
            if (p.Spot != null && p.Arrived) { p.I = fi; p.J = fj; }             // up from the seat
            p.Sitting = false; p.Arrived = false; p.Walking = true; p.Spot = s; p.Stood = 0;
            taken[s] = p;
            p.Way.Clear(); p.Way.AddRange(way);
            return true;
        }

        /// <summary>Sends somebody to the door; they fade away there.</summary>
        protected void Leave(RoomPerson p)
        {
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            List<double[]> way = Room.Path(fi, fj, Room.DoorI, Room.D - 0.25);
            Free(p);
            p.Spot = null; p.I = fi; p.J = fj; p.Sitting = false; p.Arrived = false; p.Leaving = true; p.State = "leave"; p.Stood = 0;
            p.Way.Clear();
            if (way != null) { p.Way.AddRange(way); p.Walking = true; }
        }

        /// <summary>A newcomer in the doorway.</summary>
        protected RoomPerson Come(int role, int style)
        {
            RoomPerson p = new RoomPerson(); p.Id = nextId++; p.Role = role; p.Style = style; p.I = Room.DoorI + Between(-0.5, 0.5); p.J = Room.D - 0.25; p.Face = Heading.North; p.Alpha = 0;
            People.Add(p);
            return p;
        }

        /// <summary>Somebody who is there from the start, at a place.</summary>
        protected RoomPerson Staff(int role, int style, RoomSpot s)
        {
            RoomPerson p = new RoomPerson(); p.Id = nextId++; p.Role = role; p.Style = style; p.Spot = s; taken[s] = p;
            p.I = s.I; p.J = s.J; p.Face = s.Face; p.Sitting = s.Sit; p.Arrived = true;
            People.Add(p);
            return p;
        }
    }
}
