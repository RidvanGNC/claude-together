// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The city hospital as a plan (docs/rework/10, phase 9): three floors of 32 by 20 tiles round a long corridor. On the ground floor the reception hall with the front door, the
    /// waiting room, radiology, the emergency department (its own door in the east wall), the pharmacy and the cafeteria; on the first floor the consulting rooms, the operating
    /// theatre, intensive care and the laboratory; on the second floor the wards and the nurses' station. A stair and a lift stand at the same place on every floor. The outside and
    /// every floor inside are read from this plan, so a window seen in the front is the window of a room behind it. Pure logic.
    /// </summary>
    static class HospitalPlan
    {
        public const double W = 32, D = 20, CorrJ0 = 9, CorrJ1 = 12, FrontDoor = 16, ErDoor = 4.5, FloorHeight = 40;
        public const int Floors = 3;

        static BuildingPlan plan;
        public static BuildingPlan Plan { get { if (plan == null) plan = Make(); return plan; } }

        // the rooms of the two rows: kind, name, from i, to i
        static readonly object[][][] north =
        {
            new[] { new object[] { PlanRoomKind.Hall2, "Waiting room", 0.0, 9.0 }, new object[] { PlanRoomKind.Stair, "Stairs", 9.0, 11.0 }, new object[] { PlanRoomKind.Lift, "Lift", 11.0, 13.0 },
                    new object[] { PlanRoomKind.Service, "Radiology", 13.0, 22.0 }, new object[] { PlanRoomKind.Service, "Emergency", 22.0, 32.0 } },
            new[] { new object[] { PlanRoomKind.Office, "Consulting room 1", 0.0, 4.5 }, new object[] { PlanRoomKind.Office, "Consulting room 2", 4.5, 9.0 }, new object[] { PlanRoomKind.Stair, "Stairs", 9.0, 11.0 },
                    new object[] { PlanRoomKind.Lift, "Lift", 11.0, 13.0 }, new object[] { PlanRoomKind.Service, "Operating theatre", 13.0, 22.0 }, new object[] { PlanRoomKind.Service, "Intensive care", 22.0, 32.0 } },
            new[] { new object[] { PlanRoomKind.Ward, "Ward A", 0.0, 9.0 }, new object[] { PlanRoomKind.Stair, "Stairs", 9.0, 11.0 }, new object[] { PlanRoomKind.Lift, "Lift", 11.0, 13.0 },
                    new object[] { PlanRoomKind.Ward, "Ward B", 13.0, 22.0 }, new object[] { PlanRoomKind.Ward, "Ward C", 22.0, 32.0 } }
        };
        static readonly object[][][] south =
        {
            new[] { new object[] { PlanRoomKind.Service, "Pharmacy", 0.0, 10.0 }, new object[] { PlanRoomKind.Lobby, "Reception", 10.0, 22.0 }, new object[] { PlanRoomKind.Service, "Cafeteria", 22.0, 32.0 } },
            new[] { new object[] { PlanRoomKind.Office, "Consulting room 3", 0.0, 8.0 }, new object[] { PlanRoomKind.Office, "Consulting room 4", 8.0, 16.0 }, new object[] { PlanRoomKind.Service, "Laboratory", 16.0, 24.0 },
                    new object[] { PlanRoomKind.Office, "Doctors' room", 24.0, 32.0 } },
            new[] { new object[] { PlanRoomKind.Ward, "Ward D", 0.0, 10.0 }, new object[] { PlanRoomKind.Service, "Nurses' station", 10.0, 22.0 }, new object[] { PlanRoomKind.Ward, "Ward E", 22.0, 32.0 } }
        };

        static BuildingPlan Make()
        {
            BuildingPlan p = new BuildingPlan();
            p.Name = "Hospital"; p.Floors = Floors; p.Width = W; p.Depth = D; p.FloorHeight = FloorHeight;
            for (int f = 0; f < Floors; f++)
            {
                int corr = p.AddRoom(f, PlanRoomKind.Hall, "Corridor", 0, CorrJ0, W, CorrJ1, -1);
                for (int row = 0; row < 2; row++)
                {
                    object[][] rooms = row == 0 ? north[f] : south[f];
                    foreach (object[] spec in rooms)
                    {
                        PlanRoomKind kind = (PlanRoomKind)spec[0]; string name = (string)spec[1]; double i0 = (double)spec[2], i1 = (double)spec[3];
                        int room = row == 0 ? p.AddRoom(f, kind, name, i0, 0, i1, CorrJ0, -1) : p.AddRoom(f, kind, name, i0, CorrJ1, i1, D, -1);
                        p.AddDoor(f, corr, room, (i0 + i1) / 2, row == 0 ? PlanFace.MinusJ : PlanFace.PlusJ);
                        PlanFace face = row == 0 ? PlanFace.MinusJ : PlanFace.PlusJ;
                        double span = i1 - i0;
                        if (kind == PlanRoomKind.Stair || kind == PlanRoomKind.Lift) p.AddWindow(f, room, face, (i0 + i1) / 2, 0.8, false);
                        else if (kind == PlanRoomKind.Lobby) { p.AddWindow(f, room, face, i0 + 2.0, 1.8, false); p.AddWindow(f, room, face, i1 - 2.0, 1.8, false); }
                        else
                        {
                            int n = Math.Max(1, (int)(span / 3.2));
                            for (int k = 0; k < n; k++) p.AddWindow(f, room, face, i0 + span * (k + 0.5) / n, Math.Min(1.4, span / n - 0.8), false);
                        }
                        if (i1 > W - 1e-6)                                                    // the east wall
                        {
                            if (row == 0) { p.AddWindow(f, room, PlanFace.PlusI, 1.6, 1.0, false); p.AddWindow(f, room, PlanFace.PlusI, 7.4, 1.0, false); }
                            else { p.AddWindow(f, room, PlanFace.PlusI, 14.4, 1.2, false); p.AddWindow(f, room, PlanFace.PlusI, 17.6, 1.2, false); }
                        }
                        if (i0 < 1e-6) p.AddWindow(f, room, PlanFace.MinusI, row == 0 ? 4.5 : 16.0, 1.4, false);
                    }
                }
            }
            // the way in, and the way for the ambulances
            for (int k = 0; k < p.Rooms.Count; k++)
            {
                PlanRoom r = p.Rooms[k];
                if (r.Floor == 0 && r.Name == "Reception") p.AddDoor(0, k, -1, FrontDoor, PlanFace.PlusJ);
                if (r.Floor == 0 && r.Name == "Emergency") p.AddDoor(0, k, -1, ErDoor, PlanFace.PlusI);
            }
            return p;
        }
    }

    /// <summary>
    /// What moves at the hospital, all of it a pure function of the seconds of the day: an ambulance that comes along the road, turns into the drive, stops at the emergency door and
    /// leaves round the other lane while the crew take somebody in; a taxi that brings somebody and later one that takes somebody home; and the rescue helicopter that lands on the pad,
    /// stands a while and flies off.
    /// </summary>
    static class HospitalShow
    {
        public const double Cycle = 600;                 // divides the 1800 seconds of the school bus of the museum, so that on the shared lane they never meet
        public const double Speed = 3.0, Walking = 0.9;
        public const double AmbulanceAt = 30, TaxiAt = 130;
        public const double LaneJ = 47.5, BayLaneI = 91.5, ExitLaneI = 93.3, StopJ = 21.0;
        public const double ErDoorI = 86.35, ErDoorJ = 18.5;
        public const double TaxiStopI = 71.6, KerbJ = 46.35;
        public const double FrontDoorI = 70.0, FrontDoorJ = 34.45;

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
        static double Ramp01(double u, double a, double b) { return Math.Max(0, Math.Min(1, (u - a) / (b - a))); }

        static double Length(double[][] pts)
        {
            double t = 0;
            for (int k = 1; k < pts.Length; k++) t += Math.Abs(pts[k][0] - pts[k - 1][0]) + Math.Abs(pts[k][1] - pts[k - 1][1]);
            return t;
        }

        // a point along a way made of straight pieces along i or j, the way the car faces there
        static void AlongRoad(double[][] pts, double dist, out double i, out double j, out int axis, out int dir)
        {
            i = pts[0][0]; j = pts[0][1]; axis = 0; dir = 1;
            double left = Math.Max(0, dist);
            for (int k = 1; k < pts.Length; k++)
            {
                double di = pts[k][0] - pts[k - 1][0], dj = pts[k][1] - pts[k - 1][1], len = Math.Abs(di) + Math.Abs(dj);
                axis = Math.Abs(di) > 1e-9 ? 0 : 1; dir = axis == 0 ? (di > 0 ? 1 : -1) : (dj > 0 ? 1 : -1);
                if (left <= len || k == pts.Length - 1)
                {
                    double f = len < 1e-9 ? 1 : Math.Min(1, left / len);
                    i = pts[k - 1][0] + di * f; j = pts[k - 1][1] + dj * f;
                    return;
                }
                left -= len;
            }
        }

        // ---------- the ambulance ----------

        static readonly double[][] ambIn = { new[] { 103.0, LaneJ }, new[] { BayLaneI, LaneJ }, new[] { BayLaneI, StopJ } };
        static readonly double[][] ambOut = { new[] { BayLaneI, StopJ }, new[] { BayLaneI, 17.5 }, new[] { ExitLaneI, 17.5 }, new[] { ExitLaneI, LaneJ }, new[] { -9.0, LaneJ } };
        public const double AmbulanceDwell = 36;

        public static double AmbulanceArrives { get { return Length(ambIn) / Speed; } }

        static int Round(double seconds) { return (int)Math.Floor(Mod(seconds, 86400) / Cycle); }

        /// <summary>Seconds since the ambulance of this cycle came in sight, or -1 when there is none (it comes in three rounds of four).</summary>
        public static double AmbulanceTime(double seconds)
        {
            if (Round(seconds) % 4 == 3) return -1;
            double u = Mod(seconds, Cycle) - AmbulanceAt;
            return u >= 0 && u < AmbulanceArrives + AmbulanceDwell + Length(ambOut) / Speed ? u : -1;
        }

        public static SiteCar Ambulance(double seconds)
        {
            SiteCar c = new SiteCar();
            c.Kind = 11; c.Style = 0;
            double u = AmbulanceTime(seconds);
            if (u < 0) return c;
            double arrive = AmbulanceArrives;
            c.Visible = true;
            if (u < arrive) AlongRoad(ambIn, u * Speed, out c.I, out c.J, out c.Axis, out c.Dir);
            else if (u < arrive + AmbulanceDwell) { c.I = BayLaneI; c.J = StopJ; c.Axis = 1; c.Dir = -1; }
            else AlongRoad(ambOut, (u - arrive - AmbulanceDwell) * Speed, out c.I, out c.J, out c.Axis, out c.Dir);
            if (c.I < -6 || c.I > 108) c.Visible = false;
            return c;
        }

        /// <summary>The blue lamps burn while the ambulance drives in and stands; they go out as it leaves.</summary>
        public static bool Flashing(double seconds) { double u = AmbulanceTime(seconds); return u >= 0 && u < AmbulanceArrives + AmbulanceDwell + 2; }

        // the way from the rear door of the ambulance to the emergency door
        static readonly double[][] crewWay = { new[] { BayLaneI, StopJ + 2.2 }, new[] { 88.7, StopJ + 2.2 }, new[] { 88.7, ErDoorJ }, new[] { ErDoorI + 0.15, ErDoorJ } };
        public static double CrewWalk { get { return Length(crewWay) / Walking; } }

        /// <summary>The crew: 0 and 1 are the paramedics, 2 is the patient they take in. The patient stays inside, the paramedics come out again and go back to the ambulance.</summary>
        public static Excursionist Crew(int k, double seconds)
        {
            Excursionist m = new Excursionist();
            m.Kind = k == 2 ? Casting.Patient : Casting.Paramedic; m.Style = 5400 + k * 17;
            double u = AmbulanceTime(seconds);
            if (u < 0) return m;
            double arrive = AmbulanceArrives, walk = CrewWalk, start = arrive + 1.5 + k * 0.8;
            double side = (k == 0 ? -0.45 : k == 1 ? 0.45 : 0);
            double back = arrive + 1.5 + walk + 9 + (k == 1 ? 1.0 : 0), backWalk = walk;
            double[][] way = ShiftWay(crewWay, 0, side);
            if (u >= start && u < start + walk) { m.Visible = true; m.At = AnnexShow.Along(way, (u - start) / walk); m.At.Moving = true; m.At.Walked = (u - start) * Walking; }
            else if (k < 2 && u >= back && u < back + backWalk && back + backWalk < arrive + AmbulanceDwell)
            {
                m.Visible = true; m.At = AnnexShow.Along(Reverse(way), (u - back) / backWalk); m.At.Moving = true; m.At.Walked = (u - back) * Walking + 20;
            }
            return m;
        }

        static double[][] ShiftWay(double[][] way, double di, double dj)
        {
            double[][] r = new double[way.Length][];
            for (int k = 0; k < way.Length; k++) r[k] = new[] { way[k][0] + di, way[k][1] + dj };
            return r;
        }

        static double[][] Reverse(double[][] way) { double[][] r = new double[way.Length][]; for (int k = 0; k < way.Length; k++) r[k] = way[way.Length - 1 - k]; return r; }

        // ---------- the taxis ----------

        public const double TaxiDwell = 20;
        static readonly double[][] taxiIn = { new[] { 103.0, LaneJ }, new[] { TaxiStopI, LaneJ } };
        static readonly double[][] taxiOut = { new[] { TaxiStopI, LaneJ }, new[] { -9.0, LaneJ } };
        static double TaxiArrives { get { return Length(taxiIn) / Speed; } }

        /// <summary>True in the rounds in which a taxi brings somebody (the others it comes to take somebody home).</summary>
        public static bool DropOff(double seconds) { return Round(seconds) % 2 == 0; }

        /// <summary>Seconds since the taxi of this cycle came in sight, or -1.</summary>
        public static double TaxiTime(double seconds)
        {
            double u = Mod(seconds, Cycle) - TaxiAt;
            return u >= 0 && u < TaxiArrives + TaxiDwell + Length(taxiOut) / Speed ? u : -1;
        }

        public static SiteCar Taxi(double seconds)
        {
            SiteCar c = new SiteCar(); c.Kind = 3; c.Style = DropOff(seconds) ? 1 : 6;
            double u = TaxiTime(seconds);
            if (u < 0) return c;
            c.Visible = true;
            double arrive = TaxiArrives;
            if (u < arrive) AlongRoad(taxiIn, u * Speed, out c.I, out c.J, out c.Axis, out c.Dir);
            else if (u < arrive + TaxiDwell) { c.I = TaxiStopI; c.J = LaneJ; c.Axis = 0; c.Dir = -1; }
            else AlongRoad(taxiOut, (u - arrive - TaxiDwell) * Speed, out c.I, out c.J, out c.Axis, out c.Dir);
            if (c.I < -6 || c.I > 108) c.Visible = false;
            return c;
        }

        static readonly double[][] frontWay = { new[] { TaxiStopI - 0.55, KerbJ }, new[] { TaxiStopI - 0.55, 38.2 }, new[] { FrontDoorI + 0.2, 36.4 }, new[] { FrontDoorI, FrontDoorJ } };
        public static double FrontWalk { get { return Length(frontWay) / Walking; } }

        /// <summary>The one who is brought (gets out and walks to the front door) or the one who is taken home (comes out of the door and gets in), by the round.</summary>
        public static Excursionist Passenger(double seconds)
        {
            Excursionist m = new Excursionist();
            bool arriving = DropOff(seconds);
            m.Kind = arriving ? Casting.Anybody : Casting.Patient; m.Style = arriving ? 5500 : 5510;
            double u = TaxiTime(seconds);
            if (u < 0) return m;
            double walk = FrontWalk, arrive = TaxiArrives;
            double start = arriving ? arrive + 1.0 : arrive + TaxiDwell - walk - 1.0;
            if (u >= start && u < start + walk)
            {
                m.Visible = true; m.At = AnnexShow.Along(arriving ? frontWay : Reverse(frontWay), (u - start) / walk); m.At.Moving = true; m.At.Walked = (u - start) * Walking;
            }
            return m;
        }

        // ---------- the helicopter ----------

        public const double HeliCycle = 1800, PadI = 90.0, PadJ = 8.0, Fly = 64;

        /// <summary>The rescue helicopter: it comes in from the east, lands, winds its rotor down, stands, winds it up and flies off.</summary>
        public static AnnexMover Heli(double seconds, out double rotor, out bool visible)
        {
            double u = Mod(seconds, HeliCycle) - 120;
            AnnexMover m = new AnnexMover();
            m.I = PadI; m.J = PadJ; m.Di = -1; m.Dj = 0;
            rotor = 0; visible = false;
            if (u < 0 || u > 112) return m;
            visible = true;
            if (u < 14) { double t = Smooth(u / 14); m.I = PadI + 24 * (1 - t); m.J = PadJ + 2 * (1 - t); m.Z = Fly * (1 - t); m.Moving = true; rotor = 1; }
            else if (u < 26) { rotor = 1 - Ramp01(u, 14, 26); }
            else if (u < 80) { rotor = 0; }
            else if (u < 92) { rotor = Ramp01(u, 80, 92); }
            else { double t = Smooth(Ramp01(u, 92, 112)); m.I = PadI + 30 * t; m.J = PadJ - 3 * t; m.Z = Fly * t; m.Moving = true; rotor = 1; m.Di = 1; m.Dj = -0.1; }
            return m;
        }
    }

    sealed partial class CivicSheet
    {
        public const double HospI0 = 54, HospJ0 = 14, HospI1 = 86, HospJ1 = 34;

        // ---------- the hospital (east half) ----------

        void HospitalSite()
        {
            Fill(52, 2, 94, 46, AnnexGround.Lawn); Fill(52, 50, 94, 94, AnnexGround.Lawn);
            // the main building and the two wings behind it
            AnnexThing main = Put(AnnexKind.Hospital, HospI0, HospJ0, HospI1, HospJ1, 150, 0, true); main.Enter = "hospital:0";
            Put(AnnexKind.Wing, 54, 3, 68, 12, 84, 0, true);
            Put(AnnexKind.Wing, 70, 3, 84, 12, 84, 1, true);
            Fill(54, 12, 86, 14, AnnexGround.Path);                                              // the path along the back between the wings and the main building
            Fill(68, 3, 70, 12, AnnexGround.Path);
            // the way in: an apron before the front door, a walk down to the street, the drive for taxis is the road itself
            Fill(62, 34, 78, 37, AnnexGround.Plaza); Fill(68, 37, 73, 46, AnnexGround.Plaza);
            Fill(52, 34, 62, 36, AnnexGround.Path); Fill(78, 34, 86, 36, AnnexGround.Path);
            // the emergency bay with its drive, and the pad of the helicopter
            Fill(86, 15, 94, 28, AnnexGround.Concrete);
            Fill(90, 28, 95, 47, AnnexGround.Asphalt);
            Put(AnnexKind.Canopy, 87.0, 16.0, 93.5, 27.0, 30, 0, false);
            Fill(86, 3, 94, 13, AnnexGround.Concrete);
            Put(AnnexKind.Helipad, 86, 3, 94, 13, 1, 0, false);
            // the car park: a multi-storey block with open sides, and a surface lot with its bays
            Put(AnnexKind.CarPark, 53, 37, 62, 45, 66, 0, true);
            Fill(78, 38, 89, 45, AnnexGround.Asphalt);
            double[][] bays = { new[] { 80.0, 39.5 }, new[] { 82.5, 39.5 }, new[] { 85.0, 39.5 }, new[] { 87.5, 39.5 }, new[] { 80.0, 43.5 }, new[] { 82.5, 43.5 }, new[] { 87.5, 43.5 } };
            for (int k = 0; k < bays.Length; k++) Put(AnnexKind.ParkedCar, bays[k][0] - 0.7, bays[k][1] - 1.1, bays[k][0] + 0.7, bays[k][1] + 1.1, 12, k, true);
            // the garden before the building: beds, benches, a fountain, lamps along the walk, trees
            Put(AnnexKind.Fountain, 64.0, 39.0, 66.0, 41.0, 36, 3, true);
            Put(AnnexKind.Fountain, 74.0, 39.0, 76.0, 41.0, 36, 3, true);
            foreach (double j in new[] { 38.0, 42.5 }) { Spot(AnnexKind.Lamp, 67.4, j, 0.4, 44, 0); Spot(AnnexKind.Lamp, 73.6, j, 0.4, 44, 0); }
            Spot(AnnexKind.Bench, 65.0, 44.4, 1.2, 14, 1); Spot(AnnexKind.Bench, 75.0, 44.4, 1.2, 14, 1);
            for (double i = 63.5; i < 67; i += 1.7) Spot(AnnexKind.FlowerBed, i, 37.9, 1.2, 8, (int)(i * 3));
            for (double i = 73.5; i < 76; i += 1.7) Spot(AnnexKind.FlowerBed, i, 37.9, 1.2, 8, (int)(i * 3) + 1);
            foreach (double i in new[] { 58.0, 66.0, 74.0, 82.0 }) Spot(AnnexKind.Lamp, i, 36.6, 0.4, 44, 0);
            Spot(AnnexKind.Bench, 60.0, 35.3, 1.2, 14, 0); Spot(AnnexKind.Bench, 80.0, 35.3, 1.2, 14, 0);
            Trees(53, 3, 53, 33, 4, 30, -1);
            Trees(54, 52, 93, 93, 6, 31, -1);
            Trees(63, 44.5, 80, 45, 4, 33, 0);
        }

        // the people of the hospital's grounds: visitors on the walk, staff between the buildings, a patient with a nurse in the garden
        void HospitalWalkers(List<AnnexWalker> l)
        {
            Walk(l, Way(69.0, 45.4, 69.0, 36.6), 3, 0.7, Casting.Anybody, 8101, 6, 22);
            Walk(l, Way(72.0, 36.6, 72.0, 45.4), 3, 0.7, Casting.Anybody, 8111, 6, 22);
            Walk(l, Way(60.0, 13.0, 82.0, 13.0), 2, 0.8, Casting.Doctor, 8201, 6, 22);
            Walk(l, Way(57.0, 13.0, 79.0, 13.0), 2, 0.7, Casting.Nurse, 8211, 6, 22);
            Walk(l, Way(63.0, 42.4, 67.0, 42.4), 1, 0.3, Casting.Patient, 8301, 8, 19);
            Walk(l, Way(63.0, 43.1, 67.0, 43.1), 1, 0.3, Casting.Nurse, 8311, 8, 19);
            Walk(l, Way(77.0, 36.6, 77.0, 44.0), 3, 0.6, Casting.Anybody, 8401, 7, 21);
            Walk(l, Way(89.3, 37.6, 79.0, 37.6), 2, 0.7, Casting.Anybody, 8501, 7, 21);
        }
    }
}
