// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Tables, chairs and the desk. Chairs: the back at v = 0, one sits facing the front. Painted in Homes/Painters/WorldArt.Pieces.Tables.cs.
    static partial class HomePieces
    {
        static void Tables(List<HomePiece> list)
        {
            HomePiece d = New(list, HomeThing.Dining, "dining-table", "Dining table", "Yemek masası", 140, 85, 76).Part("body", 0, 140, 0, 85, 0, 76);
            d.Variants = 4; d.AtWall = false;
            HomePiece c = New(list, HomeThing.Chair, "dining-chair", "Dining chair", "Yemek sandalyesi", 45, 50, 90)
                .Part("seat", 0, 45, 8, 50, 0, 46).Part("back", 0, 45, 0, 8, 0, 90).Seat("eat", 22, 28, 46, 22, -35);
            c.Variants = 4; c.AtWall = false;
            HomePiece s = New(list, HomeThing.Stool, "bar-stool", "Bar stool", "Bar taburesi", 38, 38, 66).Part("body", 0, 38, 0, 38, 0, 66).Seat("eat", 19, 19, 66, 19, -35);
            s.Variants = 2; s.AtWall = false;
            HomePiece desk = New(list, HomeThing.Desk, "desk", "Desk with a screen", "Çalışma masası", 130, 62, 76).Part("body", 0, 130, 0, 62, 0, 76);
            desk.Variants = 3; desk.States = true;
            HomePiece dc = New(list, HomeThing.DeskChair, "desk-chair", "Desk chair", "Çalışma koltuğu", 55, 55, 100)
                .Part("seat", 0, 55, 10, 55, 0, 48).Part("back", 0, 55, 0, 10, 0, 100).Seat("desk", 27, 31, 48, 27, -35);
            dc.Variants = 2; dc.AtWall = false;
        }
    }
}
