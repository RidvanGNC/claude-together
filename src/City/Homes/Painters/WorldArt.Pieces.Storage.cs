// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Wardrobe, shelves, chest of drawers and the things of the hall (the sizes, parts and places are in Homes/Model/HomePieces.Storage.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    //
    // How front and back are told apart: the front has doors and drawers standing out of a dark gap, handles, a recessed plinth and a cornice that
    // overhangs; the back is a sheet of raw hardboard in a frame, with a batten and nail heads and nothing to take hold of. A side shows the edge of the
    // doors and the handles at its front end.
    static partial class WorldArt
    {
        static void PaintStorage(HomeBrush b)
        {
            Stg g = new Stg(b);
            switch (b.Piece.Kind)
            {
                case HomeThing.Wardrobe: g.Wardrobe(); break;
                case HomeThing.Shelf: g.Bookshelf(); break;
                case HomeThing.Dresser: g.Dresser(); break;
                case HomeThing.ShoeCabinet: g.ShoeCabinet(); break;
                case HomeThing.CoatStand: g.CoatStand(); break;
                case HomeThing.ToyChest: g.ToyChest(); break;
                case HomeThing.Mirror: g.StandingMirror(); break;
            }
        }

        /// <summary>The painter of one piece of the storage group.</summary>
        sealed class Stg
        {
            const double U = 6.25;                  // one unit of the picture, in cm: nothing thinner is sure to be seen

            readonly HomeBrush b;
            readonly double W, D;
            readonly bool front;                    // the front can be seen
            readonly bool east;                     // it is the right hand face (darker)

            public Stg(HomeBrush brush)
            {
                b = brush; W = b.W; D = b.D; front = b.SeesFront; east = b.Front == Heading.East;
            }

            // ---------- materials ----------

            // a colour of a surface: on the darker right hand face a dark wood is lifted one tone, so that its seams stay visible
            RMat Face(Ramp r, int bias) { return RMat.Of(r, east && bias < 0 ? bias + 1 : bias); }
            // the shadow in the gaps between doors and drawers
            static RMat Gap(Ramp r) { return RMat.Of(r, -2); }
            Ramp WoodR { get { return b.Colors.Wood; } }
            int WoodB { get { return b.Colors.WoodBias; } }
            Ramp FrontR { get { return b.Colors.Front; } }
            RMat Wood { get { return Face(WoodR, WoodB); } }
            RMat WoodDeep { get { return Face(WoodR, WoodB - 1); } }
            // painted fronts are the theme's colour for cupboards
            int FrontB { get { return FrontR == Ramp.Wood ? WoodB : 0; } }
            RMat Paint { get { return Face(FrontR, FrontB); } }

            static double Lum(Ramp r, int tone) { int c = Pal.Raw(r, tone); return 0.3 * ((c >> 16) & 255) + 0.59 * ((c >> 8) & 255) + 0.11 * (c & 255); }

            // the metal of handles: the theme's, unless it would be lost on the door it is fixed to
            RMat HandleOn(Ramp door, int bias)
            {
                double on = Lum(door, 2 + bias);
                Ramp m = b.Colors.Metal;
                if (door == Ramp.Wood || door == Ramp.Terra) return RMat.Of(Ramp.Yellow, 1);
                if (on > 165) return m == Ramp.Yellow ? RMat.Of(Ramp.Yellow, -2) : RMat.Of(Ramp.Dark, 1);
                if (m == Ramp.Yellow) return RMat.Of(Ramp.Yellow, 1);
                if (Math.Abs(Lum(m, 2) - on) >= 55) return RMat.Of(m);
                return on > 120 ? RMat.Of(Ramp.Dark, 1) : RMat.Of(Ramp.White);
            }

            static int Glint { get { return Pal.C(Ramp.White, 3); } }
            static int Ink { get { return Pal.C(Ramp.Dark, 1); } }

            // ---------- small shapes ----------

            void Box(RMat m, double u0, double u1, double v0, double v1, double z0, double z1) { b.Box(m, u0, u1, v0, v1, z0, z1); }

            // a flat shape cut out of a board: its outline as pairs (u, z), from v0 to v1
            void Slab(RMat m, double v0, double v1, params double[] uz)
            {
                List<double> p = new List<double>();
                for (int k = 0; k + 1 < uz.Length; k += 2) { p.Add(uz[k]); p.Add(v0); p.Add(uz[k + 1]); p.Add(uz[k]); p.Add(v1); p.Add(uz[k + 1]); }
                b.Hull(m, p.ToArray());
            }

            void Oval(RMat m, double v0, double v1, double cu, double cz, double ru, double rz)
            {
                const int n = 12;
                double[] uz = new double[n * 2];
                for (int k = 0; k < n; k++)
                {
                    double a = (k + 0.5) * 2 * Math.PI / n;
                    uz[k * 2] = cu + ru * Math.Cos(a); uz[k * 2 + 1] = cz + rz * Math.Sin(a);
                }
                Slab(m, v0, v1, uz);
            }

            // a contact shadow in the shape of the footprint
            void Contact(double u0, double u1, double v0, double v1) { Box(RMat.Shade(), u0 - 3, u1 + 4, v0, v1 + 4, 0, 1.2); }

            // the back of a piece of cabinet work: raw hardboard in a frame, a batten across it and, on tall ones, a nail head in each corner
            void Back(double u0, double u1, double z0, double z1, double v)
            {
                if (front) return;
                RMat board = RMat.Of(Ramp.Cream, -1), batten = RMat.Of(Ramp.Wood, 0);
                Box(board, u0 + U, u1 - U, v, v + U, z0 + U, z1 - U);
                double mid = z0 + (z1 - z0) * (z1 - z0 > 130 ? 0.52 : 0.5);
                Box(batten, u0 + U, u1 - U, v, v + U, mid - U / 2, mid + U / 2);
                if (z1 - z0 < 100) return;
                int nail = Pal.C(Ramp.Dark, 3);
                foreach (double u in new[] { u0 + 2.5 * U, u1 - 2.5 * U }) { b.Dot(nail, u, v, z0 + 2 * U); b.Dot(nail, u, v, z1 - 2 * U); }
            }

            // a vertical bar handle standing out of a door whose face is at v
            void Bar(RMat m, double u, double v, double z0, double z1) { Box(m, u - U / 2, u + U / 2, v - 2, v + 4, z0, z1); Spot(Glint, u, v + 4, z1 - 2); }
            // a horizontal bar handle
            void Rail(RMat m, double u0, double u1, double v, double z) { Box(m, u0, u1, v - 2, v + 3, z - U / 2, z + U / 2); }
            // a round knob
            void Knob(RMat m, double u, double v, double z) { Box(m, u - U / 2, u + U / 2, v - 2, v + 4, z - U / 2, z + U / 2); }

            // the line between two drawers or two leaves, exactly one picture unit wide so that it is drawn unbroken
            void SeamH(Ramp r, double u0, double u1, double v, double z) { Box(Gap(r), u0, u1, v - 4, v + 0.3, z, z + U); }
            void SeamV(Ramp r, double u, double v, double z0, double z1) { Box(Gap(r), u, u + U, v - 4, v + 0.3, z0, z1); }

            // a raised field in a door or drawer front: a dark moulding round a panel
            void Field(Ramp r, int bias, double u0, double u1, double z0, double z1, double v)
            {
                Box(Face(r, bias - 1), u0, u1, v - U, v + 1, z0, z1);
                Box(Face(r, bias), u0 + U, u1 - U, v - U, v + 2.4, z0 + U, z1 - U);
            }

            // a raised panel that is only a tone lighter than its door
            void Raised(Ramp r, int bias, double u0, double u1, double z0, double z1, double v)
            {
                Box(Face(r, bias + 1), u0, u1, v - U, v + 1, z0, z1);
            }

            // a looking glass: a pale pane, the floor of the room seen low in it, two slanting glints
            void Glass(double u0, double u1, double z0, double z1, double v)
            {
                Box(RMat.Fix(0xB9D2E0), u0, u1, v - U, v, z0, z1);
                Box(RMat.Fix(0x8FA6B4), u0, u1, v - U, v + 0.2, z0, z0 + (z1 - z0) * 0.24);
                Glints(u0, u1, z0, z1, v + 0.2);
            }

            // one pixel on a face that looks forward: left out when the front cannot be seen, or it would shine through thin boards
            void Spot(int rgb, double u, double v, double z) { if (front) b.Dot(rgb, u, v, z); }

            // a short slanting light on glass
            void Streak(double u, double z, double v, int count)
            {
                double rise = east ? 0.55 : 1.5;
                for (int k = 0; k < count; k++) Spot(Glint, u + k * U, v, z + k * U * rise);
            }

            void Glints(double u0, double u1, double z0, double z1, double v)
            {
                double rise = east ? 0.55 : 1.5;                  // so that the line runs at 45 degrees on the screen on both faces
                double u = u0 + (u1 - u0) * 0.18, z = z0 + (z1 - z0) * 0.52;
                for (; u < u0 + (u1 - u0) * 0.8 && z < z1 - 8; u += U, z += U * rise) Spot(Glint, u, v, z);
                u = u0 + (u1 - u0) * 0.5; z = z0 + (z1 - z0) * 0.4;
                for (int k = 0; k < 3 && u < u1 - 5; k++, u += U, z += U * rise) Spot(Pal.C(Ramp.White, 2), u, v, z);
            }

            // ---------- things that lie and stand about ----------

            // a garment on a hanger: shoulders, a body that widens to the hem, sleeves and a line down the front
            void Coat(Ramp r, int bias, double cu, double v0, double top, double length, double half, bool open)
            {
                double hem = top - length, thick = 12;
                RMat body = RMat.Of(r, bias), sleeve = RMat.Of(r, bias - 1);
                Box(RMat.Of(Ramp.Steel, 1), cu - 3, cu + 3, v0 + 4, v0 + 8, top, top + 7);                    // the hook of the hanger
                Slab(body, v0, v0 + thick, cu - 6, top + 1, cu + 6, top + 1, cu + half - 3, top - 10, cu + half - 4, hem, cu - half + 4, hem, cu - half + 3, top - 10);
                Slab(sleeve, v0, v0 + thick + 2.5, cu - half + 3, top - 8, cu - half + 9, top - 11, cu - half + 7, top - length * 0.64, cu - half, top - length * 0.62, cu - half, top - 16);
                Slab(sleeve, v0, v0 + thick + 2.5, cu + half - 3, top - 8, cu + half - 9, top - 11, cu + half - 7, top - length * 0.64, cu + half, top - length * 0.62, cu + half, top - 16);
                if (open)
                {
                    Slab(RMat.Of(Ramp.White), v0, v0 + thick + 1.5, cu - 5, top, cu + 5, top, cu, top - 20);   // the shirt seen between the lapels
                    Box(sleeve, cu - U / 2, cu + U / 2, v0, v0 + thick + 1.5, hem, top - 20);
                }
                else Box(sleeve, cu - 5, cu + 5, v0, v0 + thick + 2, top - 5, top + 1);                       // a collar
            }

            // a pair of shoes, heels at the back, toes to the front
            void Shoes(Ramp r, double u, double z, double v0, double v1)
            {
                for (int k = 0; k < 2; k++)
                {
                    double u0 = u + k * 20, u1 = u0 + 14;
                    Box(RMat.Of(r == Ramp.White ? Ramp.Steel : Ramp.White, -1), u0, u1, v0, v1, z, z + 3.5);
                    b.Hull(RMat.Of(r), u0, v0, z + 3.5, u1, v0, z + 3.5, u0, v1 - 2, z + 3.5, u1, v1 - 2, z + 3.5,
                           u0, v0, z + 16, u1, v0, z + 16, u0, v0 + (v1 - v0) * 0.45, z + 15, u1, v0 + (v1 - v0) * 0.45, z + 15, u0, v1 - 4, z + 9, u1, v1 - 4, z + 9);
                    Box(RMat.Of(Ramp.Dark, 1), u0 + 3, u1 - 3, v0 + 2, v0 + (v1 - v0) * 0.42, z + 15, z + 16.6);      // the opening
                }
            }

            // one shoe or boot seen from the side: white sole, high heel part on the left, a low round toe on the right
            void SideShoe(Ramp r, double u, double z, double v1, double length, double tall)
            {
                double v0 = v1 - 13;
                Box(RMat.Of(r == Ramp.White ? Ramp.Steel : Ramp.White), u, u + length, v0, v1, z, z + 4.5);
                Slab(RMat.Of(r), v0, v1 - 0.5, u, z + 4.5, u + length, z + 4.5, u + length, z + 9, u + length - 5, z + 12.5,
                     u + length * 0.5, z + 13.5, u + length * 0.44, z + tall, u, z + tall);
                Box(RMat.Of(Ramp.Dark, 1), u + 2, u + length * 0.44 - 2, v0, v1 - 3, z + tall - 0.5, z + tall + 1.2);
            }

            // a woven or cloth box that is pulled out of a shelf, with a slot to hold it by
            void Basket(Ramp r, double u0, double u1, double v0, double v1, double z0, double z1)
            {
                Box(Face(r, 0), u0, u1, v0, v1, z0, z1);
                Box(Face(r, -1), u0, u1, v1 - 3, v1 + 0.2, z1 - 6, z1);
                double mid = (u0 + u1) / 2;
                Box(Gap(r), mid - 8, mid + 8, v1 - 3, v1 + 0.4, z1 - 15, z1 - 9);
            }

            void Vase(Ramp r, double u, double v, double z, bool flowers)
            {
                b.Post(RMat.Of(r), u, v, z, 13, 6, 10);
                b.Post(RMat.Of(r), u, v, z + 13, 7, 10, 4);
                b.Post(RMat.Of(r, 1), u, v, z + 20, 5, 4, 6);
                if (!flowers) return;
                Box(RMat.Of(Ramp.Leaf), u - 3, u + 3, v - 3, v + 3, z + 25, z + 36);
                b.Ball(RMat.Of(Ramp.Red, 1), u - 7, v, z + 34, 6.5);
                b.Ball(RMat.Of(Ramp.Yellow), u + 7, v, z + 33, 6.5);
                b.Ball(RMat.Of(Ramp.Red, 1), u + 1, v, z + 42, 6.5);
            }

            void PotPlant(double u, double v, double z)
            {
                b.Post(RMat.Of(Ramp.Terra, 1), u, v, z, 13, 7, 11);
                b.Ball(RMat.Leaf(Ramp.Leaf), u, v, z + 21, 11);
                b.Ball(RMat.Leaf(Ramp.Leaf), u - 8, v + 2, z + 17, 7);
                b.Ball(RMat.Leaf(Ramp.Green), u + 8, v - 1, z + 18, 7);
            }

            // books standing side by side, in two colours that go together; the last one may lean against the others
            double Books(double u, double z, double v0, double v1, int count, int salt, bool lean)
            {
                Ramp[][] sets =
                {
                    new[] { Ramp.Red, Ramp.Terra }, new[] { Ramp.Blue, Ramp.Sea }, new[] { Ramp.Green, Ramp.Pine }, new[] { Ramp.Orange, Ramp.Yellow }
                };
                Ramp[] set = sets[(salt & 0x7fffffff) % sets.Length];
                for (int k = 0; k < count; k++)
                {
                    double wide = 7.8, tall = k % 3 == 2 ? 25 : 31;
                    // two of one colour, then one of the other, then a pale one: rows that read as books and not as spots
                    Ramp r = k % 4 == 2 ? set[1] : (k % 4 == 3 ? Ramp.Cream : set[0]);
                    Box(Face(r, k % 4 == 1 ? -1 : 0), u, u + wide, v0, v1, z, z + tall);
                    u += wide;
                }
                if (lean)
                {
                    Slab(Face(set[1], 0), v0, v1, u + 8, z, u + 16, z, u + 8, z + 29, u + 1, z + 26);
                    u += 17;
                }
                return u;
            }

            // books lying in a pile
            void Pile(double u, double z, double v0, double v1, int salt)
            {
                Ramp[] r = { Ramp.Terra, Ramp.Cream, Ramp.Sea, Ramp.Slate };
                Box(Face(r[salt % 4], 0), u, u + 26, v0, v1, z, z + 6.25);
                Box(Face(r[(salt + 1) % 4], 0), u + 2, u + 24, v0, v1 - 1, z + 6.25, z + 12.5);
                Box(Face(r[(salt + 2) % 4], 0), u + 4, u + 21, v0, v1 - 2, z + 12.5, z + 18);
            }

            // a framed picture standing: a golden frame round a little landscape of sky, sun and a hill
            void Frame(double u, double v, double z, Ramp picture)
            {
                Box(RMat.Of(Ramp.Yellow, -1), u, u + 27, v - 5, v, z, z + 30);
                Box(RMat.Of(Ramp.Glass, 1), u + U, u + 27 - U, v - 5, v + 0.5, z + U, z + 30 - U);
                Slab(RMat.Of(picture == Ramp.Sea || picture == Ramp.Blue ? Ramp.Green : Ramp.Leaf), v - 5, v + 1, u + U, z + U, u + 27 - U, z + U, u + 27 - U, z + 11, u + 11, z + 19, u + U, z + 13);
                Spot(Pal.C(Ramp.Yellow, 3), u + 18, v + 1, z + 21);
            }

            void Hat(Ramp r, double u, double v, double z)
            {
                b.Post(RMat.Of(r, -1), u, v, z, 4, 15, 15);
                b.Post(RMat.Of(r), u, v, z + 4, 10, 9, 7);
                b.Post(RMat.Of(Ramp.Dark, 1), u, v, z + 4, 3.5, 9.4, 9);
            }

            // ============================== wardrobe ==============================

            public void Wardrobe()
            {
                Contact(U, W - U, 0, D - U);
                bool open = front && (b.State & 1) != 0;
                switch (b.Style)
                {
                    case 1: WardrobeSliding(open); break;
                    case 2: WardrobeMirrorDoor(open); break;
                    case 3: WardrobeOpen(open); break;
                    case 4: WardrobeWithBoxes(open); break;
                    case 5: WardrobeOnLegs(open); break;
                    default: WardrobeClassic(open); break;
                }
            }

            // the carcass: dark inside (seen in the gaps), two sides, a back, a plinth that is set back and a cornice that stands out
            void Carcass(Ramp r, int bias, double z0, double z1, bool plinth, int crown)
            {
                double c0 = U, c1 = W - U;
                Box(Gap(r), c0 + U, c1 - U, 0, D - 2 * U, z0, z1);
                Box(Face(r, bias), c0, c0 + U, 0, D - 2 * U, z0, z1);
                Box(Face(r, bias), c1 - U, c1, 0, D - 2 * U, z0, z1);
                Box(Face(r, bias), c0, c1, 0, 2 * U, z0, z1);
                // a seam on each side where the doors begin: that end is the front
                Box(Gap(r), c0, c0 + U, D - 3 * U, D - 2 * U, z0, z1);
                Box(Gap(r), c1 - U, c1, D - 3 * U, D - 2 * U, z0, z1);
                if (plinth)
                {
                    Box(Face(r, bias - 1), c0, c1, 0, D - 3 * U, 0, z0);
                }
                if (crown > 0)
                {
                    // a cornice: a narrow neck and a board that stands out to the front and the sides
                    Box(Face(r, bias), c0, c1, 0, D - U, z1, z1 + U);
                    Box(Face(r, bias - 1), 0, W, 0, D, z1 + U, z1 + U * 1.6);
                    Box(Face(r, bias), 0, W, 0, D, z1 + U * 1.6, z1 + U * (crown + 1));
                }
                Back(c0, c1, z0, z1 + (crown > 0 ? U : 0), 0);
            }

            // the inside of a wardrobe seen through an open or slid door: a rail, clothes on hangers and a box on a shelf
            void Inside(double u0, double u1, double z0, double z1)
            {
                double v = D - 2 * U;
                Box(RMat.Of(WoodR, -1), u0, u1, v - U, v + 0.2, z0, z1);
                Box(RMat.Of(WoodR, 0), u0, u1, v - U, v + 2, z1 - 34, z1 - 28);
                Basket(b.Colors.Accent, u0 + 4, u1 - 4, v - U, v + 2.4, z1 - 28, z1 - 8);
                Box(RMat.Of(Ramp.Steel, 1), u0, u1, v - U, v + 2.4, z1 - 46, z1 - 40);
                Ramp[] cloth = { b.Colors.Fabric, Ramp.White, b.Colors.Accent, Ramp.Slate, Ramp.Terra };
                int n = Math.Max(2, (int)((u1 - u0) / 11));
                double step = (u1 - u0) / n;
                for (int k = 0; k < n; k++)
                {
                    double a = u0 + k * step + 1, len = 70 + ((k + b.Seed) % 3) * 14;
                    Ramp r = cloth[(k + b.Seed) % cloth.Length];
                    Slab(RMat.Of(r, k % 2 == 0 ? 0 : -1), v - U, v + 3.4, a + 1.5, z1 - 46, a + step - 3.5, z1 - 46, a + step - 1.5, z1 - 54, a + step - 1.5, z1 - 46 - len, a, z1 - 46 - len, a, z1 - 54);
                }
                Box(RMat.Of(WoodR, 0), u0, u1, v - U, v + 3, z0 + 22, z0 + 27);
                Pile(u0 + (u1 - u0 - 26) / 2, z0 + 27, v - U, v + 3, b.Seed % 4);
            }

            // a hinged door standing open at a right angle, hinged at u = hinge; it stands out in front of the piece, beside the person
            void OpenLeaf(Ramp r, int bias, double hinge, double width, double z0, double z1, bool mirrorInside)
            {
                double u0 = hinge - U / 2, u1 = hinge + U / 2, v0 = D - 2 * U, v1 = v0 + width;
                Box(Face(r, bias), u0, u1, v0, v1, z0, z1);
                if (mirrorInside) Box(RMat.Fix(0xB9D2E0), u0 - 0.4, u1 + 0.4, v0 + 10, v1 - 10, z0 + 30, z1 - 20);
                else
                {
                    Box(Face(r, bias - 1), u0 - 0.4, u1 + 0.4, v0 + 8, v1 - 8, z0 + 14, z1 - 14);
                    Box(Face(r, bias), u0 - 0.8, u1 + 0.8, v0 + 12, v1 - 12, z0 + 20, z1 - 20);
                }
                Box(RMat.Of(Ramp.Steel, 1), u0 - 1, u1 + 1, v1 - U, v1, (z0 + z1) / 2 - 9, (z0 + z1) / 2 + 9);
            }

            // which of two edges of a door is the farther one from the viewer: an open leaf hinged there is rightly drawn behind the person
            double FarHinge(double u0, double u1) { return east ? u1 - U / 2 : u0 + U / 2; }

            // three doors with raised panels, a deep cornice, brass or steel handles
            void WardrobeClassic(bool open)
            {
                double z0 = 2 * U, z1 = 215 - 3 * U;
                Carcass(WoodR, WoodB, z0, z1, true, 2);
                // a foot at each front corner of the plinth
                Box(WoodDeep, U, 4 * U, D - 3 * U, D - U, 0, z0);
                Box(WoodDeep, W - 4 * U, W - U, D - 3 * U, D - U, 0, z0);
                double dw = (W - 2 * U - 2 * U) / 3, face = D - U;
                RMat handle = RMat.Of(Ramp.Yellow, Lum(WoodR, 2 + WoodB) > 150 ? -1 : 1);
                for (int k = 0; k < 3; k++)
                {
                    double u0 = U + k * (dw + U), u1 = u0 + dw;
                    if (open && k == 1)
                    {
                        Inside(u0, u1, z0 + 2, z1 - 2);
                        OpenLeaf(WoodR, WoodB, FarHinge(u0, u1), dw, z0 + 2, z1 - 2, true);
                        continue;
                    }
                    Box(Wood, u0, u1, D - 2 * U, face, z0 + 2, z1 - 2);
                    Field(WoodR, WoodB, u0 + 5, u1 - 5, z0 + 12, z0 + 66, face);
                    Field(WoodR, WoodB, u0 + 5, u1 - 5, z0 + 80, z1 - 12, face);
                    double hu = k == 0 ? u1 - 5 : u0 + 5;
                    Bar(handle, hu, face, 96, 118);
                    b.Dot(Ink, hu, face + 0.2, 88);
                }
            }

            // two sliding doors, one running in front of the other: a painted one with wooden bands and a mirrored one, tracks above and below
            void WardrobeSliding(bool open)
            {
                double z0 = 2 * U, z1 = 215 - 2 * U;
                Ramp r = FrontR; int bias = FrontB;
                Carcass(r, bias, z0, z1, true, 0);
                RMat track = RMat.Of(Ramp.Steel, -1), rim = RMat.Of(Ramp.Steel, 1);
                Box(Face(r, bias), U, W - U, 0, D - U, z1, 215);
                Box(track, U, W - U, D - 2 * U, D, z1 - U, z1 + U);
                Box(track, U, W - U, D - 2 * U, D, z0 - U, z0);
                double pz0 = z0, pz1 = z1 - U, wide = (W - 2 * U) / 2 + U;
                // the mirrored panel runs on the inner track
                double m0 = W - U - wide, m1 = W - U, mv = D - U - 2;
                Box(rim, m0, m1, D - 2 * U, mv, pz0, pz1);
                Glass(m0 + U, m1 - U, pz0 + U, pz1 - U, mv + 0.6);
                // the painted panel runs on the outer track; while somebody dresses it is pushed over the mirror
                double a = open ? m0 - U : U, c = a + wide, face = D - 1;
                if (open) Inside(U + 2, m0 - U, pz0, pz1);
                Box(rim, a, c, D - U - 1, face, pz0, pz1);
                Box(Face(r, bias), a + U, c - U, D - U - 1, face + 0.4, pz0 + 2, pz1 - 2);
                // two inlaid bands of wood: they run across, so the door cannot be taken for the side of the piece
                Ramp inlay = r == Ramp.Wood ? b.Colors.Accent : WoodR;
                int inlayB = inlay == Ramp.Wood ? WoodB : 0;
                Box(Face(inlay, inlayB), a + U, c - U, D - U - 1, face + 0.8, 112, 130);
                Box(Face(inlay, inlayB), a + U, c - U, D - U - 1, face + 0.8, 137, 143);
                // grooves to pull by, on the meeting edges
                Box(Gap(r), c - 2.6 * U, c - 1.6 * U, D - U - 1, face + 1, 78, 108);
                if (!open) Box(RMat.Of(Ramp.Dark, 1), m1 - 2.6 * U, m1 - 1.6 * U, D - 2 * U, mv + 1.2, 78, 108);
            }

            // a long mirror door between two painted ones, two wide drawers under them
            void WardrobeMirrorDoor(bool open)
            {
                double z0 = 2 * U, z1 = 215 - 2 * U;
                Ramp r = FrontR; int bias = FrontB;
                Carcass(WoodR, WoodB, z0, z1, true, 1);
                double face = D - U, drawerTop = z0 + 46;
                RMat gap = Gap(r), handle = HandleOn(r, bias);
                Box(gap, 2 * U, W - 2 * U, D - 3 * U, D - 2 * U + 0.4, z0, z1);
                double half = (W - 4 * U - U) / 2;
                for (int k = 0; k < 2; k++)
                {
                    double u0 = 2 * U + k * (half + U), u1 = u0 + half;
                    Box(Face(r, bias), u0, u1, D - 2 * U, face, z0 + 2, drawerTop - 4);
                    Rail(handle, (u0 + u1) / 2 - 14, (u0 + u1) / 2 + 14, face, z0 + 29);
                }
                double dw = (W - 4 * U - 2 * U) / 3;
                for (int k = 0; k < 3; k++)
                {
                    double u0 = 2 * U + k * (dw + U), u1 = u0 + dw, dz0 = drawerTop + 3.5, dz1 = z1 - 2;
                    if (open && k == 1)
                    {
                        Inside(u0, u1, dz0, dz1);
                        OpenLeaf(r, bias, FarHinge(u0, u1), dw, dz0, dz1, false);
                        continue;
                    }
                    Box(Face(r, bias), u0, u1, D - 2 * U, face, dz0, dz1);
                    if (k == 1) Glass(u0 + U, u1 - U, dz0 + U, dz1 - U, face + 0.6);
                    double hu = k == 2 ? u0 + 5 : u1 - 5;
                    if (k != 1) Bar(handle, hu, face, 100, 130); else Knob(handle, u0 + U / 2 + 1, face, 112);
                }
            }

            // an open wardrobe: a frame with a shelf of boxes, a rail with the clothes one can see and shoes below
            void WardrobeOpen(bool open)
            {
                double c0 = U, c1 = W - U, top = 205;
                RMat side = Wood, inner = RMat.Of(WoodR, WoodB - 1);
                Box(inner, c0, c1, 0, 2 * U, 0, top);                                   // the back board, darker than the frame
                Box(side, c0, c0 + U, 0, D - U, 0, top);
                Box(side, c1 - U, c1, 0, D - U, 0, top);
                double mid = 104;
                Box(side, mid, mid + U, 0, D - U, 0, 176);
                Box(side, c0, c1, 0, D - U, top - U, top);
                Box(side, c0, c1, 0, D - U, 168 - U, 168);                              // the shelf above the rail
                Box(side, c0, c1, 0, D - 2 * U, 8, 8 + U);                              // the bottom board
                // two boxes and a hat on the top shelf
                Basket(b.Colors.Accent, 18, 58, 14, D - 8, 168, 190);
                Basket(Ramp.Cream, 66, 100, 14, D - 8, 168, 188);
                Hat(Ramp.Slate, 129, D - 22, 168);
                // the rail and what hangs on it
                Box(RMat.Of(Ramp.Steel, 1), c0 + U, mid, 24, 24 + U, 152, 152 + U);
                Ramp[] cloth = { b.Colors.Fabric, Ramp.White, b.Colors.Accent, Ramp.Slate };
                double[] len = { 88, 72, 106, 80 };
                for (int k = 0; k < 4; k++)
                {
                    if (open && k == (east ? 2 : 1)) continue;                          // one has been taken off the rail
                    int n = (k + b.Seed) % 4;
                    Coat(cloth[n], 0, 25 + k * 22.5, 24 + (k % 2) * 6, 144, len[n], 11.5, n == 3);
                }
                // right hand column: folded things on two shelves, a basket below
                for (int k = 0; k < 2; k++)
                {
                    double z = 62 + k * 50;
                    Box(side, mid + U, c1 - U, 0, D - 2 * U, z - U, z);
                    Ramp r = cloth[(k * 2 + b.Seed) % 4];
                    Box(RMat.Of(r), mid + 11, c1 - 11, 14, D - 14, z, z + 13);
                    Box(RMat.Of(r == Ramp.White ? b.Colors.Fabric : Ramp.White), mid + 11, c1 - 11, 14, D - 14, z + 13, z + 25);
                }
                Basket(b.Colors.Fabric, mid + 9, c1 - 9, 14, D - 12, 8 + U, 44);
                // shoes on the bottom board
                Shoes(Ramp.Terra, 18, 8 + U, 20, D - 14);
                Shoes(Ramp.Dark, 62, 8 + U, 20, D - 14);
                Back(c0, c1, 0, top, 0);
            }

            // four flat doors with long handles and a row of small doors for the boxes above them
            void WardrobeWithBoxes(bool open)
            {
                double z0 = 2 * U, z1 = 215 - U, split = 156;
                Ramp r = FrontR; int bias = FrontB;
                Carcass(WoodR, WoodB, z0, z1, true, 0);
                Box(Wood, 0, W, 0, D - U, z1, 215);
                double face = D - U;
                Box(Gap(r), 2 * U, W - 2 * U, D - 3 * U, D - 2 * U + 0.4, z0, z1);
                Box(Wood, U, W - U, D - 2 * U, face, split - U, split + U);                // the board between the two rows
                RMat handle = HandleOn(r, bias), knob = HandleOn(WoodR, WoodB);
                double dw = (W - 2 * U - 3 * U) / 4;
                int away = east ? 2 : 1;
                for (int k = 0; k < 4; k++)
                {
                    double u0 = U + k * (dw + U), u1 = u0 + dw;
                    if (open && k == away)
                    {
                        Inside(u0, u1, z0 + 2, split - 2 * U);
                        OpenLeaf(r, bias, FarHinge(u0, u1), dw, z0 + 2, split - 2 * U, false);
                    }
                    else
                    {
                        Box(Face(r, bias), u0, u1, D - 2 * U, face, z0 + 2, split - U - 2);
                        Bar(handle, k % 2 == 0 ? u1 - 5 : u0 + 5, face, 74, 118);
                    }
                }
                double half = (W - 2 * U - U) / 2;
                for (int k = 0; k < 2; k++)
                {
                    double u0 = U + k * (half + U), u1 = u0 + half;
                    Box(Wood, u0, u1, D - 2 * U, face, split + U + 4, z1 - 3);
                    Knob(knob, k == 0 ? u1 - 10 : u0 + 10, face, split + 24);
                }
            }

            // two wide doors with a panel of the other colour, a drawer below, all on slim legs
            void WardrobeOnLegs(bool open)
            {
                double z0 = 24, z1 = 215 - U;
                Ramp r = FrontR; int bias = FrontB;
                RMat leg = WoodDeep;
                foreach (double u in new[] { 9.0, W - 9 })
                    foreach (double v in new[] { 8.0, D - 14 })
                    {
                        double out0 = u < W / 2 ? -5 : 5;
                        b.Hull(leg, u + out0 - 2.5, v - 2.5, 0, u + out0 + 2.5, v - 2.5, 0, u + out0 - 2.5, v + 2.5, 0, u + out0 + 2.5, v + 2.5, 0,
                               u - 5, v - 5, z0, u + 5, v - 5, z0, u - 5, v + 5, z0, u + 5, v + 5, z0);
                    }
                Carcass(WoodR, WoodB, z0, z1, false, 0);
                Box(Wood, U, W - U, 0, D - 2 * U, z0 - U, z0);
                Box(Wood, 0, W, 0, D, z1, 215);
                double face = D - U, drawer = z0 + 34;
                Box(Gap(r), 2 * U, W - 2 * U, D - 3 * U, D - 2 * U + 0.4, z0, z1);
                RMat handle = HandleOn(r, bias);
                Box(Face(r, bias), U + 2, W - U - 2, D - 2 * U, face, z0 + 2, drawer - 4);
                Knob(handle, 46, face, z0 + 17); Knob(handle, W - 46, face, z0 + 17);
                double half = (W - 2 * U - 4 - U) / 2;
                Ramp panel = r == Ramp.Wood ? b.Colors.Accent : WoodR;
                int panelB = panel == Ramp.Wood ? WoodB : 0;
                for (int k = 0; k < 2; k++)
                {
                    double u0 = U + 2 + k * (half + U), u1 = u0 + half;
                    if (open && k == (east ? 1 : 0))
                    {
                        Inside(u0, u1, drawer + 3.5, z1 - 3);
                        OpenLeaf(r, bias, FarHinge(u0, u1), 50, drawer + 3.5, z1 - 3, true);
                        continue;
                    }
                    Box(Face(r, bias), u0, u1, D - 2 * U, face, drawer + 3.5, z1 - 3);
                    // an arched panel
                    Slab(Face(panel, panelB), D - 2 * U, face + 1.6, u0 + 13, drawer + 18, u1 - 13, drawer + 18, u1 - 13, z1 - 36, u1 - 24, z1 - 20, u0 + 24, z1 - 20, u0 + 13, z1 - 36);
                    Knob(handle, k == 0 ? u1 - 6 : u0 + 6, face + 1, 118);
                }
            }

            // ============================== bookshelf ==============================

            public void Bookshelf()
            {
                Contact(0, W, 0, D);
                bool taken = front && (b.State & 1) != 0;
                switch (b.Style)
                {
                    case 1: ShelfCubes(taken); break;
                    case 2: ShelfVitrine(taken); break;
                    case 3: ShelfLadder(taken); break;
                    case 4: ShelfMetal(taken); break;
                    default: ShelfClassic(taken); break;
                }
            }

            // what stands in one compartment of a bookshelf: one group of books, a free space and at most one other thing
            void Compartment(int n, double u0, double u1, double z, double v0, double v1)
            {
                int salt = n + b.Seed;
                double vm = (v0 + v1) / 2 + 2;
                switch (salt % 4)
                {
                    case 0: Books(u0 + 1, z, v0, v1, 7, salt, true); break;
                    case 1: Vase(b.Colors.Accent, u0 + 17, vm, z, false); Books(u1 - 42, z, v0, v1, 5, salt + 1, false); break;
                    case 2: Books(u0 + 1, z, v0, v1, 5, salt + 2, false); PotPlant(u1 - 17, vm, z); break;
                    default: Basket(b.Colors.Fabric, u0 + 4, u0 + 46, v0, v1, z, z + 25); Books(u1 - 33, z, v0, v1, 4, salt + 3, false); break;
                }
            }

            // a book drawn half out of the row, while somebody looks for one
            void DrawnBook(double u, double z)
            {
                Box(RMat.Of(Ramp.Yellow), u, u + 9.4, D - 14, D + 12, z, z + 29);
                Box(RMat.Of(Ramp.Cream, 1), u + 1.5, u + 8, D - 14, D + 12.4, z + 24, z + 29.4);
            }

            void ShelfClassic(bool taken)
            {
                double top = 195 - 2 * U;
                Box(RMat.Of(WoodR, WoodB - 1), 0, W, 0, U, 0, top);                      // the back board
                Box(Wood, 0, U, 0, D - 2, 0, top);
                Box(Wood, W - U, W, 0, D - 2, 0, top);
                Back(0, W, 0, top, 0);
                Box(WoodDeep, U, W - U, U, D - U, 0, 12);                                 // a plinth set back
                double[] board = { 12, 56, 100, 144 };
                for (int k = 0; k < board.Length; k++)
                {
                    Box(Wood, U, W - U, U, D, board[k], board[k] + U);
                    Compartment(k, U, W - U, board[k] + U, U, D - 3);
                }
                Box(Wood, 0, W, 0, D - 1, top, top + U);
                Box(WoodDeep, 0, W, 0, D, top + U, 195);                                  // the cornice
                if (taken) DrawnBook(W / 2 + 2, 100 + U);
            }

            // a grid of cubes, some with baskets
            void ShelfCubes(bool taken)
            {
                Ramp r = FrontR; int bias = FrontB;
                double top = 190, wall = U;
                Box(Face(r, bias - 1), 0, W, 0, U, 0, top);
                Box(Face(r, bias), 0, wall, 0, D, 0, top);
                Box(Face(r, bias), W - wall, W, 0, D, 0, top);
                double mid = W / 2;
                Box(Face(r, bias), mid - U / 2, mid + U / 2, U, D, 0, top);
                for (int row = 0; row <= 4; row++)
                {
                    double z = row == 4 ? top - wall : row * (top - wall) / 4;
                    Box(Face(r, bias), 0, W, U, D, z, z + wall);
                }
                for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 2; col++)
                    {
                        double u0 = col == 0 ? wall : mid + U / 2, u1 = col == 0 ? mid - U / 2 : W - wall;
                        double z = row * (top - wall) / 4 + wall;
                        // a chequer of baskets and open cubes
                        int n = row * 2 + col;
                        if (n == 0 || n == 3 || n == 4) Basket(n == 3 ? b.Colors.Accent : b.Colors.Fabric, u0 + 3, u1 - 3, U, D - 1, z, z + 32);
                        else if (n == 1) Pile((u0 + u1) / 2 - 13, z, U, D - 3, (1 + b.Seed) % 4);
                        else if (n == 2 || n == 7) Books(u0 + 2, z, U, D - 3, 4, n + b.Seed, false);
                        else if (n == 5) Vase(b.Colors.Accent, (u0 + u1) / 2, D / 2 + 3, z, false);
                        else Books(u0 + 2, z, U, D - 3, 2, n + b.Seed, true);
                    }
                PotPlant(20, D / 2, top);
                Back(0, W, 0, top, 0);
                if (taken) DrawnBook(mid + 14, (top - wall) / 4 * 3 + wall);
            }

            // doors below, glazed doors above with crockery and books behind them
            void ShelfVitrine(bool taken)
            {
                double low = 68, top = 195 - 2 * U;
                Box(RMat.Of(Ramp.Stone, 0), 0, W, 0, U, low, top);
                Box(Wood, 0, U, 0, D - 3, 10, top);
                Box(Wood, W - U, W, 0, D - 3, 10, top);
                Box(WoodDeep, 3, W - 3, 0, D - U, 0, 10);
                // the cupboard below
                Box(Gap(WoodR), U, W - U, 0, D - 7, 10, low);
                double half = (W - 3 * U) / 2;
                RMat handle = HandleOn(WoodR, WoodB);
                for (int k = 0; k < 2; k++)
                {
                    double u0 = U + k * (half + U);
                    Box(Wood, u0, u0 + half, D - 7, D - 2, 13, low - 3);
                    Field(WoodR, WoodB, u0 + 5, u0 + half - 5, 20, low - 10, D - 2);
                    Knob(handle, k == 0 ? u0 + half - 8 : u0 + 8, D, 40);
                }
                Box(Wood, 0, W, 0, D, low, low + U);
                // two shelves of things behind the glass
                for (int k = 0; k < 2; k++)
                {
                    double z = low + U + k * 52;
                    if (k == 1) Box(Wood, U, W - U, U, D - 3, z - U, z);
                    if (k == 0)
                    {
                        Books(2 * U, z, U, D - 5, 5, b.Seed + 1, true);
                        Vase(b.Colors.Accent, W - 26, D - 14, z, false);
                    }
                    else
                    {
                        // two plates standing on edge and two cups
                        foreach (double u in new[] { 27.0, W - 27 })
                        {
                            b.Rod(RMat.Of(Ramp.White), 'v', D - 15, 4, u, z + 18, 16);
                            b.Rod(RMat.Of(Ramp.Blue), 'v', D - 15, 4.6, u, z + 18, 8);
                        }
                    }
                }
                // the glazed doors: thin frames and a slanting light on each pane
                RMat frame = Wood;
                foreach (double u in new[] { U, W / 2 - U / 2, W - 2 * U }) Box(frame, u, u + U, D - 4, D - 1, low + U, top);
                Box(frame, U, W - U, D - 4, D - 1, top - 8, top);
                if (front)
                {
                    Streak(2 * U, low + 62, D - 1, 3);
                    Knob(handle, W / 2, D - 1, 108);
                }
                Back(0, W, 10, top, 0);
                Box(Wood, 0, W, 0, D - 1, top, top + U);
                Box(WoodDeep, 0, W, 0, D, top + U, 195);
                if (taken) DrawnBook(44, low + U);
            }

            // a leaning ladder with shelves that get narrower upwards
            void ShelfLadder(bool taken)
            {
                RMat rail = Wood;
                double topZ = 188;
                foreach (double u in new[] { 0.0, W - 1.5 * U })
                    b.Hull(rail, u, D - 11, 0, u + 1.5 * U, D - 11, 0, u, D, 0, u + 1.5 * U, D, 0, u, 0, topZ, u + 1.5 * U, 0, topZ, u, 11, topZ, u + 1.5 * U, 11, topZ);
                foreach (double u in new[] { 0.0, W - 1.5 * U }) Box(rail, u, u + 1.5 * U, 0, U, 0, topZ);
                double[] z = { 22, 66, 110, 154 };
                for (int k = 0; k < z.Length; k++)
                {
                    double deep = D - (D - 14) * (z[k] / topZ);
                    Box(Face(WoodR, WoodB), U, W - U, 0, deep, z[k], z[k] + U);
                    Box(Face(WoodR, WoodB - 1), U, W - U, deep - U, deep + 0.3, z[k], z[k] + U - 2);
                    double zz = z[k] + U, v1 = deep - 3;
                    if (k == 0) Basket(b.Colors.Fabric, 12, 56, 2, v1, zz, zz + 30);
                    else if (k == 1) Books(W - 57, zz, 2, v1, 6, b.Seed, false);
                    else if (k == 2) { Frame(16, v1 - 2, zz, b.Colors.Accent); Vase(b.Colors.Accent, W - 24, v1 - 8, zz, false); }
                    else PotPlant(W / 2, 11, zz);
                }
                Box(rail, 0, W, 0, U, topZ - U, topZ);
                if (taken) DrawnBook(28, 66 + U);
            }

            // thin iron posts, wooden boards and a cross of flat bars at the back
            void ShelfMetal(bool taken)
            {
                RMat iron = RMat.Of(Ramp.Slate, 0);
                double top = 190;
                foreach (double u in new[] { 0.0, W - U })
                {
                    Box(iron, u, u + U, 0, U, 0, top);
                    Box(iron, u, u + U, D - U, D, 0, top);
                }
                Slab(iron, 0, U, U, 62, U + 8, 62, W - U, 146, W - U - 8, 146);
                Slab(iron, 0, U, W - U - 8, 62, W - U, 62, U + 8, 146, U, 146);
                double[] z = { 14, 58, 102, 146, top - U };
                for (int k = 0; k < z.Length; k++)
                {
                    Box(Face(WoodR, WoodB), 0, W, 0, D, z[k], z[k] + U);
                    double zz = z[k] + U;
                    if (k == 0) { Basket(b.Colors.Fabric, 10, 50, 5, D - 6, zz, zz + 28); Basket(b.Colors.Accent, W - 50, W - 10, 5, D - 6, zz, zz + 28); }
                    else if (k == 1) Books(10, zz, 5, D - 6, 6, b.Seed, true);
                    else if (k == 2) Books(W - 48, zz, 5, D - 6, 5, b.Seed + 1, false);
                    else if (k == 3) PotPlant(24, D / 2, zz);
                }
                if (taken) DrawnBook(24, 102 + U);
            }

            // ============================== chest of drawers ==============================

            public void Dresser()
            {
                Contact(0, W, 0, D - U);
                bool pulled = front && (b.State & 1) != 0;
                switch (b.Style)
                {
                    case 1: DresserOnLegs(pulled); break;
                    case 2: DresserClassic(pulled); break;
                    case 3: DresserModern(pulled); break;
                    default: DresserPlain(pulled); break;
                }
            }

            const double Rise = 85 - U;             // where the top board of a chest of drawers begins

            // the body of a low piece: sides that end in a seam before the front board, and a back
            void LowBody(Ramp r, int bias, double z0, double z1)
            {
                Box(Face(r, bias), U, W - U, 0, D - 2 * U, z0, z1);
                Box(Gap(r), U, 2 * U, D - 3 * U, D - 2 * U + 0.3, z0, z1);
                Box(Gap(r), W - 2 * U, W - U, D - 3 * U, D - 2 * U + 0.3, z0, z1);
                Back(U, W - U, z0, z1, 0);
            }

            // the board of the drawer fronts; the seams are drawn over it
            void FrontBoard(Ramp r, int bias, double u0, double u1, double z0, double z1)
            {
                Box(Face(r, bias), u0, u1, D - 2 * U, D - U, z0, z1);
            }

            // a drawer pulled out: the dark hole behind it, its sides, the folded things in it and its front with a handle
            void Pulled(Ramp r, int bias, double u0, double u1, double z0, double z1, RMat handle)
            {
                double f = D - U, o = f + 22;
                Box(Gap(r), u0, u1, f - 4, f + 0.5, z0, z1);
                Box(RMat.Of(WoodR, WoodB - 1), u0, u1, f, o, z0, z0 + 4);
                Box(RMat.Of(WoodR, WoodB), u0, u0 + U, f, o, z0, z1 - 2);
                Box(RMat.Of(WoodR, WoodB), u1 - U, u1, f, o, z0, z1 - 2);
                double mid = (u0 + u1) / 2;
                Box(RMat.Of(b.Colors.Fabric), u0 + 8, mid - 2, f, o - 2, z0 + 4, z1 + 1);
                Box(RMat.Of(Ramp.White), mid + 2, u1 - 8, f, o - 2, z0 + 4, z1 - 1);
                Box(Face(r, bias), u0, u1, o - U, o, z0, z1);
                Rail(handle, mid - 11, mid + 11, o, (z0 + z1) / 2);
            }

            // the things on top: two at most, large enough to be known at once
            void TopThings(double top, int set)
            {
                switch (set % 4)
                {
                    case 0:
                        // a lamp with a wide shade and a framed picture
                        b.Post(RMat.Of(Ramp.Dark, 1), 28, D / 2, top, 4, 9, 9);
                        Box(RMat.Of(Ramp.Dark, 2), 25, 31, D / 2 - 3, D / 2 + 3, top + 4, top + 27);
                        b.Post(b.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Cream, 1), 28, D / 2, top + 25, 18, 18, 10);
                        Frame(W - 46, D / 2 + 6, top, b.Colors.Fabric);
                        break;
                    case 1:
                        Vase(b.Colors.Accent, 28, D / 2, top, true);
                        // a jewel box with a dark lid line
                        Box(RMat.Of(Ramp.Terra), W - 50, W - 16, D / 2 - 9, D / 2 + 11, top, top + 14);
                        Box(RMat.Of(Ramp.Terra, -2), W - 50, W - 16, D / 2 - 9, D / 2 + 11.4, top + 6, top + 10);
                        break;
                    case 2:
                        Frame(18, D / 2 + 4, top, b.Colors.Accent);
                        PotPlant(W - 28, D / 2, top);
                        break;
                    default:
                        PotPlant(26, D / 2, top);
                        Pile(W - 50, top, D / 2 - 11, D / 2 + 10, b.Seed % 4);
                        break;
                }
            }

            // two small drawers above two wide ones, on a plinth with block feet
            void DresserPlain(bool pulled)
            {
                Ramp r = b.Seed % 3 == 0 ? FrontR : WoodR; int bias = r == WoodR ? WoodB : FrontB;
                double z0 = 12, z1 = Rise;
                LowBody(r, bias, z0, z1);
                Box(Face(r, bias - 1), 2 * U, W - 2 * U, 0, D - 3 * U, 0, z0);
                Box(Face(r, bias - 1), U, 3 * U, D - 5 * U, D - U, 0, z0);
                Box(Face(r, bias - 1), W - 3 * U, W - U, D - 5 * U, D - U, 0, z0);
                FrontBoard(r, bias, U, W - U, z0, z1);
                RMat handle = HandleOn(r, bias);
                double face = D - U, tall = (z1 - z0 - 3 * U) / 3;
                for (int row = 0; row < 3; row++) SeamH(r, U, W - U, face, z0 + row * (tall + U) + tall);
                SeamV(r, W / 2 - U / 2, face, z0 + 2 * (tall + U), z0 + 3 * tall + 2 * U);
                double topZ = z0 + 2 * (tall + U);
                Rail(handle, 30, 44, face, topZ + tall / 2);
                Rail(handle, W - 44, W - 30, face, topZ + tall / 2);
                for (int row = 0; row < 2; row++)
                {
                    double a = z0 + row * (tall + U);
                    if (pulled && row == 1) Pulled(r, bias, 2 * U, W - 2 * U, a, a + tall, handle);
                    else
                    {
                        Rail(handle, 30, 44, face, a + tall / 2);
                        Rail(handle, W - 44, W - 30, face, a + tall / 2);
                    }
                }
                Box(Face(WoodR, WoodB), 0, W, 0, D, z1, 85);
                TopThings(85, b.Seed);
            }

            // two columns of drawers in a wooden case that stands on slim splayed legs
            void DresserOnLegs(bool pulled)
            {
                Ramp r = FrontR; int bias = FrontB;
                double z0 = 24, z1 = Rise;
                foreach (double u in new[] { 12.0, W - 12 })
                    foreach (double v in new[] { 8.0, D - 14 })
                    {
                        double lean = u < W / 2 ? -7 : 7;
                        b.Hull(WoodDeep, u + lean - 3, v - 3, 0, u + lean + 3, v - 3, 0, u + lean - 3, v + 3, 0, u + lean + 3, v + 3, 0,
                               u - 5, v - 5, z0, u + 5, v - 5, z0, u - 5, v + 5, z0, u + 5, v + 5, z0);
                    }
                LowBody(WoodR, WoodB, z0, z1);
                FrontBoard(WoodR, WoodB, U, W - U, z0, z1);
                // the drawers lie within a wooden rim
                double c0 = 2 * U, c1 = W - 2 * U, a0 = z0 + U, a1 = z1 - 3, tall = (a1 - a0 - U) / 2, face = D - U + 0.2;
                Box(Face(r, bias), c0, c1, D - 2 * U, face, a0, a1);
                SeamH(r, c0, c1, face, a0 + tall);
                SeamV(r, W / 2 - U / 2, face, a0, a1);
                RMat handle = HandleOn(r, bias);
                for (int row = 0; row < 2; row++)
                    for (int col = 0; col < 2; col++)
                    {
                        double u0 = col == 0 ? c0 : W / 2 + U / 2, u1 = col == 0 ? W / 2 - U / 2 : c1, a = a0 + row * (tall + U);
                        if (pulled && row == 1 && col == (east ? 0 : 1)) Pulled(r, bias, u0, u1, a, a + tall, handle);
                        else Rail(handle, (u0 + u1) / 2 - 9, (u0 + u1) / 2 + 9, face, a + tall / 2);
                    }
                Box(Face(WoodR, WoodB), 0, W, 0, D, z1, 85);
                TopThings(85, b.Seed + 1);
            }

            // three wide drawers with brass handles on bracket feet, a lace runner over the top
            void DresserClassic(bool pulled)
            {
                double z0 = 14, z1 = Rise;
                LowBody(WoodR, WoodB, z0, z1);
                foreach (double u in new[] { U, W - 4 * U })
                {
                    Box(WoodDeep, u, u + 3 * U, D - 5 * U, D - U, 0, z0);
                    Box(WoodDeep, u, u + 3 * U, 0, 3 * U, 0, z0);
                }
                Slab(WoodDeep, D - 3 * U, D - U, 4 * U, z0, W - 4 * U, z0, W - 4 * U, 6, W - 7 * U, 11, 7 * U, 11, 4 * U, 6);
                FrontBoard(WoodR, WoodB, U, W - U, z0, z1);
                RMat handle = RMat.Of(Ramp.Yellow, Lum(WoodR, 2 + WoodB) > 150 ? -1 : 1);
                double face = D - U, tall = (z1 - z0 - 3 * U) / 3;
                for (int row = 0; row < 3; row++) SeamH(WoodR, U, W - U, face, z0 + row * (tall + U) + tall);
                for (int row = 0; row < 3; row++)
                {
                    double a = z0 + row * (tall + U);
                    if (pulled && row == 1) { Pulled(WoodR, WoodB, 2 * U, W - 2 * U, a, a + tall, handle); continue; }
                    Rail(handle, 27, 39, face, a + tall / 2);
                    Rail(handle, W - 39, W - 27, face, a + tall / 2);
                }
                Box(Face(WoodR, WoodB), 0, W, 0, D, z1, 85);
                TopThings(85, b.Seed + 2);
            }

            // a tall door of wood beside three drawers with shadow grooves, on a dark recessed foot
            void DresserModern(bool pulled)
            {
                Ramp r = FrontR; int bias = FrontB;
                double z0 = 12, z1 = Rise;
                LowBody(r, bias, z0, z1);
                Box(RMat.Of(Ramp.Dark, 1), 3 * U, W - 3 * U, 0, D - 4 * U, 0, z0);
                FrontBoard(r, bias, U, W - U, z0, z1);
                double split = 45, face = D - U, tall = (z1 - z0 - 3 * U) / 3;
                Ramp door = r == Ramp.Wood ? b.Colors.Accent : WoodR;
                int doorB = door == Ramp.Wood ? WoodB : 0;
                Box(Face(door, doorB), U, split, D - 2 * U, face + 0.2, z0, z1 - 3);
                SeamV(r, split, face, z0, z1);
                RMat handle = HandleOn(door, doorB);
                Bar(handle, split - 8, face + 0.2, 34, 58);
                for (int row = 0; row < 3; row++) SeamH(r, split + U, W - U, face, z0 + row * (tall + U) + tall);
                for (int row = 0; row < 3; row++)
                {
                    double a = z0 + row * (tall + U);
                    if (pulled && row == 1) { Pulled(r, bias, split + U, W - 2 * U, a, a + tall, HandleOn(r, bias)); continue; }
                    Rail(HandleOn(r, bias), (split + W) / 2 - 11, (split + W) / 2 + 11, face, a + tall / 2 + 2);
                }
                Box(Face(WoodR, WoodB), 0, W, 0, D, z1, 85);
                TopThings(85, b.Seed + 3);
            }

            // ============================== shoe cabinet ==============================

            public void ShoeCabinet()
            {
                Contact(0, W, 0, D - 3);
                switch (b.Style)
                {
                    case 1: ShoeBench(); break;
                    case 2: ShoeDoors(); break;
                    case 3: ShoeBoxes(); break;
                    default: ShoeFlaps(); break;
                }
            }

            // a framed picture and a plant on top
            void HallTop(double top)
            {
                Frame(14, D / 2 + 4, top, b.Colors.Accent);
                PotPlant(W - 26, D / 2, top);
            }

            // two flaps that tip out, each with a long slot to pull by, on short legs
            void ShoeFlaps()
            {
                Ramp r = FrontR; int bias = FrontB;
                double z0 = 2 * U, z1 = 90 - U;
                foreach (double u in new[] { U, W - 3 * U }) { Box(WoodDeep, u, u + 2 * U, D - 4 * U, D - 2 * U, 0, z0); Box(WoodDeep, u, u + 2 * U, 0, 2 * U, 0, z0); }
                LowBody(WoodR, WoodB, z0, z1);
                FrontBoard(r, bias, U, W - U, z0, z1);
                double tall = (z1 - z0 - U) / 2;
                SeamH(r, U, W - U, D - U, z0 + tall);
                for (int k = 0; k < 2; k++)
                {
                    double c = z0 + k * (tall + U) + tall;
                    Rail(HandleOn(r, bias), W / 2 - 16, W / 2 + 16, D - U, c - 13);
                }
                Box(Wood, 0, W, 0, D, z1, 90);
                HallTop(90);
            }

            // a low open rack of shoes with a cushion to sit on
            void ShoeBench()
            {
                Box(RMat.Of(WoodR, WoodB - 1), 0, W, 0, U, 0, 46);
                Box(Wood, 0, U, 0, D - 2, 0, 46);
                Box(Wood, W - U, W, 0, D - 2, 0, 46);
                Box(Wood, U, W - U, 0, D - 2, 0, U);
                SideShoe(b.Seed % 2 == 0 ? Ramp.Red : Ramp.Blue, 13, U, D - 3, 23, 30);
                SideShoe(Ramp.White, 60, U, D - 3, 27, 19);
                Back(0, W, 0, 46, 0);
                Box(Wood, 0, W, 0, D, 46, 46 + U);
                // the cushion, with its piping and two buttons
                b.Hull(b.Fabric, 2, 2, 52, W - 2, 2, 52, 2, D - 1, 52, W - 2, D - 1, 52, 2, 2, 57, W - 2, 2, 57, 2, D - 1, 57, W - 2, D - 1, 57,
                       8, 8, 61, W - 8, 8, 61, 8, D - 8, 61, W - 8, D - 8, 61);
                b.Dot(Pal.C(b.Colors.Fabric, 0), W * 0.32, D / 2, 61.5);
                b.Dot(Pal.C(b.Colors.Fabric, 0), W * 0.68, D / 2, 61.5);
            }

            // two framed doors under one drawer
            void ShoeDoors()
            {
                double z0 = 14, z1 = 90 - U;
                Box(WoodDeep, 2 * U, W - 2 * U, 0, D - 3 * U, 0, z0);
                LowBody(WoodR, WoodB, z0, z1);
                FrontBoard(WoodR, WoodB, U, W - U, z0, z1);
                RMat handle = HandleOn(WoodR, WoodB);
                double face = D - U;
                SeamH(WoodR, U, W - U, face, 60);
                Rail(handle, W / 2 - 13, W / 2 + 13, face, 75);
                SeamV(WoodR, W / 2 - U / 2, face, z0, 60);
                for (int k = 0; k < 2; k++)
                {
                    double u0 = k == 0 ? U : W / 2 + U / 2, u1 = k == 0 ? W / 2 - U / 2 : W - U;
                    Raised(WoodR, WoodB, u0 + 7, u1 - 7, z0 + 8, 52, face);
                    Knob(handle, k == 0 ? u1 - 4 : u0 + 4, face + 1, 40);
                }
                Box(Wood, 0, W, 0, D, z1, 90);
                HallTop(90);
            }

            // four open boxes: shoes in three, a basket in the fourth
            void ShoeBoxes()
            {
                Ramp r = FrontR; int bias = FrontB;
                double top = 90 - U, mid = 41;
                Box(Face(r, bias - 1), 0, W, 0, U, 0, top);
                Box(Face(r, bias), 0, U, U, D - 1, 0, top);
                Box(Face(r, bias), W - U, W, U, D - 1, 0, top);
                Box(Face(r, bias), W / 2 - U / 2, W / 2 + U / 2, U, D - 1, 0, top);
                Box(Face(r, bias), U, W - U, U, D - 1, 0, U);
                Box(Face(r, bias), U, W - U, U, D - 1, mid, mid + U);
                SideShoe(Ramp.Dark, 15, U, D - 3, 25, 20);
                SideShoe(Ramp.Red, W / 2 + 11, U, D - 3, 25, 20);
                SideShoe(Ramp.Blue, b.Seed % 2 == 0 ? 15 : W / 2 + 11, mid + U, D - 3, 25, 18);
                double bu = b.Seed % 2 == 0 ? W / 2 + 8 : 11;
                Basket(b.Colors.Fabric, bu, bu + 40, U, D - 2, mid + U, mid + U + 24);
                Back(0, W, 0, top, 0);
                Box(Wood, 0, W, 0, D, top, 90);
                HallTop(90);
            }

            // ============================== coat stand ==============================

            public void CoatStand()
            {
                switch (b.Style)
                {
                    case 1: HallMirrorUnit(); break;
                    case 2: CoatTree(); break;
                    case 3: CoatRail(); break;
                    case 4: KidsBoard(); break;
                    default: HallPanel(); break;
                }
            }

            // a hook that stands out of a board
            void Hook(RMat m, double u, double v, double z)
            {
                Box(m, u - U / 2, u + U / 2, v, v + 10, z - 3, z + 2);
                Box(m, u - U / 2, u + U / 2, v + 6, v + 11, z - 3, z + 8);
            }

            void Satchel(Ramp r, double u, double v, double top)
            {
                // a strap to the hook and the bag with its flap and clasp
                Slab(RMat.Of(r, -1), v, v + 5, u - 2, top + 2, u + 2, top + 2, u + 11, top - 24, u + 6, top - 24);
                Slab(RMat.Of(r, -1), v, v + 5, u - 2, top + 2, u + 2, top + 2, u - 6, top - 24, u - 11, top - 24);
                Box(RMat.Of(r), u - 13, u + 13, v, v + 12, top - 48, top - 22);
                Box(RMat.Of(r, 1), u - 13, u + 13, v, v + 13, top - 33, top - 22);
                Knob(RMat.Of(Ramp.Yellow, 1), u, v + 8, top - 33);
            }

            void Umbrella(Ramp r, double u, double v, double z, double lean)
            {
                b.Hull(RMat.Of(r), u - 1.5, v - 1.5, z, u + 1.5, v - 1.5, z, u - 1.5, v + 1.5, z, u + 1.5, v + 1.5, z,
                       u + lean - 6, v - 4, z + 46, u + lean + 6, v - 4, z + 46, u + lean - 6, v + 4, z + 46, u + lean + 6, v + 4, z + 46,
                       u + lean * 1.25 - 1.5, v - 1.5, z + 62, u + lean * 1.25 + 1.5, v - 1.5, z + 62, u + lean * 1.25, v + 1.5, z + 62);
                double tu = u + lean * 1.3;
                Box(RMat.Of(Ramp.Wood, -1), tu - 2.5, tu + 2.5, v - 2.5, v + 2.5, z + 60, z + 74);
                Box(RMat.Of(Ramp.Wood, -1), tu - 2.5, tu + 9, v - 2.5, v + 2.5, z + 70, z + 75);
            }

            // a panel on the wall with hooks, a shelf with a hat above, a seat with shoes below
            void HallPanel()
            {
                Contact(0, W, 0, D - 4);
                // the panel with its two frames
                Box(Wood, 0, W, 0, U, 46, 180);
                Box(WoodDeep, 5, W - 5, 0, U + 0.6, 56, 138);
                Box(Wood, 11, W - 11, 0, U + 1.2, 62, 132);
                Box(WoodDeep, 0, W, 0, U + 2, 147, 159);                                  // the hook rail
                Box(Wood, 0, W, 0, 22, 172, 172 + U);                                      // the hat shelf
                foreach (double u in new[] { 6.0, W - 12 }) Slab(WoodDeep, U, 20, u, 172, u + U, 172, u + U, 163, u, 163);
                Hat(Ramp.Slate, 20, 12, 172 + U);
                Basket(b.Colors.Fabric, 44, 74, 2, 20, 172 + U, 195);
                Hook(RMat.Of(Ramp.Dark, 1), W - 10, U, 153);
                Coat(b.Colors.Fabric, 0, 19, U + 4, 150, 80, 16, b.Seed % 2 == 0);
                if (b.Seed % 3 != 2) Satchel(b.Colors.Accent, 52, U + 3, 150);
                else Coat(Ramp.Slate, 0, 52, U + 4, 150, 62, 14, false);
                // the seat: a box with two compartments of shoes and a cushion
                Box(WoodDeep, 0, W, 0, U, 0, 46);
                Box(Wood, 0, U, 0, D - 3, 0, 40);
                Box(Wood, W - U, W, 0, D - 3, 0, 40);
                Box(Wood, W / 2 - U / 2, W / 2 + U / 2, 0, D - 3, 0, 40);
                Box(Wood, 0, W, 0, D - 3, 3, 3 + U);
                SideShoe(Ramp.Dark, 11, 3 + U, D - 5, 22, 20);
                SideShoe(Ramp.Red, 47, 3 + U, D - 5, 22, 20);
                Box(Wood, 0, W, 0, D, 38, 38 + U);
                b.Hull(b.Accent, 3, U, 44, W - 3, U, 44, 3, D - 2, 44, W - 3, D - 2, 44, 3, U, 49, W - 3, U, 49, 3, D - 2, 49, W - 3, D - 2, 49, 8, U + 3, 53, W - 8, U + 3, 53, 8, D - 7, 53, W - 8, D - 7, 53);
                Back(0, W, 0, 180, 0);
            }

            // a hall unit with a mirror and a small cupboard under it, an umbrella stand on one side and a coat on the other
            void HallMirrorUnit()
            {
                Contact(0, W, 0, D - 4);
                Box(Wood, 0, W, 0, U, 0, 188);
                Box(WoodDeep, 0, W, 0, U + 3, 182, 188);
                Box(Wood, 0, W, 0, U + 5, 188, 192);
                // the mirror in its frame
                Box(WoodDeep, 6, 50, 0, U + 2, 74, 176);
                if (front) Glass(12, 44, 80, 170, U + 3);
                RMat brass = HandleOn(WoodR, WoodB);
                Hook(brass, W - 14, U, 152);
                Coat(b.Colors.Fabric, 0, W - 15, U + 3, 149, 84, 14, false);
                Hat(Ramp.Slate, W - 15, 13, 158);
                // the small cupboard with a drawer
                Box(Wood, 6, 50, 0, D - 12, 0, 62);
                Box(Gap(WoodR), 6, 50, D - 13, D - 11.6, 0, 6);
                SeamH(WoodR, 6, 50, D - 11.6, 38);
                Rail(brass, 20, 36, D - 12, 51);
                Field(WoodR, WoodB, 14, 42, 11, 32, D - 12);
                Knob(brass, 38, D - 11, 23);
                Box(Face(WoodR, WoodB - 1), 4, 52, 0, D - 7, 62, 62 + U);
                // the umbrella stand
                b.Post(RMat.Of(Ramp.Dark, 1), W - 15, D - 12, 0, 30, 10, 10);
                b.Post(RMat.Of(b.Colors.Metal), W - 15, D - 12, 28, 4, 11, 11);
                Umbrella(b.Colors.Accent, W - 16, D - 12, 16, 3);
                Back(0, W, 0, 188, 0);
            }

            // a wooden tree of pegs on four feet, with a coat, a hat and a scarf, an umbrella stand beside it
            void CoatTree()
            {
                double cu = 30, cv = D / 2;
                b.S.Shadow(cu * HomeScale.PxPerCm, cv * HomeScale.PxPerCm, 3.6, 3.6);
                RMat wood = WoodDeep;
                Slab(wood, cv - 3, cv + 3, cu - 24, 0, cu - 18, 0, cu, 20, cu, 27);
                Slab(wood, cv - 3, cv + 3, cu + 24, 0, cu + 18, 0, cu, 20, cu, 27);
                b.Hull(wood, cu - 3, cv - 18, 0, cu + 3, cv - 18, 0, cu - 3, cv - 12, 0, cu + 3, cv - 12, 0, cu - 3, cv, 20, cu + 3, cv, 20, cu - 3, cv, 27, cu + 3, cv, 27);
                b.Hull(wood, cu - 3, cv + 18, 0, cu + 3, cv + 18, 0, cu - 3, cv + 12, 0, cu + 3, cv + 12, 0, cu - 3, cv, 20, cu + 3, cv, 20, cu - 3, cv, 27, cu + 3, cv, 27);
                b.Post(Wood, cu, cv, 18, 158, 4.5, 4);
                b.Ball(Wood, cu, cv, 180, 6);
                // pegs that curve upwards
                foreach (double dir in new[] { -1.0, 1.0 })
                {
                    Slab(Wood, cv - 3, cv + 3, cu, 150, cu + dir * 17, 164, cu + dir * 17, 170, cu, 157);
                    b.Ball(Wood, cu + dir * 17, cv, 169, 4.5);
                    Box(Wood, cu - 3, cu + 3, cv + (dir < 0 ? -15 : 0), cv + (dir < 0 ? 0 : 15), 163, 168);
                    b.Ball(Wood, cu, cv + dir * 15, 169, 4.5);
                }
                Coat(b.Colors.Fabric, 0, cu - 6, cv + 5, 154, 88, 15, true);
                Hat(Ramp.Slate, cu + 17, cv, 169);
                // a scarf over the other peg
                Box(RMat.Of(b.Colors.Accent), cu + 8, cu + 17, cv + 4, cv + 9, 118, 164);
                Box(RMat.Of(Ramp.White), cu + 8, cu + 17, cv + 4, cv + 9.4, 128, 133);
                Box(RMat.Of(b.Colors.Accent, -1), cu + 8, cu + 11, cv + 4, cv + 9, 112, 118);
                Box(RMat.Of(b.Colors.Accent, -1), cu + 14, cu + 17, cv + 4, cv + 9, 112, 118);
                // the umbrella stand: a tall round pot with a band
                b.Post(RMat.Of(b.Colors.Accent, -1), 66, cv, 0, 36, 10, 11);
                b.Post(RMat.Of(b.Colors.Metal), 66, cv, 32, 5, 11.6, 11.6);
                Umbrella(b.Colors.Fabric, 64, cv - 2, 22, -4);
                Umbrella(Ramp.Dark, 68, cv + 2, 22, 5);
            }

            // a rail of black tube on two uprights, with a shelf for shoes under the clothes
            void CoatRail()
            {
                Contact(2, W - 2, 6, D - 6);
                RMat tube = RMat.Of(Ramp.Dark, 2);
                foreach (double u in new[] { 4.0, W - 4 - U })
                {
                    Box(tube, u, u + U, 4, D - 4, 0, U);
                    Box(tube, u, u + U, D / 2 - U / 2, D / 2 + U / 2, 0, 172);
                    b.Ball(RMat.Of(Ramp.Yellow), u + U / 2, D / 2, 175, 4.5);
                }
                Box(tube, 4, W - 4, D / 2 - U / 2, D / 2 + U / 2, 166, 166 + U);
                Box(Wood, 4, W - 4, 6, D - 6, 24, 24 + U);
                Ramp other = b.Colors.Accent == b.Colors.Fabric ? Ramp.Sand : b.Colors.Accent;
                Coat(b.Colors.Fabric, 0, 24, D / 2 - 6, 156, 92, 12, false);
                Coat(other, 0, 57, D / 2 - 6, 156, 62, 12, true);
                SideShoe(Ramp.Dark, 14, 24 + U, D - 8, 22, 19);
                SideShoe(Ramp.White, 46, 24 + U, D - 8, 22, 19);
            }

            // a children's board like a little house: a peg rail with a small coat and a school bag, boots under a seat
            void KidsBoard()
            {
                Contact(4, W - 4, 0, D - 12);
                Box(RMat.Of(Ramp.White), 4, W - 4, 0, U, 62, 128);
                Back(4, W - 4, 62, 128, 0);
                // a gable on top, like a little house
                Slab(RMat.Of(Ramp.Red, 0), 0, U + 1, 0, 128, W, 128, W / 2, 158);
                Box(RMat.Of(Ramp.Yellow), W / 2 - 7, W / 2 + 7, 0, U + 3, 134, 144);
                Box(Wood, 8, W - 8, U, U + 4, 108, 116);
                Coat(Ramp.Yellow, 0, 18, U + 3, 108, 52, 14, false);
                // a school bag with a pocket
                Box(RMat.Of(Ramp.Blue), 40, 64, U, U + 15, 64, 100);
                Box(RMat.Of(Ramp.Blue, 1), 44, 60, U, U + 18, 66, 80);
                Box(RMat.Of(Ramp.Blue, -1), 48, 56, U, U + 6, 100, 111);
                // a little bench box with boots
                Box(RMat.Of(Ramp.White), 4, 4 + U, 0, D - 12, 0, 32);
                Box(RMat.Of(Ramp.White), W - 4 - U, W - 4, 0, D - 12, 0, 32);
                Box(RMat.Of(Ramp.White, -1), 4, W - 4, 0, U, 0, 32);
                Box(RMat.Of(b.Colors.Accent), 4, W - 4, 0, D - 10, 32, 32 + U);
                foreach (double u in new[] { 12.0, 25.0 })
                {
                    Box(RMat.Of(Ramp.Green), u, u + 10, 8, 20, 0, 24);
                    Box(RMat.Of(Ramp.Green), u, u + 10, 8, 28, 0, 10);
                    Box(RMat.Of(Ramp.Yellow), u, u + 10, 8, 20.4, 20, 24);
                }
                Shoes(Ramp.Red, 40, 0, 8, D - 14);
            }

            // ============================== toy chest ==============================

            public void ToyChest()
            {
                switch (b.Style)
                {
                    case 1: ToyClothBox(); break;
                    case 2: ToyBasket(); break;
                    case 3: ToyCrate(); break;
                    default: ToyPaintedChest(); break;
                }
            }

            void Teddy(double u, double v, double z)
            {
                RMat fur = RMat.Of(Ramp.Orange, -1), pale = RMat.Of(Ramp.Cream, 1);
                b.Ball(fur, u, v, z, 12);
                b.Ball(fur, u, v + 1, z + 18, 12);
                b.Ball(fur, u - 10, v, z + 29, 5.5);
                b.Ball(fur, u + 10, v, z + 29, 5.5);
                b.Ball(pale, u, v + 10, z + 15, 6);
                Spot(Ink, u - 5, v + 12, z + 22);
                Spot(Ink, u + 5, v + 12, z + 22);
                Spot(Ink, u, v + 17, z + 16);
                b.Ball(fur, u - 12, v + 6, z + 4, 5);
                b.Ball(fur, u + 12, v + 6, z + 4, 5);
            }

            void PlayBall(Ramp r, double u, double v, double z)
            {
                b.Ball(RMat.Of(r), u, v, z, 11);
                b.Post(RMat.Of(Ramp.White), u, v, z - 2.5, 5, 11.3, 11.3);
            }

            void Block(Ramp r, double u, double v, double z)
            {
                Box(RMat.Of(r), u, u + 13, v, v + 13, z, z + 13);
                Box(RMat.Of(Ramp.White), u + 4, u + 9, v, v + 13.4, z + 4, z + 9);
            }

            // a painted wooden chest, its lid propped a little open on a toy
            void ToyPaintedChest()
            {
                Contact(0, W, 0, D - 3);
                Ramp r = b.Colors.Accent;
                if (r == Ramp.White || r == Ramp.Cream || r == Ramp.Dark || r == Ramp.Sand) r = b.Colors.Fabric;
                Ramp trim = r == Ramp.Yellow || r == Ramp.Orange ? Ramp.Blue : Ramp.Yellow;
                Box(Face(r, 0), 2, W - 2, 2, D - 4, 4, 38);
                foreach (double u in new[] { 2.0, W - 10 }) { Box(Face(r, -1), u, u + 8, D - 12, D - 4, 0, 4); Box(Face(r, -1), u, u + 8, 2, 10, 0, 4); }
                // corner strips and a round plate with a star-like flower on the front
                foreach (double u in new[] { 2.0, W - 2 - U }) Box(Face(trim, 0), u, u + U, 2, D - 3, 4, 38);
                Box(Face(trim, 0), 2, W - 2, 2, D - 3, 4, 4 + U);
                if (front)
                {
                    b.Rod(RMat.Of(Ramp.White), 'v', D - 8, 5, W / 2, 22, 12);
                    b.Rod(RMat.Of(trim, trim == Ramp.Yellow ? -1 : 0), 'v', D - 8, 6, W / 2, 22, 5);
                }
                else
                {
                    // hinges on the back
                    foreach (double u in new[] { 18.0, W - 26 }) { Box(RMat.Of(Ramp.Steel, -1), u, u + 8, 1, 4, 28, 40); }
                }
                Box(RMat.Of(Ramp.Dark, 1), 8, W - 8, 8, D - 10, 36, 38.6);              // the dark inside
                Teddy(22, D / 2 - 2, 38);
                PlayBall(Ramp.Red, W - 24, D / 2 + 2, 44);
                // the lid, hinged at the back, standing half open
                b.Hull(Face(r, 0), 0, 0, 38, W, 0, 38, 0, 5, 36, W, 5, 36, 0, 0, 76, W, 0, 76, 0, 9, 78, W, 9, 78);
                b.Hull(Face(trim, 0), 8, 5, 46, W - 8, 5, 46, 8, 10.5, 46, W - 8, 10.5, 46, 8, 6, 68, W - 8, 6, 68, 8, 11, 68, W - 8, 11, 68);
            }

            // a soft box of cloth with a white edge and two holes to hold it by, full of blocks
            void ToyClothBox()
            {
                Contact(2, W - 2, 2, D - 4);
                RMat cloth = b.Fabric, dark = b.FabricDark;
                b.Hull(cloth, 6, 5, 0, W - 6, 5, 0, 6, D - 7, 0, W - 6, D - 7, 0, 2, 1, 36, W - 2, 1, 36, 2, D - 3, 36, W - 2, D - 3, 36);
                Box(RMat.Of(Ramp.White), 2, W - 2, 1, D - 2, 36, 40);
                Box(dark, 7, W - 7, 6, D - 8, 38, 40.6);
                if (front)
                {
                    Box(RMat.Of(Ramp.White), W / 2 - 14, W / 2 + 14, D - 8, D - 3.6, 10, 26);
                    Box(b.Accent, W / 2 - 8, W / 2 + 8, D - 8, D - 3, 14, 22);
                }
                Box(RMat.Of(Ramp.Dark, 1), W - 8, W - 3.4, D / 2 - 9, D / 2 + 7, 25, 31);
                Box(RMat.Of(Ramp.Dark, 1), 3.4, 8, D / 2 - 9, D / 2 + 7, 25, 31);
                Block(Ramp.Red, 12, 14, 40);
                Block(Ramp.Blue, 28, 18, 40);
                Block(Ramp.Yellow, 19, 15, 53);
                Teddy(W - 24, D / 2 - 2, 42);
            }

            // a round-shouldered wicker basket: bands of two tones and a thick rim
            void ToyBasket()
            {
                Contact(4, W - 4, 4, D - 6);
                for (int k = 0; k < 6; k++)
                {
                    double z = k * 6.25, grow = k * 1.2, grow1 = grow + 1.2;
                    b.Hull(k == 0 ? RMat.Of(Ramp.Wood, -1) : RMat.Of(Ramp.Sand, k % 2 == 0 ? 0 : -1),
                           10 - grow, 9 - grow, z, W - 10 + grow, 9 - grow, z, 10 - grow, D - 11 + grow, z, W - 10 + grow, D - 11 + grow, z,
                           10 - grow1, 9 - grow1, z + 6.25, W - 10 + grow1, 9 - grow1, z + 6.25, 10 - grow1, D - 11 + grow1, z + 6.25, W - 10 + grow1, D - 11 + grow1, z + 6.25);
                }
                // uprights of the weave
                for (double u = 17; u < W - 14; u += 15.6) Box(RMat.Of(Ramp.Wood, 0), u, u + 3.5, D - 12, D - 5.4, 4, 33);
                Box(RMat.Of(Ramp.Wood, -1), 1, W - 1, 0, D - 2, 37, 42);
                Box(RMat.Of(Ramp.Dark, 1), 7, W - 7, 6, D - 8, 40, 42.6);
                PlayBall(Ramp.Blue, 20, D / 2, 48);
                Teddy(W / 2 + 4, D / 2 - 3, 45);
                // a toy rocket
                b.Post(RMat.Of(Ramp.White), W - 16, D / 2 + 4, 40, 20, 6, 6);
                b.Post(RMat.Of(Ramp.Red), W - 16, D / 2 + 4, 60, 12, 6, 0.5);
                Spot(Pal.C(Ramp.Blue, 2), W - 16, D / 2 + 10.5, 52);
            }

            // a crate of three boards on little wheels, with a cord to pull it by
            void ToyCrate()
            {
                Contact(4, W - 4, 4, D - 4);
                foreach (double u in new[] { 12.0, W - 12 })
                    foreach (double v in new[] { 6.0, D - 6 })
                    {
                        b.Rod(RMat.Of(Ramp.Dark, 1), 'v', v - 4, 8, u, 7, 7);
                        b.Rod(RMat.Of(Ramp.Yellow), 'v', v - 4, 8.6, u, 7, 2.6);
                    }
                Box(RMat.Of(Ramp.Dark, 2), 7, W - 7, 9, D - 9, 11, 38);                   // seen in the gaps between the boards
                RMat plank = Face(Ramp.Green, 0);
                for (int k = 0; k < 2; k++) Box(plank, 3, W - 3, 5, D - 5, 11 + k * 17, 11 + k * 17 + 10.5);
                foreach (double u in new[] { 3.0, W - 3 - U })
                    foreach (double v in new[] { 5.0, D - 5 - U }) Box(Face(Ramp.Sand, 0), u, u + U, v - 0.5, v + U + 0.5, 11, 44);
                Box(RMat.Of(Ramp.Dark, 1), 9, W - 9, 11, D - 11, 38, 39.4);
                PlayBall(Ramp.Blue, W - 24, D / 2, 44);
                Block(Ramp.Red, 14, 12, 39);
                Block(Ramp.White, 28, 16, 39);
                Block(Ramp.Yellow, 18, 14, 52);
                Teddy(46, D / 2 - 2, 38);
                // a hand hole in the upper board, front and back
                Box(RMat.Of(Ramp.Dark, 1), W / 2 - 10, W / 2 + 10, 4.4, D - 4.4, 30, 36);
            }

            // ============================== standing mirror ==============================

            public void StandingMirror()
            {
                switch (b.Style)
                {
                    case 1: MirrorLeaning(); break;
                    case 2: MirrorArched(); break;
                    case 3: MirrorSteel(); break;
                    default: MirrorOval(); break;
                }
            }

            // an oval glass that swings between two turned posts on splayed feet
            void MirrorOval()
            {
                Contact(2, W - 2, 6, D - 8);
                double cu = W / 2, cz = 100, v = D / 2;
                RMat wood = Wood;
                foreach (double u in new[] { 1.0, W - 1 - U })
                {
                    b.Hull(WoodDeep, u, 2, 0, u + U, 2, 0, u, 8, 0, u + U, 8, 0, u, v - 3, 14, u + U, v - 3, 14, u, v + 3, 14, u + U, v + 3, 14);
                    b.Hull(WoodDeep, u, D - 2, 0, u + U, D - 2, 0, u, D - 8, 0, u + U, D - 8, 0, u, v - 3, 14, u + U, v - 3, 14, u, v + 3, 14, u + U, v + 3, 14);
                    Box(wood, u, u + U, v - 3, v + 3, 12, 118);
                    b.Ball(wood, u + U / 2, v, 121, 5);
                }
                Box(wood, U, W - U, v - 3, v + 3, 17, 23);                                 // the stretcher between the feet
                Oval(wood, v - 4, v + 2, cu, cz, W / 2 - 6, 66);
                Oval(RMat.Fix(0xB9D2E0), v - 3, v + 3, cu, cz, W / 2 - 11, 60);
                if (front) Glints(cu - 16, cu + 16, 56, 150, v + 3.2);
                else
                {
                    Oval(WoodDeep, v - 4.4, v, cu, cz, W / 2 - 11, 60);
                    Box(wood, cu - 3, cu + 3, v - 5, v, 46, 154);
                }
                RMat brass = RMat.Of(Ramp.Yellow);
                Box(brass, U, 9, v - 3, v + 4, cz - 4, cz + 4);
                Box(brass, W - 9, W - U, v - 3, v + 4, cz - 4, cz + 4);
            }

            // a long framed glass leaning back against the wall
            void MirrorLeaning()
            {
                Contact(4, W - 4, 2, D - 6);
                double foot = D - 8, head = 4, top = 168;
                RMat wood = Face(WoodR, WoodB);
                // the frame and the board of it, tipped back
                b.Hull(wood, 2, foot - 5, 0, W - 2, foot - 5, 0, 2, foot, 0, W - 2, foot, 0, 2, head - 4, top, W - 2, head - 4, top, 2, head + 1, top, W - 2, head + 1, top);
                Func<double, double> at = delegate(double z) { return foot + (head + 1 - foot) * z / top; };
                // a slice of the leaning board: from depth a to b measured from its front face
                Action<RMat, double, double, double, double, double, double> slice = delegate(RMat m, double u0, double u1, double z0, double z1, double a, double c)
                {
                    b.Hull(m, u0, at(z0) + a, z0, u1, at(z0) + a, z0, u0, at(z0) + c, z0, u1, at(z0) + c, z0,
                              u0, at(z1) + a, z1, u1, at(z1) + a, z1, u0, at(z1) + c, z1, u1, at(z1) + c, z1);
                };
                if (front)
                {
                    slice(RMat.Fix(0xB9D2E0), 11, W - 11, 11, 157, -3, 1);
                    slice(RMat.Fix(0x8FA6B4), 11, W - 11, 11, 45, -3, 1.3);
                    double rise = east ? 0.55 : 1.5;
                    double u = 16, z = 86;
                    for (; u < 42 && z < 150; u += U, z += U * rise) b.Dot(Glint, u, at(z) + 1.4, z);
                    u = 30; z = 70;
                    for (int k = 0; k < 3; k++, u += U, z += U * rise) b.Dot(Pal.C(Ramp.White, 2), u, at(z) + 1.4, z);
                }
                else
                {
                    // one plain board with two battens across it
                    slice(RMat.Of(Ramp.Cream, -1), 9, W - 9, 8, 160, -6, -4);
                    slice(RMat.Of(Ramp.Wood, 0), 9, W - 9, 44, 50, -6.6, -4);
                    slice(RMat.Of(Ramp.Wood, 0), 9, W - 9, 118, 124, -6.6, -4);
                }
                Box(WoodDeep, 2, 10, foot - 2, foot + 3, 0, 5);
                Box(WoodDeep, W - 10, W - 2, foot - 2, foot + 3, 0, 5);
            }

            // a tall glass with a round head in a painted frame on two block feet
            void MirrorArched()
            {
                Contact(4, W - 4, 4, D - 8);
                Ramp r = FrontR == Ramp.Wood ? Ramp.Yellow : FrontR;
                if (r == Ramp.White || r == Ramp.Cream) r = b.Colors.Accent == Ramp.White || b.Colors.Accent == Ramp.Cream ? Ramp.Terra : b.Colors.Accent;
                RMat frame = Face(r, 0);
                double cu = W / 2, v = D / 2, spring = 138, big = W / 2 - 4, small = W / 2 - 10;
                Func<double, double[]> arch = delegate(double radius)
                {
                    List<double> p = new List<double> { cu - radius, spring };
                    for (int k = 0; k <= 8; k++) { double a = Math.PI - k * Math.PI / 8; p.Add(cu + radius * Math.Cos(a)); p.Add(spring + radius * Math.Sin(a) * 1.15); }
                    return p.ToArray();
                };
                Box(frame, 4, W - 4, v - 3, v + 3, 12, spring);
                Slab(frame, v - 3, v + 3, arch(big));
                if (front)
                {
                    RMat glass = RMat.Fix(0xB9D2E0);
                    Box(glass, 10, W - 10, v - 2, v + 4, 18, spring);
                    Slab(glass, v - 2, v + 4, arch(small));
                    Box(RMat.Fix(0x8FA6B4), 10, W - 10, v - 2, v + 4.4, 18, 48);
                    Glints(10, W - 10, 40, 164, v + 4.4);
                }
                else
                {
                    Back(4, W - 4, 12, spring, v - 3.4);
                }
                foreach (double u in new[] { 4.0, W - 14 })
                {
                    Box(WoodDeep, u, u + 10, 4, D - 4, 0, 7);
                    Box(WoodDeep, u + 2, u + 8, v - 5, v + 5, 7, 16);
                }
            }

            // a plain glass with a bright edge on a flat steel foot
            void MirrorSteel()
            {
                double cu = W / 2, v = D / 2;
                b.S.Shadow(cu * HomeScale.PxPerCm, v * HomeScale.PxPerCm, 4.2, 2.6);
                RMat steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Steel, -1);
                Box(dark, 6, W - 6, 4, D - 4, 0, 5);
                Box(dark, cu - 4, cu + 4, v - 6, v, 5, 36);
                Box(steel, 7, W - 7, v - 3, v + 3, 24, 170);
                if (front)
                {
                    Glass(12, W - 12, 29, 165, v + 4);
                    // the two pins on which it can be tipped
                    Box(RMat.Of(Ramp.Dark, 1), 5, 11, v - 3, v + 5, 94, 101);
                    Box(RMat.Of(Ramp.Dark, 1), W - 11, W - 5, v - 3, v + 5, 94, 101);
                }
                else
                {
                    Box(RMat.Of(Ramp.Stone), 12, W - 12, v - 4, v, 29, 165);
                    Box(dark, cu - 4, cu + 4, v - 6, v, 36, 120);
                    b.Dot(Ink, cu, v - 6, 112); b.Dot(Ink, cu, v - 6, 48);
                }
            }
        }
    }
}
