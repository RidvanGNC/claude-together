// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A tram. It runs on one of two tracks that never join (<see cref="CityFlow.RoutePath"/>): from the west edge along the avenue, a left turn into the street with index 5, north in
    /// the middle of that street into the forecourt of the airport and west along it to the end of the track, where a buffer stop stands. It waits at the platform and goes back the same
    /// way (it can be driven from both ends). Track 0 uses the track at j = 19.6, then the one at i = 46.6 and the north track of the forecourt; track 1 the one at j = 18.4, then
    /// i = 45.4 and the south track. There is only ever one tram on a track. S is the distance along the track of the end of the tram that is nearer the airport.
    /// </summary>
    sealed class Tram
    {
        public int Id, Track, Served = -1;
        public double S, V, Dwell, Cx, Cy, Hx = 1, Hy;
        public bool Out, Braking, AtStop, Handled, Holding;
        public int Doors;                      // 0 shut, 1 opening/open
        /// <summary>0 on the way in (to the airport), 1 on the way back.</summary>
        public int Route { get { return Out ? 1 : 0; } }
        /// <summary>The way it runs on the avenue: +1 towards +i (on the way in), -1 towards -i (on the way back).</summary>
        public int Dir { get { return Out ? -1 : 1; } }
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
        public bool FadeOut, FadeAtEnd;
        public bool Bag;                                                  // a traveller with a suitcase (to or from the airport)
    }

    // The tram runs in the middle of the avenue, between the two lanes of cars. It stops at the stops (the platform island between the two tracks), waits for
    // the people to get out and in, and obeys the same lights as the cars of the avenue: it goes while the cross streets are red and waits while they are green.
    sealed partial class CityFlow
    {
        public const double TramLen = 2.6, TramMax = 1.3, TramDwell = 9.0;
        public static readonly double[] StopI = { 4.5, 22.5 };                       // the places of the stops on the avenue: each footbridge with both its stairs fits between two cross streets
        public const int TramStreet = 5;                                            // the street the line turns into: as wide as the avenue, columns 44 to 47
        public const double TramStripA = 44, TramStripB = 48;                       // where its strip lies (the junction with the avenue and the other streets)
        public const double TramLegOut = 46.6, TramLegBack = 45.4;                  // the two tracks in it: track 0 (east) and track 1 (west)
        public const double RouteX0 = CityMap.IMin - 5.0;                          // where the tracks begin in the west
        /// <summary>The stops in the forecourt of the airport (the <see cref="Commuter.Stop"/> numbers after those of the avenue): the end of the tram tracks, the bus stop and the kerb where cars drop people.</summary>
        public const int AirTram = 2, AirBus = 3, AirDrop = 4;
        /// <summary>Where a track lies across the avenue, and across the forecourt.</summary>
        public static double AvenueTrack(int track) { return track == 0 ? 19.6 : 18.4; }
        public static double ForecourtTrack(int track) { return track == 0 ? Forecourt.TrackNorth : Forecourt.TrackSouth; }
        /// <summary>Where the middle of a tram stands at stop n.</summary>
        public static double StopCentre(int n) { return StopI[n] + 0.5; }

        public readonly List<Commuter> Commuters = new List<Commuter>();
        readonly double[] commuterTimer = new double[5], crossTimer = new double[3];

        /// <summary>The footbridge of a stop crosses the avenue 0.5 tiles east of the middle of the tram (its anchor); its stairs go down along the pavements and onto the platform.</summary>
        public static double BridgeI(int n) { return StopI[n] + 1.0; }
        public const double DeckZ = 39, PlatZ = 3.4, BridgeJN = 16.5, BridgeJS = 21.5;

        public readonly List<Tram> Trams = new List<Tram>();
        readonly double[] tramTimer = new double[2];
        int tramId = 1;

        // ---------- the people at the stops ----------

        static double[] Pt(double i, double j, double z) { return new[] { i, j, z }; }

        /// <summary>From the foot of the north or south stair (side 0 north, 1 south) up and over the deck to the middle of the bridge.</summary>
        void WayToDeckMiddle(Commuter c, int n, int side)
        {
            double ib = BridgeI(n);
            if (side == 0) { c.Way.Add(Pt(ib - StairFoot, BridgeJN, 0)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); }
            else { c.Way.Add(Pt(ib + StairFoot, BridgeJS, 0)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); }
            c.Way.Add(Pt(ib, 19.0, DeckZ));
        }

        const double StairFoot = 3.3, FarFoot = 3.45;                       // where a side stair meets the pavement, and where people come and go beside it (inside the block)

        /// <summary>The last steps of somebody who goes away: off the stair, then out of sight (the pavement ends at a cross street there).</summary>
        static void Leave(Commuter c, double i, double j) { c.Way.Add(Pt(i, j, 0)); c.FadeAtEnd = true; }

        void SpawnCommuter(int n)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = n; c.WantDir = rng.Next(2) == 0 ? -1 : 1;
            int side = rng.Next(2);
            double ib = BridgeI(n), A = StopI[n] + 0.5;
            c.X = side == 0 ? ib - FarFoot : ib + FarFoot; c.Y = side == 0 ? BridgeJN : BridgeJS; c.Z = 0; c.Alpha = 0;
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
            c.X = side == 0 ? ib - FarFoot : ib + FarFoot; c.Y = side == 0 ? BridgeJN : BridgeJS; c.Z = 0; c.Alpha = 0;
            WayToDeckMiddle(c, n, side);
            if (side == 0) { c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib + StairFoot, BridgeJS, 0)); Leave(c, ib + FarFoot, BridgeJS); }
            else { c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib - StairFoot, BridgeJN, 0)); Leave(c, ib - FarFoot, BridgeJN); }
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a tram at a stop and goes over the bridge to one of the pavements.</summary>
        void SpawnAlighter(int n, Tram t, double doorI)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = n; c.Leaves = true;
            double ib = BridgeI(n), A = StopI[n] + 0.5;
            c.X = doorI; c.Y = AvenueTrack(t.Track); c.Z = PlatZ; c.Alpha = 0;
            c.Way.Add(Pt(doorI, 19.0, PlatZ)); c.Way.Add(Pt(A + 3.1, 19.0, PlatZ)); c.Way.Add(Pt(ib + 0.4, 19.0, DeckZ)); c.Way.Add(Pt(ib, 19.0, DeckZ));
            if (rng.Next(2) == 0) { c.Way.Add(Pt(ib, BridgeJN + 0.2, DeckZ)); c.Way.Add(Pt(ib - 0.4, BridgeJN, DeckZ)); c.Way.Add(Pt(ib - StairFoot, BridgeJN, 0)); Leave(c, ib - FarFoot, BridgeJN); }
            else { c.Way.Add(Pt(ib, BridgeJS - 0.2, DeckZ)); c.Way.Add(Pt(ib + 0.4, BridgeJS, DeckZ)); c.Way.Add(Pt(ib + StairFoot, BridgeJS, 0)); Leave(c, ib + FarFoot, BridgeJS); }
            Commuters.Add(c);
        }

        int nextCommuter = 1;

        // ---------- the travellers in the forecourt of the airport ----------

        const double PlatWest = Forecourt.PlatformI - 1.7;                     // the west end of the platform at the airport, where people step on and off it

        Commuter NewTraveller(int stop)
        {
            Commuter c = new Commuter(); c.Id = nextCommuter++; c.Style = rng.Next(1 << 20); c.Stop = stop; c.Bag = rng.Next(3) != 0; c.Alpha = 0;
            return c;
        }

        static void WayIn(Commuter c, double doorI) { c.Way.Add(Pt(doorI, Forecourt.CurbJ - 0.6, 0)); c.Way.Add(Pt(doorI, Forecourt.DoorJ, 0)); c.Way.Add(Pt(doorI, Forecourt.DoorJ - 0.1, 0)); }

        /// <summary>Somebody comes out of the lobby and walks to the tram platform or to the bus shelter.</summary>
        void SpawnDeparting(int stop, int waiting)
        {
            Commuter c = NewTraveller(stop); c.WantDir = 1;
            double door = (stop == AirTram ? Forecourt.TramDoorI : Forecourt.BusDoorI) + (rng.NextDouble() - 0.5) * 1.2;
            c.X = door; c.Y = Forecourt.DoorJ;
            c.Way.Add(Pt(door, Forecourt.CurbJ - 0.6, 0));
            if (stop == AirTram)
            {
                c.Way.Add(Pt(Forecourt.TramWalkI, Forecourt.CurbJ, 0)); c.Way.Add(Pt(Forecourt.TramWalkI + 0.1, -24.2, 0)); c.Way.Add(Pt(PlatWest + 0.3, Forecourt.PlatformJ, PlatZ));
                c.Way.Add(Pt(Forecourt.TramStopI - 1.0 + 0.34 * waiting, Forecourt.PlatformJ, PlatZ));
            }
            else
            {
                c.Way.Add(Pt(Forecourt.BusWalkI, Forecourt.CurbJ, 0)); c.Way.Add(Pt(Forecourt.BusWalkI, -20.2, 0)); c.Way.Add(Pt(Forecourt.BusStopI + 0.9 - 0.32 * waiting, -18.75, 0));
            }
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a tram at the airport and walks into the lobby.</summary>
        void SpawnArrivingByTram(double doorI, int track)
        {
            Commuter c = NewTraveller(AirTram); c.Leaves = true;
            c.X = doorI; c.Y = ForecourtTrack(track); c.Z = PlatZ;
            c.Way.Add(Pt(doorI, Forecourt.PlatformJ, PlatZ)); c.Way.Add(Pt(PlatWest + 0.3, Forecourt.PlatformJ, PlatZ)); c.Way.Add(Pt(Forecourt.TramWalkI + 0.1, -24.2, 0)); c.Way.Add(Pt(Forecourt.TramWalkI, Forecourt.CurbJ, 0));
            WayIn(c, Forecourt.TramDoorI + (rng.NextDouble() - 0.5));
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a bus at the airport and walks into the lobby.</summary>
        void SpawnArrivingByBus(double doorI)
        {
            Commuter c = NewTraveller(AirBus); c.Leaves = true;
            c.X = doorI; c.Y = -17.9;
            c.Way.Add(Pt(doorI, -18.75, 0)); c.Way.Add(Pt(Forecourt.BusWalkI + rng.NextDouble() * 0.5, -20.2, 0)); c.Way.Add(Pt(Forecourt.BusWalkI, Forecourt.CurbJ, 0));
            WayIn(c, Forecourt.BusDoorI + (rng.NextDouble() - 0.5));
            Commuters.Add(c);
        }

        /// <summary>Somebody gets out of a car at the kerb of the drop-off lane and walks into the lobby.</summary>
        void SpawnDropped(double carI)
        {
            Commuter c = NewTraveller(AirDrop); c.Leaves = true;
            c.X = carI; c.Y = Forecourt.DropLaneJ - 0.4;
            c.Way.Add(Pt(carI, Forecourt.CurbJ - 0.3, 0));
            WayIn(c, carI + (rng.NextDouble() - 0.5) * 1.6);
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
                    for (int k = 0; k < off; k++) SpawnArrivingByTram(t.Cx + (k % 2 == 0 ? -0.67 : 0.69) + 0.2 * (k / 2), t.Track);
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
                            double middle = air ? t.Cx : StopI[c.Stop] + 0.5, door = middle + (c.Id % 2 == 0 ? -0.67 : 0.69), platform = air ? Forecourt.PlatformJ : 19.0, track = air ? ForecourtTrack(t.Track) : AvenueTrack(t.Track);
                            c.Waiting = false; c.Leaves = true; c.FadeOut = true; c.Way.Clear();
                            c.Way.Add(Pt(door, platform, PlatZ)); c.Way.Add(Pt(door, track, PlatZ));
                            break;
                        }
                    continue;
                }
                if (c.Alpha < 1 && !c.FadeOut) c.Alpha = Math.Min(1, c.Alpha + dt * 2.5);
                if (c.FadeAtEnd && c.Way.Count <= 1) c.FadeOut = true;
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

        // ---------- the tracks ----------

        static readonly CarPath[] tracks = new CarPath[2];
        static readonly double[] terminal = { -1, -1 };

        /// <summary>A track as a path, from the west edge to the buffer stop at its end (see <see cref="Tram"/>).</summary>
        public static CarPath RoutePath(int track)
        {
            if (tracks[track] == null)
            {
                double leg = track == 0 ? TramLegOut : TramLegBack, across = AvenueTrack(track), front = ForecourtTrack(track);
                CarPath p = new CarPath(1.4, new[] { RouteX0, across, leg, across, leg, front, Forecourt.TrackEndI, front });
                double x, y, hx, hy;
                for (double s = 0; s <= p.Total; s += 0.02)
                {
                    p.At(s, out x, out y, out hx, out hy);
                    if (y < Forecourt.PlatformJ + 1.0 && hx < -0.99 && x <= Forecourt.TramStopI - TramLen / 2) { terminal[track] = s; break; }
                }
                tracks[track] = p;
            }
            return tracks[track];
        }

        /// <summary>Where S of a tram is when it stands at the platform of the airport (its middle at <see cref="Forecourt.TramStopI"/>).</summary>
        public static double TerminalS(int track)
        {
            RoutePath(track);
            return Math.Min(terminal[track] < 0 ? tracks[track].Total : terminal[track], tracks[track].Total);
        }

        /// <summary>S of a tram whose middle stands at i = centre on the avenue.</summary>
        static double StopS(double centre) { return centre - RouteX0 + TramLen / 2; }

        // ---------- the trams ----------

        void PlaceTram(Tram t)
        {
            double x, y, hx, hy;
            RoutePath(t.Track).At(Math.Max(0, t.S - TramLen / 2), out x, out y, out hx, out hy);
            t.Cx = x; t.Cy = y;
            t.Hx = t.Out ? -hx : hx; t.Hy = t.Out ? -hy : hy;
        }

        /// <summary>The tram stands, or runs, in the forecourt of the airport, where there are no lights (it only stops for the road when it leaves).</summary>
        static bool InForecourt(double y, int axis, int dir) { return y < Forecourt.J1 - 0.9 && !(axis == 1 && dir > 0); }

        static bool InJunctionBox(double x, double y) { return x > TramStripA - 0.4 && x < TramStripB + 0.4 && y > AvenueJ0 - 0.7 && y < AvenueJ1 + 0.3; }

        bool InCrossing(Tram t)
        {
            if (t.AtStop) return false;                                                            // a tram that stands at a stop does not hold the cars; one that waits at its line asks them to
            double lead = t.Out ? t.S - TramLen : t.S;
            for (double at = -TramLen; at <= 3.01; at += TramLen / 4)                              // its body, and the stretch just ahead of it: it cannot stop in a moment
            {
                double x, y, hx, hy;
                RoutePath(t.Track).At(Math.Max(0, lead + (t.Out ? -at : at)), out x, out y, out hx, out hy);
                if (InJunctionBox(x, y)) return true;
            }
            return false;
        }

        /// <summary>A tram is in the junction where its track turns: the cars of the avenue lane it crosses must not drive in front of it.</summary>
        public bool TramTurning()
        {
            foreach (Tram t in Trams) if (InCrossing(t)) return true;
            return false;
        }

        /// <summary>
        /// A tram of the west track is in the junction, or comes down the street towards it: the cars of the street lane its curve crosses wait for it.
        /// </summary>
        public bool TramComingDown()
        {
            foreach (Tram t in Trams)
            {
                if (t.Track != 1) continue;
                if (InCrossing(t)) return true;
                if (!t.Out) continue;
                double x, y, hx, hy;
                RoutePath(t.Track).At(Math.Max(0, t.S - TramLen), out x, out y, out hx, out hy);
                if (y > 8.0 && y < 18.6 && x > TramStripA - 0.2) return true;
            }
            return false;
        }

        /// <summary>A car of the avenue lane that runs towards -i stands in the junction where the tracks turn.</summary>
        bool LaneACarInTurn()
        {
            foreach (CityCar c in Cars)
            {
                if (c.Free || c.Axis != 0 || c.Road != AvenueK || c.Lane != 0) continue;
                if (c.I + c.Len / 2 > TramStripA - 0.4 && c.I - c.Len / 2 < TramStripB + 1.25) return true;          // in the junction, or past its stop line (it runs towards -i)
            }
            return false;
        }

        /// <summary>A car of the street the tracks turn into is still in the junction with the avenue (or about to cross it).</summary>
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
            for (int track = 0; track < 2; track++)
            {
                bool busy = false;
                foreach (Tram o in Trams) if (o.Track == track) busy = true;
                if (busy) continue;                                                                // one tram on a track at a time
                tramTimer[track] -= dt;
                if (tramTimer[track] > 0) continue;
                tramTimer[track] = 15 + rng.NextDouble() * 40;
                Tram t = new Tram(); t.Id = tramId++; t.Track = track; t.S = TramLen; t.V = TramMax * 0.8;
                PlaceTram(t); Trams.Add(t);
            }
            for (int k = Trams.Count - 1; k >= 0; k--)
            {
                Tram t = Trams[k];
                StepTram(t, dt);
                if (t.Out && t.S <= 0.2) Trams.RemoveAt(k);
            }
        }

        void StepTram(Tram t, double dt)
        {
            CarPath path = RoutePath(t.Track);
            if (t.AtStop)
            {
                t.V = 0; t.Braking = true; t.Dwell -= dt;
                t.Doors = t.Dwell > 0.8 ? 1 : 0;
                if (t.Dwell > 0) return;
                t.AtStop = false; t.Doors = 0;
                if (t.Served == AirTram && !t.Out) { t.Out = true; t.Served = -1; PlaceTram(t); }      // it is driven from the other end now: both stops are served again
            }
            int way = t.Out ? -1 : 1;
            double stopGap = 99;
            // the stops on the avenue
            for (int n = 0; n < StopI.Length; n++)
            {
                if (t.Served == n) continue;
                double front = StopS(StopCentre(n)), toStop = (front - t.S) * way;
                if (toStop > -0.04 && toStop < stopGap) { stopGap = toStop; if (toStop < 0.03 && t.V < 0.06) { t.AtStop = true; t.Served = n; t.Dwell = TramDwell; t.Doors = 1; t.Handled = false; t.S = front; t.V = 0; PlaceTram(t); return; } }
            }
            // the platform of the airport, at the end of the track
            if (!t.Out)
            {
                double end = TerminalS(t.Track), toEnd = end - t.S;
                if (toEnd < stopGap) stopGap = Math.Max(0, toEnd);
                if (toEnd < 0.03 && t.V < 0.06) { t.AtStop = true; t.Served = AirTram; t.Dwell = 12; t.Doors = 1; t.Handled = false; t.S = end; t.V = 0; PlaceTram(t); return; }
            }
            // the lights: the same as the cars next to it (along the avenue those of the avenue, along the street those of the street), seen from the leading end
            double lead = t.Out ? t.S - TramLen : t.S, fx, fy, hx, hy;
            path.At(Math.Max(0, lead), out fx, out fy, out hx, out hy);
            hx *= way; hy *= way;
            bool onArc = path.InArc(Math.Max(0, lead));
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
                    // the line before the turn: the junction of the avenue with the tram street (on the way in, along i) or the junction in the avenue of the street (on the way back, along j)
                    bool turnLine = (!t.Out && axis == 0 && Math.Abs(sl - (TramStripA - 1.3)) < 1e-6) || (t.Out && axis == 1 && Math.Abs(sl - (AvenueJ0 - 1.3)) < 1e-6);
                    bool late = Phase(Time, axis) > GreenEnd - (turnLine ? 2.7 : 1.6);
                    bool blocked = turnLine && (LaneACarInTurn() || StreetCarInTurn(t.Out));             // not across cars still in the junction, nor in front of the avenue lane it crosses
                    if (light == 2 || ((light == 1 || late || blocked) && (canStop || t.Holding))) { t.Holding = true; stopGap = Math.Min(stopGap, Math.Max(0, toLine - 0.05)); }
                    else t.Holding = false;
                }
                else t.Holding = false;
            }
            double allowedStop = Math.Sqrt(2 * 1.6 * stopGap);
            double speedCap = path.InArc(t.S) || path.InArc(Math.Max(0, t.S - TramLen)) ? 0.75 : TramMax;
            double target = Math.Min(speedCap, allowedStop);
            double was = t.V;
            if (target > t.V) t.V = Math.Min(target, t.V + 0.9 * dt); else t.V = Math.Max(target, t.V - 2.6 * dt);
            if (stopGap < 0.03) t.V = 0;
            t.Braking = t.V < was - 0.4 * dt || t.V < 0.05;
            t.S = Math.Max(0, Math.Min(t.Out ? path.Total : TerminalS(t.Track), t.S + way * t.V * dt));
            PlaceTram(t);
        }
    }
}
