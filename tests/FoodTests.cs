// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The street of food (docs/rework/10, phase 12): the three restaurants, five stalls and the tables of the lokanta on the map; the plans of the three restaurants inside (a way to every place,
// nothing overlapping, every thing in the catalogue); a day in each: parties are seated, the waiter takes the order, the cook works, the plates are brought, the party eats, pays and leaves.
static class FoodTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Plans(Check);
        for (int v = 0; v < RestaurantInterior.Variants; v++) Day(Check, v);
    }

    static void Map(Action<bool, string> Check)
    {
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        int rest = 0, stalls = 0, sets = 0; bool enter = true; bool[] seen = new bool[3], kinds = new bool[5];
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.Kind == AnnexKind.Restaurant) { rest++; if (t.Enter != "restaurant:" + t.Seed) enter = false; seen[t.Seed] = true; }
            if (t.Kind == AnnexKind.Stall) { stalls++; kinds[t.Seed] = true; }
            if (t.Kind == AnnexKind.TableSet) sets++;
        }
        Check(rest == 3 && enter && seen[0] && seen[1] && seen[2], "food: three restaurants, each its own kind, each leads in");
        Check(stalls == 5 && kinds[0] && kinds[1] && kinds[2] && kinds[3] && kinds[4] && sets == 2, "food: five different street stalls and two tables under a sunshade");
        Check(Brands.Find("aurelle").Seen.Length > 0 && Brands.Find("hanabe").Seen.Length > 0 && Brands.Find("sofra").Seen.Length > 0, "food: the made-up names were searched");
        string blocked = "";
        for (int k = 0; k < 3; k++)
            for (double j = 39.3; j < 46.0; j += 0.5) foreach (double di in new[] { -0.6, 0, 0.6 }) if (!sheet.CanStand(CommerceSheet.RestaurantDoor[k] + di, j)) blocked += " " + (CommerceSheet.RestaurantDoor[k] + di) + "," + j;
        Check(blocked == "", "food: the way from the plaza to each door is free" + blocked);
        string front = "";
        for (int k = 0; k < CommerceSheet.Stalls; k++) foreach (double j in new[] { 43.6, 44.0, 44.4 }) if (!sheet.CanStand(CommerceSheet.StallI[k], j)) front += " " + k + "@" + j;
        Check(front == "", "food: one can stand in front of each stall" + front);
        Check(CommerceSheet.StallOpen(0, 12) && !CommerceSheet.StallOpen(0, 4), "food: the stalls are open by day only");
    }

    static void Plans(Action<bool, string> Check)
    {
        for (int v = 0; v < RestaurantInterior.Variants; v++)
        {
            Interior r = RestaurantInterior.Make(v);
            string name = "food: restaurant " + v + ": ";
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
            Check(noWay == "", name + "from the door one can walk to every place" + noWay);
            Check(overlap == "", name + "nothing stands in anything else or outside" + overlap);
            string stuck = "";
            foreach (RoomSpot s in r.Spots) if (!s.Sit && !r.Walkable(s.I, s.J)) stuck += " " + s.Group + s.Index;
            Check(stuck == "", name + "every place to stand on is free floor" + stuck);
            string missing = "";
            foreach (RoomThing t in r.Things)
            {
                if (AssetInteriors.IsStructure(InteriorKind.Restaurant, t.Kind)) continue;
                if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece p) { return p.Room == InteriorKind.Restaurant && p.Kind == t.Kind; })) missing += " " + t.Kind;
            }
            Check(missing == "", name + "every thing in the plan is in the catalogue" + missing);
            int tables = RestaurantInterior.TableCount(v), seats = 0;
            for (int k = 0; k < tables; k++) { seats += r.SpotsOf("t" + k).Count; if (r.SpotsOf("svc" + k).Count != 1) seats -= 100; }
            Check(tables >= 5 && seats == tables * 4, name + "every table has four seats and a place for the waiter (" + tables + " tables)");
            Check(r.SpotsOf("cook").Count >= 2 && r.SpotsOf("pass").Count >= 2 && r.SpotsOf("waiter").Count >= 1 && r.SpotsOf("host").Count == 1, name + "the kitchen, the pass, the waiters' places and the host are there");
        }
        Check(RestaurantInterior.Make(0).SpotsOf("music").Count == 1 && RestaurantInterior.Make(0).SpotsOf("bar").Count == 5 && RestaurantInterior.Make(1).SpotsOf("bar").Count == 6 && RestaurantInterior.Make(2).SpotsOf("bar").Count == 0, "food: the piano, the bar and the sushi counter have their seats");
    }

    static int Count(InteriorLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(Action<bool, string> Check, int variant)
    {
        string name = "food: restaurant " + variant + ": ";
        RestaurantLife life = new RestaurantLife(variant, 7);
        int atNight = 0, nightLooks = 0, stirring = 0, trays = 0, maxGuests = 0, seen = 0, eating = 0, maxTables = 0;
        string walk = "", jump = "";
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        double openTo = RestaurantLife.OpenTo(variant), openFrom = RestaurantLife.OpenFrom(variant);
        for (double t = 5 * 3600; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            if (hour < openFrom - 1.0 || hour >= openTo + 0.6) { nightLooks++; if (life.People.Count > 0) atNight++; }
            maxGuests = Math.Max(maxGuests, Count(life, RestaurantLife.Guest));
            int busy = 0;
            for (int k = 0; k < RestaurantInterior.TableCount(variant); k++) { int c = life.Course(k); if (c > 0) busy++; if (c == 2) eating++; }
            maxTables = Math.Max(maxTables, busy);
            foreach (RoomPerson p in life.People)
            {
                seen++;
                if ((p.Role == RestaurantLife.Cook) && p.Posture == RestaurantLife.PostureStir) stirring++;
                if (p.Role == RestaurantLife.Waiter && p.Carry == RestaurantLife.Tray) trays++;
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
                double[] was;
                if (last.TryGetValue(p.Id, out was) && Math.Abs(p.I - was[0]) + Math.Abs(p.J - was[1]) > 2.2 && !(p.Spot != null && p.Arrived)) jump += " " + p.Id + "@" + t;
                last[p.Id] = new[] { p.I, p.J };
            }
        }
        Check(atNight == 0 && nightLooks > 1000, name + "when it is shut nobody is inside (" + atNight + ")");
        Check(life.Orders >= 25 && life.Meals >= 20 && life.Bills >= 25, name + "a day of orders (" + life.Orders + "), meals served (" + life.Meals + ") and bills paid (" + life.Bills + ")");
        Check(stirring > 400 && trays > 100, name + "the cooks work the pans (" + stirring + ") and the waiters carry the plates (" + trays + ")");
        Check(eating > 2000 && maxTables >= 3, name + "tables fill up and parties eat (" + maxTables + " tables at once)");
        Check(maxGuests >= 5 && maxGuests <= RestaurantLife.MaxGuests, name + "guests come, never more than the room holds (" + maxGuests + ")");
        if (variant < 2) Check(life.Drinks >= 3, name + "somebody at the bar is given a drink (" + life.Drinks + ")");
        if (variant == 0) Check(life.Tunes >= 20, name + "the pianist plays in the evening (" + life.Tunes + ")");
        Check(walk == "" && seen > 10000, name + "nobody walks through a thing" + walk);
        Check(jump == "", name + "nobody jumps" + Cap(jump));
        RestaurantLife mid = new RestaurantLife(variant, 8);
        mid.WarmUp(90, 13.0 - 90.0 / 3600);
        Check(Count(mid, RestaurantLife.Cook) >= 2 && Count(mid, RestaurantLife.Waiter) >= 1 && Count(mid, RestaurantLife.Host) == 1 && Count(mid, RestaurantLife.Guest) >= 3, name + "looked at at one o'clock the staff and some guests are in place (" + Count(mid, RestaurantLife.Guest) + ")");
        RestaurantLife shut = new RestaurantLife(variant, 9);
        shut.WarmUp(90, 3.0);
        Check(shut.People.Count == 0, name + "at three at night it is empty");
    }
}
