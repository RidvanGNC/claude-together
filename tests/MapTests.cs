// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the map model: the ground and the junctions with their poles, for many maps. No drawing, no window.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class MapTests
{
    public static void Run(Action<bool, string> Check)
    {
        // the model reads like the rules: every tile of the model equals the ground the rules give
        bool same = true; string firstDiff = "";
        int seedsChecked = 0;
        int[] seeds = Enumerable.Range(0, 40).Select(delegate(int k) { return k * 7 + 1; }).ToArray();
        long digest0 = 0;
        bool deterministic = true, valid = true; string firstBad = "";
        int poles = 0, junctions = 0, signals = 0;
        foreach (int seed in seeds)
        {
            CityMap.Use(seed);
            MapModel m = MapGenerator.Current;
            for (int j = m.J0; j < m.J1 && same; j++)
                for (int i = m.I0; i < m.I1; i++)
                    if (m.At(i, j) != City.GroundAtRaw(i, j)) { same = false; firstDiff = "seed " + seed + " at " + i + "," + j; break; }
            List<string> bad = MapValidator.Check(m);
            if (bad.Count > 0) { valid = false; if (firstBad.Length == 0) firstBad = "seed " + seed + ": " + bad[0]; }
            foreach (MapJunction jn in m.Junctions) { junctions++; if (jn.Signal) signals++; poles += jn.Poles.Count; }
            long d = m.Digest();
            MapGenerator.Reset();
            CityMap.Use(seed + 1); CityMap.Use(seed);                     // another map and back: the same model again
            if (MapGenerator.Current.Digest() != d) deterministic = false;
            if (seed == seeds[0]) digest0 = d;
            seedsChecked++;
        }
        CityMap.Use(0);
        Check(same, "map: every tile of the model equals the ground the rules give, for " + seedsChecked + " maps " + firstDiff);
        Check(valid, "map: the model of every map meets the rules (poles on ground they can stand on and inside the map, junctions on the road, no overlaps) " + firstBad);
        Check(deterministic && digest0 != 0, "map: the same seed always gives the same model");
        Check(junctions > seeds.Length * 50 && poles > signals, "map: there are junctions (" + junctions + ") and poles (" + poles + ") for the " + signals + " that wait for a light");

        // the old fault: poles were put at corners outside the map (on the mountain). Now none stands outside, and the corner junctions still have their other pole
        bool inside = true, cornerOk = true;
        CityMap.Use(0);
        MapModel m0 = MapGenerator.Current;
        foreach (MapJunction jn in m0.Junctions)
        {
            foreach (MapPole p in jn.Poles) if (p.I < CityMap.IMin || p.I > CityMap.IMax || p.J < CityMap.JMin || p.J > CityMap.JMax) inside = false;
            if (jn.M == CityMap.MinKI && jn.K == CityMap.MinKJ && jn.Poles.Count != 1) cornerOk = false;
        }
        Check(inside && cornerOk, "map: no light pole stands outside the map; the junction at the corner of the map keeps its inner pole only");

        // the validator catches what it should
        MapModel broken = MapGenerator.Build();
        MapJunction victim = broken.Junctions.First(delegate(MapJunction x) { return x.Signal && x.Poles.Count > 0; });
        victim.Poles.Add(new MapPole { I = CityMap.IMin - 0.3, J = victim.J0 });
        List<string> found = MapValidator.Check(broken);
        MapModel broken2 = MapGenerator.Build();
        MapJunction v2 = broken2.Junctions.First(delegate(MapJunction x) { return x.Signal; });
        broken2.Set((int)Math.Floor(v2.I0), (int)Math.Floor(v2.J0), Ground.Water);
        MapModel broken3 = MapGenerator.Build();
        MapJunction a3 = broken3.Junctions[10]; MapJunction b3 = broken3.Junctions[11];
        b3.I0 = a3.I0; b3.I1 = a3.I1; b3.J0 = a3.J0; b3.J1 = a3.J1;
        MapModel broken4 = MapGenerator.Build();
        MapJunction v4 = broken4.Junctions.First(delegate(MapJunction x) { return x.Signal && x.Poles.Count > 0 && x.I0 > CityMap.IMin + 5 && x.J0 > CityMap.JMin + 5 && x.I1 < CityMap.IMax - 5 && x.J1 < CityMap.JMax - 5; });
        v4.Poles.Clear();
        Check(found.Count > 0 && MapValidator.Check(broken2).Count > 0 && MapValidator.Check(broken3).Count > 0 && MapValidator.Check(broken4).Count > 0, "map: the validator refuses a pole outside the map, a junction on water, junctions that overlap, and a junction without its pole");
        MapGenerator.Reset();
    }
}
