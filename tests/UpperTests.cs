// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the workers on two floors: the elevator, tea, meetings, prayer. No drawing, no window.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class UpperTests
{
    static Dictionary<string, Presence> People(Presence p, params string[] names)
    {
        Dictionary<string, Presence> d = new Dictionary<string, Presence>();
        foreach (string n in names) d[n] = p;
        return d;
    }

    static Dictionary<string, int> Desks(params string[] names)
    {
        Dictionary<string, int> d = new Dictionary<string, int>();
        for (int i = 0; i < names.Length; i++) d[names[i]] = i;
        return d;
    }

    public static void Run(Action<bool, string> Check)
    {
        Layout fw = FloorPlan.Build(), up = FloorPlan.BuildUpper();

        // ---- the places upstairs ----
        List<Spot> spots = UpperSpots.Errands(up);
        Check(spots.All(s => s.Level == 1) && spots.Count(s => s.Group == "tea") == 4 && spots.Count(s => s.Group == "stool") == 12 && spots.Count(s => s.Group == "dine") == 16 && spots.Count(s => s.Id == "tray") == 1 && spots.Count(s => s.Id == "serve") == 3 && spots.Count(s => s.Id == "trayback") == 1 && spots.Count(s => s.Group == "pray") == 7 && spots.Count(s => s.Group == "seat") == 16 && spots.Count(s => s.Group == "present") == 2, "upstairs: places to stand at the tea counter, sit on the stools, take a tray and have it filled, eat in the canteen, pray, sit at the meetings and present");
        HashSet<int> fromLobby = up.Reach(1, 1);
        Check(spots.All(s => up.Walkable(s.Tx, s.Ty) && up.ReachedTile(fromLobby, s.Tx, s.Ty)), "upstairs: every place can be walked to from the elevator");
        Spot l0 = UpperSpots.Lift(0), l1 = UpperSpots.Lift(1);
        Check(fw.Walkable(l0.Tx, l0.Ty) && up.Walkable(l1.Tx, l1.Ty) && l0.Level == 0 && l1.Level == 1 && l0.Tx == l1.Tx && l0.Ty == l1.Ty, "elevator: people stand in front of it, in the same place on both floors");

        // ---- a glass of tea upstairs ----
        Crowd c = new Crowd(fw, up, 5);
        Dictionary<string, Presence> idle = People(Presence.Idle, "a");
        Dictionary<string, int> deskA = Desks("a");
        c.Update(0.05, idle, deskA, null);
        Npc a = c.Find("a");
        a.Plan.Clear(); a.Plan.Add("tea"); a.Plan.Add("desk"); a.Wait = 0;
        bool upstairs = false, atTea = false, hidden = false, doorOpen = false, jumped = false, backAtDesk = false, openWhileWaiting = false, shutWhileRiding = false, openWhileStepOut = false;
        int lastLevel = a.Level;
        double lx = a.X, ly = a.Y;
        for (int i = 0; i < 20 * 200 && !backAtDesk; i++)
        {
            c.Update(0.05, idle, deskA, null);
            if (a.Level == 1) upstairs = true;
            if (a.Level == 1 && !a.Walking && a.At != null && a.At.Group == "tea") atTea = true;
            if (c.IsHidden(a) && a.Riding) hidden = true;
            if (c.LiftOpen(0) || c.LiftOpen(1)) doorOpen = true;
            if (a.Riding && a.LiftStage == 1 && !c.IsHidden(a) && c.LiftOpen(a.Level)) openWhileWaiting = true;
            if (a.Riding && a.LiftStage == 2 && c.IsHidden(a) && !c.LiftOpen(0) && !c.LiftOpen(1)) shutWhileRiding = true;
            if (a.Riding && a.LiftStage == 3 && !c.IsHidden(a) && c.LiftOpen(a.Level)) openWhileStepOut = true;
            if (a.Level == lastLevel && !a.Riding && Math.Abs(a.X - lx) + Math.Abs(a.Y - ly) > 0.4) jumped = true;
            lastLevel = a.Level; lx = a.X; ly = a.Y;
            backAtDesk = upstairs && a.Level == 0 && !a.Walking && a.At != null && a.At.Desk == 0;
        }
        Check(upstairs && atTea && hidden && doorOpen && backAtDesk, "tea: a worker rides the elevator up (out of sight, the door opens), stands at the tea counter and comes back to its desk");
        Check(!jumped, "tea: apart from the ride nobody jumps from one place to another");
        Check(openWhileWaiting && shutWhileRiding && openWhileStepOut, "elevator: the door opens while the worker waits and steps in, is shut during the ride, and opens again for the worker to step out");

        // ---- the worker is one place at a time: workers upstairs are not on the office floor ----
        Crowd c2 = new Crowd(fw, up, 8);
        Dictionary<string, Presence> three = People(Presence.Idle, "a", "b", "c");
        Dictionary<string, int> deskThree = Desks("a", "b", "c");
        bool onWalkableFloor = true, somebodyUp = false;
        HashSet<int> sofaTiles = new HashSet<int>();
        foreach (Spot sf in Spots.Errands(fw)) if (sf.Group == "sofa") sofaTiles.Add((int)Math.Floor(sf.Fx) * 100 + (int)Math.Floor(sf.Fy));
        for (int i = 0; i < 20 * 1200; i++)
        {
            c2.Update(0.05, three, deskThree, null);
            foreach (Npc n in c2.Npcs)
            {
                if (n.Level == 1) somebodyUp = true;
                if (n.Riding) continue;
                Layout lay = c2.LayoutOf(n.Level);
                int wx = (int)Math.Floor(n.X), wy = (int)Math.Floor(n.Y);
                bool seat = n.Goal != null && wx == (int)Math.Floor(n.Goal.Fx) && wy == (int)Math.Floor(n.Goal.Fy);
                bool sofa = n.Level == 0 && sofaTiles.Contains(wx * 100 + wy);            // getting up from the sofa: the first step is out of the seat
                if (n.Walking && !seat && !sofa && !lay.Walkable(wx, wy)) onWalkableFloor = false;
            }
        }
        Check(somebodyUp && onWalkableFloor, "floors: in twenty minutes workers go upstairs, and on either floor they only walk on the floor");

        // ---- workers on the same work meet ----
        Crowd cm = new Crowd(fw, up, 12);
        cm.IdleTalks = false;                      // only the meetings of workers on the same work are looked at here
        Dictionary<string, Presence> team = People(Presence.Idle, "a", "b", "c");
        Dictionary<string, int> deskTeam = Desks("a", "b", "c");
        cm.Projects["a"] = "c:\\src\\app"; cm.Projects["b"] = "c:\\src\\app"; cm.Projects["c"] = "c:\\src\\other";
        cm.Helpers["b"] = 2;
        int meetings = 0, seatedMax = 0, helpersSeen = 0, presenterSeen = 0, spun = 0;
        bool wasOn = false, cOut = true;
        for (int i = 0; i < 20 * 1800; i++)
        {
            cm.Update(0.05, team, deskTeam, null);
            bool on = cm.Meetings.Count > 0;
            if (on && !wasOn) meetings++;
            wasOn = on;
            if (on)
            {
                int seated = cm.Npcs.Count(n => n.Level == 1 && !n.Walking && n.At != null && n.At.Group == "seat");
                seatedMax = Math.Max(seatedMax, seated);
                helpersSeen = Math.Max(helpersSeen, cm.Npcs.Count(n => n.Helper));
                if (cm.Npcs.Any(n => n.Level == 1 && !n.Walking && n.At != null && n.At.Group == "present" && (n.Face == Facing.Down || n.Face == Facing.Up))) presenterSeen++;
                if (cm.Npcs.Any(n => n.SpinLeft > 0)) spun++;
            }
            if (cm.Find("c") != null && cm.Find("c").Meeting != null) cOut = false;
        }
        Check(meetings >= 2, "meeting: workers on the same work meet now and then, not all the time (" + meetings + " in half an hour)");
        Check(seatedMax >= 3 && presenterSeen > 0, "meeting: one stands and presents in front of the screen, the others sit in the seats (" + seatedMax + " seated at most)");
        Check(helpersSeen == 2, "meeting: the helpers (sub-agents) of an account come along, as workers of their own");
        Check(cOut, "meeting: a worker on other work does not join");
        Check(spun > 0, "meeting: when the presenter looks at the screen, a listener now and then spins on its chair");
        for (int i = 0; i < 20 * 400 && (cm.Meetings.Count > 0 || cm.Npcs.Any(n => n.Helper)); i++) cm.Update(0.05, team, deskTeam, null);
        Check(cm.Npcs.All(n => n.Helper || n.Cleaner || n.Meeting == null) || cm.Meetings.Count > 0, "meeting: afterwards the meeting is over and everybody goes on with their day (free workers do not go back to their desks)");
        Check(cm.Npcs.Count(n => n.Helper) == 0 || cm.Meetings.Count > 0, "meeting: and the helpers are gone");

        // a meeting is called off when its members leave
        Crowd ck = new Crowd(fw, up, 31);
        Dictionary<string, Presence> pair = People(Presence.Idle, "a", "b");
        Dictionary<string, int> deskPair = Desks("a", "b");
        ck.Projects["a"] = "x"; ck.Projects["b"] = "x";
        for (int i = 0; i < 20 * 60 && ck.Meetings.Count == 0; i++) ck.Update(0.05, pair, deskPair, null);
        Check(ck.Meetings.Count == 1, "meeting: two workers on the same work start one");
        pair["a"] = Presence.Away; pair["b"] = Presence.Away;
        for (int i = 0; i < 20 * 400; i++) ck.Update(0.05, pair, deskPair, null);
        Check(ck.Meetings.Count == 0 && ck.Npcs.All(n => n.Cleaner), "meeting: when both accounts close the meeting ends and both workers have left the building (only the cleaner stays)");

        // ---- the call to prayer ----
        Crowd cp = new Crowd(fw, up, 17);
        Dictionary<string, Presence> pray = People(Presence.Idle, "a", "b");
        Dictionary<string, int> deskPray = Desks("a", "b");
        for (int i = 0; i < 20 * 20; i++) cp.Update(0.05, pray, deskPray, null);
        cp.CallToPrayer();
        int praying = 0;
        bool atRugs = false;
        for (int i = 0; i < 20 * 150; i++)
        {
            cp.Update(0.05, pray, deskPray, null);
            praying = Math.Max(praying, cp.Npcs.Count(n => n.Level == 1 && !n.Walking && n.At != null && n.At.Group == "pray" && n.Pose == Pose.Pray));
            if (praying >= 1) atRugs = true;
        }
        for (int i = 0; i < 20 * 120; i++) cp.Update(0.05, pray, deskPray, null);
        Check(atRugs && praying >= 1, "prayer: at the call to prayer free workers go to the prayer room and pray on a rug (" + praying + " at once)");
        Check(cp.Npcs.All(n => !n.Praying && !(n.At != null && n.At.Group == "pray")), "prayer: afterwards nobody is left praying; they went on with their day");

        // ---- free workers walk about the building: they eat, play and listen, they are not at their desks, and they do not change what they do all the time ----
        Crowd wander = new Crowd(fw, up, 31);
        Dictionary<string, Presence> freeOnes = People(Presence.Idle, "a", "b", "c", "d");
        Dictionary<string, int> deskFree = Desks("a", "b", "c", "d");
        int plansDone = 0;
        wander.Visited = delegate(Npc w, Spot sp) { if (sp.Group == "rest" && !w.Repairman) plansDone++; };
        double tDesk = 0, tEat = 0, tPlay = 0, tListen = 0, tAll = 0;
        wander.Update(0.05, freeOnes, deskFree, null);
        for (int i = 0; i < 20 * 3600 * 2; i++)
        {
            wander.Update(0.05, freeOnes, deskFree, null);
            foreach (Npc w in wander.Npcs)
            {
                if (w.Cleaner || w.Helper || w.Repairman || w.Courier) continue;
                tAll += 0.05;
                if (w.Walking || w.At == null) continue;
                if (w.At.Desk >= 0) tDesk += 0.05;
                else if (w.At.Group == "table" || w.At.Id == "dine") tEat += 0.05;
                else if (w.At.Group == "pool" || w.At.Group == "arcade") tPlay += 0.05;
                else if (w.Meeting != null && (w.At.Group == "seat" || w.At.Group == "present")) tListen += 0.05;
            }
        }
        double plansPerHour = plansDone / 4.0 / 2.0;
        Check(tDesk / tAll < 0.04, "free: a free worker is hardly ever at its desk (" + (100 * tDesk / tAll).ToString("F1") + " percent of two hours)");
        Check((tEat + tPlay + tListen) / tAll > 0.4 && tEat > 0 && tPlay > 0 && tListen > 0, "free: most of the time they eat, play a game or listen to a talk (eat " + (100 * tEat / tAll).ToString("F0") + ", play " + (100 * tPlay / tAll).ToString("F0") + ", listen " + (100 * tListen / tAll).ToString("F0") + " percent)");
        Check(plansPerHour > 2 && plansPerHour < 14, "free: they stay with one thing for a good while: " + plansPerHour.ToString("F1") + " things an hour");

        // ---- papers: from the bookshelf, along on a break, back again; reading at the shelf ----
        Crowd cb = new Crowd(fw, up, 37);
        Dictionary<string, Presence> reader = People(Presence.Idle, "a");
        cb.Update(0.05, reader, deskA, null);
        Npc rd = cb.Find("a");
        rd.Plan.Clear(); rd.Plan.Add("shelf:take"); rd.Plan.Add("cooler"); rd.Plan.Add("shelf:put"); rd.Plan.Add("desk"); rd.Wait = 0;
        bool tookDocs = false, carriedToCooler = false, putBack = false, docsBackAtDesk = false;
        for (int i = 0; i < 20 * 300 && !docsBackAtDesk; i++)
        {
            cb.Update(0.05, reader, deskA, null);
            if (rd.HasDoc) tookDocs = true;
            if (rd.HasDoc && !rd.Walking && rd.At != null && rd.At.Id == "cooler") carriedToCooler = true;
            if (tookDocs && !rd.HasDoc && !rd.Walking && rd.At != null && rd.At.Id == "shelf") putBack = true;
            docsBackAtDesk = putBack && !rd.Walking && rd.At != null && rd.At.Desk >= 0;
        }
        Check(tookDocs && carriedToCooler && putBack && docsBackAtDesk && !rd.HasDoc, "papers: a worker takes papers from the bookshelf, carries them along on its break, puts them back on the shelf and returns to the desk");
        rd.Plan.Clear(); rd.Plan.Add("shelf:read"); rd.Plan.Add("desk"); rd.Wait = 0;
        bool reading = false, readThenDesk = false;
        for (int i = 0; i < 20 * 200 && !readThenDesk; i++)
        {
            cb.Update(0.05, reader, deskA, null);
            if (!rd.Walking && rd.At != null && rd.At.Id == "shelf" && rd.Pose == Pose.Read) reading = true;
            readThenDesk = reading && !rd.Walking && rd.At != null && rd.At.Desk >= 0;
        }
        Check(reading && readThenDesk && !rd.HasDoc, "papers: a worker can stand at the bookshelf reading them, and then goes on to its next task");

        // ---- the cleaner, the robot, rubbish, wet floors, jugs, handles ----
        Crowd cs = new Crowd(fw, up, 41);
        Dictionary<string, Presence> clean = People(Presence.Busy, "a");
        cs.Update(0.05, clean, deskA, null);
        Check(cs.Cleaner != null && cs.Cleaner.Level == 1 && cs.Cleaner.At != null && cs.Cleaner.At.Group == "stool" && cs.Bot != null, "staff: a cleaner sits in the tea house and a robot is on the floor of the office");
        cs.SpillLitter(29, 8);
        Check(cs.Litters.Count >= 3 && cs.Litters.All(l => fw.Walkable((int)Math.Floor(l.X), (int)Math.Floor(l.Y))), "rubbish: a bin pressed too often spills rubbish onto the floor, where it stays");
        int litterAtStart = cs.Litters.Count;
        bool picked = false, cleanerDownstairs = false;
        for (int i = 0; i < 20 * 600 && cs.Litters.Count > 0; i++)
        {
            cs.Update(0.05, clean, deskA, null);
            if (cs.Cleaner.Level == 0) cleanerDownstairs = true;
            if (cs.Cleaner.Picking) picked = true;
        }
        Check(cs.Litters.Count == 0 && picked && cleanerDownstairs, "rubbish: the cleaner comes down, picks it all up (" + litterAtStart + " pieces) and the floor is clean");
        for (int i = 0; i < 20 * 300; i++) cs.Update(0.05, clean, deskA, null);
        Check(cs.Cleaner.Level == 1 && cs.Cleaner.At != null && cs.Cleaner.At.Group == "stool", "staff: afterwards she goes back to her seat in the tea house");

        // mopping: wet tiles appear, dry again; sometimes a sign
        Crowd cw = new Crowd(fw, up, 59);
        bool wetSeen = false, signSeen = false, mopWalking = false, wetFirstThenDry = false;
        int maxWet = 0;
        for (int i = 0; i < 20 * 60 * 120; i++)
        {
            cw.Update(0.05, clean, deskA, null);
            if (cw.Wet.Count > 0) wetSeen = true;
            maxWet = Math.Max(maxWet, cw.Wet.Count);
            if (cw.Signs.Count > 0) signSeen = true;
            if (cw.Cleaner != null && cw.Cleaner.Mopping) mopWalking = true;
            if (wetSeen && cw.Wet.Count == 0) wetFirstThenDry = true;
        }
        Check(wetSeen && mopWalking && wetFirstThenDry, "mopping: the cleaner mops a line of tiles, they are wet for a while and then dry");
        Check(signSeen, "mopping: now and then she puts out a yellow wet floor sign");
        Check(maxWet >= 2 && maxWet <= 3, "mopping: at most three tiles are wet at a time (" + maxWet + ")");
        cw.Bot.X = 9.5; cw.Bot.Y = 9.5;
        Check(cw.RobotNear(9.5, 9.5, 1.0) && cw.RobotNear(10.2, 9.5, 1.0) && !cw.RobotNear(14.0, 9.5, 1.0), "robot: the doors it comes to know that it is near");
        Check(cw.Wet.All(w => w.Left <= Crowd.WetSeconds && w.Left > 0) && cw.Signs.All(sg => sg.Left > 0), "mopping: what is wet or signed is always about to dry");

        // a wet floor: workers slip (some of the time) and get up; the robot spins and slides on
        Crowd cf = new Crowd(fw, up, 77);
        Dictionary<string, Presence> five = People(Presence.Idle, "a", "b", "c", "d", "e");
        Dictionary<string, int> deskFive = Desks("a", "b", "c", "d", "e");
        int slips = 0, stepsOnWet = 0;
        bool gotUp = false, robotSlid = false, slipUpstairs = false;
        HashSet<Npc> wasDown = new HashSet<Npc>();
        for (int i = 0; i < 20 * 60 * 40; i++)
        {
            cf.Wet.Clear();
            for (int x = 0; x < 18; x++) for (int y = 1; y < 16; y++) if (fw.Walkable(x, y)) cf.Wet.Add(new WetPatch { Tx = x, Ty = y, Left = 30 });
            cf.Update(0.05, five, deskFive, null);
            foreach (Npc n in cf.Npcs)
            {
                if (n.SlipLeft > 0) { if (wasDown.Add(n)) slips++; if (n.Level != 0) slipUpstairs = true; }
                else if (wasDown.Remove(n)) gotUp = true;
            }
            if (cf.Bot != null && cf.Bot.Sliding) robotSlid = true;
            stepsOnWet++;
        }
        Check(slips >= 3 && gotUp && !slipUpstairs, "slipping: on a wet floor workers now and then slip, lie a moment and get up (" + slips + " falls in forty minutes)");
        Check(robotSlid, "robot: on a wet floor it spins round and slides on");
        double botMinX = 99, botMaxX = -1;
        bool botOnFloor = true;
        Crowd cr = new Crowd(fw, up, 3);
        for (int i = 0; i < 20 * 60 * 20; i++)
        {
            cr.Update(0.05, clean, deskA, null);
            if (cr.Bot == null) continue;
            botMinX = Math.Min(botMinX, cr.Bot.X); botMaxX = Math.Max(botMaxX, cr.Bot.X);
            if (!fw.Walkable((int)Math.Floor(cr.Bot.X), (int)Math.Floor(cr.Bot.Y))) botOnFloor = false;
        }
        Check(botOnFloor && botMaxX - botMinX > 8, "robot: it wanders over the whole floor of the office on random ways and never leaves the floor");

        // water jugs: empty after five uses, changed by the cleaner, the old one carried away
        Crowd cj = new Crowd(fw, up, 23);
        cj.Update(0.05, clean, deskA, null);
        Check(!cj.JugEmpty("cooler:5,1"), "jugs: a new jug is full");
        cj.JugUses["cooler:5,1"] = Crowd.JugLife;
        Check(cj.JugEmpty("cooler:5,1"), "jugs: after five uses the jug is empty");
        bool carriedNew = false, carriedOld = false;
        for (int i = 0; i < 20 * 600; i++)
        {
            cj.Update(0.05, clean, deskA, null);
            if (cj.Cleaner.Carry == 1) carriedNew = true;
            if (cj.Cleaner.Carry == 2) carriedOld = true;
        }
        Check(carriedNew && carriedOld && !cj.JugEmpty("cooler:5,1") && cj.Cleaner.Carry == 0, "jugs: she brings a full jug from the store, changes it, and carries the empty one back to the store");
        Crowd cu = new Crowd(fw, up, 99);
        Dictionary<string, Presence> many = new Dictionary<string, Presence>();
        Dictionary<string, int> deskMany = new Dictionary<string, int>();
        for (int i = 0; i < 6; i++) { many["w" + i] = Presence.Idle; deskMany["w" + i] = i; }
        int emptied = 0;
        for (int i = 0; i < 20 * 60 * 90; i++)
        {
            cu.Update(0.05, many, deskMany, null);
            foreach (string key in new[] { "cooler:5,1", "cooler:26,1", "cooler:21,10" }) if (cu.JugEmpty(key)) { emptied++; break; }
        }
        Check(emptied > 0, "jugs: workers who drink really empty the jugs now and then, so the cleaner has work");

        // the handle of a toilet cabin: red while somebody is in it
        Crowd cc = new Crowd(fw, up, 6);
        cc.Update(0.05, People(Presence.Idle, "a"), deskA, null);
        Npc visitor = cc.Find("a");
        visitor.Plan.Clear(); visitor.Plan.Add("cabin"); visitor.Plan.Add("hbasin"); visitor.Plan.Add("desk"); visitor.Wait = 0;
        bool red = false, redThenFree = false;
        for (int i = 0; i < 20 * 120; i++)
        {
            cc.Update(0.05, People(Presence.Idle, "a"), deskA, null);
            bool anyBusy = cc.CabinBusy(19) || cc.CabinBusy(21) || cc.CabinBusy(23);
            if (anyBusy) red = true;
            if (red && !anyBusy) redThenFree = true;
        }
        Check(red && redThenFree, "cabin handles: red while somebody is in a cabin (or on the way), green again afterwards");

        // ---- the wall phone, the courier, the meal ----
        List<Spot> groundSpots = Spots.Errands(fw);
        Spot phoneSpot = groundSpots.FirstOrDefault(sp2 => sp2.Group == "phone");
        HashSet<int> fromDoor = fw.Reach(1, 1);
        Check(fw.Props.Count(q => q.Kind == PropKind.Phone && q.OnWall) == 1 && phoneSpot != null && fw.Walkable(phoneSpot.Tx, phoneSpot.Ty) && fw.ReachedTile(fromDoor, phoneSpot.Tx, phoneSpot.Ty) && fw.KeepClear.Any(z => z.Overlaps(new TileRect(phoneSpot.Tx, phoneSpot.Ty, 1, 1))), "phone: one on the back wall of the office, with a free place in front of it that a worker can walk to");
        Crowd cd = new Crowd(fw, up, 14);
        Dictionary<string, Presence> diner = People(Presence.Idle, "a");
        cd.Update(0.05, diner, deskA, null);
        Npc eater = cd.Find("a");
        eater.Plan.Clear(); eater.Plan.Add("phone"); eater.Plan.Add("rest"); eater.Wait = 0;
        bool orderSeen = false, courierSeen = false, courierBox = false, gotFood = false, ateAtTable = false, washedAfter = false, courierGone = false, handedOver = false;
        bool atTable = false, dinerAtDesk = false;
        for (int i = 0; i < 20 * 400 && !dinerAtDesk; i++)
        {
            cd.Update(0.05, diner, deskA, null);
            if (cd.Orders.Count > 0) orderSeen = true;
            Npc cour = cd.Npcs.FirstOrDefault(q => q.Courier);
            if (cour != null) { courierSeen = true; if (cour.HasBox) courierBox = true; if (orderSeen && !cour.HasBox) handedOver = true; }
            if (eater.HasFood) gotFood = true;
            if (gotFood && !eater.Walking && eater.At != null && eater.At.Group == "table") { atTable = true; }
            if (atTable && !eater.Walking && eater.At != null && eater.At.Id == "ksink") washedAfter = true;
            dinerAtDesk = washedAfter && !eater.Walking && eater.At != null && eater.At.Id == "ksink";
        }
        for (int i = 0; i < 20 * 30; i++) cd.Update(0.05, diner, deskA, null);
        courierGone = !cd.Npcs.Any(q => q.Courier);
        Check(orderSeen && courierSeen && courierBox && handedOver, "meal: after the phone call a courier with a box comes to the front door and hands it over");
        Check(gotFood && atTable && washedAfter && dinerAtDesk && !eater.HasFood && !eater.Delivery, "meal: the worker carries it to the kitchen, eats at a table, washes its hands afterwards and goes on with its day (" + gotFood + atTable + washedAfter + dinerAtDesk + eater.HasFood + eater.Delivery + ")");
        Check(courierGone && cd.Orders.Count == 0, "meal: the courier leaves, nothing is left over");

        // the line for the toilets
        Crowd cq = new Crowd(fw, up, 29);
        Dictionary<string, Presence> crowdPeople = new Dictionary<string, Presence>();
        Dictionary<string, int> crowdDesks = new Dictionary<string, int>();
        for (int i = 0; i < 10; i++) { crowdPeople["w" + i] = Presence.Idle; crowdDesks["w" + i] = i; }
        for (int i = 0; i < 20 * 5; i++) cq.Update(0.05, crowdPeople, crowdDesks, null);
        foreach (Npc n in cq.Npcs) if (!n.Cleaner && !n.Courier) { n.Plan.Clear(); n.Plan.Add("cabin"); n.Plan.Add("hbasin"); n.Plan.Add("desk"); n.Wait = 0; }
        int queueMax = 0;
        double blushMax = 0;
        bool sharedSpot = false;
        for (int i = 0; i < 20 * 300; i++)
        {
            cq.Update(0.05, crowdPeople, crowdDesks, null);
            List<Npc> waiting = cq.Npcs.Where(n => n.Queueing && !n.Walking && n.At != null && n.At.Group == "queue").ToList();
            queueMax = Math.Max(queueMax, waiting.Count);
            foreach (Npc n in cq.Npcs) blushMax = Math.Max(blushMax, n.Blush);
            if (waiting.Select(n => n.At).Distinct().Count() != waiting.Count) sharedSpot = true;
        }
        Check(queueMax >= 2 && !sharedSpot, "queue: when every cabin is taken workers wait in the hall, each in a place of its own (" + queueMax + " at most)");
        Check(blushMax > 0.3, "queue: somebody who waits too long goes red in the face");
        Check(cq.Npcs.All(n => !n.Queueing && n.Blush == 0), "queue: when everybody has been served nobody waits and the faces are normal again");

        // ---- lunch: the cleaner cooks from half past eleven, the workers queue, eat and bring the trays back, she washes them ----
        Crowd cl = new Crowd(fw, up, 51);
        cl.Now = new DateTime(2026, 11, 24, 11, 20, 0);
        cl.AutoClock = true;
        Dictionary<string, Presence> eight = new Dictionary<string, Presence>();
        Dictionary<string, int> deskEight = new Dictionary<string, int>();
        for (int i = 0; i < 8; i++) { eight["w" + i] = Presence.Idle; deskEight["w" + i] = i; }
        bool cooked = false, servedEarly = false, servedAtNoon = false, lunchOutside = false, laneSeen = false, seatShared = false;
        HashSet<Npc> ate = new HashSet<Npc>();
        int minTrays = 99, maxDirty = 0;
        DateTime end = new DateTime(2026, 11, 24, 14, 10, 0);
        while (cl.Now < end)
        {
            cl.Update(0.05, eight, deskEight, null);
            double hr = cl.Hour;
            if (cl.Cleaner != null && cl.Cleaner.Cooking && cl.Cleaner.Level == 1 && cl.Cleaner.X > 28 && hr < 12.0) cooked = true;
            if (cl.Serving && hr < 12.0) servedEarly = true;
            if (cl.Serving && hr > 12.1 && hr < 12.9) servedAtNoon = true;
            minTrays = Math.Min(minTrays, cl.CleanTrays); maxDirty = Math.Max(maxDirty, cl.DirtyTrays);
            List<Npc> seated = cl.Npcs.Where(n => !n.Walking && n.At != null && n.At.Id == "dine").ToList();
            foreach (Npc n in seated) if (n.TrayFull && n.HasTray) ate.Add(n);
            if (seated.Select(n => n.At).Distinct().Count() != seated.Count) seatShared = true;
            foreach (Npc n in cl.Npcs) if (n.Lunching && (hr < 11.99 || hr > 13.6)) lunchOutside = true;
            if (cl.Npcs.Any(n => n.Queueing && (n.QueueId == "tray" || n.QueueId == "serve"))) laneSeen = true;
        }
        Check(cooked, "lunch: from half past eleven the cleaner stands at the cooker in the canteen and cooks");
        Check(!servedEarly && servedAtNoon, "lunch: the food is served from twelve, not before");
        Check(ate.Count == 8 && !lunchOutside, "lunch: all eight workers took a tray, had it filled and ate at the long tables, between twelve and about half past one (" + ate.Count + " did)");
        Check(laneSeen && !seatShared, "lunch: they wait in line in front of the bar, and nobody shares a seat");
        Check(minTrays <= 16 - 5 && maxDirty >= 5, "lunch: the stack of clean trays shrinks and the dirty ones pile up on the cart (" + minTrays + " clean at the least, " + maxDirty + " dirty at the most)");
        Check(cl.CleanTrays == 16 && cl.DirtyTrays == 0 && cl.Npcs.All(n => !n.HasTray && !n.Lunching), "lunch: afterwards the cleaner has washed every tray at the kitchen sink and the stack is back to sixteen");

        // ---- the cat: sleeps in its bed, eats, drinks, uses the litter box, the cleaner looks after its things, the robot ----
        Crowd ctt = new Crowd(fw, up, 77);
        ctt.Now = new DateTime(2026, 11, 24, 9, 0, 0);
        Dictionary<string, Presence> catPeople = People(Presence.Idle, "a");
        Check(ctt.Pet == null || ctt.Pet.Mode == CatMode.Sleep, "cat: before anything has happened it sleeps");
        ctt.Update(0.05, catPeople, deskA, null);
        Check(ctt.Pet != null && ctt.Pet.Mode == CatMode.Sleep && ctt.Pet.OnBed && Math.Abs(ctt.Pet.X - 16.0) < 0.1, "cat: it lies in its bed in the corner of the office");
        int asleep = 0, total = 0;
        bool catJumped = false, catOffFloor = false, catWalked = false;
        double px0 = ctt.Pet.X, py0 = ctt.Pet.Y;
        for (int i = 0; i < 20 * 3600; i++)
        {
            ctt.Update(0.05, catPeople, deskA, null);
            Cat k = ctt.Pet;
            total++; if (k.Mode == CatMode.Sleep) asleep++;
            if (k.Mode == CatMode.Walk) catWalked = true;
            if (Math.Abs(k.X - px0) > 1.4 || Math.Abs(k.Y - py0) > 1.4) { if (k.Mode != CatMode.Hop) catJumped = true; }
            px0 = k.X; py0 = k.Y;
            bool onBox = k.Mode == CatMode.Litter, onBed = k.OnBed;
            if (!onBox && !onBed && k.Mode != CatMode.Ride && k.Mode != CatMode.Hop && !fw.Walkable((int)Math.Floor(k.X), (int)Math.Floor(k.Y))) catOffFloor = true;
        }
        Check(asleep > total * 0.45, "cat: it spends most of the day asleep (" + (100 * asleep / total) + " percent)");
        Check(catWalked && !catJumped && !catOffFloor, "cat: when awake it walks about on the floor and does not jump from place to place");

        ctt.Pet.Hunger = 1;
        double food0 = ctt.Pet.Food; bool ateSeen = false;
        for (int i = 0; i < 20 * 900 && !ateSeen; i++) { ctt.Update(0.05, catPeople, deskA, null); if (ctt.Pet.Mode == CatMode.Eat && Math.Abs(ctt.Pet.X - 13.5) < 0.2) ateSeen = true; }
        for (int i = 0; i < 20 * 20; i++) ctt.Update(0.05, catPeople, deskA, null);
        Check(ateSeen && ctt.Pet.Hunger < 0.5 && ctt.Pet.Food < food0, "cat: when it is hungry it goes to the food bowl and eats, and the bowl gets emptier");
        ctt.Pet.Thirst = 1;
        double water0 = ctt.Pet.Water; bool drankSeen = false;
        for (int i = 0; i < 20 * 900 && !drankSeen; i++) { ctt.Update(0.05, catPeople, deskA, null); if (ctt.Pet.Mode == CatMode.Drink && Math.Abs(ctt.Pet.X - 14.5) < 0.2) drankSeen = true; }
        for (int i = 0; i < 20 * 20; i++) ctt.Update(0.05, catPeople, deskA, null);
        Check(drankSeen && ctt.Pet.Water < water0, "cat: when it is thirsty it drinks at the water bowl");
        ctt.Pet.Bladder = 1;
        double dirt0 = ctt.Pet.Dirt; bool boxSeen = false;
        for (int i = 0; i < 20 * 900 && !boxSeen; i++) { ctt.Update(0.05, catPeople, deskA, null); if (ctt.Pet.Mode == CatMode.Litter && ctt.Pet.X > 28) boxSeen = true; }
        for (int i = 0; i < 20 * 20; i++) ctt.Update(0.05, catPeople, deskA, null);
        Check(boxSeen && ctt.Pet.Dirt > dirt0, "cat: it goes out to the litter box in the hall, and the box gets dirtier");

        ctt.Pet.Food = 0.1; ctt.Pet.Water = 0.1; ctt.Pet.Dirt = 0.9;
        for (int i = 0; i < 20 * 1500 && (ctt.Pet.Food < 1 || ctt.Pet.Water < 1 || ctt.Pet.Dirt > 0.05); i++) ctt.Update(0.05, catPeople, deskA, null);
        Check(ctt.Pet.Food >= 1 - 1e-9 && ctt.Pet.Water >= 1 - 1e-9 && ctt.Pet.Dirt < 0.3, "cat: the cleaner fills the bowls and cleans the litter box when they need it");

        ctt.Pet.Cool = 0;
        ctt.CatMeetsRobot(0.1);
        Check(ctt.Pet.Mode == CatMode.Ride, "robot: a low roll puts the cat on the robot");
        double farthest = 0; bool rodeOn = false;
        for (int i = 0; i < 20 * 30 && ctt.Pet.Mode == CatMode.Ride; i++)
        {
            ctt.Update(0.05, catPeople, deskA, null);
            if (ctt.Pet.Mode == CatMode.Ride && ctt.Pet.HopLeft <= 0) { rodeOn = true; farthest = Math.Max(farthest, Math.Abs(ctt.Pet.X - ctt.Bot.X) + Math.Abs(ctt.Pet.Y - ctt.Bot.Y)); }
        }
        Check(rodeOn && farthest < 0.05 && ctt.Pet.Mode != CatMode.Ride, "robot: the cat rides along on top of it for a while and then jumps off");
        ctt.Pet.Cool = 0;
        ctt.CatMeetsRobot(0.4);
        double closest = 99; bool chasing = ctt.Pet.Mode == CatMode.Chase;
        for (int i = 0; i < 20 * 14 && ctt.Pet.Mode == CatMode.Chase; i++)
        {
            ctt.Update(0.05, catPeople, deskA, null);
            closest = Math.Min(closest, Math.Sqrt((ctt.Pet.X - ctt.Bot.X) * (ctt.Pet.X - ctt.Bot.X) + (ctt.Pet.Y - ctt.Bot.Y) * (ctt.Pet.Y - ctt.Bot.Y)));
        }
        Check(chasing && closest < 1.0, "robot: a middle roll sends the cat running after the robot until it catches up (" + closest.ToString("0.0") + " tiles at the closest)");
        ctt.Pet.Cool = 0;
        CatMode before = ctt.Pet.Mode;
        ctt.CatMeetsRobot(0.9);
        Check(ctt.Pet.Mode == before && ctt.Pet.Cool > 30, "robot: a high roll does nothing (and the cat is not asked again at once)");

        // the cat's corner belongs to the cat: nothing can be put there, and the standard office is still fine
        Check(Decorating.Check(OfficeState.Default()) == Why.Ok, "cat: the standard office still fits with the cat's corner");
        Check(Decorating.CanAdd(OfficeState.Default(), Decorating.Catalog.First(k2 => k2.Kind == PropKind.Plant), 13, 15) != Why.Ok
            && Decorating.CanAdd(OfficeState.Default(), Decorating.Catalog.First(k2 => k2.Kind == PropKind.Plant), 14, 14) != Why.Ok, "cat: no furniture goes on the bowls or in front of them");
        Check(fw.Props.Any(pr => pr.Kind == PropKind.CatLitter) && fw.Walkable(28, 7) && !fw.Walkable(28, 8), "cat: the litter box stands in the hall, with a free tile in front");

        // ---- the street: the garbage truck, the dumpster, the cleaner's trips, the city and its traffic ----
        {
            double age0;
            Check(GarbageTruck.Slot(7.0 + 40.0 / 60.0 + 1.0 / 3600.0, out age0) == 0 && Math.Abs(age0 - 1.0) < 0.01 && GarbageTruck.Slot(15.0 + 20.5 / 60.0, out age0) == 1 && GarbageTruck.Slot(11.0, out age0) == -1, "street: the garbage truck comes at twenty to eight and at twenty past three, and not otherwise");
            TruckPose prev = GarbageTruck.At(0);
            bool smooth = true, loadersOk = true, ended = false, tipped = false, pouredWhileTipped = true, armsHold = true, dockOk = true, tiltSmooth = true;
            double maxStep = 0, maxTiltStep = 0, topZ = 0;
            for (double ag = 0.05; ag < GarbageTruck.Seconds + 0.5; ag += 0.05)
            {
                TruckPose t = GarbageTruck.At(ag);
                if (prev.Active && t.Active)
                {
                    double dxy = Math.Max(Math.Abs(t.X - prev.X), Math.Max(Math.Abs(t.BinI - prev.BinI), Math.Max(Math.Abs(t.BinJ - prev.BinJ), Math.Max(Math.Abs(t.AI - prev.AI), Math.Max(Math.Abs(t.AJ - prev.AJ), Math.Max(Math.Abs(t.BI - prev.BI), Math.Abs(t.BJ - prev.BJ)))))));
                    if (t.LoadersShown && prev.LoadersShown) maxStep = Math.Max(maxStep, dxy);
                    if (dxy > 0.5) smooth = false;
                    maxTiltStep = Math.Max(maxTiltStep, Math.Max(Math.Abs(t.BinTilt - prev.BinTilt), Math.Abs(t.BinZ - prev.BinZ) / 40.0));
                    if (Math.Abs(t.BinTilt - prev.BinTilt) > 0.12 || Math.Abs(t.BinZ - prev.BinZ) > 1.5) tiltSmooth = false;
                }
                if (t.Active && (t.LoadersShown != (ag >= 9.5 && ag < 50))) loadersOk = false;
                if (t.BinTilt > 2.0) { tipped = true; topZ = Math.Max(topZ, t.BinZ); }
                if (t.Pouring && t.BinTilt < 1.4) pouredWhileTipped = false;
                if ((t.BinTilt > 0.01 || t.BinZ > 0.5) && (t.Arms < 0.99 || Math.Abs(t.BinI - GarbageTruck.DockI) > 1e-6 || Math.Abs(t.BinJ - WorldScene.LaneJ) > 1e-6)) { if (t.BinTilt > 0.01) dockOk = false; }
                if (t.BinTilt > 0.01 && t.Arms < 0.99) armsHold = false;
                if (!t.Active && ag >= GarbageTruck.Seconds) ended = true;
                prev = t;
            }
            Check(smooth && tiltSmooth, "street: the truck, the two men and the dumpster never jump (" + maxStep.ToString("0.00") + " tiles at the most in a twentieth of a second, tilt step " + maxTiltStep.ToString("0.000") + ")");
            Check(loadersOk && tipped && topZ > 25 && pouredWhileTipped && armsHold && dockOk && ended, "street: the men get out, wheel the dumpster to the back of the truck, the arms raise and tip it (above " + topZ.ToString("0") + " pixels) and the rubbish falls only while it is tipped, then the truck drives off");
            TruckPose mid = GarbageTruck.At(GarbageTruck.EmptyAt);
            TruckPose home = GarbageTruck.At(GarbageTruck.Seconds - 0.2);
            Check(mid.Pouring && mid.BinTilt > 1.5 && Math.Abs(mid.BinI - GarbageTruck.DockI) < 1e-6 && GarbageTruck.At(0.5).X > 30 && Math.Abs(GarbageTruck.At(20).X - GarbageTruck.StopX) < 0.01 && Math.Abs(GarbageTruck.At(46).BinI - WorldScene.BinI) < 1e-6 && Math.Abs(GarbageTruck.At(46).BinJ - WorldScene.BinJ) < 1e-6 && GarbageTruck.At(46).BinTilt == 0 && home.X < 0, "street: the dumpster is empty while it is tipped over the hopper; the truck stands still while the men work; the dumpster is back in its place at the end");

            WorldLife wl = new WorldLife();
            wl.Add(5);
            wl.Step(7.5, 100);
            double early = 7.0 + 40.0 / 60.0 + 20.0 / 3600.0, late = 7.0 + 40.0 / 60.0 + 33.0 / 3600.0;
            wl.Step(early, 100);
            bool keptBefore = wl.Bags == 5;
            wl.Step(late, 100);
            bool emptiedOnce = wl.Bags == 0;
            wl.Add(3); wl.Step(late + 0.001, 100);
            bool onlyOnce = wl.Bags == 3;
            wl.Step(early, 101); wl.Step(late, 101);
            bool nextDay = wl.Bags == 0;
            wl.Add(99);
            Check(keptBefore && emptiedOnce && onlyOnce && nextDay && wl.Bags == WorldLife.Capacity, "street: the dumpster is emptied once at each pickup, not before the truck has tipped it, and holds twelve bags at the most");

            TripPose tp = DumpsterTrip.At(0.2);
            bool tripOk = tp.Shown && Math.Abs(tp.I - WorldScene.DoorI) < 0.1 && DumpsterTrip.At(DumpsterTrip.Seconds).Shown == false;
            TripPose pp = DumpsterTrip.At(0);
            double tripStep = 0; bool lidUp = false, thrown = false, nearBin = false;
            for (double ag = 0.05; ag < DumpsterTrip.Seconds; ag += 0.05)
            {
                TripPose q = DumpsterTrip.At(ag);
                if (pp.Shown && q.Shown) tripStep = Math.Max(tripStep, Math.Max(Math.Abs(q.I - pp.I), Math.Abs(q.J - pp.J)));
                if (q.Lid > 0.99) lidUp = true;
                if (q.Throwing) thrown = true;
                if (q.Shown && Math.Abs(q.I - WorldScene.BinI) < 1.4 && Math.Abs(q.J - WorldScene.BinJ) < 1.0) nearBin = true;
                pp = q;
            }
            Check(tripOk && tripStep < 0.25 && lidUp && thrown && nearBin && DumpsterTrip.TossAt > 5 && DumpsterTrip.TossAt < DumpsterTrip.Seconds - 4, "street: the cleaner steps out of the door, walks to the dumpster, lifts the lid, throws the bag in and walks back without jumping");

            TileRect md = FloorPlan.MainDoor;
            Door front = fw.Doors.First(dd => dd.Kind == DoorKind.Main);
            Check(md.X == front.X && md.Y == front.Y && md.W == front.Len, "street: the front door that is clicked is the front door of the floor plan");

            // the city: a regular grid of roads and pavements, lots with things that do not overlap, our office where the floor plan says
            Check(City.GroundAt(9, 9) == Ground.Road && City.GroundAt(9, 14) == Ground.Road && City.GroundAt(2, 14) == Ground.Sidewalk && City.GroundAt(8, 8) == Ground.Sidewalk && City.GroundAt(14, 17) == Ground.Road && City.GroundAt(14, 18) == Ground.Tram && City.GroundAt(14, 20) == Ground.Road && City.GroundAt(15, 16) == Ground.Plaza, "city: roads, pavements and the paving in front of our office are where they should be");
            CityLot ours = City.Lot(City.OursBi, City.OursBj);
            Check(ours.Kind == LotKind.Ours && ours.Buildings.Count == 1 && ours.Buildings[0].Name == "office" && Math.Abs(ours.Buildings[0].I0 - WorldScene.OfficeI0) < 1e-9 && ours.Buildings[0].I0 + ours.Buildings[0].W <= ours.A + 5 && ours.Buildings[0].J0 + ours.Buildings[0].D <= ours.B + 5, "city: our office stands on its lot, and nothing else can be clicked");
            Check(City.Lot(0, 1).Kind == LotKind.Bank && City.Lot(1, 0).Kind == LotKind.Mosque && City.Lot(2, 1).Kind == LotKind.Police && City.Lot(1, 2).Kind == LotKind.Doner && City.Lot(2, 2).Kind == LotKind.Coffee, "city: round our office there are a bank, a mosque, a police station, a doner place and a coffee house");
            bool inside = true, overlap = false, treesFree = true, namedOthers = false, pathToDoor = true; string doorInfo = "";
            int buildingsSeen = 0, treesSeen = 0, lampsSeen = 0, signsSeen = 0;
            HashSet<LotKind> seenKinds = new HashSet<LotKind>();
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++)
                {
                    CityLot lot = City.Lot(bi, bj);
                    if (lot.Kind == LotKind.Airport) continue;                       // the airport has its own checks (tests/AirportTests.cs)
                    seenKinds.Add(lot.Kind);
                    foreach (CityProp pr in lot.Props) { if (pr.Kind == 1) lampsSeen++; if (pr.Kind == 7 || pr.Kind == 9 || pr.Kind == 10) signsSeen++; }
                    for (int x = 0; x < lot.Buildings.Count; x++)
                    {
                        CityBuilding b = lot.Buildings[x];
                        buildingsSeen++;
                        if (b.Kind != 13 && lot.Kind != LotKind.School && lot.Kind != LotKind.Mall && (b.I0 < lot.A - 0.01 || b.J0 < lot.B - 0.01 || b.I0 + b.W > lot.A + 5.01 || b.J0 + b.D > lot.B + 5.01)) inside = false;       // a sky bridge reaches over the walk to the next wing
                        if (b.Name != null && lot.Kind != LotKind.Ours) namedOthers = true;
                        for (int y = x + 1; y < lot.Buildings.Count; y++)
                        {
                            CityBuilding o = lot.Buildings[y];
                            if (b.Kind != 13 && o.Kind != 13 && b.I0 < o.I0 + o.W && o.I0 < b.I0 + b.W && b.J0 < o.J0 + o.D && o.J0 < b.J0 + b.D) overlap = true;
                        }
                        foreach (CityTree tree in lot.Trees)
                            if (tree.I > b.I0 - 0.2 && tree.I < b.I0 + b.W + 0.2 && tree.J > b.J0 - 0.2 && tree.J < b.J0 + b.D + 0.2) treesFree = false;
                        int di = (int)Math.Floor(b.DoorI), dj = (int)Math.Ceiling(b.J0 + b.D);
                        if (b.Kind != 13 && b.Kind != 14 && b.Kind != 16 && dj - lot.B <= 4 && di - lot.A >= 0 && di - lot.A < 5 && lot.Tiles[di - lot.A, Math.Max(0, dj - lot.B)] != Ground.Path && lot.Tiles[di - lot.A, Math.Max(0, dj - lot.B)] != Ground.Plaza && lot.Tiles[di - lot.A, Math.Max(0, dj - lot.B)] != Ground.Slab) { pathToDoor = false; doorInfo += " lot" + bi + "," + bj + " kind" + lot.Kind + " bk" + b.Kind + " tile" + lot.Tiles[di - lot.A, Math.Max(0, dj - lot.B)] + ";"; }
                    }
                    treesSeen += lot.Trees.Count;
                }
            Check(inside && !overlap && treesFree && !namedOthers, "city: every building stands inside its lot, buildings and trees do not overlap, and only our office is a place to click");
            // the funfair: three by two blocks, fenced, a gate with ticket booths on each side, many rides
            List<CityProp> fair = new List<CityProp>(); bool fairLots = true;
            for (int bi = -4; bi <= -2; bi++) for (int bj = -1; bj <= 0; bj++) { CityLot fairLot = City.Lot(bi, bj); if (fairLot.Kind != LotKind.Funfair) fairLots = false; fair.AddRange(fairLot.Props); }
            List<CityProp> gates = fair.Where(x => x.Kind == 45).ToList(), booths = fair.Where(x => x.Kind == CityMap.TicketKind).ToList();
            bool fourGates = gates.Count == 4 && booths.Count == 8 && gates.Count(x => x.J < Funfair.J0 + 0.5) == 1 && gates.Count(x => x.J > Funfair.J1 - 0.5) == 1 && gates.Count(x => x.I < Funfair.I0 + 0.5) == 1 && gates.Count(x => x.I > Funfair.I1 - 0.5) == 1
                && gates.All(x => booths.Count(y => Math.Abs(y.I - x.I) < 2.5 && Math.Abs(y.J - x.J) < 2.5) == 2);
            int rides = new[] { 41, 42, 43, 46, CityMap.PirateKind, CityMap.DropTowerKind, CityMap.SwingRideKind, CityMap.BumperKind, CityMap.TeacupKind, CityMap.HauntedKind }.Count(k => fair.Any(x => x.Kind == k));
            int fences = fair.Count(x => x.Kind == CityMap.FunFenceKind);
            Check(fairLots && fourGates && rides == 10 && fences == 2 * (Funfair.I1 - Funfair.I0 - 3) + 2 * (Funfair.J1 - Funfair.J0 - 2), "funfair: a fenced ground of three by two blocks with a gate and two ticket booths on each of its four sides and ten different rides " + fairLots + fourGates + " rides " + rides + " fence " + fences);
            // the mall: one building of four floors over two by two blocks
            List<CityBuilding> mall = new List<CityBuilding>(); bool mallLots = true;
            for (int bi = 3; bi <= 4; bi++) for (int bj = -1; bj <= 0; bj++) { CityLot mallLot = City.Lot(bi, bj); if (mallLot.Kind != LotKind.Mall) mallLots = false; mall.AddRange(mallLot.Buildings); }
            Check(mallLots && mall.Count == 1 && mall[0].Kind == 15 && mall[0].Floors == 4 && mall[0].W > 12 && mall[0].D > 12 && mall[0].I0 > Mall.I0 && mall[0].I0 + mall[0].W < Mall.I1 && mall[0].J0 > Mall.J0 && mall[0].J0 + mall[0].D < Mall.J1,
                "mall: one closed building of four floors fills two by two blocks, and the car park and the library have moved across the street (" + mall.Count + ")");
            // the school campus: two by two blocks, fenced all round, two gates side by side with the guard, the school two blocks wide towards the sea, the sports hall and the cafeteria
            List<CityBuilding> campus = new List<CityBuilding>(); List<CityProp> things = new List<CityProp>(); bool campusLots = true;
            for (int bi = -1; bi <= 0; bi++) for (int bj = -1; bj <= 0; bj++) { CityLot campusLot = City.Lot(bi, bj); if (campusLot.Kind != LotKind.School) campusLots = false; campus.AddRange(campusLot.Buildings); things.AddRange(campusLot.Props); }
            CityBuilding school = campus.FirstOrDefault(x => x.Kind == 20), hall = campus.FirstOrDefault(x => x.Kind == 21), cafe = campus.FirstOrDefault(x => x.Kind == 31);
            bool buildingsOk = campus.Count == 3 && school != null && hall != null && cafe != null && school.W >= 11 && school.J0 > hall.J0 + hall.D && school.J0 > cafe.J0 + cafe.D
                && campus.All(x => x.I0 > Campus.I0 && x.I0 + x.W < Campus.I1 && x.J0 > Campus.J0 && x.J0 + x.D < Campus.J1) && !campus.Any(x => campus.Any(y => x != y && x.I0 < y.I0 + y.W && y.I0 < x.I0 + x.W && x.J0 < y.J0 + y.D && y.J0 < x.J0 + x.D));
            CityProp walkGate = things.FirstOrDefault(x => x.Kind == CityMap.PedGateKind), carGate = things.FirstOrDefault(x => x.Kind == CityMap.CarGateKind), guard = things.FirstOrDefault(x => x.Kind == CityMap.GuardKind);
            bool gatesOk = walkGate != null && carGate != null && guard != null && walkGate.J == carGate.J && carGate.I - walkGate.I < 4 && guard.I > walkGate.I && guard.I < carGate.I;
            bool fenced = true;
            for (double fi = Campus.I0 + 0.5; fi < Campus.I1; fi += 1.0) { if (!things.Any(x => x.Kind == CityMap.FenceKind && Math.Abs(x.I - fi) < 0.01 && x.J < Campus.J0 + 0.5)) fenced = false; if ((fi < Campus.PedFrom || fi > Campus.CarTo) && !things.Any(x => x.Kind == CityMap.FenceKind && Math.Abs(x.I - fi) < 0.01 && x.J > Campus.J1 - 0.5)) fenced = false; }
            for (double fj = Campus.J0 + 0.5; fj < Campus.J1; fj += 1.0) if (things.Count(x => x.Kind == CityMap.FenceKind && Math.Abs(x.J - fj) < 0.01 && (x.I < Campus.I0 + 0.5 || x.I > Campus.I1 - 0.5)) != 2) fenced = false;
            bool quiet = true; CityFlow campusFlow = new CityFlow(9, 0);
            for (int stp = 0; stp < 6000; stp++) { campusFlow.Step(0.1); if (campusFlow.Walkers.Any(x => City.Fenced(x.I, x.J)) || campusFlow.Cars.Any(x => City.Fenced(x.I, x.J))) quiet = false; }
            Check(campusLots && buildingsOk && gatesOk && fenced && quiet, "campus: a fenced school ground of two by two blocks with the school two blocks wide towards the sea, a sports hall and a cafeteria, a gate for people and one for cars side by side with the guard, and nobody walks or drives through it " + campusLots + buildingsOk + gatesOk + fenced + quiet);
            Check(pathToDoor && buildingsSeen > 40 && treesSeen > 120 && seenKinds.Count >= 11 && lampsSeen > 60 && signsSeen > 2 && signsSeen < 45, "city: the lots are full, every door has a path or paving in front, and there are lamps and a few traffic signs (" + buildingsSeen + " buildings, " + treesSeen + " trees, " + lampsSeen + " lamps, " + signsSeen + " signs, " + seenKinds.Count + " kinds of lot)" + doorInfo);

            // the lights: both ways are never green together, there is a pause with both red
            bool bothGo = false, pause = false;
            for (double ts = 0; ts < CityFlow.Cycle * 2; ts += 0.1)
            {
                if (CityFlow.Light(ts, 0) != 2 && CityFlow.Light(ts, 1) != 2) bothGo = true;
                if (CityFlow.Light(ts, 0) == 2 && CityFlow.Light(ts, 1) == 2) pause = true;
            }
            Check(!bothGo && pause, "city: the two ways never have their light together, and both are red for a while in between");

            // the traffic: nobody drives into anybody, nobody drives through a red light, the cars stop and queue and drive on, people cross only while the cars wait
            CityFlow fl = new CityFlow(5);
            string clashInfo = ""; bool carsClash = false, redRun = false, walkerHit = false, idsUnique = true, stoppedAtRed = false, queued = false, drovePast = false, crossed = false, waited = false;
            int mostCars = 0, mostWalkers = 0;
            double worstStep = 0, worstWalk = 0;
            Dictionary<int, double[]> prevCars = null, prevWalk = null;
            for (int stp = 0; stp < 4000; stp++)
            {
                fl.Step(0.1);
                double ts = fl.Time;
                int cnt = 0, wcnt = 0;
                HashSet<int> ids = new HashSet<int>();
                Dictionary<int, double[]> now = new Dictionary<int, double[]>(), nowW = new Dictionary<int, double[]>();
                int stoppedInLane = 0;
                for (int ca = 0; ca < fl.Cars.Count; ca++)
                {
                    CityCar cx = fl.Cars[ca];
                    if (!ids.Add(cx.Id)) idsUnique = false;
                    if (!cx.Free) now[cx.Id] = new[] { cx.S, cx.Axis * 1000 + cx.Road * 4 + cx.Lane };
                    double w1 = cx.Axis == 0 ? cx.Len : cx.Width, d1 = cx.Axis == 0 ? cx.Width : cx.Len;
                    if (cx.I > 5 && cx.I < 30 && cx.J > 5 && cx.J < 25) cnt++;
                    for (int ji = CityMap.BiMin; ji <= CityMap.BiMax; ji++)
                        for (int jj = CityMap.BjMin; jj <= CityMap.CoastK; jj++)
                            if (cx.I + w1 / 2 > ji * 9 && cx.I - w1 / 2 < ji * 9 + 2 && cx.J + d1 / 2 > jj * 9 && cx.J - d1 / 2 < jj * 9 + 2 && !cx.Free && CityFlow.Phase(ts, cx.Axis) >= CityFlow.YellowEnd + 4.0) { if (!redRun) clashInfo += " RED t=" + ts.ToString("0.0") + " ax" + cx.Axis + " road" + cx.Road + " lane" + cx.Lane + " S=" + cx.S.ToString("0.0") + " V=" + cx.V.ToString("0.00") + " ph=" + CityFlow.Phase(ts, cx.Axis).ToString("0.0"); redRun = true; }
                    if (!cx.Free && cx.V < 0.01 && CityFlow.Light(ts, cx.Axis) == 2) stoppedAtRed = true;
                    if (cx.V < 0.02) { foreach (CityCar o in fl.Cars) if (o != cx && o.Axis == cx.Axis && o.Road == cx.Road && o.Lane == cx.Lane && o.V < 0.02 && Math.Abs(o.S - cx.S) < cx.Len + 0.8) queued = true; }
                    if (cx.V > 1.2) drovePast = true;
                    for (int b2 = ca + 1; b2 < fl.Cars.Count; b2++)
                    {
                        CityCar o = fl.Cars[b2];
                        double w2 = o.Axis == 0 ? o.Len : o.Width, d2 = o.Axis == 0 ? o.Width : o.Len;
                        double tol = cx.Free || o.Free ? 0.14 : 0.02;
                        if (cx.I - w1 / 2 < o.I + w2 / 2 - tol && o.I - w2 / 2 + tol < cx.I + w1 / 2 && cx.J - d1 / 2 < o.J + d2 / 2 - tol && o.J - d2 / 2 + tol < cx.J + d1 / 2) { if (!carsClash) clashInfo += " CLASH t=" + ts.ToString("0.0") + " A(ax" + cx.Axis + " r" + cx.Road + " l" + cx.Lane + " S=" + cx.S.ToString("0.0") + " V=" + cx.V.ToString("0.00") + ") B(ax" + o.Axis + " r" + o.Road + " l" + o.Lane + " S=" + o.S.ToString("0.0") + " V=" + o.V.ToString("0.00") + ")"; carsClash = true; }
                    }
                    if (!cx.Free) foreach (CityWalker w in fl.Walkers)
                        if (w.I > cx.I - w1 / 2 + 0.12 && w.I < cx.I + w1 / 2 - 0.12 && w.J > cx.J - d1 / 2 + 0.12 && w.J < cx.J + d1 / 2 - 0.12) { if (!walkerHit) clashInfo += " WALK t=" + ts.ToString("0.0") + " car ax" + cx.Axis + " S=" + cx.S.ToString("0.0") + " V=" + cx.V.ToString("0.00") + " walker ax" + w.Axis + " S=" + w.S.ToString("0.0") + " wait=" + w.Waiting + " ph=" + CityFlow.Phase(ts, cx.Axis).ToString("0.0"); walkerHit = true; }
                }
                foreach (CityWalker w in fl.Walkers)
                {
                    nowW[w.Id] = new[] { w.S };
                    if (w.I > 5 && w.I < 30 && w.J > 5 && w.J < 25) wcnt++;
                    if (w.Waiting) waited = true;
                    double rel = w.S - 9.0 * Math.Floor(w.S / 9.0);
                    if (rel > 0.2 && rel < 1.8) crossed = true;
                }
                mostCars = Math.Max(mostCars, cnt); mostWalkers = Math.Max(mostWalkers, wcnt);
                if (prevCars != null) foreach (KeyValuePair<int, double[]> kv in now) { double[] was; if (prevCars.TryGetValue(kv.Key, out was)) if (Math.Abs(kv.Value[1] - was[1]) < 0.5) worstStep = Math.Max(worstStep, Math.Abs(kv.Value[0] - was[0])); }
                if (prevWalk != null) foreach (KeyValuePair<int, double[]> kv in nowW) { double[] was; if (prevWalk.TryGetValue(kv.Key, out was)) worstWalk = Math.Max(worstWalk, Math.Abs(kv.Value[0] - was[0])); }
                prevCars = now; prevWalk = nowW;
            }
            Check(!carsClash && !redRun && !walkerHit, "city: over several minutes no two cars touch, no car stays in a junction on red, and no car drives over a walker (" + carsClash + " " + redRun + " " + walkerHit + clashInfo + ")");
            Check(stoppedAtRed && queued && drovePast, "city: cars stop at a red light, wait in a queue behind each other, and drive on when it turns green");
            Check(idsUnique && worstStep <= CityFlow.MaxSpeed * 0.1 + 0.01 && worstWalk <= CityFlow.CrossSpeed * 0.1 + 0.01, "city: every car and person keeps its number and moves smoothly (" + worstStep.ToString("0.000") + " tiles in a tenth of a second at the most)");
            Check(mostCars >= 10 && mostWalkers >= 6 && waited && crossed, "city: the streets are busy (" + mostCars + " cars and " + mostWalkers + " walkers in the picture at the most), and people wait at the kerb and cross");

            // the truck in its lane is an obstacle: nobody drives through it, a queue forms behind it
            CityFlow fk = new CityFlow(8);
            fk.TruckOn = true; fk.TruckS0 = GarbageTruck.StopX; fk.TruckS1 = GarbageTruck.StopX + WorldScene.TruckLength;
            bool through = false; int behind = 0;
            for (int stp = 0; stp < 2400; stp++)
            {
                fk.Step(0.1);
                foreach (CityCar cx in fk.Cars)
                    if (cx.Axis == 0 && cx.Road == 2 && cx.Lane == 0)
                    {
                        if (cx.S - cx.Len < fk.TruckS1 - 0.05 && cx.S > fk.TruckS0 + 0.05) through = true;
                        if (cx.S > fk.TruckS1 && cx.S < fk.TruckS1 + 9 && cx.V < 0.05) behind++;
                    }
            }
            string truckInfo = ""; foreach (CityCar cx in fk.Cars) if (cx.Axis == 0 && cx.Road == 2 && cx.Lane == 0 && cx.S < 45) truckInfo += " [" + cx.S.ToString("0.0") + " v" + cx.V.ToString("0.0") + "]";
            Check(!through && behind > 10, "city: the cars wait behind the garbage truck and never drive through it (" + through + " " + behind + truckInfo + ")");

            // the map generator: the same seed makes the same map, the lots round our office never change, there are walks as well as streets,
            // long complexes of flats joined by bridges, glass towers, and the coast with its car park, boardwalk, sand and sea
            bool sameMap = true, officeFixed = true, anyWalk = false, anyWing = false, anyPlaza = false, seedsDiffer = false, ringCars = true, wingsBridged = true, noTwoWalks = true;
            string firstMap = null;
            for (int sd = 0; sd < 8; sd++)
            {
                CityMap.Use(sd);
                string desc = "";
                for (int k = -1; k <= CityMap.CoastK; k++) desc += CityMap.IsCarLine(0, k) ? "C" : "w";
                for (int k = -1; k <= CityMap.BiMax; k++) desc += CityMap.IsCarLine(1, k) ? "C" : "w";
                for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++) for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++) desc += City.Lot(bi, bj).Kind.ToString().Substring(0, 2);
                if (sd == 0) firstMap = desc;
                else if (desc != firstMap) seedsDiffer = true;
                CityMap.Use(sd); string again = "";
                for (int k = -1; k <= CityMap.CoastK; k++) again += CityMap.IsCarLine(0, k) ? "C" : "w";
                for (int k = -1; k <= CityMap.BiMax; k++) again += CityMap.IsCarLine(1, k) ? "C" : "w";
                for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++) for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++) again += City.Lot(bi, bj).Kind.ToString().Substring(0, 2);
                if (again != desc) sameMap = false;
                if (City.Lot(1, 1).Kind != LotKind.Ours || City.Lot(0, 1).Kind != LotKind.Bank || City.Lot(1, 0).Kind != LotKind.Mosque || !CityMap.IsCarLine(0, 1) || !CityMap.IsCarLine(0, 2) || !CityMap.IsCarLine(1, 1) || !CityMap.IsCarLine(1, 2) || !CityMap.IsCarLine(0, CityMap.CoastK)) officeFixed = false;
                for (int k = 0; k < CityMap.CoastK; k++) if (!CityMap.IsCarLine(0, k) && !CityMap.IsCarLine(0, k + 1)) noTwoWalks = false;
                for (int k = 0; k < CityMap.BiMax; k++) if (!CityMap.IsCarLine(1, k) && !CityMap.IsCarLine(1, k + 1)) noTwoWalks = false;
                for (int k = 0; k <= CityMap.CoastK; k++) if (!CityMap.IsCarLine(0, k)) anyWalk = true;
                for (int k = 0; k <= CityMap.BiMax; k++) if (!CityMap.IsCarLine(1, k)) anyWalk = true;
                for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                    for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++)
                    {
                        CityLot lot = City.Lot(bi, bj);
                        if (lot.Kind == LotKind.Wing) { anyWing = true; MapWing w = CityMap.WingAt(bi, bj); bool hasBridge = false; foreach (CityBuilding b in lot.Buildings) if (b.Kind == 13) hasBridge = true; if (w.Index < w.Count - 1 && !hasBridge) wingsBridged = false; }
                        if (lot.Kind == LotKind.Plaza) anyPlaza = true;
                        // the walk next to a lot is a walk on the ground too
                        if (!Airport.LotIn(bi, bj) && !Forecourt.LotIn(bi, bj) && !Campus.LotIn(bi, bj) && !Funfair.LotIn(bi, bj) && !Mall.LotIn(bi, bj) && !CityMap.IsCarLine(1, bi + 1) && City.GroundAt((bi + 1) * 9 + 1, bj * 9 + 5) != Ground.Walk) ringCars = false;
                    }
            }
            CityMap.Use(0);
            Check(sameMap && officeFixed && seedsDiffer, "map: a seed makes the same map every time, other seeds make other maps, and the streets and lots round our office never change");
            Check(anyWalk && noTwoWalks && wingsBridged && ringCars, "map: some streets are walks for people (never two side by side), the ground there is paving, and the wings of a long complex are joined by a bridge");
            Check(anyWing && anyPlaza, "map: there are long complexes of flats and glass towers on plazas");
            bool coastOk = City.GroundAt(20, CityMap.PavJ) == Ground.Sidewalk && City.GroundAt(CityMap.EntI, CityMap.PavJ) == Ground.Road && City.GroundAt(30, 55) == Ground.Boardwalk && City.GroundAt(30, 62) == Ground.Sand && City.GroundAt(30, 70) == Ground.WetSand && City.GroundAt(30, 76) == Ground.Sea && City.GroundAt(30, 90) == Ground.Sea && City.GroundAt(30, 99) == Ground.Sea && City.GroundAt(CityMap.IMin - 11, 20) == Ground.Rock && City.GroundAt(25, 51) == Ground.Road;
            int bays = CityMap.Bays.Length; bool baysOk = bays > 30;
            foreach (Bay by in CityMap.Bays) if (City.GroundAt(by.Tile, by.Row == 0 ? CityMap.BayAJ : CityMap.BayBJ) != Ground.Parking) baysOk = false;
            Check(coastOk && baysOk, "map: going towards +j there are the coast road, a pavement, a car park with its bays and driveways, a boardwalk, sand, wet sand and the sea (" + bays + " bays)");
            int umbrellas = 0, loungersN = 0, chairsN = 0, hutsN = 0, palms = 0;
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
            {
                CityLot bl = City.Lot(bi, CityMap.BeachBj);
                foreach (CityProp pr in bl.Props) { if (pr.Kind == 19) umbrellas++; if (pr.Kind == 20) loungersN++; if (pr.Kind == 21) chairsN++; if (pr.Kind == 22) hutsN++; }
                foreach (CityTree palm in bl.Trees) if (palm.Kind == 7) palms++;
            }
            Check(umbrellas >= 6 && loungersN >= 12 && chairsN >= 2 && hutsN >= 2 && palms >= 8 && CityMap.CastleSites.Count >= 8, "map: the beach has sunshades with loungers, lifeguard chairs and huts, palms and places for sand castles (" + umbrellas + " " + loungersN + " " + chairsN + " " + hutsN + " " + palms + " " + CityMap.CastleSites.Count + ")");

            // a path for a car: straight pieces and quarter circles, no jumps
            CarPath carPath = new CarPath(14.0, 46.5, 14.5, 46.5, 14.5, 51.5, 20.5, 51.5);
            double pxx, pyy, phx, phy, lastX = 14, lastY = 46.5, worstJump = 0, turned = 0;
            double lhx = 1, lhy = 0;
            for (double ps = 0; ps <= carPath.Total; ps += 0.05)
            {
                carPath.At(ps, out pxx, out pyy, out phx, out phy);
                worstJump = Math.Max(worstJump, Math.Sqrt((pxx - lastX) * (pxx - lastX) + (pyy - lastY) * (pyy - lastY)) - 0.05);
                turned = Math.Max(turned, Math.Abs(phx * lhx + phy * lhy) < 0.2 ? 1 : 0);
                lastX = pxx; lastY = pyy; lhx = phx; lhy = phy;
            }
            double ex1, ey1, ehx, ehy; carPath.At(carPath.Total, out ex1, out ey1, out ehx, out ehy);
            Check(worstJump < 0.02 && Math.Abs(ex1 - 20.5) < 1e-6 && Math.Abs(ey1 - 51.5) < 1e-6 && Math.Abs(ehx - 1) < 1e-6 && carPath.Total > 10.9 && carPath.Total < 11.2, "path: a path with two corners is smooth, has the right length and ends where it should (" + carPath.Total.ToString("0.00") + ")");

            // the traffic with the coast: nobody drives into anybody (free cars too), cars turn round at the end of the streets and park, families get out, the beach fills and empties
            for (int sdd = 1; sdd <= 2; sdd++)
            {
                CityMap.Use(sdd * 7);
                CityFlow bf = new CityFlow(11 + sdd);
                bool bClash = false, bParkOverlap = false, bBayAt = true;
                int maxParked = 0, maxPeople = 0, turnedRound = 0, seenSwim = 0, seenLie = 0, seenBuild = 0, seenWalk = 0, walkerOverlap = 0, steps = 0;
                string bInfo = "";
                HashSet<int> seenFree = new HashSet<int>();
                for (int stp = 0; stp < 18000; stp++)
                {
                    bf.Step(0.1); steps++;
                    for (int ca = 0; ca < bf.Cars.Count; ca++)
                    {
                        CityCar c1 = bf.Cars[ca];
                        if (c1.Free && c1.Mode == 6 && seenFree.Add(c1.Id)) turnedRound++;
                        double w1 = c1.Axis == 0 ? c1.Len : c1.Width, d1 = c1.Axis == 0 ? c1.Width : c1.Len;
                        for (int cbn = ca + 1; cbn < bf.Cars.Count; cbn++)
                        {
                            CityCar other = bf.Cars[cbn];
                            double w2 = other.Axis == 0 ? other.Len : other.Width, d2 = other.Axis == 0 ? other.Width : other.Len;
                            double tl = c1.Free || other.Free ? 0.16 : 0.04;
                            if (c1.I - w1 / 2 < other.I + w2 / 2 - tl && other.I - w2 / 2 + tl < c1.I + w1 / 2 && c1.J - d1 / 2 < other.J + d2 / 2 - tl && other.J - d2 / 2 + tl < c1.J + d1 / 2)
                            { if (!bClash) bInfo += " CLASH t=" + bf.Time.ToString("0.0") + " A(ax" + c1.Axis + " r" + c1.Road + " l" + c1.Lane + " free" + c1.Free + " mode" + c1.Mode + ") B(ax" + other.Axis + " r" + other.Road + " l" + other.Lane + " free" + other.Free + " mode" + other.Mode + ")"; bClash = true; }
                        }
                        foreach (CityCar pk in bf.Beach.Parked)
                            if (c1.I - w1 / 2 < pk.I + pk.Width / 2 - 0.08 && pk.I - pk.Width / 2 + 0.08 < c1.I + w1 / 2 && c1.J - d1 / 2 < pk.J + pk.Len / 2 - 0.08 && pk.J - pk.Len / 2 + 0.08 < c1.J + d1 / 2) bParkOverlap = true;
                        if (c1.Free)
                            foreach (CityWalker wk in bf.Walkers)
                                if (wk.I > c1.I - w1 / 2 + 0.1 && wk.I < c1.I + w1 / 2 - 0.1 && wk.J > c1.J - d1 / 2 + 0.1 && wk.J < c1.J + d1 / 2 - 0.1) { walkerOverlap++; break; }
                    }
                    foreach (CityCar pk in bf.Beach.Parked) { bool atBay = false; foreach (Bay by in CityMap.Bays) if (Math.Abs(by.Cx - pk.I) < 0.01 && Math.Abs(by.Cy - pk.J) < 0.01) atBay = true; if (!atBay) bBayAt = false; }
                    maxParked = Math.Max(maxParked, bf.Beach.Parked.Count); maxPeople = Math.Max(maxPeople, bf.Beach.PeopleCount);
                    if (stp % 10 == 0)
                        foreach (BeachGroup bg in bf.Beach.Groups)
                            foreach (BeachPerson bp in bg.People)
                            {
                                if (bp.State == BState.Swim) seenSwim++;
                                if (bp.State == BState.Lie || bp.State == BState.Sit) seenLie++;
                                if (bp.State == BState.Build) seenBuild++;
                                if (bp.State == BState.Walk) seenWalk++;
                            }
                }
                Check(!bClash && !bParkOverlap, "coast: over half an hour no two cars touch, also the ones that turn round, park and back out" + bInfo);
                Check(bBayAt && maxParked >= 6 && bf.Beach.Arrivals >= 40 && bf.Beach.Departures >= 6 && turnedRound >= 20, "coast: cars park exactly in their bays, families arrive and leave, cars turn round at the end of the streets (" + maxParked + " parked at the most, " + bf.Beach.Arrivals + " arrivals, " + bf.Beach.Departures + " departures, " + turnedRound + " turned round)");
                Check(maxPeople >= 12 && seenSwim > 5 && seenLie > 5 && seenBuild > 0 && seenWalk > 20, "coast: people swim, lie in the sun, build sand castles and walk (" + maxPeople + " at the most)");
                Check(walkerOverlap < steps / 12, "coast: cars that leave their lane give way to people (overlaps in " + walkerOverlap + " of " + steps + " steps)");
            }
            CityMap.Use(0);

            // the edge of the city: building sites, the big places, the river with bridges, clouds outside, tunnels at the ends of the streets
            CityMap.Use(0);
            int sites = 0, airportLots = 0, stations = 0; bool bigPlaces = City.Lot(3, 0).Kind == LotKind.Mall && City.Lot(4, -1).Kind == LotKind.Mall && City.Lot(3, 1).Kind == LotKind.Garage && City.Lot(4, 1).Kind == LotKind.Library && City.Lot(-3, 0).Kind == LotKind.Funfair && City.Lot(-2, -1).Kind == LotKind.Funfair;
            bool frames = false, machines = false, riverOk = true;
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BjMax; bj++)
                {
                    CityLot sl = City.Lot(bi, bj);
                    if (sl.Kind == LotKind.Site) { sites++; foreach (CityBuilding sb in sl.Buildings) if (sb.Kind == 14) frames = true; foreach (CityProp sp in sl.Props) if (sp.Kind == 29 || sp.Kind == 32) machines = true; }
                    if (bi == CityMap.RiverBi && sl.Kind != LotKind.River) riverOk = false;
                    if (sl.Kind == LotKind.Airport) airportLots++;
                    if (sl.Kind == LotKind.Station) stations++;
                }
            bool riverGround = City.GroundAt(59, 5) == Ground.Water && City.GroundAt(59, 9) == Ground.Road && City.GroundAt(59, 17) == Ground.Road && City.GroundAt(59, 18) == Ground.Road && City.GroundAt(30, 18) == Ground.Tram && City.GroundAt(46, 18) == Ground.Road && City.GroundAt(59, 72) == Ground.Sea;
            Check(airportLots == 21 && stations == 0 && sites >= 1 && bigPlaces && riverOk, "edge: the top of the map is the airport (" + airportLots + " lots; the train station made room for its terminal), " + sites + " building sites are left in the row below, and the mall, its car park, the library and the funfair are in the same lots on every map " + frames + machines + bigPlaces + riverOk);
            Check(riverGround && City.GroundAt(CityMap.IMin - 3, 5) == Ground.Rock && City.GroundAt(30, -60) == Ground.Rock && City.GroundAt(70, 30) == Ground.Rock && CityFlow.Lo(0) < CityMap.IMin && CityFlow.Hi(0) > CityMap.IMax && CityFlow.Lo(1) < CityMap.JMin, "edge: the river is crossed by bridges (the streets stay roads over the water), clouds lie outside the map and the streets run through tunnels at its edge " + riverGround + City.GroundAt(59, 5) + City.GroundAt(59, 9) + City.GroundAt(59, 17) + City.GroundAt(59, 18) + City.GroundAt(59, 72));

            // the avenue and its tram: it runs between the two lanes, turns into the street with index 5 and runs in the middle of it to the station and back, stops at its two
            // stops with the doors open, goes only when the cross streets are red, people wait at the stops and use the bridges
            CityFlow tf = new CityFlow(31, 0);
            string tramInfo = ""; bool misaligned = false, tramInJunction = false, stoppedAtStop = false, doorsOpen = false, tramStoppedRed = false;
            bool reachedEnd = false, cameBack = false, legClash = false, legTwo = false, carHit = false, onRoute = true, legJunction = false;
            int maxCommuters = 0, onBridge = 0, maxTrams = 0, legSteps = 0;
            HashSet<int> stopsSeen = new HashSet<int>();
            int lastOwner = -2; string ownLog = "";
            for (int stp = 0; stp < 18000; stp++)
            {
                tf.Step(0.1);
                maxTrams = Math.Max(maxTrams, tf.Trams.Count);
                int inLeg = 0;
                if (0 != lastOwner && tf.Time < 400) { lastOwner = 0; ownLog += " t" + tf.Time.ToString("0") + "->" + lastOwner; foreach (Tram q in tf.Trams) ownLog += "(" + q.Id + "r" + q.Route + "@" + q.Cx.ToString("0") + "," + q.Cy.ToString("0") + ")"; }
                foreach (Tram tram in tf.Trams)
                {
                    if (tram.AtStop && tram.Served >= 0 && tram.Served < CityFlow.StopI.Length) { stoppedAtStop = true; if (tram.Doors > 0) doorsOpen = true; stopsSeen.Add(tram.Id * 10 + tram.Served + (tram.Route == 0 ? 0 : 100)); if (Math.Abs(tram.Centre - CityFlow.StopCentre(tram.Served)) > 0.2) misaligned = true; }
                    if (tram.AtStop && tram.Served == CityFlow.StopI.Length) reachedEnd = true;
                    if (tram.Route == 1 && tram.Cy < 0) cameBack = true;
                    bool onLeg = tram.Cy < 16.5;
                    if (onLeg) { inLeg++; legSteps++; if (tram.Cy > Forecourt.J1 + 0.5 && Math.Abs(tram.Cx - (tram.Track == 0 ? CityFlow.TramLegOut : CityFlow.TramLegBack)) > 0.05) onRoute = false; }
                    foreach (CityCar car in tf.Cars)
                    {
                        if (car.Free) continue;
                        // the car as a line along its middle, the tram as a line through its front, middle and rear
                        double ca = car.Len / 2 - 0.15, cax = car.Axis == 0 ? ca : 0, cay = car.Axis == 0 ? 0 : ca;
                        double best = 9;
                        foreach (double off in new[] { 0.0, CityFlow.TramLen / 2, CityFlow.TramLen })
                        {
                            double px, py, qx, qy;
                            CityFlow.RoutePath(tram.Track).At(Math.Max(0, tram.S - off), out px, out py, out qx, out qy);
                            for (int q = -2; q <= 2; q++)
                            {
                                double dx = car.I + cax * q / 2.0 - px, dy = car.J + cay * q / 2.0 - py;
                                best = Math.Min(best, Math.Sqrt(dx * dx + dy * dy));
                            }
                        }
                        if (best < 0.3 + car.Width / 2 - 0.06) { if (!carHit) tramInfo += " car" + car.Id + " axis" + car.Axis + " road" + car.Road + " lane" + car.Lane + " at " + car.I.ToString("0.0") + "," + car.J.ToString("0.0") + " tram " + tram.Cx.ToString("0.0") + "," + tram.Cy.ToString("0.0") + " r" + tram.Route + " t" + tf.Time.ToString("0"); carHit = true; }
                    }
                    if (tram.Cy > 17.5 && tram.Cx < 44.0)                                                       // on the avenue: the junctions of the streets along j
                        for (int m = -1; m <= 4; m++)
                        {
                            double ja = m * 9, jb = ja + 2;
                            double tfront = tram.Cx + tram.Dir * CityFlow.TramLen / 2, rear = tram.Cx - tram.Dir * CityFlow.TramLen / 2;
                            double lo = Math.Min(tfront, rear), hi = Math.Max(tfront, rear);
                            if (hi > ja + 0.2 && lo < jb - 0.2 && CityFlow.Phase(tf.Time, 0) >= CityFlow.YellowEnd + 3.6) { if (!tramInJunction) tramInfo = " m" + m + " X" + tram.Cx.ToString("0.0") + " dir" + tram.Dir + " V" + tram.V.ToString("0.00") + " phase" + CityFlow.Phase(tf.Time, 0).ToString("0.0") + " t" + tf.Time.ToString("0"); tramInJunction = true; }
                            if (tram.V < 0.01 && hi > ja - 1.5 && lo < jb && CityFlow.Light(tf.Time, 0) == 2 && !tram.AtStop && (tram.Dir > 0 ? tram.Cx < ja : tram.Cx > jb)) tramStoppedRed = true;
                        }
                    if (onLeg)                                                                                  // in the street: the junctions of the streets along i
                        for (int m = -4; m <= 1; m++)
                        {
                            double ja = m * 9, jb = ja + 2;
                            double lo = tram.Cy - CityFlow.TramLen / 2, hi = tram.Cy + CityFlow.TramLen / 2;
                            if (hi > ja + 0.2 && lo < jb - 0.2 && CityFlow.Phase(tf.Time, 1) >= CityFlow.YellowEnd + 3.6) legJunction = true;
                        }
                }
                // the street has a track for each way: two trams may be in it, never close to each other
                for (int ta = 0; ta < tf.Trams.Count; ta++)
                    for (int tb = ta + 1; tb < tf.Trams.Count; tb++)
                    {
                        double dmin = 9;
                        foreach (double oa in new[] { 0.0, CityFlow.TramLen / 2, CityFlow.TramLen })
                            foreach (double ob in new[] { 0.0, CityFlow.TramLen / 2, CityFlow.TramLen })
                            {
                                double ax, ay, bx, by, h1, h2;
                                CityFlow.RoutePath(tf.Trams[ta].Track).At(Math.Max(0, tf.Trams[ta].S - oa), out ax, out ay, out h1, out h2);
                                CityFlow.RoutePath(tf.Trams[tb].Track).At(Math.Max(0, tf.Trams[tb].S - ob), out bx, out by, out h1, out h2);
                                dmin = Math.Min(dmin, Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by)));
                            }
                        if (dmin < 0.45) legTwo = true;
                    }
                foreach (Commuter cmt in tf.Commuters) { if (cmt.Z > 20) onBridge++; }
                maxCommuters = Math.Max(maxCommuters, tf.Commuters.Count);
            }
            Check(CityFlow.StopI.Length == 2 && maxTrams >= 2 && !tramInJunction && !legJunction && stopsSeen.Count >= 4 && stoppedAtStop && !misaligned && doorsOpen && tramStoppedRed, "tram: trams run along the avenue and the street, stop exactly at the two stops with the doors open, wait at red lights, and are never in a junction when the cross streets have green (" + stopsSeen.Count + " stops made; trams " + maxTrams + " junction " + tramInJunction + "/" + legJunction + " stop " + stoppedAtStop + " misaligned " + misaligned + " doors " + doorsOpen + " red " + tramStoppedRed + tramInfo + ")");
            Check(reachedEnd && cameBack && onRoute && legSteps > 500 && !legTwo, "tram: both tracks turn into the wide street and run in the middle of it to the airport, a tram waits there and goes back on the same track, and two trams never touch (" + legSteps + " steps in it; end " + reachedEnd + " back " + cameBack + " middle " + onRoute + " two " + legTwo + ")" + tramInfo + ownLog);
            Check(!carHit, "tram: no car ever drives into a tram, also where the line turns across the avenue" + tramInfo);
            Check(maxCommuters >= 4 && onBridge > 200, "tram: people come over the footbridges, wait on the platform and leave over the bridges (" + maxCommuters + " at the most, " + onBridge + " steps on a bridge)");
            // the tram street is as wide as the avenue: a lane for cars at each side, two tracks in gravel between them; the lots beside it leave their pavement column free
            bool wideOk = City.GroundAt(44, 13) == Ground.Road && City.GroundAt(45, 13) == Ground.Tram && City.GroundAt(46, 13) == Ground.Tram && City.GroundAt(47, 13) == Ground.Road
                && CityFlow.LaneAcross(1, CityFlow.TramStreet, 0) == 44.5 && CityFlow.LaneAcross(1, CityFlow.TramStreet, 1) == 47.5;
            double sa0, sb0; CityFlow.StripOf(0, CityFlow.TramStreet, out sa0, out sb0);
            bool lotsFree = true; string lotInfo = "";
            for (int lb = CityMap.BjMin; lb <= CityMap.BjMax; lb++)
                foreach (int lbi in new[] { CityFlow.TramStreet - 1, CityFlow.TramStreet })
                {
                    CityLot tl = City.Lot(lbi, lb);
                    if (tl.Kind == LotKind.Airport) continue;
                    foreach (CityBuilding tb in tl.Buildings)
                    {
                        if (tb.Kind == 13) continue;
                        if (lbi < CityFlow.TramStreet ? tb.I0 + tb.W > tl.A + 4.0 + 1e-6 : tb.I0 < tl.A + 1.0 - 1e-6) { lotsFree = false; lotInfo += " lot" + lbi + "," + lb + " kind" + tl.Kind + " bk" + tb.Kind + " I0" + tb.I0 + " W" + tb.W + " A" + tl.A + ";"; }
                    }
                }
            Check(wideOk && sa0 == 44 && sb0 == 48 && lotsFree, "tram: the street the line turns into is as wide as the avenue (lanes at 44.5 and 47.5, gravel with the tracks between), and the buildings beside it leave the pavement free " + wideOk + lotInfo);

            // nobody walks on water (the banks of the river and the bridges are pavement)
            bool dryFeet = true; int wetSeeds = 0;
            foreach (int wsd in new[] { 0, 7 })
            {
                CityMap.Use(wsd);
                CityFlow wf = new CityFlow(5 + wsd, 0);
                for (int stp = 0; stp < 9000 && dryFeet; stp++)
                {
                    wf.Step(0.1);
                    foreach (CityWalker wk in wf.Walkers)
                    {
                        Ground wg = City.GroundAt((int)Math.Floor(wk.I), (int)Math.Floor(wk.J));
                        if (wg == Ground.Water || wg == Ground.Sea) { dryFeet = false; wetSeeds = wsd; break; }
                    }
                }
            }
            Check(dryFeet, "city: nobody walks on the water of the river or the sea (seed " + wetSeeds + ")");
            // the edge is a wall of mountains painted as pixel art, with a tunnel for every street; there are no clouds
            Check(City.GroundAt(CityMap.IMin - 3, 5) == Ground.Rock && City.GroundAt(70, 30) == Ground.Rock && City.GroundAt(30, 99) == Ground.Sea && Enum.GetNames(typeof(Ground)).All(n => n != "Cloud"), "edge: outside the map there are mountains, no clouds, and the sea goes on beyond the coast");
            CityMap.Use(0);

            // the cleaner takes a full bag out
            Crowd tr = new Crowd(fw, up, 91);
            tr.Now = new DateTime(2026, 11, 24, 9, 0, 0);
            Dictionary<string, Presence> trPeople = People(Presence.Idle, "a");
            tr.Update(0.05, trPeople, deskA, null);
            tr.CleanerBag = Crowd.BagFull;
            bool wasOut = false, hiddenOut = true, bagGone = false;
            for (int i = 0; i < 20 * 400 && tr.Street.Bags == 0; i++)
            {
                tr.Update(0.05, trPeople, deskA, null);
                if (tr.TripAge >= 0) { wasOut = true; if (!tr.IsHidden(tr.Cleaner) || !tr.Cleaner.Outside) hiddenOut = false; }
            }
            for (int i = 0; i < 20 * 30 && tr.TripAge >= 0; i++) tr.Update(0.05, trPeople, deskA, null);
            for (int i = 0; i < 20 * 20; i++) tr.Update(0.05, trPeople, deskA, null);
            bagGone = tr.CleanerBag == 0;
            Check(wasOut && hiddenOut && tr.Street.Bags == 1 && bagGone && !tr.Cleaner.Outside && tr.TripAge < 0, "street: when her bag is full the cleaner goes out of the front door (out of sight in the office), puts it in the dumpster and comes back");
            Check(tr.Cleaner.Level == 1 || fw.Walkable((int)Math.Floor(tr.Cleaner.X), (int)Math.Floor(tr.Cleaner.Y)), "street: she is back on the floor afterwards (not stuck in the door)");

            // rubbish on the floor ends up in the dumpster by itself
            Crowd lt = new Crowd(fw, up, 92);
            lt.Now = new DateTime(2026, 11, 24, 9, 0, 0);
            lt.Update(0.05, trPeople, deskA, null);
            for (int k = 0; k < 4; k++) lt.SpillLitter(10, 8 + (k % 3));
            for (int i = 0; i < 20 * 900 && lt.Street.Bags == 0; i++) lt.Update(0.05, trPeople, deskA, null);
            Check(lt.Litters.Count == 0 && lt.Street.Bags >= 1, "street: she picks up the rubbish on the floor and takes it out to the dumpster");

            // a whole morning: the truck empties the dumpster
            Crowd tm = new Crowd(fw, up, 93);
            tm.Now = new DateTime(2026, 11, 24, 7, 30, 0);
            tm.AutoClock = true;
            tm.Update(0.05, trPeople, deskA, null);
            tm.Street.Add(6);
            bool fullBefore = true, emptyAfter = false;
            while (tm.Now < new DateTime(2026, 11, 24, 7, 45, 0))
            {
                tm.Update(0.05, trPeople, deskA, null);
                if (tm.Hour < 7.0 + 40.0 / 60.0 + 25.0 / 3600.0 && tm.Street.Bags < 6) fullBefore = false;
                if (tm.Hour > 7.0 + 41.0 / 60.0 && tm.Street.Bags == 0) emptyAfter = true;
            }
            Check(fullBefore && emptyAfter, "street: the truck empties the dumpster at twenty to eight");
        }

        // ---- an office without the floor above works as before ----
        Crowd solo = new Crowd(fw, 5);
        Dictionary<string, Presence> one = People(Presence.Idle, "a");
        for (int i = 0; i < 20 * 600; i++) solo.Update(0.05, one, deskA, null);
        Check(!solo.HasUpper && solo.Npcs.All(n => n.Level == 0), "floors: without a floor above nobody goes anywhere upstairs");
        Check(solo.Pet == null, "floors: without a floor above there is no cat either");
    }
}
