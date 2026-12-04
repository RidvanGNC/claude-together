// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace ClaudeTogether
{
    /// <summary>How the picture of an asset is made: by a recipe (code that paints it) or from PNG files.</summary>
    enum AssetSource { Recipe, Png }

    /// <summary>The way a thing looks. The camera sees the faces that look towards +i and +j; those two views are required, the other two are their mirror images.</summary>
    enum ViewDir { PlusI = 0, PlusJ = 1, MinusI = 2, MinusJ = 3 }

    enum LightShape { Point, Cone, Area, Mask }

    enum LightWhen { Always, Night, Dark, Braking }

    /// <summary>One look of an asset from one side: a variant of its recipe or a PNG file, or the mirror of another view (only for symmetric assets).</summary>
    sealed class AssetView
    {
        public ViewDir Dir;
        public string Ref = "";
        public int MirrorOf = -1;                       // -1: not a mirror; else the (int)ViewDir this one mirrors

        public AssetView Clone() { AssetView v = new AssetView(); v.Dir = Dir; v.Ref = Ref; v.MirrorOf = MirrorOf; return v; }
    }

    /// <summary>The place an asset takes on the map: half sides along i and j in tiles, height in pixels, and where its middle lies against the point it is placed at.</summary>
    sealed class AssetFootprint
    {
        public double HalfI = 0.3, HalfJ = 0.3, Height = 20, OffsetI, OffsetJ;

        public AssetFootprint Clone() { AssetFootprint f = new AssetFootprint(); f.HalfI = HalfI; f.HalfJ = HalfJ; f.Height = Height; f.OffsetI = OffsetI; f.OffsetJ = OffsetJ; return f; }
    }

    /// <summary>A light that belongs to an asset (the light engine uses it; coordinates are local to the asset, in pixels).</summary>
    sealed class AssetLight
    {
        public LightShape Shape = LightShape.Point;
        public double SourceI, SourceJ, SourceZ;
        public int Color = 0xFFE9B0;
        public double CoreRadius = 4, OuterRadius = 24, Falloff = 1, ConeAngle = 60, Flicker;
        public double Strength = 0.6;                   // how bright the middle is, 0 to 1 (the share of the colour that covers what lies under it)
        public ViewDir Dir = ViewDir.PlusJ;
        public int Steps = 5;                           // brightness steps; 0 is a smooth light
        public LightWhen When = LightWhen.Night;

        public AssetLight Clone() { return (AssetLight)MemberwiseClone(); }
    }

    /// <summary>An asset: one kind of thing of the city, with everything that is needed to draw it, sort it and place it.</summary>
    sealed class AssetDef
    {
        public string Id = "", Name = "", NameTr = "", Category = "", Recipe = "", ItemKind = "", Notes = "";
        public string LegacyTable = "";                 // the table of numbered kinds in the painters it came from ("prop", "tree", "car", "building", "ground", "special")
        public int LegacyKind = -1;
        public AssetSource Source = AssetSource.Recipe;
        public List<AssetView> Views = new List<AssetView>();
        public AssetFootprint Footprint = new AssetFootprint();
        public List<AssetFootprint> VariantFootprints = new List<AssetFootprint>();     // by variant, when the variants differ in size (a fence along i or along j)
        public int Variants = 1;
        public bool Symmetric, Disabled;
        public List<string> Tags = new List<string>();
        public Dictionary<string, string> Params = new Dictionary<string, string>();
        public List<AssetLight> Lights = new List<AssetLight>();
        // not saved: set when the registry loads the asset
        public bool Builtin, Legacy;
        /// <summary>Not saved: a built-in asset that is painted in code and read by nothing from the registry (the furnishings of the rooms). It can be looked at, not changed.</summary>
        public bool InCode;

        public string DisplayName(string lang) { return lang == "tr" && NameTr.Length > 0 ? NameTr : Name; }

        static double R4(double x) { return double.IsNaN(x) || double.IsInfinity(x) ? x : Math.Round(x, 4); }

        /// <summary>Rounds the numbers to four decimals, so that what is saved reads back exactly.</summary>
        public void Quantize()
        {
            Action<AssetFootprint> q = delegate(AssetFootprint f) { f.HalfI = R4(f.HalfI); f.HalfJ = R4(f.HalfJ); f.Height = R4(f.Height); f.OffsetI = R4(f.OffsetI); f.OffsetJ = R4(f.OffsetJ); };
            q(Footprint);
            foreach (AssetFootprint f in VariantFootprints) q(f);
            foreach (AssetLight l in Lights) { l.SourceI = R4(l.SourceI); l.SourceJ = R4(l.SourceJ); l.SourceZ = R4(l.SourceZ); l.CoreRadius = R4(l.CoreRadius); l.OuterRadius = R4(l.OuterRadius); l.Falloff = R4(l.Falloff); l.ConeAngle = R4(l.ConeAngle); l.Flicker = R4(l.Flicker); l.Strength = R4(l.Strength); }
        }

        public AssetFootprint FootprintOf(int variant)
        {
            if (VariantFootprints.Count > 0) return VariantFootprints[((variant % VariantFootprints.Count) + VariantFootprints.Count) % VariantFootprints.Count];
            return Footprint;
        }

        public AssetView ViewOf(ViewDir d) { foreach (AssetView v in Views) if (v.Dir == d) return v; return null; }

        public AssetDef Clone()
        {
            AssetDef c = (AssetDef)MemberwiseClone();
            c.Views = new List<AssetView>(); foreach (AssetView v in Views) c.Views.Add(v.Clone());
            c.Footprint = Footprint.Clone();
            c.VariantFootprints = new List<AssetFootprint>(); foreach (AssetFootprint f in VariantFootprints) c.VariantFootprints.Add(f.Clone());
            c.Tags = new List<string>(Tags);
            c.Params = new Dictionary<string, string>(Params);
            c.Lights = new List<AssetLight>(); foreach (AssetLight l in Lights) c.Lights.Add(l.Clone());
            return c;
        }

        // ---------- the JSON form ----------

        static double D(object o, double fallback) { try { return o == null ? fallback : Convert.ToDouble(o, CultureInfo.InvariantCulture); } catch { return fallback; } }
        static int I(object o, int fallback) { try { return o == null ? fallback : Convert.ToInt32(o, CultureInfo.InvariantCulture); } catch { return fallback; } }
        static string S(object o) { return o == null ? "" : Convert.ToString(o, CultureInfo.InvariantCulture); }
        static bool B(object o) { return o is bool && (bool)o; }

        static Dictionary<string, object> FootToDict(AssetFootprint f)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["halfI"] = f.HalfI; d["halfJ"] = f.HalfJ; d["height"] = f.Height; d["offsetI"] = f.OffsetI; d["offsetJ"] = f.OffsetJ;
            return d;
        }

        static AssetFootprint FootFromDict(Dictionary<string, object> d)
        {
            AssetFootprint f = new AssetFootprint();
            f.HalfI = D(Get(d, "halfI"), f.HalfI); f.HalfJ = D(Get(d, "halfJ"), f.HalfJ); f.Height = D(Get(d, "height"), f.Height); f.OffsetI = D(Get(d, "offsetI"), 0); f.OffsetJ = D(Get(d, "offsetJ"), 0);
            return f;
        }

        static object Get(Dictionary<string, object> d, string key) { object o; return d != null && d.TryGetValue(key, out o) ? o : null; }

        /// <summary>The items of a JSON array as the serializer gives it (an object[] or an ArrayList), or null.</summary>
        public static System.Collections.IEnumerable Items(object o) { return o is object[] ? (System.Collections.IEnumerable)(object[])o : o as System.Collections.ArrayList; }

        public Dictionary<string, object> ToDict()
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["id"] = Id; d["name"] = Name; d["nameTr"] = NameTr; d["category"] = Category;
            d["source"] = Source.ToString(); d["recipe"] = Recipe; d["itemKind"] = ItemKind; d["notes"] = Notes;
            d["legacyTable"] = LegacyTable; d["legacyKind"] = LegacyKind;
            List<object> views = new List<object>();
            foreach (AssetView v in Views) { Dictionary<string, object> vd = new Dictionary<string, object>(); vd["dir"] = v.Dir.ToString(); vd["ref"] = v.Ref; vd["mirrorOf"] = v.MirrorOf; views.Add(vd); }
            d["views"] = views;
            d["footprint"] = FootToDict(Footprint);
            List<object> vf = new List<object>(); foreach (AssetFootprint f in VariantFootprints) vf.Add(FootToDict(f));
            d["variantFootprints"] = vf;
            d["variants"] = Variants; d["symmetric"] = Symmetric; d["disabled"] = Disabled;
            d["tags"] = new List<object>(Tags.ConvertAll(delegate(string t) { return (object)t; }));
            Dictionary<string, object> pd = new Dictionary<string, object>(); foreach (KeyValuePair<string, string> kv in Params) pd[kv.Key] = kv.Value;
            d["params"] = pd;
            List<object> lights = new List<object>();
            foreach (AssetLight l in Lights)
            {
                Dictionary<string, object> ld = new Dictionary<string, object>();
                ld["shape"] = l.Shape.ToString(); ld["sourceI"] = l.SourceI; ld["sourceJ"] = l.SourceJ; ld["sourceZ"] = l.SourceZ; ld["color"] = l.Color;
                ld["coreRadius"] = l.CoreRadius; ld["outerRadius"] = l.OuterRadius; ld["falloff"] = l.Falloff; ld["coneAngle"] = l.ConeAngle; ld["flicker"] = l.Flicker;
                ld["dir"] = l.Dir.ToString(); ld["steps"] = l.Steps; ld["when"] = l.When.ToString(); ld["strength"] = l.Strength;
                lights.Add(ld);
            }
            d["lights"] = lights;
            return d;
        }

        static T Enum_<T>(object o, T fallback) where T : struct { T r; return Enum.TryParse<T>(S(o), true, out r) ? r : fallback; }

        public static AssetDef FromDict(Dictionary<string, object> d)
        {
            AssetDef a = new AssetDef();
            a.Id = S(Get(d, "id")); a.Name = S(Get(d, "name")); a.NameTr = S(Get(d, "nameTr")); a.Category = S(Get(d, "category"));
            a.Source = Enum_(Get(d, "source"), AssetSource.Recipe); a.Recipe = S(Get(d, "recipe")); a.ItemKind = S(Get(d, "itemKind")); a.Notes = S(Get(d, "notes"));
            a.LegacyTable = S(Get(d, "legacyTable")); a.LegacyKind = I(Get(d, "legacyKind"), -1);
            System.Collections.IEnumerable views = Items(Get(d, "views"));
            if (views != null)
                foreach (object o in views)
                {
                    Dictionary<string, object> vd = o as Dictionary<string, object>; if (vd == null) continue;
                    AssetView v = new AssetView(); v.Dir = Enum_(Get(vd, "dir"), ViewDir.PlusI); v.Ref = S(Get(vd, "ref")); v.MirrorOf = I(Get(vd, "mirrorOf"), -1);
                    a.Views.Add(v);
                }
            Dictionary<string, object> fp = Get(d, "footprint") as Dictionary<string, object>;
            if (fp != null) a.Footprint = FootFromDict(fp);
            System.Collections.IEnumerable vf = Items(Get(d, "variantFootprints"));
            if (vf != null) foreach (object o in vf) { Dictionary<string, object> fd = o as Dictionary<string, object>; if (fd != null) a.VariantFootprints.Add(FootFromDict(fd)); }
            a.Variants = I(Get(d, "variants"), 1); a.Symmetric = B(Get(d, "symmetric")); a.Disabled = B(Get(d, "disabled"));
            System.Collections.IEnumerable tags = Items(Get(d, "tags"));
            if (tags != null) foreach (object o in tags) a.Tags.Add(S(o));
            Dictionary<string, object> pd = Get(d, "params") as Dictionary<string, object>;
            if (pd != null) foreach (KeyValuePair<string, object> kv in pd) a.Params[kv.Key] = S(kv.Value);
            System.Collections.IEnumerable lights = Items(Get(d, "lights"));
            if (lights != null)
                foreach (object o in lights)
                {
                    Dictionary<string, object> ld = o as Dictionary<string, object>; if (ld == null) continue;
                    AssetLight l = new AssetLight();
                    l.Shape = Enum_(Get(ld, "shape"), LightShape.Point); l.SourceI = D(Get(ld, "sourceI"), 0); l.SourceJ = D(Get(ld, "sourceJ"), 0); l.SourceZ = D(Get(ld, "sourceZ"), 0);
                    l.Color = I(Get(ld, "color"), l.Color); l.CoreRadius = D(Get(ld, "coreRadius"), l.CoreRadius); l.OuterRadius = D(Get(ld, "outerRadius"), l.OuterRadius);
                    l.Falloff = D(Get(ld, "falloff"), 1); l.ConeAngle = D(Get(ld, "coneAngle"), 60); l.Flicker = D(Get(ld, "flicker"), 0);
                    l.Dir = Enum_(Get(ld, "dir"), ViewDir.PlusJ); l.Steps = I(Get(ld, "steps"), 5); l.When = Enum_(Get(ld, "when"), LightWhen.Night); l.Strength = D(Get(ld, "strength"), 0.6);
                    a.Lights.Add(l);
                }
            return a;
        }
    }
}
