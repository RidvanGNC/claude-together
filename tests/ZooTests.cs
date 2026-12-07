// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

/// <summary>The zoo: habitats that do not touch, animals that stay in them and out of each other's way, keepers, the little train and the visitors on the paths.</summary>
static class ZooTests
{
    public static void Run(Action<bool, string> check)
    {
        ZooSheet sheet = (ZooSheet)AnnexSheets.Get("zoo");
        Layout(sheet, check);
        Animals(sheet, check);
        Keepers(sheet, check);
        Train(sheet, check);
        Visitors(sheet, check);
        School(sheet, check);
    }

    static void School(ZooSheet sheet, Action<bool, string> check)
    {
        string wrong = "", jump = "";
        int most = 0, outside = 0, together = 0, looks = 0;
        double closest = 99;
        ZooPerson[] last = new ZooPerson[ZooShow.ClassSize + 1];
        for (double s = 0; s < 24 * 3600; s += 1)
        {
            int n = 0;
            ZooPerson lead = ZooShow.Pupil(0, s);
            for (int m = 0; m <= ZooShow.ClassSize; m++)
            {
                ZooPerson v = ZooShow.Pupil(m, s);
                if (v.Shown)
                {
                    n++;
                    if (s < ZooShow.SchoolFrom || s > ZooShow.SchoolUntil + 10) outside++;
                    foreach (Habitat h in ZooSheet.Habitats) if (v.I > h.I0 - 0.3 && v.I < h.I1 + 0.3 && v.J > h.J0 - 0.3 && v.J < h.J1 + 0.3) wrong = "in " + h.Name;
                    AnnexThing t = Inside(sheet, v.I, v.J, 0);
                    if (t != null) wrong = "in " + t.Kind + " at " + v.I.ToString("0.0") + "," + v.J.ToString("0.0");
                    if (last[m].Shown && !Near(v, last[m], 1.7)) jump = "member " + m + At(s);
                    if (lead.Shown) { looks++; if (Near(v, lead, 8)) together++; }
                }
                last[m] = v;
            }
            most = Math.Max(most, n);
            for (int a = 0; a <= ZooShow.ClassSize; a++)
                for (int b = a + 1; b <= ZooShow.ClassSize; b++)
                    if (last[a].Shown && last[b].Shown) closest = Math.Min(closest, Math.Max(Math.Abs(last[a].I - last[b].I), Math.Abs(last[a].J - last[b].J)));
        }
        check(closest > 0.35, "zoo: nobody of the class stands in anybody else (" + closest.ToString("0.00") + ")");
        check(wrong == "" && jump == "", "zoo: a class on a school trip keeps to the paths and never jumps " + wrong + jump);
        check(most == ZooShow.ClassSize + 1 && outside == 0 && looks > 0 && together > looks * 0.98, "zoo: a teacher and eight pupils walk together in school hours (" + most + ")");
    }

    static double Over(double a0, double a1, double b0, double b1) { return Math.Min(a1, b1) - Math.Max(a0, b0); }

    // inside something solid, by more than a hair
    static AnnexThing Inside(ZooSheet sheet, double i, double j, double room)
    {
        foreach (AnnexThing t in sheet.Things)
            if (t.Solid && i > t.I0 - room && i < t.I1 + room && j > t.J0 - room && j < t.J1 + room) return t;
        return null;
    }

    static string At(double s) { return " at " + (s / 3600).ToString("0.000") + " h"; }

