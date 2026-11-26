// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The things the picture is made of: what a thing is (its kind, its box, where its picture lies), and how it is drawn. The order comes from the layer table and
    // the depth sorter (src/City/Layers); nothing here invents a depth.
    static partial class WorldArt
    {
        /// <summary>One thing to draw: what the sorter needs to know of it, and how to draw it.</summary>
        sealed class Item : SortItem
        {
            public Action<Px> Draw;
        }

        /// <summary>A thing with its box and the rectangle of its picture on the screen given.</summary>
        static Item Mk(ItemKind kind, Box3 box, int sx0, int sy0, int sx1, int sy1, Action<Px> draw)
        {
            Item it = new Item();
            it.Kind = kind; it.Box = box; it.Sx0 = sx0; it.Sy0 = sy0; it.Sx1 = sx1; it.Sy1 = sy1; it.Draw = draw;
            KindRule r = LayerTable.Of(kind);
            it.Layer = r.Layer; it.Key = box.Depth + r.Bias;
            return it;
        }

        /// <summary>A thing with its box given; its picture reaches beyond the box by the margins of its kind.</summary>
        static Item MkBox(Iso g, ItemKind kind, Box3 box, Action<Px> draw)
        {
            KindRule r = LayerTable.Of(kind);
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (double i in new[] { box.I0, box.I1 })
                foreach (double j in new[] { box.J0, box.J1 })
                    foreach (double z in new[] { box.Z0, box.Z1 })
                    {
                        int x = g.X(i, j), y = g.Y(i, j, z);
                        x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                    }
            return Mk(kind, box, x0 - r.MarginX, y0 - r.MarginUp, x1 + r.MarginX, y1 + 6, draw);
        }

        /// <summary>A thing that is a point on the map: its box is the size the table gives for its kind.</summary>
        static Item MkAt(Iso g, ItemKind kind, double i, double j, Action<Px> draw)
        {
            KindRule r = LayerTable.Of(kind);
            return MkBox(g, kind, Box3.Around(i, j, r.HalfI, r.HalfJ, 0, r.Height), draw);
        }

        /// <summary>The box of a car (its length lies along i or along j); its height comes from the asset of its kind.</summary>
        static Box3 CarBox(CityCar c)
        {
            AssetDef a = AssetRegistry.Current.Car(c.Kind);
            double hl = c.Len / 2, hw = c.Width / 2, h = a != null ? a.Footprint.Height : 15;
            return c.Axis == 0 ? Box3.Around(c.I, c.J, hl, hw, 0, h) : Box3.Around(c.I, c.J, hw, hl, 0, h);
        }

        static int itemKindsVersion = -1;
        static ItemKind[] propItemKinds = new ItemKind[0];

        static void SyncAssets()
        {
            AssetRegistry reg = AssetRegistry.Current;
            if (itemKindsVersion == reg.Version) return;
            itemKindsVersion = reg.Version;
            ItemKind[] k = new ItemKind[128];
            for (int i = 0; i < k.Length; i++)
            {
                k[i] = ItemKind.Prop;
                AssetDef a = reg.Prop(i);
                ItemKind parsed;
                if (a != null && Enum.TryParse<ItemKind>(a.ItemKind, false, out parsed)) k[i] = parsed;
            }
            propItemKinds = k;
        }

        /// <summary>The kind of thing a prop of the lots is (what it is sorted as): the asset says.</summary>
        static ItemKind PropItemKind(int kind)
        {
            SyncAssets();
            return kind >= 0 && kind < propItemKinds.Length ? propItemKinds[kind] : ItemKind.Prop;
        }

        /// <summary>The box of a prop of the lots: where it stands and how big it is. The size comes from its asset (and from its variant, when the variants differ).</summary>
        static Box3 PropBox(CityProp pr)
        {
            AssetDef a = AssetRegistry.Current.Prop(pr.Kind);
            if (a == null) return Box3.Around(pr.I, pr.J, 0.3, 0.3, 0, 22);
            AssetFootprint f = a.FootprintOf(pr.Seed % Math.Max(1, a.Variants));
            return Box3.Around(pr.I + f.OffsetI, pr.J + f.OffsetJ, f.HalfI, f.HalfJ, 0, f.Height);
        }

        /// <summary>The box of a tree of the lots (from the asset of its kind).</summary>
        static Box3 TreeBox(CityTree t)
        {
            AssetDef a = AssetRegistry.Current.Tree(t.Kind);
            if (a == null) return Box3.Around(t.I, t.J, 0.3, 0.3, 0, 36);
            AssetFootprint f = a.FootprintOf(t.Seed % Math.Max(1, a.Variants));
            return Box3.Around(t.I + f.OffsetI, t.J + f.OffsetJ, f.HalfI, f.HalfJ, 0, f.Height);
        }
    }
}
