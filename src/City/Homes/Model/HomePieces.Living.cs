// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // What else stands in a living room. Painted in Homes/Painters/WorldArt.Pieces.Living.cs.
    static partial class HomePieces
    {
        static void LivingThings(List<HomePiece> list)
        {
            HomePiece tv = New(list, HomeThing.Tv, "tv-unit", "Television on its unit", "Televizyon ünitesi", 170, 45, 125).Part("body", 0, 170, 0, 45, 0, 125);
            tv.Variants = 3; tv.States = true;
            HomePiece ct = New(list, HomeThing.CoffeeTable, "coffee-table", "Coffee table", "Orta sehpa", 105, 60, 42).Part("body", 0, 105, 0, 60, 0, 42);
            ct.Variants = 4; ct.AtWall = false;
            New(list, HomeThing.SideTable, "side-table", "Side table", "Yan sehpa", 45, 45, 55).Part("body", 0, 45, 0, 45, 0, 55).Variants = 3;
            New(list, HomeThing.Lamp, "floor-lamp", "Floor lamp", "Lambader", 40, 40, 165).Part("body", 0, 40, 0, 40, 0, 165).Variants = 3;
            New(list, HomeThing.Plant, "plant", "Potted plant", "Saksı bitkisi", 45, 45, 110).Part("body", 0, 45, 0, 45, 0, 110).Variants = 5;
            HomePiece f = New(list, HomeThing.Fireplace, "fireplace", "Fireplace", "Şömine", 130, 38, 115).Part("body", 0, 130, 0, 38, 0, 115);
            f.Variants = 2; f.States = true;
            HomePiece rug = New(list, HomeThing.Rug, "rug", "Rug", "Halı", 220, 150, 1).Part("body", 0, 220, 0, 150, 0, 1, false);
            rug.Variants = 6; rug.AtWall = false;
        }
    }
}
