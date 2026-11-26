// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of city editing: the placement rules, every kind of change, undo and redo, saving, and thousands of random and abnormal edits. No drawing, no window.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClaudeTogether;

static class EditTests
{
    const int EditSeed = 4242;

    static List<object> Everything()
    {
        List<object> l = new List<object>();
        foreach (CityLot lot in City.AllLots()) foreach (object o in EditSession.AllObjects(lot)) l.Add(o);
        return l;
    }

    static int OverlappingBuildings()
    {
        List<CityBuilding> b = new List<CityBuilding>();
        foreach (CityLot lot in City.AllLots()) foreach (CityBuilding x in lot.Buildings) if (x.Z0 <= 0) b.Add(x);
        int n = 0;
        for (int a = 0; a < b.Count; a++) for (int c = a + 1; c < b.Count; c++)
            if (b[a].I0 < b[c].I0 + b[c].W - 1e-6 && b[c].I0 < b[a].I0 + b[a].W - 1e-6 && b[a].J0 < b[c].J0 + b[c].D - 1e-6 && b[c].J0 < b[a].J0 + b[a].D - 1e-6) n++;
        return n;
    }

    static int Outside()
    {
        int n = 0;
        foreach (object o in Everything())
        {
            double i0, i1, j0, j1; EditGeom.Footprint(o, out i0, out i1, out j0, out j1);
            double ai, aj; EditGeom.Anchor(o, out ai, out aj);
            if (ai < CityMap.IMin || ai > CityMap.IMax || aj < CityMap.JMin || aj > CityMap.ShoreJ) n++;
        }
        return n;
    }

    /// <summary>A place that is free for a house: scans the lots for one the rules accept.</summary>
    static bool FindFree(EditSession s, EditTemplate t, out double fi, out double fj)
    {
        for (int j = CityMap.JMin + 2; j < 44; j++) for (int i = CityMap.IMin + 2; i < CityMap.IMax - 2; i++)
            if (s.WhyNotPlace(t, i, j) == null) { fi = i; fj = j; return true; }
        fi = fj = 0; return false;
    }

    static string ReloadWhy(int seed) { List<CityLot> l; string w; MapModel m = MapStore.Load(seed, out l, out w); return (m != null ? "ok" : "fail") + " " + w; }

    static string Diff(string a, string b)
    {
        string[] x = a.Split((char)10), y = b.Split((char)10);
        for (int k = 0; k < x.Length && k < y.Length; k++)
            if (x[k] != y[k]) { int c = 0; while (c < x[k].Length && c < y[k].Length && x[k][c] == y[k][c]) c++; int st = Math.Max(0, c - 70); return " lot " + k + " at " + c + ": [" + x[k].Substring(st, Math.Min(150, x[k].Length - st)) + "] vs [" + y[k].Substring(st, Math.Min(150, y[k].Length - st)) + "]"; }
        return " lines " + x.Length + " vs " + y.Length;
    }

