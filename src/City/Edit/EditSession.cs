// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One thing that can be placed: an ordinary building, a tree or a small thing of an asset.</summary>
    sealed class EditTemplate
    {
        public EditKind Kind;
        public int Number;                 // the kind of building (0 to 3), of tree or of thing
        public string Name = "";

        public object Make(double i, double j, int seed)
        {
            if (Kind == EditKind.Building) return City.NewBuilding(Number, i, j, seed);
            if (Kind == EditKind.Tree) { CityTree t = new CityTree(); t.I = i; t.J = j; t.Kind = Number; t.Seed = seed; return t; }
            CityProp p = new CityProp(); p.I = i; p.J = j; p.Kind = Number; p.Seed = seed; return p;
        }
    }

    /// <summary>What the editor can place: from the asset registry (buildings are four ordinary kinds).</summary>
    static class EditPalette
    {
        public static List<EditTemplate> Items()
        {
            List<EditTemplate> l = new List<EditTemplate>();
            string[] names = { "House", "Flats", "Office block", "Shop" };
            for (int k = 0; k < 4; k++) { EditTemplate t = new EditTemplate(); t.Kind = EditKind.Building; t.Number = k; t.Name = Loc.T(names[k]); l.Add(t); }
            foreach (AssetDef a in AssetRegistry.Current.All(false))
            {
                bool tree = a.LegacyTable == "tree", prop = a.LegacyTable == "prop";
                if ((!tree && !prop) || a.LegacyKind < 0) continue;
                if (prop && (a.LegacyKind == 40 || a.LegacyKind == 47 || a.LegacyKind == 48 || a.LegacyKind == 11)) continue;
                EditTemplate t = new EditTemplate(); t.Kind = tree ? EditKind.Tree : EditKind.Prop; t.Number = a.LegacyKind; t.Name = a.DisplayName(Loc.Lang);
                l.Add(t);
            }
            return l;
        }
    }

    /// <summary>One reversible change of one object: it is added, deleted, moved to another lot or changed in place. Undo puts back the exact state and the exact place in the list.</summary>
    sealed class EditChange
    {
        public object Obj;
        public CityLot LotBefore, LotAfter;
        public int IndexBefore = -1, IndexAfter = -1;
        public object Before, After;
        public string Name = "";

        public void Do()
        {
            EditKind k = EditGeom.KindOf(Obj);
            if (LotBefore != null) EditGeom.ListOf(LotBefore, k).Remove(Obj);
            if (After != null) EditGeom.CopyInto(After, Obj);
            if (LotAfter != null) { IList list = EditGeom.ListOf(LotAfter, k); int at = IndexAfter < 0 || IndexAfter > list.Count ? list.Count : IndexAfter; list.Insert(at, Obj); }
        }

        public void Undo()
        {
            EditKind k = EditGeom.KindOf(Obj);
            if (LotAfter != null) EditGeom.ListOf(LotAfter, k).Remove(Obj);
            if (Before != null) EditGeom.CopyInto(Before, Obj);
            if (LotBefore != null) { IList list = EditGeom.ListOf(LotBefore, k); int at = IndexBefore < 0 || IndexBefore > list.Count ? list.Count : IndexBefore; list.Insert(at, Obj); }
        }
    }

    /// <summary>
    /// An editing session of the city: the selected thing, the clipboard, the undo and redo stacks. Every change goes through the rules (<see cref="EditRules"/>) and is refused with a reason
    /// when it breaks one; nothing half-done is ever left. The map file is written by <see cref="Save"/>.
    /// </summary>
    sealed class EditSession
    {
        readonly List<EditChange> undo = new List<EditChange>(), redo = new List<EditChange>();
        object clipboard;
        public object Selected;
        /// <summary>Raised by every change, undo and redo: whatever caches what the lots hold looks again when it differs.</summary>
        public int Version;
        public bool Dirty;
        public string LastWhy = "";

        public bool CanUndo { get { return undo.Count > 0; } }
        public bool CanRedo { get { return redo.Count > 0; } }
        public bool HasClipboard { get { return clipboard != null; } }
        public int UndoCount { get { return undo.Count; } }
        public string UndoName { get { return undo.Count > 0 ? undo[undo.Count - 1].Name : ""; } }

        public static double Snap(EditKind k, double v) { double s = k == EditKind.Building ? 0.5 : 0.25; return Math.Round(v / s) * s; }

        // ---------- finding things ----------

        /// <summary>The thing at a place of the ground (tiles), small things before trees before buildings; null when there is none.</summary>
        public object Find(double i, double j)
        {
            object best = null; double bestArea = double.MaxValue;
            int bi0 = Math.Max(CityMap.BiMin, City.Block((int)Math.Floor(i - 2))), bi1 = Math.Min(CityMap.BiMax, City.Block((int)Math.Floor(i + 2)));
            int bj0 = Math.Max(CityMap.BjMin, City.Block((int)Math.Floor(j - 2))), bj1 = Math.Min(CityMap.BeachBj, City.Block((int)Math.Floor(j + 2)));
            if (j >= CityMap.BeachBj * City.P) bj0 = CityMap.BeachBj;
            for (int bi = bi0; bi <= bi1; bi++)
                for (int bj = bj0; bj <= bj1; bj++)
                {
                    CityLot l = City.Lot(bi, bj);
                    foreach (object o in AllObjects(l))
                    {
                        double a0, a1, b0, b1; EditGeom.Footprint(o, out a0, out a1, out b0, out b1);
                        bool point = !(o is CityBuilding);
                        double m = point ? 0.18 : 0;
                        if (i < a0 - m || i > a1 + m || j < b0 - m || j > b1 + m) continue;
                        double area = (a1 - a0 + 2 * m) * (b1 - b0 + 2 * m) * (point ? 1 : 100);
                        if (area < bestArea) { best = o; bestArea = area; }
                    }
                }
            return best;
        }

        public static IEnumerable<object> AllObjects(CityLot l)
        {
            foreach (CityProp p in l.Props) yield return p;
            foreach (CityTree t in l.Trees) yield return t;
            foreach (CityBuilding b in l.Buildings) yield return b;
        }

        // ---------- checking and doing ----------

        string Fail(string why) { LastWhy = why; return why; }

        string Run(EditChange c, object candidate, object live)
        {
            string why = EditRules.Check(candidate, live);
            if (why != null) return Fail(why);
            c.Do();
            undo.Add(c); redo.Clear();
            Version++; Dirty = true; LastWhy = "";
            return null;
        }

        /// <summary>Why a thing may not be moved to a place (null when it may). Nothing changes.</summary>
        public string WhyNotMove(object o, double i, double j)
        {
            if (EditGeom.Locked(o)) return Loc.T("This cannot be moved");
            object cand = EditGeom.Clone(o);
            EditGeom.SetAnchor(cand, Snap(EditGeom.KindOf(o), i), Snap(EditGeom.KindOf(o), j));
            return WhyNot(cand, o);
        }

        string WhyNot(object cand, object live)
        {
            double ai, aj; EditGeom.Anchor(cand, out ai, out aj);
            if (EditGeom.LotAt(ai, aj) == null) return Loc.T("Outside the map");
            return EditRules.Check(cand, live);
        }

        /// <summary>Why a new thing may not be placed at a place (null when it may). Nothing changes.</summary>
        public string WhyNotPlace(EditTemplate t, double i, double j)
        {
            object cand = t.Make(Snap(t.Kind, i), Snap(t.Kind, j), 0);
            return WhyNot(cand, null);
        }

        /// <summary>Moves a thing so that its anchor is at (i, j) (snapped to the grid). It changes lot when it crosses into another.</summary>
        public string Move(object o, double i, double j)
        {
            string why = WhyNotMove(o, i, j);
            if (why != null) return Fail(why);
            EditKind k = EditGeom.KindOf(o);
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Move");
            c.Before = EditGeom.Clone(o); c.LotBefore = EditGeom.Holder(o);
            c.IndexBefore = c.LotBefore != null ? EditGeom.ListOf(c.LotBefore, k).IndexOf(o) : -1;
            c.After = EditGeom.Clone(o); EditGeom.SetAnchor(c.After, Snap(k, i), Snap(k, j));
            double ai, aj; EditGeom.Anchor(c.After, out ai, out aj);
            c.LotAfter = EditGeom.LotAt(ai, aj);
            c.IndexAfter = ReferenceEquals(c.LotAfter, c.LotBefore) ? c.IndexBefore : -1;
            return Run(c, c.After, o);
        }

        /// <summary>Turns a thing: a building the other way (its width and depth swap round its middle), a tree or a thing to its next look.</summary>
        public string Rotate(object o)
        {
            if (EditGeom.Locked(o)) return Fail(Loc.T("This cannot be moved"));
            EditKind k = EditGeom.KindOf(o);
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Turn");
            c.Before = EditGeom.Clone(o); c.LotBefore = c.LotAfter = EditGeom.Holder(o);
            c.IndexBefore = c.IndexAfter = c.LotBefore != null ? EditGeom.ListOf(c.LotBefore, k).IndexOf(o) : -1;
            object a = EditGeom.Clone(o);
            CityBuilding b = a as CityBuilding;
            if (b != null)
            {
                CityBuilding old = (CityBuilding)o;
                double cx = old.I0 + old.W / 2, cy = old.J0 + old.D / 2, rel = old.W > 0 ? (old.DoorI - old.I0) / old.W : 0.5;
                b.W = old.D; b.D = old.W;
                b.I0 = Snap(EditKind.Building, cx - b.W / 2); b.J0 = Snap(EditKind.Building, cy - b.D / 2);
                b.DoorI = b.I0 + rel * b.W; b.RidgeAlongI = !old.RidgeAlongI;
            }
            else
            {
                CityTree t = a as CityTree; CityProp p = a as CityProp;
                int variants = t != null ? 3 : Math.Max(1, VariantsOfProp(p.Kind));
                if (t != null) t.Seed = (t.Seed + 1) % variants; else p.Seed = (p.Seed + 1) % variants;
            }
            c.After = a;
            double ri, rj; EditGeom.Anchor(a, out ri, out rj);
            c.LotAfter = EditGeom.LotAt(ri, rj);
            c.IndexAfter = ReferenceEquals(c.LotAfter, c.LotBefore) ? c.IndexBefore : -1;
            return Run(c, a, o);
        }

        static int VariantsOfProp(int kind) { AssetDef d = AssetRegistry.Current.Prop(kind); return d != null ? d.Variants : 1; }

        public string Delete(object o)
        {
            if (EditGeom.Locked(o)) return Fail(Loc.T("This cannot be deleted"));
            EditKind k = EditGeom.KindOf(o);
            CityLot l = EditGeom.Holder(o);
            if (l == null) return Fail(Loc.T("Not found"));
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Delete");
            c.Before = EditGeom.Clone(o); c.LotBefore = l; c.IndexBefore = EditGeom.ListOf(l, k).IndexOf(o);
            c.Do();
            undo.Add(c); redo.Clear();
            if (ReferenceEquals(Selected, o)) Selected = null;
            Version++; Dirty = true; LastWhy = "";
            return null;
        }

        /// <summary>Places a new thing of a template at a place.</summary>
        public object Place(EditTemplate t, double i, double j, int seed, out string why)
        {
            object o = t.Make(Snap(t.Kind, i), Snap(t.Kind, j), seed);
            why = WhyNot(o, null);
            if (why != null) { LastWhy = why; return null; }
            double ai, aj; EditGeom.Anchor(o, out ai, out aj);
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Place");
            c.After = EditGeom.Clone(o); c.LotAfter = EditGeom.LotAt(ai, aj);
            c.Do();
            undo.Add(c); redo.Clear();
            Version++; Dirty = true; LastWhy = "";
            return o;
        }

        /// <summary>Changes a thing into another of its sort (a building into another ordinary building, a tree or a thing into another kind) in the same place.</summary>
        public string Replace(object o, int number)
        {
            if (EditGeom.Locked(o)) return Fail(Loc.T("This cannot be moved"));
            EditKind k = EditGeom.KindOf(o);
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Replace");
            c.Before = EditGeom.Clone(o); c.LotBefore = c.LotAfter = EditGeom.Holder(o);
            c.IndexBefore = c.IndexAfter = c.LotBefore != null ? EditGeom.ListOf(c.LotBefore, k).IndexOf(o) : -1;
            object a;
            CityBuilding old = o as CityBuilding;
            if (old != null)
            {
                if (number < 0 || number > 3) return Fail(Loc.T("Not found"));
                CityBuilding n = City.NewBuilding(number, old.I0, old.J0, old.Seed);
                n.Name = old.Name;
                a = n;
            }
            else
            {
                a = EditGeom.Clone(o);
                CityTree t = a as CityTree; CityProp p = a as CityProp;
                if (t != null) { if (AssetRegistry.Current.Tree(number) == null) return Fail(Loc.T("Not found")); t.Kind = number; t.Seed = 0; }
                else { AssetDef d = AssetRegistry.Current.Prop(number); if (d == null || d.Disabled || number == 40 || number == 47 || number == 48) return Fail(Loc.T("Not found")); p.Kind = number; p.Seed = 0; }
            }
            c.After = a;
            double pi, pj; EditGeom.Anchor(a, out pi, out pj);
            c.LotAfter = EditGeom.LotAt(pi, pj);
            c.IndexAfter = ReferenceEquals(c.LotAfter, c.LotBefore) ? c.IndexBefore : -1;
            return Run(c, a, o);
        }

        /// <summary>A copy of what is on the clipboard (the picture of a ghost), or null.</summary>
        public object ClipboardCopy() { return clipboard == null ? null : EditGeom.Clone(clipboard); }

        public void Copy(object o) { if (o != null) clipboard = EditGeom.Clone(o); }

        /// <summary>Puts a copy of the clipboard at a place.</summary>
        public object Paste(double i, double j, out string why)
        {
            why = null;
            if (clipboard == null) { why = Loc.T("Nothing copied"); LastWhy = why; return null; }
            EditKind k = EditGeom.KindOf(clipboard);
            object o = EditGeom.Clone(clipboard);
            if (k == EditKind.Building) { CityBuilding b = (CityBuilding)o; if (b.Name == "office") b.Name = null; }
            EditGeom.SetAnchor(o, Snap(k, i), Snap(k, j));
            why = WhyNot(o, null);
            if (why != null) { LastWhy = why; return null; }
            double ai, aj; EditGeom.Anchor(o, out ai, out aj);
            EditChange c = new EditChange(); c.Obj = o; c.Name = Loc.T("Paste");
            c.After = EditGeom.Clone(o); c.LotAfter = EditGeom.LotAt(ai, aj);
            c.Do();
            undo.Add(c); redo.Clear();
            Version++; Dirty = true; LastWhy = "";
            return o;
        }

        /// <summary>Why a copy of the clipboard may not be put at a place (null when it may).</summary>
        public string WhyNotPaste(double i, double j)
        {
            if (clipboard == null) return Loc.T("Nothing copied");
            EditKind k = EditGeom.KindOf(clipboard);
            object o = EditGeom.Clone(clipboard);
            EditGeom.SetAnchor(o, Snap(k, i), Snap(k, j));
            return WhyNot(o, null);
        }

        public bool Undo()
        {
            if (undo.Count == 0) return false;
            EditChange c = undo[undo.Count - 1]; undo.RemoveAt(undo.Count - 1);
            c.Undo(); redo.Add(c);
            if (ReferenceEquals(Selected, c.Obj) && c.Before == null) Selected = null;
            Version++; Dirty = true;
            return true;
        }

        public bool Redo()
        {
            if (redo.Count == 0) return false;
            EditChange c = redo[redo.Count - 1]; redo.RemoveAt(redo.Count - 1);
            c.Do(); undo.Add(c);
            if (ReferenceEquals(Selected, c.Obj) && c.After == null) Selected = null;
            Version++; Dirty = true;
            return true;
        }

        /// <summary>Takes back every change made in this session.</summary>
        public void UndoAll() { while (Undo()) { } }

        /// <summary>Writes the map with its changes to its file. False when the file could not be written.</summary>
        public bool Save()
        {
            MapModel m = MapGenerator.Current;
            bool ok = MapStore.Save(m, City.AllLots());
            if (ok) Dirty = false;
            return ok;
        }

        /// <summary>A short text that is the same for the same lots: every building, tree and thing in order (what the tests compare).</summary>
        public static string Digest()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (CityLot l in City.AllLots())
            {
                sb.Append(l.Bi).Append(',').Append(l.Bj).Append(':');
                foreach (CityBuilding b in l.Buildings) sb.Append('B').Append(b.I0).Append(',').Append(b.J0).Append(',').Append(b.W).Append(',').Append(b.D).Append(',').Append(b.Floors).Append(',').Append(b.FloorH).Append(',').Append(b.Kind).Append(',').Append(b.Z0).Append(',').Append(b.Wall).Append(',').Append(b.Roof).Append(',').Append(b.Trim).Append(',').Append(b.RidgeAlongI).Append(',').Append(b.Seed).Append(',').Append(b.Name).Append(',').Append(b.DoorI);
                foreach (CityTree t in l.Trees) sb.Append('T').Append(t.I).Append(',').Append(t.J).Append(',').Append(t.Kind).Append(',').Append(t.Seed);
                foreach (CityProp p in l.Props) sb.Append('P').Append(p.I).Append(',').Append(p.J).Append(',').Append(p.Kind).Append(',').Append(p.Seed);
                sb.Append('\n');
            }
            return sb.ToString();
        }
    }
}
