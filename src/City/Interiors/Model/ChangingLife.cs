// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in one of the changing rooms of the sports hall. It belongs to the hall (<see cref="GymLife"/>) and lives with it: the players of one side come in
    /// through the door in a break, sit on the benches, see to their lockers or stand elsewhere for a while, and go back before the next game.
    /// </summary>
    sealed class ChangingLife : InteriorLife
    {
        public readonly GymLife Hall;
        public readonly int Side;
        /// <summary>Counted for the tests: players who came in.</summary>
        public int Visits;

        public ChangingLife(GymLife hall, int side, int seed) : base(ChangingInterior.Make(side), seed) { Hall = hall; Side = side; }

        /// <summary>The hall and its two rooms move together, whichever of them is looked at.</summary>
        public override void Step(double dt, double hour) { Hall.Step(dt, hour); }

        RoomSpot DoorSpot { get { return Room.SpotsOf("door")[0]; } }

        /// <summary>A player comes in from the hall.</summary>
        public void Receive(RoomPerson p)
        {
            RoomSpot door = DoorSpot;
            Adopt(p, door.I, door.J);
            p.State = "in"; p.Alpha = 0.2; p.Face = Heading.South; p.Posture = 0; Visits++;
        }

        /// <summary>A player is no longer here.</summary>
        public void Give(RoomPerson p) { Remove(p); }

        public void Empty() { foreach (RoomPerson p in People.ToArray()) Remove(p); }

        protected override void Think(double dt, double hour) { }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.State == "out") { if (p.Way.Count == 0) Hall.TakeBack(p, this); return; }
            if (Hall.Calling) { ToDoor(p); return; }
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.State == "walk") { p.State = "rest"; p.Wait = Between(6, 14); return; }
            if (p.State == "rest" && p.Wait > 0) return;
            double roll = Rng.NextDouble();
            RoomSpot next = FreeSpot(p.State == "in" || roll < 0.5 ? "bench" : (roll < 0.8 ? "locker" : "other")) ?? FreeSpot("bench");
            if (next != null && GoTo(p, next)) p.State = "walk";
            else { p.State = "rest"; p.Wait = 3; }
        }

        void ToDoor(RoomPerson p)
        {
            RoomSpot door = DoorSpot;
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            List<double[]> way = Room.Path(fi, fj, door.I, door.J);
            if (way == null) { way = new List<double[]>(); way.Add(new[] { door.I, door.J }); }
            Release(p); p.I = fi; p.J = fj; p.Wait = 0;
            Claim(p, null, way);
            p.State = "out";
        }
    }
}
