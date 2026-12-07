// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the asset registry and its validator: no drawing, no window.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using ClaudeTogether;

static class AssetTests
{
    static string Temp() { string d = Path.Combine(Path.GetTempPath(), "ct-assets-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); return d; }

    static string Json(AssetRegistry r)
    {
        List<object> l = new List<object>();
        foreach (AssetDef d in r.All(true)) { Dictionary<string, object> x = d.ToDict(); x["disabled"] = d.Disabled; x["legacy"] = d.Legacy; x["builtin"] = d.Builtin; l.Add(x); }
        foreach (AssetCategory c in r.Categories) l.Add(c.Id + "|" + c.Name + "|" + c.NameTr);
        return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(l);
    }

    static string Diff(AssetRegistry a, AssetRegistry b)
    {
        foreach (AssetDef d in a.All(true))
        {
            AssetDef e = b.Get(d.Id);
            if (e == null) return d.Id + " is missing after the restart";
            string x = new JavaScriptSerializer().Serialize(d.ToDict()), y = new JavaScriptSerializer().Serialize(e.ToDict());
            if (x != y || d.Disabled != e.Disabled || d.Legacy != e.Legacy) { int k = 0; while (k < x.Length && k < y.Length && x[k] == y[k]) k++; return d.Id + " differs at " + k + ": [" + x.Substring(Math.Max(0, k - 20), Math.Min(60, x.Length - Math.Max(0, k - 20))) + "] vs [" + y.Substring(Math.Max(0, k - 20), Math.Min(60, y.Length - Math.Max(0, k - 20))) + "] legacy " + d.Legacy + "/" + e.Legacy + " disabled " + d.Disabled + "/" + e.Disabled; }
        }
        return "only the categories or the count differ";
    }

    static AssetDef Good(string id)
    {
        AssetDef d = new AssetDef();
        d.Id = id; d.Name = "Test thing"; d.Category = "decor/street"; d.ItemKind = "Prop"; d.Source = AssetSource.Recipe; d.Recipe = "legacy.prop.0";
        d.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = "front" }); d.Views.Add(new AssetView { Dir = ViewDir.PlusJ, Ref = "side" });
        return d;
    }

    static byte[] Png(int w, int h)
    {
        byte[] b = new byte[40];
        byte[] sig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        Array.Copy(sig, b, 8);
        b[11] = 13; b[12] = (byte)'I'; b[13] = (byte)'H'; b[14] = (byte)'D'; b[15] = (byte)'R';
        b[16] = (byte)(w >> 24); b[17] = (byte)(w >> 16); b[18] = (byte)(w >> 8); b[19] = (byte)w;
        b[20] = (byte)(h >> 24); b[21] = (byte)(h >> 16); b[22] = (byte)(h >> 8); b[23] = (byte)h;
        return b;
    }

    static bool Has(List<AssetIssue> l, string code) { return l.Any(delegate(AssetIssue i) { return i.Code == code && i.Error; }); }

