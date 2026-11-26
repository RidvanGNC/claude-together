// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A tram. It follows one route (<see cref="CityFlow.RoutePath"/>): east along the avenue (the track at j = 19.6), a left turn at the street with index 5, north in the
    /// middle of that street on its northbound track (i = 46.6) into the forecourt of the airport, west along it to the stop in front of the entrance, a U-turn, back east, south on
    /// the other track (i = 45.4), a right turn and west along the avenue (j = 18.4). The street is as wide as the avenue (a lane for cars, two tracks, a lane for cars). S is the
    /// distance of its front along the route.
    /// </summary>
    sealed class Tram
    {
        public int Id, Served = -1;
        public double S, V, Dwell, Cx, Cy, Hx = 1, Hy;
        public bool Braking, AtStop, Handled, Holding;
        public int Doors;                      // 0 shut, 1 opening/open
        /// <summary>0 on the way out (to the airport), 1 on the way back.</summary>
        public int Route { get { return S > CityFlow.ApexS ? 1 : 0; } }
        /// <summary>The way it runs on the avenue: +1 towards +i (on the way out), -1 towards -i (on the way back).</summary>
        public int Dir { get { return Route == 0 ? 1 : -1; } }
        public double Centre { get { return Cx; } }
    }

    /// <summary>A person at a tram stop: on its way over the footbridge, waiting on the platform, getting in or out. Places are in tiles, Z is the height above the ground in pixels.</summary>
    sealed class Commuter
    {
        public int Id, Style, Stop, WantDir;
        public double X, Y, Z, FaceI, FaceJ, Walked;
        public readonly List<double[]> Way = new List<double[]>();        // places to go through: i, j, z
        public bool Waiting, Leaves;                                     // waiting on the platform for a tram; true when it goes away at the end of its way
        public double Speed = 0.5;
        public double Alpha = 1;                                          // 0 to 1: people fade in when they get out of a tram and fade out when they get in
        public bool FadeOut;
        public bool Bag;                                                  // a traveller with a suitcase (to or from the airport)
    }

    // The tram runs in the middle of the avenue, between the two lanes of cars. It stops at the stops (the platform island between the two tracks), waits for
    // the people to get out and in, and obeys the same lights as the cars of the avenue: it goes while the cross streets are red and waits while they are green.
    sealed partial class CityFlow
    {
        public const double TramLen = 2.6, TramMax = 1.3, TramDwell = 9.0;
        public static readonly double[] StopI = { 5.5, 23.5 };                       // the places of the stops on the avenue (the west end of the platform island lies 1.5 tiles before)
        public const int TramStreet = 5;                                            // the street the line turns into: as wide as the avenue, columns 44 to 47
        public const double TramStripA = 44, TramStripB = 48;                       // where its strip lies (the junction with the avenue and the other streets)
        public const double TramLegOut = 46.6, TramLegBack = 45.4;                  // its two tracks: northbound (on the way out) and southbound
        public const double RouteX0 = -14.0;                                       // where the line begins in the west
        /// <summary>The stops in the forecourt of the airport (the <see cref="Commuter.Stop"/> numbers after those of the avenue): the end of the tram line, and the bus stop.</summary>
        public const int AirTram = 2, AirBus = 3;
        public static double TrackJ(int dir) { return dir < 0 ? 18.4 : 19.6; }
        /// <summary>Where the middle of a tram stands at stop n.</summary>
        public static double StopCentre(int n) { return StopI[n] + 0.5; }

        public readonly List<Commuter> Commuters = new List<Commuter>();
        readonly double[] commuterTimer = new double[4], crossTimer = new double[3];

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
            c.X = doorI; c.Y = TrackJ(t.Dir); c.Z = PlatZ; c.Alpha = 0;
            c.Way.Add(Pt(doorI, 19.0, PlatZ)); c.Way.Add(Pt(A + 3.1, 19.0, PlatZ)); c.Way.Add(Pt(ib + 0.4, 19.0, DeckZ)); c.Way.Add(Pt(ib, 19.0, DeckZ));
            if (rng.Next(2) == 0) { c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib - 3.3, BridgeJN, 0)); c.Way.Add(Pt(ib - 7.0, BridgeJN, 0)); }
            else { c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib + 3.3, BridgeJS, 0)); c.Way.Add(Pt(ib + 7.0, BridgeJS, 0)); }
            Commuters.Add(c);
        }

        int nextCommuter = 1;

        // ---------- the travellers in the forecourt of the airport ----------

        static double DoorI { get { return Forecourt.EntranceCentre; } }
        const double PlatWest = Forecourt.TramStopI - 2.2;                     // the west end of the platform at the airport, where people step on and off it

        Commuter NewTraveller(int stop)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = stop; c.Bag = rng.Next(3) != 0; c.Alpha = 0;
            return c;
        }

        /// <summary>Somebody comes out of the entrance and walks to the tram platform or to the bus shelter.</summary>
        void SpawnDeparting(int stop, int waiting)
        {
            Commuter c = NewTraveller(stop); c.WantDir = 1;
            c.X = DoorI + (rng.NextDouble() - 0.5) * 1.2; c.Y = Forecourt.DoorJ;
            if (stop == AirTram)
            {
                c.Way.Add(Pt(DoorI + 1.2, -25.3, 0)); c.Way.Add(Pt(DoorI + 1.8, -24.6, 0)); c.Way.Add(Pt(PlatWest - 0.3, -24.4, 0)); c.Way.Add(Pt(PlatWest + 0.3, Forecourt.PlatformJ, PlatZ));
                c.Way.Add(Pt(Forecourt.TramStopI - 1.0 + 0.34 * waiting, Forecourt.PlatformJ, PlatZ));
            }
            else
            {
                c.Way.Add(Pt(DoorI - 1.8, -24.6, 0)); c.Way.Add(Pt(Forecourt.BusStopI + 2.2, -19.8, 0)); c.Way.Add(Pt(Forecourt.BusStopI + 0.9 - 0.32 * waiting, -18.75, 0));
            }
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a tram at the airport and walks to the entrance.</summary>
        void SpawnArrivingByTram(double doorI)
        {
            Commuter c = NewTraveller(AirTram); c.Leaves = true;
            c.X = doorI; c.Y = Forecourt.TrackNorth; c.Z = PlatZ;
            c.Way.Add(Pt(doorI, Forecourt.PlatformJ, PlatZ)); c.Way.Add(Pt(PlatWest + 0.3, Forecourt.PlatformJ, PlatZ)); c.Way.Add(Pt(PlatWest - 0.3, -24.4, 0)); c.Way.Add(Pt(DoorI + 1.8, -24.6, 0)); c.Way.Add(Pt(DoorI + 1.2, -25.3, 0));
            c.Way.Add(Pt(DoorI + (rng.NextDouble() - 0.5), Forecourt.DoorJ, 0)); c.Way.Add(Pt(DoorI, Forecourt.DoorJ - 0.1, 0));
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a bus at the airport and walks to the entrance.</summary>
        void SpawnArrivingByBus(double doorI)
        {
            Commuter c = NewTraveller(AirBus); c.Leaves = true;
            c.X = doorI; c.Y = -17.9;
            c.Way.Add(Pt(doorI, -18.75, 0)); c.Way.Add(Pt(Forecourt.BusStopI + 2.2 + rng.NextDouble() * 0.6, -19.8, 0)); c.Way.Add(Pt(DoorI - 1.8, -24.6, 0));
            c.Way.Add(Pt(DoorI + (rng.NextDouble() - 0.5), Forecourt.DoorJ, 0)); c.Way.Add(Pt(DoorI, Forecourt.DoorJ - 0.1, 0));
            Commuters.Add(c);
        }

        void StepAirport(double dt)
        {
            foreach (int stop in new[] { AirTram, AirBus })
            {
                commuterTimer[stop] -= dt;
                if (commuterTimer[stop] > 0) continue;
                commuterTimer[stop] = 6 + rng.NextDouble() * 14;
                int waiting = Commuters.FindAll(delegate(Commuter q) { return q.Stop == stop && !q.Leaves; }).Count;
                if (waiting < 5) SpawnDeparting(stop, waiting);
            }
            foreach (CityCar bus in Cars)
            {
                if (bus.Free || bus.Axis != 0 || bus.Road != Forecourt.RoadK || bus.Lane != 0 || !BusAtStop(bus)) continue;
                double door = bus.I - 0.9;
                if (!bus.Alighted && bus.Dwell > 1.0)
                {
                    bus.Alighted = true;
                    int n = 1 + rng.Next(3);
                    for (int k = 0; k < n; k++) SpawnArrivingByBus(door + 0.35 * k);
                }
                foreach (Commuter c in Commuters)
                    if (c.Waiting && c.Stop == AirBus && bus.Dwell > 3.5 && bus.Dwell < BusDwell - 2.5)
                    {
                        c.Waiting = false; c.Leaves = true; c.FadeOut = true; c.Way.Clear();
                        c.Way.Add(Pt(door + (c.Id % 3) * 0.2, -18.75, 0)); c.Way.Add(Pt(door + (c.Id % 3) * 0.2, -18.0, 0));
                    }
            }
        }

        void StepCommuters(double dt)
        {
            StepAirport(dt);
            for (int n = 0; n < StopI.Length; n++)
            {
                commuterTimer[n] -= dt; crossTimer[n] -= dt;
                int waiting = Commuters.FindAll(delegate(Commuter q) { return q.Stop == n && !q.Leaves; }).Count;
                if (commuterTimer[n] <= 0) { commuterTimer[n] = 14 + rng.NextDouble() * 26; if (waiting < 5) SpawnCommuter(n); }
                if (crossTimer[n] <= 0) { crossTimer[n] = 25 + rng.NextDouble() * 50; SpawnCrosser(n); }
            }
            foreach (Tram t in Trams)
            {
                if (!t.AtStop || t.Handled || t.Served < 0) continue;
                if (t.Served == AirTram)
                {
                    if (t.Dwell > 12 - 1.0) continue;
                    t.Handled = true;
                    int off = 1 + rng.Next(3);
                    for (int k = 0; k < off; k++) SpawnArrivingByTram(t.Cx + (k % 2 == 0 ? -0.67 : 0.69) + 0.2 * (k / 2));
                    continue;
                }
                if (t.Dwell > TramDwell - 1.0 || t.Served >= StopI.Length) continue;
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
                            bool air = c.Stop == AirTram;
                            double middle = air ? t.Cx : StopI[c.Stop] + 0.5, door = middle + (c.Id % 2 == 0 ? -0.67 : 0.69), platform = air ? Forecourt.PlatformJ : 19.0, track = air ? Forecourt.TrackNorth : TrackJ(t.Dir);
                            c.Waiting = false; c.Leaves = true; c.FadeOut = true; c.Way.Clear();
                            c.Way.Add(Pt(door, platform, PlatZ)); c.Way.Add(Pt(door, track, PlatZ));
                            break;
                        }
                    continue;
                }
                if (c.Alpha < 1 && !c.FadeOut) c.Alpha = Math.Min(1, c.Alpha + dt * 2.5);
                if (c.Way.Count == 0)
                {
                    if (c.FadeOut) { c.Alpha -= dt * 2.5; if (c.Alpha <= 0) Commuters.RemoveAt(k); }
                    else if (c.Leaves) Commuters.RemoveAt(k); else c.Waiting = true;
                    continue;
                }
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

        // ---------- the route ----------

        static CarPath routePath;
        static double apexS = -1, terminalS = -1;

        /// <summary>The route of the trams as a path (see <see cref="Tram"/>).</summary>
        public static CarPath RoutePath()
        {
            if (routePath == null)
            {
                routePath = new CarPath(1.4, new[] { RouteX0, 19.6, TramLegOut, 19.6, TramLegOut, Forecourt.TrackNorth, Forecourt.TramEndI, Forecourt.TrackNorth, Forecourt.TramEndI, Forecourt.TrackSouth,
                    TramLegBack, Forecourt.TrackSouth, TramLegBack, 18.4, RouteX0, 18.4 });
                double x, y, hx, hy;
                for (double s = 0; s < routePath.Total; s += 0.02)
                {
                    routePath.At(s, out x, out y, out hx, out hy);
                    bool north = y < Forecourt.TrackNorth + 0.05;
                    if (terminalS < 0 && north && x <= Forecourt.TramStopI - TramLen / 2) terminalS = s;
                    if (apexS < 0 && y < Forecourt.PlatformJ && x <= Forecourt.TramEndI + 0.02) { apexS = s; break; }
                }
            }
            return routePath;
        }

        /// <summary>Where on the route the U-turn is (the tram is on its way back after it).</summary>
        public static double ApexS { get { RoutePath(); return apexS; } }

        /// <summary>The front of a tram that stands at the airport before it turns round.</summary>
        public static double TerminalS { get { RoutePath(); return terminalS; } }

        /// <summary>The place of the front of a tram on the avenue (S of a stop) when it runs out (route 0) or back (route 1): the middle of the tram at <paramref name="centre"/>.</summary>
        static double StopS(int route, double centre)
        {
            if (route == 0) return centre + TramLen / 2 - RouteX0;
            return RoutePath().Total - (centre - TramLen / 2 - RouteX0);
        }

        // ---------- the trams ----------

        void PlaceTram(Tram t)
        {
            double x, y, hx, hy;
            RoutePath().At(Math.Max(0, t.S - TramLen / 2), out x, out y, out hx, out hy);
            t.Cx = x; t.Cy = y; t.Hx = hx; t.Hy = hy;
        }

        /// <summary>The tram stands, or runs, in the forecourt of the airport, where there are no lights (it only stops for the road when it leaves).</summary>
        static bool InForecourt(double y, int axis, int dir) { return y < Forecourt.J1 - 0.9 && !(axis == 1 && dir > 0); }

        static bool InJunctionBox(double x, double y) { return x > TramStripA - 0.4 && x < TramStripB + 0.4 && y > AvenueJ0 - 0.7 && y < AvenueJ1 + 0.3; }

        /// <summary>A tram on its way out is in the junction where it turns, or about to enter it: the cars of the avenue lane next to it must not drive in front of it.</summary>
        public bool TramTurning()
        {
            foreach (Tram t in Trams)
            {
                if (t.Route != 0 || (t.Holding && t.V < 0.05) || t.AtStop) continue;                 // a tram that waits at the line or at a stop does not hold the cars
                for (double back = 0; back <= TramLen + 0.01; back += TramLen / 2)
                {
                    double x, y, hx, hy;
                    RoutePath().At(Math.Max(0, t.S - back), out x, out y, out hx, out hy);
                    if (InJunctionBox(x, y)) return true;
                }
            }
            return false;
        }

        /// <summary>A tram on its way back is near the junction with the avenue or still turning in it: the cars of the street lane it crosses wait for it.</summary>
        public bool TramComingDown()
        {
            foreach (Tram t in Trams)
            {
                if (t.Route != 1 || t.S > RoutePath().Total - 3.0) continue;
                double fx, fy, rx, ry, hx, hy;
                RoutePath().At(t.S, out fx, out fy, out hx, out hy);
                RoutePath().At(Math.Max(0, t.S - TramLen), out rx, out ry, out hx, out hy);
                if (fy > 8.0 && (rx > TramStripA - 0.2 && ry < 18.6)) return true;
            }
            return false;
        }

        /// <summary>A car of the avenue lane that runs towards -i stands in the junction where the tram turns.</summary>
        bool LaneACarInTurn()
        {
            foreach (CityCar c in Cars)
            {
                if (c.Free || c.Axis != 0 || c.Road != AvenueK || c.Lane != 0) continue;
                if (c.I + c.Len / 2 > TramStripA - 0.4 && c.I - c.Len / 2 < TramStripB + 0.4) return true;
            }
            return false;
        }

        /// <summary>A car of the street the line turns into is still in the junction with the avenue (or about to cross it).</summary>
        bool StreetCarInTurn(bool lane0Only)
        {
            foreach (CityCar c in Cars)
            {
                if (c.Free || c.Axis != 1 || c.Road != TramStreet || (lane0Only && c.Lane != 0)) continue;
                if (c.J + c.Len / 2 > AvenueJ0 - 0.7 && c.J - c.Len / 2 < AvenueJ1 + 0.5) return true;
            }
            return false;
        }

        void StepTrams(double dt)
        {
            StepCommuters(dt);
            tramTimer[0] -= dt;
            if (tramTimer[0] <= 0)
            {
                bool free = true;
                foreach (Tram o in Trams) if (o.S < TramLen + 8) free = false;
                if (!free) tramTimer[0] = 3;
                else
                {
                    tramTimer[0] = 60 + rng.NextDouble() * 50;
                    Tram t = new Tram(); t.Id = tramId++; t.S = TramLen; t.V = TramMax * 0.8;
                    PlaceTram(t); Trams.Add(t);
                }
            }
            for (int k = Trams.Count - 1; k >= 0; k--)
            {
                Tram t = Trams[k];
                StepTram(t, dt);
                if (t.S - TramLen > RoutePath().Total + 1) Trams.RemoveAt(k);
            }
        }

        void StepTram(Tram t, double dt)
        {
            CarPath path = RoutePath();
            if (t.AtStop)
            {
                t.V = 0; t.Braking = true; t.Dwell -= dt;
                t.Doors = t.Dwell > 0.8 ? 1 : 0;
                if (t.Dwell > 0) return;
                t.AtStop = false; t.Doors = 0;
            }
            double gap = 99, leadV = TramMax;
            Tram leadT = null;
            foreach (Tram o in Trams)
            {
                if (o == t) continue;
                double g = o.S - TramLen - t.S;
                if (g > -0.1 && g < gap) { gap = g; leadV = o.V; leadT = o; }
            }
            double stopGap = 99;
            int route = t.Route;
            if (route == 1 && t.Served == AirTram) t.Served = -1;                                     // it has turned round at the airport: on the way back both stops are served again
            // the stops on the avenue
            for (int n = 0; n < StopI.Length; n++)
            {
                if (t.Served == n) continue;
                double front = StopS(route, StopCentre(n)), toStop = front - t.S;
                if (toStop > -0.04 && toStop < stopGap) { stopGap = toStop; if (toStop < 0.03 && t.V < 0.06) { t.AtStop = true; t.Served = n; t.Dwell = TramDwell; t.Doors = 1; t.Handled = false; t.S = front; t.V = 0; PlaceTram(t); return; } }
            }
            // the stop at the airport, the end of the line, before the tram turns round
            if (route == 0 && t.Served != AirTram)
            {
                double toEnd = TerminalS - t.S;
                if (toEnd < stopGap) stopGap = toEnd;
                if (toEnd < 0.03 && t.V < 0.06) { t.AtStop = true; t.Served = AirTram; t.Dwell = 12; t.Doors = 1; t.Handled = false; t.S = TerminalS; t.V = 0; PlaceTram(t); return; }
            }
            // the lights: the same as the cars next to it (along the avenue those of the avenue, along the street those of the street)
            double fx, fy, hx, hy;
            path.At(t.S, out fx, out fy, out hx, out hy);
            bool onArc = path.InArc(t.S);
            if (!onArc)
            {
                int axis = Math.Abs(hx) >= Math.Abs(hy) ? 0 : 1;
                int dir = axis == 0 ? (hx > 0 ? 1 : -1) : (hy > 0 ? 1 : -1);
                double pos = axis == 0 ? fx : fy, sl, ze;
                NextJunction(axis, pos, dir, out sl, out ze);
                double toLine = dir > 0 ? sl - pos : pos - sl;
                if (toLine > -0.05 && !InForecourt(fy, axis, dir))
                {
                    int light = Light(Time, axis);
                    bool canStop = toLine > t.V * t.V / (2 * 1.6) + 0.15;
                    // the line before the turn: the junction of the avenue with the tram street (on the way out, along i) or the junction in the avenue of the street (on the way back, along j)
                    bool turnLine = (route == 0 && axis == 0 && Math.Abs(sl - (TramStripA - 1.3)) < 1e-6) || (route == 1 && axis == 1 && Math.Abs(sl - (AvenueJ0 - 1.3)) < 1e-6);
                    bool late = Phase(Time, axis) > GreenEnd - (turnLine ? 2.7 : 1.6);
                    bool blocked = false;
                    if (turnLine && route == 0 && (LaneACarInTurn() || StreetCarInTurn(false))) blocked = true;      // not in front of the cars of the avenue lane, nor across cars still in the junction
                    if (turnLine && route == 1 && StreetCarInTurn(true)) blocked = true;                              // the tram that comes back turns across the lane of the cars that drive on
                    if (leadT != null && leadV < 0.5)                                                           // the box rule: no room behind the junction for the whole tram, so wait before it
                    {
                        double lx, ly, lhx, lhy;
                        path.At(Math.Max(0, leadT.S - TramLen), out lx, out ly, out lhx, out lhy);
                        double leadRear = axis == 0 ? lx : ly, endStrip = dir > 0 ? ze - 1.1 : ze + 1.1;
                        double room = dir > 0 ? leadRear - endStrip : endStrip - leadRear;
                        if (room < TramLen + 1.2 && (dir > 0 ? leadRear > sl : leadRear < sl)) blocked = true;
                    }
                    if (light == 2 || ((light == 1 || late || blocked) && (canStop || t.Holding))) { t.Holding = true; stopGap = Math.Min(stopGap, Math.Max(0, toLine - 0.05)); }
                    else t.Holding = false;
                }
                else t.Holding = false;
            }
            double allowedLead = Math.Sqrt(leadV * leadV + 2 * Comfort * Math.Max(0.0, gap - 1.2));
            double allowedStop = Math.Sqrt(2 * 1.6 * stopGap);
            double speedCap = onArc || path.InArc(Math.Max(0, t.S - TramLen)) ? 0.75 : TramMax;
            double target = Math.Min(speedCap, Math.Min(allowedLead, allowedStop));
            double was = t.V;
            if (target > t.V) t.V = Math.Min(target, t.V + 0.9 * dt); else t.V = Math.Max(target, t.V - 2.6 * dt);
            if (stopGap < 0.03) t.V = 0;
            t.Braking = t.V < was - 0.4 * dt || t.V < 0.05;
            t.S = Math.Min(path.Total + TramLen + 2, t.S + t.V * dt);
            PlaceTram(t);
        }
    }
}
