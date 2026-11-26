// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>The layers of the picture, back to front. Each is drawn completely before the next one.</summary>
    enum RenderLayer
    {
        /// <summary>What lies behind the map: the mountains and the wall at its edge. Sorted by depth only (nothing of the map stands behind it).</summary>
        Backdrop = 0,
        /// <summary>Flat things on the ground (papers, ropes on the water): over the ground, under everything that stands.</summary>
        Decal = 1,
        /// <summary>Everything that stands or moves on the map: sorted pairwise by the boxes (see <see cref="DepthSorter"/>).</summary>
        World = 2,
        /// <summary>Light and things that float over the picture: halos, bags in the air. Sorted by depth only.</summary>
        Overlay = 3
    }

    /// <summary>Every kind of thing the city picture puts on the screen (the first part of the rule that tells how it is drawn).</summary>
    enum ItemKind
    {
        Mountain, EdgeWall, TerrainFront,
        GroundDecal,
        Building, Tree, Prop, Sign, LightPole, Car, Bus, Walker, Commuter, Tram, BridgePiece,
        Dumpster, TrashCan, Truck, Cleaner,
        BeachCar, BeachPerson, BeachLier, Castle, Buoy,
        PropMotion,
        Aircraft, AircraftShadow,
        Glow, Floating
    }

    /// <summary>How one kind of thing is placed in the picture.</summary>
    struct KindRule
    {
        public RenderLayer Layer;
        /// <summary>Added to the depth of the middle of the box when two things cannot be told apart by their boxes (higher is drawn later).</summary>
        public double Bias;
        /// <summary>The footprint (half sides, in tiles) and the height (pixels) of a thing of this kind that is a point on the map and has no box of its own.</summary>
        public double HalfI, HalfJ, Height;
        /// <summary>How far its picture reaches beyond the box on the screen (pixels): sideways and upwards.</summary>
        public int MarginX, MarginUp;
    }

    /// <summary>
    /// The table of rules for every kind of thing: its layer, its bias and its size. Made once when the program starts (and checked: a kind without a rule is an error), so
    /// nothing is asked while the picture is drawn.
    /// </summary>
    static class LayerTable
    {
        static readonly KindRule[] rules = Build();

        public static KindRule Of(ItemKind kind) { return rules[(int)kind]; }

        static KindRule R(RenderLayer layer, double bias, double halfI, double halfJ, double height, int marginX, int marginUp)
        {
            KindRule r = new KindRule();
            r.Layer = layer; r.Bias = bias; r.HalfI = halfI; r.HalfJ = halfJ; r.Height = height; r.MarginX = marginX; r.MarginUp = marginUp;
            return r;
        }

        static KindRule[] Build()
        {
            KindRule[] t = new KindRule[Enum.GetValues(typeof(ItemKind)).Length];
            bool[] set = new bool[t.Length];
            Action<ItemKind, KindRule> put = delegate(ItemKind k, KindRule r) { t[(int)k] = r; set[(int)k] = true; };
            const RenderLayer B = RenderLayer.Backdrop, D = RenderLayer.Decal, W = RenderLayer.World, O = RenderLayer.Overlay;
            put(ItemKind.Mountain,    R(B, -40,  0,    0,    0,  300, 300));
            put(ItemKind.EdgeWall,    R(B, 0,    0,    0,    0,  480, 300));
            put(ItemKind.TerrainFront, R(W, 0,    0,    0,    0,  0,   0));
            put(ItemKind.GroundDecal, R(D, 0,    0.3,  0.3,  0,  20,  8));
            put(ItemKind.Building,    R(W, 0,    0.5,  0.5,  40, 20,  150));
            put(ItemKind.Tree,        R(W, 0,    0.3,  0.3,  36, 24,  60));
            put(ItemKind.Prop,        R(W, 0.1,  0.25, 0.25, 22, 24,  60));
            put(ItemKind.Sign,        R(W, 0.4,  0.15, 0.15, 30, 20,  50));
            put(ItemKind.LightPole,   R(W, 0.3,  0.15, 0.15, 48, 20,  80));
            put(ItemKind.Car,         R(W, 0.45, 0.7,  0.3,  15, 40,  30));
            put(ItemKind.Bus,         R(W, 0.95, 1.2,  0.4,  24, 60,  40));
            put(ItemKind.Walker,      R(W, 0.2,  0.12, 0.12, 16, 14,  34));
            put(ItemKind.Commuter,    R(W, 0.3,  0.12, 0.12, 16, 14,  34));
            put(ItemKind.Tram,        R(W, 0.4,  0.65, 0.3,  21, 70,  50));
            put(ItemKind.BridgePiece, R(W, 0,    0.25, 0.25, 38, 40,  40));
            put(ItemKind.Dumpster,    R(W, 0.5,  0.3,  0.3,  16, 40,  60));
            put(ItemKind.TrashCan,    R(W, 0,    0.2,  0.2,  12, 20,  30));
            put(ItemKind.Truck,       R(W, 0.2,  1.3,  0.45, 30, 80,  70));
            put(ItemKind.Cleaner,     R(W, 0.5,  0.12, 0.12, 16, 14,  34));
            put(ItemKind.BeachCar,    R(W, 0.45, 0.3,  0.7,  15, 40,  30));
            put(ItemKind.BeachPerson, R(W, 0.2,  0.12, 0.12, 16, 16,  34));
            put(ItemKind.BeachLier,   R(W, 0.16, 0.45, 0.2,  6,  16,  14));
            put(ItemKind.Castle,      R(W, 0.05, 0.3,  0.3,  14, 20,  30));
            put(ItemKind.Buoy,        R(W, 0,    0.15, 0.15, 6,  8,   14));
            put(ItemKind.PropMotion,  R(W, 0.2,  0.25, 0.25, 22, 60,  190));
            put(ItemKind.Aircraft,    R(W, 0.6,  1.7,  1.7,  30, 60,  80));
            put(ItemKind.AircraftShadow, R(D, 0, 1.7,  1.7,  0,  60,  20));
            put(ItemKind.Glow,        R(O, 0,    0,    0,    0,  60,  60));
            put(ItemKind.Floating,    R(O, 0,    0.1,  0.1,  0,  20,  40));
            for (int k = 0; k < t.Length; k++) if (!set[k]) throw new InvalidOperationException("The layer table has no rule for " + (ItemKind)k);
            return t;
        }
    }
}
