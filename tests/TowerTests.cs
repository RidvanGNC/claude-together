// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The great towers (docs/rework/10, phase 14b): seven kinds on the map of trade and food, very tall, each with its made-up company; their floor plates are convex and stay inside their
// ground; nothing stands in anything else, there is a way from every door, the windows light up in the evening, and the pictures stay within a small budget.
static class TowerTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        TowerSpec[] towers = CommerceSheet.Towers;

        Dictionary<TowerType, int> types = new Dictionary<TowerType, int>();
        Dictionary<string, int> brands = new Dictionary<string, int>();
        string unchecked_ = "";
        int low = int.MaxValue;
        foreach (TowerSpec t in towers)
        {
            types[t.Type] = 1; brands[t.Brand] = 1;
            Brand b = Brands.Find(t.Brand);
            if (b == null || b.Seen.Length == 0) unchecked_ += " " + t.Brand;
            low = Math.Min(low, t.Height);
        }
        Check(types.Count == 7 && brands.Count == 7 && towers.Length == 8, "towers: seven kinds of seven companies, one of them a pair (" + types.Count + ", " + brands.Count + ")");
        Check(unchecked_ == "", "towers: every company name was searched" + unchecked_);
        Check(low >= 270, "towers: all of them very tall (the lowest " + low + " pixels, a door is 18)");

        string outside = "", dented = "";
        int plates = 0;
        foreach (TowerSpec t in towers)
            for (int k = 0; k < t.Floors; k++)
            {
                double[] p = t.Plate(k);
                int n = p.Length / 2;
                plates++;
                for (int a = 0; a < n; a++)
                {
                    if (p[a * 2] < -0.01 || p[a * 2] > t.Width + 0.01 || p[a * 2 + 1] < -0.01 || p[a * 2 + 1] > t.Depth + 0.01) outside = " " + t.Type + " floor " + k;
                    int b = (a + 1) % n, c = (a + 2) % n;
                    double cross = (p[b * 2] - p[a * 2]) * (p[c * 2 + 1] - p[b * 2 + 1]) - (p[b * 2 + 1] - p[a * 2 + 1]) * (p[c * 2] - p[b * 2]);
                    if (cross < -0.01) dented = " " + t.Type + " floor " + k;
                }
            }
        Check(plates > 150 && outside == "", "towers: every floor plate stays on the ground of its tower (" + plates + " plates)" + outside);
        Check(dented == "", "towers: every floor plate is convex and goes the same way round" + dented);

        int shape = 0;
        foreach (TowerSpec t in towers)
        {
            double[] first = t.Plate(0), last = t.Plate(t.Floors - 1);
            bool same = true;
            for (int k = 0; k < first.Length; k++) if (Math.Abs(first[k] - last[k]) > 0.5) same = false;
            bool moves = t.Type == TowerType.Setback || t.Type == TowerType.Taper || t.Type == TowerType.Sail;
            if (t.Type == TowerType.Twist) { if (Math.Abs(t.Plate(t.Floors / 2)[0] - first[0]) > 3) shape++; }
            else if (moves ? !same : same) shape++;
        }
        Check(shape == towers.Length, "towers: those that turn, step back, taper or bow change on the way up, the others do not (" + shape + ")");

        string touch = "", wet = "", door = "";
        int placed = 0;
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.Kind != AnnexKind.Tower) continue;
            placed++;
            foreach (AnnexThing o in sheet.Things)
                if (o != t && o.Solid && o.I0 < t.I1 - 0.01 && t.I0 < o.I1 - 0.01 && o.J0 < t.J1 - 0.01 && t.J0 < o.J1 - 0.01) touch += " " + t.Seed + "/" + o.Kind;
            for (double i = t.I0 + 0.5; i < t.I1; i += 1)
                for (double j = t.J0 + 0.5; j < t.J1; j += 1)
                    if (sheet.GroundAt((int)i, (int)j) != AnnexGround.Pavement && sheet.GroundAt((int)i, (int)j) != AnnexGround.Path) wet = " " + t.Seed;
            for (double j = t.J1 + 0.6; j < 24.5; j += 0.5)
                if (!sheet.CanStand(t.CentreI, j)) { door = " " + t.Seed + " at " + j.ToString("0.0"); break; }
            if (t.J1 > 22) wet += " front " + t.Seed;
        }
        Check(placed == towers.Length && touch == "", "towers: all stand on the map and nothing stands inside one" + touch);
        Check(wet == "", "towers: on paved ground in the north strip" + wet);
        Check(door == "", "towers: a free way leads from every door to the path behind the shops" + door);

        int bridges = 0; bool high = true;
        foreach (AnnexThing t in sheet.Things)
            if (t.Kind == AnnexKind.SkyBridge) { bridges++; high = t.Height - 2 * towers[4].FloorH > 100 && Math.Abs(t.I0 - towers[4].I1) < 0.01 && Math.Abs(t.I1 - towers[5].I0) < 0.01 && t.Height < towers[4].Roof; }
        Check(bridges == 1 && high, "towers: a bridge high up joins the two towers of the pair");

        int noon = 0, evening = 0, late = 0; bool same2 = true;
        for (int f = 0; f < 20; f++)
            for (int w = 0; w < 20; w++)
            {
                if (TowerSpec.Lit(1, f, 1, w, 12)) noon++;
                if (TowerSpec.Lit(1, f, 1, w, 19)) evening++;
                if (TowerSpec.Lit(1, f, 1, w, 2)) late++;
                if (TowerSpec.Lit(1, f, 1, w, 19) != TowerSpec.Lit(1, f, 1, w, 20)) same2 = false;
            }
        Check(noon == 0 && evening > 180 && evening < 320 && late > 20 && late < 100 && same2, "towers: windows light up in the evening and few stay lit at night (" + noon + ", " + evening + ", " + late + ")");

        long bytes = 0;
        foreach (TowerSpec t in towers) bytes += (long)(t.Width + t.Depth + 40) * (long)(t.Height + (t.Width + t.Depth) / 2 + 40) * 4;
        Check(bytes < 8L * 1024 * 1024, "towers: their pictures stay small (" + (bytes / 1024) + " KB)");

        int named = 0;
        for (int k = 0; k < sheet.PlaceCount; k++) if (sheet.PlaceName(k) == "Tower district" || sheet.PlaceName(k) == "Company towers") named++;
        Check(named == 2, "towers: the district has its two signs");
    }
}
