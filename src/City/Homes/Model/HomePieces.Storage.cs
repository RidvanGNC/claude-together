// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Cupboards, shelves and the things of the hall. Painted in Homes/Painters/WorldArt.Pieces.Storage.cs.
    // Height is the height of the furniture itself (what decides whether it may stand before a window); the box of the part may be higher where small
    // things stand on top (a lamp on a chest of drawers, toys that look out of a chest).
    static partial class HomePieces
    {
        static void Storage(List<HomePiece> list)
        {
            // wardrobe: panelled doors, sliding doors with a mirror, mirror door and drawers, open frame, with top boxes, on legs
            HomePiece w = New(list, HomeThing.Wardrobe, "wardrobe", "Wardrobe", "Gardırop", 160, 60, 215).Part("body", 0, 160, 0, 60, 0, 215).Stand("dress", 80, 100);
            w.Variants = 6; w.States = true;                          // a door is opened while somebody dresses at it

            // bookshelf: classic, cubes with baskets, glass cabinet, ladder, metal frame
            HomePiece s = New(list, HomeThing.Shelf, "bookshelf", "Bookshelf", "Kitaplık", 110, 36, 195).Part("body", 0, 110, 0, 36, 0, 195).Stand("shelf", 55, 74);
            s.Variants = 5; s.States = true;                          // a book is drawn out while somebody looks for one

            // chest of drawers: with a plinth, on legs, classic with brass handles, modern with a door
            HomePiece d = New(list, HomeThing.Dresser, "dresser", "Chest of drawers", "Şifonyer", 125, 50, 85).Part("body", 0, 125, 0, 50, 0, 125).Stand("dress", 62, 92);
            d.Variants = 4; d.States = true;                          // a drawer is pulled out while somebody takes something

            // shoe cabinet: flaps, open rack with a seat, doors and a drawer, open boxes
            New(list, HomeThing.ShoeCabinet, "shoe-cabinet", "Shoe cabinet", "Ayakkabılık", 100, 38, 90).Part("body", 0, 100, 0, 38, 0, 125).Variants = 4;

            // coat stand of the hall: panel with a seat, with a mirror, a coat tree, a metal rail, a children's board
            New(list, HomeThing.CoatStand, "coat-stand", "Coat stand", "Portmanto", 80, 40, 185).Part("body", 0, 80, 0, 40, 0, 195).Variants = 5;

            // toy chest: painted chest, cloth box, wicker basket, crate on wheels
            New(list, HomeThing.ToyChest, "toy-chest", "Toy chest", "Oyuncak sandığı", 80, 42, 50).Part("body", 0, 80, 0, 42, 0, 85).Variants = 4;

            // standing mirror: oval in a swivel frame, leaning, arched, plain on a steel foot
            New(list, HomeThing.Mirror, "standing-mirror", "Standing mirror", "Boy aynası", 55, 30, 170).Part("body", 0, 55, 0, 30, 0, 170).Stand("dress", 27, 80).Variants = 4;
        }
    }
}
