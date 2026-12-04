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
        double longest = 0, widest = 0;
        bool shutOnOne = false;
        for (int step = 0; step < 36000; step++)
        {
            life.Step(0.1, 10.0);
            widest = Math.Max(widest, life.OfficeDoor);
            if (life.OfficeDoor < 0.3 && life.People.Any(p => p.Walking && Math.Abs(p.J - BankInterior.OfficeDoorJ - 0.07) < 0.15 && p.I > BankInterior.OfficeDoorFrom && p.I < BankInterior.OfficeDoorTo)) shutOnOne = true;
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
        Check(life.ManagerRounds >= 20 && widest > 0.99 && !shutOnOne, "interior: the manager steps out now and then (" + life.ManagerRounds + " times) and the glass door slides open before them");
        RoomThing vaultSide = bank.Things.Find(t => t.Kind == BankThing.VaultWallI);
        Check(vaultSide.Z1 >= BankInterior.VaultHigh && bank.Things.FindAll(t => t.Kind == BankThing.VaultWallJ || t.Kind == BankThing.VaultDoor).TrueForAll(t => t.Z1 >= BankInterior.VaultHigh),
            "interior: the walls of the vault are high, the front as much as the side");
        BankLife night = new BankLife(8);
        int nightAtm = 0; for (int step = 0; step < 6000; step++) { night.Step(0.1, 23.0); if (night.People.Any(p => p.State == "atm" && p.Arrived)) nightAtm++; }
        Check(nightAtm > 0 && night.CalledTicket == 0, "interior: at night people only come to the cash machines");
        BankLife one = new BankLife(3), two = new BankLife(3);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "interior: the same seed gives the same day");
        Market(Check);
        Library(Check);
        Mosque(Check);
        Station(Check);
        Hall(Check);
        Terminal(Check);
        Centre(Check);
        OutingTests.Run(Check);
    }

    static void Centre(Action<bool, string> Check)
    {
        string wrong = "", noWay = "";
        string[] staff = { "assistant", "clerk", "cook", "cashier" };
        for (int level = 0; level < MallInterior.Floors; level++)
        {
            Interior r = MallInterior.Make(level);
            wrong += PlanFaults(r);
            // the places of a floor are reached from where one comes onto it: the door below, the head of an escalator above
            double fi = level == 0 ? r.DoorI : MallInterior.EscExit, fj = level == 0 ? r.D - 0.25 : MallInterior.EscUpJ;
            foreach (RoomSpot s in r.Spots)
            {
                if (staff.Contains(s.Group)) continue;
                if (!r.Walkable(s.FromI, s.FromJ)) noWay += " " + level + ":" + s.Group + s.Index + " blocked";
                else if (r.Path(fi, fj, s.FromI, s.FromJ) == null) noWay += " " + level + ":" + s.Group + s.Index;
            }
            if (level < MallInterior.Floors - 1 && r.Path(fi, fj, MallInterior.EscFoot, MallInterior.EscUpJ) == null) noWay += " up from " + level;
            if (level > 0 && r.Path(fi, fj, MallInterior.EscExit, MallInterior.EscDownJ) == null) noWay += " down from " + level;
            if (r.Portals.Count < 2 || r.Portals.Any(p => p.To != InteriorKind.Mall || p.Variant < 0 || p.Variant >= MallInterior.Floors || p.Variant == level || p.Thing == null)) wrong += " doors of floor " + level;
        }
        Check(wrong == "", "mall: on every floor everything stands inside, nothing solid in another, and its stairs and lift lead to other floors" + wrong);
        Check(noWay == "", "mall: on every floor there is a way to every place and to the escalators" + noWay);

        MallBuilding lifts = new MallBuilding(1); HashSet<int> stops = new HashSet<int>(); double was = 0; bool smooth = true;
        for (double t = 0; t < 100; t += 0.1) { lifts.Time = t; bool open; double at = lifts.LiftAt(out open); if (open) stops.Add((int)at); if (t > 0 && Math.Abs(at - was) > 0.06) smooth = false; was = at; }
        Check(smooth && stops.Count == MallInterior.Floors, "mall: the lift stops at every floor and moves without jumps");

        // half an hour in the mall
        string bad = ""; int escalated = 0, lifted = 0, bought = 0, meals = 0, films = 0, games = 0, home = 0, most = 0; double longest = 0; HashSet<string> used = new HashSet<string>(); HashSet<int> floors = new HashSet<int>(); bool children = false;
        for (int seed = 1; seed <= 3; seed++)
        {
            MallBuilding mall = new MallBuilding(seed);
            Dictionary<RoomPerson, double> since = new Dictionary<RoomPerson, double>();
            int[] stairs = new int[4]; for (int k = 0; k < 4; k++) stairs[k] = mall.Floors[k].People.Count;
            for (int step = 0; step < 18000; step++)
            {
                mall.Floors[step % 4].Step(0.1, 14.0);                             // looking at any floor lets the whole building live
                most = Math.Max(most, mall.Visitors);
                HashSet<RoomPerson> everybody = new HashSet<RoomPerson>();
                foreach (MallFloor f in mall.Floors)
                {
                    foreach (RoomPerson p in f.People)
                    {
                        if (!everybody.Add(p)) bad = " somebody on two floors";
                        if (p.Role == MallFloor.Visitor)
                        {
                            floors.Add(f.Level); children |= p.Kid;
                            if (!since.ContainsKey(p)) since[p] = mall.Time;
                            longest = Math.Max(longest, mall.Time - since[p]);
                            if (p.Arrived && p.Spot != null) used.Add(p.Spot.Group);
                            if (p.Lift > 0 && p.State != "escup" && p.State != "landing") bad = " floating " + p.State;
                        }
                        if (p.I < -0.01 || p.J < -0.01 || p.I > f.Room.W + 0.01 || p.J > f.Room.D + 0.01) bad = " outside";
                        if (p.Walking && !p.Leaving && p.Spot != null && p.Way.Count > 0 && !f.Room.Walkable(p.I, p.J) && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.5) bad = " through a thing on " + f.Level + " at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State;
                    }
                    if (f.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place on " + f.Level;
                }
                foreach (Away a in mall.Elsewhere) if (!everybody.Add(a.Person)) bad = " away and there at once";
            }
            escalated += mall.Escalated; lifted += mall.Lifted; bought += mall.Bought; meals += mall.Meals; films += mall.Films; games += mall.Games; home += mall.Home;
            for (int k = 0; k < 4; k++) if (mall.Floors[k].People.Count(p => p.Role != MallFloor.Visitor) != stairs[k]) bad += " staff gone on " + k;
        }
        Check(bad == "", "mall: half an hour on four floors, nobody walks through a thing, shares a place, floats or is in two places" + bad);
        Check(escalated >= 200 && lifted >= 40 && bought >= 150 && meals >= 40 && films >= 20 && games >= 40 && home >= 80 && most >= 35 && floors.Count == 4 && children && longest < 750,
            "mall: shoppers ride up and down, buy, eat, see films, play and go home (" + escalated + " escalator rides, " + lifted + " by lift, " + bought + " bought, " + meals + " meals, " + films + " films, " + games + " games, " + home + " home, " + most + " at the most, the longest " + Math.Round(longest) + " s)");
        string[] all = { "window", "browse", "bench", "info", "stand", "cart", "rail", "food", "table", "play", "ticket", "popcorn", "arcade", "claw", "hockey", "hall0", "hall1", "hall2", "liftwait" };
        Check(all.All(g => used.Contains(g)), "mall: every part of it is used" + string.Join(" ", all.Where(g => !used.Contains(g)).ToArray()));
        MallBuilding one = new MallBuilding(9), two = new MallBuilding(9);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 15); two.Step(0.1, 15); }
        Check(one.Visitors == two.Visitors && Enumerable.Range(0, 4).All(k => one.Floors[k].People.Count == two.Floors[k].People.Count && one.Floors[k].People.Zip(two.Floors[k].People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9)), "mall: the same seed gives the same day");
    }

    static string PlanFaults(Interior r)
    {
        string wrong = "";
        foreach (RoomThing t in r.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > r.W + 0.01 || t.J1 > r.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < r.Things.Count; a++)
            for (int b = a + 1; b < r.Things.Count; b++)
            {
                RoomThing x = r.Things[a], y = r.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in r.Walls) if (w.A < 0 || w.B > (w.North ? r.W : r.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        return wrong;
    }

    static void Terminal(Action<bool, string> Check)
    {
        // the boards read the schedule of the aircraft
        bool order = true; Dictionary<int, HashSet<FlightStatus>> seen = new Dictionary<int, HashSet<FlightStatus>>();
        for (double t = 0; t < AirTraffic.Period; t += 1)
        {
            List<FlightLine> lines = FlightBoard.At(50000 + t);
            for (int k = 1; k < lines.Count; k++) if (lines[k].ToDeparture < lines[k - 1].ToDeparture - 0.001) order = false;
            foreach (FlightLine line in lines)
            {
                if (!seen.ContainsKey(line.Flight)) seen[line.Flight] = new HashSet<FlightStatus>();
                seen[line.Flight].Add(line.Status);
                if (line.Status == FlightStatus.Boarding && !AirTraffic.At(50000 + t).Any(a => a.Flight == line.Flight && a.Stand == line.Gate && a.Phase == AirPhase.Park)) order = false;
            }
        }
        Check(order && seen.Count == AirTraffic.Flights.Count && seen.Values.All(s => s.Contains(FlightStatus.Boarding) && s.Contains(FlightStatus.Arrived) && s.Contains(FlightStatus.Departed) && s.Contains(FlightStatus.CheckIn)),
            "airport: the boards list the flights by departure, every flight checks in, arrives, boards and leaves, and boards only while its aircraft stands at that gate");

        Interior lobby = LobbyInterior.Make(), gates = GatesInterior.Make();
        Check(PlanFaults(lobby) == "" && PlanFaults(gates) == "", "airport: everything stands inside the lobby and the gates hall, nothing solid in another" + PlanFaults(lobby) + PlanFaults(gates));
        Check(lobby.Portals.Count == 1 && lobby.Portals[0].To == InteriorKind.Gates && gates.Portals.Count(p => p.Door && p.To == InteriorKind.Lobby) == 1 && gates.SideDoor
            && gates.Portals.Count(p => p.Street && p.Wall != null && p.Wall.Kind == GateThing.Door) == GatesInterior.Gates && gates.Portals.Count == GatesInterior.Gates + 1,
            "airport: a door leads from the lobby to the gates, the glass door in the right wall leads back, the doors of the gates lead into the city");

        string noWay = "";
        string[] staff = { "agent", "screener", "guard", "officer", "barista", "info", "seller" };
        string[] airside = { "secpick", "passport", "passwait", "gates" };
        RoomSpot out_ = lobby.SpotsOf("gates")[0];
        foreach (RoomSpot s in lobby.Spots)
        {
            if (staff.Contains(s.Group)) continue;
            bool air = airside.Contains(s.Group);
            if (!lobby.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (lobby.Path(air ? out_.FromI : lobby.DoorI, air ? out_.FromJ : lobby.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        if (lobby.Path(out_.FromI, out_.FromJ, lobby.DoorI, lobby.D - 0.25) == null) noWay += " no way out";
        foreach (RoomSpot s in gates.Spots)
        {
            if (staff.Contains(s.Group)) continue;
            if (!gates.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (gates.Path(gates.InI, gates.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        Check(noWay == "" && gates.SpotsOf("seat").Count == GatesInterior.Gates * GatesInterior.SeatsPerGate, "airport: a way to every place on each side of the barrier, and out for those who land" + noWay);

        // an hour in the lobby
        string bad = ""; int checkedIn = 0, screened = 0, boarding = 0, arrivals = 0, visitors = 0, most = 0; double longest = 0; HashSet<string> used = new HashSet<string>();
        string wrongBag = ""; HashSet<Ride> trays = new HashSet<Ride>(); int doorway = 0, shutDoor = 0; bool doorsShut = false;
        for (int seed = 1; seed <= 3; seed++)
        {
            LobbyLife life = new LobbyLife(seed);
            Dictionary<int, double> since = new Dictionary<int, double>();
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 10.0);
                most = Math.Max(most, life.People.Count(p => p.Role == LobbyLife.Traveller));
                foreach (RoomPerson p in life.People)
                {
                    if (p.Role == LobbyLife.Traveller) { if (!since.ContainsKey(p.Id)) since[p.Id] = life.Time; longest = Math.Max(longest, life.Time - since[p.Id]); }
                    if (p.Arrived && p.Spot != null) used.Add(p.Spot.Group);
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) bad = " outside";
                    if (p.Walking && !p.Leaving && p.State != "through" && p.Spot != null && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.5) bad = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State;
                }
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place";
                foreach (Ride r in life.Rides)
                {
                    if (r.Belt < 2 && r.I > LobbyInterior.BeltEnd(r.Belt) + LobbyLife.HatchDeep + 0.01) wrongBag = " a case past the hood";
                    if (r.Belt >= 2 && (r.Owner == null || r.I > LobbyLife.TrayEnd + 0.01 || r.Colour != LobbyLife.BagColour(r.Owner.Style))) wrongBag = " a wrong tray";
                    if (r.Belt >= 2) { trays.Add(r); if (life.Rides.Any(o => o != r && o.Belt == r.Belt && Math.Abs(o.I - r.I) < 0.3)) wrongBag = " trays on top of each other"; }
                }
                foreach (RoomPerson p in life.People)
                {
                    if (p.Role != LobbyLife.Traveller || p.Leaving) continue;
                    if ((p.State == "passport" || p.State == "gates") && p.Carry != LobbyLife.HandBag) wrongBag = " past security without the bag (" + p.State + ")";
                    if (p.State == "through" && (p.Carry != 0 || !life.Rides.Any(r => r.Owner == p))) wrongBag = " through the arch with the bag, or with no tray";
                    if ((p.State == "gates" || p.State == "landed") && p.J < 0.4 && p.Alpha > 0.5) { doorway++; if (life.GatesOpen < 0.5) shutDoor++; }
                }
                if (life.GatesOpen < 0.01) doorsShut = true;
            }
            checkedIn += life.CheckedIn; screened += life.Screened; boarding += life.Boarding; arrivals += life.Arrivals; visitors += life.Visitors;
            if (life.People.Count(p => p.Role != LobbyLife.Traveller) != 12 + 2 + 2 + 3 + 2) bad += " staff " + life.People.Count(p => p.Role != LobbyLife.Traveller);
        }
        string[] all = { "check", "queue", "kiosk", "seat", "ask", "news", "cafebar", "cafeseat", "secbelt", "secwait", "secpick", "passport", "passwait" };
        Check(bad == "", "airport: three hours in the lobby, nobody walks through a thing, leaves it or shares a place" + bad);
        Check(checkedIn >= 1200 && screened >= 900 && boarding >= 800 && arrivals >= 200 && visitors >= 100 && most >= 15 && longest < 330 && all.All(g => used.Contains(g)),
            "airport: travellers check in, pass security and passports and go to the gates, others arrive or visit (" + checkedIn + " checked in, " + screened + " screened, " + boarding + " to the gates, " + most + " at the most, the longest " + Math.Round(longest) + " s)" + string.Join(" ", all.Where(g => !used.Contains(g)).ToArray()));

        Check(wrongBag == "" && trays.Count >= screened, "airport: a bag keeps its colour, goes into the hood at the end of the belt or waits on its tray at security, and is in the hand again after it (" + trays.Count + " trays)" + wrongBag);
        Check(doorway > 200 && shutDoor == 0 && doorsShut, "airport: the doors to the gates open for those who go through and those who come out, and shut again (" + doorway + " moments in the doorway, " + shutDoor + " with the door shut)");

        // an hour at the gates
        bad = ""; int boarded = 0, off = 0, missed = 0; HashSet<int> gatesUsed = new HashSet<int>();
        string early = ""; int queued = 0, shut = 0, through = 0, toilet = 0;
        for (int seed = 1; seed <= 3; seed++)
        {
            GatesLife life = new GatesLife(seed);
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 10.0 + step * 0.1 / 3600);
                foreach (RoomPerson p in life.People)
                {
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) bad = " outside";
                    if (p.State == "ticket" && p.Arrived && p.Spot != null)
                    {
                        gatesUsed.Add(p.Spot.Index);
                        int flight = life.FlightOf(p);
                        if (flight >= 0 && FlightBoard.At(life.Clock).First(l => l.Flight == flight).Gate != p.Spot.Index) bad = " at the wrong gate";
                    }
                    if (p.Walking && !p.Leaving && p.Spot != null && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.5) bad = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State;
                    if (p.Role == GatesLife.Passenger && (p.State == "line" || p.State == "ticket" || p.State == "through"))
                    {
                        // whoever lines up does so while the aircraft of their flight stands at the gate, whoever goes through while its bridge is there
                        queued++;
                        int flight = life.FlightOf(p);
                        if (flight >= 0 && !AirTraffic.At(life.Clock).Any(a => a.Flight == flight && a.Phase == AirPhase.Park && (p.State != "through" || a.DoorsOpen))) early = " " + p.State + " after the bridge has gone (flight " + flight + ")";
                    }
                    if (p.State == "through" && p.J < 0.4 && p.Alpha > 0.4) { through++; if (life.DoorOpen[(int)Math.Round((p.I - GatesInterior.GateI(0)) / 7.5)] < 0.5) shut++; }
                    if (p.State == "wc" && p.Arrived) toilet++;
                }
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place";
            }
            boarded += life.Boarded; off += life.Deplaned; missed += life.Missed;
            if (life.People.Count(p => p.Role != GatesLife.Passenger) != 6) bad += " staff gone";
        }
        Check(bad == "" && gatesUsed.Count == GatesInterior.Gates, "airport: three hours at the gates, each passenger lines up at the gate of their flight and nobody walks through a thing" + bad);
        Check(boarded >= 300 && off >= 300 && missed * 5 < boarded, "airport: passengers board and come off the aircraft, few miss their flight (" + boarded + " boarded, " + off + " came off, " + missed + " missed)");
        Check(early == "" && queued > 1000, "airport: boarding is over before an aircraft leaves: nobody lines up or goes through after its bridge has gone" + early);
        Check(through > 100 && shut == 0 && toilet > 100, "airport: the door of a gate opens for those who go through, and the toilets are used (" + through + " moments in a doorway, " + shut + " with the door shut)");
        LobbyLife one = new LobbyLife(9), two = new LobbyLife(9);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "airport: the same seed gives the same day");
    }

    static void Hall(Action<bool, string> Check)
    {
        Interior hall = GymInterior.Make();
        string wrong = "";
        foreach (RoomThing t in hall.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > hall.W + 0.01 || t.J1 > hall.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < hall.Things.Count; a++)
            for (int b = a + 1; b < hall.Things.Count; b++)
            {
                RoomThing x = hall.Things[a], y = hall.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in hall.Walls) if (w.A < 0 || w.B > (w.North ? hall.W : hall.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        Check(wrong == "", "gym: everything stands inside the hall, nothing solid stands in another, the wall things are on their walls" + wrong);

        string noWay = "";
        foreach (RoomSpot s in hall.Spots)
        {
            if (!hall.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (hall.Path(hall.DoorI, hall.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        Check(noWay == "" && hall.SpotsOf("seat").Count >= GymLife.MaxSpectators && hall.SpotsOf("benchA").Count == GymLife.TeamSize && hall.SpotsOf("benchB").Count == GymLife.TeamSize,
            "gym: from the door there is a way to the foot of every seat and bench, with seats for those who watch" + noWay);

        // an hour of games
        HashSet<int> seen = new HashSet<int>();
        int visits = 0, chants = 0;
        string bad = ""; int games = 0, points = 0, baskets = 0, whistles = 0, crowd = 0, rotations = 0, threes = 0; bool basket = false, volley = false, netRight = true; int mostTouches = 0;
        for (int seed = 1; seed <= 3; seed++)
        {
            GymLife life = new GymLife(seed);
            int[] was = { 0, 0 }; RoomPerson[] served = new RoomPerson[2]; double still = 0; int lastSum = -1;
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 14.0);
                basket |= life.Now == Game.Basketball; volley |= life.Now == Game.Volleyball;
                if (life.Now == Game.Basketball && life.NetUp || life.Now == Game.Volleyball && !life.NetUp) netRight = false;
                if (life.Now == Game.Volleyball) mostTouches = Math.Max(mostTouches, life.Touches);
                for (int side = 0; side < 2; side++)
                {
                    int d = life.Score[side] - was[side];
                    if (d == 3) threes++;
                    if (d < 0 && life.Score[side] != 0) bad = " score went back";
                    if (d > 3) bad = " more than three at once";
                    was[side] = life.Score[side];
                    if (life.Now == Game.Volleyball) { RoomPerson server = life.InPlace(side, 0); if (served[side] != null && served[side] != server) rotations++; served[side] = server; } else served[side] = null;
                }
                // a game must go on: the score cannot stand still for two minutes (a drought of a minute does happen)
                if (life.Now == Game.Basketball || life.Now == Game.Volleyball) { int sum = life.Score[0] + life.Score[1]; if (sum == lastSum) still += 0.1; else { still = 0; lastSum = sum; } if (still > 120) bad = " nothing happens in the game " + life.Now + " at " + life.Time.ToString("0"); } else { still = 0; lastSum = -1; }
                GymBall ball = life.ball;
                if (ball.I < -0.01 || ball.I > 20.01 || ball.J < -0.01 || ball.J > 14.01 || ball.Z < 0 || ball.Z > 110) bad = " the ball got away " + ball.I.ToString("0.0") + "," + ball.J.ToString("0.0") + "," + ball.Z.ToString("0");
                int players = 0;
                foreach (RoomPerson p in life.People)
                {
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) bad = " outside";
                    if (p.Role == GymLife.TeamA || p.Role == GymLife.TeamB) { players++; if (p.J < 2.7 && p.I < 17.05) bad = " a player in the seats"; }
                    if (p.Role == GymLife.Spectator && p.Arrived && p.State == "watch" && Math.Abs(p.Lift - GymInterior.RowHigh((int)Math.Round((p.J - GymInterior.RowJ(0)) / 0.8))) > 0.5) bad = " a watcher floats";
                    if (p.Role == GymLife.Spectator && !p.Leaving && p.Lift == 0 && p.Walking && p.Way.Count > 0 && p.Way[0].Length == 2 && p.J > 3.0 && !life.Room.Walkable(p.I, p.J)) bad = " a watcher crosses the court at " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
                }
                // the players are in the hall or in their changing room, and all in the hall while a game is on
                int away = life.Rooms[0].People.Count + life.Rooms[1].People.Count;
                if (players + away != GymLife.TeamSize * 2) bad = " players " + players + " + " + away;
                if (life.Now != Game.Break && away != 0) bad = " a player is missing in a game";
                for (int side = 0; side < 2; side++)
                    foreach (RoomPerson p in life.Rooms[side].People)
                    {
                        if (p.Role != side) bad = " in the wrong changing room";
                        if (p.I < 0 || p.J < 0 || p.I > ChangingInterior.W || p.J > ChangingInterior.D) bad = " outside the changing room";
                    }
                // the clock stands at nought exactly while the last whistle is heard out: nobody leaves the floor before
                if (life.Ending > 0 && (life.Left != 0 || away != 0 || life.Now == Game.Break || life.People.Any(p => (p.Role == GymLife.TeamA || p.Role == GymLife.TeamB) && (p.State != "off" || p.Walking)))) bad = " the end of a game is out of step " + life.Time.ToString("0");
                if (life.Now != Game.Break && life.Now != Game.Practice && life.Ending <= 0 && life.Left > 0.5 && life.Left < 20 && life.People.Any(p => p.State == "off" || p.State == "out")) bad = " leaving before the end";
                foreach (RoomPerson p in life.People)
                    if (p.Role == GymLife.Spectator && p.Posture != GymLife.FanSits)
                    {
                        seen.Add(p.Posture);
                        if (p.Posture == GymLife.FanJumps && GymLife.Backs(p) != life.CheerSide) bad = " somebody jumps for the other side";
                        if ((p.Posture == GymLife.FanClaps || p.Posture == GymLife.FanScarf) && (GymLife.Backs(p) != life.ChantSide || life.Now == Game.Break)) bad = " a chant at the wrong time";
                    }
                crowd = Math.Max(crowd, life.People.Count(p => p.Role == GymLife.Spectator));
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place";
            }
            games += life.Games; points += life.Points; baskets += life.Baskets; whistles += life.Whistles;
            visits += life.Rooms[0].Visits + life.Rooms[1].Visits; chants += life.Chants;
        }
        Check(bad == "" && netRight, "gym: through three hours the ball stays in the hall, players stay off the seats, the games go on and the net hangs only for volleyball" + bad);
        Check(basket && volley && games >= 30 && points >= 900 && baskets >= 150 && threes >= 20 && whistles > games && crowd >= 20,
            "gym: both games are played with points and baskets, threes among them, the teacher whistles and pupils watch (" + games + " games, " + points + " points, " + baskets + " baskets, " + threes + " threes, " + crowd + " watching at the most)");
        Check(seen.Count == 4 && chants >= 100, "gym: those who watch jump up for their own side, clap, hold up their scarves and send a wave (" + chants + " chants)");
        Check(visits >= 300, "gym: between the games the sides go to their changing rooms and are back for the next (" + visits + " visits)");
        string rooms = "";
        for (int side = 0; side < 2; side++)
        {
            Interior room = ChangingInterior.Make(side);
            foreach (RoomThing t in room.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > room.W + 0.01 || t.J1 > room.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) rooms += " out " + t.Kind;
            for (int a = 0; a < room.Things.Count; a++)
                for (int b = a + 1; b < room.Things.Count; b++)
                {
                    RoomThing x = room.Things[a], y = room.Things[b];
                    if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) rooms += " " + x.Kind + "/" + y.Kind;
                }
            foreach (WallThing w in room.Walls) if (w.A < 0 || w.B > (w.North ? room.W : room.D) || w.B <= w.A || w.Z1 > 52) rooms += " wall " + w.Kind;
            RoomSpot door = room.SpotsOf("door")[0];
            foreach (RoomSpot s in room.Spots) if (!room.Walkable(s.FromI, s.FromJ) || room.Path(door.I, door.J, s.FromI, s.FromJ) == null) rooms += " no way " + s.Group + s.Index;
            if (room.SpotsOf("bench").Count < GymLife.TeamSize) rooms += " too few seats";
            if (room.Portals.Count != 1 || room.Portals[0].To != InteriorKind.Gym) rooms += " no way back";
        }
        Check(rooms == "" && hall.Portals.Count == 2 && hall.Portals.All(p => p.To == InteriorKind.Changing) && hall.Portals[0].Variant == 0 && hall.Portals[1].Variant == 1,
            "gym: two changing rooms behind the two doors, each with seats for a side, a way to every place and a door back into the hall" + rooms);
        Check(mostTouches == 3 && rotations >= 100, "gym: in volleyball a side plays the ball up to three times and moves round when it wins the serve (" + rotations + " moves)");

        GymLife late = new GymLife(5);
        for (int step = 0; step < 6000; step++) late.Step(0.1, 22.5);
        bool quiet = late.Now == Game.Practice && late.People.Count == 2 && late.Rooms[0].People.Count + late.Rooms[1].People.Count == 0 && late.Baskets >= 8 && late.Score[0] + late.Score[1] == 0 && !late.NetUp;
        for (int step = 0; step < 3000; step++) late.Step(0.1, 9.0);
        bool morning = late.Now != Game.Practice && late.People.Count(p => p.Role == GymLife.TeamA) + late.Rooms[0].People.Count == GymLife.TeamSize;
        for (int step = 0; step < 600; step++) late.Step(0.1, 21.5);
        Check(quiet && morning && late.Now == Game.Practice && late.People.Count == 2, "gym: late at night two practise at a hoop; the games begin in the morning and end in the evening");
        GymLife one = new GymLife(9), two = new GymLife(9);
        for (int step = 0; step < 6000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.Score[0] == two.Score[0] && one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "gym: the same seed gives the same day");
    }

    static void Station(Action<bool, string> Check)
    {
        // the rounds of the patrol car: one function of the time
        double last = Patrol.Away(0), jump = 0; int departures = 0; bool order = true;
        for (double t = 0.1; t < Patrol.Cycle * 3; t += 0.1)
        {
            double a = Patrol.Away(t);
            jump = Math.Max(jump, Math.Abs(a - last));
            if (last == 0 && a > 0) departures++;
            if (a > 0 && !Patrol.Out(t)) order = false;
            last = a;
        }
        Check(departures == 3 && jump < 0.05 && order && Patrol.Away(Patrol.Leaves - 1) == 0 && Patrol.Away(Patrol.Gone + 1) == 1 && Patrol.Out(Patrol.Leaves - Patrol.Gather + 1) && Patrol.Away(36000) == Patrol.Away(36000 + Patrol.Cycle),
            "police: the car leaves once in every round, drives without jumps and is only away while its officers are out");

        Interior house = PoliceInterior.Make();
        string wrong = "";
        foreach (RoomThing t in house.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > house.W + 0.01 || t.J1 > house.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < house.Things.Count; a++)
            for (int b = a + 1; b < house.Things.Count; b++)
            {
                RoomThing x = house.Things[a], y = house.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in house.Walls) if (w.A < 0 || w.B > (w.North ? house.W : house.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        Check(wrong == "", "police: everything stands inside the station, nothing solid stands in another, the wall things are on their walls" + wrong);

        string noWay = "";
        foreach (RoomSpot s in house.Spots)
        {
            if (s.Group == "duty") continue;
            if (!house.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (house.Path(house.DoorI, house.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        Func<double, double, bool> inCell = (i, j) => i > PoliceInterior.CellI0 && i < PoliceInterior.CellI1 && j > PoliceInterior.CellJ0 && j < PoliceInterior.CellJ1;
        for (double i = PoliceInterior.CellI0 + 0.5; i < PoliceInterior.CellI1 - 0.4; i += 0.4) if (house.Walkable(i, 10.3) && house.Path(house.DoorI, house.D - 0.25, i, 10.3) != null) { noWay += " into a cell at " + i; break; }
        Check(noWay == "", "police: from the door there is a way to every place, and none into the cells" + noWay);

        // two hours at the station
        string bad = ""; int helped = 0, statements = 0, errands = 0, left = 0, most = 0; double longest = 0; HashSet<string> used = new HashSet<string>(); bool together = false, patrolRight = true;
        for (int seed = 1; seed <= 3; seed++)
        {
            PoliceLife life = new PoliceLife(seed);
            Dictionary<int, double> since = new Dictionary<int, double>();
            for (int step = 0; step < 72000; step++)
            {
                life.Step(0.1, 10.0);
                most = Math.Max(most, life.People.Count(p => p.Role == PoliceLife.Citizen));
                foreach (RoomPerson p in life.People)
                {
                    if (p.Role == PoliceLife.Citizen)
                    {
                        if (!since.ContainsKey(p.Id)) since[p.Id] = life.Time;
                        longest = Math.Max(longest, life.Time - since[p.Id]);
                    }
                    if (p.Arrived && p.Spot != null) used.Add(p.Spot.Group);
                    if (p.State == "telling") together |= life.People.Exists(q => q.State == "asking" && q.Arrived);
                    if (inCell(p.I, p.J)) bad = " somebody in a cell";
                    if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) bad = " outside";
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.6) bad = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State;
                }
                // while the car is away its two are gone; a while after it is back they are at their places
                int rounds = life.People.Count(p => p.Role == PoliceLife.Rounds);
                if (Patrol.Away(life.Clock) >= 1 && rounds > 0 && Patrol.Phase(life.Clock) > Patrol.Gone + 10) patrolRight = false;
                if (!Patrol.Out(life.Clock) && Patrol.Phase(life.Clock) < Patrol.Leaves - Patrol.Gather && rounds != 2) patrolRight = false;
                if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place";
            }
            helped += life.Helped; statements += life.Statements; errands += life.Errands; left += life.Departures;
            if (life.People.Count(p => p.Role == PoliceLife.Officer) != PoliceInterior.Desks || life.People.Count(p => p.Role == PoliceLife.Duty || p.Role == PoliceLife.Chief || p.Role == PoliceLife.Operator) != 4) bad += " staff gone";
        }
        Check(bad == "" && patrolRight, "police: in two hours nobody walks through a thing, shares a place or is in a cell; the patrol goes and comes with its car" + bad + (patrolRight ? "" : " patrol wrong"));
        Check(helped >= 600 && statements >= 60 && errands >= 400 && left >= 90 && together && most >= 4 && longest < 260,
            "police: people are helped and give statements to an officer, the officers go about their work (" + helped + " helped, " + statements + " statements, " + errands + " errands, " + left / 2 + " rounds, the longest visit " + Math.Round(longest) + " s)");
        string[] all = { "counter", "bench", "witness", "asker", "desk", "chief", "report", "evidence", "radio", "coffee", "printer", "cell", "ready", "duty" };
        Check(all.All(g => used.Contains(g)), "police: every part of the station is used" + string.Join(" ", all.Where(g => !used.Contains(g)).ToArray()));
        PoliceLife one = new PoliceLife(9), two = new PoliceLife(9);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "police: the same seed gives the same day");
    }

    static void Mosque(Action<bool, string> Check)
    {
        Interior house = MosqueInterior.Make();
        string wrong = "";
        foreach (RoomThing t in house.Things) if (t.I0 < -0.01 || t.J0 < -0.01 || t.I1 > house.W + 0.01 || t.J1 > house.D + 0.01 || t.I1 <= t.I0 || t.J1 <= t.J0) wrong += " out " + t.Kind;
        for (int a = 0; a < house.Things.Count; a++)
            for (int b = a + 1; b < house.Things.Count; b++)
            {
                RoomThing x = house.Things[a], y = house.Things[b];
                if (x.Solid && y.Solid && x.I0 < y.I1 - 0.01 && y.I0 < x.I1 - 0.01 && x.J0 < y.J1 - 0.01 && y.J0 < x.J1 - 0.01) wrong += " " + x.Kind + "/" + y.Kind;
            }
        foreach (WallThing w in house.Walls) if (w.A < 0 || w.B > (w.North ? house.W : house.D) || w.B <= w.A || w.Z1 > 52) wrong += " wall " + w.Kind;
        Check(wrong == "", "mosque: everything stands inside it, nothing solid stands in another, the wall things are on their walls" + wrong);

        string noWay = "";
        foreach (RoomSpot s in house.Spots)
        {
            if (s.Group == "gallery" || s.Group == "caller") continue;
            if (!house.Walkable(s.FromI, s.FromJ)) noWay += " " + s.Group + s.Index + " blocked";
            else if (house.Path(house.DoorI, house.D - 0.25, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        }
        if (house.Path(house.DoorI, house.D - 0.25, MosqueInterior.StairI, MosqueInterior.StairFoot + 0.4) == null) noWay += " stair";
        if (house.Path(6.7, 1.5, MosqueInterior.MinberI, MosqueInterior.MinberFoot + 0.45) == null) noWay += " minbar";
        List<RoomSpot> rows = house.SpotsOf("row");
        bool ordered = true;
        for (int k = 1; k < rows.Count; k++) if (rows[k].J < rows[k - 1].J - 0.01 || (Math.Abs(rows[k].J - rows[k - 1].J) < 0.01 && Math.Abs(rows[k].I - 8) < Math.Abs(rows[k - 1].I - 8) - 0.01)) ordered = false;
        Check(noWay == "" && rows.Count >= MosqueLife.FridayCrowd && ordered && house.SpotsOf("gallery").Count >= 10,
            "mosque: a way from the door to every place, rows enough for a Friday (" + rows.Count + " places) listed from the front and from the middle" + noWay);
        RoomThing gallery = house.Things.Find(t => t.Kind == MosqueThing.Gallery), rail = house.Things.Find(t => t.Kind == MosqueThing.StairRail),
                  endRail = house.Things.Find(t => t.Kind == MosqueThing.GalleryRail && t.Seed == 1);
        Check(gallery.J0 < 0.1 && house.Things.FindAll(t => t.Kind == MosqueThing.GalleryPost).TrueForAll(t => t.I1 < gallery.I1 - 0.1 && t.J0 > gallery.J0 && t.J1 < gallery.J1 - 0.05 && t.Z1 <= gallery.Z0),
            "mosque: the gallery reaches the wall of prayer and its posts end under its floor");
        Check(Math.Abs(rail.J0 - gallery.J1) < 0.001 && Math.Abs(endRail.J1 - rail.J0) < 0.001 && endRail.I0 <= rail.I0 + 0.03 &&
              house.Things.FindAll(t => t.Kind == MosqueThing.MinberRail && t.Seed >= 10).Count == MosqueInterior.Steps + 1 && house.Things.FindAll(t => t.Kind == MosqueThing.MinberRail && t.Seed < 10).Count == MosqueInterior.Steps + 1,
            "mosque: the rail of the stair meets that of the gallery without a gap, and the minbar has a balustrade on both sides");

        // the movements of the prayer
        int bows = 0, prostrations = 0; Posture last = Posture.None;
        for (double s = 0; s < MosqueLife.Length(4); s += 0.25)
        {
            Posture now = MosqueLife.At(4, s);
            if (now != last) { if (now == Posture.Bowing) bows++; if (now == Posture.Prostrate) prostrations++; last = now; }
        }
        Check(bows == 4 && prostrations == 8 && MosqueLife.At(4, MosqueLife.Length(4) - 2) == Posture.GreetRight || bows == 4 && prostrations == 8 && MosqueLife.At(4, MosqueLife.Length(4) - 0.5) == Posture.GreetLeft,
            "mosque: a prayer of four cycles has four bows, eight prostrations and ends with the greeting");

        string bad = "";
        Action<MosqueLife> look = delegate(MosqueLife life)
        {
            foreach (RoomPerson p in life.People)
            {
                if (p.I < -0.01 || p.J < -0.01 || p.I > life.Room.W + 0.01 || p.J > life.Room.D + 0.01) bad = " outside";
                if (!p.Leaving && p.J < 9.9 && !p.Socks) bad = " shoes on the carpet at " + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + " " + p.State;
                if (p.Walking && !p.Leaving && p.Lift == 0 && p.Way.Count > 0 && p.Way[0].Length == 2 && p.Spot != null && p.Spot.Group != "gallery" && !life.Room.Walkable(p.I, p.J) && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 0.9) bad = " through a thing at " + p.I.ToString("0.00") + "," + p.J.ToString("0.00") + " " + p.State;
                if (p.Lift > 0 && p.Role == MosqueLife.Man) bad = " a man upstairs";
            }
            if (life.People.Where(p => p.Spot != null && !p.Leaving).GroupBy(p => p.Spot).Any(g => g.Count() > 1)) bad = " two on one place";
        };

        // an ordinary afternoon with no prayer times known
        MosqueLife plain = new MosqueLife(2); bool together = false; int most = 0;
        for (int step = 0; step < 36000; step++) { plain.Step(0.1, 15.0); look(plain); together |= plain.Together; most = Math.Max(most, plain.People.Count); }
        Check(bad == "" && !together && plain.Held == 0 && plain.Alone >= 40 && plain.Readers >= 10 && most >= 6 && most <= 14,
            "mosque: without the prayer times a few come, take their shoes off, pray alone or read, and nobody gathers (" + plain.Alone + " prayers alone, " + plain.Readers + " readers)" + bad);

        // the noon prayer of an ordinary day, then of a Friday
        foreach (bool friday in new[] { false, true })
        {
            bad = "";
            MosqueLife life = new MosqueLife(7); life.Times = new[] { 5.0, 13.2, 17.0, 20.5, 22.0 }; life.Friday = friday;
            double hour = 13.2 - 7.0 / 60;
            int atStart = 0, women = 0, front = 0, second = 0, apart = 0, checks = 0; bool preached = false, seated = true;
            for (int step = 0; step < 12000; step++)
            {
                life.Step(0.1, hour); look(life);
                RoomPerson imam = life.People.First(p => p.Role == MosqueLife.Imam);
                if (life.Prayer == 1 && life.Sermon && life.Since > 30 && life.Since < 80)
                {
                    preached |= imam.Lift >= 19 && imam.Face == Heading.South;
                    if (life.People.Any(p => p.State == "row" && p.Arrived && p.Posture != (int)Posture.Sitting)) seated = false;
                }
                if (life.Together && life.Since > life.Begins + 1 && life.Since < life.End - 1)
                {
                    List<RoomPerson> praying = life.People.FindAll(p => p.State == "row" && p.Arrived);
                    atStart = Math.Max(atStart, praying.Count + life.People.Count(p => p.State == "row" && !p.Arrived));
                    women = Math.Max(women, praying.Count(p => p.Role == MosqueLife.Woman && p.Lift > 0));
                    front = Math.Max(front, praying.Count(p => p.Role == MosqueLife.Man && Math.Abs(p.J - MosqueInterior.RowJ[0]) < 0.1));
                    checks++;
                    if (praying.Any(p => p.Posture != imam.Posture)) apart++;
                }
            }
            string day = friday ? "Friday" : "weekday";
            Check(bad == "" && life.Held == 1 && atStart >= (friday ? 40 : 24) && women >= 2 && front == rows.Count(r => Math.Abs(r.J - MosqueInterior.RowJ[0]) < 0.1) && apart <= 2 && checks > 100,
                "mosque: at noon on a " + day + " the rows fill from the front (" + atStart + " pray, " + women + " women in the gallery) and all move with the imam" + bad + (apart > 2 ? " out of step " + apart : ""));
            Check(life.Prayer == -1 && life.People.First(p => p.Role == MosqueLife.Imam).Spot.Group == "rest" && life.People.Count(p => p.Role == MosqueLife.Man || p.Role == MosqueLife.Woman) <= 16 && preached == friday && seated,
                "mosque: afterwards they leave and the imam sits again" + (friday ? "; on Friday he spoke from the minbar while all sat" : ""));
        }

        // looking in a minute after the time: the prayer is already going on
        MosqueLife late = new MosqueLife(3); late.Times = new[] { 5.0, 13.2, 17.0, 20.5, 22.0 };
        late.Step(0.1, 13.2 + 60.0 / 3600);
        late.Step(0.1, 13.2 + 60.0 / 3600);
        RoomPerson leader = late.People.First(p => p.Role == MosqueLife.Imam);
        Check(late.Together && late.People.Count(p => p.State == "row" && p.Arrived) >= 18 && Math.Abs(leader.I - 8) < 0.1 && leader.Posture != (int)Posture.None,
            "mosque: somebody who looks in just after the time finds the prayer going on");
        late.Times = new[] { 5.0, 13.2, 17.0, 20.5, 22.0 };
        for (int step = 0; step < 20; step++) late.Step(0.1, 15.0);                       // looked at again two hours later
        Check(late.Prayer == -1 && late.People.Count(p => p.Role == MosqueLife.Man && p.State == "row") == 0 && late.People.First(p => p.Role == MosqueLife.Imam).Spot.Group == "rest",
            "mosque: looked at again hours later, that prayer is over and the imam sits");
        MosqueLife one = new MosqueLife(9), two = new MosqueLife(9);
        for (int step = 0; step < 3000; step++) { one.Step(0.1, 12); two.Step(0.1, 12); }
        Check(one.People.Count == two.People.Count && one.People.Zip(two.People, (a, b) => Math.Abs(a.I - b.I) + Math.Abs(a.J - b.J)).All(d => d < 1e-9), "mosque: the same seed gives the same day");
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
        HashSet<int> counts = new HashSet<int>(); int unread = 0;
        for (int seed = 1; seed <= 3; seed++)
        {
            MarketLife life = new MarketLife(seed * 1000, seed);
            Dictionary<int, double> since = new Dictionary<int, double>();
            Dictionary<int, int> read = new Dictionary<int, int>();
            for (int step = 0; step < 36000; step++)
            {
                life.Step(0.1, 12.0);
                foreach (RoomPerson p in life.People)
                {
                    if (p.State == "pay" && p.Arrived) read[p.Id] = MarketLife.Scanned(p);
                    int through;
                    if (p.Leaving && p.Carry == MarketLife.Bag && read.TryGetValue(p.Id, out through)) { counts.Add(p.Items); if (through != p.Items) unread++; read.Remove(p.Id); }
                }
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
        Check(unread == 0 && counts.Count >= 4, "market: as many things pass the till as the shopper has collected (from " + (counts.Count == 0 ? 0 : counts.Min()) + " to " + (counts.Count == 0 ? 0 : counts.Max()) + ", " + unread + " left unread)");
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
