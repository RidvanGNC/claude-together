// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The gated sites: walls with gates, houses and garages that can be entered, pools with swimmers, the cars that drive in and out and the barrier and doors that open for them, the people.
static class SiteTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Layout(Check);
        Motion(Check);
        Houses(Check);
        Garages(Check);
    }

    static SitesSheet Sheet() { return (SitesSheet)AnnexSheets.Get("sites"); }

    static bool Inside(AnnexThing t, double i, double j, double m) { return i > t.I0 - m && i < t.I1 + m && j > t.J0 - m && j < t.J1 + m; }

    static void Layout(Action<bool, string> Check)
    {
        SitesSheet sheet = Sheet();
        Check(sheet.Id == "sites" && AnnexSheets.All.Count >= 3, "sites: the map is in the list of maps");
        string bad = "";
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.I0 < 0 || t.J0 < 0 || t.I1 > sheet.Size || t.J1 > sheet.Size) bad += " outside " + t.Kind + "@" + t.I0 + "," + t.J0;
            if (sheet.OnRoad(t.CentreI, t.CentreJ) || sheet.OnRoad(t.I0, t.J0) || sheet.OnRoad(t.I1, t.J1)) bad += " on a road " + t.Kind + "@" + t.I0 + "," + t.J0;
            AnnexGround g = sheet.GroundAt((int)t.CentreI, (int)t.CentreJ);
            if (t.Solid && (g == AnnexGround.Water || g == AnnexGround.Road || g == AnnexGround.Asphalt)) bad += " on " + g + " " + t.Kind + "@" + t.I0 + "," + t.J0;
        }
        Check(bad == "", "sites: nothing stands off the map, on a road, on the water or on an inner road" + bad);
        string overlap = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing p = all[a], q = all[b];
                if (!p.Solid || !q.Solid) continue;
                if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        Check(overlap == "", "sites: nothing solid stands in anything else" + overlap);
        // every site has a wall round it with one gate, a guard house and a barrier in it
        string walls = "";
        for (int site = 0; site < 3; site++)
        {
            double[] w = SitesSheet.Walls(site);
            int houses = 0, barriers = 0, pieces = 0;
            foreach (AnnexThing t in all)
            {
                if (t.Kind == AnnexKind.Gatehouse && t.CentreI > w[0] - 2 && t.CentreI < w[2] + 2 && t.CentreJ > w[1] - 1 && t.CentreJ < w[3] + 3) houses++;
                if (t.Kind == AnnexKind.Barrier && (t.Seed >> 1) == site) barriers++;
                if (t.Kind == AnnexKind.SiteWall && (t.Seed >> 1) == site) pieces++;
            }
            if (houses != 1 || barriers != 1 || pieces != 5) walls += " site " + site + ": " + houses + "/" + barriers + "/" + pieces;
        }
        Check(walls == "", "sites: each site has five stretches of wall, one guard house and one barrier" + walls);
        // the gate is open ground: a car can drive through it
        string gates = "";
        for (int site = 0; site < 3; site++)
        {
            SiteRoute r = sheet.Routes[site];
            double[] w = SitesSheet.Walls(site);
            foreach (AnnexThing t in all) if (t.Kind == AnnexKind.SiteWall && t.Solid && Inside(t, r.GateI, (w[5] + w[6]) / 2, 0.3) && Inside(t, r.GateI, (w[5] + w[6]) / 2 + 0.5, 0.0)) gates += " blocked " + site;
        }
        Check(gates == "", "sites: the gate of each site is a gap in its wall" + gates);
        // pools: water on the ground, deck round it, loungers at its side, enough water to swim in
        string pools = "";
        foreach (SitePool p in sheet.Pools)
        {
            for (int i = (int)p.I0; i < (int)p.I1; i++) for (int j = (int)p.J0; j < (int)p.J1; j++) if (sheet.GroundAt(i, j) != AnnexGround.Water) pools += " dry " + i + "," + j;
            if (sheet.GroundAt((int)p.I0 - 1, (int)p.J0 + 1) != AnnexGround.Deck) pools += " no deck at " + p.I0 + "," + p.J0;
            if ((p.I1 - p.I0) * (p.J1 - p.J0) < 12) pools += " tiny " + p.I0;
        }
        Check(sheet.Pools.Count == 5 && pools == "", "sites: five pools, each water with a deck round it (" + sheet.Pools.Count + ")" + pools);
        int courts = 0, playgrounds = 0, trees = 0, lamps = 0;
        foreach (AnnexThing t in all) { if (t.Kind == AnnexKind.Court) courts++; if (t.Kind == AnnexKind.Playground) playgrounds++; if (t.Kind == AnnexKind.Tree) trees++; if (t.Kind == AnnexKind.Lamp) lamps++; }
        Check(courts == 2 && playgrounds == 3 && trees > 40 && lamps >= 12, "sites: two tennis courts, three playgrounds, trees and lamps (" + courts + "/" + playgrounds + "/" + trees + "/" + lamps + ")");
        // the ground the sites are made of: lawn inside the walls, an inner road to each gate
        Check(sheet.GroundAt(10, 10) == AnnexGround.Lawn && sheet.GroundAt(30, 23) == AnnexGround.Asphalt && sheet.GroundAt(48, 20) == AnnexGround.Road && sheet.GroundAt(10, 48) == AnnexGround.Road, "sites: lawn, inner road and the two crossing roads are where they should be");
        // the court is blue and has lines; the walkers never walk into the water or a court wall
        int bluest = 0;
        foreach (double[] c in sheet.Courts) if (sheet.GroundAt((int)c[0] + 1, (int)c[1] + 1) == AnnexGround.Court) bluest++;
        Check(bluest == 2, "sites: the courts lie on court ground");
    }

    static void Motion(Action<bool, string> Check)
    {
        SitesSheet sheet = Sheet();
        // the people: nobody in the water, on a road, or in anything solid
        string bad = ""; int looks = 0;
        for (double t = 0; t < 24 * 3600; t += 20)
            foreach (AnnexWalker w in sheet.Walkers)
            {
                if (w.Away(t)) continue;
                AnnexMover m = w.At(t); looks++;
                AnnexGround g = sheet.GroundAt((int)Math.Floor(m.I), (int)Math.Floor(m.J));
                if (g == AnnexGround.Water || g == AnnexGround.Road || g == AnnexGround.Asphalt) bad += " " + g + "@" + m.I.ToString("0.0") + "," + m.J.ToString("0.0");
                foreach (AnnexThing th in sheet.Things) if (th.Solid && Inside(th, m.I, m.J, 0.05)) bad += " in " + th.Kind + "@" + m.I.ToString("0.0") + "," + m.J.ToString("0.0");
                if (bad.Length > 400) break;
            }
        Check(looks > 3000 && bad == "", "sites: over a day nobody walks into the water, onto a road or through a thing (" + looks + " looks)" + bad);
        // the cars: they keep to the roads of their site, never through anything solid, and never touch each other
        string cars = "";
        for (int site = 0; site < 3; site++)
        {
            SiteRoute r = sheet.Routes[site];
            double len = SiteShow.Length(r.In);
            for (int which = 0; which < 2; which++)
                for (double s = 0; s <= len; s += 0.25)
                {
                    // find the time at which the car is s along: the slots are fixed, so look at the car at that progress
                    double[][] way = SiteShow.Laned(r.In, which == 1);
                    AnnexMover m = AnnexShow.Along(way, s / len);
                    foreach (AnnexThing th in sheet.Things)
                    {
                        if (!th.Solid) continue;
                        bool atEnd = s > len - 1.6;
                        if (th.Kind == AnnexKind.Garage && atEnd) continue;
                        if (Inside(th, m.I, m.J, 0.4)) cars += " site " + site + " hits " + th.Kind + "@" + th.I0 + "," + th.J0 + " at " + s.ToString("0.0");
                    }
                    AnnexGround g = sheet.GroundAt((int)Math.Floor(m.I), (int)Math.Floor(m.J));
                    if (g != AnnexGround.Road && g != AnnexGround.Asphalt && g != AnnexGround.Grass && g != AnnexGround.Pavement && g != AnnexGround.Lawn) cars += " site " + site + " on " + g + " at " + s.ToString("0.0");
                    if (cars.Length > 300) break;
                }
        }
        Check(cars == "", "sites: the way of every car runs on roads and through the gate, never through a thing" + cars);
        string touch = "";
        double worst = 99;
        for (double t = 0; t < 4 * 3600 && touch.Length < 200; t += 0.5)
        {
            List<SiteCar> list = new List<SiteCar>();
            for (int k = 0; k < SiteShow.RoadCars; k++) list.Add(SiteShow.RoadCar(k, t));
            for (int site = 0; site < 3; site++) for (int which = 0; which < 2; which++) { SiteCar c = SiteShow.SiteCarAt(site, which, t); if (c.Visible) list.Add(c); }
            for (int a = 0; a < list.Count; a++)
                for (int b = a + 1; b < list.Count; b++)
                {
                    double dx = Math.Abs(list[a].I - list[b].I), dy = Math.Abs(list[a].J - list[b].J);
                    double hx = (list[a].Axis == 0 ? 0.7 : 0.35) + (list[b].Axis == 0 ? 0.7 : 0.35), hy = (list[a].Axis == 0 ? 0.35 : 0.7) + (list[b].Axis == 0 ? 0.35 : 0.7);
                    double gap = Math.Max(dx - hx, dy - hy);                       // negative: the cars overlap
                    if (gap < worst) worst = gap;
                    if (gap < 0.05) touch += " " + (t / 60).ToString("0.0") + "min " + a + "/" + b + " " + gap.ToString("0.00");
                }
        }
        Check(touch == "", "sites: over four hours no two cars touch (closest gap " + worst.ToString("0.00") + ")" + touch);
        // the barrier: shut with no car near, up when one comes, and the garage door follows the car
        double shutSeen = 1, upSeen = 0, doorShut = 1, doorUp = 0;
        bool smooth = true; double prev = 0;
        for (double t = 0; t < Math.Max(SiteShow.Cycle * 2, 400); t += 0.25)
            for (int site = 0; site < 3; site++)
            {
                double b = SiteShow.Barrier(site, t), d = SiteShow.GarageOpen(site, t);
                if (b < 0 || b > 1 || d < 0 || d > 1) smooth = false;
                shutSeen = Math.Min(shutSeen, b); upSeen = Math.Max(upSeen, b); doorShut = Math.Min(doorShut, d); doorUp = Math.Max(doorUp, d);
                if (site == 0) { if (Math.Abs(b - prev) > 0.6) smooth = false; prev = b; }
            }
        Check(shutSeen < 0.01 && upSeen > 0.99 && doorShut < 0.01 && doorUp > 0.99 && smooth, "sites: the barrier and the garage doors rise for a car and fall again, smoothly (" + shutSeen.ToString("0.00") + "/" + upSeen.ToString("0.00") + "/" + doorShut.ToString("0.00") + "/" + doorUp.ToString("0.00") + "/" + smooth + ")");
        // the swimmers stay in the water; at night nobody swims; a lounger is used by day
        string swim = "";
        foreach (SitePool p in sheet.Pools)
            for (double t = 0; t < 3600 * 24; t += 7)
            {
                double hour = (t / 3600.0) % 24;
                int n = SiteShow.Swimmers(p, hour);
                if (hour < 9 && n != 0) swim += " night swimmers";
                for (int k = 0; k < n; k++)
                {
                    AnnexMover m = SiteShow.Swimmer(p, k, t);
                    if (m.I < p.I0 + 0.3 || m.I > p.I1 - 0.3 || m.J < p.J0 + 0.3 || m.J > p.J1 - 0.3) swim += " out " + p.I0 + ":" + k + "@" + m.I.ToString("0.0") + "," + m.J.ToString("0.0");
                }
                if (swim.Length > 300) break;
            }
        Check(swim == "", "sites: swimmers stay in their pool and nobody swims at night" + swim);
        int lying = 0;
        foreach (SitePool p in sheet.Pools) for (int k = 0; k < p.Loungers.Count; k++) if (SiteShow.Lying(p, k, 13)) lying++;
        bool nightLie = false;
        foreach (SitePool p in sheet.Pools) for (int k = 0; k < p.Loungers.Count; k++) if (SiteShow.Lying(p, k, 2)) nightLie = true;
        Check(lying > 5 && !nightLie, "sites: loungers are used at noon (" + lying + ") and not at night");
        // the ball flies between the players inside the court
        string ball = "";
        foreach (double[] c in sheet.Courts)
            for (double t = 0; t < 120; t += 0.1)
            {
                AnnexMover m = SiteShow.Ball(c, t);
                if (m.I < c[0] || m.I > c[2] || m.J < c[1] || m.J > c[3] || m.Z < 0 || m.Z > 25) ball += " " + c[0] + "@" + t.ToString("0.0");
            }
        Check(ball == "", "sites: the ball stays over its court" + ball);
    }

    static void Houses(Action<bool, string> Check)
    {
        SitesSheet sheet = Sheet();
        string bad = "";
        foreach (ApartmentDesign d in Apartments.Villas) { string v = d.Plan.Validate(); if (v != "") bad += " " + d.Name + ": " + v; }
        Check(bad == "" && Apartments.Villas.Length == 3, "sites: the three designs of villa have sound plans" + bad);
        int villas = 0; bool sized = true, enter = true;
        foreach (AnnexThing t in sheet.Things)
            if (t.Kind == AnnexKind.Villa)
            {
                villas++;
                ApartmentDesign d = Apartments.Get(Apartments.VillaBase + t.Seed);
                if (Math.Abs(t.I1 - t.I0 - d.Plan.Width) > 1e-6 || Math.Abs(t.J1 - t.J0 - d.Plan.Depth) > 1e-6) sized = false;
                if (t.Enter == null || !t.Enter.StartsWith("home:")) enter = false;
            }
        Check(villas == 5 && sized && enter, "sites: five villas stand on the map with the size of their plan, each with a way in (" + villas + ")");
        string noWay = "", overlap = "", door = "";
        for (int style = 0; style < 3; style++)
        {
            int key = Apartments.Key(Apartments.VillaBase + style, 0);
            Interior r = HomeInterior.Flat(key);
            if (!r.SideDoor || !r.Walkable(r.InI, r.InJ)) door += " " + key;
            if (r.Portals.Exists(delegate(RoomPortal p) { return p.Door; })) door += " portal " + key;
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + key + ":" + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing p = r.Things[a], q = r.Things[b];
                    if (!p.Solid || !q.Solid || (p.Kind == HomeThing.Partition && q.Kind == HomeThing.Partition)) continue;
                    if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6 && p.Z0 < q.Z1 - 1e-6 && q.Z0 < p.Z1 - 1e-6) overlap += " " + key + ":" + p.Kind + "/" + q.Kind;
                }
            int beds = 0, sofas = 0, cookers = 0, baths = 0;
            foreach (RoomThing t in r.Things) { if (t.Part != 0) continue; if (t.Kind == HomeThing.Bed || t.Kind == HomeThing.SingleBed) beds++; if (t.Kind == HomeThing.Sofa) sofas++; if (t.Kind == HomeThing.Stove) cookers++; if (t.Kind == HomeThing.Bath) baths++; }
            if (beds != 2 || sofas != 1 || cookers != 1 || baths != 1) door += " furniture " + key + ":" + beds + sofas + cookers + baths;
        }
        Check(door == "", "sites: a villa has its front door in the right wall, two beds, a sofa, a cooker and a bath" + door);
        Check(noWay == "", "sites: from the front door one can walk to every place of every villa" + noWay);
        Check(overlap == "", "sites: nothing solid stands in anything else in a villa" + overlap);
        // the plan: two bedrooms, a bath, a living room, a kitchen and a hall, and the door to the outside
        BuildingPlan plan = Apartments.Villas[0].Plan;
        int outside = 0; foreach (PlanDoor dr in plan.Doors) if (dr.B == -1) outside++;
        Check(plan.Rooms.Count == 6 && outside == 1 && plan.Floors == 1, "sites: a villa plan is one floor of six rooms with one door to the garden");
        // a day in a villa: nobody through the furniture, the working are away
        string walk = ""; int seen = 0;
        for (int style = 0; style < 3; style++)
        {
            int key = Apartments.Key(Apartments.VillaBase + style, 0);
            HomeLife life = new HomeLife(key, 31 + style);
            for (double t = 0; t < 24 * 3600; t += 0.5)
            {
                life.Step(0.5, t / 3600.0);
                foreach (RoomPerson p in life.People) { seen++; if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " " + key; }
            }
        }
        Check(seen > 500 && walk == "", "sites: over a day nobody walks through the furniture of a villa (" + seen + " looks)" + walk);
    }

    static void Garages(Action<bool, string> Check)
    {
        SitesSheet sheet = Sheet();
        int garages = 0; bool enter = true;
        foreach (AnnexThing t in sheet.Things)
            if (t.Kind == AnnexKind.Garage) { garages++; if (t.Enter != "garage:" + t.Seed) enter = false; }
        Check(garages == 4 && enter, "sites: four garages with their own way in (" + garages + ")");
        string noWay = "", overlap = "", spots = "";
        for (int bays = 1; bays <= 4; bays++)
        {
            Interior r = GarageInterior.Make(bays);
            if (!r.Walkable(r.InI, r.InJ)) noWay += " door " + bays;
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + bays + ":" + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + bays + ":" + p.Kind;
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing q = r.Things[b];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + bays + ":" + p.Kind + "/" + q.Kind;
                }
            }
            int cars = 0; foreach (RoomThing t in r.Things) if (t.Kind == GarageThing.Car) cars++;
            if (cars != bays) spots += " cars " + bays + ":" + cars;
            if (r.SpotsOf("bench").Count < 2 || r.SpotsOf("car").Count != bays || r.SpotsOf("shelf").Count < 1) spots += " spots " + bays;
        }
        Check(noWay == "", "sites: in a garage one can walk from the door to every place" + noWay);
        Check(overlap == "", "sites: nothing in a garage stands in anything else or outside it" + overlap);
        Check(spots == "", "sites: a garage has a car for every bay, a bench, shelves and a place by every car" + spots);
        // life: people potter in the morning and evening, nobody in the working day, nobody through a thing
        string walk = ""; int seen = 0, busy = 0, jobs = 0;
        for (int bays = 1; bays <= 4; bays++)
        {
            GarageLife life = new GarageLife(bays, 90 + bays);
            for (double t = 0; t < 24 * 3600; t += 0.5)
            {
                double hour = t / 3600.0;
                life.Step(0.5, hour);
                if (hour >= 13.5 && hour < 15.5 && life.People.Exists(delegate(RoomPerson p) { return !p.Leaving; })) walk += " somebody at two " + bays;
                foreach (RoomPerson p in life.People)
                {
                    seen++;
                    if (hour >= 17.5 && hour < 21) busy++;
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " through " + bays + "@" + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
                }
            }
            jobs += life.Jobs;
        }
        Check(seen > 1000 && busy > 300 && jobs > 40 && walk == "", "sites: in a garage somebody potters in the evening (" + seen + " looks, " + jobs + " jobs) and nobody walks through a thing" + walk);
        GarageLife eve = new GarageLife(2, 3);
        eve.WarmUp(90, 18.5 - 90.0 / 3600);
        Check(eve.People.Count >= 1, "sites: a garage looked at in the evening is not empty");
        // a whole garage can be looked up in the catalogue of the furnishings
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.Garage) known++;
        Check(known == 10, "sites: the garage's furnishings are in the catalogue (" + known + ")");
    }
}
