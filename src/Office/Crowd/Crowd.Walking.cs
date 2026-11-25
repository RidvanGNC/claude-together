// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The crowd: walking.
    sealed partial class Crowd
    {
        // ---------- walking ----------

        void Walk(Npc n, double seconds, Action<string> use)
        {
            if (n.SlipLeft > 0) { n.SlipLeft -= seconds; return; }              // lying on the floor after a slip
            double left = Speed * seconds;
            if (n.Mopping) left *= 0.55;
            while (left > 0 && n.Way != null)
            {
                double[] to = n.Way[n.WayIndex];
                double dx = to[0] - n.X, dy = to[1] - n.Y, d = Math.Sqrt(dx * dx + dy * dy);
                if (d > 0.001)
                {
                    if (Math.Abs(dx) > Math.Abs(dy)) n.Face = dx > 0 ? Facing.Right : Facing.Left;
                    else n.Face = dy > 0 ? Facing.Down : Facing.Up;
                }
                double move = Math.Min(left, d);
                if (d > 0.001) { n.X += dx / d * move; n.Y += dy / d * move; }
                n.Walked += move;
                left -= move;
                if (n.Mopping) MarkWet((int)Math.Floor(n.X), (int)Math.Floor(n.Y));
                else CheckSlip(n);
                if (n.SlipLeft > 0) break;
                if (move < d) break;
                n.WayIndex++;
                if (n.WayIndex >= n.Way.Count) { Arrived(n, use); break; }
            }
        }

        /// <summary>The errand is over (the worker is back at its desk, or an idle worker rests): what it was doing or carrying no longer counts.</summary>
        void FinishErrand(Npc n)
        {
            n.Praying = false; n.Delivery = false; n.Lunching = false;
            if (n.HasTray) { n.HasTray = false; n.TrayFull = false; DirtyTrays++; }
            n.HasFood = false;
        }

        void Arrived(Npc n, Action<string> use)
        {
            n.Way = null;
            n.Walking = false;
            Spot g = n.Goal;
            if (n.Leaving) return;           // removed on the next step
            if (n.Trip != null) { BeginRide(n); return; }          // at the elevator: the ride comes first
            if (g.Group == "rack") n.HasCue = !n.HasCue;      // takes a cue, or puts it back
            if (!n.Cleaner && !n.Helper && !n.Repairman) CountJugUse(g);
            if (g.Group == "phone" && !n.Courier) ScheduleOrder(n);
            if (g.Group == "pool" && !g.Dynamic && n.ShotsLeft <= 0) n.ShotsLeft = 3 + rng.Next(4);
            n.At = g;
            n.Pose = g.Pose;
            n.Face = g.Face;
            n.Wait = n.Repairman ? Between(12, 18) : Between(g.Min, g.Max);
            if (n.Presence == Presence.Idle && !n.Repairman && !n.Cleaner && !n.Helper && !n.Courier && g.Min < 1000)      // an idle worker stays longer at what it likes (a game, a table, the sofa)
                n.Wait *= g.Id == "arcade" ? 6.0 : (g.Min >= 10 ? 3.0 : 1.0);
            if (g.Id == "tray") { n.HasTray = true; if (CleanTrays > 0) CleanTrays--; }
            else if (g.Id == "serve") n.TrayFull = true;
            else if (g.Id == "trayback" && n.HasTray) { n.HasTray = false; n.TrayFull = false; DirtyTrays++; }
            if (g.Desk >= 0) { n.WorkedFor = 0; FinishErrand(n); if (n.RemoveOnArrival) { Remove(n); return; } }
            if (g.Group == "table") n.HasFood = false;                  // sat down to eat it
            if (g.Id == "shelf" && !n.Cleaner)
            {
                if (n.StepId == "shelf:take") { n.HasDoc = true; n.Wait = Between(1.6, 2.2); }
                else if (n.StepId == "shelf:put") { n.HasDoc = false; n.Wait = Between(1.6, 2.2); }
            }
            if (g.Key != null && use != null) use(g.Key);
            if (Visited != null) Visited(n, g);
        }
    }
}
