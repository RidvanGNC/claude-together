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
    }
}
