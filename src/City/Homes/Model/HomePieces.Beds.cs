// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Beds and what stands beside them. The head of a bed is at its back (v = 0). The blanket is a part of its own, drawn over whoever lies there. Painted in Homes/Painters/WorldArt.Pieces.Beds.cs.
    static partial class HomePieces
    {
        static void Beds(List<HomePiece> list)
        {
            New(list, HomeThing.Bed, "double-bed", "Double bed", "Çift kişilik yatak", 165, 215, 105)
                .Part("headboard", 0, 165, 0, 10, 0, 105).Part("frame", 0, 165, 10, 215, 0, 50).Part("blanket", 0, 165, 70, 215, 58, 60, false)
                .Bed("bed", 45, 108, 52, 45, 245).Bed("bed", 120, 108, 52, 120, 245).States = true;
            New(list, HomeThing.SingleBed, "single-bed", "Single bed", "Tek kişilik yatak", 95, 210, 100)
                .Part("headboard", 0, 95, 0, 10, 0, 100).Part("frame", 0, 95, 10, 210, 0, 46).Part("blanket", 0, 95, 70, 210, 54, 56, false)
                .Bed("bed", 47, 108, 48, 47, 240).States = true;
            New(list, HomeThing.BunkBed, "bunk-bed", "Bunk bed", "Ranza", 100, 210, 175)
                .Part("headboard", 0, 100, 0, 8, 0, 175).Part("lower", 0, 100, 8, 210, 0, 36).Part("lower-blanket", 0, 100, 70, 210, 44, 46, false)
                .Part("upper", 0, 100, 8, 210, 110, 128, false).Part("upper-blanket", 0, 100, 70, 210, 136, 138, false)
                .Bed("bed", 50, 108, 38, 50, 240).Bed("bed", 50, 108, 130, 50, 240).States = true;
            New(list, HomeThing.Crib, "crib", "Cot", "Beşik", 70, 130, 95)
                .Part("body", 0, 70, 0, 130, 0, 95);
            New(list, HomeThing.Nightstand, "nightstand", "Bedside table with a lamp", "Komodin", 45, 40, 90)
                .Part("body", 0, 45, 0, 40, 0, 90);
        }
    }
}
