// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The city while it is edited: nothing moves, and the picture knows which building, tree or thing every picture on the screen belongs to.
    static partial class WorldArt
    {
        /// <summary>True while the city is edited: no traffic, no people, no trams, no bubbles; the things on the lots are remembered for picking.</summary>
        public static bool EditMode;

        /// <summary>Drawn over the city (in map pixels, after everything) while it is edited: the selection, the ghost of what is being placed.</summary>
        public static Action<Px, Iso> EditHook;

        sealed class EditHit { public Item It; public object Obj; public Bitmap Bmp; public int Sx, Sy; }

        static readonly Dictionary<Item, EditHit> editHits = new Dictionary<Item, EditHit>();
        static readonly List<EditHit> editOrder = new List<EditHit>();

        static void NoteHit(Item it, object obj, Bitmap bmp, int sx, int sy)
        {
            if (!EditMode) return;
            EditHit h = new EditHit(); h.It = it; h.Obj = obj; h.Bmp = bmp; h.Sx = sx; h.Sy = sy;
            editHits[it] = h;
        }

        /// <summary>After the sorting: the pickable things in the order they are drawn (the last one is on top).</summary>
        static void NoteOrder()
        {
            editOrder.Clear();
            if (!EditMode) { editHits.Clear(); return; }
            foreach (SortItem si in sortOut) { EditHit h; if (editHits.TryGetValue((Item)si, out h)) editOrder.Add(h); }
            editHits.Clear();
        }

        /// <summary>The place of the picture (picture pixels) as a place of the map picture the city is drawn in.</summary>
        static void ToMapPixels(Point logical, out double mx, out double my)
        {
            int x0, y0, w, h;
            ViewOf(out x0, out y0, out w, out h);
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double z = Zoom;
            mx = (logical.X - clip.X) / z + x0; my = (logical.Y - clip.Y) / z + y0;
        }

        /// <summary>The place of the ground (tiles along i and j) under a place of the picture.</summary>
        public static void GroundAtPoint(Point logical, out double i, out double j)
        {
            double mx, my; ToMapPixels(logical, out mx, out my);
            double u = (mx - (CamX - PanX)) / Iso.HW, v = (my - (CamY - PanY)) / Iso.HH;
            i = (u + v) / 2; j = (v - u) / 2;
        }

        /// <summary>The thing whose picture is topmost under a place of the picture (a building, a tree or a thing), or null.</summary>
        public static object PickAt(Point logical)
        {
            double mx, my; ToMapPixels(logical, out mx, out my);
            for (int k = editOrder.Count - 1; k >= 0; k--)
            {
                EditHit h = editOrder[k];
                int x = (int)Math.Floor(mx) - h.Sx, y = (int)Math.Floor(my) - h.Sy;
                if (x < 0 || y < 0 || x >= h.Bmp.Width || y >= h.Bmp.Height) continue;
                if (h.Bmp.GetPixel(x, y).A > 24) return h.Obj;
            }
            return null;
        }

        /// <summary>A short name of a thing for the toolbar.</summary>
        public static string NameOfThing(object o)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null)
            {
                if (b.Name == "office") return Loc.T("Our office");
                switch (b.Kind) { case 0: return Loc.T("House"); case 1: return Loc.T("Flats"); case 2: return Loc.T("Office block"); case 3: return Loc.T("Shop"); default: return Loc.T("Building"); }
            }
            CityTree t = o as CityTree;
            AssetDef a = t != null ? AssetRegistry.Current.Tree(t.Kind) : AssetRegistry.Current.Prop(((CityProp)o).Kind);
            return a != null ? a.DisplayName(Loc.Lang) : Loc.T("Thing");
        }

        /// <summary>What makes a building's picture: everything about it except where it stands (so moving a building keeps its picture).</summary>
        static string BuildingKey(CityBuilding b)
        {
            return "b" + b.Kind + "_" + b.W + "_" + b.D + "_" + b.Floors + "_" + b.FloorH + "_" + b.Z0 + "_" + b.Wall + "_" + b.Roof + "_" + b.Trim + "_" + (b.RidgeAlongI ? 1 : 0) + "_" + b.Seed + "_" + b.Name + "_" + (b.DoorI - b.I0);
        }
    }
}