    // the catalogue of what stands in the rooms: in step with the room plans, and closed to changes
    static void Rooms(Action<bool, string> Check, AssetRegistry r, string dir)
    {
        string unlisted = "", empty = "";
        foreach (InteriorKind kind in (InteriorKind[])Enum.GetValues(typeof(InteriorKind)))
            for (int floor = 0; floor < AssetInteriors.Floors(kind); floor++)
                foreach (RoomThing t in AssetInteriors.Plan(kind, floor).Things)
                {
                    InteriorKind room = kind; int n = t.Kind;
                    if (AssetInteriors.IsStructure(room, n)) continue;
                    if (!AssetInteriors.Pieces.Any(delegate(InteriorPiece p) { return p.Room == room && (p.Kind == n || p.With.Contains(n)); }) && !unlisted.Contains(" " + room + n + " ")) unlisted += " " + room + n + " ";
                }
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (r.ByLegacy(AssetInteriors.Table(p.Room), p.Kind) == null) empty += " " + p.Room + "." + p.Slug;
        List<AssetDef> rooms = r.InCategory("interior", true);
        Check(unlisted == "" && empty == "" && rooms.Count == AssetInteriors.Pieces.Count && rooms.Count > 100 && rooms.All(delegate(AssetDef d) { return d.InCode && d.Builtin && AssetInteriors.Of(d) != null && r.Category(d.Category) != null; }),
            "assets: every piece of furnishing of every room is in the catalogue (" + rooms.Count + " entries), and every entry stands in a room (unlisted:" + unlisted + "; not found:" + empty + ")");
        AssetDef seat = r.Get("interior.bank.waiting-seat"), minbar = r.Get("interior.mosque.minbar"), hoop = r.Get("interior.gym.hoop"), till = r.Get("interior.market.till");
        Check(seat != null && minbar != null && hoop != null && till != null && Math.Abs(seat.Footprint.HalfJ - 0.25) < 0.001 && seat.Footprint.Height == 13 && minbar.Footprint.Height == 66 && hoop.Footprint.HalfJ >= 0.69 && r.Get("interior.gates.seat").Footprint.HalfI < 0.4 && r.Get("interior.library.chair").Footprint.HalfI < 0.3 && Math.Abs(till.Footprint.HalfI - 0.4) < 0.001 && r.InCategory("interior/airport", true).Count > 25,
            "assets: the sizes in the catalogue are those of the room plans (a seat with its back, the whole minbar, the hoop with its board)");
        AssetDef changed = seat.Clone();
        changed.Footprint.Height = 20;
        changed.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = "front" }); changed.Views.Add(new AssetView { Dir = ViewDir.PlusJ, Ref = "side" });
        List<AssetIssue> iss; string why;
        AssetEditSession s = new AssetEditSession(r); s.Begin(seat.Id); s.Set("height", "20");
        bool closed = !r.Update(changed, out iss) && Has(iss, "asset.incode") && !r.Delete(seat.Id, out why) && why.Length > 0 && !s.CanSave && Has(s.Issues, "asset.incode");
        Check(closed && r.Get(seat.Id).Footprint.Height == 13 && !r.Get(seat.Id).Disabled && !File.Exists(Path.Combine(dir, "city.json")),
            "assets: an entry of the catalogue can neither be saved nor switched off (the rooms do not read the registry)");
        s.BeginCopy(seat.Id, "user.room.seat");
        Check(!s.Draft.InCode && s.Draft.LegacyTable == "" && !Has(s.Issues, "asset.incode"), "assets: a copy of a catalogue entry is an ordinary asset of the user");
    }

    public static void Run(Action<bool, string> Check)
    {
        string dir = Temp();
        try
        {
            AssetRegistry r = new AssetRegistry(dir);
            Rooms(Check, r, dir);
            List<AssetDef> all = r.All(true);
            // the built-in assets: every numbered kind of the painters has one, ids and recipes are unique, categories exist, kinds parse
            HashSet<string> ids = new HashSet<string>(), recipes = new HashSet<string>(), legacy = new HashSet<string>();
            bool builtinOk = all.Count > 100;
            foreach (AssetDef d in all)
            {
                ItemKind k;
                if (!ids.Add(d.Id) || !recipes.Add(d.Recipe) || !legacy.Add(d.LegacyTable + ":" + d.LegacyKind)) builtinOk = false;
                if (r.Category(d.Category) == null || d.Category.IndexOf('/') < 0) builtinOk = false;
                if (d.ItemKind.Length > 0 && !Enum.TryParse<ItemKind>(d.ItemKind, false, out k)) builtinOk = false;
                if (!d.Builtin || !d.Legacy) builtinOk = false;
                if (AssetValidator.HasError(r.Validate(d))) builtinOk = false;                              // a legacy asset has only warnings
            }
            Check(builtinOk, "assets: the " + all.Count + " built-in assets have unique ids, recipes and kinds, existing categories, and break no error rule (they are legacy: only the views are missing)");
            int open = all.Count(delegate(AssetDef d) { return !d.InCode; });                                    // the catalogue of the rooms is not a thing to do
            Check(r.Incomplete().Count == open && open > 100 && r.LoadIssues.Count == 0, "assets: all built-in assets of the city are listed as incomplete (no views yet) and nothing failed to load");

            // everything the city generator puts on the map has an asset
            bool coverage = true; string missing = "";
            foreach (int seed in new[] { 0, 3, 7, 21 })
            {
                CityMap.Use(seed);
                for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                    for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                    {
                        CityLot lot = City.Lot(bi, bj);
                        foreach (CityProp p in lot.Props) if (p.Kind != 48 && r.ByLegacy("prop", p.Kind) == null) { coverage = false; missing += " prop" + p.Kind; }
                        foreach (CityTree t in lot.Trees) if (r.ByLegacy("tree", t.Kind) == null) { coverage = false; missing += " tree" + t.Kind; }
                        foreach (CityBuilding b in lot.Buildings) if (r.ByLegacy("building", b.Kind) == null) { coverage = false; missing += " building" + b.Kind; }
                    }
            }
            CityMap.Use(0);
            for (int k = 0; k < 13; k++) if (r.Car(k) == null) { coverage = false; missing += " car" + k; }
            for (int k = 0; k < 19; k++) if (r.ByLegacy("ground", k) == null) { coverage = false; missing += " ground" + k; }
            Check(coverage, "assets: every prop, tree, building, car and ground kind that the city makes has an asset (" + missing.Trim() + ")");
            AssetDef fenceAsset = r.Prop(35);
            Check(fenceAsset != null && fenceAsset.Variants == 2 && fenceAsset.FootprintOf(0).HalfI > fenceAsset.FootprintOf(0).HalfJ && fenceAsset.FootprintOf(1).HalfJ > fenceAsset.FootprintOf(1).HalfI && r.Prop(1).ItemKind == "LightPole" && r.Prop(7).ItemKind == "Sign",
                "assets: the site fence has two footprints (along i and along j), the lamp is a light pole and the stop sign a sign");

            // the rules of the validator
            AssetContext ctx = new AssetContext(); ctx.HasCategory = delegate(string c) { return r.Category(c) != null; }; ctx.RecipeKnown = delegate(string x) { return x.StartsWith("legacy."); }; ctx.PngExists = delegate(string f) { return f == "there.png"; };
            Func<Action<AssetDef>, List<AssetIssue>> bad = delegate(Action<AssetDef> mod) { AssetDef d = Good("test.thing.one"); mod(d); return AssetValidator.Check(d, ctx); };
            Check(!AssetValidator.HasError(AssetValidator.Check(Good("test.thing.one"), ctx)), "validator: a complete asset passes");
            Check(Has(bad(delegate(AssetDef d) { d.Id = "Bad Id"; }), "id.format") && Has(bad(delegate(AssetDef d) { d.Id = "x"; }), "id.format") && Has(bad(delegate(AssetDef d) { d.Id = new string('a', 70) + ".b"; }), "id.format"), "validator: ids are lowercase words joined by dots");
            Check(Has(bad(delegate(AssetDef d) { d.Name = " "; }), "name.empty") && Has(bad(delegate(AssetDef d) { d.Category = "nothing/here"; }), "category.unknown") && Has(bad(delegate(AssetDef d) { d.Category = "decor"; }), "category.unknown"), "validator: a name, and a sub-group that exists, are required");
            Check(Has(bad(delegate(AssetDef d) { d.ItemKind = "Spaceship"; }), "kind.unknown") && Has(bad(delegate(AssetDef d) { d.ItemKind = ""; }), "kind.missing") && !Has(bad(delegate(AssetDef d) { d.ItemKind = ""; d.Category = "ground/natural"; }), "kind.missing"), "validator: the kind of thing must exist (ground and road assets need none)");
            Check(Has(bad(delegate(AssetDef d) { d.Recipe = "nobody.knows"; }), "source.recipe"), "validator: a recipe must be a known one");
            Check(Has(bad(delegate(AssetDef d) { d.Views.RemoveAll(delegate(AssetView v) { return v.Dir == ViewDir.PlusJ; }); }), "views.required") && Has(bad(delegate(AssetDef d) { d.Views.Clear(); }), "views.required"), "validator: the two views the camera sees (+i and +j) are required");
            Check(Has(bad(delegate(AssetDef d) { d.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = "again" }); }), "views.duplicate") && Has(bad(delegate(AssetDef d) { d.Views[1].Ref = ""; }), "views.ref"), "validator: a view is given once and has a picture");
            Check(Has(bad(delegate(AssetDef d) { d.Views[1].MirrorOf = (int)ViewDir.PlusI; }), "views.symmetric") && !AssetValidator.HasError(bad(delegate(AssetDef d) { d.Symmetric = true; d.Views[1].MirrorOf = (int)ViewDir.PlusI; d.Views[1].Ref = ""; })) && Has(bad(delegate(AssetDef d) { d.Symmetric = true; d.Views[0].MirrorOf = (int)ViewDir.PlusJ; d.Views[1].MirrorOf = (int)ViewDir.PlusI; }), "views.mirror"), "validator: a mirror view needs a symmetric asset, and only one of the two views may be the mirror");
            Check(Has(bad(delegate(AssetDef d) { d.Source = AssetSource.Png; d.Views[0].Ref = "../x.png"; d.Views[1].Ref = "there.png"; }), "view.file") && Has(bad(delegate(AssetDef d) { d.Source = AssetSource.Png; d.Views[0].Ref = "gone.png"; d.Views[1].Ref = "there.png"; }), "view.missing") && !AssetValidator.HasError(bad(delegate(AssetDef d) { d.Source = AssetSource.Png; d.Recipe = ""; d.Views[0].Ref = "there.png"; d.Views[1].Ref = "there.png"; })), "validator: PNG views are simple file names of files that exist");
            Check(Has(bad(delegate(AssetDef d) { d.Footprint.HalfI = 0; }), "footprint.range") && Has(bad(delegate(AssetDef d) { d.Footprint.HalfJ = 7; }), "footprint.range") && Has(bad(delegate(AssetDef d) { d.Footprint.Height = 401; }), "footprint.height") && Has(bad(delegate(AssetDef d) { d.Footprint.OffsetI = 7; }), "footprint.offset") && Has(bad(delegate(AssetDef d) { d.Footprint.HalfI = double.NaN; }), "footprint.range"), "validator: the footprint stays inside its ranges (NaN included)");
            Check(Has(bad(delegate(AssetDef d) { d.Variants = 0; }), "variants.range") && Has(bad(delegate(AssetDef d) { d.Variants = 65; }), "variants.range") && Has(bad(delegate(AssetDef d) { d.Variants = 2; d.VariantFootprints.Add(new AssetFootprint()); }), "footprint.variants"), "validator: the variants and their footprints agree");
            Check(Has(bad(delegate(AssetDef d) { d.Tags.Add("Big One"); }), "tags.format") && Has(bad(delegate(AssetDef d) { for (int k = 0; k < 13; k++) d.Tags.Add("t" + k); }), "tags.count") && Has(bad(delegate(AssetDef d) { d.Params["1bad"] = "x"; }), "params.key") && Has(bad(delegate(AssetDef d) { d.Params["ok"] = new string('x', 201); }), "params.value"), "validator: tags and parameters have a simple form");
            Check(Has(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight { CoreRadius = 30, OuterRadius = 10 }); }), "light.radius") && Has(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight { Steps = 17 }); }), "light.steps") && Has(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight { ConeAngle = 0 }); }), "light.cone") && Has(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight { Flicker = 2 }); }), "light.flicker") && Has(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight { Color = -1 }); }), "light.color") && !AssetValidator.HasError(bad(delegate(AssetDef d) { d.Lights.Add(new AssetLight()); })), "validator: a light stays inside its ranges");
            AssetDef leg = Good("test.thing.one"); leg.Legacy = true; leg.Views.Clear();
            List<AssetIssue> legIssues = AssetValidator.Check(leg, ctx);
            Check(!AssetValidator.HasError(legIssues) && legIssues.Any(delegate(AssetIssue i) { return i.Code == "views.required" && !i.Error; }), "validator: a legacy asset without views only gets a warning");

            // legacy built-in assets: they cannot be saved again without their two views; with them they are saved, kept, and survive a restart
            AssetDef lamp = r.Get("prop.street.lamp").Clone();
            List<AssetIssue> iss;
            lamp.Footprint.Height = 50;
            bool refused = !r.Update(lamp, out iss) && Has(iss, "views.required") && r.Get("prop.street.lamp").Footprint.Height == 48 && !File.Exists(Path.Combine(dir, "city.json"));
            lamp.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = "front" }); lamp.Views.Add(new AssetView { Dir = ViewDir.PlusJ, Ref = "side" });
            bool saved = r.Update(lamp, out iss);
            AssetRegistry r2 = new AssetRegistry(dir);
            Check(refused && saved && !r.Get("prop.street.lamp").Legacy && r.IsModified("prop.street.lamp") && r.Prop(1).Footprint.Height == 50 && r2.Get("prop.street.lamp").Footprint.Height == 50 && !r2.Get("prop.street.lamp").Legacy && r2.Incomplete().Count == open - 1,
                "assets: a legacy asset is refused until it has its two views, then saved, and it is the same after a restart");
            Check(r.Restore("prop.street.lamp") && r.Get("prop.street.lamp").Legacy && r.Prop(1).Footprint.Height == 48 && !r.IsModified("prop.street.lamp"), "assets: restoring a built-in asset brings back the original");

            // the user's assets: add (with PNG pictures), search, delete, and the id cannot be taken twice
            string pngA = Path.Combine(dir, "a.png"), pngB = Path.Combine(dir, "b.png");
            File.WriteAllBytes(pngA, Png(64, 80)); File.WriteAllBytes(pngB, Png(64, 80));
            string f1, f2, why;
            bool imp1 = r.ImportPng(pngA, "user.shop.kiosk", ViewDir.PlusI, out f1, out why), imp2 = r.ImportPng(pngB, "user.shop.kiosk", ViewDir.PlusJ, out f2, out why);
            AssetDef kiosk = new AssetDef(); kiosk.Id = "user.shop.kiosk"; kiosk.Name = "My kiosk"; kiosk.Category = "building/commercial"; kiosk.ItemKind = "Building"; kiosk.Source = AssetSource.Png;
            kiosk.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = f1 }); kiosk.Views.Add(new AssetView { Dir = ViewDir.PlusJ, Ref = f2 });
            kiosk.Tags.Add("zzown");
            Check(imp1 && imp2 && r.Add(kiosk, out iss) && r.Get("user.shop.kiosk") != null && !r.Get("user.shop.kiosk").Builtin && !r.Add(kiosk, out iss) && Has(iss, "id.duplicate"), "assets: a user asset with PNG pictures is added, and the same id twice is refused");
            string f3;
            File.WriteAllBytes(Path.Combine(dir, "small.png"), Png(4, 4)); File.WriteAllBytes(Path.Combine(dir, "text.png"), new byte[] { 1, 2, 3 });
            Check(!r.ImportPng(Path.Combine(dir, "small.png"), "x.y", ViewDir.PlusI, out f3, out why) && !r.ImportPng(Path.Combine(dir, "text.png"), "x.y", ViewDir.PlusI, out f3, out why) && !r.ImportPng(Path.Combine(dir, "nothing.png"), "x.y", ViewDir.PlusI, out f3, out why), "assets: pictures that are too small, not PNG, or missing are refused");
            AssetRegistry r3 = new AssetRegistry(dir);
            Check(r3.Get("user.shop.kiosk") != null && r3.Search("kiosk").Count >= 2 && r3.Search("zzown").Count == 1 && r3.InCategory("building", false).Count > 20 && r3.InCategory("building/commercial", false).Any(delegate(AssetDef d) { return d.Id == "user.shop.kiosk"; }), "assets: the user's asset is there after a restart, and search and category lists find it");
            bool inUseBlocks; r.InUse = delegate(string id) { return id == "user.shop.kiosk"; };
            inUseBlocks = !r.Delete("user.shop.kiosk", out why) && r.Get("user.shop.kiosk") != null;
            r.InUse = null;
            bool del = r.Delete("user.shop.kiosk", out why) && r.Get("user.shop.kiosk") == null && !File.Exists(Path.Combine(r.UserFolder, f1));
            Check(inUseBlocks && del && new AssetRegistry(dir).Get("user.shop.kiosk") == null, "assets: an asset that is still used cannot be deleted; otherwise it is deleted with its pictures");
            Check(r.Delete("prop.street.bench", out why) && r.Get("prop.street.bench").Disabled && !r.All(false).Any(delegate(AssetDef d) { return d.Id == "prop.street.bench"; }) && new AssetRegistry(dir).Get("prop.street.bench").Disabled && r.Restore("prop.street.bench") && !r.Get("prop.street.bench").Disabled, "assets: deleting a built-in asset switches it off (it stays after a restart) and it can be restored");

            // categories
            bool cat = r.AddCategory("decor/signage", "Signage", "Tabela", out why) && !r.AddCategory("decor/signage", "Again", "", out why) && !r.AddCategory("Bad Id", "x", "", out why) && !r.AddCategory("nothing/sub", "x", "", out why) && !r.AddCategory("decor/x/y", "x", "", out why) && !r.AddCategory("decor/empty", "", "", out why);
            Check(cat && new AssetRegistry(dir).Category("decor/signage") != null && !r.DeleteCategory("decor/street", out why) && !r.DeleteCategory("decor", out why) && r.DeleteCategory("decor/signage", out why) && new AssetRegistry(dir).Category("decor/signage") == null, "assets: categories can be added (two levels, a name), built-in ones and non-empty ones cannot be deleted");
            AssetDef inNew = Good("test.new.cat"); inNew.Category = "decor/signage";
            r.AddCategory("decor/signage", "Signage", "", out why);
            Check(r.Add(inNew, out iss) && !r.DeleteCategory("decor/signage", out why) && r.Delete("test.new.cat", out why) && r.DeleteCategory("decor/signage", out why), "assets: a category with an asset in it cannot be deleted until the asset is gone");

            // damaged files: the registry still starts, with the built-in assets, and tells what it skipped
            string good = File.ReadAllText(Path.Combine(dir, "city.json"));
            File.WriteAllText(Path.Combine(dir, "city.json"), "{ this is not json");
            AssetRegistry bro = new AssetRegistry(dir);
            bool brokenOk = bro.All(true).Count == all.Count && bro.LoadIssues.Count > 0;
            File.WriteAllText(Path.Combine(dir, "city.json"), "{\"version\":1,\"assets\":[{\"id\":\"BAD ID\",\"name\":\"x\"},{\"id\":\"user.ok.one\",\"name\":\"Fine\",\"category\":\"decor/street\",\"itemKind\":\"Prop\",\"source\":\"Recipe\",\"recipe\":\"legacy.prop.0\",\"views\":[{\"dir\":\"PlusI\",\"ref\":\"a\",\"mirrorOf\":-1},{\"dir\":\"PlusJ\",\"ref\":\"b\",\"mirrorOf\":-1}]}],\"categories\":[{\"id\":\"BAD\",\"name\":\"x\"}],\"disabled\":[\"nothing.here\"]}");
            AssetRegistry part = new AssetRegistry(dir);
            Check(brokenOk && part.Get("user.ok.one") != null && part.Get("BAD ID") == null && part.LoadIssues.Count >= 2 && part.Category("BAD") == null, "assets: a damaged assets file does not stop the start; good entries are kept, bad ones skipped and reported");
            File.WriteAllText(Path.Combine(dir, "city.json"), good);

            // random changes: whatever is done, every saved asset meets the rules (a legacy one only lacks views), and a restart gives the same registry
            Random rng = new Random(11);
            string[] cats = r.Categories.Select(delegate(AssetCategory c) { return c.Id; }).ToArray();
            string[] kinds = Enum.GetNames(typeof(ItemKind));
            int ops = 0, rejected = 0, accepted = 0; bool inv = true; string invWhy = "";
            for (int step = 0; step < 600; step++)
            {
                List<AssetDef> list = r.All(true);
                AssetDef d = list[rng.Next(list.Count)].Clone();
                if (rng.Next(4) == 0) { d = Good("fuzz.thing." + rng.Next(40)); }
                switch (rng.Next(12))
                {
                    case 0: d.Footprint.HalfI = (rng.NextDouble() - 0.2) * 8; break;
                    case 1: d.Footprint.Height = (rng.NextDouble() - 0.1) * 500; break;
                    case 2: d.Category = cats[rng.Next(cats.Length)]; break;
                    case 3: d.ItemKind = rng.Next(6) == 0 ? "Nope" : kinds[rng.Next(kinds.Length)]; break;
                    case 4: d.Variants = rng.Next(-2, 70); break;
                    case 5: d.Name = rng.Next(5) == 0 ? "" : "Name " + rng.Next(100); break;
                    case 6: d.Views.RemoveAll(delegate(AssetView v) { return rng.Next(2) == 0; }); break;
                    case 7: d.Symmetric = !d.Symmetric; if (d.Views.Count > 1) d.Views[1].MirrorOf = rng.Next(3) - 1; break;
                    case 8: d.Tags.Add(rng.Next(4) == 0 ? "BAD TAG" : "t" + rng.Next(30)); break;
                    case 9: d.Lights.Add(new AssetLight { CoreRadius = rng.NextDouble() * 50, OuterRadius = rng.NextDouble() * 80, Steps = rng.Next(-1, 20) }); break;
                    case 10: d.Views.Add(new AssetView { Dir = (ViewDir)rng.Next(4), Ref = "x" + rng.Next(5) }); break;
                    default: d.Id = rng.Next(3) == 0 ? "fuzz.new." + rng.Next(30) : d.Id; break;
                }
                List<AssetIssue> li;
                bool ok = r.Get(d.Id) != null ? r.Update(d, out li) : r.Add(d, out li);
                ops++; if (ok) accepted++; else rejected++;
                if (ok && step % 25 == 0) { AssetRegistry again = new AssetRegistry(dir); if (Json(r) != Json(again)) { inv = false; invWhy = "restart differs at step " + step + ": " + Diff(r, again); break; } }
                if (step % 50 == 0)
                    foreach (AssetDef c in r.All(true))
                    {
                        List<AssetIssue> v = r.Validate(c);
                        bool onlyViews = v.All(delegate(AssetIssue x) { return !x.Error || x.Field == "views"; });
                        if (AssetValidator.HasError(v) && !(c.Legacy && onlyViews)) { inv = false; invWhy = c.Id + ": " + v.First(delegate(AssetIssue x) { return x.Error; }).Message; break; }
                    }
                if (!inv) break;
            }
            Check(inv && accepted > 50 && rejected > 50, "assets: after " + ops + " random changes (" + accepted + " accepted, " + rejected + " refused) every asset still meets the rules and a restart gives the same registry " + invWhy);

            // an edit session, as the window of the asset manager uses it: Save is only possible while no error rule is broken, and what the session lets through the registry takes
            string dir2 = Temp();
            try
            {
                AssetRegistry r4 = new AssetRegistry(dir2);
                AssetEditSession se = new AssetEditSession(r4);
                se.Begin("prop.street.lamp");
                bool startsClosed = !se.CanSave && !se.Dirty && se.Issues.Any(delegate(AssetIssue i) { return i.Error && i.Code == "views.required"; });
                bool badText = !se.Set("height", "tall") && se.Draft.Footprint.Height == 48 && !se.Dirty && !se.Set("nothing", "x") && !se.Set("variants", "1.5");
                se.Set("height", "52");
                bool stillClosed = se.Dirty && !se.CanSave;
                se.Set("view-i", "front"); se.Set("view-j", "mirror");
                bool mirrorNeedsSymmetric = !se.CanSave && se.Issues.Any(delegate(AssetIssue i) { return i.Code == "views.symmetric"; });
                se.Set("view-j", "side");
                bool opens = se.CanSave;
                List<AssetIssue> sIss;
                bool savedOk = se.Save(out sIss) && !se.Dirty && !se.CanSave && r4.Get("prop.street.lamp").Footprint.Height == 52 && !r4.Get("prop.street.lamp").Legacy;
                se.Set("height", "999");
                bool rangeCloses = !se.CanSave && !se.Save(out sIss) && r4.Get("prop.street.lamp").Footprint.Height == 52;
                se.Revert();
                bool reverted = !se.Dirty && se.Draft.Footprint.Height == 52;
                Check(startsClosed && badText && stillClosed && mirrorNeedsSymmetric && opens && savedOk && rangeCloses && reverted, "session: Save stays closed until the two views are there and every rule is met, text that is not a number is refused, a saved asset is no longer legacy, revert brings back the saved asset");

                se.BeginNew("user.shop.stand", "building/commercial");
                bool newClosed = !se.CanSave && se.Issues.Any(delegate(AssetIssue i) { return i.Code == "name.empty"; });
                File.WriteAllBytes(Path.Combine(dir2, "p.png"), Png(40, 40));
                se.Set("name", "Stand"); se.Set("item-kind", "Building");
                bool noPicture = !se.CanSave;
                bool pics = se.SetPicture(ViewDir.PlusI, Path.Combine(dir2, "p.png")) && se.SetPicture(ViewDir.PlusJ, Path.Combine(dir2, "p.png"));
                bool newSaved = se.CanSave && se.Save(out sIss) && r4.Get("user.shop.stand") != null && !se.IsNew;
                se.BeginNew("user.shop.stand", "building/commercial");
                Check(newClosed && noPicture && pics && newSaved && !se.CanSave && se.Issues.Any(delegate(AssetIssue i) { return i.Code == "id.duplicate"; }), "session: a new asset needs a name, a kind and its two pictures; an id that is taken is refused");
                se.BeginCopy("prop.street.bench", "user.bench.mine");
                bool copyClosed = !se.CanSave && !se.Issues.Any(delegate(AssetIssue i) { return i.Code == "id.duplicate"; });
                se.Set("view-i", "front"); se.Set("symmetric", "true"); se.Set("view-j", "mirror");
                Check(copyClosed && se.CanSave && se.Save(out sIss) && !r4.Get("user.bench.mine").Builtin && r4.Get("user.bench.mine").LegacyKind == -1, "session: a copy of an asset is a new asset of the user (and a symmetric one may use a mirror as its second view)");

                // random edits: whenever the session says it can save, the registry takes it
                Random rr = new Random(23);
                string[] keys = AssetEditing.Keys.Concat(new[] { "param.x", "bogus" }).ToArray();
                string[] words = { "", "0", "1", "-1", "0.5", "6", "6.5", "400", "401", "1e999", "NaN", "abc", "true", "false", "mirror", "x.png", "front", "decor/street", "ground/natural", "Prop", "Car", "Nope", "a,b,c", "BAD TAG", new string('z', 300), "Test thing" };
                int saves = 0, closedWrong = 0, refusedWrong = 0, throws = 0; string firstThrow = "";
                string[] allIds = r4.All(true).Select(delegate(AssetDef d) { return d.Id; }).ToArray();
                for (int step = 0; step < 3000; step++)
                {
                    try
                    {
                        if (step % 8 == 0) { if (rr.Next(3) == 0) se.BeginNew("fuzz.item." + rr.Next(20), "decor/street"); else se.Begin(allIds[rr.Next(allIds.Length)]); }
                        string key = keys[rr.Next(keys.Length)], val = words[rr.Next(words.Length)];
                        se.Set(key, val);
                        if (rr.Next(5) == 0 && se.IsNew) se.SetPicture((ViewDir)rr.Next(2), Path.Combine(dir2, "p.png"));
                        List<AssetIssue> li;
                        bool can = se.CanSave;
                        if (can)
                        {
                            bool ok = se.Save(out li);
                            if (ok) saves++; else refusedWrong++;
                        }
                        else if (!AssetValidator.HasError(se.Issues) && se.Dirty) closedWrong++;
                    }
                    catch (Exception e) { throws++; if (firstThrow.Length == 0) firstThrow = e.GetType().Name + " " + e.Message; }
                }
                Check(throws == 0 && refusedWrong == 0 && closedWrong == 0 && saves > 10, "session: after 3000 random edits no error happened, whatever the session let save was saved (" + saves + " saves, " + refusedWrong + " refused after it said yes) " + firstThrow);
            }
            finally { try { Directory.Delete(dir2, true); } catch { } }
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }
}
