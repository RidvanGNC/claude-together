// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // the bed of a child is a kind of its own (beds take the numbers from 220)
    static partial class HomeThing
    {
        public const int KidBed = 220;
    }

    // Beds and what stands beside them. The head of a bed is at its back (v = 0). A bed is cut into parts so that somebody lying is between them: the head board,
    // the frame with the mattress and the pillows, the foot board, and the blanket, which is drawn over whoever lies there. A lying figure reaches 129 cm back
    // from the pelvis with its hair and 77 cm forward with its feet, so the pelvis is placed that far inside the ends. Painted in Homes/Painters/WorldArt.Pieces.Beds.cs.
    static partial class HomePieces
    {
        static void Beds(List<HomePiece> list)
        {
            HomePiece bed = New(list, HomeThing.Bed, "double-bed", "Double bed", "Çift kişilik yatak", 192, 228, 120)
                .Part("headboard", 0, 192, 0, 10, 0, 120).Part("frame", 0, 192, 10, 220, 0, 52).Part("footboard", 0, 192, 220, 228, 0, 80)
                .Part("blanket", 4, 188, 88, 220, 58, 60, false)
                .Bed("bed", 48, 142, 52, 48, 258).Bed("bed", 144, 142, 52, 144, 258);
            bed.Variants = 6; bed.States = true;

            HomePiece single = New(list, HomeThing.SingleBed, "single-bed", "Single bed", "Tek kişilik yatak", 100, 228, 115)
                .Part("headboard", 0, 100, 0, 10, 0, 115).Part("frame", 0, 100, 10, 220, 0, 50).Part("footboard", 0, 100, 220, 228, 0, 78)
                .Part("blanket", 4, 96, 88, 220, 56, 58, false)
                .Bed("bed", 50, 142, 50, 50, 258);
            single.Variants = 6; single.States = true;

            // the second place is the upper bed; the rails of the upper bed are parts of their own, beside whoever lies there
            HomePiece bunk = New(list, HomeThing.BunkBed, "bunk-bed", "Bunk bed", "Ranza", 105, 228, 178)
                .Part("headboard", 0, 105, 0, 9, 0, 178).Part("lower", 0, 105, 9, 219, 0, 40).Part("lower-blanket", 4, 101, 88, 219, 46, 48, false)
                .Part("upper", 0, 105, 9, 219, 112, 132, false).Part("upper-blanket", 8, 97, 88, 219, 138, 140, false)
                .Part("rail-left", 0, 8, 9, 219, 132, 170, false).Part("rail-right", 97, 105, 9, 219, 132, 170, false)
                .Part("footboard", 0, 105, 219, 228, 0, 178)
                .Bed("bed", 52, 142, 40, 52, 258).Bed("bed", 52, 142, 132, 52, 258);
            bunk.Variants = 4; bunk.States = true;

            HomePiece kid = New(list, HomeThing.KidBed, "child-bed", "Child's bed", "Çocuk yatağı", 95, 200, 165)
                .Part("headboard", 0, 95, 0, 9, 0, 165).Part("frame", 0, 95, 9, 192, 0, 38).Part("footboard", 0, 95, 192, 200, 0, 165)
                .Part("blanket", 4, 91, 88, 192, 44, 46, false).Part("roof", 0, 95, 9, 192, 120, 165, false)
                .Bed("bed", 47, 134, 38, 47, 230);
            kid.Variants = 4; kid.States = true;

            New(list, HomeThing.Crib, "crib", "Cot", "Beşik", 75, 130, 125)
                .Part("body", 0, 75, 0, 130, 0, 125)
                .Variants = 4;
            New(list, HomeThing.Nightstand, "nightstand", "Bedside table with a lamp", "Komodin", 62, 50, 112)
                .Part("body", 0, 62, 0, 50, 0, 112)
                .Variants = 6;
        }
    }
}
