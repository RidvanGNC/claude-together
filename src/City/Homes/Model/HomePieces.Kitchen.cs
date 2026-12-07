// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The kitchen run and the island. Painted in Homes/Painters/WorldArt.Pieces.Kitchen.cs.
    static partial class HomePieces
    {
        static void Kitchen(List<HomePiece> list)
        {
            New(list, HomeThing.Counter, "kitchen-counter", "Kitchen counter", "Mutfak tezgâhı", 60, 62, 90).Part("body", 0, 60, 0, 62, 0, 90).Variants = 3;
            HomePiece st = New(list, HomeThing.Stove, "cooker", "Cooker", "Ocak", 60, 62, 90).Part("body", 0, 60, 0, 62, 0, 90).Stand("cook", 30, 100);
            st.Variants = 3; st.States = true;
            HomePiece sk = New(list, HomeThing.Sink, "kitchen-sink", "Kitchen sink", "Mutfak evyesi", 80, 62, 90).Part("body", 0, 80, 0, 62, 0, 90).Stand("wash", 40, 100);
            sk.Variants = 3; sk.States = true;
            New(list, HomeThing.Fridge, "fridge", "Fridge", "Buzdolabı", 70, 68, 190).Part("body", 0, 70, 0, 68, 0, 190).Variants = 3;
            New(list, HomeThing.Dishwasher, "dishwasher", "Dishwasher", "Bulaşık makinesi", 60, 62, 90).Part("body", 0, 60, 0, 62, 0, 90).Variants = 2;
            HomePiece il = New(list, HomeThing.Island, "kitchen-island", "Kitchen island", "Mutfak adası", 150, 80, 92).Part("body", 0, 150, 0, 80, 0, 92).Stand("cook", 75, 118);
            il.Variants = 2; il.AtWall = false;
        }
    }
}
