// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    // The back office behind the tellers: filing cabinets, shelves of binders, a glass cabinet, the copier, archive boxes, desks heaped with papers.
    static partial class WorldArt
    {
        static readonly Ramp[] Binders = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow, Ramp.Orange, Ramp.Slate, Ramp.White };

        /// <summary>A stack of paper: thin sheets laid a little askew, from the height z up.</summary>
        static void PaperStack(RayScene s, double u, double q, double z, int sheets, int salt)
        {
            for (int k = 0; k < sheets; k++)
            {
                double du = (City.Hash(salt, k, 31) % 3 - 1) * 0.5, dq = (City.Hash(salt, k, 32) % 3 - 1) * 0.5;
                RMat m = City.Hash(salt, k, 33) % 5 == 0 ? RMat.Of(Binders[City.Hash(salt, k, 34) % 5]) : RMat.Of(k % 2 == 0 ? Ramp.White : Ramp.Cream, k % 2 == 0 ? 0 : 1);
                m.NoOutline = k > 0;
                s.Box(m, u + du, u + du + 7, q + dq, q + dq + 5.5, z + k * 0.9, z + (k + 1) * 0.9);
            }
        }

        /// <summary>
        /// One piece of the back office. A cabinet shows its front on its long side: towards +j when it stands along the wall at j = 0, towards +i along the wall at i = 0.
        /// </summary>
        static Sprite MakeBackOffice(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            bool frontV = w >= v;
            double len = frontV ? w : v, deep = frontV ? v : w;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1), dark = RMat.Of(Ramp.Dark, 1),
                 white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow), cream = RMat.Of(Ramp.Cream, 1), card = RMat.Of(Ramp.Sand), cardDark = RMat.Of(Ramp.Sand, -1);
            // a box given along the front (a0..a1), from the back of the piece towards its front (d0..d1)
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (frontV) s.Box(m, a0, a1, d0, d1, z0, z1); else s.Box(m, d0, d1, a0, a1, z0, z1);
            };
            if (frontV) s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1); else s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
            switch (t.Kind)
            {
                case BankThing.SteelFiles:
                    {
                        RMat body = t.Seed == 1 ? RMat.Of(Ramp.Cream, -1) : (t.Seed == 3 ? RMat.Of(Ramp.Slate) : shade), face = t.Seed == 1 ? cream : (t.Seed == 3 ? RMat.Of(Ramp.Slate, 1) : steel);
                        box(body, 0, len, 0, deep - 0.8, 0, h);
                        int columns = Math.Max(1, (int)(len / 11)), rows = Math.Max(2, (int)(h / 6.5));
                        double cw = len / columns, rh = (h - 2) / rows;
                        for (int c = 0; c < columns; c++)
                            for (int r = 0; r < rows; r++)
                            {
                                bool open = c == (t.Seed % columns) && r == rows - 2;
                                double out_ = open ? 3.5 : 0;
                                box(face, c * cw + 0.7, (c + 1) * cw - 0.7, deep - 0.8, deep + out_, 1.4 + r * rh, 1.4 + r * rh + rh - 1.2);
                                box(dark, c * cw + cw / 2 - 2.2, c * cw + cw / 2 + 2.2, deep + out_, deep + out_ + 0.5, 1.4 + r * rh + rh * 0.5, 1.4 + r * rh + rh * 0.5 + 0.9);
                                box(white, c * cw + cw / 2 - 1.6, c * cw + cw / 2 + 1.6, deep + out_, deep + out_ + 0.3, 1.4 + r * rh + 1, 1.4 + r * rh + 2.4);
                                if (open) for (double a = c * cw + 2; a < (c + 1) * cw - 2.5; a += 1.8) box(RMat.Of(Binders[(int)a % 5]), a, a + 1.1, deep - 0.4, deep + out_ - 0.6, 1.4 + r * rh + rh - 1.2, 1.4 + r * rh + rh + 0.8);
                            }
                        if (t.Seed == 2) PaperStack(s, frontV ? len * 0.2 : 1, frontV ? 2 : len * 0.2, h, 5, 40);
                        else if (t.Seed != 1) { box(card, len * 0.15, len * 0.75, 1.5, deep - 3, h, h + 5); box(white, len * 0.3, len * 0.55, deep - 3, deep - 2.6, h + 1.5, h + 3.5); }
                        break;
                    }
                case BankThing.Sideboard:
                    {
                        box(woodDark, 0, len, 0, deep - 0.6, 1.5, h - 1.5);
                        box(wood, -0.6, len + 0.6, -0.4, deep + 0.6, h - 1.5, h);
                        foreach (double a in new[] { 0.8, len - 2.4 }) box(dark, a, a + 1.6, deep - 3, deep - 1.4, 0, 1.5);
                        int doors = Math.Max(2, (int)(len / 13));
                        double dw = len / doors;
                        for (int k = 0; k < doors; k++)
                        {
                            box(wood, k * dw + 0.8, (k + 1) * dw - 0.8, deep - 0.6, deep, 3, h - 3);
                            double knob = k % 2 == 0 ? (k + 1) * dw - 3 : k * dw + 2;
                            box(gold, knob, knob + 1, deep, deep + 0.5, h / 2 - 0.5, h / 2 + 0.8);
                        }
                        box(white, len * 0.62, len * 0.92, 1.5, deep - 2.5, h, h + 5); box(dark, len * 0.66, len * 0.88, deep - 2.5, deep - 2, h + 1, h + 2.4);       // a printer
                        box(cream, len * 0.68, len * 0.86, 2, 5, h + 5, h + 7.5);
                        PaperStack(s, frontV ? 3 : 2, frontV ? 3 : 3, h, 4, 11);
                        PaperStack(s, frontV ? len * 0.32 : 2, frontV ? 3 : len * 0.32, h, 7, 12);
                        break;
                    }
                case BankThing.BinderShelf:
                    {
                        box(woodDark, 0, len, 0, 1.5, 0, h); box(wood, 0, 1.4, 1.5, deep, 0, h); box(wood, len - 1.4, len, 1.5, deep, 0, h);
                        int boards = Math.Max(2, (int)(h / 9));
                        double gap = (h - 1.2) / boards;
                        for (int r = 0; r <= boards; r++) box(wood, 1.4, len - 1.4, 1.5, deep, r * gap, r * gap + 1.2);
                        for (int r = 0; r < boards; r++)
                        {
                            double a = 2.0;
                            int n = 0;
                            while (a < len - 4)
                            {
                                int roll = City.Hash(t.Seed * 17 + r, n, 53);
                                double thick = 1.6 + roll % 3 * 0.6, high = gap - 2.6 - roll % 4 * 0.6;
                                if (roll % 11 == 0) { PaperStack(s, frontV ? a : 2.5, frontV ? 2.5 : a, r * gap + 1.2, 3, r * 7 + n); a += 8; n++; continue; }
                                RMat b = RMat.Of(Binders[(roll / 7) % Binders.Length], roll % 2 - 1);
                                box(b, a, a + thick, 3, deep - 0.7, r * gap + 1.2, r * gap + 1.2 + high);
                                if (thick > 2) box(white, a + 0.5, a + thick - 0.5, deep - 0.7, deep - 0.4, r * gap + 3, r * gap + 4.6);
                                a += thick + (roll % 9 == 0 ? 1.6 : 0.25); n++;
                            }
                        }
                        break;
                    }
                case BankThing.GlassCabinet:
                    {
                        box(woodDark, 0, len, 0, 1.4, 0, h); box(wood, 0, 1.6, 1.4, deep, 0, h); box(wood, len - 1.6, len, 1.4, deep, 0, h);
                        box(wood, -0.5, len + 0.5, -0.3, deep + 0.5, h - 2, h); box(woodDark, 1.6, len - 1.6, 1.4, deep, 0, 10);
                        box(wood, len / 2 - 0.5, len / 2 + 0.5, deep - 0.2, deep + 0.4, 1, 10); box(gold, len / 2 - 2.4, len / 2 - 1.4, deep, deep + 0.5, 5, 6.4); box(gold, len / 2 + 1.4, len / 2 + 2.4, deep, deep + 0.5, 5, 6.4);
                        for (double z = 10; z < h - 6; z += 8)
                        {
                            box(wood, 1.6, len - 1.6, 1.4, deep - 1, z, z + 1);
                            for (double a = 3; a < len - 5; a += 4.4) box(RMat.Of(Binders[City.Hash((int)a, (int)z, 57) % 5]), a, a + 3.2, 2.5, deep - 2.5, z + 1, z + 5 + City.Hash((int)a, (int)z, 58) % 3);
                        }
                        foreach (double a in new[] { 1.6, len / 2 - 0.5, len - 2.6 }) box(wood, a, a + 1, deep - 0.5, deep + 0.1, 10, h - 2);                     // the frames of the glass doors
                        box(wood, 1.6, len - 1.6, deep - 0.5, deep + 0.1, 17.6, 18.4);
                        break;
                    }
                case BankThing.Copier:
                    {
                        box(RMat.Of(Ramp.Concrete, 1), 0, len, 0.5, deep - 0.5, 0, h - 5);
                        foreach (double z in new[] { 2.0, 5.5 }) { box(white, 1.5, len - 6, deep - 0.5, deep, z, z + 2.8); box(dark, len / 2 - 4, len / 2 - 1, deep, deep + 0.3, z + 1, z + 1.8); }
                        box(white, -0.4, len + 0.4, 0, deep, h - 5, h - 2); box(dark, 1.5, len - 7, 1.5, deep - 2.5, h - 2, h - 0.8);
                        box(shade, len - 6.5, len - 0.5, deep - 4.5, deep - 0.5, h - 2, h - 0.6);
                        box(RMat.Lamp(0x7FE8A0), len - 5.5, len - 4, deep - 2, deep - 0.4, h - 0.6, h + 0.1);
                        box(white, 1.8, len - 9, 2, deep - 5, h - 0.8, h + 0.6);                                          // a sheet left on the glass
                        box(white, len - 2, len + 3.5, 2, deep - 3, 8, 9); box(cream, len - 1, len + 3, 2.5, deep - 3.5, 9, 11);      // the tray with what has come out
                        break;
                    }
                case BankThing.ArchiveBoxes:
                    {
                        int stacks = Math.Max(1, (int)(len / 10.5));
                        double sw = len / stacks;
                        for (int c = 0; c < stacks; c++)
                        {
                            int high = Math.Max(1, (int)(h / 7.5) - City.Hash(t.Seed, c, 61) % 2);
                            for (int k = 0; k < high; k++)
                            {
                                double jit = (City.Hash(t.Seed + c, k, 62) % 3 - 1) * 0.8, a0 = c * sw + 0.6 + jit, a1 = (c + 1) * sw - 0.6 + jit;
                                box(k % 2 == 0 ? card : cardDark, a0, a1, 1, deep - 1, k * 7, k * 7 + 5.8);
                                box(card, a0 - 0.4, a1 + 0.4, 0.6, deep - 0.6, k * 7 + 5.8, k * 7 + 7);
                                box(white, a0 + 2, a1 - 2, deep - 1, deep - 0.7, k * 7 + 1.5, k * 7 + 4);
                            }
                            if (c == 0) PaperStack(s, frontV ? c * sw + 1.5 : 2, frontV ? 2 : c * sw + 1.5, high * 7, 3, 70 + t.Seed);
                        }
                        break;
                    }
                case BankThing.PaperDesk:
                    {
                        foreach (double u in new[] { 1.0, w - 3.0 }) s.Box(woodDark, u, u + 2, 1.5, v - 1.5, 0, 8);
                        s.Box(woodDark, 3, w - 3, 2, 3, 3, 8);
                        s.Box(woodDark, w - 15, w - 3, v - 8, v - 1.5, 3.5, 8); s.Box(gold, w - 10.5, w - 7.5, v - 1.5, v - 1, 5.5, 6.5);          // a drawer
                        s.Box(wood, -0.5, w + 0.5, 0, v, 8, 10);
                        if (t.Seed == 0)
                        {
                            PaperStack(s, 2, 2, 10, 9, 1); PaperStack(s, 10.5, 3, 10, 5, 2); PaperStack(s, 3, 10, 10, 3, 3);
                            PaperStack(s, w - 11, 3, 10, 11, 4); PaperStack(s, 19, 9.5, 10, 2, 5);
                            s.Box(dark, 18, 28, 1.5, 3, 11.4, 18); s.Box(steel, 22, 24, 1.8, 2.8, 10, 11.6);                                       // a screen behind the heaps
                            s.Frustum(RMat.Of(Ramp.Red), 'z', 31, 12, 10, 3.2, 1.6, 1.8, 8);                                                      // a mug
                        }
                        else
                        {
                            PaperStack(s, 2, 3, 10, 12, 6); PaperStack(s, 11, 2, 10, 7, 7); PaperStack(s, 20, 3.5, 10, 4, 8);
                            PaperStack(s, w - 12, 9.5, 10, 6, 9); PaperStack(s, 12, 10, 10, 2, 10);
                            s.Box(gold, w - 6.6, w - 5.4, 3.4, 4.6, 10, 15.5); s.Frustum(RMat.Of(Ramp.Green), 'z', w - 6, 4, 15.4, 3, 3.8, 1.8, 8);      // a lamp
                            foreach (int k in new[] { 0, 1, 2 }) s.Box(RMat.Of(Binders[k + 1]), 25, 33, 10, 16, 10 + k * 1.6, 11.4 + k * 1.6);       // folders
                        }
                        break;
                    }
                case BankThing.PaperPile:
                    {
                        int sheets = (int)h - 2;
                        PaperStack(s, 0.5, 1.5, 0, sheets, 20 + t.Seed);
                        if (t.Seed != 2) PaperStack(s, 3, 4.5, 0, sheets / 2, 27 + t.Seed);
                        s.Box(RMat.Of(Ramp.Wood, 1), 3.5, 4.5, 1, 7.2, 0, sheets * 0.9 + 0.3);                          // the string round the bundle
                        break;
                    }
            }
            return s.Render(true);
        }
    }
}