    static void Layout(ZooSheet sheet, Action<bool, string> check)
    {
        IList<Habitat> all = ZooSheet.Habitats;
        string touch = "", outside = "", house = "", solid = "";
        for (int a = 0; a < all.Count; a++)
        {
            Habitat h = all[a];
            if (h.I0 < ZooSheet.Wall0 + 1 || h.J0 < ZooSheet.Wall0 + 1 || h.I1 > ZooSheet.Wall1 - 1 || h.J1 > ZooSheet.Wall1 - 1) outside = h.Name;
            for (int b = a + 1; b < all.Count; b++)
                if (Over(h.I0 - 0.5, h.I1 + 0.5, all[b].I0 - 0.5, all[b].I1 + 0.5) > 0 && Over(h.J0 - 0.5, h.J1 + 0.5, all[b].J0 - 0.5, all[b].J1 + 0.5) > 0) touch = h.Name + "/" + all[b].Name;
            foreach (AnnexThing t in sheet.Things)
                if (t.Kind == AnnexKind.ZooHouse && Over(h.I0, h.I1, t.I0, t.I1) > 0 && Over(h.J0, h.J1, t.J0, t.J1) > 0) house = h.Name;
        }
        check(all.Count >= 12 && touch == "" && outside == "", "zoo: twelve habitats inside the wall, none touching another " + touch + outside);
        check(house == "", "zoo: no house stands in a habitat " + house);
        IList<AnnexThing> things = sheet.Things;
        for (int a = 0; a < things.Count; a++)
            for (int b = a + 1; b < things.Count; b++)
            {
                AnnexThing x = things[a], y = things[b];
                if (!x.Solid || !y.Solid || Barrier(x.Kind) && Barrier(y.Kind)) continue;
                if (x.Kind == AnnexKind.ZooGatePost && Barrier(y.Kind) || y.Kind == AnnexKind.ZooGatePost && Barrier(x.Kind)) continue;
                if (Over(x.I0, x.I1, y.I0, y.I1) > 0.12 && Over(x.J0, x.J1, y.J0, y.J1) > 0.12) solid = x.Kind + " and " + y.Kind + " at " + x.I0 + "," + x.J0;
            }
        check(solid == "", "zoo: nothing stands inside something else " + solid);
        int kinds = 0;
        HashSet<AnimalKind> seen = new HashSet<AnimalKind>();
        foreach (Habitat h in all) foreach (AnimalKind k in h.Kinds) { seen.Add(k); kinds++; }
        check(seen.Count == Enum.GetValues(typeof(AnimalKind)).Length && kinds >= 50, "zoo: every kind of animal lives there, in herds (" + kinds + " animals)");
    }

    static bool Barrier(int kind)
    {
        return kind == AnnexKind.ZooWall || kind == AnnexKind.ZooRockWall || kind == AnnexKind.ZooFence || kind == AnnexKind.ZooGlass || kind == AnnexKind.ZooLowWall || kind == AnnexKind.ZooRail;
    }

