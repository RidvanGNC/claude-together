// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The entrance of a block: neighbours come in, look in their mailbox, go to the stair or the lift, or wait on the bench; the porter is at the desk.</summary>
    sealed class EntranceLife : InteriorLife
    {
        public const int Neighbour = 0, Porter = 1;
        double arrival = 1.0;
        public int Mails;

        public EntranceLife(int design, int seed) : base(HomeInterior.Entrance(design), seed)
        {
            Staff(Porter, 8800 + design * 71, Room.SpotsOf("porter")[0]).State = "porter";
        }

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival > 0) return;
            bool busy = (hour >= 7 && hour < 9.5) || (hour >= 17 && hour < 20);
            arrival = busy ? Between(5, 12) : Between(20, 50);
            if (People.FindAll(delegate(RoomPerson q) { return q.Role == Neighbour; }).Count >= 6) return;
            RoomPerson p = Come(Neighbour, 100 + Rng.Next(1 << 20));
            RoomSpot s = FreeSpot("mail");
            if (s != null && GoTo(p, s)) { p.State = "mail"; return; }
            Leave(p);
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role == Porter || p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (p.Arrived && p.Wait > 0) return;
            if (p.State == "mail" && !p.Leaving) { if (p.Wait <= 0 && p.Carry == 0) { p.Carry = 2; Mails++; p.Wait = 3; return; } }
            if (p.State == "stairs" || p.State == "lift") { Release(p); p.Leaving = true; p.State = "up"; return; }          // goes up to a flat: gone from sight
            if (p.State == "mail" || p.State == "wait")
            {
                RoomSpot s = FreeSpot(Rng.Next(3) == 0 ? "wait" : (Rng.Next(2) == 0 ? "stairs" : "lift"));
                if (s != null && GoTo(p, s)) { p.State = s.Group; p.Wait = s.Group == "wait" ? Between(8, 25) : 1.5; return; }
                p.Wait = 3; return;
            }
            p.Carry = 0; Leave(p);
        }
    }
}
