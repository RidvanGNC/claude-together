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
    // Whoever sits is drawn between the parts, so the boxes are made for the figure, which is large: about 75 cm across the arms, shoulders about 55 cm above the
    // pelvis. So the seats are wide (87 cm to a place), the backs high (about 120 cm: from the front they show above the shoulders, from behind they leave only the
    // head), and the pelvis is low in the cushion (the place is 32 cm, the cushion 41). It sits 33 cm behind the front edge, so the knees are at the edge and the
    // shins hang before it. The part with the seat is declared only up to the place (SeatBox), so that whoever sits is always drawn over it.
    static partial class HomePieces
    {
        const double SeatTop = 32, SeatBox = 32;      // where a sitter's place is, and how high the box of the part under them reaches

        static void Seating(List<HomePiece> list)
        {
            Sofa(list, HomeThing.Sofa, "sofa", "Sofa", "Kanepe", 214, 2);
            Sofa(list, HomeThing.Sofa3, "sofa-three", "Three-seat sofa", "Üçlü kanepe", 296, 3);

            // a sofa with a long seat at its left end and a back along both sides of the corner
            HomePiece corner = New(list, HomeThing.LSofa, "corner-sofa", "Corner sofa", "Köşe koltuk", 276, 175, 122)
                .Part("base", 105, 258, 24, 95, 0, SeatBox).Part("corner", 24, 105, 43, 95, 0, SeatBox + 4).Part("chaise", 24, 105, 95, 175, 0, SeatBox + 4)
                .Part("side", 0, 24, 24, 175, 0, 122).Part("back", 0, 276, 0, 24, 0, 122)
                .Part("cushions", 24, 258, 24, 43, SeatBox, 122).Part("side-cushions", 24, 44, 44, 160, SeatBox, 122).Part("arm-right", 258, 276, 24, 95, 0, 90)
                .Part("pillow-left", 44, 64, 44, 64, SeatBox, 76).Part("pillow-right", 239, 258, 44, 62, SeatBox, 76)
                .Seat("sofa", 130, 62, SeatTop, 130, 130).Seat("sofa", 218, 62, SeatTop, 218, 130);
            corner.Variants = 4; corner.States = true;

            HomePiece arm = New(list, HomeThing.Armchair, "armchair", "Armchair", "Berjer koltuk", 112, 95, 128)
                .Part("base", 18, 94, 24, 95, 0, SeatBox).Part("back", 0, 112, 0, 24, 0, 128).Part("cushions", 18, 94, 24, 43, SeatBox, 126)
                .Part("arm-left", 0, 18, 24, 95, 0, 128).Part("arm-right", 94, 112, 24, 95, 0, 128)
                .Seat("sofa", 56, 62, SeatTop, 56, 130);
            arm.Variants = 5; arm.States = true;

            // a pouffe has no back: whoever sits on it turns to the viewer, whichever way it was put down
            HomePiece puff = New(list, HomeThing.Pouffe, "pouffe", "Pouffe", "Puf", 92, 92, 42)           // wide enough to be seen round whoever sits on it
                .Part("body", 0, 92, 0, 92, 0, SeatBox).Seat("sofa", 46, 42, SeatTop, 46, 137);
            puff.AtWall = false; puff.Variants = 5; puff.States = true; puff.TurnsToViewer = true;

            // a divan along the wall: a wooden bench with a mattress, a row of square cushions and a bolster at each end
            HomePiece divan = New(list, HomeThing.Divan, "divan", "Divan", "Sedir", 240, 90, 118)
                .Part("base", 22, 218, 24, 90, 0, SeatBox).Part("back", 0, 240, 0, 24, 0, 118).Part("cushions", 22, 218, 24, 38, SeatBox, 116)
                .Part("end-left", 0, 22, 24, 90, 0, 70).Part("end-right", 218, 240, 24, 90, 0, 70)
                .Seat("sofa", 70, 57, SeatTop, 70, 125).Seat("sofa", 170, 57, SeatTop, 170, 125);
            divan.Variants = 4; divan.States = true;

            HomePiece rocker = New(list, HomeThing.RockingChair, "rocking-chair", "Rocking chair", "Sallanan sandalye", 84, 95, 126)
                .Part("seat", 11, 73, 24, 95, 0, SeatBox).Part("back", 11, 73, 0, 24, 0, 126).Part("pad", 11, 73, 24, 36, SeatBox, 120)
                .Part("side-left", 0, 11, 0, 95, 0, 80).Part("side-right", 73, 84, 0, 95, 0, 80)
                .Seat("sofa", 42, 55, SeatTop, 42, 128);
            rocker.AtWall = false; rocker.Variants = 4; rocker.States = true;
        }

        // a sofa with an arm at each end, a back, back cushions and a throw pillow in each corner
        static void Sofa(List<HomePiece> list, int kind, string id, string name, string nameTr, double width, int seats)
        {
            const double arm = 20;
            HomePiece p = New(list, kind, id, name, nameTr, width, 95, 120)
                .Part("base", arm, width - arm, 24, 95, 0, SeatBox).Part("back", 0, width, 0, 24, 0, 120).Part("cushions", arm, width - arm, 24, 43, SeatBox, 120)
                .Part("arm-left", 0, arm, 24, 95, 0, 90).Part("arm-right", width - arm, width, 24, 95, 0, 90)
                .Part("pillow-left", arm, arm + 19, 44, 64, SeatBox, 76).Part("pillow-right", width - arm - 19, width - arm, 44, 64, SeatBox, 76);
            double each = (width - 2 * arm) / seats;
            for (int k = 0; k < seats; k++)
            {
                double u = arm + each * (k + 0.5);
                p.Seat("sofa", u, 62, SeatTop, u, 130);
            }
            p.Variants = 6; p.States = true;
        }
    }
}
