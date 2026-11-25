// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A tram on the main avenue. X is the front of it along i; Dir is the way it runs (-1 towards -i on the track at j = 18.4, +1 towards +i on the track at j = 19.6).</summary>
    sealed class Tram
    {
        public int Id, Dir, Served = -1;
        public double X, V, Dwell;
        public bool Braking, AtStop, Handled, Holding;
        public int Doors;                      // 0 shut, 1 opening/open
        public double Centre { get { return X - Dir * CityFlow.TramLen / 2; } }
    }

    /// <summary>A person at a tram stop: on its way over the footbridge, waiting on the platform, getting in or out. Places are in tiles, Z is the height above the ground in pixels.</summary>
    sealed class Commuter
    {
        public int Id, Style, Stop, WantDir;
        public double X, Y, Z, FaceI, FaceJ, Walked;
        public readonly List<double[]> Way = new List<double[]>();        // places to go through: i, j, z
        public bool Waiting, Leaves;                                     // waiting on the platform for a tram; true when it goes away at the end of its way
        public double Speed = 0.5;
    }

    // The tram runs in the middle of the avenue, between the two lanes of cars. It stops at the stops (the platform island between the two tracks), waits for
    // the people to get out and in, and obeys the same lights as the cars of the avenue: it goes while the cross streets are red and waits while they are green.
    sealed partial class CityFlow
    {
        public const double TramLen = 2.6, TramMax = 1.3, TramDwell = 9.0;
        public static readonly double[] StopI = { 5.5, 23.5, 41.5 };                 // the places of the stops (the west end of the platform island lies 1.5 tiles before)
        public static double TrackJ(int dir) { return dir < 0 ? 18.4 : 19.6; }
        /// <summary>Where the middle of a tram stands at stop n.</summary>
        public static double StopCentre(int n) { return StopI[n] + 0.5; }

        public readonly List<Commuter> Commuters = new List<Commuter>();
        readonly double[] commuterTimer = new double[3], crossTimer = new double[3];

        /// <summary>The footbridge of a stop crosses the avenue 0.5 tiles east of the middle of the tram (its anchor); its stairs go down along the pavements and onto the platform.</summary>
        public static double BridgeI(int n) { return StopI[n] + 1.0; }
        public const double DeckZ = 26, PlatZ = 3.4, BridgeJN = 16.5, BridgeJS = 21.5;

        public readonly List<Tram> Trams = new List<Tram>();
        readonly double[] tramTimer = new double[2];
        int tramId = 1;

        // ---------- the people at the stops ----------

        static double[] Pt(double i, double j, double z) { return new[] { i, j, z }; }

        /// <summary>From the foot of the north or south stair (side 0 north, 1 south) up and over the deck to the middle of the bridge.</summary>
        void WayToDeckMiddle(Commuter c, int n, int side)
        {
            double ib = BridgeI(n);
            if (side == 0) { c.Way.Add(Pt(ib - 3.3, BridgeJN, 0)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); }
            else { c.Way.Add(Pt(ib + 3.3, BridgeJS, 0)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); }
            c.Way.Add(Pt(ib, 19.0, DeckZ));
        }

        void SpawnCommuter(int n)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = n; c.WantDir = rng.Next(2) == 0 ? -1 : 1;
            int side = rng.Next(2);
            double ib = BridgeI(n), A = StopI[n] + 0.5;
            c.X = side == 0 ? ib - 4.6 : ib + 4.6; c.Y = side == 0 ? BridgeJN : BridgeJS; c.Z = 0;
            WayToDeckMiddle(c, n, side);
            c.Way.Add(Pt(ib + 0.4, 19.0, DeckZ));                            // the middle stair down to the platform
            c.Way.Add(Pt(A + 3.1, 19.0, PlatZ));
            double spot = A - 1.25 + 0.35 * Commuters.FindAll(delegate(Commuter q) { return q.Stop == n && q.Waiting; }).Count;
            c.Way.Add(Pt(spot, 19.0, PlatZ));
            Commuters.Add(c);
        }

        void SpawnCrosser(int n)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = n; c.Leaves = true;
            int side = rng.Next(2);
            double ib = BridgeI(n);
            c.X = side == 0 ? ib - 4.6 : ib + 4.6; c.Y = side == 0 ? BridgeJN : BridgeJS; c.Z = 0;
            WayToDeckMiddle(c, n, side);
            if (side == 0) { c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib + 3.3, BridgeJS, 0)); c.Way.Add(Pt(ib + 7.0, BridgeJS, 0)); }
            else { c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib - 3.3, BridgeJN, 0)); c.Way.Add(Pt(ib - 7.0, BridgeJN, 0)); }
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a tram at a stop and goes over the bridge to one of the pavements.</summary>
        void SpawnAlighter(int n, Tram t, double doorI)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = n; c.Leaves = true;
            double ib = BridgeI(n), A = StopI[n] + 0.5;
            c.X = doorI; c.Y = TrackJ(t.Dir); c.Z = PlatZ;
            c.Way.Add(Pt(doorI, 19.0, PlatZ)); c.Way.Add(Pt(A + 3.1, 19.0, PlatZ)); c.Way.Add(Pt(ib + 0.4, 19.0, DeckZ)); c.Way.Add(Pt(ib, 19.0, DeckZ));
            if (rng.Next(2) == 0) { c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib - 3.3, BridgeJN, 0)); c.Way.Add(Pt(ib - 7.0, BridgeJN, 0)); }
            else { c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib + 3.3, BridgeJS, 0)); c.Way.Add(Pt(ib + 7.0, BridgeJS, 0)); }
            Commuters.Add(c);
        }

        int nextCommuter = 1;

        void StepCommuters(double dt)
        {
            for (int n = 0; n < StopI.Length; n++)
            {
                commuterTimer[n] -= dt; crossTimer[n] -= dt;
                int waiting = Commuters.FindAll(delegate(Commuter q) { return q.Stop == n && !q.Leaves; }).Count;
                if (commuterTimer[n] <= 0) { commuterTimer[n] = 14 + rng.NextDouble() * 26; if (waiting < 5) SpawnCommuter(n); }
                if (crossTimer[n] <= 0) { crossTimer[n] = 25 + rng.NextDouble() * 50; SpawnCrosser(n); }
            }
            foreach (Tram t in Trams)
            {
                if (!t.AtStop || t.Handled || t.Dwell > TramDwell - 1.0) continue;
                t.Handled = true;
                int n = t.Served; double A = StopI[n] + 0.5;
                int out_ = rng.Next(4);
                for (int k = 0; k < out_; k++) SpawnAlighter(n, t, A + (k % 2 == 0 ? -0.67 : 0.69));
            }
            for (int k = Commuters.Count - 1; k >= 0; k--)
            {
                Commuter c = Commuters[k];
                if (c.Waiting)
                {
                    // a tram of the right way stands at the stop with its doors open: get in
                    foreach (Tram t in Trams)
                        if (t.AtStop && t.Served == c.Stop && t.Dir == c.WantDir && t.Doors > 0 && t.Dwell > 1.5)
                        {
                            double A = StopI[c.Stop] + 0.5, door = A + (c.Id % 2 == 0 ? -0.67 : 0.69);
                            c.Waiting = false; c.Leaves = true; c.Way.Clear();
                            c.Way.Add(Pt(door, 19.0, PlatZ)); c.Way.Add(Pt(door, TrackJ(t.Dir), PlatZ));
                            break;
                        }
                    continue;
                }
                if (c.Way.Count == 0) { if (c.Leaves) Commuters.RemoveAt(k); else c.Waiting = true; continue; }
                double[] w = c.Way[0];
                double dx = w[0] - c.X, dy = w[1] - c.Y, dz = w[2] - c.Z, d = Math.Sqrt(dx * dx + dy * dy);
                bool stairs = Math.Abs(dz) > 0.5;
                double step = c.Speed * (stairs ? 0.7 : 1.0) * dt;
                if (d <= step) { c.X = w[0]; c.Y = w[1]; c.Z = w[2]; c.Way.RemoveAt(0); continue; }
                double f = step / d;
                c.X += dx * f; c.Y += dy * f; c.Z += dz * f; c.Walked += step;
                c.FaceI = dx / d; c.FaceJ = dy / d;
            }
        }

        void StepTrams(double dt)
        {
            StepCommuters(dt);
            for (int d = 0; d < 2; d++)
            {
                tramTimer[d] -= dt;
                if (tramTimer[d] > 0) continue;
                int dir = d == 0 ? -1 : 1;
                double entry = dir < 0 ? CityMap.IMax + 2 + TramLen : CityMap.IMin - 2;
                bool free = true;
                foreach (Tram o in Trams) if (o.Dir == dir && Math.Abs(o.X - entry) < TramLen + 6) free = false;
                if (!free) { tramTimer[d] = 3; continue; }
                tramTimer[d] = 55 + rng.NextDouble() * 50;
                Tram t = new Tram(); t.Id = tramId++; t.Dir = dir; t.X = entry; t.V = TramMax * 0.8;
                Trams.Add(t);
            }
            for (int k = Trams.Count - 1; k >= 0; k--)
            {
                Tram t = Trams[k];
                StepTram(t, dt);
                if ((t.Dir > 0 && t.X - TramLen > CityMap.IMax + 3) || (t.Dir < 0 && t.X + TramLen < CityMap.IMin - 3)) Trams.RemoveAt(k);
            }
        }

        void StepTram(Tram t, double dt)
        {
            int dir = t.Dir;
            if (t.AtStop)
            {
                t.V = 0; t.Braking = true; t.Dwell -= dt;
                t.Doors = t.Dwell > 0.8 ? 1 : 0;
                if (t.Dwell > 0) return;
                t.AtStop = false; t.Doors = 0;
            }
            double gap = 99, leadV = TramMax;
            foreach (Tram o in Trams)
            {
                if (o == t || o.Dir != dir) continue;
                double g = dir > 0 ? (o.X - TramLen) - t.X : t.X - (o.X + TramLen);
                if (g > -0.1 && g < gap) { gap = g; leadV = o.V; }
            }
            double stopGap = 99;
            // the stops: not yet served ones ahead
            for (int n = 0; n < StopI.Length; n++)
            {
                if (t.Served == n && Math.Abs(t.Centre - StopCentre(n)) < 6) continue;
                double front = StopCentre(n) + dir * TramLen / 2;
                double toStop = dir > 0 ? front - t.X : t.X - front;
                if (toStop > -0.04 && toStop < stopGap) { stopGap = toStop; if (toStop < 0.03 && t.V < 0.06) { t.AtStop = true; t.Served = n; t.Dwell = TramDwell; t.Doors = 1; t.Handled = false; t.X = front; t.V = 0; return; } }
            }
            // the junctions: the same lights as the cars of the avenue
            double sl, ze;
            NextJunction(0, t.X, dir, out sl, out ze);
            double toLine = dir > 0 ? sl - t.X : t.X - sl;
            if (toLine > -0.05)
            {
                int light = Light(Time, 0);
                bool canStop = toLine > t.V * t.V / (2 * 1.6) + 0.15;
                // a tram is long and slow: it needs the time to be out of the junction before the cross street goes; once it has decided to stop it does stop
                bool late = Phase(Time, 0) > GreenEnd - 1.6;
                if (light == 2 || ((light == 1 || late) && (canStop || t.Holding))) { t.Holding = true; stopGap = Math.Min(stopGap, Math.Max(0, toLine - 0.05)); }
                else t.Holding = false;
            }
            else t.Holding = false;
            double allowedLead = Math.Sqrt(leadV * leadV + 2 * Comfort * Math.Max(0.0, gap - 1.2));
            double allowedStop = Math.Sqrt(2 * 1.6 * stopGap);
            double target = Math.Min(TramMax, Math.Min(allowedLead, allowedStop));
            double was = t.V;
            if (target > t.V) t.V = Math.Min(target, t.V + 0.9 * dt); else t.V = Math.Max(target, t.V - 2.6 * dt);
            if (stopGap < 0.03) t.V = 0;
            t.Braking = t.V < was - 0.4 * dt || t.V < 0.05;
            t.X += dir * t.V * dt;
        }
    }
}
