// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The city hospital: the plan, the grounds on the map, what moves outside (ambulance, taxis, helicopter, crew), the three floors inside and a day of its life.
static class HospitalTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Plan(Check);
        Map(Check);
        Show(Check);
        Rooms(Check);
        Day(Check);
    }

    static CivicSheet Sheet() { return (CivicSheet)AnnexSheets.Get("civic"); }

    static void Plan(Action<bool, string> Check)
    {
        BuildingPlan p = HospitalPlan.Plan;
        string v = p.Validate();
        Check(string.IsNullOrEmpty(v), "hospital: the plan is valid (" + v + ")");
        int wards = 0, lifts = 0, stairs = 0;
        foreach (PlanRoom r in p.Rooms) { if (r.Kind == PlanRoomKind.Ward) wards++; if (r.Kind == PlanRoomKind.Lift) lifts++; if (r.Kind == PlanRoomKind.Stair) stairs++; }
        Check(p.Floors == 3 && wards == 5 && lifts == 3 && stairs == 3, "hospital: three floors, five wards, a lift and a stair on each (" + wards + "/" + lifts + "/" + stairs + ")");
    }

    static void Map(Action<bool, string> Check)
    {
        CivicSheet sheet = Sheet();
        string bad = "", overlap = "";
        IList<AnnexThing> all = sheet.Things;
        int hospitals = 0, wings = 0, pads = 0, parks = 0, cars = 0; bool enter = true;
        for (int a = 0; a < all.Count; a++)
        {
            AnnexThing p = all[a];
            if (p.Kind == AnnexKind.Hospital) { hospitals++; if (p.Enter != "hospital:0") enter = false; }
            if (p.Kind == AnnexKind.Wing) wings++;
            if (p.Kind == AnnexKind.Helipad) pads++;
            if (p.Kind == AnnexKind.CarPark) parks++;
            if (p.Kind == AnnexKind.ParkedCar) cars++;
            if (p.Solid)
            {
                AnnexGround g = sheet.GroundAt((int)p.CentreI, (int)p.CentreJ);
                if (g == AnnexGround.Water || g == AnnexGround.Road) bad += " " + p.Kind + "@" + p.I0 + "," + p.J0;
            }
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing q = all[b];
                if (!p.Solid || !q.Solid) continue;
                if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        }
        Check(hospitals == 1 && enter && wings == 2 && pads == 1 && parks == 1 && cars >= 6, "hospital: one hospital that leads in, two wings, the pad, the car park, parked cars (" + cars + ")");
        Check(bad == "", "hospital: nothing stands on a road or the water" + bad);
        Check(overlap == "", "hospital: nothing solid stands in anything else" + overlap);
        // the ways: from the road up the walk to the front door and round to the emergency door
        string blocked = "";
        for (double j = 36.8; j < 46.0; j += 0.5) if (!sheet.CanStand(71.0, j)) blocked += " 71," + j;
        for (double j = 20.0; j < 46.0; j += 0.5) if (!sheet.CanStand(91.5, j)) blocked += " 91.5," + j;
        Check(blocked == "", "hospital: the walk to the front door and the drive to the emergency bay are free" + blocked);
    }

    static void Show(Action<bool, string> Check)
    {
        CivicSheet sheet = Sheet();
        // the ambulance: comes, stops, leaves, on roads only; no jumps
        int starts = 0; double stopped = 0; string jump = "", off = "";
        SiteCar last = new SiteCar(); bool had = false;
        for (double t = 0; t < 7200; t += 0.25)
        {
            SiteCar c = HospitalShow.Ambulance(t);
            if (!c.Visible) { had = false; continue; }
            if (!had && HospitalShow.AmbulanceTime(t) < 0.3) starts++;
            if (had && Math.Abs(c.I - last.I) + Math.Abs(c.J - last.J) > 1.2) jump += " @" + t;
            if (Math.Abs(c.I - HospitalShow.BayLaneI) < 0.01 && Math.Abs(c.J - HospitalShow.StopJ) < 0.01) stopped += 0.25;
            double mi = c.I, mj = c.J;
            bool road = sheet.OnRoad(mi < 0 ? 0 : mi, mj) || (mi > 85 && mi < 96 && mj > 15 && mj < 48);
            if (!road && off.Length < 60) off += " (" + mi.ToString("0.0") + "," + mj.ToString("0.0") + ")";
            last = c; had = true;
        }
        Check(starts >= 8 && stopped > 8 * 30 && jump == "" && off == "", "hospital: ambulances come in, stand at the emergency door and leave, on the road and the drive (" + starts + ")" + jump + off);
        // taxis and the people they bring or take
        int taxis = 0, drops = 0, pick = 0; string tj = "", tg = "";
        SiteCar tl = new SiteCar(); bool th = false;
        Excursionist pl = new Excursionist(); bool ph = false;
        for (double t = 0; t < 7200; t += 0.25)
        {
            SiteCar c = HospitalShow.Taxi(t);
            if (c.Visible) { if (!th && HospitalShow.TaxiTime(t) < 0.3) { taxis++; if (HospitalShow.DropOff(t)) drops++; else pick++; } if (th && Math.Abs(c.I - tl.I) + Math.Abs(c.J - tl.J) > 1.2) tj += " @" + t; tl = c; }
            th = c.Visible;
            Excursionist m = HospitalShow.Passenger(t);
            if (m.Visible)
            {
                if (!sheet.CanStand(m.At.I, m.At.J) && tg.Length < 60) tg += " (" + m.At.I.ToString("0.0") + "," + m.At.J.ToString("0.0") + ")";
                if (ph && Math.Abs(m.At.I - pl.At.I) + Math.Abs(m.At.J - pl.At.J) > 0.5) tj += " p@" + t;
            }
            pl = m; ph = m.Visible;
        }
        Check(taxis >= 10 && drops >= 4 && pick >= 4 && tj == "" && tg == "", "hospital: taxis bring and fetch people who walk the way to the front door (" + taxis + ")" + tj + tg);
        // the crew
        int crewSeen = 0; string cj = "", cg = "";
        Excursionist[] cl = new Excursionist[3]; bool[] ch = new bool[3];
        for (double t = 0; t < 3600; t += 0.25)
            for (int k = 0; k < 3; k++)
            {
                Excursionist m = HospitalShow.Crew(k, t);
                if (m.Visible)
                {
                    crewSeen++;
                    if (!sheet.CanStand(m.At.I, m.At.J) && cg.Length < 60) cg += " (" + m.At.I.ToString("0.0") + "," + m.At.J.ToString("0.0") + ")";
                    if (ch[k] && Math.Abs(m.At.I - cl[k].At.I) + Math.Abs(m.At.J - cl[k].At.J) > 0.5) cj += " " + k + "@" + t;
                }
                cl[k] = m; ch[k] = m.Visible;
            }
        Check(crewSeen > 800 && cj == "" && cg == "", "hospital: the crew walk from the ambulance to the emergency door without a jump (" + crewSeen + ")" + cj + cg);
        // no two cars on the road meet: the ambulance, the taxi, the school bus and the cars of the road
        string hit = "";
        for (double t = 0; t < 86400; t += 0.5)
        {
            List<SiteCar> cars = new List<SiteCar>();
            cars.Add(HospitalShow.Ambulance(t)); cars.Add(HospitalShow.Taxi(t)); cars.Add(CivicShow.Bus(t));
            for (int k = 0; k < CivicShow.RoadCars; k++) cars.Add(CivicShow.RoadCar(k, t));
            for (int a = 0; a < cars.Count; a++)
            {
                if (!cars[a].Visible) continue;
                for (int b = a + 1; b < cars.Count; b++)
                {
                    if (!cars[b].Visible) continue;
                    double len = (a == 2 || b == 2 ? 9 : 7);
                    if (Math.Abs(cars[a].J - cars[b].J) < 0.7 && Math.Abs(cars[a].I - cars[b].I) < len && hit.Length < 100) hit += " " + a + "/" + b + "@" + t;
                }
            }
        }
        Check(hit == "", "hospital: the cars of the road never touch one another" + hit);
        // the helicopter
        int landed = 0; double standing = 0; bool rotorStops = false, rotorNever = true; string hj = "";
        double lastI = 0, lastJ = 0, lastZ = 0; bool hv = false;
        for (double t = 0; t < 3600; t += 0.25)
        {
            double rotor; bool vis;
            AnnexMover m = HospitalShow.Heli(t, out rotor, out vis);
            if (vis)
            {
                if (hv && Math.Abs(m.I - lastI) + Math.Abs(m.J - lastJ) + Math.Abs(m.Z - lastZ) > 4.0) hj += " @" + t;
                if (m.Z < 0.01 && rotor < 0.01) { standing += 0.25; rotorStops = true; }
                if (m.Z > 0.5 && rotor < 0.9) rotorNever = false;
            }
            else if (hv) landed++;
            lastI = m.I; lastJ = m.J; lastZ = m.Z; hv = vis;
        }
        Check(landed >= 2 && standing > 60 && rotorStops && rotorNever && hj == "", "hospital: the helicopter lands, the rotor stops, it stands and flies off (" + landed + ")" + hj);
            }

    static void Rooms(Action<bool, string> Check)
    {
        for (int f = 0; f < HospitalPlan.Floors; f++)
        {
            Interior r = HospitalInterior.Make(f);
            double fi = f == 0 ? r.InI : HospitalInterior.LiftDoorI, fj = f == 0 ? r.InJ : HospitalInterior.LiftDoorJ;
            string noWay = "", overlap = "";
            if (!r.Walkable(fi, fj)) noWay += " start";
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(fi, fj, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind;
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing q = r.Things[b];
                    if (p.Solid && q.Solid && !(p.Kind == HospitalThing.Partition && q.Kind == HospitalThing.Partition) && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
                }
            }
            Check(noWay == "", "hospital: floor " + f + ": one can walk to every place" + noWay);
            Check(overlap == "", "hospital: floor " + f + ": nothing stands in anything else or outside" + overlap);
            int windows = 0; foreach (WallThing w in r.Walls) if (w.Kind == HospitalThing.Window) windows++;
            Check(windows >= 6, "hospital: floor " + f + " has windows (" + windows + ")");
            int portals = 0; foreach (RoomThing t in r.Things) if (t.Kind == HospitalThing.Lift || t.Kind == HospitalThing.Stairs) portals++;
            Check(portals == 2, "hospital: floor " + f + " has a lift and a stair that lead to other floors (" + portals + ")");
            bool leads = r.Portals.Count >= 2;
            foreach (RoomPortal pt in r.Portals) if (pt.Door ? false : (pt.To != InteriorKind.Hospital || pt.Variant == f || pt.Variant < 0 || pt.Variant >= HospitalPlan.Floors)) leads = false;
            Check(leads, "hospital: floor " + f + ": the lift and the stair lead to another floor of the hospital");
        }
        Interior g = HospitalInterior.Make(0), one = HospitalInterior.Make(1), two = HospitalInterior.Make(2);
        Check(g.SpotsOf("reg").Count >= 2 && g.SpotsOf("wait").Count >= 8 && g.SpotsOf("pharm").Count >= 2 && g.SpotsOf("erbed").Count >= 3 && g.SpotsOf("scan").Count >= 1 && g.SpotsOf("eat").Count >= 6, "hospital: the ground floor has reception, waiting room, pharmacy, emergency beds, scanner and canteen (" + g.SpotsOf("reg").Count + "/" + g.SpotsOf("wait").Count + "/" + g.SpotsOf("pharm").Count + "/" + g.SpotsOf("erbed").Count + "/" + g.SpotsOf("scan").Count + "/" + g.SpotsOf("eat").Count + ")");
        Check(one.SpotsOf("exam").Count >= 4 && one.SpotsOf("table").Count >= 1 && one.SpotsOf("icu").Count >= 3 && one.SpotsOf("surgeon").Count >= 2, "hospital: the first floor has consulting rooms, the theatre table and intensive care");
        Check(two.SpotsOf("ward").Count >= 8 && two.SpotsOf("nurses").Count >= 2 && two.SpotsOf("visit").Count >= 4, "hospital: the second floor has wards, the nurses' station and places for visitors");
        bool lie = true; foreach (RoomSpot s in g.SpotsOf("erbed")) if (s.Sit) lie = false;
        Check(lie, "hospital: beds are not seats");
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.Hospital) known++;
        Check(known >= 20, "hospital: the furnishings are in the catalogue (" + known + ")");
    }

    static int Count(HospitalBuilding b, int role)
    {
        int n = 0;
        foreach (HospitalFloor f in b.Floors) n += f.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count;
        return n;
    }

    static void Day(Action<bool, string> Check)
    {
        HospitalBuilding b = new HospitalBuilding(5);
        int nightLooks = 0, nightStaff = 0, noonLooks = 0, noonDoctors = 0, noonNurses = 0, maxVisitors = 0; string walk = "";
        int seen = 0, lying = 0, surgeonsOn = 0, paramedics = 0;
        for (double t = 0; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            b.Step(0.5, hour);
            if (hour >= 12 && hour < 12.3) { noonLooks++; if (Count(b, HospitalFloor.Doctor) >= 3) noonDoctors++; if (Count(b, HospitalFloor.Nurse) >= 4) noonNurses++; if (Count(b, HospitalFloor.Surgeon) >= 2) surgeonsOn++; }
            if (hour >= 1 && hour < 4) { nightLooks++; if (Count(b, HospitalFloor.Clerk) + Count(b, HospitalFloor.Pharmacist) + Count(b, HospitalFloor.Barista) == 0) nightStaff++; }
            maxVisitors = Math.Max(maxVisitors, b.Visitors);
            paramedics = Math.Max(paramedics, Count(b, HospitalFloor.Paramedic));
            foreach (HospitalFloor f in b.Floors)
                foreach (RoomPerson p in f.People)
                {
                    seen++;
                    if (HospitalFloor.Lying(p)) lying++;
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !f.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2 && walk.Length < 100) walk += " f" + f.Level + "(" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
                }
        }
        Check(noonLooks > 0 && noonDoctors > noonLooks * 0.9 && noonNurses > noonLooks * 0.9, "hospital: at noon doctors and nurses are on duty (" + noonDoctors + "/" + noonLooks + ")");
        Check(nightStaff == nightLooks, "hospital: in the small hours the clerks, the pharmacy and the café are shut");
        Check(b.Registered > 40 && b.Examined > 10 && b.Scanned > 5 && b.Visits > 8 && b.Medicine > 8 && b.Meals > 4, "hospital: patients register (" + b.Registered + "), see a doctor (" + b.Examined + "), are scanned (" + b.Scanned + "), get medicine (" + b.Medicine + "); visitors visit (" + b.Visits + ")");
        Check(b.Ambulances >= 8 && paramedics >= 2, "hospital: ambulances bring people with a crew of two (" + b.Ambulances + ")");
        Check(b.Lifted >= 10, "hospital: people ride the lift between floors (" + b.Lifted + ")");
        Check(lying > 500 && maxVisitors >= 8, "hospital: some lie in beds (" + lying + ") and the halls fill (" + maxVisitors + ")");
        Check(walk == "" && seen > 20000, "hospital: nobody walks through a thing" + walk);
        // looked at at noon the building is not empty
        HospitalBuilding mid = new HospitalBuilding(6);
        for (double t = 0; t < 90; t += 0.5) mid.Step(0.5, 12.0 - 90.0 / 3600 + t / 3600.0);
        Check(Count(mid, HospitalFloor.Doctor) >= 2 && Count(mid, HospitalFloor.Nurse) >= 3, "hospital: warmed up for noon, the staff is in place");
    }
}
