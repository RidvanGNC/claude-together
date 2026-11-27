// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the insides of the buildings: the plans (nothing over another, a way to every place) and a day in each (people come, are served, leave; nobody walks through things).
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class InteriorTests
{
    public static void Run(Action<bool, string> Check)
    {
        Interior bank = BankInterior.Make();
        bool inside = bank.Things.All(t => t.I0 >= -0.01 && t.J0 >= -0.01 && t.I1 <= bank.W + 0.01 && t.J1 <= bank.D + 0.01 && t.I1 > t.I0 && t.J1 > t.J0);
        string overlap = "";
        for (int a = 0; a < bank.Things.Count; a++)
            for (int b = a + 1; b < bank.Things.Count; b++)
            {
                RoomThing x = bank.Things[a], y = bank.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) overlap += " " + x.Kind + "/" + y.Kind;
            }
        bool walls = bank.Walls.All(w => w.A >= 0 && w.B <= (w.North ? bank.W : bank.D) && w.B > w.A);
        Check(inside && overlap == "" && walls, "interior: everything in the bank stands inside it, nothing solid stands in another, the wall things are on their walls" + overlap);

        string noWay = "";
        foreach (RoomSpot s in bank.Spots)
        {
            if (!bank.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (s.Group != "teller" && s.Group != "adviser" && s.Group != "boss" && bank.Path(bank.DoorI, bank.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        bool doorOpen = bank.Walkable(bank.DoorI, bank.D - 0.25);
        List<RoomSpot> guards = bank.SpotsOf("guard");
        for (int k = 0; k < guards.Count; k++) if (bank.Path(guards[k].FromI, guards[k].FromJ, guards[(k + 1) % guards.Count].FromI, guards[(k + 1) % guards.Count].FromJ) == null) noWay += " round" + k;
        Check(doorOpen && noWay == "", "interior: from the door of the bank there is a way to every place customers use, and the guard's round is whole" + noWay);

        // an hour in the bank
        BankLife life = new BankLife(5);
        bool clean = true, called = true, vaultSeen = false; string why = "";
        int lastCalled = 0, most = 0, atms = 0, advised = 0;
        Dictionary<int, double> since = new Dictionary<int, double>();
        double longest = 0;
        for (int step = 0; step < 36000; step++)
        {
            life.Step(0.1, 10.0);
            most = Math.Max(most, life.People.Count);
            if (life.VaultOpen > 0.99) vaultSeen = true;
            if (life.CalledTicket != lastCalled)
            {
                if (lastCalled != 0 && life.CalledTicket < lastCalled && lastCalled < 900) { called = false; why += " called " + life.CalledTicket + " after " + lastCalled; }
                lastCalled = life.CalledTicket;
            }
            foreach (RoomPerson p in life.People)
            {
                if (p.State == "atm" && p.Arrived) atms++;
                if (p.State == "advice" && p.Arrived) advised++;
                if (p.Role != BankLife.Customer) continue;
                if (!since.ContainsKey(p.Id)) since[p.Id] = life.Time;
                longest = Math.Max(longest, life.Time - since[p.Id]);
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) > 0.8) { clean = false; why = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State; }
                if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) { clean = false; why = " outside"; }
            }
            int sitting = life.People.Count(p => p.Sitting && p.Spot != null);
            if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) { clean = false; why = " two on one place"; }
        }
        Check(clean && called, "interior: in an hour nobody walks through a thing, leaves the room or shares a place, and the numbers are called in order" + why);
        Check(life.Served >= 120 && atms > 0 && advised > 0 && most >= 12 && longest < 420, "interior: the bank serves its customers (" + life.Served + " at the windows, " + most + " people at the most, the longest visit " + Math.Round(longest) + " s)");
        Check(vaultSeen && life.VaultVisits >= 20 && life.People.Count(p => p.Role != BankLife.Customer) == 9, "interior: the officer opens the vault and goes in (" + life.VaultVisits + " times), the staff stay");
        BankLife night = new BankLife(8);
        int nightAtm = 0; for (int step = 0; step < 6000; step++) { night.Step(0.1, 23.0); if (night.People.Any(p => p.State == "atm" && p.Arrived)) nightAtm++; }
        Check(nightAtm > 0 && night.CalledTicket == 0, "interior: at night people only come to the cash machines");
        BankLife one = new BankLife(3), two = new BankLife(3);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "interior: the same seed gives the same day");
        Market(Check);
        Library(Check);
    }

    static void Library(Action<bool, string> Check)
    {
        Interior hall = LibraryInterior.Make();
        string wrong = "";
        foreach (RoomThing t in hall.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > hall.W + 0.01 || t.J1 > hall.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < hall.Things.Count; a++)
            for (int b = a + 1; b < hall.Things.Count; b++)
            {
                RoomThing x = hall.Things[a], y = hall.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in hall.Walls) if (w.A < 0 || w.B > (w.North ? hall.W : hall.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        Check(wrong == "", "library: everything stands inside it, nothing solid stands in another, the wall things are on their walls" + wrong);

        string noWay = "";
        foreach (RoomSpot s in hall.Spots)
        {
            if (s.Group == "desk") continue;
            if (!hall.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (hall.Path(hall.DoorI, hall.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        Check(noWay == "" && hall.SpotsOf("table").Count == LibraryInterior.Tables * 4 && hall.SpotsOf("carrel").Count == LibraryInterior.Carrels, "library: from the door there is a way to every place" + noWay);

        // three hours in the library
        int borrowed = 0, returned = 0, put = 0, shelved = 0, read = 0, most = 0, children = 0; double longest = 0; bool clean = true; string why = ""; HashSet<string> used = new HashSet<string>(); HashSet<string> seats = new HashSet<string>();
        for (int seed = 1; seed <= 3; seed++)
        {
            LibraryLife life = new LibraryLife(seed);
            Dictionary<int, double> since = new Dictionary<int, double>();
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 14.0);
                most = Math.Max(most, life.People.Count(p => p.Role == LibraryLife.Reader));
                children = Math.Max(children, life.People.Count(p => p.Role == LibraryLife.Child));
                foreach (RoomPerson p in life.People)
                {
                    if (p.Role == LibraryLife.Reader || p.Role == LibraryLife.Child)
                    {
                        if (!since.ContainsKey(p.Id)) since[p.Id] = life.Time;
                        longest = Math.Max(longest, life.Time - since[p.Id]);
                        if (p.Arrived && p.Spot != null) { used.Add(p.Spot.Group); if (p.Spot.Group == "table") seats.Add(p.Spot.Index.ToString()); }
                        if ((p.Role == LibraryLife.Child) != p.Kid || (p.Kid && p.Spot != null && p.Spot.Group != "kids")) { clean = false; why = " a child out of its corner"; }
                    }
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 0.9) { clean = false; why = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State; }
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) { clean = false; why = " outside"; }
                }
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) { clean = false; why = " two on one place"; }
            }
            borrowed += life.Borrowed; returned += life.Returned; put += life.PutBack; shelved += life.Shelved; read += life.Read;
            if (life.People.Count(p => p.Role == LibraryLife.Librarian || p.Role == LibraryLife.Shelver) != 3) { clean = false; why += " staff gone"; }
        }
        Check(clean, "library: in an hour nobody walks through a thing, leaves the room or shares a place, children stay in their corner and the staff stay" + why);
        Check(borrowed >= 150 && returned >= 60 && put >= 100 && read >= 300 && most >= 8 && children >= 2 && longest < 320,
            "library: people read, borrow, return and put back books (" + read + " sittings, " + borrowed + " borrowed, " + returned + " returned, " + put + " put back, " + most + " readers at the most, the longest visit " + Math.Round(longest) + " s)");
        string[] all = { "return", "catalog", "magazine", "stack", "case", "table", "carrel", "lounge", "loan", "kids" };
        Check(all.All(g => used.Contains(g)) && seats.Count == LibraryInterior.Tables * 4 && shelved >= 150, "library: every part of it is used, every chair at the tables is sat on, and the staff put books away (" + shelved + ")");
        LibraryLife late = new LibraryLife(4); int quiet = 0;
        for (int step = 0; step < 18000; step++) { late.Step(0.1, 23.0); quiet = Math.Max(quiet, late.People.Count(p => p.Role == LibraryLife.Reader || p.Role == LibraryLife.Child)); }
        Check(quiet <= 4, "library: late at night it is almost empty (" + quiet + " at the most)");
        LibraryLife one = new LibraryLife(9), two = new LibraryLife(9);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "library: the same seed gives the same day");
    }

    static void Market(Action<bool, string> Check)
    {
        Interior shop = MarketInterior.Make(7);
        string wrong = "";
        foreach (RoomThing t in shop.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > shop.W + 0.01 || t.J1 > shop.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < shop.Things.Count; a++)
            for (int b = a + 1; b < shop.Things.Count; b++)
            {
                RoomThing x = shop.Things[a], y = shop.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in shop.Walls) if (w.A < 0 || w.B > (w.North ? shop.W : shop.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        Check(shop.Variant == 7 && wrong == "", "market: everything stands inside it, nothing solid stands in another, the wall things are on their walls" + wrong);

        string noWay = "";
        string[] staff = { "cashier", "butcher", "baker" };
        foreach (RoomSpot s in shop.Spots)
        {
            if (staff.Contains(s.Group)) continue;
            if (!shop.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (shop.Path(shop.DoorI, shop.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        List<RoomSpot> behind = shop.SpotsOf("butcher");
        for (int k = 0; k < behind.Count; k++) if (shop.Path(behind[k].I, behind[k].J, behind[(k + 1) % behind.Count].I, behind[(k + 1) % behind.Count].J) == null) noWay += " butcher" + k;
        Check(noWay == "" && shop.SpotsOf("pay").Count == MarketInterior.Lanes && shop.SpotsOf("queue").Count == MarketInterior.Lanes * 2, "market: from the door there is a way to every place, and the butchers can move behind their counter" + noWay);

        // an hour in the market, a day's busy time, on several shops
        int served = 0, restocked = 0, most = 0, weighed = 0, bags = 0; double longest = 0; bool clean = true; string why = ""; HashSet<string> used = new HashSet<string>();
        for (int seed = 1; seed <= 3; seed++)
        {
            MarketLife life = new MarketLife(seed * 1000, seed);
            Dictionary<int, double> since = new Dictionary<int, double>();
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 12.0);
                most = Math.Max(most, life.People.Count(p => p.Role == MarketLife.Customer));
                foreach (RoomPerson p in life.People)
                {
                    if (p.Role == MarketLife.Customer)
                    {
                        if (!since.ContainsKey(p.Id)) since[p.Id] = life.Time;
                        longest = Math.Max(longest, life.Time - since[p.Id]);
                        if (p.State == "weigh") weighed++;
                        if (p.Leaving && p.Carry == MarketLife.Bag) bags++;
                        if (p.Arrived && p.Spot != null) used.Add(p.Spot.Group);
                    }
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 0.8) { clean = false; why = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State; }
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) { clean = false; why = " outside"; }
                }
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) { clean = false; why = " two on one place"; }
            }
            served += life.Served; restocked += life.Restocked;
            if (life.People.Count(p => p.Role != MarketLife.Customer) != 7) { clean = false; why += " staff gone"; }
        }
        Check(clean, "market: in an hour nobody walks through a thing, leaves the room or shares a place, and the staff stay" + why);
        Check(served >= 600 && bags > 0 && most >= 8 && longest < 300, "market: people shop, pay at a till and leave with a bag (" + served + " paid in three hours, " + most + " shoppers at the most, the longest visit " + Math.Round(longest) + " s)");
        string[] all = { "basket", "shelf", "fridge", "veg", "scale", "bakery", "deli", "freezer", "promo", "pay", "queue" };
        Check(all.All(g => used.Contains(g)) && weighed > 0 && restocked >= 150, "market: every part of it is visited, fruit is weighed and the shelves are filled (" + restocked + " boxes)");
        MarketLife late = new MarketLife(3, 4); int quiet = 0;
        for (int step = 0; step < 18000; step++) { late.Step(0.1, 2.0); quiet = Math.Max(quiet, late.People.Count(p => p.Role == MarketLife.Customer)); }
        Check(quiet <= 4, "market: late at night only a few people come (" + quiet + " at the most)");
        MarketLife one = new MarketLife(9, 3), two = new MarketLife(9, 3);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "market: the same seed gives the same day");
    }
}
