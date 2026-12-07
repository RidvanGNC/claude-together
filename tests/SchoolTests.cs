// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The school inside: the plan (nothing overlaps, a way to every place), the bells, and a day (staff, arrival, lessons with the class in its seats, the lab and the library, breaks
// in the corridor and the yard, the nurse, parents, the cleaner after school, weekends and nights empty).
static class SchoolTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Plan(Check);
        Bells(Check);
        Day(Check);
        Looked(Check);
    }

    static void Plan(Action<bool, string> Check)
    {
        CityBuilding b = new CityBuilding(); b.Kind = 20;
        InteriorKind kind; int variant;
        Check(CityPlaces.InsideOf(b, out kind, out variant) && kind == InteriorKind.School, "school: the school of the campus can be entered");
        Interior r = SchoolInterior.Make();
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
                if (p.Solid && q.Solid && !(p.Kind == SchoolThing.Partition && q.Kind == SchoolThing.Partition) && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        }
        Check(noWay == "", "school: from the door one can walk to every place" + noWay);
        Check(overlap == "", "school: nothing stands in anything else or outside" + overlap);
        // the spots themselves stand on free floor (a seat may be on a chair that is no obstacle)
        string stuck = "";
        foreach (RoomSpot s in r.Spots) if (!s.Sit && !r.Walkable(s.I, s.J)) stuck += " " + s.Group + s.Index;
        Check(stuck == "", "school: every place to stand on is free floor" + stuck);
        int seats = 0, labseats = 0, readseats = 0, lockers = 0, boards = 0, windows = 0, charts = 0, clocks = 0;
        for (int c = 0; c < SchoolInterior.Classes; c++) seats += r.SpotsOf("seat" + c).Count;
        labseats = r.SpotsOf("labseat").Count; readseats = r.SpotsOf("readseat").Count;
        foreach (RoomThing t in r.Things) if (t.Kind == SchoolThing.Locker) lockers++;
        foreach (WallThing w in r.Walls) { if (w.Kind == SchoolThing.Board) boards++; if (w.Kind == SchoolThing.Window) windows++; if (w.Kind == SchoolThing.Chart) charts++; if (w.Kind == SchoolThing.Clock) clocks++; }
        Check(seats == 54 && labseats == 12 && readseats == 12 && lockers == 5 && boards == 3 && charts == 1 && windows >= 10 && clocks >= 4, "school: three classrooms of eighteen seats, a lab and a library of twelve, lockers, boards, a chart and windows (" + seats + "/" + labseats + "/" + readseats + ")");
        Check(r.SpotsOf("principal").Count == 1 && r.SpotsOf("secretary").Count == 1 && r.SpotsOf("nurse").Count == 1 && r.SpotsOf("librarian").Count == 1 && r.SpotsOf("sick").Count == 2
            && r.SpotsOf("staff").Count == 6 && r.SpotsOf("hall").Count >= 20 && r.SpotsOf("mop").Count >= 6 && r.SpotsOf("board0").Count == 1 && r.SpotsOf("teach2").Count == 3,
            "school: the places of the staff, the nurse, the staff room and the corridor are there (" + r.SpotsOf("hall").Count + ")");
        bool sit = true; foreach (RoomSpot s in r.SpotsOf("seat0")) if (!s.Sit) sit = false; foreach (RoomSpot s in r.SpotsOf("readseat")) if (!s.Sit) sit = false;
        Check(sit, "school: the desks and the reading tables are seats");
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.School) known++;
        Check(known == 21, "school: the furnishings are in the catalogue (" + known + ")");
        string missing = "";
        foreach (RoomThing t in r.Things)
        {
            if (AssetInteriors.IsStructure(InteriorKind.School, t.Kind)) continue;
            if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece p) { return p.Room == InteriorKind.School && p.Kind == t.Kind; })) missing += " " + t.Kind;
        }
        Check(missing == "", "school: every thing in the plan is in the catalogue" + missing);
    }

    static void Bells(Action<bool, string> Check)
    {
        double end;
        Check(SchoolLife.PhaseOf(3, out end) == "" && SchoolLife.PhaseOf(7.8, out end) == "pre" && SchoolLife.PhaseOf(8.2, out end) == "arr" && SchoolLife.PhaseOf(8.6, out end) == "L0", "school: the day goes from the teachers to the pupils to the first lesson");
        Check(SchoolLife.PhaseOf(9.3, out end) == "B0" && SchoolLife.PhaseOf(11.9, out end) == "lunch" && SchoolLife.PhaseOf(13.0, out end) == "L4" && SchoolLife.PhaseOf(13.4, out end) == "end" && SchoolLife.PhaseOf(15, out end) == "", "school: breaks, a long lunch break, five lessons, then the pupils go home");
        bool ordered = true;
        for (int n = 0; n < 5; n++)
        {
            if (SchoolLife.LessonFrom[n] >= SchoolLife.LessonTo[n]) ordered = false;
            if (n > 0 && SchoolLife.LessonFrom[n] <= SchoolLife.LessonTo[n - 1]) ordered = false;
            if (n < 3 && SchoolLife.LessonFrom[n + 1] - SchoolLife.LessonTo[n] < 0.1) ordered = false;
        }
        Check(ordered, "school: the five lessons follow one another with a break between them");
        // no two classes in the lab or in the library at once, and everybody has a lesson of their own at every hour
        bool alone = true;
        for (int l = 0; l < 5; l++)
        {
            int lab = 0, lib = 0;
            for (int c = 0; c < 3; c++) { string t = SchoolLife.TargetOf(c, "L" + l); if (t == "lab") lab++; if (t == "library") lib++; if (t == "") alone = false; }
            if (lab > 1 || lib > 1) alone = false;
        }
        Check(alone, "school: never two classes in the lab or the library at once");
        Check(SchoolLife.ShutOn(new DateTime(2026, 6, 13)) && SchoolLife.ShutOn(new DateTime(2026, 6, 14)) && SchoolLife.ShutOn(new DateTime(2026, 7, 15)) && !SchoolLife.ShutOn(new DateTime(2026, 6, 15)) && !SchoolLife.ShutOn(new DateTime(2026, 9, 16)), "school: shut at weekends and in July and August");
    }

    static int Count(SchoolLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(Action<bool, string> Check)
    {
        SchoolLife life = new SchoolLife(7);
        int atNight = 0, nightLooks = 0, pupilsAtNoon = 0, seated = 0, lessonLooks = 0, inLab = 0, inLibrary = 0, hallLooks = 0, hallTalk = 0, atBoard = 0, mops = 0, afterPupils = 0, maxPupils = 0, seen = 0, teachersGo = 0;
        int ok = 0, secretaries = 0, nurses = 0, staffLooks = 0, yardGone = 0, breakLooks = 0, principalRounds = 0, parentsMax = 0;
        string walk = "", jump = "";
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        for (double t = 5 * 3600; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            string ph = life.Phase;
            int pupils = Count(life, SchoolLife.Pupil);
            maxPupils = Math.Max(maxPupils, pupils);
            parentsMax = Math.Max(parentsMax, Count(life, SchoolLife.Parent));
            if (hour < 7.2 || hour >= 16.9)
            {
                nightLooks++;
                if (life.People.Count > 0) atNight++;
            }
            if (hour >= 14.5 && hour < 16.8) { afterPupils += pupils + Count(life, SchoolLife.Teacher); }
            if (hour >= 13.4 && hour < 14.2) teachersGo += Count(life, SchoolLife.Teacher);
            if (hour >= 13.5 && hour < 16.5 && life.People.Exists(delegate(RoomPerson p) { return p.Role == SchoolLife.Cleaner && p.Arrived; })) mops++;
            if (hour >= 9.0 && hour < 12.0) { staffLooks++; if (Count(life, SchoolLife.Secretary) == 1 && Count(life, SchoolLife.Principal) == 1) secretaries++; if (Count(life, SchoolLife.Nurse) == 1 && Count(life, SchoolLife.Librarian) == 1) nurses++; }
            if (ph.Length == 2 && ph[0] == 'L' && hour > SchoolLife.LessonFrom[ph[1] - '0'] + 0.1)
            {
                lessonLooks++;
                int n = 0, sitting = 0, lab = 0, lib = 0;
                foreach (RoomPerson p in life.People) if (p.Role == SchoolLife.Pupil && !p.Leaving)
                    {
                        n++;
                        if (p.Arrived && p.Sitting) sitting++;
                        if (p.Spot != null && p.Spot.Group == "labseat" && p.Arrived) lab++;
                        if (p.Spot != null && p.Spot.Group == "readseat" && p.Arrived) lib++;
                        if (p.State == "board" && p.Arrived) atBoard++;
                    }
                if (n >= 10) seated += sitting * 100 / Math.Max(1, n) >= 75 ? 1 : 0;
                if (lab >= 8) inLab++;
                if (lib >= 8) inLibrary++;
            }
            if (ph == "lunch" && hour > 11.95 && hour < 12.3) { breakLooks++; pupilsAtNoon += pupils; if (pupils < 30) yardGone++; }
            if (ph.Length == 2 && ph[0] == 'B' || ph == "lunch")
            {
                hallLooks++;
                int inHall = 0;
                foreach (RoomPerson p in life.People) if (p.Role == SchoolLife.Pupil && p.State == "hall" && p.Arrived) inHall++;
                if (inHall >= 6) hallTalk++;
            }
            foreach (RoomPerson p in life.People)
            {
                seen++;
                if (p.Role == SchoolLife.Principal && p.State == "round") principalRounds++;
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
                double[] was;
                if (last.TryGetValue(p.Id, out was) && Math.Abs(p.I - was[0]) + Math.Abs(p.J - was[1]) > 2.2 && !(p.Spot != null && p.Arrived)) jump += " " + p.Id + "@" + t;
                last[p.Id] = new[] { p.I, p.J };
            }
        }
        Check(atNight == 0 && nightLooks > 1000, "school: at night and in the evening the building is empty (" + atNight + ")");
        Check(maxPupils >= 25, "school: the pupils fill the building (" + maxPupils + ")");
        Check(secretaries > staffLooks * 0.95 && nurses > staffLooks * 0.95, "school: in the morning the principal, the secretary, the nurse and the librarian are at their posts (" + secretaries + "/" + staffLooks + ")");
        Check(lessonLooks > 2000 && seated > lessonLooks * 0.8, "school: in a lesson the class sits in its seats (" + seated + "/" + lessonLooks + ")");
        Check(inLab > 300 && inLibrary > 300, "school: a class works in the lab (" + inLab + ") and another reads in the library (" + inLibrary + ")");
        Check(life.Answers >= 8, "school: a pupil is asked to the board now and then (" + life.Answers + ")");
        Check(hallLooks > 1000 && hallTalk > hallLooks * 0.5, "school: in the breaks the pupils fill the corridor (" + hallTalk + "/" + hallLooks + ")");
        Check(yardGone > 0 && pupilsAtNoon > 0, "school: at lunch time some pupils are out in the yard (" + yardGone + "/" + breakLooks + ")");
        Check(life.Sick >= 3 && life.Parents >= 3 && parentsMax >= 1, "school: some pupils go to the nurse (" + life.Sick + ") and parents come to the secretary (" + life.Parents + ")");
        Check(afterPupils == 0, "school: after school no pupil and no teacher stays (" + afterPupils + ")");
        Check(mops > 600, "school: after school the cleaner mops the corridor (" + mops + ")");
        Check(principalRounds > 50, "school: the principal now and then walks round the corridor (" + principalRounds + ")");
        Check(life.Lessons >= 5, "school: five lessons were held (" + life.Lessons + ")");
        Check(walk == "" && seen > 20000, "school: nobody walks through a thing" + walk);
        Check(jump == "", "school: nobody jumps" + Cap(jump));
    }

    // looked at in the middle of the day, the school is not empty; on a weekend it is
    static void Looked(Action<bool, string> Check)
    {
        SchoolLife mid = new SchoolLife(8);
        mid.WarmUp(90, 9.8 - 90.0 / 3600);
        int pupils = Count(mid, SchoolLife.Pupil);
        Check(pupils >= 20 && Count(mid, SchoolLife.Teacher) == 3 && Count(mid, SchoolLife.Principal) == 1 && Count(mid, SchoolLife.Nurse) == 1, "school: looked at in the second lesson, the pupils and teachers are in place (" + pupils + ")");
        bool seated = true;
        foreach (RoomPerson p in mid.People) if (p.Role == SchoolLife.Pupil && p.Spot != null && !p.Spot.Group.StartsWith("seat") && !p.Spot.Group.StartsWith("lab") && !p.Spot.Group.StartsWith("read") && !p.Spot.Group.StartsWith("hall") && !p.Spot.Group.StartsWith("board") && p.Spot.Group != "sick") seated = false;
        Check(seated, "school: they are at their desks, in the lab or in the library");
        SchoolLife brk = new SchoolLife(9);
        brk.WarmUp(90, 9.3 - 90.0 / 3600);
        Check(Count(brk, SchoolLife.Pupil) >= 10, "school: looked at in a break, the corridor has pupils in it (" + Count(brk, SchoolLife.Pupil) + ")");
        SchoolLife sun = new SchoolLife(10); sun.Closed = true;
        sun.WarmUp(90, 10.5 - 90.0 / 3600);
        Check(sun.People.Count == 0, "school: on a weekend nobody is there");
        // a worker of the office who visits stands in the corridor
        SchoolLife visit = new SchoolLife(11);
        visit.WarmUp(90, 9.3 - 90.0 / 3600);
        List<RoomGuest> here = new List<RoomGuest>(); RoomGuest g = new RoomGuest(); g.Name = "work"; g.Style = 5; g.Since = 20; here.Add(g);
        visit.SyncGuests(here);
        for (int k = 0; k < 120; k++) visit.Step(0.5, 9.3 + k * 0.5 / 3600);
        RoomPerson guest = visit.GuestNamed("work");
        Check(guest != null && !guest.Leaving && guest.Spot != null, "school: a worker who visits goes from place to place");
        // the clock jumps (a room that was not looked at for hours): the day is set up again for the new hour
        SchoolLife jumpy = new SchoolLife(13);
        jumpy.WarmUp(90, 8.2 - 90.0 / 3600);
        for (int k = 0; k < 20; k++) jumpy.Step(0.5, 8.2 + k * 0.5 / 3600);
        for (int k = 0; k < 40; k++) jumpy.Step(0.5, 9.8 + k * 0.5 / 3600);
        Check(Count(jumpy, SchoolLife.Pupil) >= 20 && Count(jumpy, SchoolLife.Teacher) == 3 && Count(jumpy, SchoolLife.Principal) == 1, "school: after a jump of the clock the pupils and teachers of the new hour are there (" + Count(jumpy, SchoolLife.Pupil) + ")");
        for (int k = 0; k < 40; k++) jumpy.Step(0.5, 23.0 + k * 0.5 / 3600);
        Check(jumpy.People.Count == 0, "school: after a jump into the night everybody is gone");
        // the first look at the very start of the lessons: everybody arrives
        SchoolLife dawn = new SchoolLife(12);
        dawn.WarmUp(90, 8.1 - 90.0 / 3600);
        for (double t = 0; t < 2000; t += 0.5) dawn.Step(0.5, 8.1 + t / 3600);
        int atDesks = 0, atLab = 0;
        foreach (RoomPerson p in dawn.People) if (p.Role == SchoolLife.Pupil && p.Arrived && p.Spot != null) { if (p.Spot.Group.StartsWith("seat")) atDesks++; if (p.Spot.Group == "labseat") atLab++; }
        Check(atDesks >= 18 && atLab >= 8, "school: after the first bell two classes sit at their desks and one works in the lab (" + atDesks + "/" + atLab + ")");
    }
}
