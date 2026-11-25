// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ClaudeTogether
{
    // claude-together assets ...: the same registry and the same rules as the asset manager window (see src/City/Assets). Nothing is saved that breaks a rule.
    static partial class Cli
    {
        static string Opt(Args a, string name) { string v; return a.Options.TryGetValue(name, out v) ? v : null; }

        static string Flag(AssetDef d) { return d.Disabled ? " [off]" : (d.Legacy ? " [incomplete]" : ""); }

        static Dictionary<string, object> AssetRow(AssetRegistry r, AssetDef d)
        {
            Dictionary<string, object> x = d.ToDict();
            x["builtin"] = d.Builtin; x["legacy"] = d.Legacy; x["disabled"] = d.Disabled; x["modified"] = r.IsModified(d.Id);
            List<object> issues = new List<object>();
            foreach (AssetIssue i in r.Validate(d)) { Dictionary<string, object> id = new Dictionary<string, object>(); id["error"] = i.Error; id["code"] = i.Code; id["field"] = i.Field; id["message"] = i.Message; issues.Add(id); }
            x["issues"] = issues;
            return x;
        }

        static int PrintIssues(List<AssetIssue> issues)
        {
            foreach (AssetIssue i in issues) Console.WriteLine("  " + (i.Error ? Loc.T("error") : Loc.T("warning")) + " [" + i.Field + "] " + i.Message);
            return issues.Any(delegate(AssetIssue i) { return i.Error; }) ? ExitError : ExitOk;
        }

        static bool Num(string text, out double v) { return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v); }

        /// <summary>Applies key=value changes to an asset; false (with the reason) when a key or value is not understood.</summary>
        static bool ApplyAssetKeys(AssetDef d, IEnumerable<string> pairs, out string why)
        {
            why = "";
            foreach (string pair in pairs)
            {
                int eq = pair.IndexOf('=');
                if (eq <= 0) { why = Loc.T("Expected key=value, got {0}.", pair); return false; }
                string k = pair.Substring(0, eq).Trim().ToLowerInvariant(), v = pair.Substring(eq + 1).Trim();
                double n;
                switch (k)
                {
                    case "name": d.Name = v; break;
                    case "name-tr": d.NameTr = v; break;
                    case "category": d.Category = v; break;
                    case "item-kind": d.ItemKind = v; break;
                    case "notes": d.Notes = v; break;
                    case "half-i": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.HalfI = n; break;
                    case "half-j": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.HalfJ = n; break;
                    case "height": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.Height = n; break;
                    case "offset-i": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.OffsetI = n; break;
                    case "offset-j": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.OffsetJ = n; break;
                    case "variants": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Variants = (int)n; break;
                    case "symmetric": d.Symmetric = v == "true" || v == "1" || v == "yes"; break;
                    case "disabled": d.Disabled = v == "true" || v == "1" || v == "yes"; break;
                    case "tags": d.Tags = v.Length == 0 ? new List<string>() : v.Split(',').Select(delegate(string t) { return t.Trim(); }).ToList(); break;
                    case "view-i":
                    case "view-j":
                        {
                            ViewDir dir = k == "view-i" ? ViewDir.PlusI : ViewDir.PlusJ;
                            d.Views.RemoveAll(delegate(AssetView w) { return w.Dir == dir; });
                            AssetView view = new AssetView(); view.Dir = dir;
                            if (v == "mirror") view.MirrorOf = dir == ViewDir.PlusI ? (int)ViewDir.PlusJ : (int)ViewDir.PlusI; else view.Ref = v;
                            if (v.Length > 0) d.Views.Add(view);
                            break;
                        }
                    default:
                        if (k.StartsWith("param.")) { if (v.Length == 0) d.Params.Remove(k.Substring(6)); else d.Params[k.Substring(6)] = v; break; }
                        why = Loc.T("Unknown key {0}. Keys: name, name-tr, category, item-kind, notes, half-i, half-j, height, offset-i, offset-j, variants, symmetric, tags, view-i, view-j, param.<name>.", k);
                        return false;
                }
            }
            return true;
        }

        static int AssetsCommand(Args a)
        {
            AssetRegistry r = AssetRegistry.Current;
            string sub = a.Positional.Count > 0 ? a.Positional[0].ToLowerInvariant() : "list";
            bool json = a.Has("--json");
            List<string> rest = a.Positional.Skip(1).ToList();
            string why;
            switch (sub)
            {
                case "list":
                    {
                        string cat = Opt(a, "--category");
                        List<AssetDef> list = cat != null ? r.InCategory(cat, true) : r.All(true);
                        if (a.Has("--incomplete")) list = list.Where(delegate(AssetDef d) { return d.Legacy || r.Validate(d).Any(delegate(AssetIssue i) { return i.Error; }); }).ToList();
                        if (json)
                        {
                            List<object> rows = new List<object>();
                            foreach (AssetDef d in list) rows.Add(AssetRow(r, d));
                            Console.WriteLine(Core.ToJson(rows));
                            return ExitOk;
                        }
                        foreach (AssetDef d in list) Console.WriteLine(d.Id.PadRight(36) + d.Category.PadRight(22) + (d.ItemKind.Length > 0 ? d.ItemKind : "-") + Flag(d));
                        Console.WriteLine(Loc.T("{0} assets.", list.Count));
                        return ExitOk;
                    }
                case "show":
                    {
                        if (rest.Count < 1) throw new UsageException("assets show <id>", ExitUsage);
                        AssetDef d = r.Get(rest[0]);
                        if (d == null) { Console.Error.WriteLine(Loc.T("There is no asset with the id {0}.", rest[0])); return ExitError; }
                        if (json) { Console.WriteLine(Core.ToJson(AssetRow(r, d))); return ExitOk; }
                        Console.WriteLine(d.Id + Flag(d));
                        Console.WriteLine("  " + d.Name + (d.NameTr.Length > 0 ? " / " + d.NameTr : ""));
                        Console.WriteLine("  " + Loc.T("category") + ": " + d.Category + "   " + Loc.T("kind") + ": " + (d.ItemKind.Length > 0 ? d.ItemKind : "-") + "   " + Loc.T("source") + ": " + d.Source + (d.Recipe.Length > 0 ? " (" + d.Recipe + ")" : ""));
                        Console.WriteLine("  " + Loc.T("footprint") + ": " + d.Footprint.HalfI.ToString(CultureInfo.InvariantCulture) + " x " + d.Footprint.HalfJ.ToString(CultureInfo.InvariantCulture) + " tiles, " + d.Footprint.Height.ToString(CultureInfo.InvariantCulture) + " px");
                        Console.WriteLine("  " + Loc.T("views") + ": " + (d.Views.Count == 0 ? "-" : string.Join(", ", d.Views.Select(delegate(AssetView v) { return v.Dir + "=" + (v.MirrorOf >= 0 ? "mirror" : v.Ref); }).ToArray())));
                        Console.WriteLine("  " + Loc.T("tags") + ": " + string.Join(", ", d.Tags.ToArray()));
                        PrintIssues(r.Validate(d));
                        return ExitOk;
                    }
                case "validate":
                    {
                        List<AssetDef> list = rest.Count > 0 ? new List<AssetDef> { r.Get(rest[0]) } : r.All(true);
                        if (list.Any(delegate(AssetDef d) { return d == null; })) { Console.Error.WriteLine(Loc.T("There is no asset with the id {0}.", rest[0])); return ExitError; }
                        int errors = 0, warnings = 0;
                        List<object> rows = new List<object>();
                        foreach (AssetDef d in list)
                        {
                            List<AssetIssue> issues = r.Validate(d);
                            errors += issues.Count(delegate(AssetIssue i) { return i.Error; }); warnings += issues.Count(delegate(AssetIssue i) { return !i.Error; });
                            if (json) rows.Add(AssetRow(r, d));
                            else if (issues.Count > 0) { Console.WriteLine(d.Id); PrintIssues(issues); }
                        }
                        foreach (string l in r.LoadIssues) { Console.WriteLine(Loc.T("skipped when loading: {0}", l)); }
                        if (json) Console.WriteLine(Core.ToJson(rows));
                        else Console.WriteLine(Loc.T("{0} assets, {1} errors, {2} warnings.", list.Count, errors, warnings));
                        return errors > 0 ? ExitError : ExitOk;
                    }
                case "set":
                    {
                        if (rest.Count < 2) throw new UsageException("assets set <id> key=value ...", ExitUsage);
                        AssetDef d = r.Get(rest[0]);
                        if (d == null) { Console.Error.WriteLine(Loc.T("There is no asset with the id {0}.", rest[0])); return ExitError; }
                        AssetDef copy = d.Clone();
                        if (!ApplyAssetKeys(copy, rest.Skip(1), out why)) { Console.Error.WriteLine(why); return ExitUsage; }
                        List<AssetIssue> issues;
                        if (!r.Update(copy, out issues)) { Console.Error.WriteLine(Loc.T("{0} was not saved:", d.Id)); PrintIssues(issues); return ExitError; }
                        Console.WriteLine(Loc.T("{0} saved.", d.Id));
                        PrintIssues(issues);
                        return ExitOk;
                    }
                case "add":
                    {
                        if (rest.Count < 1) throw new UsageException("assets add <id> --name <name> --category <c> --item-kind <kind> --png-i <file> --png-j <file>", ExitUsage);
                        AssetDef d = new AssetDef(); d.Id = rest[0]; d.Source = AssetSource.Png;
                        d.Name = Opt(a, "--name") ?? ""; d.NameTr = Opt(a, "--name-tr") ?? ""; d.Category = Opt(a, "--category") ?? ""; d.ItemKind = Opt(a, "--item-kind") ?? "";
                        double n;
                        if (Opt(a, "--half-i") != null && Num(Opt(a, "--half-i"), out n)) d.Footprint.HalfI = n;
                        if (Opt(a, "--half-j") != null && Num(Opt(a, "--half-j"), out n)) d.Footprint.HalfJ = n;
                        if (Opt(a, "--height") != null && Num(Opt(a, "--height"), out n)) d.Footprint.Height = n;
                        if (Opt(a, "--variants") != null && Num(Opt(a, "--variants"), out n)) d.Variants = (int)n;
                        if (Opt(a, "--tags") != null) d.Tags = Opt(a, "--tags").Split(',').Select(delegate(string t) { return t.Trim(); }).Where(delegate(string t) { return t.Length > 0; }).ToList();
                        if (a.Has("--symmetric")) d.Symmetric = true;
                        string fi = "", fj = "";
                        if (Opt(a, "--png-i") != null) { if (!r.ImportPng(Opt(a, "--png-i"), d.Id, ViewDir.PlusI, out fi, out why)) { Console.Error.WriteLine(why); return ExitError; } d.Views.Add(new AssetView { Dir = ViewDir.PlusI, Ref = fi }); }
                        if (Opt(a, "--png-j") != null) { if (!r.ImportPng(Opt(a, "--png-j"), d.Id, ViewDir.PlusJ, out fj, out why)) { Console.Error.WriteLine(why); return ExitError; } d.Views.Add(new AssetView { Dir = ViewDir.PlusJ, Ref = fj }); }
                        else if (a.Has("--symmetric") && fi.Length > 0) d.Views.Add(new AssetView { Dir = ViewDir.PlusJ, MirrorOf = (int)ViewDir.PlusI });
                        List<AssetIssue> issues;
                        if (!r.Add(d, out issues)) { Console.Error.WriteLine(Loc.T("{0} was not saved:", d.Id)); PrintIssues(issues); return ExitError; }
                        Console.WriteLine(Loc.T("{0} saved.", d.Id));
                        return ExitOk;
                    }
                case "delete":
                    {
                        if (rest.Count < 1) throw new UsageException("assets delete <id>", ExitUsage);
                        if (!r.Delete(rest[0], out why)) { Console.Error.WriteLine(why); return ExitError; }
                        Console.WriteLine(Loc.T("{0} deleted.", rest[0]));
                        return ExitOk;
                    }
                case "restore":
                    {
                        if (rest.Count < 1) throw new UsageException("assets restore <id>", ExitUsage);
                        if (!r.Restore(rest[0])) { Console.Error.WriteLine(Loc.T("{0} is not a built-in asset.", rest[0])); return ExitError; }
                        Console.WriteLine(Loc.T("{0} restored.", rest[0]));
                        return ExitOk;
                    }
                case "categories":
                    {
                        List<AssetCategory> cats = r.Categories;
                        if (json)
                        {
                            List<object> rows = new List<object>();
                            foreach (AssetCategory c in cats) { Dictionary<string, object> x = new Dictionary<string, object>(); x["id"] = c.Id; x["name"] = c.Name; x["nameTr"] = c.NameTr; x["builtin"] = c.Builtin; x["count"] = r.InCategory(c.Id, true).Count; rows.Add(x); }
                            Console.WriteLine(Core.ToJson(rows));
                            return ExitOk;
                        }
                        foreach (AssetCategory c in cats) Console.WriteLine((c.IsTop ? "" : "  ") + c.Id.PadRight(c.IsTop ? 26 : 24) + c.DisplayName(Loc.Lang) + "  (" + r.InCategory(c.Id, true).Count + ")");
                        return ExitOk;
                    }
                case "category-add":
                    if (rest.Count < 2) throw new UsageException("assets category-add <id> <name> [<turkish name>]", ExitUsage);
                    if (!r.AddCategory(rest[0], rest[1], rest.Count > 2 ? rest[2] : "", out why)) { Console.Error.WriteLine(why); return ExitError; }
                    Console.WriteLine(Loc.T("Category {0} added.", rest[0]));
                    return ExitOk;
                case "category-delete":
                    if (rest.Count < 1) throw new UsageException("assets category-delete <id>", ExitUsage);
                    if (!r.DeleteCategory(rest[0], out why)) { Console.Error.WriteLine(why); return ExitError; }
                    Console.WriteLine(Loc.T("Category {0} deleted.", rest[0]));
                    return ExitOk;
                default:
                    throw new UsageException("assets <list|show|validate|set|add|delete|restore|categories|category-add|category-delete>", ExitUsage);
            }
        }
    }
}
