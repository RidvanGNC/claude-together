// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Seats of the living room: sofas, armchair, pouffe. Sizes in cm; the front is the side one sits down from. Painted in Homes/Painters/WorldArt.Pieces.Seating.cs.
    static partial class HomePieces
    {
        static void Seating(List<HomePiece> list)
        {
            New(list, HomeThing.Sofa, "sofa", "Sofa", "Kanepe", 210, 90, 85)
                .Part("base", 0, 210, 20, 90, 0, 44).Part("back", 0, 210, 0, 20, 0, 85).Part("arm-left", 0, 18, 20, 90, 44, 62).Part("arm-right", 192, 210, 20, 90, 44, 62)
                .Seat("sofa", 62, 62, 44, 62, 125).Seat("sofa", 148, 62, 44, 148, 125);
            New(list, HomeThing.LSofa, "corner-sofa", "Corner sofa", "Köşe koltuk", 250, 170, 85)
                .Part("base", 0, 250, 20, 90, 0, 44).Part("chaise", 0, 85, 90, 170, 0, 44).Part("back", 0, 250, 0, 20, 0, 85).Part("arm-right", 232, 250, 20, 90, 44, 62)
                .Seat("sofa", 120, 62, 44, 120, 125).Seat("sofa", 195, 62, 44, 195, 125);
            New(list, HomeThing.Armchair, "armchair", "Armchair", "Berjer koltuk", 90, 88, 92)
                .Part("base", 15, 75, 20, 88, 0, 44).Part("back", 0, 90, 0, 20, 0, 92).Part("arm-left", 0, 15, 20, 88, 0, 62).Part("arm-right", 75, 90, 20, 88, 0, 62)
                .Seat("sofa", 45, 60, 44, 45, 125);
            New(list, HomeThing.Pouffe, "pouffe", "Pouffe", "Puf", 55, 55, 42)
                .Part("body", 0, 55, 0, 55, 0, 42).Seat("sofa", 27, 27, 42, 27, 95).AtWall = false;
        }
    }
}
