// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System.Collections.Generic;

namespace ClaudeTogether
{
    static partial class HomeThing
    {
        // the bathroom's own: on the floor from 300, on the walls from 500
        public const int CurtainBath = 300, Hamper = 301, BathMat = 302, BathCabinet = 303;
        public const int BathShelf = 500;
    }

    // The bathroom. Water, spray and foam are drawn only while somebody uses a thing. Painted in Homes/Painters/WorldArt.Pieces.Bathroom.cs.
    static partial class HomePieces
    {
        // The parts of the bath: a back and a front side, the end behind the bather's back, the end towards the feet, the floor under the bather and the water over them.
        // The bather sits in the middle cell (BathSeatU, BathSeatV), so that each of the others is drawn wholly before or wholly after them.
        // The parts of a piece are drawn one by one: every cut (and what is left beyond it) must be a multiple of 12.5 cm, two whole
        // picture points, or the parts are sampled out of step and leave holes of a point where they meet.
        public const double BathW = 187.5, BathD = 87.5, BathHigh = 62, BathSeatU = 56.25, BathSeatV = 43.75, BathHalf = 18.75;
        // The shower: the bather stands in the middle; four sides, the tray under the feet and what is over them (the head and the water)
        public const double ShowerSide = 100, ShowerHalf = 25;
        // The toilet: the cistern behind, the bowl under whoever sits, and the roll and brush beside
        public const double ToiletW = 62.5, ToiletD = 75, ToiletSideU = 12.5, ToiletTankV = 25, ToiletSeatV = 46, ToiletBowlU = 37.5;

        static void Bathroom(List<HomePiece> list)
        {
            Tub(New(list, HomeThing.Bath, "bathtub", "Bathtub", "Küvet", BathW, BathD, BathHigh), BathHigh, 3);
            Tub(New(list, HomeThing.CurtainBath, "bathtub-curtain", "Bathtub with a shower curtain", "Duş perdeli küvet", BathW, BathD, 200), 200, 3);

            double s = ShowerSide, a = s / 2 - ShowerHalf, z = s / 2 + ShowerHalf;
            HomePiece sh = New(list, HomeThing.Shower, "shower", "Shower cabin", "Duşakabin", s, s, 205)
                .Part("back", 0, s, 0, a, 0, 205).Part("front", 0, s, z, s, 0, 205).Part("left", 0, a, a, z, 0, 205).Part("right", z, s, a, z, 0, 205)
                .Part("tray", a, z, a, z, 0, 3).Part("spray", a, z, a, z, 8, 205);
            Use(sh, "shower", s / 2, s / 2, 0, s / 2, s + 32, false, 0);
            sh.Variants = 3; sh.States = true;

            double tv = ToiletTankV, su = ToiletSideU;
            HomePiece t = New(list, HomeThing.Toilet, "toilet", "Toilet", "Klozet", ToiletW, ToiletD, 80)
                .Part("tank", 0, ToiletW, 0, tv, 0, 80).Part("bowl", su, ToiletW, tv, ToiletD, 0, 42).Part("side", 0, su, tv, ToiletD, 0, 80);
            Use(t, "toilet", ToiletBowlU, ToiletSeatV, 41, ToiletBowlU, 94, true, 0);
            t.Variants = 3; t.States = true;

            HomePiece bs = New(list, HomeThing.Basin, "basin", "Washbasin", "Lavabo", 90, 62, 96).Part("body", 0, 90, 0, 62, 0, 96).Stand("wash", 45, 98);
            bs.Variants = 4; bs.States = true;
            HomePiece w = New(list, HomeThing.Washer, "washer", "Washing machine", "Çamaşır makinesi", 62, 60, 90).Part("body", 0, 62, 0, 60, 0, 90).Stand("wash", 31, 96);
            w.Variants = 3; w.States = true;

            HomePiece h = New(list, HomeThing.Hamper, "hamper", "Laundry basket", "Kirli sepeti", 52, 42, 70).Part("body", 0, 52, 0, 42, 0, 70);
            h.Variants = 3;
            HomePiece m = New(list, HomeThing.BathMat, "bath-mat", "Bath mat", "Banyo paspası", 70, 46, 4).Part("body", 0, 70, 0, 46, 0, 4, false);
            m.Variants = 3; m.AtWall = false;
            HomePiece c = New(list, HomeThing.BathCabinet, "bath-cabinet", "Bathroom cabinet", "Banyo dolabı", 54, 36, 172).Part("body", 0, 54, 0, 36, 0, 172);
            c.Variants = 3;
        }

        // a bath: its parts and the bather's place (sitting in the water, looking at the tap end)
        static void Tub(HomePiece p, double high, int shapes)
        {
            double u0 = BathSeatU - BathHalf, u1 = BathSeatU + BathHalf, v0 = BathSeatV - BathHalf, v1 = BathSeatV + BathHalf;
            p.Part("back", 0, BathW, 0, v0, 0, high).Part("front", 0, BathW, v1, BathD, 0, high).Part("head", 0, u0, v0, v1, 0, BathHigh)
             .Part("foot", u1, BathW, v0, v1, 0, BathHigh).Part("floor", u0, u1, v0, v1, 0, 22).Part("water", u0, u1, v0, v1, 40, BathHigh);
            Use(p, "bath", BathSeatU, BathSeatV, 26, 100, BathD + 30, true, 3);
            p.Variants = shapes; p.States = true;
        }

        // a place with its own way to walk to and a turn of the way one looks (see PiecePlace.Turn)
        static void Use(HomePiece p, string group, double u, double v, double topCm, double fromU, double fromV, bool sit, int turn)
        {
            PiecePlace q = new PiecePlace();
            q.Group = group; q.U = u; q.V = v; q.TopCm = topCm; q.FromU = fromU; q.FromV = fromV; q.Sit = sit; q.Turn = turn; q.Side = p.Places.Count;
            p.Places.Add(q);
        }
    }
}
