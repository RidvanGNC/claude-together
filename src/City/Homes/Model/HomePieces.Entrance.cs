// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // What stands in the entrance of a block and on its landings. Painted in Homes/Painters/WorldArt.Pieces.Entrance.cs.
    static partial class HomePieces
    {
        static void EntranceThings(List<HomePiece> list)
        {
            New(list, HomeThing.Mailboxes, "mailboxes", "Wall of mailboxes", "Posta kutuları", 200, 30, 165).Part("body", 0, 200, 0, 30, 0, 165).Stand("mail", 55, 75).Stand("mail", 150, 75);
            New(list, HomeThing.Reception, "porter-desk", "Porter's desk", "Kapıcı masası", 180, 65, 105).Part("body", 0, 180, 0, 65, 0, 105).AtWall = false;
            New(list, HomeThing.Bench, "waiting-bench", "Bench", "Bekleme bankı", 150, 45, 45).Part("body", 0, 150, 0, 45, 0, 45).Seat("wait", 75, 20, 45, 75, 85);
        }
    }
}
