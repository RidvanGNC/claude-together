// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The crowd: what a worker does (plans and steps).
    sealed partial class Crowd
    {
        // ---------- what a worker does ----------

        void Step(Npc n, double seconds, Dictionary<string, int> deskOf, Action<string> use)
        {
            if (StepLift(n, seconds)) return;
            if (n.Out != null && n.Out.Phase == Outing.ToDoor && n.Presence == Presence.Busy) { n.Out = null; n.Way = null; n.Walking = false; n.Goal = null; n.Wait = 0; }       // the work calls before it is out
            if (n.Way != null) { Walk(n, seconds, use); return; }
            if (n.Leaving) { Remove(n); return; }
            if (n.Out != null && StepOuting(n, seconds)) return;
            if (n.Meeting != null) { StepMeeting(n, seconds); return; }
            if (!n.Queueing && n.Blush > 0) n.Blush = Math.Max(0.0, n.Blush - 0.15 * seconds);
            if (n.Queueing && !n.Walking && StepQueue(n, seconds)) return;
            int desk;
            Spot mine = deskOf.TryGetValue(n.Account, out desk) && desk >= 0 && desk < desks.Length ? desks[desk] : null;
            if (mine == null) return;
            bool atDesk = n.Goal == mine;
            // a busy account sends its worker back to the desk, unless it is out of sight in a cabin
            if (n.Presence == Presence.Busy && !atDesk && !n.Praying && !n.Delivery && !n.Lunching && !(n.Goal != null && n.Goal.Inside))
            {
                n.Plan.Clear();
                if (n.HasCue && rack != null && n.Goal == rack) n.HasCue = false;         // just took a cue: never mind
                if (n.HasCue && rack != null)                                             // put the cue back first
                {
                    n.Plan.Add("desk");
                    if (GoTo(n, rack)) return;
                    n.Plan.Clear();
                    n.HasCue = false;
                }
                if (!GoTo(n, mine)) n.Wait = 2;
                return;
            }
            if (atDesk && !n.Walking && n.Presence == Presence.Busy) { if (Work(n, seconds)) return; }
            if (n.At != null && n.At.Group == "pool" && !n.Walking && n.HasCue)
            {
                // at the table a player stays until the strokes are taken; the game decides when
                if (n.ShotsLeft > 0 || Pool.State != PoolGame.Stage.Waiting) return;
                n.Wait = 0;
            }
            n.Wait -= seconds;
            if (n.Wait > 0) return;
            if (n.Presence == Presence.Busy && !n.Praying && !n.Delivery && !n.Lunching) { n.Wait = Between(mine.Min, mine.Max); return; }
            if (n.Plan.Count == 0)
            {
                if (!atDesk && n.Presence != Presence.Idle) { if (!GoTo(n, mine)) n.Wait = 2; return; }       // an idle worker never goes back to the desk: it goes on to something else
                n.Plan = BuildPlan(n);
                if (n.Plan.Count == 0) { n.Wait = Between(mine.Min, mine.Max); return; }       // nothing to do: stay and work
            }
            string id = n.Plan[0];
            n.Plan.RemoveAt(0);
            n.StepId = id;
            if (id == "out")
            {
                if (OutCount >= MaxOutings || !MayStartOuting(n) || !StartOuting(n, PickPlace(), false)) n.Wait = 1;
                return;
            }
            if (id == "rest")                                                                // an idle worker stays where it is for a good while before it goes on
            {
                if (Orders.Exists(q => q.Account == n.Account)) { n.Plan.Insert(0, "rest"); n.Wait = 2; return; }       // a meal is on its way: it waits for it here
                FinishErrand(n);
                string grp = n.At != null ? n.At.Group : "";
                bool brief = grp == "cabin" || grp == "basin" || grp == "kitchen" || grp == "vending" || grp == "rack" || grp == "pray" || grp == "phone" || n.At == null;
                n.Wait = brief ? Between(3, 10) : Between(RestMin, RestMax);
                if (Visited != null) { Spot rs = new Spot(); rs.Id = "rest"; rs.Group = brief ? "restshort" : "rest"; Visited(n, rs); }
                return;
            }
            Spot next = Resolve(n, id, mine);
            if (next == null)
            {
                if ((id == "cabin" || id == "tray" || id == "serve") && TryQueue(n, id)) { n.Plan.Insert(0, id); return; }          // every cabin (or the tray, or the bar) is taken: wait in line
                n.Wait = 0;
                return;                                                                       // not possible now: the next step
            }
            // a cue comes from the rack on the wall before a game, and goes back there afterwards
            if (next.Group == "pool" && !n.HasCue && rack != null) { n.Plan.Insert(0, id); next = rack; }
            else if (n.HasCue && rack != null && next != rack && next.Group != "pool") { n.Plan.Insert(0, id); next = rack; }
            if (!GoTo(n, next)) { n.Plan.Clear(); n.Wait = 3; }
        }

        /// <summary>Sitting at the desk: working time counts up; after a long time of work the worker dozes off for a while.</summary>
        bool Work(Npc n, double seconds)
        {
            if (n.Dozing)
            {
                n.DozeLeft -= seconds;
                if (n.DozeLeft <= 0) { n.Dozing = false; n.WorkedFor = 0; n.DozeAt = Between(150, 260); }
                return true;
            }
            n.WorkedFor += seconds;
            if (n.WorkedFor >= n.DozeAt && n.Plan.Count == 0)
            {
                n.Dozing = true;
                n.DozeLeft = Between(7, 13);
                return true;
            }
            return false;
        }

        static readonly string[] Cooking = { "stove", "oven", "micro", "toaster" };

        /// <summary>
        /// A free worker mostly stays and works. Now and then it takes a break with a sensible order of places: eat (wash the hands
        /// first), have a drink, use the toilet (and wash the hands afterwards), play a game, sit on the sofa. Then it goes back.
        /// </summary>
        public double RestMin = 200, RestMax = 380;          // how long an idle worker stays where it is between two things

        /// <summary>The last step of a plan: a busy worker goes back to its desk, an idle one stays where it is for a while (see "rest").</summary>
        string EndStep(Npc n) { return n.Presence == Presence.Idle ? "rest" : "desk"; }

        List<string> BuildPlan(Npc n)
        {
            List<string> p = new List<string>();
            bool idle = n.Presence == Presence.Idle;
            n.WantsTalk = false;
            bool up = upperErrands != null;
            if (idle && OutingsOn && OutingChance > 0 && Time >= n.OutAgain && Time > 45 && OutCount < Math.Max(MaxOutings, Npcs.Count / 3) && MayStartOuting(n) && OutRng.NextDouble() < OutingChance) { p.Add("out"); return p; }      // out into the city
            // stay, meal, snack, water, toilet, vending, game, sofa, tea upstairs, ring up for a meal, read papers, carry papers on a break, listen to a talk
            double[] w = idle
                ? new[] { 0.0, 3.2, 0.8, 0.5, 0.9, 0.4, 3.6, 0.7, up ? 0.9 : 0.0, up ? 0.4 : 0.0, up ? 0.4 : 0.0, 0.0, up ? 3.0 : 0.0 }
                : new[] { 4.0, 2.0, 1.2, 1.5, 1.5, 0.8, 1.0, 0.4, up ? 1.6 : 0.0, up ? 0.9 : 0.0, up ? 1.3 : 0.0, up ? 1.2 : 0.0, 0.0 };
            double total = 0;
            foreach (double x in w) total += x;
            double roll = rng.NextDouble() * total;
            int kind = 0;
            for (int i = 0; i < w.Length; i++) { roll -= w[i]; if (roll <= 0) { kind = i; break; } }
            switch (kind)
            {
                case 0: return p;
                case 1:                                  // a meal: wash, fridge, one or two ways to cook, maybe a drink, then eat at a table
                    p.Add("ksink");
                    if (rng.NextDouble() < 0.65) p.Add("fridge");
                    int cooks = 1 + (rng.NextDouble() < 0.4 ? 1 : 0);
                    List<string> pool = new List<string>(Cooking);
                    for (int i = 0; i < cooks; i++) { int k = rng.Next(pool.Count); p.Add(pool[k]); pool.RemoveAt(k); }
                    if (rng.NextDouble() < 0.3) p.Add("cooler");
                    p.Add("table");
                    break;
                case 2:                                  // something small: a coffee, or toast or something from the fridge (washing first)
                    double what = rng.NextDouble();
                    if (what < 0.5) p.Add("coffee");
                    else
                    {
                        p.Add("ksink");
                        p.Add(what < 0.75 ? "toaster" : "fridge");
                    }
                    if (rng.NextDouble() < 0.4) p.Add("table");
                    break;
                case 3: p.Add("cooler"); break;
                case 4: p.Add("cabin"); p.Add("hbasin"); break;
                case 5:
                    p.Add("ksink"); p.Add("vending");
                    if (rng.NextDouble() < 0.4) p.Add("table");
                    break;
                case 6: p.Add(rng.NextDouble() < 0.6 ? "pool" : "arcade"); break;
                case 10: p.Add("shelf:read"); break;               // go to the bookshelf, take papers, read them standing there, put them back
                case 11:                                           // papers about the work go along on a break and back to the shelf afterwards
                    p.Add("shelf:take");
                    p.Add(new[] { "cooler", "coffee", "table", "sofa" }[rng.Next(4)]);
                    p.Add("shelf:put");
                    break;
                case 12: n.WantsTalk = true; p.Add("rest"); return p;       // wait for others who want to listen: one of them speaks (see TryStartMeetings)
                case 9: p.Add("phone"); break;           // ring up; the meal comes to the door later (see Crowd.Orders)
                case 8:                                  // a glass of tea in the tea house, standing at the counter, and maybe a seat
                    p.Add("tea");
                    if (rng.NextDouble() < 0.5) p.Add("stool");
                    break;
                default: p.Add("sofa"); break;
            }
            p.Add(EndStep(n));
            return p;
        }

        /// <summary>The place for a step of a plan, or null when there is none free (the step is skipped).</summary>
        Spot Resolve(Npc n, string id, Spot mine)
        {
            if (id == "desk") return mine;
            if (id.StartsWith("shelf:")) id = "shelf";                  // taking papers, putting them back and reading them all happen at a bookshelf
            List<Spot> free = new List<Spot>();
            foreach (Spot s in errands)
            {
                if (s.Id != id || s.Broken || Taken(s, n)) continue;
                free.Add(s);
            }
            if (upperErrands != null)
                foreach (Spot s in upperErrands)
                {
                    if (s.Id != id || Taken(s, n)) continue;
                    free.Add(s);
                }
            if (free.Count == 0) return null;
            return free[rng.Next(free.Count)];
        }

        bool Taken(Spot s, Npc except)
        {
            foreach (Npc o in Npcs) if (o != except && o.Goal == s) return true;
            return false;
        }
    }
}
