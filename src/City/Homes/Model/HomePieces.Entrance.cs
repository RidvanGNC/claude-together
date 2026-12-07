// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // What stands in the entrance of a block and on its landings. Painted in Homes/Painters/WorldArt.Pieces.Entrance.cs.
    static partial class HomePieces
    {
        static void EntranceThings(List<HomePiece> list)
        {
            // the porter sits behind the desk: the back of the chair, the seat and the desk are parts of their own so that the porter is between them
            HomePiece desk = New(list, HomeThing.Reception, "porter-desk", "Porter's desk", "Kapıcı masası", 180, 125, 100);
            desk.Part("chair-back", 66, 114, 0, 12, 0, 92).Part("chair-seat", 66, 114, 12, 50, 0, 46).Part("desk", 0, 180, 62, 125, 0, 100);
            desk.Seat("porter", 90, 30, 47, -55, 30);
            desk.AtWall = false;
            desk.Variants = 4;               // one look for each design of block
            HomePiece bench = New(list, HomeThing.Bench, "waiting-bench", "Bench", "Bekleme bankı", 150, 50, 88);
            bench.Part("back", 0, 150, 0, 10, 0, 88).Part("seat", 0, 150, 10, 50, 0, 45).Seat("wait", 75, 26, 46, 75, 90);
            bench.Variants = 4;
        }
    }
}
