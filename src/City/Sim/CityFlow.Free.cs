// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Cars that leave their lane: at the coast road the streets of the city end in T junctions, where a car turns right into the coast road (and
    // coast cars turn right into the streets); and the cars that drive into the car park, park in a bay, wait for their family, back out and
    // join the coast road again. Such a car follows a CarPath (straight pieces and quarter circles) and is looked at again by every other free
    // car in front of it; it goes back into a lane only where there is room.
    sealed partial class CityFlow
    {
        public readonly BeachLife Beach;

        const int MIn = 1, MBack = 2, MOut = 3, MWait = 4, MMerge = 5, MTurnU = 6;

        // ---------- the end of the streets: a turn-round at the coast road ----------

        /// <summary>Where the streets that end in the coast road have their turning place (the middle of a car when it starts to turn round, a little before the pavement and the crossings).</summary>
        public const double TurnY = 41.8;

        /// <summary>Is there room in lane 1 (the lane that runs back to the north) of street m, where a car that has turned round joins it?</summary>
        bool TurnSlotFree(int m, double len)
        {
            double centre = TurnY - 1.5, front = centre - len / 2;
            foreach (CityCar o in Cars)
            {
                if (o.Free) { if (Math.Abs(o.J - (TurnY + 0.5)) < 3.2 && Math.Abs(o.I - (m * 9 + 1.0)) < 2.0) return false; continue; }
                if (o.Axis != 1 || o.Road != m || o.Lane != 1) continue;
                if (o.S + o.Len > front - 2.0 && o.S < front + len + 3.0) return false;
            }
            return true;
        }

        /// <summary>A car on its way round (in the first half), or no room in the lane back: nobody else may start to turn.</summary>
        bool TurnBusy(int m, double len)
        {
            foreach (CityCar o in Cars) if (o.Free && o.Mode == MTurnU && o.Road == m && o.PathS < o.Path.Total * 0.55) return true;
            return !TurnSlotFree(m, len);
        }

        void LeaveLane(CityCar c, List<CityCar> laneList)
        {
            laneList.Remove(c);
            c.Free = true; c.PathS = 0; c.Stuck = 0;
        }

        /// <summary>
        /// The streets that end in the coast road end in a turning place: a car that comes to it turns round (a half circle) and drives back in the other lane,
        /// one car at a time, so the cars never come to the coast road, and the people who walk along it and over it are not in their way.
        /// </summary>
        void ConvertAtCoast(int axis, int road, int lane, List<CityCar> cars)
        {
            if (axis != 1 || lane != 0 || !Active(axis, road)) return;
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                double centre = c.S - c.Dir * c.Len / 2;
                if (centre < TurnY - 1.6) continue;
                if (TurnBusy(road, c.Len) && centre < TurnY - 0.4)                        // this one waits until the one in front has gone round
                {
                    double hold = TurnY - 1.6;
                    if (centre > hold) c.S = hold + c.Len / 2;
                    c.V = 0; c.Braking = true;
                    continue;
                }
                if (centre < TurnY) continue;
                double x = LaneAcross(1, road, 0), x1 = LaneAcross(1, road, 1);
                c.Path = new CarPath(0.5, new[] { x, TurnY, x, TurnY + 1.0, x1, TurnY + 1.0, x1, TurnY - 1.5 });
                c.Mode = MTurnU; c.Road = road;
                LeaveLane(c, cars);
                PlaceOnPath(c);
            }
        }

        // ---------- the car park ----------

        /// <summary>A car of coast lane 1 (towards +i) that passes the first driveway may turn in.</summary>
        void ConvertAtPark(List<CityCar> cars)
        {
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                if (c.Checked) continue;
                double centre = c.S - c.Len / 2;
                if (centre < CityMap.EntI - 0.05) continue;
                c.Checked = true;
                if (centre > CityMap.EntI + 0.6 || c.V < 0.3 || c.Len > 1.8) continue;
                if (rng.NextDouble() > 0.97 || !Beach.WantsCar() || !EntryClear()) continue;
                Bay b = Beach.Reserve();
                if (b == null) continue;
                double ex = CityMap.EntI + 0.5, ly = CityMap.CoastK * 9 + 1.5, ay = CityMap.AisleLaneJ;
                List<double> pts = new List<double>();
                pts.AddRange(new[] { (double)CityMap.EntI, ly, ex, ly });
                if (b.Tile == CityMap.EntI && b.Row == 1) pts.AddRange(new[] { ex, b.Cy });
                else
                {
                    pts.AddRange(new[] { ex, ay, b.Cx, ay, b.Cx, b.Cy });
                }
                c.Path = new CarPath(pts.ToArray());
                c.Mode = MIn; c.Bay = b;
                LeaveLane(c, cars);
                PlaceOnPath(c);
            }
        }

        bool EntryClear()
        {
            foreach (CityCar o in Cars) if (o.Free && Math.Abs(o.I - (CityMap.EntI + 0.5)) < 3.2 && (o.J < 52.5 || o.Mode == MBack)) return false;     // also not while a car backs out by the way in
            return true;
        }

        /// <summary>A family is back in its car: the car backs out of its bay (when nobody drives by), then drives to the way out.</summary>
        void StartDeparture()
        {
            BeachGroup g = Beach.TakeDeparture();
            if (g == null) return;
            CityCar c = g.Car; Bay b = g.Bay;
            foreach (CityCar o in Cars) if (o.Free && o.Mode == MIn && b.Cx < CityMap.EntI + 6.0) return;          // a bay by the way in: not while a car is coming in (they would wait for each other)
            foreach (CityCar o in Cars)
                if (o.Free && ((o.I > b.Cx - 5.5 && o.I < b.Cx + 3.0 && Math.Abs(o.J - CityMap.AisleLaneJ) < 1.4) || (Math.Abs(o.I - b.Cx) < 1.4 && o.J > 48.0 && o.J < 54.5))) return;     // somebody drives by, or backs out of the bay on the other side of the aisle
            foreach (BeachGroup g2 in Beach.Groups) foreach (BeachPerson p in g2.People) if (p.State == BState.Walk && Math.Abs(p.X - b.Cx) < 1.5 && p.Y > 49.5 && p.Y < 52.5) return;
            Beach.Departed(g);
            c.Free = true; c.Reverse = true; c.Mode = MBack; c.Bay = b; c.Stuck = 0; c.Pause = 0.7; c.V = 0;
            c.Path = new CarPath(b.Cx, b.Cy, b.Cx, CityMap.AisleLaneJ);
            c.PathS = 0;
            Cars.Add(c);
            PlaceOnPath(c);
        }

        /// <summary>Where a car waits at the way out: its nose just past the pavement of the coast road, so that neither the lane nor the pavement (people walk along it) is blocked.</summary>
        static double HoldJ(CityCar c) { return 48.05 + c.Len / 2; }

        bool MergeClear(double len)
        {
            double centre = CityMap.MergeI, front = centre + len / 2;
            foreach (CityCar o in Cars)
            {
                if (o.Free) { if (o.Mode == MMerge && Math.Abs(o.I - centre) < 4) return false; continue; }
                if (o.Axis != 0 || o.Road != CityMap.CoastK || o.Lane != 1) continue;
                if (o.S > TramStripA - 1.32 && o.S - o.Len < front + 0.5) return false;           // from the line before the junction on: a car in it must not have to stop there for the one that merges
            }
            return true;
        }

        // ---------- driving along a path ----------

        void PlaceOnPath(CityCar c)
        {
            double x, y, hx, hy;
            c.Path.At(c.PathS, out x, out y, out hx, out hy);
            c.I = x; c.J = y;
            if (c.Reverse) { hx = -hx; hy = -hy; }
            if (Math.Abs(hx) >= Math.Abs(hy)) { c.Axis = 0; c.Dir = hx >= 0 ? 1 : -1; } else { c.Axis = 1; c.Dir = hy >= 0 ? 1 : -1; }
        }

        /// <summary>Is another free car, a walker or a person of the coast just in front of this one?</summary>
        bool Blocked(CityCar c)
        {
            c.Why = null;
            double x, y, hx, hy;
            c.Path.At(c.PathS, out x, out y, out hx, out hy);
            double reach = c.Len / 2 + 0.35;
            foreach (CityCar o in Cars)
            {
                if (o == c || !o.Free) continue;
                // a car counts as a square (so that nothing jumps when its picture turns); at the road of the airport, where lanes run side by side, a car on a straight piece
                // counts as long as it is, else two cars passing each other would wait for each other
                bool straight = c.Mode >= MTurnN && o.Mode >= MTurnN && o.Path != null && !o.Path.InArc(o.PathS);
                double sq = Math.Max(o.Len, o.Width) / 2, ow = straight ? (o.Axis == 0 ? o.Len / 2 : o.Width / 2) : sq, od = straight ? (o.Axis == 0 ? o.Width / 2 : o.Len / 2) : sq;
                if (SweptHit(c, x, y, hx, hy, c.Mode == MBack ? 0.0 : (straight ? 0.12 : 0.22), o.I, o.J, ow, od)) { c.Why = "car"; c.WhyCar = o; return true; }
            }
            if (c.Mode == MMerge)                                                  // a car that comes out of the car park gives way to the cars of the coast road
                foreach (CityCar o in Cars)
                {
                    if (o.Free || o.Axis != 0 || o.Road != CityMap.CoastK || o.Lane != 1) continue;
                    if (o.V < 0.05 && o.S <= c.I - c.Len / 2 + 0.05) continue;                 // it already waits behind: never both for each other
                    if (c.J > 47.0) { if (o.S > c.I - c.Len / 2 - 4.6 && o.S - o.Len < c.I + c.Len / 2 + 1.0) { c.Why = "lane"; return true; } }
                    else if (SweptHit(c, x, y, hx, hy, 0.22, o.I, o.J, o.Len / 2, o.Width / 2)) { c.Why = "lane"; return true; }
                }
            if (c.Mode == MTurnN || c.Mode == MTurnS || c.Mode == MDropMerge)      // a car that turns into a lane does not drive into the queue standing there
                foreach (CityCar o in Cars)
                {
                    if (o.Free || !InTurnTarget(c, o)) continue;
                    double left = c.Path.Total - c.PathS + 0.3;                                      // only as far as the turn still goes: after it the lane keeps the distance
                    if (SweptHit(c, x, y, hx, hy, 0.1, o.I, o.J, o.Axis == 0 ? o.Len / 2 : o.Width / 2, o.Axis == 0 ? o.Width / 2 : o.Len / 2, false, left)) { c.Why = "queue"; return true; }
                }
            // people on foot have the right of way: a car in the car park waits while one is just in front of it (a car that turns at the coast road only turns when the crossing is clear)
            foreach (CityWalker w in Walkers)
            {
                // a person who stands waiting is only in the way where the car would touch it in its next bit of road (else the car and the queue behind it, which the person
                // waits for, would wait for each other)
                if (w.Waiting && !(Math.Abs(w.I - x - hx * 0.25) < (Math.Abs(hx) >= Math.Abs(hy) ? c.Len : c.Width) / 2 + 0.2 && Math.Abs(w.J - y - hy * 0.25) < (Math.Abs(hx) >= Math.Abs(hy) ? c.Width : c.Len) / 2 + 0.2)) continue;
                if (c.Stuck > 6)                                                       // held for long: somebody who is still on the pavement (and waits for this car) no longer holds it
                {
                    int crossed; double sa, sb;
                    if (!StripNear(w.Axis, w.S, w.Dir, out crossed, out sa, out sb)) continue;
                }
                double sp = WalkSpeed * w.Dir;
                for (int t = 0; t < 4; t++)                                                                     // where the person is now and where it will be in a moment
                {
                    double wi = w.Axis == 0 ? w.I + sp * t * 0.45 : w.I, wj = w.Axis == 0 ? w.J : w.J + sp * t * 0.45;
                    if (SweptHit(c, x, y, hx, hy, 0.14, wi, wj, 0.2, 0.2, true)) { c.Why = "walker"; c.WhyI = wi; c.WhyJ = wj; return true; }
                }
            }
            if (c.Mode >= MDropIn && c.Mode <= MDropMerge)                          // travellers on foot go first on the drop-off lane and its ways
                foreach (Commuter m in Commuters)
                    if (m.Z < 1 && !m.Waiting && SweptHit(c, x, y, hx, hy, 0.1, m.X, m.Y, 0.18, 0.18, false)) { c.Why = "traveller"; return true; }
            foreach (BeachGroup g in Beach.Groups)
                foreach (BeachPerson p in g.People)
                {
                    if (p.State != BState.Walk || p.Y < 45 || p.Y > 56) continue;
                    if (SweptHit(c, x, y, hx, hy, 0.12, p.X, p.Y, 0.2, 0.2, true)) { c.Why = "person"; return true; }
                }
            return false;
        }

        /// <summary>Would the car, driving on a little way in the direction it goes, run into a box (another car)?</summary>
        static bool SweptHit(CityCar c, double x, double y, double hx, double hy, double margin, double ox, double oy, double ow, double od) { return SweptHit(c, x, y, hx, hy, margin, ox, oy, ow, od, false); }

        /// <param name="around">true for people: the place where the car is now counts too, whichever side the person is on</param>
        static bool SweptHit(CityCar c, double x, double y, double hx, double hy, double margin, double ox, double oy, double ow, double od, bool around) { return SweptHit(c, x, y, hx, hy, margin, ox, oy, ow, od, around, 9); }

        /// <param name="far">how far ahead (tiles) the car looks at the most</param>
        static bool SweptHit(CityCar c, double x, double y, double hx, double hy, double margin, double ox, double oy, double ow, double od, bool around, double far)
        {
            if (!around && (ox - x) * hx + (oy - y) * hy <= 0) return false;                       // behind it: not in the way (and two cars never wait for each other)
            bool alongI = Math.Abs(hx) >= Math.Abs(hy);
            double hw = alongI ? c.Len / 2 : c.Width / 2, hd = alongI ? c.Width / 2 : c.Len / 2;
            for (int k = around ? 0 : 1; k <= 7; k++)
            {
                double d = Math.Min(0.25 * k, far);
                if (Math.Abs(x + hx * d - ox) < hw + ow + margin && Math.Abs(y + hy * d - oy) < hd + od + margin) return true;
            }
            return false;
        }

        void StepFree(double dt)
        {
            StartDeparture();
            for (int k = Cars.Count - 1; k >= 0; k--)
            {
                CityCar c = Cars[k];
                if (c.Free) StepFreeCar(c, dt);
            }
        }

        void StepFreeCar(CityCar c, double dt)
        {
            if (c.Pause > 0) { c.Pause -= dt; c.V = 0; c.Braking = true; return; }
            if ((c.Mode == MDropStop || c.Mode == MDropWait) && WaitOnDropLane(c, dt)) return;
            if (c.Mode == MWait)
            {
                c.V = 0; c.Braking = true; c.Why = null;
                if (!MergeClear(c.Len)) return;
                c.Path = new CarPath(CityMap.ExitI + 0.5, HoldJ(c), CityMap.ExitI + 0.5, CityMap.CoastK * 9 + 1.5, CityMap.MergeI, CityMap.CoastK * 9 + 1.5);
                c.PathS = 0; c.Mode = MMerge; c.Reverse = false;
                PlaceOnPath(c);
                return;
            }
            bool arc = c.Path.InArc(c.PathS);
            double target = arc ? 0.7 : (c.Mode == MBack ? 0.55 : (c.Mode == MTurnU ? 1.1 : 0.95));
            if (c.Mode == MDropIn && c.Path.Total - c.PathS < 0.8) target = Math.Max(0.15, (c.Path.Total - c.PathS) * 0.9);          // slowing to the kerb
            if (Blocked(c)) { c.Stuck += dt; target = 0; } else c.Stuck = 0;
            double was = c.V;
            if (target > c.V) c.V = Math.Min(target, c.V + 1.2 * dt); else c.V = Math.Max(target, c.V - 3.0 * dt);
            c.Braking = c.V < was - 0.4 * dt || c.V < 0.05;
            c.PathS += c.V * dt;
            if (c.PathS >= c.Path.Total - 1e-6) { c.PathS = c.Path.Total; PlaceOnPath(c); OnPathEnd(c); return; }
            PlaceOnPath(c);
        }

        void OnPathEnd(CityCar c)
        {
            switch (c.Mode)
            {
                case MIn:
                    Cars.Remove(c);
                    c.Free = false; c.V = 0; c.Axis = 1; c.Dir = c.Bay.Dir; c.I = c.Bay.Cx; c.J = c.Bay.Cy; c.Braking = false;
                    Beach.Park(c, c.Bay);
                    break;
                case MBack:
                    Beach.Release(c.Bay);
                    c.Reverse = false; c.Pause = 0.6;
                    {
                        double bx = c.Bay.Cx, ay = CityMap.AisleLaneJ;
                        double ex = CityMap.ExitI + 0.5;
                        c.Path = bx < ex - 0.1 ? new CarPath(bx, ay, ex, ay, ex, HoldJ(c)) : new CarPath(ex, ay, ex, HoldJ(c));
                        c.PathS = 0; c.Mode = MOut;
                    }
                    PlaceOnPath(c);
                    break;
                case MOut:
                    c.Mode = MWait; c.V = 0;
                    break;
                case MMerge:
                    InsertInLane(c, 0, CityMap.CoastK, 1, CityMap.MergeI);
                    break;
                case MTurnU:
                    InsertInLane(c, 1, c.Road, 1, c.J);
                    break;
                case MTurnN:
                    InsertInLane(c, 0, Forecourt.RoadK, 1, c.I);
                    break;
                case MTurnS:
                    InsertInLane(c, 1, c.Road, 0, c.J);
                    break;
                case MDropIn:
                    c.Mode = MDropStop; c.V = 0; c.Dwell = 0; c.Alighted = false;
                    break;
                case MDropOut:
                    c.Mode = MDropWait; c.V = 0;
                    break;
                case MDropMerge:
                    InsertInLane(c, 0, Forecourt.RoadK, 0, c.I);
                    break;
            }
        }

        /// <summary>The free car goes back into a lane, its middle at the place given (along the lane).</summary>
        void InsertInLane(CityCar c, int axis, int road, int lane, double centre)
        {
            c.Free = false; c.Reverse = false; c.Path = null;
            c.Axis = axis; c.Road = road; c.Lane = lane; c.Dir = LaneDir(axis, lane);
            c.S = centre + c.Dir * c.Len / 2;
            c.V = Math.Min(c.V, MaxSpeed * 0.7);
            c.Checked = true; c.Passed = c.Mode == MTurnN ? int.MaxValue : (c.Mode == MDropMerge ? DropDecided : 0); c.Mode = 0;
            Place(c);
        }
    }
}
