// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The map of new places: what stands on it, the launch of the shuttle, the clock, the traffic and the people.
static class AnnexTests
{
    public static void Run(Action<bool, string> Check)
    {
        Map(Check);
        Launch(Check);
        Clock(Check);
        Roads(Check);
        Moving(Check);
    }

    static bool Overlap(double a0, double a1, double b0, double b1) { return a0 < b1 - 1e-6 && b0 < a1 - 1e-6; }

    // a thing within r of a place, if any
    static AnnexThing Hit(double i, double j, double r)
    {
        foreach (AnnexThing t in AnnexMap.Things)
            if (t.Solid && i + r > t.I0 && i - r < t.I1 && j + r > t.J0 && j - r < t.J1) return t;
        return null;
    }

    static void Map(Action<bool, string> Check)
    {
        IList<AnnexThing> things = AnnexMap.Things;
        string bad = "";
        for (int a = 0; a < things.Count; a++)
        {
            AnnexThing t = things[a];
            if (t.I1 <= t.I0 || t.J1 <= t.J0 || t.I0 < 0 || t.J0 < 0 || t.I1 > AnnexMap.Size || t.J1 > AnnexMap.Size) bad += " " + t.Kind + " off the map;";
            for (double i = t.I0 + 0.01; i < t.I1; i += 0.25)
                for (double j = t.J0 + 0.01; j < t.J1; j += 0.25)
                    if (AnnexMap.OnRoad(i, j)) { bad += " " + t.Kind + " on a road;"; i = j = 99; }
            for (int b = a + 1; b < things.Count; b++)
            {
                AnnexThing u = things[b];
                if (t.Solid && u.Solid && Overlap(t.I0, t.I1, u.I0, u.I1) && Overlap(t.J0, t.J1, u.J0, u.J1)) bad += " " + t.Kind + " at " + t.I0 + "," + t.J0 + " in " + u.Kind + ";";
            }
        }
        Check(bad == "", "annex: everything stands on the map, off the roads and clear of each other:" + bad);

        bool own = true;
        foreach (AnnexThing t in things)
        {
            if (t.Kind == AnnexKind.Tree) continue;                 // trees grow everywhere
            AnnexPlace place = AnnexMap.PlaceAt(t.CentreI, t.CentreJ);
            AnnexPlace want = t.Kind < 20 ? AnnexPlace.Clock : t.Kind < 40 ? AnnexPlace.Shuttle : t.Kind < 60 ? AnnexPlace.Factory : AnnexPlace.Military;
            if (place != want) own = false;
        }
        Check(own, "annex: every thing stands in the quarter of its own place");

        int[] must = { AnnexKind.ClockTower, AnnexKind.ServiceTower, AnnexKind.Assembly, AnnexKind.CountdownBoard, AnnexKind.BrickHall, AnnexKind.SawtoothHall, AnnexKind.Column, AnnexKind.Flare, AnnexKind.Silo, AnnexKind.Watchtower, AnnexKind.Barracks, AnnexKind.Hangar, AnnexKind.Radome, AnnexKind.RadarHut, AnnexKind.Gate };
        bool all = true;
        foreach (int kind in must) { bool found = false; foreach (AnnexThing t in things) if (t.Kind == kind) found = true; if (!found) all = false; }
        Check(all, "annex: the clock tower, the launch pad, four different factories and the base are there");

        bool ground = AnnexMap.GroundAt(22, 5) == AnnexGround.Road && AnnexMap.GroundAt(-3, 21) == AnnexGround.Road && AnnexMap.GroundAt(14, 13) == AnnexGround.Trench && AnnexMap.GroundAt(40, 14) == AnnexGround.Asphalt;
        Check(ground, "annex: the roads cross and go on beyond the map, the flame trench and the landing place are where they belong");
    }

