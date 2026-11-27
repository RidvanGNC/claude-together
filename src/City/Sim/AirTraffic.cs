// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One aircraft at one moment: where it is (tiles, and the height in pixels), which way its nose points (radians, 0 is towards +i, a quarter turn is +j), its pitch (nose up) and what it is doing.</summary>
    sealed class AircraftState
    {
        public double I, J, Z, Heading, Pitch, Speed;
        public bool OnGround, DoorsOpen, Reverse;
        public int Kind;                 // 0 jet, 1 propeller aircraft
        public int Airline;              // which colours it wears
        public int Flight = -1;          // the flight it belongs to (-1: an overflight)
        public int Stand = -1;
        public AirPhase Phase;
    }

    enum AirPhase { Approach, Roll, Taxi, Park, Push, Pivot, Hold, Takeoff, Climb, Over }

    /// <summary>
    /// The aircraft of the airport and the sky above it, as pure functions of the time (like the garbage truck): a schedule that repeats every <see cref="Period"/> seconds. Every flight lands from the
    /// west towards +i, rolls to the exit at i = 31, taxis to its stand (nose to the terminal), waits while the passengers change, is pushed back, turns, taxis to the east end of the runway and
    /// takes off towards -i (so nothing flies low over the city). The schedule is made so that the runway is used by one aircraft at a time and no two aircraft on the ground come near each other
    /// (the tests run through a whole period to prove it). Overflights cross the map high up and have nothing to do with the airport.
    /// </summary>
    static class AirTraffic
    {
        public const double Period = 420;
        public const double StandJ = Airport.ApronJ1 - 2.4;                 // the middle of an aircraft parked at a stand (its nose points to the terminal, +j)
        public const double RunwayJ = Airport.RunwayJ0 + 1.5, TaxiJ = Airport.TaxiJ0 + 1.0, ExitX = 31.0, LineUpX = 42.0, LiftX = 14.0, TouchX = 2.0;
        public const double Length = 3.5, Span = 3.3;        // an aircraft in tiles

        // ---------- a flight is a list of pieces: moves along a path with a speed profile, waits, turns on the spot ----------

        internal sealed class Piece
        {
            public AirPhase Phase;
            public CarPath Path;                              // null for a wait or a turn
            public double S0, S1, V0, V1;                     // the stretch of the path and the speed at its beginning and its end
            public bool Reverse;
            public double X, Y, H0, H1;                       // where a wait or a turn is, and the heading it begins and ends with
            public double T0, Dur;                            // when it begins (seconds from the start of the flight) and how long it lasts
            public bool Doors;                                // doors open during the middle of this wait
        }

        public sealed class Flight
        {
            internal readonly List<Piece> Pieces = new List<Piece>();
            public double Start, Life;                        // when it begins in the period, and how long it lasts
            public int Stand, Airline, Kind, Index;
            public double ParkFrom, ParkTo;                   // the time (in the period) the aircraft stands at its stand
            public double ArrivalRunwayFrom, ArrivalRunwayTo, DepartureRunwayFrom, DepartureRunwayTo;   // when the runway is in use (in the period, may run over the end)
        }

        static List<Flight> flights;
        static List<AircraftState[]> overs;

        static double Angle(double hx, double hy) { return Math.Atan2(hy, hx); }

        static double Dist(double a, double b, double c, double d) { return Math.Sqrt((a - c) * (a - c) + (b - d) * (b - d)); }

        static void Move(Flight f, AirPhase ph, CarPath p, double s0, double s1, double v0, double v1, bool reverse)
        {
            if (s1 - s0 < 1e-6) return;
            Piece q = new Piece(); q.Phase = ph; q.Path = p; q.S0 = s0; q.S1 = s1; q.V0 = v0; q.V1 = v1; q.Reverse = reverse;
            q.Dur = 2 * (s1 - s0) / Math.Max(1e-6, v0 + v1);
            Add(f, q);
        }

        static void Wait(Flight f, AirPhase ph, double x, double y, double heading, double seconds, bool doors)
        {
            Piece q = new Piece(); q.Phase = ph; q.X = x; q.Y = y; q.H0 = q.H1 = heading; q.Dur = seconds; q.Doors = doors;
            Add(f, q);
        }

        static void Pivot(Flight f, double x, double y, double h0, double h1, double seconds)
        {
            Piece q = new Piece(); q.Phase = AirPhase.Pivot; q.X = x; q.Y = y; q.H0 = h0; q.H1 = h1; q.Dur = seconds;
            Add(f, q);
        }

        static void Add(Flight f, Piece q)
        {
            q.T0 = f.Pieces.Count == 0 ? 0 : f.Pieces[f.Pieces.Count - 1].T0 + f.Pieces[f.Pieces.Count - 1].Dur;
            f.Pieces.Add(q);
            f.Life = q.T0 + q.Dur;
        }

        /// <summary>Where along a path the point first lies at a given x (for the straight pieces along i).</summary>
        static double SAtX(CarPath p, double x, bool rising)
        {
            for (double s = 0; s <= p.Total; s += 0.01)
            {
                double px, py, hx, hy; p.At(s, out px, out py, out hx, out hy);
                if (rising ? px >= x : px <= x) return s;
            }
            return p.Total;
        }

        /// <summary>The ways of one stand: made once (finding the places along them is slow).</summary>
        sealed class Geo { public CarPath Arr, Push, Dep; public double STouch, SExit, SLead, SLine, SLift, HoldX, HoldY, HoldH, Xs; }

        static readonly Dictionary<int, Geo> geos = new Dictionary<int, Geo>();

        static Geo GeoOf(int stand)
        {
            Geo g;
            if (geos.TryGetValue(stand, out g)) return g;
            g = new Geo();
            double xs = Airport.StandColumns[stand] + 0.5; g.Xs = xs;
            // the way in: the approach from the west over the mountains, the landing, the exit, the taxiway, the lead-in to the stand
            g.Arr = new CarPath(1.4, new[] { CityMap.IMin - 20.0, RunwayJ, ExitX, RunwayJ, ExitX, TaxiJ, xs, TaxiJ, xs, StandJ });
            g.STouch = SAtX(g.Arr, TouchX, true); g.SExit = SAtX(g.Arr, ExitX - 1.4, true); g.SLead = g.Arr.Total - (StandJ - (TaxiJ + 1.4));
            // pushed back tail first onto the taxiway, turns to the east, taxis to the east end of the runway
            g.Push = new CarPath(0.5, new[] { xs, StandJ, xs, TaxiJ });
            g.Dep = new CarPath(1.3, new[] { xs, TaxiJ, LineUpX, TaxiJ, LineUpX, RunwayJ, CityMap.IMin - 20.0, RunwayJ });
            g.SLift = SAtX(g.Dep, LiftX, false); g.SLine = 0;
            for (double s = 0; s <= g.Dep.Total; s += 0.01)             // the line-up point: where the path has turned onto the runway, heading to -i
            {
                double px, py, hx, hy; g.Dep.At(s, out px, out py, out hx, out hy);
                if (Math.Abs(py - RunwayJ) < 0.01 && hx < -0.99) { g.SLine = s; g.HoldX = px; g.HoldY = py; g.HoldH = Angle(hx, hy); break; }
            }
            geos[stand] = g;
            return g;
        }

        static Flight MakeFlight(int index, int stand, double dwell)
        {
            Flight f = new Flight(); f.Index = index; f.Stand = stand; f.Airline = index % 5; f.Kind = index % 3 == 2 ? 1 : 0;
            Geo g = GeoOf(stand);
            Move(f, AirPhase.Approach, g.Arr, 0, g.STouch, 4.6, 4.2, false);
            Move(f, AirPhase.Roll, g.Arr, g.STouch, g.SExit, 4.2, 1.9, false);
            Move(f, AirPhase.Taxi, g.Arr, g.SExit, g.SLead, 1.9, 1.5, false);
            Move(f, AirPhase.Taxi, g.Arr, g.SLead, g.Arr.Total, 1.5, 0.05, false);
            Wait(f, AirPhase.Park, g.Xs, StandJ, Math.PI / 2, dwell, true);
            Move(f, AirPhase.Push, g.Push, 0, g.Push.Total / 2, 0.05, 0.7, true);
            Move(f, AirPhase.Push, g.Push, g.Push.Total / 2, g.Push.Total, 0.7, 0.05, true);
            Pivot(f, g.Xs, TaxiJ, Math.PI / 2, 0.0, 3.5);
            Move(f, AirPhase.Taxi, g.Dep, 0, 4, 0.05, 1.8, false);
            Move(f, AirPhase.Taxi, g.Dep, 4, g.SLine - 3, 1.8, 1.8, false);
            Move(f, AirPhase.Taxi, g.Dep, g.SLine - 3, g.SLine, 1.8, 0.05, false);
            Wait(f, AirPhase.Hold, g.HoldX, g.HoldY, g.HoldH, 2.0, false);
            Move(f, AirPhase.Takeoff, g.Dep, g.SLine, g.SLift, 0.05, 5.4, false);
            Move(f, AirPhase.Climb, g.Dep, g.SLift, g.Dep.Total, 5.4, 6.5, false);
            // when it is where
            foreach (Piece q in f.Pieces)
            {
                if (q.Phase == AirPhase.Roll) { f.ArrivalRunwayFrom = q.T0 - 2.0; f.ArrivalRunwayTo = q.T0 + q.Dur + 4.0; }
                if (q.Phase == AirPhase.Park) { f.ParkFrom = q.T0 - 6; f.ParkTo = q.T0 + q.Dur + 12; }
                if (q.Phase == AirPhase.Hold) f.DepartureRunwayFrom = q.T0 - 3.0;
                if (q.Phase == AirPhase.Climb) f.DepartureRunwayTo = q.T0 + q.Dur * 0.3;
            }
            return f;
        }

        // ---------- the schedule: flights are placed so that the runway and the stands are never wanted twice ----------

        static bool Overlaps(double a0, double a1, double b0, double b1)
        {
            for (int k = -1; k <= 1; k++) { double s = k * Period; if (a0 < b1 + s && b0 + s < a1) return true; }
            return false;
        }

        /// <summary>True when the aircraft of this flight would come within 4.5 tiles of an aircraft of a flight that is already placed while both are on the ground (the taxiways are shared).</summary>
        static bool GroundClash(Flight f, List<Flight> others)
        {
            if (others.Count == 0) return false;
            for (double t = f.Start; t <= f.Start + f.Life; t += 0.5)
            {
                AircraftState a = StateOf(f, t);
                if (a == null || !a.OnGround) continue;
                foreach (Flight o in others)
                {
                    AircraftState b = StateOf(o, t);
                    if (b != null && b.OnGround && Dist(a.I, a.J, b.I, b.J) < 4.5) return true;
                }
            }
            return false;
        }

        static void Plan()
        {
            if (flights != null) return;
            List<Flight> list = new List<Flight>();
            double[] arrivals = { 0, 62, 124, 186, 248, 310 };
            for (int k = 0; k < arrivals.Length; k++)
            {
                bool placed = false;
                for (double shift = 0; shift < Period && !placed; shift += 2)
                {
                    double start = arrivals[k] + shift;
                    for (double dwell = 36; dwell <= 150 && !placed; dwell += 2)
                    {
                        Flight f = MakeFlight(k, k % Airport.StandColumns.Length, dwell);
                        f.Start = start;
                        if (f.Life >= Period - 5) break;
                        double aF = start + f.ArrivalRunwayFrom, aT = start + f.ArrivalRunwayTo, dF = start + f.DepartureRunwayFrom, dT = start + f.DepartureRunwayTo, pF = start + f.ParkFrom, pT = start + f.ParkTo;
                        bool ok = !Overlaps(aF, aT, dF, dT);
                        foreach (Flight o in list)
                        {
                            double oa0 = o.Start + o.ArrivalRunwayFrom, oa1 = o.Start + o.ArrivalRunwayTo, od0 = o.Start + o.DepartureRunwayFrom, od1 = o.Start + o.DepartureRunwayTo;
                            if (Overlaps(aF, aT, oa0, oa1) || Overlaps(aF, aT, od0, od1) || Overlaps(dF, dT, oa0, oa1) || Overlaps(dF, dT, od0, od1)) ok = false;
                            if (o.Stand == f.Stand && Overlaps(pF, pT, o.Start + o.ParkFrom, o.Start + o.ParkTo)) ok = false;
                            if (!ok) break;
                        }
                        if (ok && GroundClash(f, list)) ok = false;
                        if (ok) { list.Add(f); placed = true; }
                    }
                }
            }
            flights = list;
        }

        public static IList<Flight> Flights { get { Plan(); return flights; } }

        // ---------- where everything is ----------

        static double Z(AirPhase ph, double x)
        {
            if (ph == AirPhase.Approach) { if (x < -9) return 42 + (-9 - x) * 3.0; if (x < TouchX) return 42 * (TouchX - x) / (TouchX + 9); return 0; }
            if (ph == AirPhase.Climb) return Math.Max(0, (LiftX - x) * 2.6);
            return 0;
        }

        static AircraftState StateOf(Flight f, double t)
        {
            double r = t - f.Start;
            r = r - Math.Floor(r / Period) * Period;
            if (r >= f.Life) return null;
            Piece q = f.Pieces[f.Pieces.Count - 1];
            foreach (Piece c in f.Pieces) if (r < c.T0 + c.Dur) { q = c; break; }
            AircraftState a = new AircraftState();
            a.Kind = f.Kind; a.Airline = f.Airline; a.Flight = f.Index; a.Stand = f.Stand; a.Phase = q.Phase;
            double u = q.Dur <= 0 ? 1 : Math.Max(0, Math.Min(1, (r - q.T0) / q.Dur)), tt = Math.Max(0, Math.Min(q.Dur, r - q.T0));
            if (q.Path == null)
            {
                a.I = q.X; a.J = q.Y; a.Heading = q.H0 + (q.H1 - q.H0) * (u * u * (3 - 2 * u));
                a.OnGround = true;
                if (q.Phase == AirPhase.Park) a.DoorsOpen = tt > 3 && tt < q.Dur - 4;
                return a;
            }
            double acc = (q.V1 - q.V0) / Math.Max(1e-6, q.Dur);
            double s = q.S0 + q.V0 * tt + 0.5 * acc * tt * tt;
            double x, y, hx, hy; q.Path.At(s, out x, out y, out hx, out hy);
            a.I = x; a.J = y; a.Heading = Angle(hx, hy) + (q.Reverse ? Math.PI : 0); a.Reverse = q.Reverse;
            a.Speed = Math.Max(0, q.V0 + acc * tt);
            a.Z = Z(q.Phase, x); a.OnGround = a.Z <= 0.01;
            if (q.Phase == AirPhase.Approach) a.Pitch = a.Z > 10 ? -0.05 : 0.06;
            else if (q.Phase == AirPhase.Takeoff) a.Pitch = Math.Max(0, Math.Min(1, (LiftX + 9 - x) / 9.0)) * 0.17;
            else if (q.Phase == AirPhase.Climb) a.Pitch = 0.17;
            return a;
        }

        // ---------- the sky: aircraft that only cross the map ----------

        sealed class Over { public double T0, Dur, X0, Y0, X1, Y1, Z; public int Kind, Airline; }

        static readonly Over[] overflights = Make();

        static Over[] Make()
        {
            Over[] o = new Over[3];
            double[][] d = { new[] { 40.0, -90, 40, 150, -10, 230 }, new[] { 200.0, 150, 90, -90, 30, 260 }, new[] { 330.0, 30, -110, 50, 220, 250 } };
            for (int k = 0; k < 3; k++)
            {
                Over v = new Over(); v.T0 = d[k][0]; v.X0 = d[k][1]; v.Y0 = d[k][2]; v.X1 = d[k][3]; v.Y1 = d[k][4]; v.Z = d[k][5];
                v.Dur = Dist(v.X0, v.Y0, v.X1, v.Y1) / 3.6; v.Kind = k == 1 ? 1 : 0; v.Airline = (k + 2) % 5;
                o[k] = v;
            }
            return o;
        }

        static AircraftState OverState(Over v, double t)
        {
            double r = t - v.T0;
            r = r - Math.Floor(r / Period) * Period;
            if (r >= v.Dur) return null;
            double u = r / v.Dur;
            AircraftState a = new AircraftState();
            a.I = v.X0 + (v.X1 - v.X0) * u; a.J = v.Y0 + (v.Y1 - v.Y0) * u; a.Z = v.Z; a.Heading = Angle(v.X1 - v.X0, v.Y1 - v.Y0); a.Kind = v.Kind; a.Airline = v.Airline; a.Phase = AirPhase.Over; a.Speed = 3.6;
            return a;
        }

        /// <summary>All the aircraft at a moment (seconds; the schedule repeats every <see cref="Period"/> seconds).</summary>
        public static List<AircraftState> At(double seconds)
        {
            Plan();
            List<AircraftState> l = new List<AircraftState>();
            foreach (Flight f in flights) { AircraftState a = StateOf(f, seconds); if (a != null) l.Add(a); }
            foreach (Over v in overflights) { AircraftState a = OverState(v, seconds); if (a != null) l.Add(a); }
            return l;
        }

        /// <summary>True while an aircraft is on the runway or about to be (landing or taking off): the runway lights burn brighter then.</summary>
        public static bool RunwayInUse(double seconds)
        {
            Plan();
            foreach (Flight f in flights)
            {
                double t = seconds - f.Start; t = t - Math.Floor(t / Period) * Period;
                if ((t >= f.ArrivalRunwayFrom && t <= f.ArrivalRunwayTo) || (t >= f.DepartureRunwayFrom && t <= f.DepartureRunwayTo)) return true;
            }
            return false;
        }
    }
}
