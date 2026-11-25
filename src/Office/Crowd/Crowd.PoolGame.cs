// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The crowd: the pool game.
    sealed partial class Crowd
    {
        // ---------- the pool game ----------

        bool IsPlayer(Npc n)
        {
            return n != null && n.HasCue && !n.Leaving && n.Goal != null && n.Goal.Group == "pool" && Npcs.Contains(n);
        }

        Npc NextShooter(Npc after)
        {
            List<Npc> players = new List<Npc>();
            foreach (Npc n in Npcs) if (IsPlayer(n) && !n.Walking && n.At != null && n.ShotsLeft > 0) players.Add(n);
            if (players.Count == 0) return null;
            int i = after == null ? -1 : players.IndexOf(after);
            return players[(i + 1) % players.Count];
        }

        /// <summary>Where the player must stand: on the line of the stroke behind the white ball, on the walkway round the table.</summary>
        Spot StanceFor(Npc n)
        {
            double sx = TableX + Pool.StanceX, sy = TableY + Pool.StanceY;
            double[][] cand =
            {
                new[] { Clamp(sx, TableX + 3, TableX + 77), TableY - 3.0 },            // above the table
                new[] { Clamp(sx, TableX + 3, TableX + 77), TableY + 38.0 },           // below it
                new[] { TableX - 6.0, Clamp(sy, TableY + 6, TableY + 26) },            // left of it
                new[] { TableX + 86.0, Clamp(sy, TableY + 6, TableY + 26) }            // right of it
            };
            Spot best = null;
            double bestD = double.MaxValue;
            foreach (double[] c in cand)
            {
                int tx = (int)Math.Floor(c[0] / 16.0), ty = (int)Math.Floor(c[1] / 16.0);
                if (!layout.Walkable(tx, ty)) continue;
                double d = (c[0] - sx) * (c[0] - sx) + (c[1] - sy) * (c[1] - sy);
                foreach (Npc o in Npcs) if (o != n && !o.Walking && Math.Abs(o.X * 16 - c[0]) < 7 && Math.Abs(o.Y * 16 - c[1]) < 7) d += 4000;   // somebody stands there
                if (d >= bestD) continue;
                bestD = d;
                Spot spot = new Spot();
                spot.Group = "pool"; spot.Id = "pool"; spot.Dynamic = true; spot.Pose = Pose.Pool; spot.Min = spot.Max = 1e6;
                spot.Tx = tx; spot.Ty = ty; spot.Fx = c[0] / 16.0; spot.Fy = c[1] / 16.0;
                double bx = TableX + Pool.White.X - c[0], by = TableY + Pool.White.Y - c[1];
                spot.Face = Math.Abs(bx) > Math.Abs(by) ? (bx > 0 ? Facing.Right : Facing.Left) : (by > 0 ? Facing.Down : Facing.Up);
                best = spot;
            }
            return best;
        }

        static double Clamp(double v, double lo, double hi) { return Math.Max(lo, Math.Min(hi, v)); }

        bool AtSpot(Npc n, Spot spot)
        {
            return spot != null && !n.Walking && n.At == spot;
        }

        /// <summary>
        /// One game of pool: whoever has the turn plans a stroke, walks to the right place round the table, aims, strikes; the balls
        /// roll; a player who pots a ball goes on, otherwise the next player has the turn.
        /// </summary>
        void PoolTurn(double seconds)
        {
            if (Pool.State == PoolGame.Stage.Waiting)
            {
                if (PlayersAtTable() == 0) { Shooter = null; planned = false; stance = null; }
                else
                {
                    if (!IsPlayer(Shooter) || (Shooter.ShotsLeft <= 0 && !planned)) { Shooter = NextShooter(Shooter); planned = false; }
                    if (Shooter != null && !planned && Shooter.ShotsLeft > 0)
                    {
                        if (!Pool.Plan()) { Pool.Rack(); Pool.Plan(); }
                        planned = true;
                        stance = StanceFor(Shooter);
                        if (stance != null && !AtSpot(Shooter, stance) && !GoTo(Shooter, stance)) stance = null;
                    }
                    if (Shooter != null && planned && stance != null && AtSpot(Shooter, stance)) { Pool.BeginAim(); planned = false; stance = null; }
                }
            }
            else if (Pool.State == PoolGame.Stage.Aiming && !IsPlayer(Shooter)) Pool.CancelAim();

            Pool.Step(seconds);

            if (lastStage == PoolGame.Stage.Rolling && Pool.State == PoolGame.Stage.Waiting)
            {
                if (Shooter != null) Shooter.ShotsLeft--;
                if (Shooter != null && (Pool.RoundPots == 0 || Pool.Scratched)) Shooter = NextShooter(Shooter);
                planned = false; stance = null;
            }
            lastStage = Pool.State;
        }

        double Between(double a, double b) { return a + rng.NextDouble() * (b - a); }
    }
}