    static void Launch(Action<bool, string> Check)
    {
        bool order = true, climbs = true, continuous = true, armed = true;
        double last = -1, lastUnit = AnnexShow.Launch(0).UnitI;
        bool lastStanding = true;
        for (double s = 0; s < AnnexShow.LaunchEvery * 2; s += 0.05)
        {
            LaunchPose p = AnnexShow.Launch(s);
            if (p.Boosters > 0 && (p.Arm < 0.999 || p.Cap < 0.999 || p.Engines < 0.999)) order = false;
            if (p.Engines > 0 && p.Arm < 0.999) armed = false;
            if (p.Boosters > 0 && p.Altitude < last - 1e-6) climbs = false;
            last = p.Boosters > 0 ? p.Altitude : -1;
            if (Math.Abs(p.UnitI - lastUnit) > 0.1) continuous = false;
            if (p.Standing && lastStanding && p.Altitude > 0 && p.Altitude < 1 && s % AnnexShow.LaunchEvery < AnnexShow.LiftOff) order = false;
            lastUnit = p.UnitI; lastStanding = p.Standing;
        }
        Check(order && armed, "annex: the arm and the hood are out of the way before the engines burn and the boosters light");
        Check(climbs && continuous, "annex: the shuttle only climbs, and the platform never jumps");
        LaunchPose wait = AnnexShow.Launch(30), high = AnnexShow.Launch(220), empty = AnnexShow.Launch(236), back = AnnexShow.Launch(290);
        Check(!wait.Lifted && wait.Standing && Math.Abs(wait.UnitI - AnnexMap.PadI) < 1e-6 && high.Altitude > 1000 && !empty.Standing && back.Standing && Math.Abs(back.UnitI - AnnexMap.PadI) < 1e-6,
            "annex: it waits on the pad, flies away, and the next one has rolled out to the pad before the cycle ends");
        Check(AnnexShow.Countdown(AnnexShow.Launch(0)) == "T-03:20" && AnnexShow.Countdown(AnnexShow.Launch(199.5)) == "T-00:01" && AnnexShow.Countdown(AnnexShow.Launch(212.4)) == "T+00:12" && AnnexShow.Countdown(AnnexShow.Launch(250)) == "T-04:10",
            "annex: the board counts down to the lift off and a little way up from it");
        LaunchPose out1 = AnnexShow.Launch(238), door = AnnexShow.Launch(250);
        Check(out1.Door > 0.99 && door.Door > 0.99 && AnnexShow.Launch(100).Door < 0.01, "annex: the great door is open while the platform goes in and comes out");
    }

    static void Clock(Action<bool, string> Check)
    {
        double h, m, s;
        AnnexShow.Hands(15 * 3600 + 30 * 60 + 15, out h, out m, out s);
        Check(Math.Abs(h - (3.5 + 0.25 / 60) / 12) < 1e-6 && Math.Abs(m - (30.25 / 60)) < 1e-6 && Math.Abs(s - 0.25) < 1e-6, "annex: the hands show the real time");
        int stroke, strokes;
        double t = AnnexShow.Bell(15 * 3600 + 4.5, out stroke, out strokes);
        bool three = t >= 0 && strokes == 3 && stroke == 3;
        bool quiet = AnnexShow.Bell(15 * 3600 + 6.2, out stroke, out strokes) < 0;
        bool noon = AnnexShow.Bell(12 * 3600 + 23, out stroke, out strokes) >= 0 && strokes == 12 && stroke == 12;
        bool quarter = AnnexShow.Bell(15 * 3600 + 15 * 60 + 1, out stroke, out strokes) >= 0 && strokes == 1;
        Check(three && quiet && noon && quarter, "annex: the bell strikes the hour and swings once on the quarters");
        bool up = AnnexPeople.Pigeon(3, 15 * 3600 + 4.5).Z > 20, down = AnnexPeople.Pigeon(3, 15 * 3600 + 60).Z == 0;
        Check(up && down, "annex: the pigeons fly up when the bell begins and settle again");
    }

