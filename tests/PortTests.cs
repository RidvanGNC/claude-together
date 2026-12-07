// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The cargo port (docs/rework/10, phase 18): the quay on the sea front; one berth where a container ship, a bulk carrier and a tanker take turns; the tugs and the pilot's boat that
// bring them in and see them off, without meeting the ship, each other, the little boats or the lighthouse, and without jumping.
static class PortTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Quay(Check);
        Ships(Check);
        Boats(Check);
        Cranes(Check);
        Yard(Check);
        Landward(Check);
    }

    static void Quay(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        int masts = 0, arms = 0, bollards = 0;
        string off = "";
        foreach (AnnexThing t in sheet.Things)
        {
            bool port = SeaSheet.OnPort(t.CentreI, t.CentreJ);
            if (t.Kind == AnnexKind.FloodMast) masts++;
            if (t.Kind == AnnexKind.LoadingArm) arms++;
            if (t.Kind == AnnexKind.Bollard && port) bollards++;
            if (port && sheet.GroundAt((int)t.CentreI, (int)t.CentreJ) == AnnexGround.Water && off == "") off = " " + t.Kind;
        }
        Check(masts >= 3 && arms == 1 && bollards >= 5 && off == "", "port: a quay with floodlights, bollards and a loading arm, all on firm ground" + off);
        Check(sheet.GroundAt(SeaSheet.PortI0 + 1, 70) == AnnexGround.Concrete && sheet.GroundAt(SeaSheet.PortI0 - 1, 70) == AnnexGround.Water && sheet.GroundAt(70, SeaSheet.PortJ1 + 1) == AnnexGround.Water, "port: it is built out into the water");
        bool brands = PortShow.Line.Length == PortShow.Lines;
        foreach (string id in PortShow.Line) { Brand b = Brands.Find(id); if (b == null || b.Sector != BrandSector.Shipping || b.Seen == "") brands = false; }
        Check(brands, "port: four made-up shipping lines, each searched for first");
    }

    static void Ships(Action<bool, string> Check)
    {
        string over = "", jump = "", order = "";
        Ship last = new Ship(); long lastN = -1;
        int[] kinds = new int[3];
        int moored = 0, samples = 0;
        const double dt = 0.1;
        for (double t = 0; t < 8 * PortShow.Period; t += dt)
        {
            long n = PortShow.Current(t);
            Ship s = PortShow.At(t);
            samples++;
            if (n != lastN) { lastN = n; kinds[s.Kind]++; last = new Ship(); }
            if (!s.Visible) { last = s; continue; }
            if ((s.I + PortShow.Beam / 2 > SeaSheet.PortI0 - 0.1 || s.J - PortShow.Long / 2 < SeaSheet.Quay + 1) && over == "") over = " " + N(s.I) + "," + N(s.J);
            if (last.Visible && Math.Abs(s.J - last.J) > s.Speed * dt + 0.6 && jump == "") jump = " " + N(last.J) + " to " + N(s.J);
            if (!last.Visible && s.J - PortShow.Long / 2 < AnnexSheets.Get("sea").Size + 4 && jump == "") jump = " appears at " + N(s.J);
            if (s.Moored) { moored++; if (Math.Abs(s.J - PortShow.StopJ) > 1e-6 && order == "") order = " moored at " + N(s.J); }
            if (s.Working && (!s.Moored || s.Ropes < 0.999) && order == "") order = " working with ropes " + N(s.Ropes);
            if (!s.Moored && s.Ropes > 0 && order == "") order = " ropes under way";
            last = s;
        }
        Check(kinds[PortShow.Container] == 4 && kinds[PortShow.Bulk] == 2 && kinds[PortShow.Tanker] == 2, "port: container ships, bulk carriers and tankers take turns (" + kinds[0] + ", " + kinds[1] + ", " + kinds[2] + ")");
        Check(over == "", "port: no ship lies over the quay or the promenade" + over);
        Check(jump == "", "port: ships come from beyond the map and move without jumps" + jump);
        Check(order == "" && moored > samples / 2, "port: ropes first, then the cargo; most of the time a ship lies at the berth" + order);
    }

    static double[] BoxOf(Tug u, int k)
    {
        double length = k == 2 ? 2.0 : PortShow.TugLong, beam = k == 2 ? 1.1 : PortShow.TugBeam;
        double w = u.Heading == 2 ? length : beam, d = u.Heading == 2 ? beam : length;
        return new[] { u.I - w / 2, u.I + w / 2, u.J - d / 2, u.J + d / 2 };
    }

    static bool Meet(double[] a, double[] b) { return a[0] < b[1] - 1e-6 && b[0] < a[1] - 1e-6 && a[2] < b[3] - 1e-6 && b[2] < a[3] - 1e-6; }

    static void Boats(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        double[] light = null;
        foreach (AnnexThing t in sheet.Things) if (t.Kind == AnnexKind.Lighthouse) light = new[] { t.I0, t.I1, t.J0, t.J1 };
        string meet = "", jump = "", never = "";
        Tug[] last = new Tug[PortShow.Tugs];
        bool[] pushed = new bool[PortShow.Tugs], went = new bool[PortShow.Tugs];
        int size = sheet.Size + 4;
        const double dt = 0.1;
        for (double t = 5 * PortShow.Period; t < 8 * PortShow.Period; t += dt)
        {
            Ship s = PortShow.At(t);
            double[] ship = s.Visible ? new[] { s.I - PortShow.Beam / 2, s.I + PortShow.Beam / 2, s.J - PortShow.Long / 2, s.J + PortShow.Long / 2 } : null;
            Tug[] now = new Tug[PortShow.Tugs];
            for (int k = 0; k < PortShow.Tugs; k++)
            {
                Tug u = now[k] = PortShow.TugAt(k, t);
                if (u.Visible)
                {
                    double[] box = BoxOf(u, k);
                    string at = " tug " + k + " at " + N(u.I) + "," + N(u.J) + " t " + N(t % PortShow.Period);
                    if (ship != null && Meet(box, ship) && meet == "") meet = at + " meets the ship";
                    if (Meet(box, light) && meet == "") meet = at + " meets the lighthouse";
                    if (box[1] > SeaSheet.PortI0 && box[2] < SeaSheet.PortJ1 && meet == "") meet = at + " meets the quay";
                    if (box[2] < SeaSheet.Quay && meet == "") meet = at + " on the land";
                    for (int b = 0; b < SeaShow.Boats; b++)
                    {
                        double bi, bj, bob;
                        SeaShow.Boat(b, t, out bi, out bj, out bob);
                        if (Meet(box, new[] { bi - 1.2, bi + 1.2, bj - 0.6, bj + 0.6 }) && meet == "") meet = at + " meets a little boat";
                    }
                    for (int other = 0; other < k; other++) if (now[other].Visible && Meet(box, BoxOf(now[other], other)) && meet == "") meet = at + " meets tug " + other;
                    if (u.Pushing) pushed[k] = true;
                    if (u.Heading == 1) went[k] = true;
                    if (last[k].Visible && Math.Abs(u.I - last[k].I) + Math.Abs(u.J - last[k].J) > 0.7 && jump == "") jump = at + " from " + N(last[k].I) + "," + N(last[k].J);
                    if (!last[k].Visible && t > 5 * PortShow.Period + dt && u.J - 2 < size && jump == "") jump = at + " appears";
                }
                else if (last[k].Visible && last[k].J - 2 < size && jump == "") jump = " tug " + k + " vanishes at " + N(last[k].I) + "," + N(last[k].J);
                last[k] = u;
            }
        }
        for (int k = 0; k < 2; k++) if (!pushed[k] || !went[k]) never += " tug " + k;
        Check(never == "" && went[2], "port: two tugs push the ship and draw off; the pilot's boat comes and goes" + never);
        Check(meet == "", "port: the tugs and the pilot meet nothing" + meet);
        Check(jump == "", "port: they come from beyond the map, go there, and never jump" + jump);
    }

    // how many containers lane k has: aboard its bay, in its stack, and on the way between them
    static int LaneCount(double t, int k)
    {
        int n = 0;
        for (int index = 0; index < PortYard.ShipRows * PortYard.ShipTiers; index++) if (PortYard.ShipHas(t, 2 * k, index)) n++;
        for (int row = 0; row < PortYard.Rows; row++) n += PortYard.YardHeight(t, k, row);
        if (PortYard.Crane(k, t).Loaded) n++;
        if (PortYard.Shuttle(k, t).Loaded) n++;
        if (PortYard.YardCrane(k, t).Loaded) n++;
        return n;
    }

    static bool Near(double a, double b) { return Math.Abs(a - b) < 0.25; }

    static void Cranes(Action<bool, string> Check)
    {
        string count = "", jump = "", through = "", hand = "", boom = "", leg = "";
        int moves = 0, whole = LaneCount(0, 0);
        const double dt = 0.05;
        for (int k = 0; k < PortYard.Lanes; k++)
        {
            Hoist crane = PortYard.Crane(k, 0), yard = PortYard.YardCrane(k, 0);
            Carrier car = PortYard.Shuttle(k, 0);
            int expect = LaneCount(0, k);
            for (double t = dt; t < 4 * PortShow.Period; t += dt)
            {
                Hoist c = PortYard.Crane(k, t), y = PortYard.YardCrane(k, t);
                Carrier a = PortYard.Shuttle(k, t);
                string at = " lane " + k + " t " + N(t % PortShow.Period);
                if (LaneCount(t, k) != expect && count == "") count = at + ": " + LaneCount(t, k) + " not " + expect;
                if ((Math.Abs(c.I - crane.I) > 0.4 || Math.Abs(c.Z - crane.Z) > 5 || Math.Abs(y.I - yard.I) > 0.4 || Math.Abs(y.Z - yard.Z) > 5 || Math.Abs(a.I - car.I) > 0.3) && jump == "") jump = at;
                // nothing that is carried or lowered goes into what stands
                for (int row = 0; row < PortYard.ShipRows; row++)
                {
                    if (Math.Abs(c.I - PortYard.ShipRowI(row)) >= PortYard.BoxWide - 0.001) continue;
                    int height = 0;
                    for (int tier = 0; tier < PortYard.ShipTiers; tier++) if (PortYard.ShipHas(t, 2 * k, tier * PortYard.ShipRows + row)) height = tier + 1;
                    double bottom = c.Loaded ? c.Z : c.Z + PortYard.Tier - 1, top = height == 0 ? PortYard.ShipDeck : PortYard.ShipDeck + height * PortYard.Tier - 1;
                    if (bottom < top - 0.5 && through == "") through = at + " the great crane in row " + row + ", " + N(bottom) + " below " + N(top);
                }
                for (int row = 0; row < PortYard.Rows; row++)
                {
                    if (Math.Abs(y.I - PortYard.YardRowI(row)) >= PortYard.BoxWide - 0.001) continue;
                    double bottom = y.Loaded ? y.Z : y.Z + PortYard.Tier - 1, top = PortYard.YardHeight(t, k, row) * PortYard.Tier - 1;
                    if (bottom < top - 0.5 && through == "") through = at + " the yard crane in row " + row + ", " + N(bottom) + " below " + N(top);
                }
                if (c.I < PortYard.LandI - 0.01 && c.Z < PortYard.ShipTravel - 0.5 && c.I > SeaSheet.PortI0 - 0.3 && through == "") through = at + " lowers onto the edge of the quay";
                // a container changes hands only where both are
                if (c.Loaded != crane.Loaded)
                {
                    bool onCarrier = Near(c.I, PortYard.LandI) && Near(a.I, PortYard.LandI) && Math.Abs(c.Z - PortYard.Deck) < 4;
                    bool onShip = c.I < SeaSheet.PortI0 && c.Z < PortYard.ShipTravel - 20;
                    if (!onCarrier && !onShip && hand == "") hand = at + " crane at " + N(c.I) + "," + N(c.Z) + " carrier " + N(a.I);
                    if (onCarrier && c.Loaded == a.Loaded && hand == "") hand = at + " crane and carrier both " + c.Loaded;
                    moves++;
                }
                if (y.Loaded != yard.Loaded)
                {
                    bool onCarrier = Near(y.I, PortYard.TransferI) && Near(a.I, PortYard.TransferI) && Math.Abs(y.Z - PortYard.Deck) < 4;
                    bool onStack = y.I > PortYard.TransferI + 0.5;
                    if (!onCarrier && !onStack && hand == "") hand = at + " yard crane at " + N(y.I) + "," + N(y.Z) + " carrier " + N(a.I);
                    if (onCarrier && y.Loaded == a.Loaded && hand == "") hand = at + " yard crane and carrier both " + y.Loaded;
                }
                if ((c.I < PortYard.WaterRailI || c.Loaded) && PortYard.BoomDown(t) < 0.999 && boom == "") boom = at + " works with the boom at " + N(PortYard.BoomDown(t));
                crane = c; yard = y; car = a;
            }
        }
        Check(whole > 20 && count == "", "port: a container is always in exactly one place: ship, crane, carrier, yard crane or stack" + count);
        Check(jump == "", "port: cranes and carriers move without jumps" + jump);
        Check(through == "", "port: nothing carried goes through a stack, on board or ashore" + through);
        Check(hand == "", "port: a container changes hands only where both are" + hand);
        Check(boom == "" && moves >= 3 * 2 * 2 * 6, "port: the booms are down while the cranes work; each takes six off and puts six back (" + moves + " changes)" + boom);
        // the lanes keep to themselves and the legs leave room for what passes
        for (int k = 0; k < PortYard.Lanes; k++)
        {
            double cj = PortYard.LaneJ(k);
            if (PortYard.BoxDeep / 2 + 0.15 > 2.3 - 0.15 && leg == "") leg = " legs";
            if (k > 0 && cj - PortYard.LaneJ(k - 1) < 2 * 2.45 && leg == "") leg = " lanes " + N(cj);
        }
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        foreach (AnnexThing t in sheet.Things)
        {
            if (!t.Solid) continue;
            for (int k = 0; k < PortYard.Lanes; k++)
            {
                double cj = PortYard.LaneJ(k);
                // the ground the carrier and the stack take, and the feet of the cranes
                if (t.I1 > PortYard.LandI - 0.5 && t.I0 < PortYard.YardEastI && t.J1 > cj - 1.9 && t.J0 < cj + 1.9 && leg == "") leg = " " + t.Kind + " in lane " + k;
                foreach (double i in new[] { PortYard.WaterRailI, PortYard.LandRailI, PortYard.YardWestI, PortYard.YardEastI })
                    foreach (double j in new[] { cj - 2.3, cj + 2.3 })
                        if (t.I0 < i + 0.13 && t.I1 > i - 0.13 && t.J0 < j + 0.14 && t.J1 > j - 0.14 && leg == "") leg = " " + t.Kind + " under a leg of lane " + k;
            }
        }
        Check(leg == "", "port: the crane lanes are clear of each other and of everything that stands" + leg);
    }

    static void Yard(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        string jump = "", count = "", solid = "", hand = "";
        const double dt = 0.05;
        Lifter m = PortYard.Straddle(0), r = PortYard.Stacker(0);
        int places = 0;
        for (double t = dt; t < 1200; t += dt)
        {
            Lifter a = PortYard.Straddle(t), b = PortYard.Stacker(t);
            string at = " t " + N(t);
            if ((Math.Abs(a.At - m.At) > 0.3 || Math.Abs(a.Z - m.Z) > 2 || Math.Abs(b.At - r.At) > 0.3 || Math.Abs(b.Z - r.Z) > 2) && jump == "") jump = at;
            int stand = 0;
            for (int s = 0; s < PortYard.StraddleSpot.Length; s++) if (PortYard.StraddleGround(t, s) >= 0) stand++;
            if (stand + (a.Loaded ? 1 : 0) != 2 && count == "") count = at + " straddle carrier: " + stand;
            places = (PortYard.StackerOnStack(t) ? 1 : 0) + (PortYard.StackerOnGround(t) ? 1 : 0) + (b.Loaded ? 1 : 0);
            if (places != 1 && count == "") count = at + " reach stacker: " + places;
            if (a.Loaded != m.Loaded && (a.Z > 1 || Math.Abs(a.At - PortYard.StraddleSpot[0]) > 0.01 && Math.Abs(a.At - PortYard.StraddleSpot[1]) > 0.01 && Math.Abs(a.At - PortYard.StraddleSpot[2]) > 0.01) && hand == "") hand = at + " straddle at " + N(a.At);
            if (b.Loaded != r.Loaded && !(Near(b.At, PortYard.StackerAtGround) && b.Z < 1) && !(Near(b.At, PortYard.StackerAtStack) && Math.Abs(b.Z - PortYard.Tier) < 1) && hand == "") hand = at + " stacker at " + N(b.At) + "," + N(b.Z);
            // the machines stay clear of everything that stands
            foreach (AnnexThing thing in sheet.Things)
            {
                if (!thing.Solid) continue;
                if (thing.I0 < PortYard.StraddleI + 0.8 && thing.I1 > PortYard.StraddleI - 0.8 && thing.J0 < a.At + 2.2 && thing.J1 > a.At - 2.2 && solid == "") solid = at + " straddle carrier in " + thing.Kind;
                if (thing.I0 < b.At + 1.4 && thing.I1 > b.At - 1.0 && thing.J0 < PortYard.StackerJ + 0.75 && thing.J1 > PortYard.StackerJ - 0.75 && solid == "") solid = at + " reach stacker in " + thing.Kind;
                double ci = b.At - PortYard.StackerReach;
                if (b.Z < PortYard.Tier * 3 && thing.I0 < ci + 0.36 && thing.I1 > ci - 0.36 && thing.J0 < PortYard.StackerJ + 1.7 && thing.J1 > PortYard.StackerJ - 1.7 && solid == "") solid = at + " the stacker's box in " + thing.Kind;
            }
            m = a; r = b;
        }
        Check(jump == "", "port: the straddle carrier and the reach stacker move without jumps" + jump);
        Check(count == "" && hand == "", "port: their containers are never lost or doubled, and change only on the ground or the stack" + count + hand);
        Check(solid == "", "port: they drive clear of the stacks and masts" + solid);
    }

    static void Landward(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        string meet = "", solid = "", jump = "", barrier = "", off = "", fork = "";
        const double dt = 0.05;
        PortLorry[] last = new PortLorry[PortGate.Stations];
        bool containers = false, closed = false;
        for (double t = 0; t < 12 * PortGate.Period; t += dt)
        {
            List<double[]> parts = new List<double[]>();
            string at = " t " + N(t);
            for (int age = 0; age < PortGate.Stations; age++)
            {
                PortLorry l = PortGate.Lorry(age, t);
                if (!l.Visible) continue;
                if (l.Container) containers = true; else closed = true;
                double[] cab = PortGate.Footprint(l.I, l.J, l.Heading, PortGate.CabLong), trailer = PortGate.Footprint(l.TrailerI, l.TrailerJ, l.TrailerHeading, PortGate.TrailerLong);
                foreach (double[] part in new[] { cab, trailer })
                {
                    foreach (double[] other in parts) if (Meet(part, other) && meet == "") meet = at + " age " + age + " at " + N(part[0]) + "," + N(part[2]);
                    foreach (AnnexThing thing in sheet.Things)
                        if (thing.Solid && Meet(part, new[] { thing.I0, thing.I1, thing.J0, thing.J1 }) && solid == "") solid = at + " a lorry in " + thing.Kind + " at " + N(part[0]) + "," + N(part[2]);
                    // at the second turn a trailer swings a little south of the land's old edge, onto the quay's concrete, short of the crane rails
                    if ((part[3] > SeaSheet.Quay + 1 || part[0] < SeaSheet.PortI0) && off == "") off = at + " off the lorries' ground at " + N(part[0]) + "," + N(part[3]);
                    if (part[0] < PortGate.GateI && part[1] > PortGate.GateI && Math.Abs((part[2] + part[3]) / 2 - PortGate.InJ) < 0.5 && PortGate.InBarrier(t) < 0.95 && barrier == "") barrier = at + " the way in: " + N(PortGate.InBarrier(t));
                    if (part[0] < PortGate.ExitI && part[1] > PortGate.ExitI && Math.Abs((part[2] + part[3]) / 2 - PortGate.OutJ) < 0.5 && PortGate.OutBarrier(t) < 0.95 && barrier == "") barrier = at + " the way out: " + N(PortGate.OutBarrier(t));
                }
                parts.Add(cab); parts.Add(trailer);
                // the same lorry a moment ago: of the same age, or one age younger when a new period began
                bool turned = Math.Floor(t / PortGate.Period) != Math.Floor((t - dt) / PortGate.Period);
                int before = turned ? age - 1 : age;
                if (t > dt && before >= 0 && last[before].Visible)
                    if (Math.Abs(l.I - last[before].I) + Math.Abs(l.J - last[before].J) + Math.Abs(l.TrailerI - last[before].TrailerI) + Math.Abs(l.TrailerJ - last[before].TrailerJ) > 0.5 && jump == "") jump = at + " age " + age;
                // a lorry comes and goes beyond the east edge only
                if ((age == 0 && !l.Moving || age == PortGate.Stations - 1 && t % PortGate.Period > PortGate.Period - dt) && Math.Min(cab[0], trailer[0]) < SeaSheet.Dim && off == "") off = at + " seen to come or go at " + N(l.I);
            }
            for (int age = 0; age < PortGate.Stations; age++) last[age] = PortGate.Lorry(age, t);
            double fi; int way; bool loaded;
            PortGate.Forklift(t, out fi, out way, out loaded);
            double[] lift = { fi - 0.75, fi + 0.75, PortGate.DockJ - 0.32, PortGate.DockJ + 0.32 };
            foreach (double[] part in parts) if (Meet(lift, part) && fork == "") fork = at + " meets a lorry";
            foreach (AnnexThing thing in sheet.Things) if (thing.Solid && Meet(lift, new[] { thing.I0, thing.I1, thing.J0, thing.J1 }) && fork == "") fork = at + " meets " + thing.Kind + " at " + N(fi);
        }
        Check(containers && closed && meet == "", "port: lorries with containers and with closed bodies, never one into another" + meet);
        Check(solid == "", "port: the lorries drive clear of the buildings, the fence and the posts" + solid);
        Check(jump == "" && off == "", "port: they come and go beyond the east edge and never jump" + jump + off);
        Check(barrier == "", "port: the barriers are up when a lorry goes through" + barrier);
        Check(fork == "", "port: the forklift keeps to its strip beside the lorry" + fork);
        string stand = "";
        foreach (AnnexWalker w in sheet.Walkers)
            for (double t = 43200; t < 43500; t += 1.0)
            {
                AnnexMover m = w.At(t);
                if (SeaSheet.OnPort(m.I, m.J) && !sheet.CanStand(m.I, m.J) && stand == "") stand = " at " + N(m.I) + "," + N(m.J);
            }
        int port = 0;
        foreach (AnnexWalker w in sheet.Walkers) if (w.Kind == Casting.Docker || w.Kind == Casting.Seafarer) port++;
        Check(port >= 10 && stand == "", "port: dockers and ships' officers, none inside anything (" + port + ")" + stand);
        CharacterLook docker = Casting.Of(1, Casting.Docker), officer = Casting.Of(1, Casting.Seafarer);
        Check(docker.Top == TopKind.HiVis && docker.Head == HeadGear.HardHat && officer.Head == HeadGear.PeakCap, "port: dockers wear high visibility and hard hats; officers their caps");
    }
}
