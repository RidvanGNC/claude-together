// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The kitchen run and the island. Painted in Homes/Painters/WorldArt.Pieces.Kitchen.cs (what hangs on the wall in WorldArt.Pieces.KitchenWall.cs).
    // Every width and depth is a multiple of 6.25 cm (one pixel of the home), so that the pieces of a run meet without a seam; all pieces of the run share one
    // height, so the worktop is one line. The look of a kitchen (doors, handles, worktop) comes from the theme of the flat; the style number only picks
    // what is behind the doors and what stands on top, so give every piece of a run a number of its own.
    static partial class HomePieces
    {
        public const double KitchenRunHigh = 87.5, KitchenRunDeep = 62.5;

        static void Kitchen(List<HomePiece> list)
        {
            const double h = KitchenRunHigh, d = KitchenRunDeep, reach = KitchenRunDeep + 37.5;
            New(list, HomeThing.Counter, "kitchen-counter", "Kitchen counter", "Mutfak tezgâhı", 75, d, h).Part("body", 0, 75, 0, d, 0, h).Variants = 8;
            HomePiece st = New(list, HomeThing.Stove, "cooker", "Cooker", "Ocak", 75, d, h).Part("body", 0, 75, 0, d, 0, h).Stand("cook", 37.5, reach);
            st.Variants = 4; st.States = true;
            HomePiece sk = New(list, HomeThing.Sink, "kitchen-sink", "Kitchen sink", "Mutfak evyesi", 87.5, d, h).Part("body", 0, 87.5, 0, d, 0, h).Stand("wash", 43.75, reach);
            sk.Variants = 4; sk.States = true;
            New(list, HomeThing.Fridge, "fridge", "Fridge", "Buzdolabı", 75, 68.75, 187.5).Part("body", 0, 75, 0, 68.75, 0, 187.5).Variants = 5;
            New(list, HomeThing.Dishwasher, "dishwasher", "Dishwasher", "Bulaşık makinesi", 62.5, d, h).Part("body", 0, 62.5, 0, d, 0, h).Variants = 3;
            HomePiece il = New(list, HomeThing.Island, "kitchen-island", "Kitchen island", "Mutfak adası", 150, 87.5, h).Part("body", 0, 150, 0, 87.5, 0, h).Stand("cook", 75, 87.5 + 37.5);
            il.Variants = 4; il.AtWall = false; il.States = true;
        }
    }
}
