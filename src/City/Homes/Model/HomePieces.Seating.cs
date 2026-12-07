// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    static partial class HomeThing
    {
        // seating: 200 to 219
        public const int Sofa3 = 200, Divan = 201, RockingChair = 202;
    }

    // Seats of the living room: two- and three-seat sofas, corner sofa, divan (sedir), armchair, rocking chair and pouffe. Sizes in cm; the front is the side one sits
    // down from. Painted in Homes/Painters/WorldArt.Pieces.Seating.cs.
    //
    // Whoever sits is drawn between the parts, so the boxes are made for the body of the figure: the pelvis sits 33 cm behind the front edge (the knees are at the
    // edge and the shins hang before it), the back cushions end 18 cm behind the pelvis (the depth box of a sitter reaches 18 cm each way, and the back of a torso
    // 16 cm), and arms and throw pillows keep 18 cm to the side. The place is a few centimetres below the top of the cushion, so the sitter sinks into it.
    static partial class HomePieces
    {
        static void Seating(List<HomePiece> list)
        {
            Sofa(list, HomeThing.Sofa, "sofa", "Sofa", "Kanepe", 190, 2);
            Sofa(list, HomeThing.Sofa3, "sofa-three", "Three-seat sofa", "Üçlü kanepe", 246, 3);

            // a sofa with a long seat at its left end and a back along both sides of the corner
            HomePiece corner = New(list, HomeThing.LSofa, "corner-sofa", "Corner sofa", "Köşe koltuk", 270, 175, 95)
                .Part("base", 105, 252, 24, 95, 0, 46).Part("corner", 24, 105, 24, 95, 0, 46).Part("chaise", 24, 105, 95, 175, 0, 46)
                .Part("side", 0, 24, 24, 175, 0, 95).Part("back", 0, 270, 0, 24, 0, 95)
                .Part("cushions", 24, 252, 24, 44, 46, 92).Part("side-cushions", 24, 44, 44, 160, 46, 90).Part("arm-right", 252, 270, 24, 95, 0, 86)
                .Part("pillow-left", 44, 64, 44, 64, 46, 76).Part("pillow-right", 233, 252, 44, 62, 46, 76)
                .Seat("sofa", 142, 62, 42, 142, 130).Seat("sofa", 214, 62, 42, 214, 130);
            corner.Variants = 4; corner.States = true;

            HomePiece arm = New(list, HomeThing.Armchair, "armchair", "Armchair", "Berjer koltuk", 100, 95, 102)
                .Part("base", 18, 82, 24, 95, 0, 46).Part("back", 0, 100, 0, 24, 0, 102).Part("cushions", 18, 82, 24, 44, 46, 98)
                .Part("arm-left", 0, 18, 24, 95, 0, 102).Part("arm-right", 82, 100, 24, 95, 0, 102)
                .Seat("sofa", 50, 62, 42, 50, 130);
            arm.Variants = 5; arm.States = true;

            HomePiece puff = New(list, HomeThing.Pouffe, "pouffe", "Pouffe", "Puf", 60, 60, 46)
                .Part("body", 0, 60, 0, 60, 0, 46).Seat("sofa", 30, 28, 41, 30, 105);
            puff.AtWall = false; puff.Variants = 5; puff.States = true;

            // a divan along the wall: a wooden bench with a mattress, a row of square cushions and a bolster at each end
            HomePiece divan = New(list, HomeThing.Divan, "divan", "Divan", "Sedir", 240, 90, 80)
                .Part("base", 22, 218, 24, 90, 0, 44).Part("back", 0, 240, 0, 24, 0, 80).Part("cushions", 22, 218, 24, 38, 44, 80)
                .Part("end-left", 0, 22, 24, 90, 0, 66).Part("end-right", 218, 240, 24, 90, 0, 66)
                .Seat("sofa", 55, 57, 40, 55, 125).Seat("sofa", 120, 57, 40, 120, 125).Seat("sofa", 185, 57, 40, 185, 125);
            divan.Variants = 4; divan.States = true;

            HomePiece rocker = New(list, HomeThing.RockingChair, "rocking-chair", "Rocking chair", "Sallanan sandalye", 72, 95, 108)
                .Part("seat", 10, 62, 24, 95, 0, 44).Part("back", 10, 62, 0, 24, 0, 108).Part("pad", 10, 62, 24, 37, 44, 100)
                .Part("side-left", 0, 10, 0, 95, 0, 68).Part("side-right", 62, 72, 0, 95, 0, 68)
                .Seat("sofa", 36, 55, 42, 36, 128);
            rocker.AtWall = false; rocker.Variants = 4; rocker.States = true;
        }

        // a sofa with an arm at each end, a back, back cushions and a throw pillow in each corner
        static void Sofa(List<HomePiece> list, int kind, string id, string name, string nameTr, double width, int seats)
        {
            const double arm = 18;
            HomePiece p = New(list, kind, id, name, nameTr, width, 95, 95)
                .Part("base", arm, width - arm, 24, 95, 0, 46).Part("back", 0, width, 0, 24, 0, 95).Part("cushions", arm, width - arm, 24, 44, 46, 92)
                .Part("arm-left", 0, arm, 24, 95, 0, 86).Part("arm-right", width - arm, width, 24, 95, 0, 86)
                .Part("pillow-left", arm, arm + 19, 44, 64, 46, 76).Part("pillow-right", width - arm - 19, width - arm, 44, 64, 46, 76);
            double each = (width - 2 * arm) / seats;
            for (int k = 0; k < seats; k++)
            {
                double u = arm + each * (k + 0.5);
                p.Seat("sofa", u, 62, 42, u, 130);
            }
            p.Variants = 6; p.States = true;
        }
    }
}