    static void Animals(ZooSheet sheet, Action<bool, string> check)
    {
        IList<ZooAnimal> all = ZooShow.Animals;
        string escaped = "", close = "", jump = "", water = "", decor = "", night = "", feed = "", round = "";
        foreach (ZooAnimal a in all)
        {
            double t = 0;
            foreach (ZooLeg l in a.Legs) { if (Math.Abs(l.T0 - t) > 0.001 || l.T1 < l.T0) round = a.Home.Name; t = l.T1; }
            if (Math.Abs(t - ZooShow.Cycle) > 0.01) round = a.Home.Name + " lasts " + t;
            if (a.MaxI < a.MinI || a.MaxJ < a.MinJ) round = a.Home.Name + " has no room";
        }
        check(round == "", "zoo: every animal's round is whole and lasts one cycle " + round);

        ZooBeast[] last = new ZooBeast[all.Count];
        bool first = true;
        int moved = 0, swam = 0, ate = 0;
        // a whole morning in steps of two seconds, then the day in wider ones with its turns of morning, evening and midnight
        for (double s = 5.95 * 3600; s < 7.2 * 3600; s += 2)
        {
            ZooBeast[] now = new ZooBeast[all.Count];
            for (int k = 0; k < all.Count; k++)
            {
                ZooAnimal a = all[k];
                ZooBeast b = ZooShow.At(a, s);
                now[k] = b;
                Habitat h = a.Home;
                if (b.I - a.Radius < h.I0 - 0.05 || b.I + a.Radius > h.I1 + 0.05 || b.J - a.Radius < h.J0 + ZooShow.BackBand - 0.05 || b.J + a.Radius > h.J1 + 0.05) escaped = h.Name + At(s);
                if (b.InWater && !ZooShow.MayEnter(h, a.Look.Kind)) water = a.Look.Kind + " in the water" + At(s);
                if (b.InWater && !h.Shallow && b.Pose != AnimalPose.Swim) water = a.Look.Kind + " " + b.Pose + " in deep water" + At(s);
                if (!b.InWater && b.Pose == AnimalPose.Swim) water = a.Look.Kind + " swims on land" + At(s);
                if (h.Front == ZooBarrier.Moat && (b.I > h.I1 - 1 || b.J > h.J1 - 1)) water = a.Look.Kind + " in the moat" + At(s);
                if (Inside(sheet, b.I, b.J, 0) != null) decor = h.Name + At(s);
                if (!first && Math.Sqrt((b.I - last[k].I) * (b.I - last[k].I) + (b.J - last[k].J) * (b.J - last[k].J)) > a.Speed * 2 + 0.02) jump = a.Look.Kind + At(s);
                if (b.Moving) moved++;
                if (b.Pose == AnimalPose.Swim) swam++;
                if (s >= 6 * 3600 && ZooShow.Feeding(h, s))
                {
                    if (Math.Abs(b.I - a.FeedI) > 0.01 || Math.Abs(b.J - a.FeedJ) > 0.01 || b.Pose != AnimalPose.Eat && b.Pose != AnimalPose.Swim) feed = a.Look.Kind + At(s);
                    ate++;
                }
            }
            for (int x = 0; x < all.Count; x++)
                for (int y = x + 1; y < all.Count; y++)
                {
                    if (all[x].Home != all[y].Home) continue;
                    double di = now[x].I - now[y].I, dj = now[x].J - now[y].J;
                    if (Math.Sqrt(di * di + dj * dj) < (all[x].Radius + all[y].Radius) * 0.97) close = all[x].Home.Name + At(s);
                }
            now.CopyTo(last, 0);
            first = false;
        }
        check(escaped == "", "zoo: every animal stays in its habitat and out of the back band " + escaped);
        check(close == "", "zoo: no two animals touch " + close);
        check(jump == "", "zoo: nothing jumps " + jump);
        check(water == "", "zoo: only swimmers and waders go into water, swimming where it is deep " + water);
        check(decor == "", "zoo: no animal goes through a rock, a tree or a barrier " + decor);
        check(feed == "" && ate > 1000, "zoo: at feeding time the animals are at their food " + feed);
        check(moved > 5000 && swam > 500, "zoo: they walk about and swim (" + moved + ", " + swam + ")");

        foreach (double edge in new[] { 6 * 3600.0, 20 * 3600.0, 86400.0, 0.0 })
            foreach (ZooAnimal a in all)
            {
                ZooBeast x = ZooShow.At(a, edge - 0.2), y = ZooShow.At(a, edge + 0.2);
                if (Math.Abs(x.I - y.I) > 0.5 || Math.Abs(x.J - y.J) > 0.5) night = a.Look.Kind + At(edge);
            }
        foreach (ZooAnimal a in all)
            for (double s = 21 * 3600; s < 29 * 3600; s += 1111)
            {
                ZooBeast b = ZooShow.At(a, s);
                if (b.Moving || b.Pose != AnimalPose.Sleep && b.Pose != AnimalPose.Swim) night = a.Look.Kind + " is up" + At(s);
            }
        check(night == "", "zoo: at night they sleep where they were, and nobody jumps at dusk, midnight or dawn " + night);
    }

    static bool Near(ZooPerson a, ZooPerson b, double limit) { return Math.Abs(a.I - b.I) < limit && Math.Abs(a.J - b.J) < limit; }

    static void Keepers(ZooSheet sheet, Action<bool, string> check)
    {
        string inside = "", jump = "", rake = "";
        int fed = 0, raked = 0;
        foreach (Habitat h in ZooSheet.Habitats)
        {
            ZooPerson last = new ZooPerson();
            for (double s = 5.9 * 3600; s < 9.5 * 3600; s += 1)
            {
                ZooPerson p = ZooShow.Feeder(h, s);
                if (p.Shown)
                {
                    fed++;
                    foreach (Habitat o in ZooSheet.Habitats) if (o.Holds(p.I, p.J)) inside = h.Name + At(s);
                    AnnexThing t = Inside(sheet, p.I, p.J, 0);
                    if (t != null && t.Kind != AnnexKind.ZooHut) inside = h.Name + " in " + t.Kind + At(s);
                    if (last.Shown && !Near(p, last, 0.8)) jump = h.Name + At(s);
                }
                last = p;
                ZooPerson r = ZooShow.Raker(h, s);
                if (r.Shown)
                {
                    raked++;
                    if (h.Predator || !h.Holds(r.I, r.J) || r.J > h.J0 + ZooShow.BackBand) rake = h.Name + At(s);
                    AnnexThing t = Inside(sheet, r.I, r.J, 0);
                    if (t != null && t.Kind != AnnexKind.ZooCave) rake = h.Name + " in " + t.Kind + At(s);
                }
            }
        }
        check(inside == "" && jump == "" && fed > 3000, "zoo: keepers feed from outside the barrier and walk there without a jump " + inside + jump);
        check(rake == "" && raked > 3000, "zoo: in the morning keepers rake the back of the habitats where nothing hunts " + rake);
        bool one = false;
        foreach (Habitat h in ZooSheet.Habitats) if (ZooShow.Feeding(h, 12 * 3600 + 7)) one = true;
        check(one, "zoo: somewhere there is a feeding to see");
    }

