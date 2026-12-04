// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClaudeTogether
{
    // The canteen on the floor above: at half past eleven the cleaner starts cooking; from twelve the workers queue at the serving bar, take a
    // tray, have it filled, sit and eat, and put the dirty tray on the cart; afterwards the cleaner takes the trays to the kitchen sink and
    // washes them. It runs on the time of day (Crowd.Now), which the floor view sets from the clock; a crowd whose Now is not set has no lunch.
    sealed partial class Crowd
    {
        public const double CookFrom = 11.5, LunchFrom = 12.0, LunchTo = 13.0;

        /// <summary>The time of day the building lives in. Not set (the default): no lunch, no cooking.</summary>
        public DateTime Now = DateTime.MinValue;
        /// <summary>When true the crowd moves <see cref="Now"/> on by itself (tests); the floor view sets it from the clock instead.</summary>
        public bool AutoClock;

        public int CleanTrays = 16;
        public int DirtyTrays;

        int lunchDay = -1;
        readonly Dictionary<Npc, double> lunchDelay = new Dictionary<Npc, double>();
        readonly HashSet<Npc> lunchDone = new HashSet<Npc>();
        int cookDay = -1;
        Spot[] canteenLane;

        public double Hour { get { return Now.Hour + Now.Minute / 60.0 + Now.Second / 3600.0; } }
        int DayKey() { return Now.Year * 400 + Now.DayOfYear; }
        bool ClockSet { get { return Now != DateTime.MinValue; } }

        /// <summary>The pots on the serving bar are hot and the food is served.</summary>
        public bool Serving { get { return upperLayout != null && ClockSet && Hour >= LunchFrom && Hour < LunchTo + 0.25; } }

        void StepCanteen(double seconds, Dictionary<string, int> deskOf)
        {
            if (upperLayout == null) return;
            if (AutoClock && ClockSet) Now = Now.AddSeconds(seconds);
            if (!ClockSet) return;
            if (DayKey() != lunchDay) { lunchDay = DayKey(); lunchDelay.Clear(); lunchDone.Clear(); }
            double h = Hour;
            if (h < LunchFrom || h >= LunchTo) return;
            double elapsed = (h - LunchFrom) * 3600.0;
            foreach (Npc n in Npcs.ToArray())
            {
                if (n.Repairman || n.Helper || n.Cleaner || n.Courier || n.Leaving || n.Out != null || lunchDone.Contains(n)) continue;
                if (!deskOf.ContainsKey(n.Account)) continue;
                double wait;
                if (!lunchDelay.TryGetValue(n, out wait)) { wait = Between(0, 420); lunchDelay[n] = wait; }       // not all at the stroke of twelve
                if (elapsed < wait) continue;
                if ((n.Plan.Count > 0 && n.Presence != Presence.Idle) || n.Walking || n.Riding || n.Meeting != null || n.Praying || n.Delivery || n.Queueing || n.HasCue || (n.Goal != null && n.Goal.Inside)) continue;
                lunchDone.Add(n);
                if (n.Presence == Presence.Busy && rng.NextDouble() < 0.5) continue;                              // some of the busy ones work through
                n.Lunching = true;
                n.Dozing = false;
                n.Plan.Clear();
                n.Plan.Add("tray"); n.Plan.Add("serve"); n.Plan.Add("dine"); n.Plan.Add("trayback"); n.Plan.Add(EndStep(n));
                n.Wait = 0;
            }
        }

        /// <summary>The places in the lane in front of the bar where workers wait for their turn.</summary>
        Spot[] CanteenLane()
        {
            if (canteenLane != null) return canteenLane;
            List<Spot> list = new List<Spot>();
            if (upperLayout != null)
                for (int x = 23; x >= 20; x--)
                {
                    if (!upperLayout.Walkable(x, 11)) continue;
                    Spot s = new Spot();
                    s.Level = 1; s.Group = "queue"; s.Id = "lane"; s.Dynamic = true; s.Tx = x; s.Ty = 11; s.Fx = x + 0.5; s.Fy = 11.55; s.Face = Facing.Right; s.Pose = Pose.Stand; s.Min = s.Max = 1e6;
                    list.Add(s);
                }
            canteenLane = list.ToArray();
            return canteenLane;
        }

        // ---------- the cleaner's part: cooking and the dishes ----------

        bool CookDue() { return ClockSet && Hour >= CookFrom && Hour < LunchFrom && cookDay != DayKey(); }
        bool DishesDue() { return DirtyTrays > 0 && !Serving; }

        void StartCook(Npc n)
        {
            cookDay = DayKey();
            cleanTask = CleanTask.Cook;
            cleanPhase = 0;
        }

        void StepCookTask(Npc n, double seconds)
        {
            if (cleanPhase == 0)
            {
                if (!GoTo(n, Dyn(1, 28, 11, 29.0, 11.45, Facing.Up, Pose.Stand))) { GoRest(n); return; }
                cleanPhase = 1;
                return;
            }
            n.Cooking = true;                                             // stirring the pots until the lunch is over
            if (ClockSet && Hour >= LunchTo) { n.Cooking = false; GoRest(n); }
        }

        int carriedTrays;

        void StartDishes(Npc n)
        {
            cleanTask = CleanTask.Dishes;
            cleanPhase = 0;
        }

        void StepDishesTask(Npc n, double seconds)
        {
            switch (cleanPhase)
            {
                case 0:
                    if (!GoTo(n, Dyn(1, 21, 15, 21.45, 15.5, Facing.Left, Pose.Stand))) { GoRest(n); return; }
                    cleanPhase = 1; cleanTimer = 2.0;
                    return;
                case 1:
                    n.Picking = true;
                    cleanTimer -= seconds;
                    if (cleanTimer > 0) return;
                    carriedTrays = DirtyTrays;
                    DirtyTrays = 0;
                    n.Carry = 3;
                    cleanPhase = 2;
                    return;
                case 2:
                    {
                        Spot sink = errands.FirstOrDefault(s => s.Id == "ksink" && !Taken(s, n)) ?? errands.FirstOrDefault(s => s.Id == "ksink");
                        if (sink == null || !GoTo(n, sink)) { DirtyTrays += carriedTrays; carriedTrays = 0; n.Carry = 0; GoRest(n); return; }
                        cleanPhase = 3; cleanTimer = 6.0;
                        return;
                    }
                case 3:
                    cleanTimer -= seconds;
                    if (cleanTimer > 0) return;
                    cleanPhase = 4;
                    return;
                case 4:
                    if (!GoTo(n, Dyn(1, 24, 11, 24.5, 11.45, Facing.Up, Pose.Stand))) { CleanTrays += carriedTrays; carriedTrays = 0; n.Carry = 0; GoRest(n); return; }
                    cleanPhase = 5; cleanTimer = 1.5;
                    return;
                default:
                    n.Picking = true;
                    cleanTimer -= seconds;
                    if (cleanTimer > 0) return;
                    CleanTrays += carriedTrays;                           // the clean trays are on the stack again
                    carriedTrays = 0;
                    n.Carry = 0;
                    GoRest(n);
                    return;
            }
        }
    }
}
