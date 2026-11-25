// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The street outside, from the point of view of the crowd: the cleaner takes a full bag of rubbish out to the dumpster, and the
    /// garbage truck comes by and empties it (see World.cs). The cleaner is out of sight in the office while she is in the street.
    /// </summary>
    sealed partial class Crowd
    {
        public const int BagFull = 4;                 // pieces of rubbish (and the waste of cooking, washing up, the cat) that fill one bag
        public readonly WorldLife Street = new WorldLife();
        public int CleanerBag;                        // how full the cleaner's bag is
        double tripAge = -1;                          // seconds since the cleaner left by the front door, -1 when she is not outside

        /// <summary>Seconds since the cleaner stepped out of the front door, or -1 when she is inside.</summary>
        public double TripAge { get { return tripAge; } }

        bool TrashDue() { return CleanerBag >= BagFull && entrance != null; }

        void StepWorld(double seconds)
        {
            if (upperLayout == null || !ClockSet) return;
            Street.Step(Hour, DayKey());
        }

        // phase 0: go to the front door; 1: out in the street; the bag is thrown at DumpsterTrip.TossAt
        bool bagThrown;

        void StepTrashTask(Npc n, double seconds)
        {
            if (cleanPhase == 0)
            {
                Spot door = Dyn(0, entrance.X, entrance.Y, entrance.X + 0.5, entrance.Y + 0.2, Facing.Up, Pose.Stand);
                if (!GoTo(n, door)) { CleanerBag = 0; GoRest(n); return; }
                cleanPhase = 1;
                return;
            }
            if (cleanPhase == 1)                                      // she has reached the door and steps out
            {
                n.Outside = true;
                n.X = entrance.X + 0.5; n.Y = entrance.Y + 0.2;
                tripAge = 0; bagThrown = false;
                cleanPhase = 2;
                return;
            }
            tripAge += seconds;
            if (!bagThrown && tripAge >= DumpsterTrip.TossAt) { bagThrown = true; Street.Add(1); CleanerBag = 0; }
            if (tripAge < DumpsterTrip.Seconds) return;
            n.Outside = false;
            tripAge = -1;
            n.X = entrance.X + 0.5; n.Y = entrance.Y + 0.6;
            GoRest(n);
        }
    }
}
