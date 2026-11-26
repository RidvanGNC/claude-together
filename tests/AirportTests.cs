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
        CityMap.Use(0);
    }
}