    static void Roads(Action<bool, string> Check)
    {
        bool clear = true, onRoad = true;
        for (double s = 0; s < 2 * AnnexShow.Lap / AnnexShow.CarSpeed; s += 0.05)
        {
            AnnexCar[] cars = new AnnexCar[AnnexShow.Cars];
            for (int k = 0; k < cars.Length; k++) cars[k] = AnnexShow.Car(k, s);
            for (int a = 0; a < cars.Length; a++)
            {
                if (!AnnexMap.OnRoad(cars[a].I, cars[a].J)) onRoad = false;
                double ai = cars[a].Axis == 0 ? AssetLights.CarLen[cars[a].Kind] / 48 : 0.34, aj = cars[a].Axis == 1 ? AssetLights.CarLen[cars[a].Kind] / 48 : 0.34;
                for (int b = a + 1; b < cars.Length; b++)
                {
                    double bi = cars[b].Axis == 0 ? AssetLights.CarLen[cars[b].Kind] / 48 : 0.34, bj = cars[b].Axis == 1 ? AssetLights.CarLen[cars[b].Kind] / 48 : 0.34;
                    if (Math.Abs(cars[a].I - cars[b].I) < ai + bi && Math.Abs(cars[a].J - cars[b].J) < aj + bj) clear = false;
                }
            }
        }
        Check(onRoad && clear, "annex: the cars keep to the roads and never touch at the crossing");
    }

    static void Moving(Action<bool, string> Check)
    {
        string walked = "";
        for (double s = 0; s < 600 && walked == ""; s += 0.2)
            foreach (AnnexWalker w in AnnexPeople.Walkers)
            {
                if (w.Away(s)) continue;
                AnnexMover m = w.At(s);
                AnnexThing t = Hit(m.I, m.J, 0.1);
                if (t != null) walked = " through " + t.Kind + " at " + m.I.ToString("0.00") + "," + m.J.ToString("0.00");
                else if (AnnexMap.OnRoad(m.I, m.J)) walked = " on the road at " + m.I.ToString("0.00") + "," + m.J.ToString("0.00");
                if (walked != "") break;
            }
        Check(walked == "", "annex: nobody walks through a thing or into a road:" + walked);

        bool drill = true, fork = true;
        for (double s = 0; s < 120; s += 0.1)
        {
            for (int k = 0; k < AnnexShow.Soldiers; k++) { AnnexMover m = AnnexShow.Soldier(k, s); if (Hit(m.I, m.J, 0.15) != null) drill = false; }
            bool loaded; AnnexMover f = AnnexShow.Forklift(s, out loaded);
            if (Hit(f.I, f.J, 0.25) != null) fork = false;
        }
        Check(drill && fork, "annex: the squad at drill and the forklift stay clear of everything");

        bool smooth = true, flew = false, landed = true;
        double rotor;
        AnnexMover was = AnnexShow.Heli(0, out rotor);
        for (double s = 0.05; s < AnnexShow.HeliEvery * 2; s += 0.05)
        {
            AnnexMover m = AnnexShow.Heli(s, out rotor);
            if (Math.Abs(m.I - was.I) > 0.2 || Math.Abs(m.J - was.J) > 0.2 || Math.Abs(m.Z - was.Z) > 2) smooth = false;
            if (m.Z > 70 && Math.Abs(m.I - AnnexMap.HeliI) > 3) flew = true;
            if (m.Z <= 0.01 && (Math.Abs(m.I - AnnexMap.HeliI) > 0.01 || Math.Abs(m.J - AnnexMap.HeliJ) > 0.01)) landed = false;
            if (m.Z > 0.5 && rotor < 0.99) landed = false;
            was = m;
        }
        Check(smooth && flew && landed, "annex: the helicopter takes off, flies round and lands on its place with the rotor turning");

        bool gate = true, out_ = false;
        for (double s = 0; s < AnnexShow.GateEvery * 2; s += 0.05)
        {
            double bar; AnnexMover m = AnnexShow.GateTruck(s, out bar);
            if (m.J + 0.9 > AnnexMap.FenceJ && m.J - 0.9 < AnnexMap.FenceJ && bar < 0.99) gate = false;
            if (m.J > 19.5) out_ = true;
        }
        Check(gate && out_, "annex: the truck passes the gate only under a raised barrier");

        bool belt = true;
        for (double s = 0; s < 40; s += 0.1) for (int k = 0; k < AnnexShow.Boxes; k++) { double i = AnnexShow.Box(k, s); if (i < 12 || i > 18.4) belt = false; }
        Check(belt, "annex: the boxes stay on the belt up to the truck");
    }
}
