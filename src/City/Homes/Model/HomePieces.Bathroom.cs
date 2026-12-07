// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The bathroom. Water is drawn only while somebody uses a thing. Painted in Homes/Painters/WorldArt.Pieces.Bathroom.cs.
    static partial class HomePieces
    {
        static void Bathroom(List<HomePiece> list)
        {
            HomePiece b = New(list, HomeThing.Bath, "bathtub", "Bathtub", "Küvet", 170, 75, 58).Part("body", 0, 170, 0, 75, 0, 58).Stand("bath", 85, 112);
            b.Variants = 3; b.States = true;
            HomePiece sh = New(list, HomeThing.Shower, "shower", "Shower cabin", "Duşakabin", 90, 90, 205).Part("body", 0, 90, 0, 90, 0, 205).Stand("shower", 45, 128);
            sh.Variants = 2; sh.States = true;
            HomePiece t = New(list, HomeThing.Toilet, "toilet", "Toilet", "Klozet", 42, 68, 80).Part("body", 0, 42, 0, 68, 0, 80);
            t.Variants = 2;
            HomePiece bs = New(list, HomeThing.Basin, "basin", "Washbasin", "Lavabo", 60, 48, 88).Part("body", 0, 60, 0, 48, 0, 88).Stand("wash", 30, 85);
            bs.Variants = 3; bs.States = true;
            HomePiece w = New(list, HomeThing.Washer, "washer", "Washing machine", "Çamaşır makinesi", 60, 60, 85).Part("body", 0, 60, 0, 60, 0, 85).Stand("wash", 30, 98);
            w.Variants = 2; w.States = true;
        }
    }
}
