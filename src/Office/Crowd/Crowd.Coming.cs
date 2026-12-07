// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The crowd: coming and going.
    sealed partial class Crowd
    {
        // ---------- coming and going ----------

        /// <summary>A worker who is already there: sitting at its desk.</summary>
        Npc Seat(string account, int desk)
        {
            Npc n = new Npc();
            n.Account = account;
            n.Style = StyleOf(account);
            Spot d = desks[desk];
            n.X = d.Fx; n.Y = d.Fy;
            n.Face = d.Face; n.Pose = d.Pose;
            n.Goal = d; n.At = d;
            n.Wait = Between(15, d.Max);                    // not all at once
            n.DozeAt = Between(150, 260);
            n.WorkedFor = Between(0, 60);
            Npcs.Add(n);
            byName[account] = n;
            return n;
        }

        /// <summary>A worker whose account has just opened: it walks in through the front door.</summary>
        Npc Arrive(string account)
        {
            Npc n = new Npc();
            n.Account = account;
            n.Style = StyleOf(account);
            if (entrance != null) { n.X = entrance.X + rng.Next(entrance.Len) + 0.5; n.Y = entrance.Y + 0.3; }
            else { n.X = 1.5; n.Y = 1.5; }
            n.Face = Facing.Down;
            n.Wait = 0;
            n.DozeAt = Between(150, 260);
            Npcs.Add(n);
            byName[account] = n;
            return n;
        }

        void Leave(Npc n)
        {
            if (n.Out != null) { if (n.Outside) { Remove(n); return; } n.Out = null; }          // out in the city: it goes home from there
            n.Leaving = true;
            n.Presence = Presence.Away;
            n.Plan.Clear();
            n.Dozing = false;
            DropFromMeeting(n);
            n.Praying = false; n.Trip = null; n.SpinLeft = 0; n.Delivery = false; n.HasFood = false; n.Queueing = false; n.HasDoc = false; n.Lunching = false; n.HasTray = false; n.TrayFull = false;
            Spot door = new Spot();
            door.Group = "door"; door.Id = "door";
            door.Tx = entrance != null ? entrance.X : 1;
            door.Ty = entrance != null ? entrance.Y : 0;
            door.Fx = door.Tx + 0.5; door.Fy = door.Ty + 0.2;
            door.Face = Facing.Up;
            if (!GoTo(n, door)) Remove(n);
        }

        void Remove(Npc n) { DropFromMeeting(n); Release(n); Npcs.Remove(n); byName.Remove(n.Account); BecomeResident(n); }

        /// <summary>
        /// Somebody gets up from where they were: a kitchen chair is pushed back under the table (most of the time) or left out; a
        /// cabin may go out of service.
        /// </summary>
        void Release(Npc n)
        {
            Spot s = n.At;
            if (s == null) return;
            if (s.Id == "dine") n.TrayFull = false;                     // gets up from the table: the tray is empty
            if (s.Chair) s.PullTarget = rng.NextDouble() < 0.8 ? 0.0 : 1.0;
            else if (s.Group == "cabin" && !n.Repairman && rng.NextDouble() < BreakChance)
            {
                s.Broken = true;
                s.Dispatched = false;
                s.RepairAt = Time + Between(180, 300);
            }
        }

        /// <summary>Starts walking to a spot. False when there is no way there.</summary>
        bool GoTo(Npc n, Spot spot)
        {
            Release(n);
            // another floor: walk to the elevator first; the ride and the walk on the other floor follow (see BeginRide)
            Spot target = spot;
            if (spot.Level != n.Level && !(spot.Group == "lift"))
            {
                Spot lift = LiftOn(n.Level);
                if (lift == null) return false;
                n.Trip = spot;
                spot = lift;
            }
            else n.Trip = null;
            Layout lay = LayoutOf(n.Level);
            int sx = (int)Math.Floor(n.X), sy = (int)Math.Floor(n.Y);
            bool prefix = false;
            if (!lay.Walkable(sx, sy))
            {
                // sitting on something that is not floor (the sofa): step out in front of it, like getting up
                if (n.At != null && lay.Walkable(n.At.Tx, n.At.Ty)) { sx = n.At.Tx; sy = n.At.Ty; prefix = true; }
                else
                {
                    if (entrance == null || n.Level != 0) return false;
                    n.X = entrance.X + 0.5; n.Y = entrance.Y + 0.3;
                    sx = entrance.X; sy = entrance.Y;
                }
            }
            List<int[]> tiles = lay.Path(sx, sy, spot.Tx, spot.Ty);
            if (tiles == null) { n.Trip = null; return false; }
            List<double[]> way = new List<double[]>();
            if (prefix) way.Add(new[] { sx + 0.5, sy + 0.5 });
            foreach (int[] t in tiles) way.Add(new[] { t[0] + 0.5, t[1] + 0.5 });
            way.Add(new[] { spot.Fx, spot.Fy });
            if (spot.Chair) spot.PullTarget = 1.0;                  // the chair is pulled out as the worker comes to it
            n.Way = way;
            n.WayIndex = 0;
            n.Goal = n.Trip != null ? target : spot;
            n.At = null;
            n.Walking = true;
            n.WorkedFor = 0;
            return true;
        }
    }
}
