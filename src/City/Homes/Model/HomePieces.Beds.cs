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
    // the frame with the mattress and the pillows, the foot board, and the blanket, which is drawn over whoever lies there. The pelvis of a sleeper is placed so
    // that the head (drawn large) lies on the pillow and not in the head board. Painted in Homes/Painters/WorldArt.Pieces.Beds.cs.
    static partial class HomePieces
    {
        static void Beds(List<HomePiece> list)
        {
            HomePiece bed = New(list, HomeThing.Bed, "double-bed", "Double bed", "Çift kişilik yatak", 170, 215, 120)
                .Part("headboard", 0, 170, 0, 10, 0, 120).Part("frame", 0, 170, 10, 207, 0, 52).Part("footboard", 0, 170, 207, 215, 0, 80)
                .Part("blanket", 4, 166, 62, 207, 58, 60, false)
                .Bed("bed", 47, 118, 52, 47, 245).Bed("bed", 123, 118, 52, 123, 245);
            bed.Variants = 6; bed.States = true;

            HomePiece single = New(list, HomeThing.SingleBed, "single-bed", "Single bed", "Tek kişilik yatak", 100, 212, 115)
                .Part("headboard", 0, 100, 0, 10, 0, 115).Part("frame", 0, 100, 10, 204, 0, 50).Part("footboard", 0, 100, 204, 212, 0, 78)
                .Part("blanket", 4, 96, 62, 204, 56, 58, false)
                .Bed("bed", 50, 118, 50, 50, 242);
            single.Variants = 6; single.States = true;

            // the second place is the upper bed; the rails of the upper bed are parts of their own, beside whoever lies there
            HomePiece bunk = New(list, HomeThing.BunkBed, "bunk-bed", "Bunk bed", "Ranza", 105, 212, 178)
                .Part("headboard", 0, 105, 0, 9, 0, 178).Part("lower", 0, 105, 9, 203, 0, 40).Part("lower-blanket", 4, 101, 62, 203, 46, 48, false)
                .Part("upper", 0, 105, 9, 203, 112, 132, false).Part("upper-blanket", 8, 97, 62, 203, 138, 140, false)
                .Part("rail-left", 0, 8, 9, 203, 132, 170, false).Part("rail-right", 97, 105, 9, 203, 132, 170, false)
                .Part("footboard", 0, 105, 203, 212, 0, 178)
                .Bed("bed", 52, 118, 40, 52, 242).Bed("bed", 52, 118, 132, 52, 242);
            bunk.Variants = 4; bunk.States = true;

            HomePiece kid = New(list, HomeThing.KidBed, "child-bed", "Child's bed", "Çocuk yatağı", 95, 185, 130)
                .Part("headboard", 0, 95, 0, 9, 0, 130).Part("frame", 0, 95, 9, 177, 0, 38).Part("footboard", 0, 95, 177, 185, 0, 108)
                .Part("blanket", 4, 91, 66, 177, 44, 46, false).Part("roof", 0, 95, 9, 177, 108, 130, false)
                .Bed("bed", 47, 108, 38, 47, 215);
            kid.Variants = 4; kid.States = true;

            New(list, HomeThing.Crib, "crib", "Cot", "Beşik", 75, 130, 125)
                .Part("body", 0, 75, 0, 130, 0, 125)
                .Variants = 4;
            New(list, HomeThing.Nightstand, "nightstand", "Bedside table with a lamp", "Komodin", 54, 46, 92)
                .Part("body", 0, 54, 0, 46, 0, 92)
                .Variants = 6;
        }
    }
}
