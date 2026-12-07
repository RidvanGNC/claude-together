// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// All the places together (docs/rework/10, phase 21): every door of the city and of every map opens into a room that can be made, and so does every door inside; every room
// lives through two days without anybody getting stuck, without growing for ever, and through jumps of the clock.
static class FinalTests
{
    static string Cap(string s) { return s.Length > 220 ? s.Substring(0, 220) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Dictionary<string, int[]> rooms = Rooms(Check);
        Soak(rooms, Check);
        Jumps(rooms, Check);
        Texts(Check);
    }

    // the texts that reach Loc.T through a variable (tools/dev/missing-turkish.py only sees the ones written out): maps, their places and the animals
    static void Texts(Action<bool, string> Check)
    {
        System.Reflection.FieldInfo field = typeof(Loc).GetField("Turkish", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Dictionary<string, string> turkish = (Dictionary<string, string>)field.GetValue(null);
        List<string> texts = new List<string>();
        foreach (AnnexSheet sheet in AnnexSheets.All)
        {
            texts.Add(sheet.Title); texts.Add(sheet.Blurb);
            for (int k = 0; k < sheet.PlaceCount; k++) texts.Add(sheet.PlaceName(k));
        }
        foreach (AnimalKind kind in Enum.GetValues(typeof(AnimalKind))) texts.Add(AnimalSpec.Of(kind).Name);
        string missing = "";
        foreach (string text in texts)
        {
            bool brand = false;                                                   // the made-up companies keep their names
            foreach (Brand b in Brands.All) if (string.Equals(b.Name, text, StringComparison.OrdinalIgnoreCase)) brand = true;
            if (!brand && !turkish.ContainsKey(text) && missing.IndexOf("[" + text + "]", StringComparison.Ordinal) < 0) missing += " [" + text + "]";
        }
        Check(missing == "", "final: the names of the maps, their places and the animals have a Turkish word (" + texts.Count + ")" + missing);
    }

    static void Take(Dictionary<string, int[]> rooms, InteriorKind kind, int variant)
    {
        rooms[kind + ":" + variant] = new[] { (int)kind, variant };
    }

    // every room that can be come into: from the city, from a map, and through the doors of other rooms
    static Dictionary<string, int[]> Rooms(Action<bool, string> Check)
    {
        Dictionary<string, int[]> rooms = new Dictionary<string, int[]>();
        string bad = ""; int mapDoors = 0, cityDoors = 0, innerDoors = 0;
        foreach (AnnexSheet sheet in AnnexSheets.All)
            foreach (AnnexThing t in sheet.Things)
            {
                if (t.Enter == null) continue;
                string[] parts = t.Enter.Split(':');
                int variant = 0;
                if (parts.Length != 2 || !int.TryParse(parts[1], out variant)) { bad += " " + sheet.Id + ":" + t.Enter; continue; }
                try { Take(rooms, (InteriorKind)Enum.Parse(typeof(InteriorKind), parts[0], true), variant); mapDoors++; }
                catch (ArgumentException) { bad += " " + sheet.Id + ":" + t.Enter; }
            }
        foreach (CityLot lot in City.AllLots())
            foreach (CityBuilding b in lot.Buildings)
            {
                InteriorKind kind; int variant;
                if (!CityPlaces.InsideOf(b, out kind, out variant)) continue;
                cityDoors++;
                if (kind == InteriorKind.Market) variant = variant % 6;                    // the markets differ by their number; a few stand for all
                Take(rooms, kind, variant);
            }
        // through the doors inside, as far as they lead
        Queue<int[]> todo = new Queue<int[]>(rooms.Values);
        while (todo.Count > 0)
        {
            int[] r = todo.Dequeue();
            InteriorLife life;
            try { life = RoomLives.Make((InteriorKind)r[0], r[1], 3); }
            catch (Exception e) { bad += " " + (InteriorKind)r[0] + ":" + r[1] + " " + e.GetType().Name; continue; }
            if (life.Room.Kind != (InteriorKind)r[0]) bad += " " + (InteriorKind)r[0] + ":" + r[1] + " is a " + life.Room.Kind;
            foreach (RoomPortal p in life.Room.Portals)
            {
                if (p.Street) continue;
                innerDoors++;
                string key = p.To + ":" + p.Variant;
                if (rooms.ContainsKey(key)) continue;
                Take(rooms, p.To, p.Variant);
                todo.Enqueue(rooms[key]);
            }
        }
        HashSet<int> kinds = new HashSet<int>();
        foreach (int[] r in rooms.Values) kinds.Add(r[0]);
        string missing = "";
        foreach (InteriorKind k in Enum.GetValues(typeof(InteriorKind))) if (!kinds.Contains((int)k)) missing += " " + k;
        Check(bad == "", "final: every door of the city, the maps and the rooms opens into its room (" + cityDoors + " + " + mapDoors + " + " + innerDoors + ")" + bad);
        Check(missing == "", "final: every kind of room can be come into (" + rooms.Count + " rooms)" + missing);
        return rooms;
    }

    // not every one of many alike: two markets and two flats of every block stand for all
    static bool Stands(InteriorKind kind, int variant)
    {
        if (kind == InteriorKind.Market) return variant <= 1;
        if (kind == InteriorKind.Home) return variant % 100 <= 1;
        return true;
    }

    sealed class Seen
    {
        public double I, J, Still, Leaving;
    }

    // every room (a building of several floors once, with everybody on all of them), a second a step. By default through the busy turns of a day (opening, noon, closing, night);
    // with the variable CT_SOAK set through a whole day and the first hours of the next (about five minutes)
    static void Soak(Dictionary<string, int[]> rooms, Action<bool, string> Check)
    {
        bool full = Environment.GetEnvironmentVariable("CT_SOAK") != null;
        double[][] windows = full ? new[] { new[] { 0.0, 28.0 } } : new[] { new[] { 7.5, 9.5 }, new[] { 12.0, 13.0 }, new[] { 17.5, 19.0 }, new[] { 23.5, 25.0 } };
        string stuck = "", grows = "", threw = "";
        int most = 0, steps = 0;
        foreach (KeyValuePair<string, int[]> each in rooms)
        {
            InteriorKind kind = (InteriorKind)each.Value[0];
            int variant = each.Value[1];
            if (!Stands(kind, variant) || kind == InteriorKind.Changing) continue;                       // the changing rooms live with the sports hall
            if (variant > 0 && (kind == InteriorKind.Mall || kind == InteriorKind.Hospital || kind == InteriorKind.Station)) continue;
            try
            {
                List<InteriorLife> floors = new List<InteriorLife>();
                InteriorLife life;
                if (kind == InteriorKind.Mall) { MallBuilding b = new MallBuilding(17); foreach (InteriorLife f in b.Floors) floors.Add(f); life = floors[0]; }
                else if (kind == InteriorKind.Hospital) { HospitalBuilding b = new HospitalBuilding(17); foreach (InteriorLife f in b.Floors) floors.Add(f); life = floors[0]; }
                else if (kind == InteriorKind.Station) { StationBuilding b = new StationBuilding(17); foreach (InteriorLife f in b.Floors) floors.Add(f); life = floors[0]; }
                else { life = RoomLives.Make(kind, variant, 17); floors.Add(life); GymLife gym = life as GymLife; if (gym != null) foreach (InteriorLife f in gym.Rooms) floors.Add(f); }
                Dictionary<RoomPerson, Seen> seen = new Dictionary<RoomPerson, Seen>();
                int early = -1, again = -1, top = 0;
                foreach (double[] window in windows)
                {
                    seen.Clear();
                    for (double t = window[0] * 3600; t < window[1] * 3600; t += 1)
                    {
                        life.Step(1, (t / 3600.0) % 24);
                        steps++;
                        if (steps % 10 != 0) continue;                                       // looked at every ten seconds
                        int here = 0;
                        foreach (InteriorLife floor in floors)
                        {
                            here += floor.People.Count;
                            foreach (RoomPerson p in floor.People)
                            {
                                Seen s;
                                if (!seen.TryGetValue(p, out s)) { s = new Seen(); s.I = p.I; s.J = p.J; seen[p] = s; continue; }
                                bool moved = Math.Abs(p.I - s.I) + Math.Abs(p.J - s.J) > 0.05;
                                s.Still = p.Way.Count > 0 && !moved ? s.Still + 10 : 0;
                                s.Leaving = p.Leaving ? s.Leaving + 10 : 0;
                                s.I = p.I; s.J = p.J;
                                if ((s.Still >= 120 || s.Leaving >= 240) && !stuck.Contains(each.Key)) stuck += " " + each.Key + (s.Still >= 120 ? " stands on its way" : " never gets out") + " (role " + p.Role + ")";
                            }
                        }
                        top = Math.Max(top, here);
                        if (full && early < 0 && t >= 3 * 3600) early = here;
                        if (full && again < 0 && t >= 27 * 3600) again = here;
                    }
                }
                most = Math.Max(most, top);
                if (top > 200 || (full && again > early + 6)) grows += " " + each.Key + " " + early + "->" + again + " (" + top + " at most)";
            }
            catch (Exception e) { threw += " " + each.Key + " " + e.GetType().Name + " " + e.Message; }
        }
        string how = full ? " (a whole day)" : "";
        Check(threw == "", "final: the busy turns of the day in every room without an error" + how + threw);
        Check(stuck == "", "final: nobody stands on their way or fails to get out" + how + stuck);
        Check(grows == "", "final: no room fills up for ever (" + most + " people at most in a building)" + how + grows);
    }

    // the clock of a room that is looked at again may have moved by hours, in either direction
    static void Jumps(Dictionary<string, int[]> rooms, Action<bool, string> Check)
    {
        string threw = "";
        double[] hours = { 12, 23.9, 0.05, 7.9, 18.1, 3, 12.5, 8.6, 21 };
        foreach (KeyValuePair<string, int[]> each in rooms)
        {
            InteriorKind kind = (InteriorKind)each.Value[0];
            if (!Stands(kind, each.Value[1])) continue;
            try
            {
                InteriorLife life = RoomLives.Make(kind, each.Value[1], 29);
                foreach (double h in hours)
                {
                    life.WarmUp(30, h);
                    life.Step(5, h);                                                          // a long step, as after the window was minimised
                }
                if (life.People.Count > 150) threw += " " + each.Key + " has " + life.People.Count;
            }
            catch (Exception e) { threw += " " + each.Key + " " + e.GetType().Name + " " + e.Message; }
        }
        Check(threw == "", "final: the clock may jump" + threw);
    }
}
