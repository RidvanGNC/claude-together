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

        /// <summary>The box of a car (its length lies along i or along j).</summary>
        static Box3 CarBox(CityCar c)
        {
            double hl = c.Len / 2, hw = c.Width / 2, h = c.Kind == 5 ? 24 : 15;
            return c.Axis == 0 ? Box3.Around(c.I, c.J, hl, hw, 0, h) : Box3.Around(c.I, c.J, hw, hl, 0, h);
        }

        /// <summary>The kind of thing a prop of the lots is (what it is sorted as).</summary>
        static ItemKind PropItemKind(int kind)
        {
            if (kind == 1) return ItemKind.LightPole;
            if (kind == 7 || kind == 9 || kind == 10 || kind == 28) return ItemKind.Sign;
            return ItemKind.Prop;
        }

        /// <summary>The box of a prop of the lots: where it stands and how big it is (half sides in tiles and height in pixels, by the kind of prop).</summary>
        static Box3 PropBox(CityProp pr)
        {
            double hi = 0.3, hj = 0.3, h = 22, ci = 0, cj = 0;
            switch (pr.Kind)
            {
                case 0: hi = 0.55; hj = 0.55; h = 14; break;                                  // bench (turned four ways)
                case 1: hi = 0.15; hj = 0.15; h = 48; break;                                  // lamp
                case 2: hi = 0.5; hj = 0.2; h = 14; break;                                    // hedge along i
                case 3: hi = 0.2; hj = 0.5; h = 14; break;                                    // hedge along j
                case 4: hi = 0.4; hj = 0.4; h = 20; break;
                case 5: hi = 0.2; hj = 0.2; h = 12; break;
                case 6: hi = 0.3; hj = 0.3; h = 18; break;
                case 7: case 9: case 10: case 28: hi = 0.15; hj = 0.15; h = 30; break;       // signs
                case 8: hi = 0.6; hj = 0.6; h = 34; break;                                    // table with a sunshade
                case 12: hi = 0.15; hj = 0.15; h = 56; break;                                 // flag
                case 13: hi = 1.4; hj = 1.4; h = 38; break;                                   // fountain
                case 14: hi = 0.8; hj = 0.8; h = 8; break;                                    // flower bed
                case 16: hi = 1.0; hj = 1.0; h = 14; break;                                   // row of shrubs
                case 17: hi = 0.35; hj = 0.35; h = 20; break;
                case 18: hi = 0.3; hj = 0.3; h = 18; break;
                case 19: hi = 0.6; hj = 0.6; h = 40; break;                                   // sunshade on the beach
                case 20: hi = 0.7; hj = 0.7; h = 14; break;                                   // lounger
                case 21: hi = 0.5; hj = 0.5; h = 50; break;                                   // lifeguard chair
                case 22: hi = 0.9; hj = 0.9; h = 40; break;                                   // lifeguard hut
                case 24: hi = 0.6; hj = 0.6; h = 1; break;                                    // towel
                case 25: hi = 0.3; hj = 0.3; h = 40; break;                                   // shower
                case 26: hi = 0.7; hj = 0.7; h = 40; break;                                   // kiosk
                case 27: hi = 1.5; hj = 0.5; h = 40; break;                                   // volleyball net
                case 29: hi = 1.0; hj = 1.0; h = 30; break;                                   // excavator
                case 30: hi = 1.0; hj = 0.6; h = 26; break;                                   // dump truck
                case 31: hi = 0.9; hj = 0.6; h = 24; break;                                   // bulldozer
                case 32: hi = 0.6; hj = 0.6; h = 150; break;                                  // tower crane
                case 33: hi = 0.8; hj = 0.5; h = 24; break;                                   // container
                case 34: hi = 1.2; hj = 0.5; h = 30; break;                                   // mixer truck
                case 35: if (pr.Seed % 2 == 1) { hi = 0.05; hj = 0.5; } else { hi = 0.5; hj = 0.05; } h = 16; break;      // fence (variant 1 runs along j)
                case 36: hi = 0.55; hj = 0.55; h = 12; break;                                 // sand heap
                case 37: hi = 0.7; hj = 0.6; h = 20; break;                                   // pipes
                case 38: hi = 0.4; hj = 0.4; h = 10; break;                                   // cones
                case 39: hi = 0.8; hj = 0.45; h = 22; break;                                  // site cabin
                case 40: hi = 0.5; hj = 0.05; h = 14; ci = 0.5; break;                        // parapet of a bridge (starts at its tile)
                case 41: hi = 1.5; hj = 0.5; h = 120; break;                                  // big wheel
                case 42: hi = 1.2; hj = 1.2; h = 50; break;                                   // carousel
                case 43: hi = 2.0; hj = 1.5; h = 90; break;                                   // roller coaster
                case 44: hi = 0.7; hj = 0.5; h = 36; break;                                   // stall
                case 45: hi = 1.2; hj = 0.3; h = 70; break;                                   // gate arch
                case 46: hi = 1.6; hj = 1.6; h = 80; break;                                   // big top
                case 47: hi = 2.5; hj = 0.27; h = 26; ci = 0.67; break;                       // platform island of a tram stop
                case 49: hi = 0.2; hj = 0.2; h = 38; break;
                case 50: hi = 0.4; hj = 0.3; h = 27; break;
                case 51: hi = 0.55; hj = 0.25; h = 27; break;
                case 52: hi = 1.1; hj = 0.4; h = 24; break;                                   // fire engine, ambulance
                case 53: hi = 0.2; hj = 0.2; h = 24; break;
            }
            return Box3.Around(pr.I + ci, pr.J + cj, hi, hj, 0, h);
        }
    }
}