    static void Train(ZooSheet sheet, Action<bool, string> check)
    {
        string off = "", jump = "", wait = "";
        HashSet<int> stood = new HashSet<int>();
        double[] li = new double[ZooShow.Cars], lj = new double[ZooShow.Cars];
        for (double s = 9 * 3600; s < 9 * 3600 + 2 * ZooShow.TrainPeriod; s += 0.5)
        {
            int station;
            ZooShow.TrainAt(s, out station);
            if (station >= 0) stood.Add(station);
            for (int c = 0; c < ZooShow.Cars; c++)
            {
                double i, j, di, dj;
                ZooShow.TrainCar(c, s, out i, out j, out di, out dj);
                if (sheet.GroundAt((int)Math.Floor(i), (int)Math.Floor(j)) != AnnexGround.Gravel) off = "car " + c + At(s);
                if (Inside(sheet, i, j, 0.4) != null) off = "car " + c + " into " + Inside(sheet, i, j, 0.4).Kind + " at " + i.ToString("0.0") + "," + j.ToString("0.0");
                if (s > 9 * 3600 && Math.Abs(i - li[c]) + Math.Abs(j - lj[c]) > 2.6) jump = "car " + c + At(s);
                li[c] = i; lj[c] = j;
            }
        }
        int at;
        ZooShow.TrainAt(2 * 3600, out at);
        if (at != 0 || ZooShow.TrainRuns(2 * 3600) || !ZooShow.TrainRuns(12 * 3600)) wait = "night";
        double before = ZooShow.TrainAt(18 * 3600 - 0.2, out at), after = ZooShow.TrainAt(18 * 3600 + 0.2, out at);
        if (Math.Abs(before - after) > 1) wait = "closing";
        check(off == "" && jump == "", "zoo: the little train keeps to its gravel and never jumps " + off + jump);
        check(stood.Count == 3 && wait == "", "zoo: it waits at three platforms and stands at the first when the park is shut " + wait);
    }

    static void Visitors(ZooSheet sheet, Action<bool, string> check)
    {
        string wrong = "", jump = "";
        int most = 0, late = 0;
        for (int p = 0; p < ZooShow.Parties; p++)
            for (int m = 0; m < ZooShow.PartySize(p); m++)
            {
                ZooPerson last = new ZooPerson();
                for (double s = 9 * 3600; s < 9 * 3600 + 2 * ZooShow.VisitorEvery; s += 1)
                {
                    ZooPerson v = ZooShow.Visitor(p, m, s);
                    if (v.Shown)
                    {
                        foreach (Habitat h in ZooSheet.Habitats) if (v.I > h.I0 - 0.3 && v.I < h.I1 + 0.3 && v.J > h.J0 - 0.3 && v.J < h.J1 + 0.3) wrong = "party " + p + " in " + h.Name;
                        AnnexThing t = Inside(sheet, v.I, v.J, 0);
                        if (t != null) wrong = "party " + p + " in " + t.Kind + " at " + v.I.ToString("0.0") + "," + v.J.ToString("0.0");
                        if (last.Shown && !Near(v, last, 1.7)) jump = "party " + p + At(s);
                    }
                    last = v;
                }
            }
        for (double s = 9 * 3600; s < 18 * 3600; s += 137)
        {
            int n = 0;
            for (int p = 0; p < ZooShow.Parties; p++) if (ZooShow.Visitor(p, 0, s).Shown) n++;
            most = Math.Max(most, n);
        }
        for (double s = 18.01 * 3600; s < 33 * 3600; s += 503)
            for (int p = 0; p < ZooShow.Parties; p++) if (ZooShow.Visitor(p, 0, s).Shown) late++;
        check(wrong == "", "zoo: visitors keep to the paths " + wrong);
        check(jump == "", "zoo: visitors never jump " + jump);
        check(most >= 15 && late == 0, "zoo: many come in opening hours (" + most + " parties at once) and none after closing");
    }
}
