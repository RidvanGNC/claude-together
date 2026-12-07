// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The coach terminal (docs/rework/10, phase 16): the terminal and depot on the map of transport; the coaches that back out and nose into their bays; the passengers on the platform;
// the hall inside and a morning, a midnight and a night of life in it (nobody through a thing, nobody jumps, nobody stands for ever, tickets are sold and coaches caught).
static class CoachTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Apron(Check, 8 * 3600, 900);
        Apron(Check, 86400 - 200, 400);
        Apron(Check, 3 * 3600, 600);
        Board(Check);
        Plan(Check);
        Day(Check, 8.0, "morning");
        Day(Check, 23.7, "midnight");
        Night(Check);
    }

    static void Map(Action<bool, string> Check)
    {
        TransportSheet sheet = (TransportSheet)AnnexSheets.Get("transport");
        int halls = 0, canopies = 0, posts = 0, depots = 0, resting = 0; bool enter = true; string wrong = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
        {
            AnnexThing p = all[a];
            if (p.Kind == AnnexKind.CoachTerminal) { halls++; if (p.Enter != "coachhall:0") enter = false; }
            if (p.Kind == AnnexKind.CoachCanopy) canopies++;
            if (p.Kind == AnnexKind.CoachPost) posts++;
            if (p.Kind == AnnexKind.CoachDepot) depots++;
            if (p.Kind == AnnexKind.ParkedCoach) resting++;
            if (!p.Solid || p.J0 < 34) continue;
            AnnexGround g = sheet.GroundAt((int)p.CentreI, (int)p.CentreJ);
            if ((g == AnnexGround.Road || g == AnnexGround.Water) && wrong == "") wrong = " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + " on the road";
            for (int b = 0; b < all.Count; b++)
            {
                AnnexThing q = all[b];
                if (b != a && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6 && wrong == "") wrong = " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + "/" + q.Kind;
            }
        }
        Check(halls == 1 && enter && canopies == 1 && posts == CoachShow.Bays + 1 && depots == 1 && resting == 4, "coach: a terminal that leads in, its platform with " + CoachShow.Bays + " bays, a depot with resting coaches");
        Check(wrong == "", "coach: nothing solid stands in anything else or on the road" + wrong);
        bool brands = true;
        foreach (string id in CoachShow.Brand) { Brand b = Brands.Find(id); if (b == null || b.Seen == null || b.Seen == "") brands = false; }
        Check(brands && CoachShow.Brand.Length == CoachShow.Companies, "coach: four made-up companies, each searched for first");
        string stand = "";
        foreach (AnnexWalker w in sheet.Walkers)
            for (double t = 0; t < 200 && stand == ""; t += 0.5)
            {
                AnnexMover m = w.At(t);
                if (!sheet.CanStand(m.I, m.J)) stand = " " + N(m.I) + "," + N(m.J);
            }
        Check(stand == "", "coach: the walkers of the map keep to places one may stand" + stand);
    }

    static double[] Box(Coach c)
    {
        double hl = CoachShow.Long / 2, hw = 8.5 / 24.0;
        return c.Axis == 0 ? new[] { c.I - hl, c.I + hl, c.J - hw, c.J + hw } : new[] { c.I - hw, c.I + hw, c.J - hl, c.J + hl };
    }

    static bool Meet(double[] a, double[] b) { return a[0] < b[1] - 1e-6 && b[0] < a[1] - 1e-6 && a[2] < b[3] - 1e-6 && b[2] < a[3] - 1e-6; }

    static void Apron(Action<bool, string> Check, double start, int span)
    {
        TransportSheet sheet = (TransportSheet)AnnexSheets.Get("transport");
        string touch = "", jump = "", two = "", off = "", walk = "";
        Dictionary<long, Coach> last = new Dictionary<long, Coach>();
        HashSet<long> parked = new HashSet<long>(), left = new HashSet<long>();
        int walkers = 0, attendants = 0;
        List<double[]> solid = new List<double[]>();
        foreach (AnnexThing t in sheet.Things) if (t.Solid) solid.Add(new[] { t.I0, t.I1, t.J0, t.J1 });
        for (double t = start; t < start + span; t += 0.1)
        {
            long from, to; CoachShow.Range(t, out from, out to);
            List<double[]> boxes = new List<double[]>();
            int moving = 0;
            for (long n = from; n <= to; n++)
            {
                Coach c = CoachShow.At(n, t);
                if (!c.Visible) continue;
                double[] box = Box(c);
                boxes.Add(box);
                if (c.Parked) parked.Add(n); else moving++;
                if (!c.Parked && c.I > CoachShow.BayI(c.Bay) + 10) left.Add(n);
                Coach was;
                if (last.TryGetValue(n, out was) && Math.Abs(was.I - c.I) + Math.Abs(was.J - c.J) > 1.0 && jump == "") jump = " " + N(was.I) + "," + N(was.J) + " to " + N(c.I) + "," + N(c.J) + " @" + N(t);
                last[n] = c;
                foreach (double[] s in solid) if (Meet(box, s) && touch == "") touch = " a thing at " + N(s[0]) + "," + N(s[2]) + " @" + N(t);
                for (double i = box[0] + 0.05; i < box[1]; i += 0.3)
                    for (double j = box[2] + 0.05; j < box[3]; j += 0.3)
                    {
                        if (i < 0 || i >= TransportSheet.Dim) continue;
                        AnnexGround g = sheet.GroundAt((int)i, (int)j);
                        if (g != AnnexGround.Asphalt && g != AnnexGround.Road && off == "") off = " " + N(i) + "," + N(j) + " " + g + " @" + N(t);
                    }
            }
            if (moving > 1 && two == "") two = " " + moving + " @" + N(t);
            for (int a = 0; a < boxes.Count; a++)
                for (int b = a + 1; b < boxes.Count; b++)
                    if (Meet(boxes[a], boxes[b]) && touch == "") touch = " two coaches @" + N(t);
            for (long n = from; n <= to; n++)
            {
                for (int k = 0; k < CoachShow.Boarding + CoachShow.Getting; k++)
                {
                    bool boards = k < CoachShow.Boarding;
                    double i, j, di, dj, walked; bool bag;
                    if (!CoachShow.Passenger(n, boards ? k : k - CoachShow.Boarding, boards, t, out i, out j, out di, out dj, out walked, out bag)) continue;
                    walkers++;
                    foreach (double[] s in solid) if (i > s[0] && i < s[1] && j > s[2] + 0.05 && j < s[3] - 0.05 && walk == "") walk = " into a thing at " + N(i) + "," + N(j);
                    foreach (double[] s in boxes) if (i > s[0] && i < s[1] && j > s[2] && j < s[3] && walk == "") walk = " into a coach at " + N(i) + "," + N(j) + " @" + N(t);
                }
                double ai, aj;
                if (CoachShow.Attendant(n, t, out ai, out aj))
                {
                    attendants++;
                    foreach (double[] s in boxes) if (ai > s[0] && ai < s[1] && aj > s[2] && aj < s[3] && walk == "") walk = " attendant in a coach @" + N(t);
                }
            }
        }
        string name = "coach: the apron from " + (int)(start / 3600) + " h: ";
        Check(touch == "" && jump == "", name + "coaches never touch anything or jump" + touch + jump);
        Check(two == "", name + "only one coach moves at a time" + two);
        Check(off == "", name + "coaches keep to the asphalt" + off);
        Check(walk == "", name + "nobody on the platform walks into a thing or a coach" + walk);
        bool night = start == 3 * 3600;
        Check(night ? left.Count < span / (int)CoachShow.Period - 2 : left.Count >= span / (int)CoachShow.Period - 3, name + (night ? "few coaches run" : "coaches come and go") + " (" + left.Count + ")");
        Check(night || (walkers > 0 && attendants > 0 && parked.Count >= CoachShow.Bays), name + "passengers walk and the attendant tends the hold");
    }

    static void Board(Action<bool, string> Check)
    {
        int small = 0, run = 0, day = 0;
        for (long n = 0; n < 2400; n++)
        {
            double hour = n * CoachShow.Period / 3600.0;
            if (hour >= 0.5 && hour < 5.5) { small++; if (CoachShow.Runs(n)) run++; }
            else if (!CoachShow.Runs(n)) day++;
        }
        Check(day == 0 && run * 100 >= small * 20 && run * 100 <= small * 40, "coach: all coaches run by day, about a third in the small hours (" + run + " of " + small + ")");
        bool good = true; string bad = "";
        foreach (double t in new[] { 100.0, 12.0 * 3600 + 7, 86390.0, 2.0 * 3600 })
        {
            List<CoachRow> rows = CoachShow.Board(t, 5);
            if (rows.Count != 5) { good = false; bad = " " + rows.Count + " rows at " + N(t); }
            for (int k = 0; k < rows.Count; k++)
            {
                CoachRow r = rows[k];
                if (r.Departs < t || k > 0 && r.Departs <= rows[k - 1].Departs) { good = false; bad = " order at " + N(t); }
                // the coach of a row stands in its bay until then
                Coach c = CoachShow.At(r.Number, r.Departs - 0.5);
                if (r.Departs - t < 200 && (!c.Parked || c.Bay != r.Bay || c.Company != r.Company)) { good = false; bad = " not in bay " + (r.Bay + 1) + " at " + N(t); }
            }
        }
        Check(good && CoachShow.Clock(45296) == "12:34" && CoachShow.Clock(86400 + 60) == "00:01", "coach: the board lists the next departures, each coach waiting in its bay" + bad);
    }

    static void Plan(Action<bool, string> Check)
    {
        Interior r = CoachInterior.Make();
        string noWay = "", overlap = "", missing = "";
        if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
        foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        for (int a = 0; a < r.Things.Count; a++)
        {
            RoomThing p = r.Things[a];
            if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind;
            for (int b = a + 1; b < r.Things.Count; b++)
            {
                RoomThing q = r.Things[b];
                if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + "/" + q.Kind;
            }
            if (AssetInteriors.IsStructure(InteriorKind.CoachHall, p.Kind)) continue;
            if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece x) { return x.Room == InteriorKind.CoachHall && x.Kind == p.Kind; }) && missing.IndexOf(" " + p.Kind) < 0) missing += " " + p.Kind;
        }
        Check(noWay == "", "coach: one can walk to every place of the hall" + noWay);
        Check(overlap == "", "coach: nothing in the hall stands in anything else or outside" + overlap);
        Check(missing == "", "coach: every furnishing is in the catalogue" + missing);
        Check(r.SpotsOf("counter").Count == 2 * CoachShow.Companies && r.SpotsOf("bench").Count >= 20 && r.SpotsOf("teaseat").Count >= 10 && r.SpotsOf("wc").Count == 1 && r.SpotsOf("prayer").Count == 1 && r.SpotsOf("luggage").Count >= 2,
            "coach: windows for every company, benches, tea seats, left luggage, toilets and a prayer room");
    }

    static void Day(Action<bool, string> Check, double from, string when)
    {
        CoachHallLife life = new CoachHallLife(21);
        string walk = "", jump = "", stuck = "";
        int most = 0;
        Dictionary<RoomPerson, double[]> last = new Dictionary<RoomPerson, double[]>();
        Dictionary<RoomPerson, double> since = new Dictionary<RoomPerson, double>();
        const int steps = 36000;                 // an hour in tenths of a second
        for (int k = 0; k < steps; k++)
        {
            double hour = (from + k * 0.1 / 3600.0) % 24;
            life.Step(0.1, hour);
            most = Math.Max(most, life.Travellers);
            foreach (RoomPerson p in life.People)
            {
                double[] at;
                if (last.TryGetValue(p, out at) && at[2] == k - 1 && jump == "" && Math.Abs(at[0] - p.I) + Math.Abs(at[1] - p.J) > 1.0) jump = " " + p.State + " " + N(at[0]) + "," + N(at[1]) + " to " + N(p.I) + "," + N(p.J);
                last[p] = new[] { p.I, p.J, (double)k };
                if (p.Walking && walk == "" && p.Way.Count > 1 && !life.Room.Walkable(p.I, p.J)) walk = " " + p.State + " at " + N(p.I) + "," + N(p.J);
                if (p.Role != CoachHallLife.Traveller) continue;
                if (!since.ContainsKey(p)) since[p] = k * 0.1;
                else if (k * 0.1 - since[p] > 600 && stuck == "") stuck = " " + p.State + " at " + N(p.I) + "," + N(p.J);
            }
        }
        string name = "coach: the hall at " + when + ": ";
        Check(walk == "", name + "nobody walks through a thing" + walk);
        Check(jump == "", name + "nobody jumps" + jump);
        Check(stuck == "", name + "nobody stays for ever" + stuck);
        if (when != "morning") return;
        Check(life.Tickets >= 150 && life.Boarded >= 150 && life.Passed >= 40, name + "tickets are bought, coaches caught, arrivals pass through (" + life.Tickets + ", " + life.Boarded + ", " + life.Passed + ")");
        Check(life.Teas >= 25 && life.Washed >= 8 && life.Prayed >= 5 && life.Left >= 5, name + "tea, toilets, the prayer room and left luggage are used (" + life.Teas + ", " + life.Washed + ", " + life.Prayed + ", " + life.Left + ")");
        Check(most >= 15 && most <= 42, name + "busy but not crowded without end (most " + most + ")");
    }

    static void Night(Action<bool, string> Check)
    {
        CoachHallLife life = new CoachHallLife(22);
        for (int k = 0; k < 6000; k++) life.Step(0.1, 18.0 + k * 0.1 / 3600.0);
        for (int k = 0; k < 9000; k++) life.Step(0.1, 2.0 + k * 0.1 / 3600.0);
        int staff = 0;
        foreach (RoomPerson p in life.People) if (p.Role != CoachHallLife.Traveller) staff++;
        Check(life.Travellers <= 12 && staff >= 8, "coach: at night only a few travellers wait and the staff stay (" + life.Travellers + ", " + staff + ")");
    }
}
