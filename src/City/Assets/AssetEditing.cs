// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ClaudeTogether
{
    /// <summary>
    /// How a field of an asset is changed from text: one place for the command line and the window of the asset manager, so both read the same words the same way. Nothing is
    /// checked against the rules here (the validator does that); this only turns text into the right kind of value.
    /// </summary>
    static class AssetEditing
    {
        /// <summary>The keys that can be set, in the order a window would list them.</summary>
        public static readonly string[] Keys =
        {
            "name", "name-tr", "category", "item-kind", "notes", "half-i", "half-j", "height", "offset-i", "offset-j", "variants", "symmetric", "tags", "view-i", "view-j", "view-minus-i", "view-minus-j", "recipe"
        };

        static bool Num(string text, out double v) { return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v); }

        public static string Text(double v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }

        /// <summary>Sets one field of an asset from text. False (with the reason) when the key is unknown or the text is not of the right kind.</summary>
        public static bool Apply(AssetDef d, string key, string value, out string why)
        {
            why = "";
            string k = (key ?? "").Trim().ToLowerInvariant(), v = (value ?? "").Trim();
            double n;
            switch (k)
            {
                case "name": d.Name = v; return true;
                case "name-tr": d.NameTr = v; return true;
                case "category": d.Category = v; return true;
                case "item-kind": d.ItemKind = v; return true;
                case "notes": d.Notes = v; return true;
                case "recipe": d.Recipe = v; return true;
                case "half-i": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.HalfI = n; return true;
                case "half-j": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.HalfJ = n; return true;
                case "height": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.Height = n; return true;
                case "offset-i": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.OffsetI = n; return true;
                case "offset-j": if (!Num(v, out n)) { why = Loc.T("{0} is not a number.", v); return false; } d.Footprint.OffsetJ = n; return true;
                case "variants":
                    if (!Num(v, out n) || n != Math.Floor(n) || Math.Abs(n) > 100000) { why = Loc.T("{0} is not a number.", v); return false; }
                    d.Variants = (int)n; return true;
                case "symmetric": d.Symmetric = v == "true" || v == "1" || v == "yes"; return true;
                case "tags": d.Tags = v.Length == 0 ? new List<string>() : v.Split(',').Select(delegate(string t) { return t.Trim(); }).Where(delegate(string t) { return t.Length > 0; }).ToList(); return true;
                case "view-i": return SetView(d, ViewDir.PlusI, v);
                case "view-j": return SetView(d, ViewDir.PlusJ, v);
                case "view-minus-i": return SetView(d, ViewDir.MinusI, v);
                case "view-minus-j": return SetView(d, ViewDir.MinusJ, v);
                default:
                    if (k.StartsWith("param.")) { if (v.Length == 0) d.Params.Remove(k.Substring(6)); else d.Params[k.Substring(6)] = v; return true; }
                    why = Loc.T("Unknown key {0}. Keys: name, name-tr, category, item-kind, notes, half-i, half-j, height, offset-i, offset-j, variants, symmetric, tags, view-i, view-j, param.<name>.", k);
                    return false;
            }
        }

        /// <summary>A view is set to a picture (a file or a recipe variant), to "mirror" (the mirror of the other required view), or removed (empty text).</summary>
        static bool SetView(AssetDef d, ViewDir dir, string v)
        {
            d.Views.RemoveAll(delegate(AssetView w) { return w.Dir == dir; });
            if (v.Length == 0) return true;
            AssetView view = new AssetView(); view.Dir = dir;
            if (v == "mirror")
            {
                if (dir == ViewDir.PlusI) view.MirrorOf = (int)ViewDir.PlusJ;
                else if (dir == ViewDir.PlusJ) view.MirrorOf = (int)ViewDir.PlusI;
                else view.MirrorOf = dir == ViewDir.MinusI ? (int)ViewDir.PlusI : (int)ViewDir.PlusJ;
            }
            else view.Ref = v;
            d.Views.Add(view);
            return true;
        }

        /// <summary>The text of a field as a window shows it (the other way round of <see cref="Apply"/>).</summary>
        public static string Read(AssetDef d, string key)
        {
            switch (key)
            {
                case "name": return d.Name;
                case "name-tr": return d.NameTr;
                case "category": return d.Category;
                case "item-kind": return d.ItemKind;
                case "notes": return d.Notes;
                case "recipe": return d.Recipe;
                case "half-i": return Text(d.Footprint.HalfI);
                case "half-j": return Text(d.Footprint.HalfJ);
                case "height": return Text(d.Footprint.Height);
                case "offset-i": return Text(d.Footprint.OffsetI);
                case "offset-j": return Text(d.Footprint.OffsetJ);
                case "variants": return d.Variants.ToString(CultureInfo.InvariantCulture);
                case "symmetric": return d.Symmetric ? "true" : "false";
                case "tags": return string.Join(", ", d.Tags.ToArray());
                case "view-i": return ViewText(d, ViewDir.PlusI);
                case "view-j": return ViewText(d, ViewDir.PlusJ);
                case "view-minus-i": return ViewText(d, ViewDir.MinusI);
                case "view-minus-j": return ViewText(d, ViewDir.MinusJ);
            }
            return "";
        }

        static string ViewText(AssetDef d, ViewDir dir) { AssetView v = d.ViewOf(dir); return v == null ? "" : (v.MirrorOf >= 0 ? "mirror" : v.Ref); }
    }

    /// <summary>
    /// One asset being edited (in the asset manager window, or by code that wants the same behaviour): the draft, whether it was changed, what the rules say about it now, and
    /// whether it can be saved. Saving is only possible while no error rule is broken.
    /// </summary>
    sealed class AssetEditSession
    {
        readonly AssetRegistry registry;
        AssetDef original;                       // what is in the registry (null for a new asset)
        public AssetDef Draft { get; private set; }
        public bool IsNew { get { return original == null; } }
        public bool Dirty { get; private set; }
        public List<AssetIssue> Issues { get; private set; }
        public string LastWhy = "";

        public AssetEditSession(AssetRegistry r) { registry = r; Issues = new List<AssetIssue>(); }

        /// <summary>Starts editing an asset of the registry.</summary>
        public void Begin(string id)
        {
            original = registry.Get(id);
            Draft = original != null ? original.Clone() : null;
            Dirty = false;
            Recheck();
        }

        /// <summary>Starts a new asset of the user (nothing is in the registry until it is saved).</summary>
        public void BeginNew(string id, string category)
        {
            original = null;
            Draft = new AssetDef();
            Draft.Id = id; Draft.Name = ""; Draft.Category = category; Draft.Source = AssetSource.Png; Draft.ItemKind = "Prop";
            Dirty = true;
            Recheck();
        }

        /// <summary>Starts a new asset of the user made from another one (the same recipe or pictures, a new id).</summary>
        public void BeginCopy(string fromId, string newId)
        {
            AssetDef src = registry.Get(fromId);
            original = null;
            Draft = src.Clone();
            Draft.Id = newId; Draft.Builtin = false; Draft.Legacy = false; Draft.Disabled = false; Draft.LegacyTable = ""; Draft.LegacyKind = -1;
            Draft.Tags.Remove("legacy");
            Dirty = true;
            Recheck();
        }

        public void Revert() { if (original != null) { Draft = original.Clone(); Dirty = false; } Recheck(); }

        /// <summary>Changes a field from text. False (with the reason in <see cref="LastWhy"/>) when the text is not of the right kind; the draft is then unchanged.</summary>
        public bool Set(string key, string value)
        {
            AssetDef copy = Draft.Clone();
            if (!AssetEditing.Apply(copy, key, value, out LastWhy)) return false;
            Draft = copy; Dirty = true;
            Recheck();
            return true;
        }

        /// <summary>Gives a view the picture of a PNG file (copied into the assets folder of the user).</summary>
        public bool SetPicture(ViewDir dir, string sourcePath)
        {
            string file;
            if (!registry.ImportPng(sourcePath, Draft.Id, dir, out file, out LastWhy)) return false;
            AssetDef copy = Draft.Clone();
            copy.Views.RemoveAll(delegate(AssetView w) { return w.Dir == dir; });
            copy.Views.Add(new AssetView { Dir = dir, Ref = file });
            copy.Source = AssetSource.Png;
            Draft = copy; Dirty = true;
            Recheck();
            return true;
        }

        public void Recheck()
        {
            if (Draft == null) { Issues = new List<AssetIssue>(); return; }
            AssetDef probe = Draft.Clone();
            probe.Legacy = false;                                          // what is saved has to meet every rule, also an asset that was legacy
            probe.Quantize();
            Issues = original == null ? AssetValidator.Check(probe, ContextFor(null)) : AssetValidator.Check(probe, ContextFor(probe.Id));
        }

        AssetContext ContextFor(string existing)
        {
            AssetContext c = new AssetContext();
            c.HasCategory = delegate(string id) { return registry.Category(id) != null; };
            c.IdTaken = delegate(string id) { return existing == null && registry.Get(id) != null; };
            c.RecipeKnown = delegate(string r) { return registry.All(true).Any(delegate(AssetDef d) { return d.Recipe == r; }); };
            c.PngExists = delegate(string f) { return System.IO.File.Exists(System.IO.Path.Combine(registry.UserFolder, f)); };
            return c;
        }

        public bool CanSave { get { return Draft != null && Dirty && !AssetValidator.HasError(Issues); } }

        public bool Save(out List<AssetIssue> issues)
        {
            issues = Issues;
            if (!CanSave) return false;
            bool ok = IsNew ? registry.Add(Draft, out issues) : registry.Update(Draft, out issues);
            if (ok) { original = registry.Get(Draft.Id); Draft = original.Clone(); Dirty = false; Recheck(); }
            return ok;
        }
    }
}
