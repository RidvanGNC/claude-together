// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// Map C, "Trade and food": the shopping street (nothing overlaps, nobody walks through a thing), the barber's pole and the turntable as functions of the time, the two insides (barber and
// car gallery: plans, a day of haircuts, shaves, hot towels, tea, looks, talks and deals).
static class CommerceTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        People(Check);
        Show(Check);
        Plans(Check);
        BarberDay(Check);
        GalleryDay(Check);
    }

    static CommerceSheet Sheet() { return (CommerceSheet)AnnexSheets.Get("commerce"); }

    static void Map(Action<bool, string> Check)
    {
        CommerceSheet sheet = Sheet();
        Check(sheet.Id == "commerce" && AnnexSheets.All.Count >= 6 && sheet.PlaceCount >= 2, "commerce: the map is in the list of maps");
        string bad = "";
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.I0 < 0 || t.J0 < 0 || t.I1 > sheet.Size || t.J1 > sheet.Size) bad += " outside " + t.Kind + "@" + t.I0 + "," + t.J0;
            if (sheet.OnRoad(t.CentreI, t.CentreJ) || sheet.OnRoad(t.I0, t.J0) || sheet.OnRoad(t.I1, t.J1)) bad += " on a road " + t.Kind + "@" + t.I0 + "," + t.J0;
            AnnexGround g = sheet.GroundAt((int)t.CentreI, (int)t.CentreJ);
            if (t.Solid && t.Kind != AnnexKind.ParkedCar && t.Kind != AnnexKind.ShowCar && (g == AnnexGround.Water || g == AnnexGround.Road)) bad += " on " + g + " " + t.Kind + "@" + t.I0 + "," + t.J0;
        }
        Check(bad == "", "commerce: nothing stands off the map, on a road or on the water" + bad);
        string overlap = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing p = all[a], q = all[b];
                if (!p.Solid || !q.Solid) continue;
                if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        Check(overlap == "", "commerce: nothing solid stands in anything else" + overlap);
        int barbers = 0, galleries = 0, poles = 0, showcars = 0; bool enter = true;
        foreach (AnnexThing t in all)
        {
            if (t.Kind == AnnexKind.Barber) { barbers++; if (t.Enter != "barber:0") enter = false; }
            if (t.Kind == AnnexKind.Gallery) { galleries++; if (t.Enter != "gallery:0") enter = false; }
            if (t.Kind == AnnexKind.BarberPole) poles++;
            if (t.Kind == AnnexKind.ShowCar) showcars++;
        }
        Check(barbers == 1 && galleries == 1 && poles == 1 && showcars >= 4 && enter, "commerce: one barber with its pole and one car gallery with cars outside, both lead in (" + showcars + ")");
        Check(Brands.Find("valtessa") != null && Brands.Find("dorvane") != null && Brands.Find("valtessa").Seen.Length > 0 && Brands.Find("dorvane").Seen.Length > 0, "commerce: the made-up brands are there and were searched");
        string blocked = "";
        for (double j = 45.0; j < 46.9; j += 0.5) foreach (double i in new[] { 13.2, 14.0, 33.0, 33.6 }) if (!sheet.CanStand(i, j)) blocked += " " + i + "," + j;
        Check(blocked == "", "commerce: the way from the street to both doors is free" + blocked);
    }

    static void People(Action<bool, string> Check)
    {
        CommerceSheet sheet = Sheet();
        IList<AnnexWalker> w = sheet.Walkers;
        string bad = ""; int looks = 0;
        for (double t = 0; t < 86400; t += 20)
            foreach (AnnexWalker k in w)
            {
                if (k.Away(t)) continue;
                AnnexMover m = k.At(t); looks++;
                if (!sheet.CanStand(m.I, m.J) && bad.Length < 100) bad += " (" + m.I.ToString("0.0") + "," + m.J.ToString("0.0") + ")@" + (int)(t / 3600);
            }
        Check(w.Count >= 8 && looks > 5000 && bad == "", "commerce: " + w.Count + " people walk and nobody through a thing, a road or the water (" + looks + " looks)" + bad);
        int night = 0; foreach (AnnexWalker k in w) if (!k.Away(2 * 3600.0)) night++;
        Check(night == 0, "commerce: nobody is out at two at night");
    }

    static void Show(Action<bool, string> Check)
    {
        bool dark = true, turns = true; int spun = 0, last = CommerceShow.Turn(0);
        for (double t = 0; t < 86400; t += 0.5)
        {
            if (t < 8.9 * 3600 && CommerceShow.Pole(t) != 0) dark = false;
            int tn = CommerceShow.Turn(t);
            if (tn < 0 || tn > 3) turns = false;
            if (tn != last) { spun++; if ((tn - last + 4) % 4 != 1) turns = false; last = tn; }
        }
        double p0 = CommerceShow.Pole(11 * 3600.0), p1 = CommerceShow.Pole(11 * 3600.0 + 2.0);
        Check(dark && Math.Abs(CommerceShow.Pole(3 * 3600.0)) < 1e-9 && Math.Abs(p0 - p1) > 1e-6, "commerce: the barber's pole stands still when the shop is shut and turns when it is open");
        Check(turns && spun > 20000, "commerce: the plate turns a quarter at a time, always the same way (" + spun + ")");
        bool lanes = true;
        CommerceSheet sheet = Sheet();
        for (int k = 0; k < CommerceShow.RoadCars; k++) for (double t = 0; t < 3000; t += 7) { SiteCar c = CommerceShow.RoadCar(k, t); if (c.Visible && !sheet.OnRoad(c.I < 0 ? 40 : c.I, c.J)) lanes = false; }
        Check(lanes, "commerce: the cars of the road keep to the road");
    }

    static void Plans(Action<bool, string> Check)
    {
        CityBuilding b = new CityBuilding(); b.Kind = 5;
        foreach (InteriorKind kind in new[] { InteriorKind.Barber, InteriorKind.Gallery })
        {
            Interior r = AssetInteriors.Plan(kind, 0);
            string name = kind.ToString().ToLowerInvariant();
            string noWay = "", overlap = "";
            if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind + "@" + p.I0 + "," + p.J0;
                for (int c = a + 1; c < r.Things.Count; c++)
                {
                    RoomThing q = r.Things[c];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
                }
            }
            Check(noWay == "", "commerce: " + name + ": from the door one can walk to every place" + noWay);
            Check(overlap == "", "commerce: " + name + ": nothing stands in anything else or outside" + overlap);
            string stuck = "";
            foreach (RoomSpot s in r.Spots) if (!s.Sit && !r.Walkable(s.I, s.J)) stuck += " " + s.Group + s.Index;
            Check(stuck == "", "commerce: " + name + ": every place to stand on is free floor" + stuck);
            string missing = "";
            foreach (RoomThing t in r.Things)
            {
                if (AssetInteriors.IsStructure(kind, t.Kind)) continue;
                if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece p) { return p.Room == kind && p.Kind == t.Kind; })) missing += " " + t.Kind;
            }
            Check(missing == "", "commerce: " + name + ": every thing in the plan is in the catalogue" + missing);
        }
        Interior bar = BarberInterior.Make(), gal = GalleryInterior.Make();
        Check(bar.SpotsOf("chair0").Count == 1 && bar.SpotsOf("barber2").Count == 1 && bar.SpotsOf("wait").Count == 5 && bar.SpotsOf("wash").Count >= 1, "commerce: the barber has three chairs, a basin and a waiting corner");
        Check(gal.SpotsOf("look").Count == 8 && gal.SpotsOf("sales").Count == 8 && gal.SpotsOf("salesdesk").Count >= 1 && gal.SpotsOf("mech").Count >= 1, "commerce: the gallery has places by every car, a sales office and a service corner");
    }

    static int Count(InteriorLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Moves(InteriorLife life, double t, ref string walk, ref string jump, Dictionary<int, double[]> last)
    {
        foreach (RoomPerson p in life.People)
        {
            if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
            double[] was;
            if (last.TryGetValue(p.Id, out was) && Math.Abs(p.I - was[0]) + Math.Abs(p.J - was[1]) > 2.2 && !(p.Spot != null && p.Arrived)) jump += " " + p.Id + "@" + t;
            last[p.Id] = new[] { p.I, p.J };
        }
    }

    static void BarberDay(Action<bool, string> Check)
    {
        BarberLife life = new BarberLife(7);
        int atNight = 0, nightLooks = 0, cutting = 0, shaving = 0, towel = 0, working = 0, busyMax = 0, seen = 0;
        string walk = "", jump = "";
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        for (double t = 5 * 3600; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            if (hour < 8.5 || hour >= 20.8) { nightLooks++; if (life.People.Count > 0) atNight++; }
            int customers = Count(life, BarberLife.Customer);
            busyMax = Math.Max(busyMax, customers);
            foreach (RoomPerson p in life.People)
            {
                seen++;
                if (p.Role == BarberLife.Barber)
                {
                    if (p.Posture == BarberLife.PostureCut) cutting++;
                    if (p.Posture == BarberLife.PostureRazor) shaving++;
                    if (p.Posture == BarberLife.PostureTowel) towel++;
                    if (p.Posture != 0) working++;
                }
            }
            Moves(life, t, ref walk, ref jump, last);
        }
        Check(atNight == 0 && nightLooks > 1000, "commerce: barber: at night nobody is in the shop (" + atNight + ")");
        Check(life.Cuts >= 15 && life.Shaves >= 3 && life.Washes >= 3 && life.Teas >= 3 && life.Paid >= 15, "commerce: barber: a day of haircuts (" + life.Cuts + "), shaves (" + life.Shaves + "), washes (" + life.Washes + "), tea (" + life.Teas + ") and payments (" + life.Paid + ")");
        Check(cutting > 200 && shaving > 50 && towel > 50, "commerce: barber: the barbers cut, shave and hold the hot towel (" + cutting + "/" + shaving + "/" + towel + ")");
        Check(busyMax <= BarberLife.MaxWaiting + 3 && busyMax >= 3, "commerce: barber: customers come and wait their turn, never more than the room holds (" + busyMax + ")");
        Check(walk == "" && seen > 10000, "commerce: barber: nobody walks through a thing" + walk);
        Check(jump == "", "commerce: barber: nobody jumps" + Cap(jump));
        BarberLife mid = new BarberLife(8);
        mid.WarmUp(90, 11.0 - 90.0 / 3600);
        Check(Count(mid, BarberLife.Barber) >= 2 && Count(mid, BarberLife.Owner) == 1, "commerce: barber: looked at at eleven the barbers and the owner are in place");
        BarberLife shut = new BarberLife(9);
        shut.WarmUp(90, 3.0);
        Check(shut.People.Count == 0, "commerce: barber: at three at night it is empty");
    }

    static void GalleryDay(Action<bool, string> Check)
    {
        GalleryLife life = new GalleryLife(7);
        int atNight = 0, nightLooks = 0, seen = 0, maxCust = 0, salesAtCar = 0;
        string walk = "", jump = "";
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        for (double t = 5 * 3600; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            if (hour < 8.5 || hour >= 19.8) { nightLooks++; if (life.People.Count > 0) atNight++; }
            maxCust = Math.Max(maxCust, Count(life, GalleryLife.Customer));
            seen += life.People.Count;
            Moves(life, t, ref walk, ref jump, last);
        }
        Check(atNight == 0 && nightLooks > 1000, "commerce: gallery: at night nobody is in the showroom (" + atNight + ")");
        Check(life.Looks >= 15 && life.Reads >= 5 && life.Talks >= 5 && life.Deals >= 2 && life.Coffees >= 3, "commerce: gallery: a day of looks (" + life.Looks + "), brochures (" + life.Reads + "), talks (" + life.Talks + "), deals (" + life.Deals + ") and coffee (" + life.Coffees + ")");
        Check(maxCust >= 3 && maxCust <= GalleryLife.MaxCustomers, "commerce: gallery: customers come, never more than the room holds (" + maxCust + ")");
        Check(walk == "" && seen > 10000, "commerce: gallery: nobody walks through a thing" + walk);
        Check(jump == "", "commerce: gallery: nobody jumps" + Cap(jump));
        GalleryLife mid = new GalleryLife(8);
        mid.WarmUp(90, 11.0 - 90.0 / 3600);
        Check(Count(mid, GalleryLife.Sales) >= 2 && Count(mid, GalleryLife.Reception) == 1 && Count(mid, GalleryLife.Mechanic) == 1, "commerce: gallery: looked at at eleven the staff are in place");
        GalleryLife shut = new GalleryLife(9);
        shut.WarmUp(90, 3.0);
        Check(shut.People.Count == 0, "commerce: gallery: at three at night it is empty");
    }
}
