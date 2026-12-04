// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace ClaudeTogether
{
    /// <summary>
    /// All the assets of the city: the built-in ones (from <see cref="AssetBuiltins"/>) and what the user changed or added, kept in <c>city.json</c> in the assets folder
    /// (PNG pictures of the user's assets lie beside it, in <c>user</c>). Everything that changes an asset goes through here, and through the validator.
    /// </summary>
    sealed class AssetRegistry
    {
        readonly string dir;
        readonly Dictionary<string, AssetDef> builtin = new Dictionary<string, AssetDef>(), current = new Dictionary<string, AssetDef>();
        readonly List<AssetCategory> cats = new List<AssetCategory>();
        readonly HashSet<string> recipes = new HashSet<string>(), disabled = new HashSet<string>();
        readonly List<string> loadIssues = new List<string>();
        AssetDef[] propIndex = new AssetDef[0], treeIndex = new AssetDef[0], carIndex = new AssetDef[0];

        /// <summary>Raised after anything changed (so caches of the renderer can be thrown away).</summary>
        public event Action Changed;
        /// <summary>Set by the code that places assets: tells whether something on the map still uses an asset (it cannot then be deleted).</summary>
        public Func<string, bool> InUse;
        public int Version { get; private set; }

        static AssetRegistry shared;
        /// <summary>The registry of the program (in the assets folder of the user).</summary>
        public static AssetRegistry Current { get { if (shared == null) shared = new AssetRegistry(Paths.AssetsDir); return shared; } }
        /// <summary>Forgets the shared registry (tests that move the home folder).</summary>
        public static void ResetShared() { shared = null; }

        public AssetRegistry(string folder) { dir = folder; Reload(); }

        public string Folder { get { return dir; } }
        public string UserFolder { get { return Path.Combine(dir, "user"); } }
        string FilePath { get { return Path.Combine(dir, "city.json"); } }
        public List<string> LoadIssues { get { return loadIssues; } }

        // ---------- loading ----------

        public void Reload()
        {
            builtin.Clear(); current.Clear(); cats.Clear(); recipes.Clear(); disabled.Clear(); loadIssues.Clear();
            cats.AddRange(AssetCategories.Default());
            AssetBuiltins.Register(this);
            LoadOverlay();
            foreach (string id in disabled) { AssetDef d; if (current.TryGetValue(id, out d) && !d.InCode) d.Disabled = true; }
            Rebuild();
        }

        /// <summary>Called by <see cref="AssetBuiltins"/>: registers an asset that exists in code.</summary>
        public void AddBuiltin(AssetDef d)
        {
            d.Builtin = true;
            d.Legacy = !Complete(d);
            if (d.Source == AssetSource.Recipe && d.Recipe.Length > 0) recipes.Add(d.Recipe);
            builtin[d.Id] = d.Clone();
            current[d.Id] = d;
        }

        bool Complete(AssetDef d)
        {
            AssetDef strict = d.Clone(); strict.Legacy = false;
            AssetContext ctx = Context(null);
            ctx.RecipeKnown = delegate(string r) { return true; };
            foreach (AssetIssue i in AssetValidator.Check(strict, ctx)) if (i.Error && i.Field == "views") return false;
            return true;
        }

        AssetContext Context(string existingId)
        {
            AssetContext c = new AssetContext();
            c.HasCategory = delegate(string id) { return cats.Any(delegate(AssetCategory k) { return k.Id == id; }); };
            c.IdTaken = delegate(string id) { return existingId == null && current.ContainsKey(id); };
            c.RecipeKnown = delegate(string r) { return recipes.Contains(r); };
            c.PngExists = delegate(string f) { return File.Exists(Path.Combine(UserFolder, f)); };
            return c;
        }

        void LoadOverlay()
        {
            if (!File.Exists(FilePath)) return;
            Dictionary<string, object> root;
            try { root = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(File.ReadAllText(FilePath)) as Dictionary<string, object>; }
            catch (Exception e) { loadIssues.Add("city.json could not be read: " + e.Message); return; }
            if (root == null) { loadIssues.Add("city.json is not an object"); return; }
            object o;
            if (root.TryGetValue("categories", out o) && AssetDef.Items(o) != null)
                foreach (object c in AssetDef.Items(o))
                {
                    Dictionary<string, object> cd = c as Dictionary<string, object>;
                    if (cd == null) continue;
                    AssetCategory k = new AssetCategory(); k.Id = Convert.ToString(cd.ContainsKey("id") ? cd["id"] : ""); k.Name = Convert.ToString(cd.ContainsKey("name") ? cd["name"] : ""); k.NameTr = Convert.ToString(cd.ContainsKey("nameTr") ? cd["nameTr"] : "");
                    string why;
                    if (!CategoryValid(k, out why)) { loadIssues.Add("category " + k.Id + ": " + why); continue; }
                    cats.Add(k);
                }
            if (root.TryGetValue("disabled", out o) && AssetDef.Items(o) != null) foreach (object x in AssetDef.Items(o)) disabled.Add(Convert.ToString(x));
            if (root.TryGetValue("assets", out o) && AssetDef.Items(o) != null)
                foreach (object a in AssetDef.Items(o))
                {
                    Dictionary<string, object> ad = a as Dictionary<string, object>;
                    if (ad == null) continue;
                    AssetDef d = AssetDef.FromDict(ad);
                    bool isBuiltin = builtin.ContainsKey(d.Id);
                    if (isBuiltin && builtin[d.Id].InCode) { loadIssues.Add(d.Id + ": " + InCodeWhy(d.Id)); continue; }
                    d.Builtin = isBuiltin; d.Legacy = false;
                    List<AssetIssue> issues = AssetValidator.Check(d, Context(isBuiltin ? d.Id : null));
                    if (AssetValidator.HasError(issues)) { loadIssues.Add(d.Id + ": " + issues.First(delegate(AssetIssue i) { return i.Error; }).Message); continue; }
                    current[d.Id] = d;
                }
        }

        // ---------- reading ----------

        public List<AssetCategory> Categories { get { return new List<AssetCategory>(cats); } }
        public AssetCategory Category(string id) { return cats.FirstOrDefault(delegate(AssetCategory k) { return k.Id == id; }); }

        public AssetDef Get(string id) { AssetDef d; return current.TryGetValue(id, out d) ? d : null; }

        public List<AssetDef> All(bool includeDisabled)
        {
            List<AssetDef> l = new List<AssetDef>();
            foreach (AssetDef d in current.Values) if (includeDisabled || !d.Disabled) l.Add(d);
            l.Sort(delegate(AssetDef a, AssetDef b) { int c = string.CompareOrdinal(a.Category, b.Category); return c != 0 ? c : string.CompareOrdinal(a.Id, b.Id); });
            return l;
        }

        /// <summary>The assets of a category: a top group (decor) includes its sub-groups (decor/street).</summary>
        public List<AssetDef> InCategory(string category, bool includeDisabled)
        {
            return All(includeDisabled).Where(delegate(AssetDef d) { return d.Category == category || d.Category.StartsWith(category + "/"); }).ToList();
        }

        public List<AssetDef> Search(string text)
        {
            string t = (text ?? "").Trim().ToLowerInvariant();
            return All(true).Where(delegate(AssetDef d)
            {
                if (t.Length == 0) return true;
                return d.Id.Contains(t) || d.Name.ToLowerInvariant().Contains(t) || d.NameTr.ToLowerInvariant().Contains(t) || d.Tags.Contains(t) || d.Category.Contains(t);
            }).ToList();
        }

        /// <summary>Assets that still lack their two required views (the catalogue of the rooms cannot be given any, so it is not a thing to do).</summary>
        public List<AssetDef> Incomplete() { return All(true).Where(delegate(AssetDef d) { return !d.InCode && (d.Legacy || !Complete(d)); }).ToList(); }

        /// <summary>Why an asset of the catalogue of the rooms cannot be changed.</summary>
        public static string InCodeWhy(string id) { return Loc.T("{0} belongs to a room and is painted in code: it can be looked at, not changed.", id); }

        bool IsInCode(string id) { AssetDef d; return current.TryGetValue(id, out d) && d.InCode; }

        public bool IsModified(string id)
        {
            AssetDef d, b;
            if (!current.TryGetValue(id, out d) || !builtin.TryGetValue(id, out b)) return false;
            return Json(Strip(d.ToDict())) != Json(Strip(b.ToDict()));
        }

        /// <summary>The asset made from a numbered kind of the painters (table: prop, tree, car, building, ground, special).</summary>
        public AssetDef ByLegacy(string table, int kind)
        {
            foreach (AssetDef d in current.Values) if (d.LegacyKind == kind && d.LegacyTable == table) return d;
            return null;
        }

        /// <summary>Fast lookups for the renderer (arrays kept up to date by <see cref="Rebuild"/>).</summary>
        public AssetDef Prop(int kind) { return kind >= 0 && kind < propIndex.Length ? propIndex[kind] : null; }
        public AssetDef Tree(int kind) { return kind >= 0 && kind < treeIndex.Length ? treeIndex[kind] : null; }
        public AssetDef Car(int kind) { return kind >= 0 && kind < carIndex.Length ? carIndex[kind] : null; }

        void Rebuild()
        {
            propIndex = Index("prop"); treeIndex = Index("tree"); carIndex = Index("car");
            Version++;
        }

        AssetDef[] Index(string table)
        {
            int max = -1;
            foreach (AssetDef d in current.Values) if (d.LegacyTable == table && d.LegacyKind > max) max = d.LegacyKind;
            AssetDef[] a = new AssetDef[max + 1];
            foreach (AssetDef d in current.Values) if (d.LegacyTable == table && d.LegacyKind >= 0) a[d.LegacyKind] = d;
            return a;
        }

        // ---------- changing ----------

        public List<AssetIssue> Validate(AssetDef d) { return AssetValidator.Check(d, Context(current.ContainsKey(d.Id) ? d.Id : null)); }

        /// <summary>Adds a new asset of the user. False (with the issues) when it breaks a rule or the id is taken.</summary>
        public bool Add(AssetDef def, out List<AssetIssue> issues)
        {
            AssetDef d = def.Clone(); d.Legacy = false; d.Builtin = false; d.InCode = false; d.Quantize();
            issues = AssetValidator.Check(d, Context(null));
            if (AssetValidator.HasError(issues)) return false;
            current[d.Id] = d;
            if (!Commit(issues)) { current.Remove(d.Id); return false; }
            return true;
        }

        /// <summary>Saves a changed asset (a built-in one or the user's). A legacy asset has to be complete when it is saved again.</summary>
        public bool Update(AssetDef def, out List<AssetIssue> issues)
        {
            if (!current.ContainsKey(def.Id)) { issues = new List<AssetIssue>(); issues.Add(new AssetIssue(true, "id.unknown", "id", Loc.T("There is no asset with the id {0}.", def.Id))); return false; }
            if (IsInCode(def.Id)) { issues = new List<AssetIssue>(); issues.Add(new AssetIssue(true, "asset.incode", "id", InCodeWhy(def.Id))); return false; }
            AssetDef d = def.Clone(); d.Legacy = false; d.Builtin = builtin.ContainsKey(d.Id); d.InCode = false; d.Disabled = current[d.Id].Disabled; d.Quantize();
            issues = AssetValidator.Check(d, Context(d.Id));
            if (AssetValidator.HasError(issues)) return false;
            AssetDef old = current[d.Id];
            current[d.Id] = d;
            if (!Commit(issues)) { current[d.Id] = old; return false; }
            return true;
        }

        /// <summary>Deletes an asset of the user, or switches off a built-in one (it can be restored). False when something on the map still uses it.</summary>
        public bool Delete(string id, out string why)
        {
            why = "";
            AssetDef d;
            if (!current.TryGetValue(id, out d)) { why = Loc.T("There is no asset with the id {0}.", id); return false; }
            if (d.InCode) { why = InCodeWhy(id); return false; }
            if (InUse != null && InUse(id)) { why = Loc.T("{0} is still used on the map.", id); return false; }
            List<AssetIssue> dummy = new List<AssetIssue>();
            if (d.Builtin) { d.Disabled = true; disabled.Add(id); }
            else { current.Remove(id); disabled.Remove(id); }
            if (!Commit(dummy)) { why = dummy.Count > 0 ? dummy[0].Message : ""; return false; }
            if (!d.Builtin) RemoveUnusedPng(d);
            return true;
        }

        /// <summary>Brings back a built-in asset that was switched off or changed.</summary>
        public bool Restore(string id)
        {
            AssetDef b;
            if (!builtin.TryGetValue(id, out b)) return false;
            current[id] = b.Clone(); disabled.Remove(id);
            return Commit(new List<AssetIssue>());
        }

        void RemoveUnusedPng(AssetDef d)
        {
            foreach (AssetView v in d.Views)
            {
                if (v.MirrorOf >= 0 || string.IsNullOrEmpty(v.Ref)) continue;
                bool used = current.Values.Any(delegate(AssetDef o) { return o.Views.Any(delegate(AssetView w) { return w.Ref == v.Ref; }); });
                string p = Path.Combine(UserFolder, v.Ref);
                try { if (!used && File.Exists(p)) File.Delete(p); } catch { }
            }
        }

        /// <summary>Copies a PNG into the assets folder of the user for a view of an asset. Checks that it is a PNG of a sensible size.</summary>
        public bool ImportPng(string sourcePath, string assetId, ViewDir view, out string file, out string why)
        {
            file = ""; why = "";
            try
            {
                if (!File.Exists(sourcePath)) { why = Loc.T("The file {0} is not there.", sourcePath); return false; }
                FileInfo fi = new FileInfo(sourcePath);
                if (fi.Length > 2 * 1024 * 1024) { why = Loc.T("The picture is bigger than 2 MB."); return false; }
                byte[] head = new byte[24];
                using (FileStream s = File.OpenRead(sourcePath)) { if (s.Read(head, 0, 24) < 24) { why = Loc.T("This is not a PNG picture."); return false; } }
                byte[] sig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
                for (int k = 0; k < 8; k++) if (head[k] != sig[k]) { why = Loc.T("This is not a PNG picture."); return false; }
                int w = (head[16] << 24) | (head[17] << 16) | (head[18] << 8) | head[19], h = (head[20] << 24) | (head[21] << 16) | (head[22] << 8) | head[23];
                if (w < 8 || h < 8 || w > 1024 || h > 1024) { why = Loc.T("The picture must be between 8 and 1024 pixels wide and high."); return false; }
                string name = Regex.Replace(assetId.ToLowerInvariant(), "[^a-z0-9]+", "-") + "-" + view.ToString().ToLowerInvariant() + ".png";
                Directory.CreateDirectory(UserFolder);
                File.Copy(sourcePath, Path.Combine(UserFolder, name), true);
                file = name;
                return true;
            }
            catch (Exception e) { why = e.Message; return false; }
        }

        // ---------- categories ----------

        static readonly Regex CatId = new Regex("^[a-z0-9]+(/[a-z0-9_-]+)?$", RegexOptions.Compiled);

        bool CategoryValid(AssetCategory k, out string why)
        {
            why = "";
            if (!CatId.IsMatch(k.Id ?? "") || k.Id.Length > 40) { why = Loc.T("A category id is one or two lowercase words (decor or decor/street)."); return false; }
            if (string.IsNullOrWhiteSpace(k.Name) || k.Name.Length > 40) { why = Loc.T("The name of a category must not be empty and at most 40 characters."); return false; }
            if (!k.IsTop && Category(k.Parent) == null) { why = Loc.T("The group {0} does not exist.", k.Parent); return false; }
            return true;
        }

        public bool AddCategory(string id, string name, string nameTr, out string why)
        {
            AssetCategory k = new AssetCategory(); k.Id = id; k.Name = name; k.NameTr = nameTr ?? ""; k.Builtin = false;
            if (!CategoryValid(k, out why)) return false;
            if (Category(id) != null) { why = Loc.T("The category {0} exists already.", id); return false; }
            cats.Add(k);
            List<AssetIssue> dummy = new List<AssetIssue>();
            if (!Commit(dummy)) { cats.Remove(k); why = dummy.Count > 0 ? dummy[0].Message : ""; return false; }
            return true;
        }

        public bool DeleteCategory(string id, out string why)
        {
            why = "";
            AssetCategory k = Category(id);
            if (k == null) { why = Loc.T("The category {0} does not exist.", id); return false; }
            if (k.Builtin) { why = Loc.T("A built-in category cannot be deleted."); return false; }
            if (current.Values.Any(delegate(AssetDef d) { return d.Category == id || d.Category.StartsWith(id + "/"); }) || cats.Any(delegate(AssetCategory c) { return c.Parent == id; })) { why = Loc.T("The category {0} is not empty.", id); return false; }
            cats.Remove(k);
            List<AssetIssue> dummy = new List<AssetIssue>();
            if (!Commit(dummy)) { cats.Add(k); why = dummy.Count > 0 ? dummy[0].Message : ""; return false; }
            return true;
        }

        // ---------- keeping ----------

        static Dictionary<string, object> Strip(Dictionary<string, object> d) { d.Remove("disabled"); return d; }
        static string Json(object o) { return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(o); }

        bool Commit(List<AssetIssue> issues)
        {
            try
            {
                Dictionary<string, object> root = new Dictionary<string, object>();
                root["version"] = 1;
                List<object> cl = new List<object>();
                foreach (AssetCategory k in cats) if (!k.Builtin) { Dictionary<string, object> kd = new Dictionary<string, object>(); kd["id"] = k.Id; kd["name"] = k.Name; kd["nameTr"] = k.NameTr; cl.Add(kd); }
                root["categories"] = cl;
                root["disabled"] = disabled.OrderBy(delegate(string s) { return s; }).Select(delegate(string s) { return (object)s; }).ToList();
                List<object> al = new List<object>();
                foreach (AssetDef d in current.Values.OrderBy(delegate(AssetDef x) { return x.Id; }))
                    if (!d.Builtin || IsModified(d.Id)) al.Add(Strip(d.ToDict()));
                root["assets"] = al;
                Directory.CreateDirectory(dir);
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, Json(root));
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath);
            }
            catch (Exception e)
            {
                issues.Add(new AssetIssue(true, "io", "file", Loc.T("The assets could not be saved: {0}", e.Message)));
                return false;
            }
            Rebuild();
            if (Changed != null) Changed();
            return true;
        }
    }
}
