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
            if (Airport.Inside(jn.I0, jn.J0)) cornerOk = false;                      // the airport has no junctions and no poles
            foreach (MapPole p in jn.Poles) if (Airport.Inside(p.I, p.J)) cornerOk = false;
        }
        Check(inside && cornerOk, "map: no light pole stands outside the map; the airport has no junctions and no poles");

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

        // the land outside the map: one height field, continuous, a cliff of the same height along the edge, mountains behind it, sinking into the sea in the south, a tunnel for every street
        Random rng = new Random(9);
        bool terrainOk = true, cliffOk = true, noHole = true, smoothOk = true, deterministicT = true; string terrainWhy = "";
        foreach (int seed in new[] { 0, 5, 19 })
        {
            CityMap.Use(seed);
            TerrainModel t = MapGenerator.Current.Terrain, t2 = TerrainModel.Build(seed);
            for (int k = 0; k < t.Data.Length; k += 97) if (t.Data[k] != t2.Data[k]) deterministicT = false;
            // the cliff: the first pixel outside the map at the north and west edges, where the land is not sinking
            for (int k = 0; k < 300; k++)
            {
                double a = CityMap.IMin * 24 + rng.NextDouble() * (CityMap.IMax - 10 - CityMap.IMin) * 24;           // (towards the east the land is kept lower)
                double hN = t.Height(a, CityMap.JMin * 24 - 1);
                if (hN < 28 || hN > 41) { cliffOk = false; terrainWhy = "north cliff " + hN + " at " + a; }
                double b = CityMap.JMin * 24 + rng.NextDouble() * (CityMap.PavJ - CityMap.JMin - 3) * 24;
                double hW = t.Height(CityMap.IMin * 24 - 1, b);
                if (hW < 28 || hW > 41) { cliffOk = false; terrainWhy = "west cliff " + hW + " at " + b; }
                if (t.Height(a, CityMap.JMin * 24 + 5) >= 0) { cliffOk = false; terrainWhy = "land inside the map"; }
            }
            // land everywhere behind the cliff (north and west, beside the streets and between them), and no sudden jumps between neighbouring pixels
            for (int k = 0; k < 4000; k++)
            {
                double d = 0.3 + rng.NextDouble() * (TerrainModel.Ring - 2);
                bool north = rng.Next(2) == 0;
                double i = north ? CityMap.IMin + rng.NextDouble() * (CityMap.IMax - CityMap.IMin) : CityMap.IMin - d, j = north ? CityMap.JMin - d : CityMap.JMin + rng.NextDouble() * (CityMap.PavJ - CityMap.JMin - 3);
                double iw = i * 24, jw = j * 24, h = t.Height(iw, jw);
                if (h < 0) { noHole = false; terrainWhy = "hole at " + i + "," + j; continue; }
                double r1 = t.Height(iw + 1, jw), r2 = t.Height(iw, jw + 1);
                if (r1 >= 0 && Math.Abs(r1 - h) > 9 && d > 0.5) { smoothOk = false; terrainWhy = "jump " + h + " to " + r1 + " at " + i + "," + j; }
                if (r2 >= 0 && Math.Abs(r2 - h) > 9 && d > 0.5) { smoothOk = false; terrainWhy = "jump " + h + " to " + r2 + " at " + i + "," + j; }
            }
        }
        Check(deterministicT, "terrain: the same seed gives the same land");
        Check(cliffOk, "terrain: a cliff of the same height stands along the north and west edges of the map and the map itself is no land " + terrainWhy);
        Check(noHole && smoothOk, "terrain: there is land everywhere behind the cliff, and its height has no jumps from pixel to pixel " + terrainWhy);

        CityMap.Use(0);
        TerrainModel t0 = MapGenerator.Current.Terrain;
        double high = 0;
        for (int k = 0; k < 3000; k++) { double hh = t0.Height((CityMap.IMin - 3 - rng.NextDouble() * 20) * 24, (CityMap.JMin + rng.NextDouble() * 80) * 24); if (hh > high) high = hh; }
        bool seaOk = t0.Height((CityMap.IMin - 4) * 24, (CityMap.ShoreJ + 3) * 24) < 0 && t0.Height((CityMap.IMax + 6) * 24, (CityMap.ShoreJ + 3) * 24) < 0 && TerrainModel.Land(CityMap.PavJ) > 0.99 && TerrainModel.Land(CityMap.ShoreJ) < 0.01;
        for (double j = CityMap.PavJ; j < CityMap.ShoreJ; j += 0.5) if (TerrainModel.Land(j + 0.5) > TerrainModel.Land(j) + 1e-9) seaOk = false;
        Check(high > 90 && seaOk, "terrain: mountains rise behind the cliff (up to " + Math.Round(high) + " px) and the land sinks into the sea at the shore (no cut)");

        int expected = 0;
        for (int m = CityMap.MinKI; m <= CityMap.BiMax; m++) if (!(m * 9 >= Airport.I0 && m * 9 < Airport.I1)) expected++;
        for (int k = CityMap.MinKJ; k <= CityMap.CoastK; k++) if (!(k * 9 < Forecourt.J1)) expected += 2;
        bool mouthsOk = t0.Mouths.Count == expected;
        foreach (TunnelMouth a in t0.Mouths)
        {
            double lo = a.Edge == 0 ? CityMap.IMin : CityMap.JMin, hi = a.Edge == 0 ? CityMap.IMax : CityMap.JMax;
            if (a.A0 < lo || a.A1 > hi || a.A1 <= a.A0 || (a.Kind != 1 && a.Kind != 2)) mouthsOk = false;
            foreach (TunnelMouth b in t0.Mouths) if (a != b && a.Edge == b.Edge && a.A0 < b.A1 && b.A0 < a.A1) mouthsOk = false;
        }
        Check(mouthsOk, "terrain: every street that reaches the edge of the map has its tunnel (" + t0.Mouths.Count + " of " + expected + "), inside the edge, none over another");
        bool lowOk = true; int eastMouths = 0;
        foreach (TunnelMouth a in t0.Mouths)
        {
            if (a.Edge != 2) continue;
            eastMouths++;
            for (double j = a.A0 - 0.5; j <= a.A1 + 0.5; j += 0.5) if (t0.Height((int)((CityMap.IMax + 0.5) * 24), (int)(j * 24)) > 12) lowOk = false;
        }
        Check(eastMouths > 0 && lowOk, "terrain: the hill is cut low beside every tunnel at the east edge, so its head is seen (" + eastMouths + " heads)");
        bool clear = true; string inBridge = "";
        for (int seed = 0; seed < 4; seed++)
        {
            CityMap.Use(seed);
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = 1; bj <= 2; bj++)
                {
                    CityLot l = City.Lot(bi, bj);
                    foreach (CityTree tr in l.Trees) if (City.NearFootbridge(tr.I, tr.J, 0.9)) { clear = false; inBridge = "tree " + tr.I + "," + tr.J; }
                    foreach (CityProp pr in l.Props) if (pr.Kind != 47 && pr.Kind != 48 && City.NearFootbridge(pr.I, pr.J, 0.5)) { clear = false; inBridge = "prop " + pr.Kind + " " + pr.I + "," + pr.J; }
                }
        }
        CityMap.Use(0);
        Check(clear && City.NearFootbridge(CityFlow.BridgeI(0), 19, 0) && City.NearFootbridge(CityFlow.BridgeI(1) - 2, 16.4, 0) && !City.NearFootbridge(CityFlow.BridgeI(0) + 6, 16.4, 0.5), "street: no tree, lamp or other thing stands in a footbridge " + inBridge);
        bool between = true; string betweenWhy = "";
        foreach (int seed in new int[] { 0, 5 })
        {
            CityMap.Use(seed);
            for (int n = 0; n < CityFlow.StopI.Length; n++)
                foreach (double i in new double[] { -3.4, -2.0, 2.0, 3.4 })
                {
                    int ti = (int)Math.Floor(CityFlow.BridgeI(n) + i), tj = i < 0 ? 16 : 21;
                    if (City.GroundAt(ti, tj) == Ground.Road || ti % 9 < 2) { between = false; betweenWhy = "stair of bridge " + n + " on a street at " + ti + "," + tj; }
                }
        }
        CityMap.Use(0);
        double tallest = 28;
        for (int k = 0; k < 13; k++) { AssetDef car = AssetRegistry.Current.Car(k); if (car != null) tallest = Math.Max(tallest, car.Footprint.Height); }
        Check(between && CityFlow.DeckZ - 2 >= tallest + 6, "street: the footbridges stand clear of the cross streets with both stairs, and every bus, lorry and tram passes well under them " + betweenWhy);
        bool banks = true; string bankWhy = "";
        List<CityProp> bars = new List<CityProp>();
        foreach (CityLot l in City.AllLots()) foreach (CityProp pr in l.Props) if (pr.Kind == CityMap.BarrierKind) bars.Add(pr);
        for (int j = CityMap.JMin; j < (int)CityMap.ShoreJ; j++)
        {
            bool open = City.GroundAt(CityMap.RiverI0, j) == Ground.Water;
            int n = bars.Count(delegate(CityProp pr) { return Math.Abs(pr.J - (j + 0.5)) < 0.01; });
            if (n != (open ? 2 : 0)) { banks = false; bankWhy = "row " + j + " has " + n; }
            if (open && (City.GroundAt(CityMap.RiverI0 - 1, j) != Ground.Sidewalk || City.GroundAt(CityMap.RiverI1 + 1, j) != Ground.Sidewalk)) { banks = false; bankWhy = "row " + j + " bank " + City.GroundAt(CityMap.RiverI0 - 1, j) + " " + City.GroundAt(CityMap.RiverI1 + 1, j); }
        }
        Check(banks && bars.Count > 60, "street: both banks of the river are paved and have their short barriers wherever the water lies open (" + bars.Count + ") " + bankWhy);
        MapGenerator.Reset();
        FileTests(Check);
    }

    static string LotsDigest(IList<CityLot> lots)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (CityLot l in lots)
        {
            sb.Append(l.Bi).Append(',').Append(l.Bj).Append(',').Append((int)l.Kind).Append(',').Append(l.A).Append(',').Append(l.B).Append(';');
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) sb.Append((int)l.Tiles[x, y]).Append('.');
            foreach (CityBuilding b in l.Buildings) sb.Append('B').Append(b.I0).Append(',').Append(b.J0).Append(',').Append(b.W).Append(',').Append(b.D).Append(',').Append(b.Floors).Append(',').Append(b.FloorH).Append(',').Append(b.Kind).Append(',').Append(b.Z0).Append(',').Append(b.Wall).Append(',').Append(b.Roof).Append(',').Append(b.Trim).Append(',').Append(b.RidgeAlongI).Append(',').Append(b.Seed).Append(',').Append(b.Name).Append(',').Append(b.DoorI);
            foreach (CityTree t in l.Trees) sb.Append('T').Append(t.I).Append(',').Append(t.J).Append(',').Append(t.Kind).Append(',').Append(t.Seed);
            foreach (CityProp p in l.Props) sb.Append('P').Append(p.I).Append(',').Append(p.J).Append(',').Append(p.Kind).Append(',').Append(p.Seed);
            sb.Append('\n');
        }
        return sb.ToString();
    }

    static void FileTests(Action<bool, string> Check)
    {
        string why = "";
        // write, read: the same map comes back (ground, lots, junctions, poles, land)
        bool roundOk = true; int bytesMax = 0;
        foreach (int seed in new int[] { 0, 1, 8, 77, 1234 })
        {
            string f = MapStore.FileOf(seed); if (System.IO.File.Exists(f)) System.IO.File.Delete(f);
            CityMap.Use(seed); MapGenerator.Reset();
            MapModel a = MapGenerator.Current;
            bool first = MapGenerator.LoadedFromFile;
            List<CityLot> lotsA = City.AllLots();
            string dA = LotsDigest(lotsA); long gA = a.Digest(); int tA = a.Terrain.Data.Length;
            long sumA = 0; foreach (short v in a.Terrain.Data) sumA += v;
            if (first || !System.IO.File.Exists(f)) { roundOk = false; why = "no file written for " + seed; continue; }
            bytesMax = Math.Max(bytesMax, (int)new System.IO.FileInfo(f).Length);
            // forget everything and read the file
            CityMap.Use(seed + 1); CityMap.Use(seed); MapGenerator.Reset();
            MapModel b = MapGenerator.Current;
            long sumB = 0; foreach (short v in b.Terrain.Data) sumB += v;
            if (!MapGenerator.LoadedFromFile) { roundOk = false; why = "not read from the file " + seed; }
            else if (b.Digest() != gA) { roundOk = false; why = "model differs " + seed; }
            else if (LotsDigest(City.AllLots()) != dA) { roundOk = false; why = "lots differ " + seed; }
            else if (sumA != sumB || tA != b.Terrain.Data.Length || b.Terrain.Mouths.Count != a.Terrain.Mouths.Count) { roundOk = false; why = "land differs " + seed; }
        }
        Check(roundOk, "mapfile: a map written to its file and read back is the same (ground, lots with buildings, trees, props, junctions with poles, land, tunnels); largest file " + bytesMax + " bytes " + why);

        // damaged files are refused (never an exception), then the map is made again and the file mended
        CityMap.Use(5); MapGenerator.Reset();
        MapModel m5 = MapGenerator.Current;
        List<CityLot> l5 = City.AllLots();
        byte[] good = MapFile.Write(m5, l5);
        List<CityLot> outLots; string r;
        Check(MapFile.Read(good, 5, out outLots, out r) != null, "mapfile: the bytes of a fresh file read back");
        bool allRefused = true; string refusedWhy = "";
        Action<byte[], int, string> expectNo = delegate(byte[] bytes, int sd, string what)
        {
            string rr; List<CityLot> ll; MapModel x = null;
            try { x = MapFile.Read(bytes, sd, out ll, out rr); } catch (Exception e) { allRefused = false; refusedWhy += what + " threw " + e.GetType().Name + "; "; return; }
            if (x != null) { allRefused = false; refusedWhy += what + " accepted; "; }
        };
        byte[] cut = new byte[good.Length / 2]; Array.Copy(good, cut, cut.Length);
        expectNo(cut, 5, "truncated");
        expectNo(new byte[0], 5, "empty");
        expectNo(null, 5, "null");
        expectNo(new byte[100], 5, "zeros");
        byte[] flip = (byte[])good.Clone(); flip[flip.Length / 3] ^= 0x55;
        expectNo(flip, 5, "one byte changed");
        expectNo(good, 6, "other seed");
        // a file of another format or other rules with a correct checksum is refused too
        Func<int, int, byte[]> patched = delegate(int at, int value)
        {
            byte[] c = (byte[])good.Clone();
            c[at] = (byte)value;
            byte[] body = new byte[c.Length - 4]; Array.Copy(c, body, body.Length);
            uint crc = MapFile.Crc(body);
            c[c.Length - 4] = (byte)crc; c[c.Length - 3] = (byte)(crc >> 8); c[c.Length - 2] = (byte)(crc >> 16); c[c.Length - 1] = (byte)(crc >> 24);
            return c;
        };
        expectNo(patched(4, 99), 5, "other format");
        expectNo(patched(8, 99), 5, "other rules");
        expectNo(patched(0, 0), 5, "other magic");
        Random fz = new Random(3);
        for (int k = 0; k < 60; k++)       // random damage anywhere with the checksum put right: must be refused or read, never throw
        {
            byte[] c = (byte[])good.Clone();
            int at = fz.Next(0, c.Length - 4); c[at] = (byte)fz.Next(0, 256);
            byte[] body = new byte[c.Length - 4]; Array.Copy(c, body, body.Length);
            uint crc = MapFile.Crc(body);
            c[c.Length - 4] = (byte)crc; c[c.Length - 3] = (byte)(crc >> 8); c[c.Length - 2] = (byte)(crc >> 16); c[c.Length - 1] = (byte)(crc >> 24);
            try { string rr; List<CityLot> ll; MapFile.Read(c, 5, out ll, out rr); } catch (Exception e) { allRefused = false; refusedWhy += "fuzz threw " + e.GetType().Name + "; "; }
        }
        Check(allRefused, "mapfile: truncated, empty, null, zeroed, changed, foreign-seed, other-format and other-rules files are refused and random damage never throws " + refusedWhy);

        // the store: a damaged file on disk makes the map again and mends the file
        string path5 = MapStore.FileOf(5);
        System.IO.File.WriteAllBytes(path5, flip);
        CityMap.Use(6); CityMap.Use(5); MapGenerator.Reset();
        MapModel again = MapGenerator.Current;
        bool mended = !MapGenerator.LoadedFromFile && again.Digest() == m5.Digest() && MapFile.Read(System.IO.File.ReadAllBytes(path5), 5, out outLots, out r) != null;
        Check(mended, "mapfile: a damaged file on disk is ignored, the map is made again and the file is written anew");
        bool kept = false; foreach (string f in System.IO.Directory.GetFiles(Paths.MapsDir)) if (f.StartsWith(path5 + ".old-") && System.IO.File.ReadAllBytes(f).SequenceEqual(flip)) kept = true;
        Check(kept, "mapfile: the file that could not be used is kept under another name, never written over (it may hold the user's changes)");
        System.IO.File.Delete(path5);
        bool noTemp = true; foreach (string f in System.IO.Directory.GetFiles(Paths.MapsDir)) if (f.EndsWith(".tmp")) noTemp = false;
        Check(noTemp, "mapfile: no temporary file is left behind");
        CityMap.Use(0); MapGenerator.Reset();
    }
}
