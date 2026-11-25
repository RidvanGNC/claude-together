// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What the sorter needs to know of one thing that is drawn: its kind, its box and where its picture lies on the screen.</summary>
    class SortItem
    {
        public ItemKind Kind;
        public RenderLayer Layer;
        public Box3 Box;
        /// <summary>The rectangle of its picture on the screen (pixels of the map picture).</summary>
        public int Sx0, Sy0, Sx1, Sy1;
        /// <summary>Depth used when the boxes do not decide: the depth of the middle of the box and the bias of its kind.</summary>
        public double Key;
        public int Seq;

        public SortItem() { }

        public SortItem(ItemKind kind, Box3 box, int sx0, int sy0, int sx1, int sy1)
        {
            Kind = kind; Box = box; Sx0 = sx0; Sy0 = sy0; Sx1 = sx1; Sy1 = sy1;
            KindRule r = LayerTable.Of(kind);
            Layer = r.Layer; Key = box.Depth + r.Bias;
        }
    }
}
