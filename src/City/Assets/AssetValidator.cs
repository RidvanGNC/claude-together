// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace ClaudeTogether
{
    /// <summary>One thing that is wrong (or doubtful) with an asset.</summary>
    sealed class AssetIssue
    {
        public string Code, Field, Message;
        public bool Error;
        public AssetIssue(bool error, string code, string field, string message) { Error = error; Code = code; Field = field; Message = message; }
        public override string ToString() { return (Error ? "error " : "warning ") + Code + " (" + Field + "): " + Message; }
    }

    /// <summary>What the validator needs to know of the registry it works for.</summary>
    sealed class AssetContext
    {
        public Func<string, bool> HasCategory = delegate(string id) { return true; };
        public Func<string, bool> IdTaken = delegate(string id) { return false; };
        public Func<string, bool> RecipeKnown = delegate(string r) { return true; };
        public Func<string, bool> PngExists = delegate(string f) { return true; };
    }

    /// <summary>
    /// The one set of rules every asset has to meet. The window of the asset manager, the command line and the code all save through the registry, which runs this: an asset that
    /// breaks an error rule cannot be saved. Built-in assets that predate the rules are <em>legacy</em>: for them the rules about views are only warnings until they are saved
    /// again (then they must meet every rule).
    /// </summary>
    static class AssetValidator
    {
        static readonly Regex IdFormat = new Regex("^[a-z0-9]+(\\.[a-z0-9_-]+)+$", RegexOptions.Compiled);
        static readonly Regex TagFormat = new Regex("^[a-z0-9][a-z0-9-]{0,23}$", RegexOptions.Compiled);
        static readonly Regex ParamKey = new Regex("^[a-zA-Z][a-zA-Z0-9_.-]{0,31}$", RegexOptions.Compiled);
        static readonly Regex FileFormat = new Regex("^[a-z0-9][a-z0-9._-]{0,80}\\.png$", RegexOptions.Compiled);

        public static List<AssetIssue> Check(AssetDef d, AssetContext ctx)
        {
            List<AssetIssue> r = new List<AssetIssue>();
            Action<bool, string, string, string> add = delegate(bool err, string code, string field, string msg) { r.Add(new AssetIssue(err, code, field, msg)); };
            bool viewsError = !d.Legacy;                                                                  // the rules about views are warnings for a legacy asset

            if (d.Id == null || !IdFormat.IsMatch(d.Id) || d.Id.Length > 64) add(true, "id.format", "id", Loc.T("The id must be lowercase words joined by dots (for example prop.street.lamp), at most 64 characters."));
            else if (ctx.IdTaken(d.Id)) add(true, "id.duplicate", "id", Loc.T("Another asset already has the id {0}.", d.Id));
            if (string.IsNullOrWhiteSpace(d.Name) || d.Name.Length > 60) add(true, "name.empty", "name", Loc.T("The name must not be empty and at most 60 characters."));
            if (d.NameTr != null && d.NameTr.Length > 60) add(true, "name.long", "nameTr", Loc.T("The Turkish name is at most 60 characters."));
            if (string.IsNullOrEmpty(d.Category) || !ctx.HasCategory(d.Category) || d.Category.IndexOf('/') < 0) add(true, "category.unknown", "category", Loc.T("The category {0} does not exist (an asset belongs to a sub-group such as decor/street).", d.Category ?? ""));

            // what it is in the picture
            bool needsKind = !(d.Category != null && (d.Category.StartsWith("ground/") || d.Category.StartsWith("road/")));
            ItemKind k;
            if (d.ItemKind.Length == 0) { if (needsKind) add(true, "kind.missing", "itemKind", Loc.T("An asset that is drawn as a thing needs a kind (for example Prop, Car, Tree).")); }
            else if (!Enum.TryParse<ItemKind>(d.ItemKind, false, out k) || !Enum.IsDefined(typeof(ItemKind), k)) add(true, "kind.unknown", "itemKind", Loc.T("{0} is not a kind of thing of the picture.", d.ItemKind));

            // where its picture comes from
            if (d.Source == AssetSource.Recipe)
            {
                if (string.IsNullOrEmpty(d.Recipe) || !ctx.RecipeKnown(d.Recipe)) add(true, "source.recipe", "recipe", Loc.T("The recipe {0} is not known (a recipe is code that paints the asset).", d.Recipe ?? ""));
            }
            else
            {
                if (d.Views.Count == 0) add(viewsError, "source.png", "views", Loc.T("A PNG asset needs the pictures of its views."));
                foreach (AssetView v in d.Views)
                    if (v.MirrorOf < 0)
                    {
                        if (!FileFormat.IsMatch(v.Ref ?? "")) add(true, "view.file", "views", Loc.T("The picture {0} must be a PNG file with a simple name (letters, digits, dot, dash).", v.Ref ?? ""));
                        else if (!ctx.PngExists(v.Ref)) add(true, "view.missing", "views", Loc.T("The picture file {0} is not there.", v.Ref));
                    }
            }

            // the views: the two the camera sees are required
            AssetView vi = d.ViewOf(ViewDir.PlusI), vj = d.ViewOf(ViewDir.PlusJ);
            HashSet<ViewDir> seen = new HashSet<ViewDir>();
            foreach (AssetView v in d.Views) if (!seen.Add(v.Dir)) add(true, "views.duplicate", "views", Loc.T("The view {0} is given twice.", v.Dir));
            if (vi == null || vj == null)
                add(viewsError, "views.required", "views", Loc.T("The two views the camera sees are required: the face that looks towards +i and the one towards +j."));
            else
            {
                foreach (AssetView v in new[] { vi, vj })
                    if (v.MirrorOf < 0 && string.IsNullOrEmpty(v.Ref)) add(viewsError, "views.ref", "views", Loc.T("The view {0} has no picture.", v.Dir));
                bool miI = vi.MirrorOf >= 0, miJ = vj.MirrorOf >= 0;
                if (miI && miJ) add(true, "views.mirror", "views", Loc.T("The two required views cannot both be mirrors of each other."));
                else if ((miI || miJ) && !d.Symmetric) add(viewsError, "views.symmetric", "views", Loc.T("One required view is a mirror of the other: the asset must be marked symmetric."));
                if (miI && vi.MirrorOf != (int)ViewDir.PlusJ) add(true, "views.mirror", "views", Loc.T("A mirror view must mirror the other required view."));
                if (miJ && vj.MirrorOf != (int)ViewDir.PlusI) add(true, "views.mirror", "views", Loc.T("A mirror view must mirror the other required view."));
            }
            foreach (AssetView v in d.Views)
                if (v.Dir == ViewDir.MinusI || v.Dir == ViewDir.MinusJ) { if (v.MirrorOf < 0 && string.IsNullOrEmpty(v.Ref)) add(true, "views.ref", "views", Loc.T("The view {0} has no picture.", v.Dir)); }

            // size and place
            Action<AssetFootprint, string> foot = delegate(AssetFootprint f, string field)
            {
                if (!(f.HalfI > 0 && f.HalfI <= 6) || !(f.HalfJ > 0 && f.HalfJ <= 6)) add(true, "footprint.range", field, Loc.T("The half sides of the footprint must be above 0 and at most 6 tiles."));
                if (!(f.Height >= 0 && f.Height <= 400)) add(true, "footprint.height", field, Loc.T("The height must be between 0 and 400 pixels."));
                if (Math.Abs(f.OffsetI) > 6 || Math.Abs(f.OffsetJ) > 6 || double.IsNaN(f.OffsetI) || double.IsNaN(f.OffsetJ)) add(true, "footprint.offset", field, Loc.T("The offset must be within 6 tiles."));
            };
            foot(d.Footprint, "footprint");
            if (d.VariantFootprints.Count > 0 && d.VariantFootprints.Count != d.Variants) add(true, "footprint.variants", "variantFootprints", Loc.T("There must be one footprint for each variant, or none."));
            foreach (AssetFootprint f in d.VariantFootprints) foot(f, "variantFootprints");
            if (d.Variants < 1 || d.Variants > 64) add(true, "variants.range", "variants", Loc.T("The number of variants must be between 1 and 64."));

            // tags, parameters, lights
            if (d.Tags.Count > 12) add(true, "tags.count", "tags", Loc.T("At most 12 tags."));
            foreach (string t in d.Tags) if (!TagFormat.IsMatch(t ?? "")) add(true, "tags.format", "tags", Loc.T("The tag {0} must be lowercase letters, digits or dashes (at most 24).", t ?? ""));
            foreach (KeyValuePair<string, string> kv in d.Params)
            {
                if (!ParamKey.IsMatch(kv.Key)) add(true, "params.key", "params", Loc.T("The parameter name {0} is not valid.", kv.Key));
                if ((kv.Value ?? "").Length > 200) add(true, "params.value", "params", Loc.T("The value of the parameter {0} is too long.", kv.Key));
            }
            foreach (AssetLight l in d.Lights)
            {
                if (!(l.CoreRadius >= 0 && l.CoreRadius <= 200) || !(l.OuterRadius >= l.CoreRadius && l.OuterRadius <= 400)) add(true, "light.radius", "lights", Loc.T("A light needs a core radius from 0 to 200 and an outer radius from the core radius to 400 pixels."));
                if (l.Steps < 0 || l.Steps > 16) add(true, "light.steps", "lights", Loc.T("The steps of a light must be between 0 (smooth) and 16."));
                if (!(l.Falloff > 0 && l.Falloff <= 8)) add(true, "light.falloff", "lights", Loc.T("The falloff of a light must be above 0 and at most 8."));
                if (!(l.ConeAngle > 0 && l.ConeAngle <= 180)) add(true, "light.cone", "lights", Loc.T("The cone angle of a light must be above 0 and at most 180 degrees."));
                if (!(l.Strength >= 0 && l.Strength <= 1)) add(true, "light.strength", "lights", Loc.T("The strength of a light must be between 0 and 1."));
                if (!(Math.Abs(l.SourceI) <= 400 && Math.Abs(l.SourceJ) <= 400 && l.SourceZ >= -50 && l.SourceZ <= 400)) add(true, "light.source", "lights", Loc.T("The source of a light must lie within 400 pixels of the asset."));
                if (!(l.Flicker >= 0 && l.Flicker <= 1)) add(true, "light.flicker", "lights", Loc.T("The flicker of a light must be between 0 and 1."));
                if (l.Color < 0 || l.Color > 0xFFFFFF) add(true, "light.color", "lights", Loc.T("The colour of a light is a number from 0 to 16777215."));
            }
            return r;
        }

        public static bool HasError(List<AssetIssue> issues) { foreach (AssetIssue i in issues) if (i.Error) return true; return false; }
    }
}
