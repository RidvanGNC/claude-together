// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Cupboards, shelves and the things of the hall. Painted in Homes/Painters/WorldArt.Pieces.Storage.cs.
    static partial class HomePieces
    {
        static void Storage(List<HomePiece> list)
        {
            HomePiece w = New(list, HomeThing.Wardrobe, "wardrobe", "Wardrobe", "Gardırop", 160, 60, 215).Part("body", 0, 160, 0, 60, 0, 215).Stand("dress", 80, 100);
            w.Variants = 4;
            New(list, HomeThing.Shelf, "bookshelf", "Bookshelf", "Kitaplık", 90, 32, 195).Part("body", 0, 90, 0, 32, 0, 195).Stand("shelf", 45, 70).Variants = 3;
            New(list, HomeThing.Dresser, "dresser", "Chest of drawers", "Şifonyer", 110, 48, 85).Part("body", 0, 110, 0, 48, 0, 85).Stand("dress", 55, 90).Variants = 3;
            New(list, HomeThing.ShoeCabinet, "shoe-cabinet", "Shoe cabinet", "Ayakkabılık", 90, 35, 90).Part("body", 0, 90, 0, 35, 0, 90).Variants = 3;
            New(list, HomeThing.CoatStand, "coat-stand", "Coat stand", "Portmanto", 45, 45, 180).Part("body", 0, 45, 0, 45, 0, 180).Variants = 2;
            New(list, HomeThing.ToyChest, "toy-chest", "Toy chest", "Oyuncak sandığı", 80, 42, 50).Part("body", 0, 80, 0, 42, 0, 50).Variants = 2;
            New(list, HomeThing.Mirror, "standing-mirror", "Standing mirror", "Boy aynası", 55, 30, 170).Part("body", 0, 55, 0, 30, 0, 170).Stand("dress", 27, 80).Variants = 2;
        }
    }
}
