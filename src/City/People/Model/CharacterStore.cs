// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace ClaudeTogether
{
    /// <summary>A person the user made and kept.</summary>
    sealed class SavedCharacter
    {
        public string Name = "";
        public CharacterLook Look = new CharacterLook();
    }

    /// <summary>
    /// The characters the user made, in characters.json of the assets folder. Nothing is lost: the file before the last change is kept beside it
    /// (.old), a character that is deleted moves to the list of the removed ones, and a file that cannot be read is moved aside before anything
    /// is written. A character with the name of an account is how that account's worker looks when it goes out.
    /// </summary>
    sealed class CharacterStore
    {
        readonly string dir;
        readonly List<SavedCharacter> list = new List<SavedCharacter>();
        readonly List<object> removed = new List<object>();
        string damaged = "";

        static CharacterStore shared;
        public static CharacterStore Current { get { if (shared == null) shared = new CharacterStore(Paths.AssetsDir); return shared; } }
        public static void ResetShared() { shared = null; }

        /// <summary>Raised after every change that was saved.</summary>
        public static int Version;

        public CharacterStore(string folder) { dir = folder; Reload(); }

        public string FilePath { get { return Path.Combine(dir, "characters.json"); } }
        public string LoadIssue { get { return damaged; } }
        public IList<SavedCharacter> All { get { return list.AsReadOnly(); } }
        public int RemovedCount { get { return removed.Count; } }

        public SavedCharacter Find(string name)
        {
            string n = (name ?? "").Trim();
            foreach (SavedCharacter c in list) if (string.Equals(c.Name, n, StringComparison.OrdinalIgnoreCase)) return c;
            return null;
        }

        public void Reload()
        {
            list.Clear(); removed.Clear(); damaged = "";
            if (!File.Exists(FilePath)) return;
            try
            {
                Dictionary<string, object> root = new JavaScriptSerializer().DeserializeObject(File.ReadAllText(FilePath)) as Dictionary<string, object>;
                if (root == null) { damaged = "characters.json is not an object"; return; }
                object o;
                if (root.TryGetValue("characters", out o) && o is object[])
                    foreach (object x in (object[])o)
                    {
                        Dictionary<string, object> d = x as Dictionary<string, object>;
                        if (d == null) continue;
                        SavedCharacter c = new SavedCharacter();
                        c.Name = CleanName(Text(d, "name"));
                        c.Look = FromDict(d);
                        if (c.Name.Length > 0 && Find(c.Name) == null) list.Add(c);
                    }
                if (root.TryGetValue("removed", out o) && o is object[]) removed.AddRange((object[])o);
            }
            catch (Exception e) { damaged = "characters.json could not be read: " + e.Message; list.Clear(); removed.Clear(); }
        }

        /// <summary>The name as it is kept: trimmed, one line, at most 40 characters.</summary>
        public static string CleanName(string name)
        {
            string n = (name ?? "").Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
            return n.Length > 40 ? n.Substring(0, 40).Trim() : n;
        }

        /// <summary>Keeps a person under a name; one that had the name before moves to the removed ones.</summary>
        public bool Save(string name, CharacterLook look, out string why)
        {
            why = "";
            string n = CleanName(name);
            if (n.Length == 0) { why = Loc.T("Give the character a name."); return false; }
            List<SavedCharacter> before = new List<SavedCharacter>(list);
            int gone = removed.Count;
            SavedCharacter old = Find(n);
            SavedCharacter c = new SavedCharacter();
            c.Name = n; c.Look = look.Copy(); c.Look.Fit();
            if (old == null) list.Add(c);
            else { removed.Add(Removed(old)); list[list.IndexOf(old)] = c; }
            if (Commit(out why)) return true;
            list.Clear(); list.AddRange(before); removed.RemoveRange(gone, removed.Count - gone);
            return false;
        }

        public bool Delete(string name, out string why)
        {
            why = "";
            SavedCharacter c = Find(name);
            if (c == null) { why = Loc.T("There is no character called {0}.", name); return false; }
            int at = list.IndexOf(c), gone = removed.Count;
            removed.Add(Removed(c)); list.RemoveAt(at);
            if (Commit(out why)) return true;
            list.Insert(at, c); removed.RemoveRange(gone, removed.Count - gone);
            return false;
        }

        static Dictionary<string, object> Removed(SavedCharacter c)
        {
            Dictionary<string, object> d = ToDict(c.Name, c.Look);
            d["removed"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return d;
        }

        bool Commit(out string why)
        {
            why = "";
            try
            {
                Directory.CreateDirectory(dir);
                if (damaged.Length > 0 && File.Exists(FilePath)) File.Move(FilePath, FilePath + ".old-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
                List<object> all = new List<object>();
                foreach (SavedCharacter c in list) all.Add(ToDict(c.Name, c.Look));
                Dictionary<string, object> root = new Dictionary<string, object>();
                root["version"] = 1; root["characters"] = all; root["removed"] = removed;
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(root));
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, FilePath + ".old"); else File.Move(tmp, FilePath);
                damaged = "";
                Version++;
                return true;
            }
            catch (Exception e) { why = Loc.T("The characters could not be saved: {0}", e.Message); return false; }
        }

        public static Dictionary<string, object> ToDict(string name, CharacterLook l)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d["name"] = name; d["body"] = l.Body.ToString(); d["skin"] = l.Skin; d["hair"] = l.Hair.ToString(); d["hairColour"] = l.HairColour;
            d["head"] = l.Head.ToString(); d["headColour"] = l.HeadColour.ToString("X6");
            d["top"] = l.Top.ToString(); d["topColour"] = l.TopColour.ToString("X6");
            d["bottom"] = l.Bottom.ToString(); d["bottomColour"] = l.BottomColour.ToString("X6");
            d["shoes"] = l.Shoes.ToString(); d["shoeColour"] = l.ShoeColour.ToString("X6");
            return d;
        }

        /// <summary>A look from what was read; whatever is missing or strange stays as a new person has it, and nothing a body is not offered is worn.</summary>
        public static CharacterLook FromDict(Dictionary<string, object> d)
        {
            CharacterLook l = new CharacterLook();
            l.Body = Value(d, "body", BodyKind.Man); l.Hair = Value(d, "hair", HairStyle.Short);
            l.Skin = Number(d, "skin", 1); l.HairColour = Number(d, "hairColour", 1);
            l.Head = Value(d, "head", HeadGear.None); l.Top = Value(d, "top", TopKind.None); l.Bottom = Value(d, "bottom", BottomKind.None); l.Shoes = Value(d, "shoes", ShoeKind.None);
            l.HeadColour = Rgb(d, "headColour", l.HeadColour); l.TopColour = Rgb(d, "topColour", l.TopColour); l.BottomColour = Rgb(d, "bottomColour", l.BottomColour); l.ShoeColour = Rgb(d, "shoeColour", l.ShoeColour);
            l.Fit();
            return l;
        }

        static string Text(Dictionary<string, object> d, string key) { object o; return d.TryGetValue(key, out o) && o != null ? Convert.ToString(o) : ""; }

        static T Value<T>(Dictionary<string, object> d, string key, T otherwise)
        {
            string s = Text(d, key);
            foreach (T v in Enum.GetValues(typeof(T))) if (v.ToString() == s) return v;
            return otherwise;
        }

        static int Number(Dictionary<string, object> d, string key, int otherwise) { int n; return int.TryParse(Text(d, key), out n) && n >= 0 && n < 1000 ? n : otherwise; }

        static int Rgb(Dictionary<string, object> d, string key, int otherwise)
        {
            int n;
            return int.TryParse(Text(d, key), System.Globalization.NumberStyles.HexNumber, null, out n) && n >= 0 && n <= 0xFFFFFF ? n : otherwise;
        }
    }
}
