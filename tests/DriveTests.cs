// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The drive-through (docs/rework/10, phase 13): the house, its lanes and boards on the map; the queue of cars (never into one another or a road car, no jumps, only on asphalt, they stand at
// the boards and the windows); the plan of the house inside; a day in it: the cooks work, the windows serve the cars of the street, people order, eat and take away.
static class DriveTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Cars(Check, 12.0, 1500);
        Cars(Check, 7.0, 600);
        Cars(Check, 23.5, 1790);
        Plan(Check);
        Day(Check);
    }

    static void Map(Action<bool, string> Check)
    {
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        AnnexThing house = null; int boards = 0, canopy = 0, sign = 0;
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.Kind == AnnexKind.DriveThru) house = t;
            if (t.Kind == AnnexKind.OrderBoard) boards++;
            if (t.Kind == AnnexKind.DriveCanopy) canopy++;
            if (t.Kind == AnnexKind.DriveSign) sign++;
        }
        Check(house != null && house.Enter == "drivethru:0" && boards == 2 && canopy == 1 && sign == 1, "drive: the house leads in, two order boards, the roof over the windows and the sign");
        Check(Brands.Find("burgalo").Seen.Length > 0, "drive: the made-up name was searched");
        string blocked = "";
        for (double j = CommerceSheet.DriveJ1 + 0.3; j < 75.0; j += 0.4) if (!sheet.CanStand(CommerceSheet.DriveDoor, j)) blocked += " " + j;
        Check(blocked == "", "drive: the way to the door is free" + blocked);
        string walkers = "";
        foreach (AnnexWalker w in sheet.Walkers)
            for (double s = 43200; s < 43500; s += 1.0)
            {
                double[] at = w.Way[0];
                if (w.Away(s)) continue;
                AnnexMover q = w.At(s);
                if (q.J > 50 && q.I < 46 && !sheet.CanStand(q.I, q.J)) { walkers = " " + q.I.ToString("0.0") + "," + q.J.ToString("0.0") + " from " + at[0] + "," + at[1]; break; }
                if (q.J > 50 && q.I < 46 && sheet.GroundAt((int)q.I, (int)q.J) == AnnexGround.Asphalt && q.I > 20.5) { walkers = " in a lane " + q.I.ToString("0.0") + "," + q.J.ToString("0.0"); break; }
            }
        Check(walkers == "", "drive: nobody walks through a thing or into a lane" + walkers);
    }

    static void Box(SiteCar c, out double i0, out double i1, out double j0, out double j1)
    {
        double half = AssetLights.CarLen[c.Kind] / 24.0 / 2, side = 7.45 / 24.0;
        double a = c.Axis == 0 ? half : side, b = c.Axis == 0 ? side : half;
        i0 = c.I - a; i1 = c.I + a; j0 = c.J - b; j1 = c.J + b;
    }

    static bool Touch(SiteCar a, SiteCar b)
    {
        double ai0, ai1, aj0, aj1, bi0, bi1, bj0, bj1;
        Box(a, out ai0, out ai1, out aj0, out aj1); Box(b, out bi0, out bi1, out bj0, out bj1);
        return ai0 < bi1 - 0.02 && bi0 < ai1 - 0.02 && aj0 < bj1 - 0.02 && bj0 < aj1 - 0.02;
    }

    static void Cars(Action<bool, string> Check, double hour, int span)
    {
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        string name = "drive: from " + hour + " h: ";
        string touch = "", jump = "", off = "", house = "";
        Dictionary<long, SiteCar> last = new Dictionary<long, SiteCar>();
        int most = 0, paid = 0, picked = 0, ordered = 0;
        long lastPay = -1, lastPick = -1, lastOrder = -1;
        double start = hour * 3600;
        for (double s = start; s < start + span && s < 86400; s += 0.1)
        {
            List<SiteCar> cars = DriveShow.Cars(s);
            most = Math.Max(most, cars.Count);
            for (int a = 0; a < cars.Count; a++)
            {
                SiteCar c = cars[a];
                for (int b = a + 1; b < cars.Count; b++) if (touch == "" && Touch(c, cars[b])) touch = " at " + s.ToString("0.0") + ": " + c.I.ToString("0.0") + "," + c.J.ToString("0.0") + " and " + cars[b].I.ToString("0.0") + "," + cars[b].J.ToString("0.0");
                for (int k = 0; k < CommerceShow.RoadCars; k++) if (touch == "" && Touch(c, CommerceShow.RoadCar(k, s))) touch = " a road car at " + s.ToString("0.0") + ": " + c.I.ToString("0.0") + "," + c.J.ToString("0.0");
                if (c.I >= 0 && c.J >= 0 && c.I < CommerceSheet.Dim && c.J < CommerceSheet.Dim)
                {
                    AnnexGround g = sheet.GroundAt((int)c.I, (int)c.J);
                    if (off == "" && g != AnnexGround.Asphalt && g != AnnexGround.Road) off = " " + c.I.ToString("0.0") + "," + c.J.ToString("0.0") + " on " + g;
                }
                double i0, i1, j0, j1; Box(c, out i0, out i1, out j0, out j1);
                if (house == "" && i0 < CommerceSheet.DriveI1 && i1 > CommerceSheet.DriveI0 && j0 < CommerceSheet.DriveJ1 && j1 > CommerceSheet.DriveJ0) house = " " + c.I.ToString("0.0") + "," + c.J.ToString("0.0");
            }
            long from = (long)Math.Floor((s - 110) / DriveShow.Period);
            for (long n = Math.Max(0, from); n <= from + 14; n++)
            {
                SiteCar c = DriveShow.Car(n, s);
                SiteCar p;
                if (!c.Visible) { if (last.TryGetValue(n, out p) && p.J < 96 && p.I < 96 && jump == "") jump = " gone at " + p.I.ToString("0.0") + "," + p.J.ToString("0.0"); last.Remove(n); continue; }
                if (last.TryGetValue(n, out p)) { if (jump == "" && Math.Abs(p.I - c.I) + Math.Abs(p.J - c.J) > 0.7) jump = " " + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + " to " + c.I.ToString("0.0") + "," + c.J.ToString("0.0"); }
                else if (s > start + 1 && jump == "" && c.J < 96 && c.I < 96) jump = " appears at " + c.I.ToString("0.0") + "," + c.J.ToString("0.0");
                last[n] = c;
            }
            long pay = DriveShow.AtWindow(DriveShow.Pay, s), pick = DriveShow.AtWindow(DriveShow.Pickup, s), order = DriveShow.AtBoard(0, s);
            if (pay >= 0 && pay != lastPay) { lastPay = pay; paid++; if (Math.Abs(DriveShow.Car(pay, s).J - DriveShow.PayJ) > 0.01 || Math.Abs(DriveShow.Car(pay, s).I - DriveShow.LaneB) > 0.01) off = " not at the pay window"; }
            if (pick >= 0 && pick != lastPick) { lastPick = pick; picked++; if (Math.Abs(DriveShow.Car(pick, s).J - DriveShow.PickJ) > 0.01) off = " not at the pickup window"; }
            if (order >= 0 && order != lastOrder) { lastOrder = order; ordered++; if (Math.Abs(DriveShow.Car(order, s).J - DriveShow.OrderJ) > 0.01 || Math.Abs(DriveShow.Car(order, s).I - DriveShow.LaneA) > 0.01) off = " not at the order board"; }
        }
        Check(touch == "", name + "no car ever touches another" + touch);
        Check(jump == "", name + "no car jumps, appears or vanishes on the map" + jump);
        Check(off == "", name + "cars keep to the asphalt and stand at the board and the windows" + off);
        Check(house == "", name + "no car goes into the house" + house);
        if (hour < 23) Check(most >= 4 && paid >= 10 && picked >= 10 && ordered >= 5, name + "a queue goes round (most " + most + ", paid " + paid + ", picked " + picked + ", ordered " + ordered + ")");
        else Check(DriveShow.Cars(86399).Count == 0 && DriveShow.Cars(3 * 3600).Count == 0, name + "everybody has gone by midnight and nobody comes at night");
    }

    static void Plan(Action<bool, string> Check)
    {
        Interior r = DriveInterior.Make();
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
        Check(noWay == "", "drive: inside: from the door one can walk to every place" + noWay);
        Check(overlap == "", "drive: inside: nothing stands in anything else or outside" + overlap);
        string stuck = "";
        foreach (RoomSpot s in r.Spots) if (!s.Sit && !r.Walkable(s.I, s.J)) stuck += " " + s.Group + s.Index;
        Check(stuck == "", "drive: inside: every place to stand on is free floor" + stuck);
        string missing = "";
        foreach (RoomThing t in r.Things)
        {
            if (AssetInteriors.IsStructure(InteriorKind.DriveThru, t.Kind)) continue;
            if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece p) { return p.Room == InteriorKind.DriveThru && p.Kind == t.Kind; })) missing += " " + t.Kind;
        }
        Check(missing == "", "drive: inside: every thing in the plan is in the catalogue" + missing);
        Check(r.SpotsOf("cook").Count == 3 && r.SpotsOf("paywin").Count == 1 && r.SpotsOf("pickwin").Count == 1 && r.SpotsOf("order").Count == 2 && r.SpotsOf("t0").Count == 2, "drive: inside: the kitchen, the two windows, the tills and the tables are there");
    }

    static int Count(InteriorLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(Action<bool, string> Check)
    {
        DriveLife life = new DriveLife(7);
        string walk = "", jump = "";
        int stirring = 0, reaching = 0, carrying = 0, most = 0, atNight = 0;
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        double hour = 12.0;
        for (int k = 0; k < 9000; k++)
        {
            hour = 12.0 + k * 0.1 / 3600.0;
            life.Step(0.1, hour);
            most = Math.Max(most, Count(life, DriveLife.Customer));
            foreach (RoomPerson p in life.People)
            {
                if (p.Role == DriveLife.Cook && p.Posture == DriveLife.PostureStir) stirring++;
                if (p.Role == DriveLife.PickWindow && p.Posture == DriveLife.PostureReach) reaching++;
                if (p.Role == DriveLife.Packer && p.Carry == DriveLife.Tray) carrying++;
                double[] at;
                if (last.TryGetValue(p.Id, out at) && jump == "" && Math.Abs(at[0] - p.I) + Math.Abs(at[1] - p.J) > 1.5) jump = " " + p.Role + " " + at[0].ToString("0.0") + "," + at[1].ToString("0.0") + " to " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
                last[p.Id] = new[] { p.I, p.J };
                if (p.Walking && walk == "" && p.Way.Count > 1 && !life.Room.Walkable(p.I, p.J)) walk = " role " + p.Role + " at " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
            }
        }
        Check(walk == "" && jump == "", "drive: a day: nobody walks through a thing or jumps" + walk + jump);
        Check(life.Payments >= 20 && life.Bags >= 20, "drive: a day: the windows serve the cars of the street (" + life.Payments + " paid, " + life.Bags + " bags)");
        Check(life.Orders >= 15 && life.Eaten >= 5 && life.TakenAway >= 4, "drive: a day: people order, eat and take away (" + life.Orders + ", " + life.Eaten + ", " + life.TakenAway + ")");
        Check(stirring > 100 && reaching > 100 && carrying > 10 && most >= 3, "drive: a day: the cooks work, the window staff reach out, trays are carried (" + stirring + ", " + reaching + ", " + carrying + ", " + most + ")");
        for (int k = 0; k < 6000; k++) { life.Step(0.1, 3.0); }
        atNight = life.People.Count;
        Check(atNight == 0, "drive: a day: at night the house is empty (" + atNight + ")");
    }
}
