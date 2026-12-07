// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // What stands and moves on the maps of new places other than the first one. Each map has a painter of its own here (one case each);
    // the view, the ground, the roads, the signs and the order of drawing are the same for all (WorldArt.Annex.cs).
    static partial class WorldArt
    {
        static void AnnexSheetItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            switch (annexSheet.Id)
            {
                case "living": LivingItems(items, g, seconds, f); break;
                case "sites": SitesItems(items, g, seconds, f); break;
                case "church": ChurchItems(items, g, seconds, f); break;
                case "civic": CivicItems(items, g, seconds, f); break;
                case "commerce": CommerceItems(items, g, seconds, f); break;
                case "transport": TransportItems(items, g, seconds, f); break;
                case "sea": SeaItems(items, g, seconds, f); break;
                case "zoo": ZooItems(items, g, seconds, f); break;
                default: break;                           // a map that has nothing built on it yet shows only its ground
            }
        }
    }
}
