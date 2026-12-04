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
            "name", "name-tr", "category", "item-kind", "notes", "half-i", "half-j", "height", "offset-i", "offset-j", "variants", "symmetric", "tags", "view-i", "view-j", "view-minus-i", "view-minus-j", "recipe", "lights"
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
                case "lights": { List<AssetLight> parsed; if (!ParseLights(v, out parsed, out why)) return false; d.Lights = parsed; return true; }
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
                case "lights": return LightsText(d);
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

        // ---------- lights as text: one light a line, words like shape=cone src=12,3,6 color=FFF3B0 core=3 outer=60 falloff=1 cone=46 dir=i steps=5 strength=0.4 flicker=0 when=night ----------

        static string DirText(ViewDir d) { return d == ViewDir.PlusI ? "i" : (d == ViewDir.PlusJ ? "j" : (d == ViewDir.MinusI ? "-i" : "-j")); }

        /// <summary>One light as a line of text (the other way round of <see cref="ParseLights"/>).</summary>
        public static string LightText(AssetLight l)
        {
            return "shape=" + l.Shape.ToString().ToLowerInvariant() + " src=" + Text(l.SourceI) + "," + Text(l.SourceJ) + "," + Text(l.SourceZ) + " color=" + l.Color.ToString("X6") + " core=" + Text(l.CoreRadius) + " outer=" + Text(l.OuterRadius)
                + " falloff=" + Text(l.Falloff) + " cone=" + Text(l.ConeAngle) + " dir=" + DirText(l.Dir) + " steps=" + l.Steps + " strength=" + Text(l.Strength) + " flicker=" + Text(l.Flicker) + " when=" + l.When.ToString().ToLowerInvariant();
        }

        /// <summary>The lights of an asset as text, one a line.</summary>
        public static string LightsText(AssetDef d)
        {
            List<string> lines = new List<string>();
            foreach (AssetLight l in d.Lights) lines.Add(LightText(l));
            return string.Join("\n", lines.ToArray());
        }

        /// <summary>Reads lights from text (lines or parts separated by semicolons). False, with the reason and the line, when a word is not understood. The rules (ranges) are the validator's.</summary>
        public static bool ParseLights(string text, out List<AssetLight> lights, out string why)
        {
            lights = new List<AssetLight>(); why = "";
            int lineNo = 0;
            foreach (string raw in (text ?? "").Replace("\r", "").Split(new[] { '\n', ';' }))
            {
                string line = raw.Trim();
                if (line.Length == 0) continue;
                lineNo++;
                AssetLight l = new AssetLight();
                foreach (string word in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int eq = word.IndexOf('=');
                    if (eq <= 0) { why = Loc.T("Light {0}: {1} is not key=value.", lineNo, word); return false; }
                    string k = word.Substring(0, eq).ToLowerInvariant(), v = word.Substring(eq + 1);
                    double n;
                    switch (k)
                    {
                        case "shape":
                            switch (v.ToLowerInvariant()) { case "point": l.Shape = LightShape.Point; break; case "cone": l.Shape = LightShape.Cone; break; case "area": l.Shape = LightShape.Area; break; case "mask": l.Shape = LightShape.Mask; break; default: why = Loc.T("Light {0}: the shape {1} is not point, cone, area or mask.", lineNo, v); return false; }
                            break;
                        case "src":
                            {
                                string[] p = v.Split(',');
                                double a, b, c;
                                if (p.Length != 3 || !Num(p[0], out a) || !Num(p[1], out b) || !Num(p[2], out c)) { why = Loc.T("Light {0}: src needs three numbers i,j,z.", lineNo); return false; }
                                l.SourceI = a; l.SourceJ = b; l.SourceZ = c;
                                break;
                            }
                        case "color":
                            {
                                int rgb;
                                if (!int.TryParse(v.TrimStart('#'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb)) { why = Loc.T("Light {0}: the colour {1} is not six hex digits.", lineNo, v); return false; }
                                l.Color = rgb; break;
                            }
                        case "core": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.CoreRadius = n; break;
                        case "outer": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.OuterRadius = n; break;
                        case "falloff": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.Falloff = n; break;
                        case "cone": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.ConeAngle = n; break;
                        case "strength": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.Strength = n; break;
                        case "flicker": if (!Num(v, out n)) { why = Loc.T("Light {0}: {1} is not a number.", lineNo, v); return false; } l.Flicker = n; break;
                        case "steps": if (!Num(v, out n) || n != Math.Floor(n) || Math.Abs(n) > 1000) { why = Loc.T("Light {0}: {1} is not a whole number.", lineNo, v); return false; } l.Steps = (int)n; break;
                        case "dir":
                            switch (v.ToLowerInvariant()) { case "i": l.Dir = ViewDir.PlusI; break; case "j": l.Dir = ViewDir.PlusJ; break; case "-i": l.Dir = ViewDir.MinusI; break; case "-j": l.Dir = ViewDir.MinusJ; break; default: why = Loc.T("Light {0}: the direction {1} is not i, j, -i or -j.", lineNo, v); return false; }
                            break;
                        case "when":
                            switch (v.ToLowerInvariant()) { case "always": l.When = LightWhen.Always; break; case "night": l.When = LightWhen.Night; break; case "dark": l.When = LightWhen.Dark; break; case "braking": l.When = LightWhen.Braking; break; default: why = Loc.T("Light {0}: when must be always, night, dark or braking.", lineNo); return false; }
                            break;
                        default: why = Loc.T("Light {0}: unknown word {1}.", lineNo, k); return false;
                    }
                }
                lights.Add(l);
            }
            return true;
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
            Draft.Id = newId; Draft.Builtin = false; Draft.Legacy = false; Draft.Disabled = false; Draft.InCode = false; Draft.LegacyTable = ""; Draft.LegacyKind = -1;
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
            if (original != null && original.InCode) { Issues.Clear(); Issues.Add(new AssetIssue(true, "asset.incode", "id", AssetRegistry.InCodeWhy(original.Id))); }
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
