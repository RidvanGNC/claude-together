// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the airport: where its ground lies, how the runway, the taxiways and the apron connect, what it does to the lots, the junctions, the poles and the tunnels of the map. No drawing, no window.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class AirportTests
{
    static bool AirGround(Ground g) { return g == Ground.Grass || g == Ground.Runway || g == Ground.Taxiway || g == Ground.Apron || g == Ground.Plaza || g == Ground.Slab || g == Ground.Parking; }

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
        Check(onlyAir && same, "airport: the compound holds only airport ground (grass, runway, taxiway, apron, plaza, slab, parking) and the map model is the same as the rules " + why);
        Check(runwayOk && Airport.RunwayI1 - Airport.RunwayI0 + 1 >= 45 && Airport.RunwayJ1 - Airport.RunwayJ0 + 1 >= 3, "airport: the runway is at least 45 tiles long and 3 wide " + why);

        // the airfield is connected: from an apron tile one can reach both ends of the runway over runway, taxiway and apron tiles
        CityMap.Use(0);
        HashSet<long> seen = new HashSet<long>();
        Queue<int[]> q = new Queue<int[]>();
        q.Enqueue(new[] { 20, -26 }); seen.Add(20L * 1000 + (-26 + 500));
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
            if (City.GroundAt(e, Airport.ConnectJ) != Ground.Taxiway || City.GroundAt(e, -33) != Ground.Runway || City.GroundAt(e, -31) != Ground.Taxiway) exits = false;
        Check(westEnd && eastEnd && exits, "airport: from the apron one reaches both ends of the runway, and every exit taxiway joins the runway to the parallel taxiway");

        // outside the compound the streets are what they were: the street along j at the river goes on to the north edge, the road along i just below the wall is still a road
        bool outsideOk = true;
        for (int i = 0; i < 50; i++) { Ground g = City.GroundAt(i, -18); if (g != Ground.Road && g != Ground.Walk && g != Ground.Tram) outsideOk = false; }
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
        Check(air == 14 && lotsOk, "airport: the airport has fourteen lots, and nothing else of the map is an airport lot or the old station");

        // the map: no junctions, poles or tunnels in the compound, tunnels for the streets that still reach the edge
        bool mapOk = true;
        foreach (int seed in new[] { 0, 5, 9 })
        {
            CityMap.Use(seed);
            MapModel m = MapGenerator.Current;
            foreach (MapJunction jn in m.Junctions) { if (Airport.Inside(jn.I0, jn.J0)) mapOk = false; foreach (MapPole p in jn.Poles) if (Airport.Inside(p.I, p.J)) mapOk = false; }
            int northMouths = 0;
            foreach (TunnelMouth t in m.Terrain.Mouths) if (t.Edge == 0) { northMouths++; if (t.A0 < Airport.I1 && t.A1 > Airport.I0) mapOk = false; }
            if (northMouths != 1) mapOk = false;                                // only the street at the river reaches the north edge now
            foreach (TunnelMouth t in m.Terrain.Mouths) if (t.Edge != 0 && t.A1 > Airport.J0 && t.A0 < Airport.J1) mapOk = false;
            if (MapValidator.Check(m).Count != 0) mapOk = false;
        }
        Check(mapOk, "airport: the map has no junctions, poles or tunnels in the compound, only the street at the river still has a north tunnel, and the validator is content");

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
        bool editOk = es.WhyNotPlace(house, 20, -34) != null && es.WhyNotPlace(house, 20, -30) != null && es.WhyNotPlace(house, 20, -26) != null && es.WhyNotPlace(tree, 20, -26) != null;
        CityBuilding term = airB.First(delegate(CityBuilding b) { return b.Kind == 26; }), tower = airB.First(delegate(CityBuilding b) { return b.Kind == 27; });
        editOk = editOk && es.Move(term, 12, -23) != null && es.Delete(term) != null && es.Rotate(term) != null;
        CityLot bl = City.Lot(2, -3); CityProp jb = null; foreach (CityLot lot in City.AllLots()) foreach (CityProp p in lot.Props) if (p.Kind == 56) jb = p;
        editOk = editOk && jb != null && es.Delete(jb) != null && es.Move(jb, 10, -23) != null;
        string tw = es.Move(tower, 46, -22);                                           // the tower may go to the car park side? (parking is not firm ground: refused) ...
        string tw2 = es.Move(tower, 6.5, -22);                                         // ... but the plaza beside the terminal is firm ground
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
        CityMap.Use(0);
    }
}
