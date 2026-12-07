// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The maps of the new places (the list of them), the plan of a building (outside and inside from one data) and the made-up brands.
static class SheetTests
{
    public static void Run(Action<bool, string> Check)
    {
        Sheets(Check);
        Plans(Check);
        BrandNames(Check);
    }

    static void Sheets(Action<bool, string> Check)
    {
        IList<AnnexSheet> all = AnnexSheets.All;
        List<string> ids = new List<string>();
        bool sound = all.Count >= 2, centres = true, around = true, roads = true;
        foreach (AnnexSheet s in all)
        {
            if (ids.Contains(s.Id) || s.Id == "" || s.Title == "" || s.Size < 40 || s.Size > 160 || s.PlaceCount < 1) sound = false;
            ids.Add(s.Id);
            for (int k = 0; k < s.PlaceCount; k++)
            {
                double i, j, h;
                s.PlaceCentre(k, out i, out j, out h);
                if (!s.Inside(i, j) || h <= 0 || s.PlaceName(k) == "") centres = false;
            }
            for (int a = -s.Margin; a < s.Size + s.Margin; a++)                // the roads go on beyond the map and the map is bounded by grass, or by water beyond a shore
                for (int b = -s.Margin; b < s.Size + s.Margin; b++)
                {
                    AnnexGround g = s.GroundAt(a, b);
                    if (s.OnRoad(a + 0.5, b + 0.5) && g != AnnexGround.Road) roads = false;
                    if (!s.Inside(a + 0.5, b + 0.5) && !s.OnRoad(a + 0.5, b + 0.5) && !s.LaneBeyond(a, b) && g != (b + 0.5 >= s.ShoreJ ? AnnexGround.Water : AnnexGround.Grass)) around = false;
                }
            foreach (AnnexThing t in s.Things)
                if (t.I1 <= t.I0 || t.J1 <= t.J0 || t.I0 < 0 || t.J0 < 0 || t.I1 > s.Size || t.J1 > s.Size) sound = false;
        }
        Check(sound, "sheets: every map has its own id, a name, a size of 40 to 160 tiles, a place with a sign and nothing off the map");
        Check(centres && roads && around, "sheets: the signs stand inside their map, the roads cross and go on, and beyond the map there is only grass (water beyond a shore) and the drives that leave it");
        Check(AnnexSheets.Get("living").Id == "living" && AnnexSheets.Get("nowhere").Id == all[0].Id && AnnexSheets.Get("main").PlaceCount == 4, "sheets: a map is found by its id, and an unknown id gives the first");
    }

    static string Bad(BuildingPlan p) { return p.Validate(); }

    static void Plans(Action<bool, string> Check)
    {
        BuildingPlan block = BuildingPlan.Block(6);
        Check(Bad(block) == "", "plan: the block of flats is sound: " + Bad(block));
        Check(block.Floors == 6 && block.RoomsOn(2).Count == 12 && block.Doors.Count > 0, "plan: six floors with two flats, a stair and a lift on each");

        // every window one sees in a face is the window of a room that has that wall: the room behind it is where the window says
        bool behind = true, facing = true;
        foreach (PlanWindow w in block.Windows)
        {
            PlanRoom r = block.Rooms[w.Room];
            double wall = w.Face == PlanFace.PlusI ? r.I1 : w.Face == PlanFace.MinusI ? r.I0 : w.Face == PlanFace.PlusJ ? r.J1 : r.J0;
            double want = w.Face == PlanFace.PlusI ? block.Width : w.Face == PlanFace.PlusJ ? block.Depth : 0;
            if (Math.Abs(wall - want) > 1e-6) behind = false;
        }
        for (int f = 0; f < block.Floors; f++)
        {
            int front = block.Facade(PlanFace.PlusJ, f).Count, back = block.Facade(PlanFace.MinusJ, f).Count;
            if (front != block.Facade(PlanFace.PlusJ, 0).Count || back != block.Facade(PlanFace.MinusJ, 0).Count) facing = false;       // the floors of a block are alike
        }
        Check(behind && facing, "plan: every window stands in the outer wall of its own room, and the floors of the front and the back are alike");
        List<PlanWindow> face = block.Facade(PlanFace.PlusJ, 0);
        bool sorted = true;
        for (int k = 1; k < face.Count; k++) if (face[k].Pos < face[k - 1].Pos) sorted = false;
        Check(face.Count >= 6 && sorted, "plan: a face lists its windows in order along the wall");
        bool flats = true;
        for (int f = 0; f < block.Floors; f++)
            for (int k = 0; k < block.Rooms.Count; k++)
            {
                PlanRoom r = block.Rooms[k];
                if (r.Floor == f && r.Needs && block.WindowsOf(k).Count == 0) flats = false;
            }
        Check(flats, "plan: no living room, kitchen or bedroom is without a window");

        // the rules do refuse what is wrong
        BuildingPlan a = BuildingPlan.Block(2); a.Windows[0].Pos = 0.1;
        Check(Bad(a) != "", "plan: a window that runs past the wall of its room is refused");
        BuildingPlan b = BuildingPlan.Block(2); b.AddRoom(0, PlanRoomKind.Living, "Extra", 0, 4, 2, 6, 9);
        Check(Bad(b) != "", "plan: rooms that overlap are refused");
        BuildingPlan c = BuildingPlan.Block(2); c.Windows.RemoveAll(delegate(PlanWindow w) { return w.Room == 2 && w.Floor == 0; });
        Check(Bad(c) != "", "plan: a bedroom without a window is refused");
        BuildingPlan d = BuildingPlan.Block(2); d.AddDoor(0, 2, 3, 1, PlanFace.PlusJ); d.AddDoor(0, 0, 0, 1, PlanFace.PlusJ);
        Check(Bad(d) != "", "plan: a door between rooms that do not touch is refused");
        BuildingPlan e = BuildingPlan.Block(2); e.Rooms[0].I1 = 40;
        Check(Bad(e) != "", "plan: a room outside the building is refused");
        BuildingPlan f2 = BuildingPlan.Block(2); f2.AddWindow(0, 1, PlanFace.PlusI, 1, 1, false);
        Check(Bad(f2) != "", "plan: a window in a wall that is not an outer wall of its room is refused");
    }

    static void BrandNames(Action<bool, string> Check)
    {
        List<string> ids = new List<string>(), names = new List<string>();
        bool ok = Brands.All.Count >= 10, seen = true, colours = true;
        foreach (Brand b in Brands.All)
        {
            if (b.Id == "" || b.Name == "" || ids.Contains(b.Id) || names.Contains(b.Name.ToLowerInvariant())) ok = false;
            ids.Add(b.Id); names.Add(b.Name.ToLowerInvariant());
            if (b.Seen.IndexOf("searched") < 0) seen = false;
            if (b.Main == b.Accent) colours = false;
        }
        Check(ok, "brands: the made-up brands have their own ids and names");
        Check(seen, "brands: every name was searched on the web before it came in, and the note says so");
        Check(colours, "brands: each brand has two colours that differ");
        Check(Brands.Pick(BrandSector.Fuel, 5) == Brands.Pick(BrandSector.Fuel, 5) && Brands.Of(BrandSector.Fuel).Count >= 2 && Brands.Find("kalyra") != null && Brands.Find("none") == null, "brands: a number always gives the same brand of a sector");
    }
}
