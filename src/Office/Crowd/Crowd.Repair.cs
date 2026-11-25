// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The crowd: the repairman.
    sealed partial class Crowd
    {
        // ---------- the repairman ----------

        /// <summary>When a cabin has been out of service long enough, the repairman comes in through the front door.</summary>
        void DispatchRepairman()
        {
            foreach (Npc n in Npcs) if (n.Repairman) return;
            foreach (Spot s in errands)
            {
                if (s.Group != "cabin" || !s.Broken || s.Dispatched || Time < s.RepairAt) continue;
                Npc m = new Npc();
                m.Account = "\u0001repairman";
                m.Repairman = true;
                m.Style = 77;
                if (entrance != null) { m.X = entrance.X + 0.5; m.Y = entrance.Y + 0.3; } else { m.X = 1.5; m.Y = 1.5; }
                m.Face = Facing.Down;
                Npcs.Add(m);
                byName[m.Account] = m;
                if (!GoTo(m, s)) { Npcs.Remove(m); byName.Remove(m.Account); s.RepairAt = Time + 20; return; }
                m.Mending = s;
                s.Dispatched = true;
                return;
            }
        }

        void StepRepairman(Npc n, double seconds, Action<string> use)
        {
            // he is outside the cabin again: it is mended
            if (n.Leaving && n.Mending != null && !IsHidden(n))
            {
                n.Mending.Broken = false;
                n.Mending.Dispatched = false;
                n.Mending = null;
            }
            if (n.Way != null) { Walk(n, seconds, use); return; }
            if (n.Leaving) { Remove(n); return; }
            if (n.At == null) return;
            n.Wait -= seconds;
            if (n.Wait <= 0) Leave(n);
        }
    }
}
