// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the airport: where its ground lies, how the runway, the taxiways and the apron connect, what it does to the lots, the junctions, the poles and the tunnels of the map. No drawing, no window.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class AirportTests
{
    static bool AirGround(Ground g) { return g == Ground.Grass || g == Ground.Runway || g == Ground.Taxiway || g == Ground.Apron || g == Ground.Plaza || g == Ground.Slab || g == Ground.Parking || g == Ground.Road; }

    public static void Run(Action<bool, string> Check)
    {
        // the ground of the compound: only ground that belongs there, a runway of the right size, the same on every map
        bool onlyAir = true, runwayOk = true, same = true; string why = "";
        foreach (int seed in new[] { 0, 3, 17 })
        {
            CityMap.Use(seed);
            int runway = 0, taxi = 0, apron = 0;
            for (int j = Airport.J0; j < Airport.J1; j++)
                for (int i = Airport.I0; i < Airport.I1; i++)
                {
                    Ground g = City.GroundAt(i, j);
                    if (!AirGround(g)) { onlyAir = false; why = "ground " + g + " at " + i + "," + j; }
                    if (g != Airport.GroundAt(i, j)) same = false;
                    if (g == Ground.Runway) runway++;
                    if (g == Ground.Taxiway) taxi++;
                    if (g == Ground.Apron) apron++;
                }
            if (runway != (Airport.RunwayI1 - Airport.RunwayI0 + 1) * (Airport.RunwayJ1 - Airport.RunwayJ0 + 1)) { runwayOk = false; why = "runway tiles " + runway; }
            if (taxi < 100 || apron < 200) { runwayOk = false; why = "taxiway " + taxi + " apron " + apron; }
        }
        Check(onlyAir && same, "airport: the compound holds only airport ground (grass, runway, taxiway, apron, plaza, slab, parking, the roads from the gates) and the map model is the same as the rules " + why);
        Check(runwayOk && Airport.RunwayI1 - Airport.RunwayI0 + 1 >= 45 && Airport.RunwayJ1 - Airport.RunwayJ0 + 1 >= 3, "airport: the runway is at least 45 tiles long and 3 wide " + why);

        // the airfield is connected: from an apron tile one can reach both ends of the runway over runway, taxiway and apron tiles
        CityMap.Use(0);
        HashSet<long> seen = new HashSet<long>();
        Queue<int[]> q = new Queue<int[]>();
        q.Enqueue(new[] { 20, Airport.ApronJ0 + 3 }); seen.Add(20L * 1000 + (Airport.ApronJ0 + 3 + 500));
        while (q.Count > 0)
        {
            int[] c = q.Dequeue();
            foreach (int[] d in new[] { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } })
            {
                int x = c[0] + d[0], y = c[1] + d[1];
                if (!Airport.Inside(x, y) || !Airport.IsAirfield(City.GroundAt(x, y))) continue;
                long key = x * 1000L + (y + 500);
                if (seen.Add(key)) q.Enqueue(new[] { x, y });
            }
        }
        bool westEnd = seen.Contains(Airport.RunwayI0 * 1000L + (Airport.RunwayJ0 + 500)), eastEnd = seen.Contains(Airport.RunwayI1 * 1000L + (Airport.RunwayJ1 + 500));
        bool exits = true;
        foreach (int e in Airport.ExitI)
            if (City.GroundAt(e, Airport.ConnectJ) != Ground.Taxiway || City.GroundAt(e, Airport.RunwayJ1) != Ground.Runway || City.GroundAt(e, Airport.TaxiJ0) != Ground.Taxiway) exits = false;
        Check(westEnd && eastEnd && exits, "airport: from the apron one reaches both ends of the runway, and every exit taxiway joins the runway to the parallel taxiway");

        // outside the compound the streets are what they were: the street along j at the river goes on to the north edge, the road along i just below the wall is still a road
        bool outsideOk = true;
        for (int i = 0; i < 50; i++) { Ground g = City.GroundAt(i, Forecourt.J1); if (g != Ground.Road && g != Ground.Walk && g != Ground.Tram) outsideOk = false; }
        for (int j = CityMap.JMin; j < Airport.J1; j++) { Ground g = City.GroundAt(54, j); if (g != Ground.Road && g != Ground.Walk) outsideOk = false; }
        Check(outsideOk, "airport: the road below the wall and the street at the river are still streets");

        // the lots: fourteen lots of the airport, none of them a wing, a site or the station
        int air = 0; bool lotsOk = true;
        for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
            for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++)
            {
                LotKind k = City.Lot(bi, bj).Kind;
                if (Airport.LotIn(bi, bj)) { air++; if (k != LotKind.Airport) lotsOk = false; }
                else if (k == LotKind.Airport || k == LotKind.Station) lotsOk = false;
            }
        Check(air == 21 && lotsOk, "airport: the airport has twenty-one lots, and nothing else of the map is an airport lot or the old station");

        // the map: no junctions, poles or tunnels in the compound, tunnels for the streets that still reach the edge
        bool mapOk = true;
        foreach (int seed in new[] { 0, 5, 9 })
        {
            CityMap.Use(seed);
            MapModel m = MapGenerator.Current;
            foreach (MapJunction jn in m.Junctions) { if (Airport.Inside(jn.I0, jn.J0)) mapOk = false; foreach (MapPole p in jn.Poles) if (Airport.Inside(p.I, p.J)) mapOk = false; }
            int northMouths = 0;
            foreach (TunnelMouth t in m.Terrain.Mouths) if (t.Edge == 0) { northMouths++; if (t.A0 < Airport.I1 && t.A1 > Airport.I0) mapOk = false; }
            if (northMouths != 4) mapOk = false;                                // the three streets west of the compound and the one at the river reach the north edge
            foreach (TunnelMouth t in m.Terrain.Mouths) if (t.Edge != 0 && t.A1 > Airport.J0 && t.A0 < Airport.J1) mapOk = false;
            if (MapValidator.Check(m).Count != 0) mapOk = false;
        }
        Check(mapOk, "airport: the map has no junctions, poles or tunnels in the compound, the streets beside it and at the river have their north tunnels, and the validator is content");

        // the things of the airport: the terminal, the tower, two hangars, jet bridges at the four stands, fuel tanks; nothing on the airfield, nothing overlapping, the fixed parts locked
        CityMap.Use(0);
        int terminals = 0, towers = 0, hangars = 0, bridges = 0, tanks = 0; bool thingsOk = true; string thingsWhy = "";
        List<CityBuilding> airB = new List<CityBuilding>();
        foreach (CityLot lot in City.AllLots())
        {
            if (lot.Kind != LotKind.Airport) continue;
            foreach (CityBuilding b in lot.Buildings)
            {
                airB.Add(b);
                if (b.Kind == 26) { terminals++; if (!EditGeom.Locked(b)) thingsOk = false; }
                if (b.Kind == 27) towers++;
                if (b.Kind == 28) hangars++;
                for (int y = (int)Math.Floor(b.J0); y < b.J0 + b.D; y++) for (int x = (int)Math.Floor(b.I0); x < b.I0 + b.W; x++)
                    if (Airport.IsAirfield(City.GroundAt(x, y)) || !Airport.Inside(x, y)) { thingsOk = false; thingsWhy += "building " + b.Kind + " on " + City.GroundAt(x, y) + " at " + x + "," + y + "; "; }
            }
            foreach (CityProp p in lot.Props)
            {
                if (p.Kind == 56) { bridges++; if (!EditGeom.Locked(p)) thingsOk = false; }
                if (p.Kind == 55) tanks++;
                if (p.Kind != 56 && p.Kind != 57 && Airport.IsAirfield(City.GroundAt((int)Math.Floor(p.I), (int)Math.Floor(p.J)))) { thingsOk = false; thingsWhy += "prop " + p.Kind + " on the airfield; "; }
            }
        }
        for (int a = 0; a < airB.Count; a++) for (int c = a + 1; c < airB.Count; c++)
            if (airB[a].I0 < airB[c].I0 + airB[c].W - 1e-6 && airB[c].I0 < airB[a].I0 + airB[a].W - 1e-6 && airB[a].J0 < airB[c].J0 + airB[c].D - 1e-6 && airB[c].J0 < airB[a].J0 + airB[a].D - 1e-6) { thingsOk = false; thingsWhy += "buildings overlap; "; }
        Check(terminals == 1 && towers == 1 && hangars == 2 && bridges == Airport.StandColumns.Length && tanks >= 4 && thingsOk, "airport: one terminal (locked), one tower, two hangars, a jet bridge (locked) at every stand and fuel tanks, none of them on the airfield or over another " + thingsWhy);
        AssetRegistry reg = AssetRegistry.Current;
        bool assetsOk = reg.ByLegacy("building", 26) != null && reg.ByLegacy("building", 27) != null && reg.ByLegacy("building", 28) != null && reg.Prop(54) != null && reg.Prop(55) != null && reg.Prop(56) != null && reg.Prop(57) != null;
        assetsOk = assetsOk && reg.ByLegacy("building", 27).Lights.Count == 1 && reg.ByLegacy("building", 26).Lights.Count >= 3 && reg.ByLegacy("ground", (int)Ground.Runway) != null && reg.ByLegacy("ground", (int)Ground.Apron) != null;
        Check(assetsOk, "airport: the terminal, the tower, the hangar, the windsock, the fuel tank, the jet bridge, the baggage train and the new kinds of ground are assets; the tower has its lamp and the terminal its pools of light");

        // editing: nothing may be put on the airfield, the terminal and the jet bridges cannot be moved or deleted, the tower and a hangar can be moved to free ground of the compound
        EditSession es = new EditSession();
        EditTemplate house = EditPalette.Items().First(delegate(EditTemplate t) { return t.Kind == EditKind.Building && t.Number == 0; });
        EditTemplate tree = EditPalette.Items().First(delegate(EditTemplate t) { return t.Kind == EditKind.Tree; });
        bool editOk = es.WhyNotPlace(house, 20, -52) != null && es.WhyNotPlace(house, 20, -48) != null && es.WhyNotPlace(house, 20, -44) != null && es.WhyNotPlace(tree, 20, -44) != null;
        CityBuilding term = airB.First(delegate(CityBuilding b) { return b.Kind == 26; }), tower = airB.First(delegate(CityBuilding b) { return b.Kind == 27; });
        editOk = editOk && es.Move(term, 12, -41) != null && es.Delete(term) != null && es.Rotate(term) != null;
        CityProp jb = null; foreach (CityLot lot in City.AllLots()) foreach (CityProp p in lot.Props) if (p.Kind == 56) jb = p;
        editOk = editOk && jb != null && es.Delete(jb) != null && es.Move(jb, 10, -41) != null;
        string tw = es.Move(tower, 46, -40);                                           // the tower may go to the car park side? (parking is not firm ground: refused) ...
        string tw2 = es.Move(tower, 34.5, -34);                                         // ... but the plaza beside the terminal is firm ground
        editOk = editOk && tw != null && tw2 == null && es.Undo();
        Check(editOk, "airport: nothing can be put on the runway, taxiway or apron; the terminal and the jet bridges are locked; the tower can be moved onto firm ground " + tw + "|" + tw2);

        // the aircraft: a schedule that repeats; runway and stands never wanted twice; nobody on the ground comes near another; smooth motion; parked exactly at the stands
        IList<AirTraffic.Flight> fl = AirTraffic.Flights;
        bool schedOk = fl.Count >= 5; string schedWhy = "";
        HashSet<int> usedStands = new HashSet<int>();
        foreach (AirTraffic.Flight f in fl) { usedStands.Add(f.Stand); if (f.Life >= AirTraffic.Period - 5) { schedOk = false; schedWhy += "flight " + f.Index + " lives " + f.Life + "; "; } }
        schedOk = schedOk && usedStands.Count == Airport.StandColumns.Length;
        int maxOnRunway = 0, overSeen = 0; double minGap = 99; string gapWhy = ""; bool jumps = false, ground = true, heading = true, zOk = true; string flowWhy = "";
        Dictionary<int, AircraftState> prev = new Dictionary<int, AircraftState>();
        bool parkedExact = false;
        for (double t = 0; t < AirTraffic.Period; t += 0.1)
        {
            List<AircraftState> now = AirTraffic.At(t);
            int onRunway = 0;
            foreach (AircraftState a in now)
            {
                if (a.Phase == AirPhase.Over) { overSeen++; if (a.Z < 150) zOk = false; continue; }
                if (a.I > -9 && a.I < 44 && Math.Abs(a.J - AirTraffic.RunwayJ) < 1.7 && a.Z < 45) onRunway++;
                if (a.Z < 0 || a.Z > 200) { zOk = false; flowWhy += "z " + a.Z + "; "; }
                if (a.OnGround && a.Phase != AirPhase.Approach)
                {
                    Ground g = City.GroundAt((int)Math.Floor(a.I), (int)Math.Floor(a.J));
                    if (!Airport.IsAirfield(g)) { ground = false; if (flowWhy.Length < 300) flowWhy += "aircraft on " + g + " at " + a.I + "," + a.J + " (" + a.Phase + "); "; }
                }
                if (a.Phase == AirPhase.Park) { parkedExact = Math.Abs(a.J - AirTraffic.StandJ) < 1e-6 && Math.Abs(a.I - (Airport.StandColumns[a.Stand] + 0.5)) < 1e-6 && Math.Abs(a.Heading - Math.PI / 2) < 1e-6; if (!parkedExact) flowWhy += "parked off the stand; "; }
                AircraftState p;
                if (prev.TryGetValue(a.Flight, out p) && p != null)
                {
                    double step = Math.Sqrt((a.I - p.I) * (a.I - p.I) + (a.J - p.J) * (a.J - p.J));
                    if (step > 0.8) { jumps = true; if (flowWhy.Length < 300) flowWhy += "jump " + step + " at " + t + " (" + a.Phase + "); "; }
                    double dh = Math.Abs(a.Heading - p.Heading); while (dh > Math.PI) dh = Math.Abs(dh - 2 * Math.PI);
                    if (dh > 0.3) { jumps = true; if (flowWhy.Length < 300) flowWhy += "turn " + dh + " at " + t + " (" + a.Phase + "); "; }
                    if (step > 0.02 && a.Phase != AirPhase.Pivot)                                    // the nose points the way it moves (the other way when pushed back)
                    {
                        double mv = Math.Atan2(a.J - p.J, a.I - p.I) + (a.Reverse ? Math.PI : 0), dd = Math.Abs(mv - a.Heading); while (dd > Math.PI) dd = Math.Abs(dd - 2 * Math.PI);
                        if (dd > 0.35) { heading = false; if (flowWhy.Length < 300) flowWhy += "heading " + dd + " at " + t + " (" + a.Phase + "); "; }
                    }
                }
                prev[a.Flight] = a;
            }
            maxOnRunway = Math.Max(maxOnRunway, onRunway);
            for (int x = 0; x < now.Count; x++) for (int y = x + 1; y < now.Count; y++)
                if (now[x].OnGround && now[y].OnGround && now[x].Phase != AirPhase.Over && now[y].Phase != AirPhase.Over)
                {
                    double gap = Math.Sqrt((now[x].I - now[y].I) * (now[x].I - now[y].I) + (now[x].J - now[y].J) * (now[x].J - now[y].J));
                    if (gap < minGap) { minGap = gap; gapWhy = " at " + Math.Round(t, 1) + " s: flights " + now[x].Flight + " (" + now[x].Phase + ") and " + now[y].Flight + " (" + now[y].Phase + ")"; }
                }
            // flights that are not there any more must not be remembered as moving
            HashSet<int> alive = new HashSet<int>(); foreach (AircraftState a in now) alive.Add(a.Flight);
            foreach (int k in prev.Keys.ToList()) if (!alive.Contains(k)) prev.Remove(k);
        }
        Check(schedOk, "airport: the schedule has six flights over four stands and none lasts as long as the period " + schedWhy);
        Check(maxOnRunway <= 1, "airport: never two aircraft on or low over the runway at once (at most " + maxOnRunway + ")");
        Check(minGap >= 3.4, "airport: aircraft on the ground never come nearer than " + Math.Round(minGap, 2) + " tiles to each other" + gapWhy);
        Check(!jumps && heading, "airport: every aircraft moves smoothly (no jumps, no sudden turns) and its nose points the way it goes (tail first when pushed back) " + flowWhy);
        Check(ground && zOk && parkedExact, "airport: aircraft on the ground keep to the runway, taxiways and apron, park exactly at their stands, fly at sensible heights, and overflights stay high " + flowWhy);
        // time is a function: the same at a moment and one period later, and overflights do pass
        bool periodic = true;
        foreach (double t in new[] { 3.3, 77.7, 155.5, 301.1 })
        {
            List<AircraftState> a1 = AirTraffic.At(t), a2 = AirTraffic.At(t + AirTraffic.Period);
            if (a1.Count != a2.Count) periodic = false;
            for (int k = 0; k < a1.Count && k < a2.Count; k++) if (Math.Abs(a1[k].I - a2[k].I) > 1e-6 || Math.Abs(a1[k].J - a2[k].J) > 1e-6 || Math.Abs(a1[k].Z - a2[k].Z) > 1e-6) periodic = false;
        }
        Check(periodic && overSeen > 100, "airport: the schedule repeats exactly every period, and aircraft cross the sky (" + overSeen + " samples of overflights)");

        // the lamps of the airfield and the lights of the aircraft
        bool lampsOk = true; int[] byKind = new int[6]; string lampWhy = "";
        foreach (Airport.Lamp lamp in Airport.Lamps())
        {
            byKind[lamp.Kind]++;
            Ground lg = City.GroundAt((int)Math.Floor(lamp.I), (int)Math.Floor(lamp.J));
            bool taxiKind = lamp.Kind == 4 || lamp.Kind == 5;
            if (!(taxiKind ? lg == Ground.Taxiway : lg == Ground.Runway)) { lampsOk = false; lampWhy += "lamp " + lamp.Kind + " on " + lg + " at " + lamp.I + "," + lamp.J + "; "; }
        }
        for (int k = 0; k < 6; k++) if (byKind[k] < 6) { lampsOk = false; lampWhy += "kind " + k + " has " + byKind[k] + "; "; }
        bool aircraftLights = reg.ByLegacy("aircraft", 0) != null && reg.ByLegacy("aircraft", 0).Lights.Count == 5 && reg.ByLegacy("aircraft", 1).Lights.Count == 5
            && reg.ByLegacy("aircraft", 0).Lights.Count(delegate(AssetLight l) { return l.Shape == LightShape.Cone; }) == 1 && AssetLights.AirfieldLamps.Length == 6;
        Check(lampsOk && aircraftLights, "airport: the runway and taxiway lamps stand on their own ground (white and green at the ends, red at the far end, blue and green on the taxiways), and the aircraft have wing lights, a strobe, a beacon and a landing light " + lampWhy);
        Front(Check);
        CityMap.Use(0);
    }

    /// <summary>The wall of the airport, its forecourt, and what drives and walks there.</summary>
    static void Front(Action<bool, string> Check)
    {
        bool wallOk = true; string wallWhy = ""; bool allLooks = true;
        HashSet<int> looks = new HashSet<int>();
        foreach (int seed in new[] { 0, 3, 8 })
        {
            CityMap.Use(seed);
            List<CityProp> southRun = new List<CityProp>(), eastRun = new List<CityProp>(), westRun = new List<CityProp>();
            foreach (CityLot l in City.AllLots()) foreach (CityProp p in l.Props) if (p.Kind >= CityMap.WallKind && p.Kind <= CityMap.PierKind) (Math.Floor(p.J) == Airport.WallJ ? southRun : (Math.Floor(p.I) == Airport.I0 ? westRun : eastRun)).Add(p);
            southRun.Sort(delegate(CityProp a, CityProp b) { return a.I.CompareTo(b.I); });
            eastRun.Sort(delegate(CityProp a, CityProp b) { return a.J.CompareTo(b.J); });
            westRun.Sort(delegate(CityProp a, CityProp b) { return a.J.CompareTo(b.J); });
            int plain = 0, art = 0, gates = 0;
            for (int run = 0; run < 3; run++)
            {
                bool alongJ = run > 0;
                double at = alongJ ? Airport.J0 : Airport.I0; bool lastArt = false;
                foreach (CityProp p in run == 0 ? southRun : (run == 1 ? eastRun : westRun))
                {
                    double len = p.Kind == CityMap.GateKind ? Forecourt.GateWidth : (p.Kind == CityMap.PierKind ? 1 : 2), mid = alongJ ? p.J : p.I;
                    if (!alongJ && Math.Abs(at - Forecourt.LobbyI0) < 1e-6) { at = Forecourt.LobbyI1; lastArt = false; }              // the lobby stands in the wall
                    if (Math.Abs(mid - len / 2 - at) > 1e-6 || (alongJ && (Math.Floor(p.I) != (run == 1 ? Airport.EastWallI : Airport.I0) || p.Seed % 2 != 1))) { wallOk = false; wallWhy = "gap or overlap at " + at + " (" + p.Kind + " at " + p.I + "," + p.J + ")"; }
                    at = mid + len / 2;
                    bool isArt = p.Kind >= CityMap.WallKind + 2 && p.Kind < CityMap.GateKind;
                    if (isArt) { art++; looks.Add(p.Kind); if (lastArt) { wallOk = false; wallWhy = "two pictures side by side at " + p.I + "," + p.J; } }
                    if (p.Kind == CityMap.WallKind || p.Kind == CityMap.WallKind + 1) plain++;
                    if (p.Kind == CityMap.GateKind) { gates++; bool before = false; foreach (CityLot l in City.AllLots()) foreach (CityBuilding b in l.Buildings) if (b.Kind == 28 && p.I > b.I0 && p.I < b.I0 + b.W) before = true; if (!before) { wallOk = false; wallWhy = "a gate with no hangar behind it"; } }
                    if (!EditGeom.Locked(p)) { wallOk = false; wallWhy = "a piece of the wall can be moved"; }
                    lastArt = isArt;
                }
                if (Math.Abs(at - (alongJ ? Airport.WallJ : Airport.I1)) > 1e-6) { wallOk = false; wallWhy = "the " + (run == 0 ? "south" : (run == 1 ? "east" : "west")) + " wall ends at " + at; }
            }
            CityBuilding lobby = null; foreach (CityLot l in City.AllLots()) foreach (CityBuilding b in l.Buildings) if (b.Kind == 29) lobby = b;
            if (lobby == null || Math.Abs(lobby.I0 - Forecourt.LobbyI0) > 1e-6 || Math.Abs(lobby.I0 + lobby.W - Forecourt.LobbyI1) > 1e-6 || Math.Abs(lobby.J0 + lobby.D - Airport.FaceJ) > 1e-6 || !EditGeom.Locked(lobby)) { wallOk = false; wallWhy = "the lobby does not fill its place in the wall"; }
            if (gates != 2 || plain <= art * 2 || art < 2) { wallOk = false; wallWhy = "gates " + gates + " plain " + plain + " pictures " + art; }
        }
        allLooks = looks.Count == 3;
        AssetRegistry reg = AssetRegistry.Current;
        for (int w = 0; w < 5; w++) { AssetDef d = reg.Prop(CityMap.WallKind + w); if (d == null || d.Name != "airport_wall" + (w + 1)) allLooks = false; }
        Check(wallOk && allLooks, "front: flat walls close the airport on the south, the east and the west, mostly blank (airport_wall1 to airport_wall5), pictures never side by side, a gate before each hangar, the main lobby standing in the south wall, all locked " + wallWhy);

        // the lobby is the biggest and highest hall of the airport, linked to the hall of the passengers
        CityMap.Use(0);
        CityBuilding hall = null, pass = null, link = null;
        foreach (CityLot l in City.AllLots()) foreach (CityBuilding b in l.Buildings) { if (b.Kind == 29) hall = b; if (b.Kind == 26) pass = b; if (b.Kind == 30) link = b; }
        bool lobbyOk = hall != null && pass != null && link != null && hall.W * hall.D >= 1.8 * pass.W * pass.D && hall.Floors * hall.FloorH > 2.5 * pass.Floors * pass.FloorH
            && Math.Abs(link.J0 - (pass.J0 + pass.D)) < 1e-6 && Math.Abs(link.J0 + link.D - hall.J0) < 1e-6 && link.I0 > hall.I0 && link.I0 + link.W < hall.I0 + hall.W;
        Check(lobbyOk && reg.ByLegacy("building", 29) != null && reg.ByLegacy("building", 29).Lights.Count >= 5, "front: the main lobby is far bigger and higher than the hall of the passengers and a connecting hall joins them");
        CityMap.Use(0);
        int air = 0; bool front = true; string frontWhy = "";
        for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++) if (City.Lot(bi, Forecourt.Bj).Kind == LotKind.Forecourt) air++;
        for (int j = Forecourt.J0; j < Forecourt.J1; j++) for (int i = Forecourt.I0; i < Forecourt.I1; i++) { Ground g = City.GroundAt(i, j); if (g == Ground.Water || (g == Ground.Road) != Forecourt.IsRoad(i, j)) { front = false; frontWhy = g + " at " + i + "," + j; } }
        double top = 99;
        for (int track = 0; track < 2; track++)
        {
            CarPath route = CityFlow.RoutePath(track);
            for (double s = 0; s < route.Total; s += 0.1)
            {
                double x, y, hx, hy; route.At(s, out x, out y, out hx, out hy); top = Math.Min(top, y);
                if (y < Forecourt.J1 - 1 && City.GroundAt((int)Math.Floor(x), (int)Math.Floor(y)) != Ground.Tram) { front = false; frontWhy = "track " + track + " off its bed at " + x.ToString("0.0") + "," + y.ToString("0.0"); }
            }
            double ex, ey, ux, uy; route.At(route.Total, out ex, out ey, out ux, out uy);
            bool buffered = false; foreach (CityLot l in City.AllLots()) foreach (CityProp p in l.Props) if (p.Kind == CityMap.BufferKind && Math.Abs(p.J - ey) < 0.01 && p.I > ex - 0.01 && p.I < ex + 0.6 && EditGeom.Locked(p)) buffered = true;
            if (!buffered || ux > -0.99) { front = false; frontWhy = "track " + track + " has no buffer stop at its end " + ex + "," + ey; }
        }
        // the two tracks never join
        double near = 99;
        for (double a = 0; a < CityFlow.RoutePath(0).Total; a += 0.25)
        {
            double x0, y0, h0, h1; CityFlow.RoutePath(0).At(a, out x0, out y0, out h0, out h1);
            if (x0 < -9) continue;
            for (double c = 0; c < CityFlow.RoutePath(1).Total; c += 0.25) { double x1, y1; CityFlow.RoutePath(1).At(c, out x1, out y1, out h0, out h1); near = Math.Min(near, Math.Sqrt((x0 - x1) * (x0 - x1) + (y0 - y1) * (y0 - y1))); }
        }
        int barriers = 0;
        foreach (CityLot l in City.AllLots()) foreach (CityProp p in l.Props)
        {
            if (p.Kind == CityMap.CheckpointKind) { barriers++; if (!EditGeom.Locked(p) || p.Seed % 2 != 0) front = false; }
            else if (p.Kind != 47 && p.Kind != CityMap.BufferKind && p.J < Forecourt.J1 && p.J > Forecourt.J0) { Ground g = City.GroundAt((int)Math.Floor(p.I), (int)Math.Floor(p.J)); if (g == Ground.Tram || g == Ground.Road) { front = false; frontWhy = "a thing on a track or a road " + p.Kind + " " + p.I + "," + p.J; } }
        }
        foreach (int r in Forecourt.HangarRoadI) for (int j = Airport.LandJ0; j < Forecourt.J1; j++) if (j != Airport.WallJ && City.GroundAt(r, j) != Ground.Road) { front = false; frontWhy = "the hangar road breaks at " + r + "," + j; }
        Check(air == 7 && front && top > Airport.FaceJ + 2 && near > 1.0 && barriers == 2, "front: one by seven lots of forecourt; two tracks that never join (" + near.ToString("0.0") + " tiles apart at the least), each ending at a buffer stop on its own bed; a road to each hangar gate with a police barrier (lowered) on it " + frontWhy);

        CityFlow f = new CityFlow(21);
        bool noCars = true, noWalkers = true, oneEach = true; string who = "";
        HashSet<int> north = new HashSet<int>(), south = new HashSet<int>(), busStops = new HashSet<int>(), waitTram = new HashSet<int>(), waitBus = new HashSet<int>(), boarded = new HashSet<int>(), arrived = new HashSet<int>(), southStreets = new HashSet<int>();
        HashSet<int> dropIn = new HashSet<int>(), dropStop = new HashSet<int>(), dropOut = new HashSet<int>(), dropped = new HashSet<int>(), tramStops = new HashSet<int>(), tramBack = new HashSet<int>();
        double dropClash = 99;
        for (int step = 0; step < 12000; step++)
        {
            f.Step(0.1);
            List<CityCar> loop = new List<CityCar>();
            foreach (CityCar c in f.Cars)
            {
                bool drop = c.Free && c.Mode >= 9 && c.Mode <= 13;
                if (drop) loop.Add(c);
                double halfI = c.Axis == 0 ? c.Len / 2 : c.Width / 2, halfJ = c.Axis == 1 ? c.Len / 2 : c.Width / 2;
                if (c.I >= Forecourt.I0 && c.I < Forecourt.I1 && c.J - halfJ < Forecourt.J1 - 0.05)                            // in the forecourt: only a car of the drop-off lane, on its road
                {
                    if (!drop || c.J < Forecourt.DropLaneJ - 0.55) { noCars = false; who = "car at " + c.I.ToString("0.0") + "," + c.J.ToString("0.0") + " mode " + c.Mode; }
                    else if (c.J < Forecourt.J1 - 1.2 && !Forecourt.IsRoad((int)Math.Floor(c.I), (int)Math.Floor(c.J))) { noCars = false; who = "car off the road at " + c.I.ToString("0.0") + "," + c.J.ToString("0.0") + " mode " + c.Mode; }
                }
                if (c.Free && c.Mode == 9) dropIn.Add(c.Id);
                if (c.Free && c.Mode == 10) { dropStop.Add(c.Id); if (Math.Abs(c.J - Forecourt.DropLaneJ) > 0.05) { noCars = false; who = "a car stops beside the lane"; } }
                if (!c.Free && dropStop.Contains(c.Id)) dropOut.Add(c.Id);
                if (c.Free && c.Mode == 7) north.Add(c.Id);
                if (c.Free && c.Mode == 8) south.Add(c.Id);
                if (!c.Free && c.Axis == 1 && c.Lane == 0 && CityFlow.EndsAtAirport(c.Road) && c.J < 0) southStreets.Add(c.Road);
                if (CityFlow.BusAtStop(c) && Math.Abs(c.I - Forecourt.BusStopI) < 0.4 && !c.Free && c.Road == Forecourt.RoadK) busStops.Add(c.Id);
            }
            for (int x = 0; x < loop.Count; x++) for (int y = x + 1; y < loop.Count; y++) dropClash = Math.Min(dropClash, Math.Max(Math.Abs(loop[x].I - loop[y].I), Math.Abs(loop[x].J - loop[y].J)));
            foreach (CityWalker w in f.Walkers) if (w.I >= Forecourt.I0 && w.I < Forecourt.I1 - 1 && w.J < Forecourt.J1 - 0.8) { noWalkers = false; who = "walker at " + w.I.ToString("0.0") + "," + w.J.ToString("0.0"); }
            int[] on = new int[2];
            foreach (Tram t in f.Trams)
            {
                on[t.Track]++;
                if (t.AtStop && t.Served == CityFlow.AirTram && Math.Abs(t.Cx - Forecourt.TramStopI) < 0.3 && Math.Abs(t.Cy - CityFlow.ForecourtTrack(t.Track)) < 0.05) tramStops.Add(t.Id);
                if (t.Out && t.Cy > 10) tramBack.Add(t.Id);
                if (t.Cx - CityFlow.TramLen / 2 < Forecourt.TrackEndI + 0.7 && t.Cy < Forecourt.J1) oneEach = false;          // it stops short of the buffers
            }
            if (on[0] > 1 || on[1] > 1) oneEach = false;
            foreach (Commuter q in f.Commuters)
            {
                if (q.Stop < CityFlow.AirTram) continue;
                if (q.Stop == CityFlow.AirDrop) dropped.Add(q.Id);
                if (q.Waiting) (q.Stop == CityFlow.AirTram ? waitTram : waitBus).Add(q.Id);
                else if (q.FadeOut) boarded.Add(q.Id);
                else if (q.Leaves) arrived.Add(q.Id);
                if (q.Y < Forecourt.DoorJ - 0.2) { noWalkers = false; who = "a traveller behind the doors"; }
            }
        }
        Check(noCars && noWalkers, "front: in twenty minutes no car comes into the forecourt but on the drop-off lane and its ways, and no passer-by walks into it " + who);
        Check(north.Count >= 20 && south.Count >= 10 && southStreets.Count >= 3, "front: the cars turn at the road in front of the airport (" + north.Count + " turn off, " + south.Count + " turn into the " + southStreets.Count + " streets)");
        Check(dropIn.Count >= 12 && dropStop.Count >= 12 && dropOut.Count >= 10 && dropped.Count >= 12 && dropClash > 0.6, "front: cars drive into the drop-off lane, stop at the kerb, let people out and drive back to the road, none into another (" + dropIn.Count + " in, " + dropStop.Count + " stopped, " + dropOut.Count + " back, " + dropped.Count + " people, nearest " + dropClash.ToString("0.00") + ")");
        Check(tramStops.Count >= 4 && tramBack.Count >= 4 && oneEach && busStops.Count >= 5 && waitTram.Count > 5 && waitBus.Count > 5 && boarded.Count > 5 && arrived.Count > 5,
            "front: trams stop short of the buffers and go back, one at a time on each track, buses stop too, and travellers come, wait, get in and get out (" + tramStops.Count + " trams, " + tramBack.Count + " back, " + busStops.Count + " buses, " + (waitTram.Count + waitBus.Count) + " waited, " + boarded.Count + " got in, " + arrived.Count + " got out)");
    }
}
