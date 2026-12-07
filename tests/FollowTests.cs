// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the follow camera: where it should look, the doors it goes through one at a time, and how it slides.
using System;
using System.Collections.Generic;
using ClaudeTogether;

static class FollowTests
{
    // a tiny model of the window: what each step does to the level and the room
    static void Apply(FollowStep s, ref int level, ref InteriorKind kind, ref int variant)
    {
        switch (s.Act)
        {
            case FollowAct.EnterWorld: level = 2; break;
            case FollowAct.LeaveWorld: level = 0; break;
            case FollowAct.Elevator: level = 1 - level; break;
            case FollowAct.EnterRoom: { string[] p = s.Room.Split(':'); kind = (InteriorKind)Enum.Parse(typeof(InteriorKind), p[0]); variant = int.Parse(p[1]); level = 3; break; }
            case FollowAct.LeaveRoom: level = 2; break;
            case FollowAct.LeaveMap: level = 2; break;
        }
    }

    public static void Run(Action<bool, string> Check)
    {
        CityMap.Use(0);
        // from every place the camera can be, to every place it can be sent: it gets there in a few steps and then stays
        int worst = 0, failed = 0, wandered = 0;
        List<FollowTarget> targets = new List<FollowTarget>();
        foreach (int lv in new[] { 0, 1 }) { FollowTarget t = new FollowTarget(); t.Kind = WhereKind.Office; t.Level = lv; targets.Add(t); }
        { FollowTarget t = new FollowTarget(); t.Kind = WhereKind.Street; targets.Add(t); }
        foreach (InteriorKind k in new[] { InteriorKind.Market, InteriorKind.Bank, InteriorKind.Library, InteriorKind.Home }) { FollowTarget t = new FollowTarget(); t.Kind = k == InteriorKind.Home ? WhereKind.Home : WhereKind.Place; t.Room = k; t.Variant = k == InteriorKind.Home ? 214 : 2; targets.Add(t); }
        for (int start = 0; start <= 4; start++)
            foreach (FollowTarget t in targets)
            {
                int level = start; InteriorKind kind = InteriorKind.Bank; int variant = 0;
                int steps = 0;
                while (steps < 10)
                {
                    FollowStep s = FollowCam.Next(level, kind, variant, t);
                    if (s.Act == FollowAct.None) break;
                    Apply(s, ref level, ref kind, ref variant);
                    steps++;
                }
                worst = Math.Max(worst, steps);
                if (steps >= 10) failed++;
                bool right = t.Kind == WhereKind.Office ? level == t.Level : t.Kind == WhereKind.Street ? level == 2 : (level == 3 && kind == t.Room && variant == t.Variant);
                if (!right) wandered++;
                // having arrived, it stays
                if (FollowCam.Next(level, kind, variant, t).Act != FollowAct.None) wandered++;
            }
        Check(failed == 0 && wandered == 0 && worst <= 4, "follow: from any view the camera reaches any place in at most " + worst + " steps and stays there");

        // the camera does not go through a door that is not on the way
        FollowTarget street = new FollowTarget(); street.Kind = WhereKind.Street;
        Check(FollowCam.Next(2, InteriorKind.Bank, 0, street).Act == FollowAct.None && FollowCam.Next(0, InteriorKind.Bank, 0, street).Act == FollowAct.EnterWorld && FollowCam.Next(1, InteriorKind.Bank, 0, street).Act == FollowAct.Elevator && FollowCam.Next(3, InteriorKind.Bank, 0, street).Act == FollowAct.LeaveRoom,
            "follow: to follow somebody in the street the camera goes out of the office (by the elevator first when upstairs), out of a building, and stays");
        FollowTarget room = new FollowTarget(); room.Kind = WhereKind.Place; room.Room = InteriorKind.Market; room.Variant = 3;
        Check(FollowCam.Next(3, InteriorKind.Market, 3, room).Act == FollowAct.None && FollowCam.Next(3, InteriorKind.Market, 4, room).Act == FollowAct.EnterRoom && FollowCam.Next(2, InteriorKind.Bank, 0, room).Act == FollowAct.EnterRoom,
            "follow: it goes into the building the person goes into, and from one building into the next without leaving");

        // aim: the person, the home, the office
        Whereabouts at = new Whereabouts(); at.Kind = WhereKind.Place; at.Room = InteriorKind.Library; at.Variant = 0;
        FollowTarget a1 = FollowCam.Aim(at, FollowGoal.Person, 0), a2 = FollowCam.Aim(at, FollowGoal.Home, 301), a3 = FollowCam.Aim(at, FollowGoal.Office, 0);
        Check(a1.Kind == WhereKind.Place && a1.Room == InteriorKind.Library && a2.Kind == WhereKind.Home && a2.Variant == 301 && a2.RoomKey == "Home:301" && a3.Kind == WhereKind.Office && a3.Level == 0, "follow: the camera aims at the person, at the home of the person or at the office");

        // sliding: gets closer all the time, never overshoots, ends exactly on the aim
        double now = 0, aim = 500; bool monotone = true, over = false; int n = 0;
        while (now != aim && n < 2000) { double next = FollowCam.Smooth(now, aim, 1 / 15.0, 3.2); if (next < now) monotone = false; if (next > aim) over = true; now = next; n++; }
        double back = 0, aim2 = -300; int m = 0; while (back != aim2 && m < 2000) { back = FollowCam.Smooth(back, aim2, 1 / 15.0, 3.2); m++; }
        Check(monotone && !over && now == aim && n < 400 && back == aim2, "follow: the view slides softly to the person and arrives exactly (" + n + " pictures)");
        double jump = FollowCam.Smooth(0, 1000, 1.0 / 15.0, 3.2);
        Check(jump > 0 && jump < 350, "follow: one picture never moves the view far (" + (int)jump + " pixels)");

        // following a resident through a day: the camera always has a place to go to
        Dictionary<string, Presence> who = new Dictionary<string, Presence>(); who["a"] = Presence.Away; who["b"] = Presence.Idle;
        Dictionary<string, int> desks = new Dictionary<string, int>(); desks["a"] = 0; desks["b"] = 1;
        Crowd c = new Crowd(FloorPlan.Build(), FloorPlan.BuildUpper(), 21);
        c.Now = new DateTime(2026, 12, 8, 12, 0, 0); c.AutoClock = true; c.MayCross = null;
        c.Update(0.05, who, desks, null);
        int level2 = 0; InteriorKind kind2 = InteriorKind.Bank; int variant2 = 0;
        int stuck = 0, steps2 = 0, cameraTrips = 0, lastLevel = -1;
        for (int k = 0; k < 20 * 3600 * 6; k++)
        {
            if (k % (20 * 900) == 0) who["a"] = who["a"] == Presence.Away ? Presence.Busy : Presence.Away;
            c.Update(0.05, who, desks, null);
            if (k % 10 != 0) continue;                            // the camera looks twice a second
            FollowTarget t = FollowCam.Aim(c.WhereIs("a"), FollowGoal.Person, 0);
            FollowStep s = FollowCam.Next(level2, kind2, variant2, t);
            if (s.Act == FollowAct.None) { steps2 = 0; continue; }
            Apply(s, ref level2, ref kind2, ref variant2);
            if (level2 != lastLevel) { cameraTrips++; lastLevel = level2; }
            if (++steps2 > 6) stuck++;
        }
        Check(stuck == 0 && cameraTrips >= 4, "follow: following an account for six hours as it comes and goes the camera never gets stuck (" + cameraTrips + " changes of view)");
    }
}