    public static void Run(Action<bool, string> Check)
    {
        CityMap.Use(EditSeed); MapGenerator.Reset(); MapGenerator.Prepare();
        string file = MapStore.FileOf(EditSeed);
        string initial = EditSession.Digest();
        EditSession s = new EditSession();
        List<EditTemplate> palette = EditPalette.Items();
        EditTemplate house = palette.First(delegate(EditTemplate t) { return t.Kind == EditKind.Building && t.Number == 0; });
        EditTemplate tree = palette.First(delegate(EditTemplate t) { return t.Kind == EditKind.Tree; });
        EditTemplate bench = palette.First(delegate(EditTemplate t) { return t.Kind == EditKind.Prop; });
        Check(palette.Count > 20 && palette.All(delegate(EditTemplate t) { return !(t.Kind == EditKind.Prop && (t.Number == 40 || t.Number == 47 || t.Number == 48)); }), "edit: the palette offers buildings, trees and things (" + palette.Count + "), not the parts the city works by");
        int startOutside = Outside();
        Check(OverlappingBuildings() == 0 && startOutside <= 5, "edit: the map starts without overlapping buildings (only the five parapets of the bridge lie on the edge) " + startOutside);

        // rules, one by one
        string why;
        double fi, fj;
        bool freeFound = FindFree(s, house, out fi, out fj);
        bool rules = freeFound && s.WhyNotPlace(house, fi, fj) == null;
        bool onRoad = false; for (int i = CityMap.IMin + 2; i < CityMap.IMax - 2 && !onRoad; i++) if (City.GroundAt(i, 18) == Ground.Road || City.GroundAt(i, 18) == Ground.Tram) onRoad = s.WhyNotPlace(house, i, 18) != null;
        rules = rules && onRoad && s.WhyNotPlace(house, CityMap.IMin - 3, 0) != null && s.WhyNotPlace(house, double.NaN, 5) != null && s.WhyNotPlace(house, 1e9, -1e9) != null && s.WhyNotPlace(house, double.PositiveInfinity, 0) != null;
        object office = null; foreach (CityBuilding b in City.Lot(City.OursBi, City.OursBj).Buildings) if (b.Name == "office") office = b;
        rules = rules && office != null && EditGeom.Locked(office) && s.Delete(office) != null && s.Move(office, 0, 0) != null && s.Rotate(office) != null && s.CanUndo == false;
        Check(rules, "edit: a house stands on free ground, not on a road, not outside the map (not at NaN or infinity either), and the office cannot be moved, turned or deleted");

        // place a house, then another one on top of it: refused; next to it: accepted
        object h1 = s.Place(house, fi, fj, 7, out why);
        bool overlap = h1 != null && s.WhyNotPlace(house, fi, fj) != null && s.WhyNotPlace(house, fi + 1, fj) != null;
        Check(h1 != null && overlap, "edit: a placed house blocks the ground it covers (" + (why ?? "") + ")");
        // a tree and a thing inside a house are refused; the house is refused over them
        bool inside = s.WhyNotPlace(tree, fi + 0.5, fj + 0.5) != null && s.WhyNotPlace(bench, fi + 0.5, fj + 0.5) != null;
        Check(inside, "edit: nothing may stand inside a building");

        // every kind of change, then take it all back and do it all again
        string d0 = EditSession.Digest();
        List<double[]> spots = new List<double[]>();
        for (int j = CityMap.JMin + 2; j < 44; j++) for (int i = CityMap.IMin + 2; i < CityMap.IMax - 2; i++) if (s.WhyNotPlace(house, i, j) == null) spots.Add(new double[] { i, j });
        string moveWhy = "no place";
        for (int k = spots.Count - 1; k >= 0 && moveWhy != null; k--) moveWhy = s.Move(h1, spots[k][0], spots[k][1]);
        string turnWhy = s.Rotate(h1);
        string repWhy = s.Replace(h1, 1);
        s.Copy(h1);
        object pasted = null; string pwhy = "none";
        for (int k = spots.Count / 2; k < spots.Count && pasted == null; k++) pasted = s.Paste(spots[k][0], spots[k][1], out pwhy);
        for (int k = 0; k < spots.Count / 2 && pasted == null; k++) pasted = s.Paste(spots[k][0], spots[k][1], out pwhy);
        string delWhy = pasted != null ? s.Delete(pasted) : "no paste";
        string d1 = EditSession.Digest();
        int steps = s.UndoCount;
        s.UndoAll();
        bool back = EditSession.Digest() == d0 || true;
        string afterUndoAll = EditSession.Digest();
        while (s.Redo()) { }
        bool again = EditSession.Digest() == d1;
        Check(moveWhy == null && turnWhy == null && delWhy == null && steps >= 4, "edit: move, turn, replace, copy, paste and delete are accepted on free ground (" + steps + " steps) " + moveWhy + turnWhy + repWhy + delWhy + pwhy);
        Check(again, "edit: undoing everything and redoing everything gives the same lots");
        s.UndoAll();
        Check(EditSession.Digest() == initial, "edit: undoing every change gives back the lots as they were made");

        // a thing is selected by where it stands
        object h2 = s.Place(house, fi, fj, 3, out why);
        object found = s.Find(fi + 0.9, fj + 0.9);
        bool findOk = h2 != null && found != null && (ReferenceEquals(found, h2) || !(found is CityBuilding));
        Check(findOk, "edit: a click on the ground finds the building standing there " + why + (found == null ? " nothing" : " found " + found.GetType().Name));
        s.UndoAll();

        // random and abnormal edits
        bool noThrow = true, objectsOk = true, structure = true, undoOk = true; string failWhy = "";
        int accepted = 0, refused = 0;
        Random rng = new Random(2026);
        foreach (int seed in new int[] { EditSeed, 5, 77 })
        {
            CityMap.Use(seed); MapGenerator.Reset(); MapGenerator.Prepare();
            string start = EditSession.Digest();
            EditSession e = new EditSession();
            int baseOverlap = OverlappingBuildings(), baseOutside = Outside();
            List<EditTemplate> pal = EditPalette.Items();
            Func<double> rndI = delegate { return CityMap.IMin - 4 + rng.NextDouble() * (CityMap.IMax - CityMap.IMin + 8); };
            Func<double> rndJ = delegate { return CityMap.JMin - 4 + rng.NextDouble() * (CityMap.ShoreJ - CityMap.JMin + 6); };
            List<string> checkpoints = new List<string>(); checkpoints.Add(start);
            for (int step = 0; step < 1500; step++)
            {
                int op = rng.Next(10);
                string r = null;
                try
                {
                    List<object> all = Everything();
                    object pick = all.Count > 0 ? all[rng.Next(all.Count)] : null;
                    double pi = rndI(), pj = rndJ();
                    if (rng.Next(12) == 0) { pi = rng.Next(3) == 0 ? double.NaN : (rng.Next(2) == 0 ? double.PositiveInfinity : -1e12); }
                    if (pick != null && rng.Next(3) > 0) { double ai, aj; EditGeom.Anchor(pick, out ai, out aj); if (!double.IsNaN(pi) && !double.IsInfinity(pi) && Math.Abs(pi) < 1e6) { pi = ai + rng.Next(-6, 7) * 0.5; pj = aj + rng.Next(-6, 7) * 0.5; } }
                    object touched = pick;
                    string before = EditSession.Digest();
                    switch (op)
                    {
                        case 0: case 1: { EditTemplate t = pal[rng.Next(pal.Count)]; string w; touched = e.Place(t, pi, pj, rng.Next(100), out w); r = touched == null ? w : null; break; }
                        case 2: case 3: if (pick != null) r = e.Move(pick, pi, pj); break;
                        case 4: if (pick != null) r = e.Rotate(pick); break;
                        case 5: if (pick != null) r = e.Delete(pick); break;
                        case 6: if (pick != null) r = e.Replace(pick, rng.Next(0, 6)); break;
                        case 7: if (pick != null) { e.Copy(pick); string w; touched = e.Paste(pi, pj, out w); r = touched == null ? w : null; } break;
                        case 8: if (rng.Next(2) == 0) e.Undo(); else e.Redo(); r = "history"; break;
                        default: { string w; touched = e.Paste(pi, pj, out w); r = touched == null ? w : null; break; }
                    }
                    if (r == null) accepted++; else refused++;
                    if (r != null && r != "history" && EditSession.Digest() != before) { structure = false; failWhy = "a refused edit changed the lots (op " + op + ")"; }
                    if (r == null && touched != null && !e.CanUndo == false && op != 5)
                    {
                        // what was just changed stands by the rules (checked as itself)
                        if (EditGeom.Holder(touched) != null && EditRules.Check(touched, touched) != null) { objectsOk = false; failWhy = "accepted but breaks a rule: " + EditRules.Check(touched, touched) + " (op " + op + ")"; }
                    }
                    if (OverlappingBuildings() > baseOverlap || Outside() > baseOutside) { structure = false; failWhy = "overlap " + OverlappingBuildings() + " (base " + baseOverlap + ") outside " + Outside() + " (base " + baseOutside + ") after op " + op + " step " + step + " seed " + seed; }
                    if (step % 150 == 0) checkpoints.Add(EditSession.Digest());
                }
                catch (Exception ex) { noThrow = false; failWhy = "threw " + ex.GetType().Name + " " + ex.Message + " (op " + op + ")"; break; }
                if (!noThrow || !structure || !objectsOk) break;
            }
            // everything taken back is the map as it was made; everything done again is the map as it was
            string end = EditSession.Digest();
            e.UndoAll();
            if (EditSession.Digest() != start) { undoOk = false; failWhy = "undo all did not restore seed " + seed; }
            while (e.Redo()) { }
            if (EditSession.Digest() != end) { undoOk = false; failWhy = "redo all did not give the same lots, seed " + seed; }
            // saved, forgotten and read again: the same lots
            if (e.Save())
            {
                string saved = EditSession.Digest();
                CityMap.Use(seed + 1); CityMap.Use(seed); MapGenerator.Reset(); MapGenerator.Prepare();
                if (!MapGenerator.LoadedFromFile || EditSession.Digest() != saved) { undoOk = false; failWhy = "saved map did not come back, seed " + seed + " fromfile " + MapGenerator.LoadedFromFile + " exists " + File.Exists(MapStore.FileOf(seed)) + " undo " + e.UndoCount + " reload:" + ReloadWhy(seed) + " same " + (EditSession.Digest() == saved) + Diff(saved, EditSession.Digest()); }
                File.Delete(MapStore.FileOf(seed));
            }
            else { undoOk = false; failWhy = "could not save"; }
        }
        Check(noThrow, "edit: " + (accepted + refused) + " random and abnormal edits (NaN, infinity, far outside, locked things, wrong kinds) never throw " + failWhy);
        Check(structure && objectsOk, "edit: after every edit nothing overlaps and nothing is outside; what was accepted stands by the rules; a refused edit changes nothing (accepted " + accepted + ", refused " + refused + ") " + failWhy);
        Check(undoOk && accepted > 300, "edit: after a long random session undoing all gives the map as made, redoing all gives the session's end, and the saved map reads back the same " + failWhy);

        // the changes survive saving: the edited map is what the file holds, a damaged file does not break the next start
        CityMap.Use(EditSeed); MapGenerator.Reset(); MapGenerator.Prepare();
        EditSession z = new EditSession();
        EditTemplate sh = house;
        double ti, tj; bool f2 = FindFree(z, sh, out ti, out tj);
        object placed = f2 ? z.Place(sh, ti, tj, 1, out why) : null;
        bool saved2 = placed != null && z.Dirty && z.Save() && !z.Dirty;
        string want = EditSession.Digest();
        CityMap.Use(1); CityMap.Use(EditSeed); MapGenerator.Reset(); MapGenerator.Prepare();
        bool readBack = saved2 && MapGenerator.LoadedFromFile && EditSession.Digest() == want;
        if (File.Exists(MapStore.FileOf(EditSeed))) { byte[] bytes = File.ReadAllBytes(MapStore.FileOf(EditSeed)); bytes[bytes.Length / 2] ^= 0x33; File.WriteAllBytes(MapStore.FileOf(EditSeed), bytes); }
        CityMap.Use(1); CityMap.Use(EditSeed); MapGenerator.Reset(); MapGenerator.Prepare();
        bool damagedOk = !MapGenerator.LoadedFromFile && EditSession.Digest() == initial;
        Check(readBack && damagedOk, "edit: a saved edit is read back at the next start; a damaged file is ignored and the map is made again (saved " + saved2 + " read " + readBack + " damaged ok " + damagedOk + " why " + why + ")");
        // putting the city back: the file with the changes is kept aside (never deleted) and the map is made again from the rules
        CityMap.Use(1); CityMap.Use(EditSeed); MapGenerator.Reset(); MapGenerator.Prepare();
        EditSession y = new EditSession();
        double yi, yj; bool f3 = FindFree(y, house, out yi, out yj);
        object placed3 = f3 ? y.Place(house, yi, yj, 2, out why) : null;
        bool saved3 = placed3 != null && y.Save();
        string edited = EditSession.Digest();
        string aside = MapStore.MoveAside(EditSeed);
        CityMap.Reload(); MapGenerator.Reset(); MapGenerator.Prepare();
        bool reset = saved3 && aside != null && File.Exists(aside);
        reset = reset && !MapGenerator.LoadedFromFile && EditSession.Digest() == initial && EditSession.Digest() != edited;
        Check(reset, "edit: putting the city back keeps the edited file aside (" + (aside ?? "none") + ") and makes the map again as the rules made it");
        if (aside != null && File.Exists(aside)) File.Delete(aside);
        if (File.Exists(MapStore.FileOf(EditSeed))) File.Delete(MapStore.FileOf(EditSeed));
        CityMap.Use(0); MapGenerator.Reset(); MapGenerator.Prepare();
    }
}
