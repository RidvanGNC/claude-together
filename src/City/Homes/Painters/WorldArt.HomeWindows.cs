// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Windows: their frames and sills, curtains, what is seen through them and the daylight they let in. WallThing.Seed 0 is a window, 1 a door to a balcony.
    // A window is painted into a small canvas that lies in its wall (columns along the wall, rows of height), so every line of it follows the slope of the wall
    // by itself. The joinery, the balcony door and the sill are here; the view is in WorldArt.HomeWindows.View.cs, curtains and blinds in
    // WorldArt.HomeWindows.Curtains.cs.
    static partial class WorldArt
    {
        const int WinDeep = 3;                      // how far the glass stands back in the wall (pixels)

        // the joineries of windows
        const int WinTwo = 0, WinTransom = 1, WinFixedSide = 2, WinSliding = 3, WinPanes = 4, WinSash = 5, WinArched = 6, WinTriple = 7, WinFrosted = 8, WinSteel = 9;
        // the doors to a balcony
        const int BalSide = 0, BalFrench = 1, BalSliding = 2, BalTransom = 3;

        /// <summary>How one window looks: its joinery, colours, what hangs before it, what stands on the sill and from how high one looks out.</summary>
        sealed class WinLook
        {
            public int Type, Door;                  // joinery of a window; of a balcony door
            public Ramp Frame = Ramp.White;         // the joinery
            public Ramp Casing = Ramp.White;        // the architrave on the wall
            public Ramp Sill = Ramp.White;
            public Ramp Cloth = Ramp.Blue, Trim = Ramp.Yellow;
            public int Curtain;                     // CurNone .. CurStrips
            public bool Floor = true;               // drapes down to the floor (else to under the sill)
            public bool Sheer;                      // a net curtain behind the drapes
            public int Pot;                         // what stands on the sill: 0 nothing
            public int Rail;                        // the railing of the balcony
            public int Level;                       // 0 ground floor, 1 a few floors up, 2 high up, 3 a garden
            public bool ClosesAtNight;
            public int CloseHour = 22;
            public int Seed;
        }

        // looks forced onto windows by the preview room (tools/dev/homekit.ps1 -What windows:0)
        static readonly Dictionary<WallThing, WinLook> winForced = new Dictionary<WallThing, WinLook>();

        /// <summary>A picture that lies in a far wall: c counts the columns from the left end of the window as seen, z the pixels above the floor.</summary>
        sealed class WinCanvas
        {
            public const int C0 = -14, Z0 = -8, High = 64;
            public readonly int Wide, N;
            readonly int[] px;                      // ARGB, 0 where nothing is

            public WinCanvas(int n) { N = n; Wide = n - C0 * 2; px = new int[Wide * High]; }

            bool In(int c, int z) { return c >= C0 && c < C0 + Wide && z >= Z0 && z < Z0 + High; }
            int At(int c, int z) { return (z - Z0) * Wide + (c - C0); }

            public int Get(int c, int z) { return In(c, z) ? px[At(c, z)] : 0; }
            public void Set(int c, int z, int rgb) { if (In(c, z)) px[At(c, z)] = unchecked((int)0xFF000000) | rgb; }
            /// <summary>Leaves the pixel empty, so the wall shows.</summary>
            public void Clear(int c, int z) { if (In(c, z)) px[At(c, z)] = 0; }

            /// <summary>From c0 to c1 and from z0 to z1, the upper ends left out.</summary>
            public void Fill(int c0, int c1, int z0, int z1, int rgb)
            {
                for (int z = z0; z < z1; z++) for (int c = c0; c < c1; c++) Set(c, z, rgb);
            }

            public void Across(int c0, int c1, int z, int rgb) { Fill(c0, c1, z, z + 1, rgb); }
            public void Up(int c, int z0, int z1, int rgb) { Fill(c, c + 1, z0, z1, rgb); }

            public void Box(int c0, int c1, int z0, int z1, int rgb) { Across(c0, c1, z0, rgb); Across(c0, c1, z1 - 1, rgb); Up(c0, z0, z1, rgb); Up(c1 - 1, z0, z1, rgb); }

            /// <summary>Lays a colour over what is there, so much of it (0 to 1); on nothing it stays see-through.</summary>
            public void Veil(int c, int z, int rgb, double t)
            {
                if (!In(c, z)) return;
                int k = At(c, z), old = px[k];
                if (old == 0) { px[k] = ((int)Math.Round(t * 255) << 24) | rgb; return; }
                int a = (old >> 24) & 255;
                if (a == 255) { px[k] = unchecked((int)0xFF000000) | Outdoor.Mix(old & 0xFFFFFF, rgb, t); return; }
                double under = a / 255.0 * (1 - t), all = t + under;
                px[k] = ((int)Math.Round(all * 255) << 24) | Outdoor.Mix(old & 0xFFFFFF, rgb, t / all);
            }

            public int[] Copy() { return (int[])px.Clone(); }

            /// <summary>Lays a faint edge round everything drawn since the copy was taken.</summary>
            public void OutlineSince(int[] before, int rgb, double t)
            {
                bool[] drawn = new bool[px.Length];
                for (int k = 0; k < px.Length; k++) drawn[k] = px[k] != before[k];
                for (int z = Z0 + 1; z < Z0 + High - 1; z++)
                    for (int c = C0 + 1; c < C0 + Wide - 1; c++)
                    {
                        int k = At(c, z);
                        if (!drawn[k] && (drawn[k - 1] || drawn[k + 1] || drawn[k - Wide] || drawn[k + Wide])) Veil(c, z, rgb, t);
                    }
            }

            public static int Half(int c) { return c >= 0 ? c / 2 : -((1 - c) / 2); }

            public Sprite ToSprite(bool north)
            {
                int left = C0, top = int.MaxValue, bottom = int.MinValue;
                for (int c = C0; c < C0 + Wide; c++)
                {
                    int s = north ? Half(c) : -Half(c);
                    top = Math.Min(top, s - 1 - (Z0 + High - 1)); bottom = Math.Max(bottom, s - 1 - Z0 + 1);
                }
                Sprite sprite = new Sprite();
                sprite.Bmp = new Bitmap(Wide, bottom - top, PixelFormat.Format32bppPArgb);
                sprite.Ax = -left; sprite.Ay = -top;
                using (Graphics g = Graphics.FromImage(sprite.Bmp))
                using (Px p = new Px(g))
                    for (int c = C0; c < C0 + Wide; c++)
                    {
                        int shift = north ? Half(c) : -Half(c), z = Z0;
                        while (z < Z0 + High)
                        {
                            int v = px[At(c, z)], end = z + 1;
                            while (end < Z0 + High && px[At(c, end)] == v) end++;
                            if (v != 0) p.RA(c - left, shift - end - top, 1, end - z, v & 0xFFFFFF, (v >> 24) & 255);
                            z = end;
                        }
                    }
                return sprite;
            }
        }

        /// <summary>Where a window lies in the canvas: its width, height and the part of it where the glass is seen.</summary>
        struct WinFrame
        {
            public bool North, Balcony;
            public int N, Z0, Z1;                   // the opening in the wall
            public int G0, G1, B0, B1;              // the glass: columns G0..G1, heights B0..B1 (upper ends left out)
            public int MarginL, MarginR;            // free wall beside the opening for curtains
        }

        static WinFrame FrameOf(Interior r, WallThing w)
        {
            WinFrame m = new WinFrame();
            m.North = w.North; m.Balcony = w.Seed == 1;
            m.N = Math.Max(12, (int)Math.Round((w.B - w.A) * Iso.HW));
            m.Z0 = (int)Math.Round(w.Z0); m.Z1 = (int)Math.Round(w.Z1);
            // the glass stands back: on the north wall the left jamb and the sill are seen, on the west wall the right jamb and the sill
            m.G0 = w.North ? WinDeep : 0; m.G1 = w.North ? m.N : m.N - WinDeep;
            m.B0 = m.Balcony ? 2 : m.Z0 + WinDeep; m.B1 = m.Z1;
            // how much free wall there is on both sides: not past the corner and not over what hangs there
            double lo = w.A, hi = (w.North ? r.W : r.D) - w.B;
            foreach (WallThing o in r.Walls)
            {
                if (o == w || o.North != w.North || o.Kind == HomeThing.Radiator) continue;
                if (o.B <= w.A + 1e-6) lo = Math.Min(lo, (w.A - o.B) / (o.Kind == HomeThing.Window ? 2 : 1));
                if (o.A >= w.B - 1e-6) hi = Math.Min(hi, (o.A - w.B) / (o.Kind == HomeThing.Window ? 2 : 1));
            }
            int atLow = Math.Max(0, Math.Min(8, (int)Math.Floor(lo * Iso.HW))), atHigh = Math.Max(0, Math.Min(8, (int)Math.Floor(hi * Iso.HW)));
            m.MarginL = w.North ? atLow : atHigh; m.MarginR = w.North ? atHigh : atLow;
            return m;
        }

        // ---------- which window is which ----------

        static HomeRoom RoomOfWindow(Interior r, WallThing w)
        {
            HomeLayout lay = r.Data as HomeLayout;
            if (lay == null) return null;
            double mid = (w.A + w.B) / 2;
            foreach (HomeRoom h in lay.Rooms)
                if (w.North ? h.J0 < 0.05 && mid > h.I0 && mid < h.I1 : h.I0 < 0.05 && mid > h.J0 && mid < h.J1) return h;
            return null;
        }

        static int FloorOfFlat(HomeLayout lay)
        {
            if (lay == null || lay.Entrance) return 0;
            ApartmentDesign d = Apartments.Get(lay.Design);
            foreach (PlanRoom room in d.Plan.Rooms) if (room.Unit == lay.Unit) return room.Floor;
            return 0;
        }

        // the joineries a design uses (its flats differ within them), so that blocks differ from one another
        static readonly int[][] WinFamilies =
        {
            new[] { WinTwo, WinTransom, WinTriple },           // plaster block
            new[] { WinPanes, WinSash, WinArched },            // brick terrace
            new[] { WinSliding, WinTriple, WinTwo },           // tower
            new[] { WinFixedSide, WinTransom, WinSliding },    // garden residence
            new[] { WinSliding, WinFixedSide, WinTriple },     // modern villa
            new[] { WinArched, WinPanes, WinFixedSide },       // classic villa
            new[] { WinPanes, WinTwo, WinArched },             // white villa
            new[] { WinSash, WinTwo, WinTransom }
        };

        static WinLook LookOfWindow(Interior r, WallThing w)
        {
            WinLook k;
            if (winForced.TryGetValue(w, out k)) return k;
            k = new WinLook();
            HomeLayout lay = r.Data as HomeLayout;
            HomeRoom room = RoomOfWindow(r, w);
            k.Seed = City.Hash((int)Math.Round(w.A * 10), w.North ? 1 : 2, 31 + r.Variant);
            if (lay == null)                                        // a garage: a steel window, nothing before it
            {
                k.Type = WinSteel; k.Frame = Ramp.Steel; k.Casing = Ramp.Concrete; k.Sill = Ramp.Concrete; k.Curtain = CurNone;
                return k;
            }
            int flat = City.Hash(lay.Design, lay.Seed, 11) % 100003, d = Math.Abs(lay.Design);
            int[] family = WinFamilies[d % WinFamilies.Length];
            PlanRoomKind kind = room == null ? PlanRoomKind.Living : room.Kind;
            int ri = room == null ? 0 : City.Hash(room.Seed, lay.Seed, 5) % 100003;
            k.Type = family[(flat + (kind == PlanRoomKind.Kitchen ? 1 : 0)) % family.Length];
            k.Door = (d + flat / 3) % 4;
            k.Rail = (d + (d >= 4 ? 1 : 0)) % 4;
            switch (d % 8)                                          // the colour of the joinery of the block; a flat now and then has new white ones
            {
                case 1: k.Frame = flat % 3 == 0 ? Ramp.Green : Ramp.Wood; break;
                case 2: k.Frame = Ramp.Asphalt; break;
                case 3: k.Frame = Ramp.Wood; break;
                case 4: k.Frame = Ramp.Asphalt; break;
                case 5: k.Frame = Ramp.Wood; break;
                case 6: k.Frame = Ramp.Blue; break;
                case 7: k.Frame = Ramp.Cream; break;
            }
            if (d % 8 != 2 && flat / 7 % 4 == 0) k.Frame = Ramp.White;
            k.Casing = k.Frame == Ramp.Wood ? Ramp.Wood : Ramp.White;
            k.Sill = k.Frame == Ramp.Wood ? (flat % 2 == 0 ? Ramp.Wood : Ramp.Stone) : (flat % 3 == 0 ? Ramp.Stone : Ramp.White);
            k.Level = d >= Apartments.VillaBase && Apartments.Get(d).IsVilla ? 3 : FloorOfFlat(lay) <= 0 ? 0 : FloorOfFlat(lay) <= 3 ? 1 : 2;
            if (lay.Entrance) { k.Curtain = CurNone; return k; }

            HomePalette colors = HomePalette.All[Math.Abs(lay.Theme) % HomePalette.All.Length];
            k.Cloth = ri % 3 == 0 && colors.Accent != Ramp.Dark ? colors.Accent : colors.Fabric;
            k.Trim = colors.Accent == k.Cloth || colors.Accent == Ramp.Dark ? Ramp.Cream : colors.Accent;
            int[] choice;
            switch (kind)
            {
                case PlanRoomKind.Kitchen: choice = new[] { CurCafe, CurRoller, CurSlats, CurRoman }; break;
                case PlanRoomKind.Bedroom: choice = new[] { CurDrapes, CurRoman, CurSlats, CurEyelet, CurDrapes, CurRoller }; break;
                case PlanRoomKind.Bath: choice = new[] { CurRoller, CurSlats }; k.Type = WinFrosted; break;
                case PlanRoomKind.Hall: choice = new[] { CurRoller, CurRoman }; break;
                default: choice = new[] { CurDrapes, CurPleats, CurEyelet, CurStrips, CurLace, CurDrapes }; break;
            }
            k.Curtain = choice[(flat / 5 + (kind == PlanRoomKind.Living ? 0 : ri)) % choice.Length];
            k.Floor = kind == PlanRoomKind.Living || (kind == PlanRoomKind.Bedroom && flat % 2 == 0);
            k.Sheer = (kind == PlanRoomKind.Living || kind == PlanRoomKind.Bedroom) && (k.Curtain == CurDrapes || k.Curtain == CurPleats || (k.Curtain == CurEyelet && ri % 2 == 0));
            k.Pot = kind == PlanRoomKind.Bath ? 0 : k.Seed / 11 % 3 != 0 ? 0 : 1 + k.Seed / 37 % 4;
            if (kind != PlanRoomKind.Bath && k.Seed / 5 % 17 == 0) k.Pot = 5;                         // a cat now and then
            // bedrooms and baths are shut for the night, a living room only now and then, so that the town at night is still seen
            k.ClosesAtNight = kind == PlanRoomKind.Bedroom || kind == PlanRoomKind.Bath || (kind == PlanRoomKind.Living && k.Seed % 4 == 0);
            k.CloseHour = kind == PlanRoomKind.Bedroom ? 21 : 22;
            return k;
        }

        static bool CurtainClosed(WinLook k, double hour) { return k.Curtain != CurNone && k.Curtain != CurCafe && k.ClosesAtNight && (hour >= k.CloseHour || hour < 7); }

        // ---------- painting one window ----------

        static Sprite PaintWindowSprite(WinFrame m, WinLook k, double hour, int along, bool dressed)
        {
            WinCanvas c = new WinCanvas(m.N);
            bool closed = dressed && CurtainClosed(k, hour);
            WinCasing(c, m, k);
            WinReveal(c, m, k);
            WinView(c, m, k, hour, along);
            if (m.Balcony) { BalconyBehind(c, m, k, hour); BalconyDoor(c, m, k); }
            else Joinery(c, m, k, hour);
            if (!m.Balcony) WinSillBoard(c, m, k);
            if (dressed) CurtainsBehind(c, m, k, closed);
            if (!m.Balcony && k.Pot != 0) SillThing(c, m, k);
            if (dressed) Curtains(c, m, k, hour, closed);
            return c.ToSprite(m.North);
        }

        // the architrave on the wall round the opening, with its shadow on the wall
        static void WinCasing(WinCanvas c, WinFrame m, WinLook k)
        {
            int hi = C(k.Casing, 3), mid = C(k.Casing, k.Casing == Ramp.Wood ? 2 : 2), lo = C(k.Casing, 1);
            int bottom = m.Balcony ? 0 : m.Z0;
            c.Fill(-2, m.N + 2, bottom, m.Z1 + 2, mid);
            c.Across(-2, m.N + 2, m.Z1 + 1, hi);                                   // the top edge catches the light
            c.Across(-2, m.N + 2, m.Z1, k.Casing == Ramp.Wood ? mid : hi);
            c.Up(-2, bottom, m.Z1 + 2, hi);
            c.Up(m.N + 1, bottom, m.Z1 + 2, lo);
            if (m.Balcony) { c.Fill(-3, -2, 0, 4, lo); c.Fill(m.N + 2, m.N + 3, 0, 4, lo); }
            for (int z = bottom; z < m.Z1 + 1; z++) c.Veil(m.N + 2, z, 0x201810, 0.28);
            for (int x = -2; x < m.N + 3; x++) c.Veil(x, m.Z1 + 2, 0xFFFFFF, 0.12);
        }

        // the depth of the wall: the jamb one sees and the top of the sill inside it
        static void WinReveal(WinCanvas c, WinFrame m, WinLook k)
        {
            Ramp wall = k.Casing == Ramp.Concrete ? Ramp.Concrete : Ramp.White;
            int jamb = C(wall, m.North ? 0 : 1), jambLit = C(wall, m.North ? 1 : 2), sill = C(wall, 3), line = C(wall, 0);
            int bottom = m.Balcony ? 0 : m.Z0;
            c.Fill(0, m.N, bottom, m.Z1, sill);
            for (int z = bottom; z < m.Z1; z++)
                for (int x = 0; x < m.N; x++)
                {
                    int depth = m.North ? x : m.N - 1 - x;
                    if (depth < WinDeep && depth <= z - bottom) c.Set(x, z, depth == 0 ? line : jambLit);
                }
            if (m.North) c.Up(0, bottom + 1, m.Z1, jamb); else c.Up(m.N - 1, bottom + 1, m.Z1, jamb);
        }

        // ---------- the joinery of a window ----------

        static void Handle(WinCanvas c, int x, int z, bool brass)
        {
            int lit = brass ? C(Ramp.Yellow, 3) : C(Ramp.Steel, 3), dark = brass ? C(Ramp.Yellow, 0) : C(Ramp.Steel, 0);
            c.Set(x, z + 1, lit); c.Set(x, z, lit); c.Set(x, z - 1, dark); c.Set(x, z - 2, dark);
        }

        // a leaf that opens: a border of its own inside the outer frame, with a shadow line that parts it from the frame
        static void Leaf(WinCanvas c, int x0, int x1, int z0, int z1, Ramp f)
        {
            c.Box(x0, x1, z0, z1, C(f, 2));
            c.Across(x0, x1, z1 - 1, C(f, 3));
            c.Up(x0, z0, z1, C(f, 3));
            c.Up(x1 - 1, z0, z1, C(f, 1));
            c.Across(x0 + 1, x1 - 1, z0 + 1, C(f, 0));                                // the bead below the glass
        }

        static void Joinery(WinCanvas c, WinFrame m, WinLook k, double hour)
        {
            Ramp f = k.Frame;
            int hi = C(f, 3), mid = C(f, 2), lo = C(f, 1), gap = C(f, 0);
            int x0 = m.G0, x1 = m.G1, z0 = m.B0, z1 = m.B1, w = x1 - x0, h = z1 - z0;
            bool brass = f == Ramp.Wood || f == Ramp.Green;
            int type = k.Type;
            if (w < 18 && (type == WinTriple || type == WinFixedSide)) type = WinTwo;

            // the outer frame
            c.Box(x0, x1, z0, z1, mid);
            c.Across(x0, x1, z1 - 1, lo);                                             // in the shadow of the lintel
            c.Across(x0, x1, z0, hi);

            switch (type)
            {
                case WinTwo:
                {
                    int at = x0 + w / 2;
                    Leaf(c, x0 + 1, at, z0 + 1, z1 - 1, f); Leaf(c, at + 1, x1 - 1, z0 + 1, z1 - 1, f);
                    c.Up(at, z0 + 1, z1 - 1, gap);
                    Handle(c, at - 1, z0 + h / 2, brass);
                    break;
                }
                case WinTransom:
                {
                    int bar = z0 + h * 3 / 5;
                    c.Fill(x0 + 1, x1 - 1, bar, bar + 2, mid); c.Across(x0 + 1, x1 - 1, bar + 1, hi);
                    Leaf(c, x0 + 1, x1 - 1, z0 + 1, bar, f);
                    c.Up(x0 + w / 2, bar + 2, z1 - 1, mid);                                          // the fanlight in two
                    c.Fill(x0 + w / 4 - 1, x0 + w / 4 + 1, bar + 2, bar + 3, C(Ramp.Steel, 3));      // its catches
                    c.Fill(x0 + w * 3 / 4 - 1, x0 + w * 3 / 4 + 1, bar + 2, bar + 3, C(Ramp.Steel, 3));
                    Handle(c, x1 - 3, z0 + (bar - z0) / 2 + 1, brass);
                    break;
                }
                case WinFixedSide:
                {
                    int at = m.North ? x0 + w * 5 / 8 : x0 + w * 3 / 8;
                    int a = m.North ? at + 2 : x0 + 1, b = m.North ? x1 - 1 : at;
                    c.Fill(at, at + 2, z0 + 1, z1 - 1, mid); c.Up(at, z0 + 1, z1 - 1, hi); c.Up(at + 1, z0 + 1, z1 - 1, lo);
                    Leaf(c, a, b, z0 + 1, z1 - 1, f);
                    c.Across(a + 1, b - 1, z0 + h / 2, mid);
                    Handle(c, m.North ? a + 1 : b - 2, z0 + h / 2 - 2, brass);
                    c.Across(m.North ? x0 + 1 : at + 2, m.North ? at : x1 - 1, z0 + 1, hi);
                    break;
                }
                case WinSliding:
                {
                    int at = x0 + w / 2;
                    // the leaf behind is a pixel further up: the two stiles in the middle pass each other
                    Leaf(c, x0 + 1, at + 1, z0 + 2, z1 - 1, f);
                    Leaf(c, at - 1, x1 - 1, z0 + 3, z1 - 1, f);
                    c.Up(at - 1, z0 + 2, z1 - 1, gap); c.Up(at, z0 + 2, z1 - 1, hi);
                    c.Across(x0 + 1, x1 - 1, z0 + 1, gap); c.Across(x0 + 1, x1 - 1, z0, C(Ramp.Steel, 3));     // the track
                    c.Fill(x0 + 2, x0 + 3, z0 + h / 2 - 2, z0 + h / 2 + 2, C(Ramp.Steel, 3));
                    c.Fill(x1 - 3, x1 - 2, z0 + h / 2 - 2, z0 + h / 2 + 2, C(Ramp.Steel, 3));
                    break;
                }
                case WinPanes:
                {
                    int at = x0 + w / 2;
                    Leaf(c, x0 + 1, at, z0 + 1, z1 - 1, f); Leaf(c, at + 1, x1 - 1, z0 + 1, z1 - 1, f);
                    c.Up(at, z0 + 1, z1 - 1, gap);
                    for (int side = 0; side < 2; side++)
                    {
                        int a = side == 0 ? x0 + 2 : at + 2, b = side == 0 ? at - 1 : x1 - 2;
                        if (b - a >= 7) c.Up((a + b) / 2, z0 + 2, z1 - 2, mid);
                        c.Across(a, b, z0 + 1 + (h - 2) / 3, mid); c.Across(a, b, z0 + 1 + (h - 2) * 2 / 3, mid);
                    }
                    Handle(c, at - 1, z0 + h / 2 - 1, brass);
                    break;
                }
                case WinSash:
                {
                    int meet = z0 + h / 2;
                    Leaf(c, x0 + 1, x1 - 1, meet, z1 - 1, f);                       // the upper sash, behind
                    Leaf(c, x0 + 1, x1 - 1, z0 + 1, meet + 1, f);
                    c.Across(x0 + 1, x1 - 1, meet + 1, gap); c.Across(x0 + 1, x1 - 1, meet, hi);
                    for (int n = 1; n < 3; n++)
                    {
                        c.Up(x0 + 1 + (w - 2) * n / 3, meet + 2, z1 - 2, mid);
                        c.Up(x0 + 1 + (w - 2) * n / 3, z0 + 2, meet, mid);
                    }
                    c.Fill(x0 + w / 3 - 1, x0 + w / 3 + 1, z0 + 2, z0 + 3, C(Ramp.Yellow, 3));          // the lifts
                    c.Fill(x0 + w * 2 / 3, x0 + w * 2 / 3 + 2, z0 + 2, z0 + 3, C(Ramp.Yellow, 3));
                    c.Fill(x0 + w / 2 - 1, x0 + w / 2 + 1, meet + 1, meet + 2, C(Ramp.Yellow, 2));       // the catch
                    break;
                }
                case WinArched:
                {
                    int at = x0 + w / 2, spring = z0 + h / 2;
                    double cx = (m.N - 1) / 2.0, rx = m.N / 2.0, ry = z1 - spring;
                    Leaf(c, x0 + 1, at, z0 + 1, spring, f); Leaf(c, at + 1, x1 - 1, z0 + 1, spring, f);
                    c.Up(at, z0 + 1, spring, gap);
                    c.Fill(x0 + 1, x1 - 1, spring, spring + 2, mid); c.Across(x0 + 1, x1 - 1, spring + 1, hi);
                    // the fan: spokes from the middle of the springing line
                    double mx = x0 + w / 2.0 - 0.5;
                    for (int n = -1; n <= 1; n++)
                        for (int s = 2; s < z1 - spring; s++) c.Set((int)Math.Round(mx + n * s * rx / ry * 0.6), spring + s, mid);
                    // above the springing the opening and its architrave are arched: outside them the wall shows
                    for (int z = spring + 1; z <= z1 + 2; z++)
                        for (int x = -2; x < m.N + 3; x++)
                        {
                            double dz = z + 0.5 - spring;
                            double outU = (x - cx) / (rx + 2.4), outV = dz / (ry + 2.4), inU = (x - cx) / (rx + 0.3), inV = dz / (ry + 0.2);
                            double outer = outU * outU + outV * outV, inner = inU * inU + inV * inV;
                            if (outer > 1) c.Clear(x, z);
                            else if (inner >= 1) c.Set(x, z, C(k.Casing, outer > 0.82 ? 3 : (x > cx + 4 ? 1 : 2)));
                            else if (inner > 0.80) c.Set(x, z, C(k.Casing, 0));
                            else if (inner > 0.56 && x >= x0 && x < x1) c.Set(x, z, lo);
                        }
                    c.Fill((int)cx - 1, (int)cx + 2, z1 - 1, z1 + 2, C(k.Casing, 3));          // the key stone
                    c.Up((int)cx + 1, z1 - 1, z1 + 2, C(k.Casing, 1));
                    Handle(c, at - 1, z0 + (spring - z0) / 2, brass);
                    break;
                }
                case WinTriple:
                {
                    int side = Math.Max(7, w * 2 / 7), a = x0 + side, b = x1 - side;
                    c.Up(a, z0 + 1, z1 - 1, hi); c.Up(a + 1, z0 + 1, z1 - 1, lo);
                    c.Up(b - 2, z0 + 1, z1 - 1, hi); c.Up(b - 1, z0 + 1, z1 - 1, lo);
                    c.Across(x0 + 1, a, z1 - 2, mid); c.Across(b, x1 - 1, z1 - 2, mid);          // the opening leaves have a frame of their own
                    c.Across(x0 + 1, a, z0 + 1, mid); c.Across(b, x1 - 1, z0 + 1, mid);
                    c.Across(a + 2, b - 2, z1 - 6, mid);                                             // the middle one has a bar near the top
                    Handle(c, a - 1, z0 + h / 2, brass); Handle(c, b, z0 + h / 2, brass);
                    break;
                }
                case WinFrosted:
                {
                    Leaf(c, x0 + 1, x1 - 1, z0 + 1, z1 - 1, f);
                    c.Across(x0 + 2, x1 - 2, z1 - 3, mid);                            // the top hinged light
                    c.Fill(x0 + w / 2 - 2, x0 + w / 2 + 2, z0 + 2, z0 + 3, C(Ramp.Steel, 0));
                    c.Set(x0 + w / 2, z0 + 3, C(Ramp.Steel, 3));
                    break;
                }
                default:                                                             // a steel window of a workshop: small panes, one tilted open
                {
                    for (int n = 1; n < 4; n++) c.Up(x0 + w * n / 4, z0 + 1, z1 - 1, lo);
                    c.Across(x0 + 1, x1 - 1, z0 + h / 2, lo);
                    c.Fill(x0 + w / 4 + 1, x0 + w / 2, z0 + h / 2 + 1, z0 + h / 2 + 3, gap);
                    c.Across(x0 + w / 4 + 1, x0 + w / 2, z0 + h / 2 + 3, hi);
                    break;
                }
            }
        }

        // ---------- the door to a balcony ----------

        // a door leaf: stiles two pixels wide, a rail on top, a panel below
        static void DoorLeaf(WinCanvas c, int x0, int x1, int z0, int z1, Ramp f, int panel)
        {
            int hi = C(f, 3), mid = C(f, 2), lo = C(f, 1), gap = C(f, 0);
            c.Fill(x0, x0 + 2, z0, z1, mid); c.Fill(x1 - 2, x1, z0, z1, mid); c.Fill(x0, x1, z1 - 2, z1, mid); c.Fill(x0, x1, z0, z0 + Math.Max(2, panel), mid);
            c.Up(x0, z0, z1, hi); c.Up(x1 - 1, z0, z1, lo); c.Across(x0, x1, z1 - 1, hi);
            if (panel >= 5)                                                           // a sunk panel at the foot
            {
                c.Box(x0 + 2, x1 - 2, z0 + 1, z0 + panel - 1, lo);
                c.Across(x0 + 2, x1 - 2, z0 + panel - 2, gap); c.Across(x0 + 3, x1 - 2, z0 + 1, hi);
            }
        }

        static void BalconyDoor(WinCanvas c, WinFrame m, WinLook k)
        {
            Ramp f = k.Frame;
            int hi = C(f, 3), mid = C(f, 2), lo = C(f, 1), gap = C(f, 0);
            int x0 = m.G0, x1 = m.G1, z0 = m.B0, z1 = m.B1, w = x1 - x0, h = z1 - z0;
            bool brass = f == Ramp.Wood || f == Ramp.Green;
            c.Fill(0, m.N, 0, 2, C(Ramp.Stone, 3)); c.Across(0, m.N, 0, C(Ramp.Stone, 1));            // the stone threshold
            c.Fill(-2, m.N + 2, -2, 0, C(Ramp.Stone, 1));   // its front, down over the foot of the wall wherever the half pixels of the slope fall
            c.Up(x0, z0, z1, mid); c.Up(x1 - 1, z0, z1, mid); c.Across(x0, x1, z1 - 1, lo);
            switch (k.Door)
            {
                case BalSide:
                {
                    int door = m.North ? x0 + 1 : x1 - 1 - Math.Max(11, w * 5 / 8), end = door + Math.Max(11, w * 5 / 8);
                    DoorLeaf(c, door, end, z0, z1 - 1, f, 5);
                    int a = m.North ? end + 1 : x0 + 1, b = m.North ? x1 - 1 : door - 1;
                    Leaf(c, a, b, z0 + 5, z1 - 1, f);
                    c.Fill(a, b, z0, z0 + 5, mid); c.Box(a + 1, b - 1, z0 + 1, z0 + 4, lo);
                    c.Up(m.North ? end : door - 1, z0, z1 - 1, gap);
                    int hx = m.North ? end - 2 : door + 1;
                    Handle(c, hx, 16, brass); c.Set(hx + (m.North ? -1 : 1), 17, brass ? C(Ramp.Yellow, 3) : C(Ramp.Steel, 3));
                    break;
                }
                case BalFrench:
                {
                    int at = x0 + w / 2;
                    DoorLeaf(c, x0 + 1, at, z0, z1 - 1, f, 3); DoorLeaf(c, at + 1, x1 - 1, z0, z1 - 1, f, 3);
                    c.Up(at, z0, z1 - 1, gap);
                    for (int n = 1; n < 4; n++)
                    {
                        int z = z0 + 3 + (h - 6) * n / 4;
                        c.Across(x0 + 3, at - 2, z, mid); c.Across(at + 3, x1 - 3, z, mid);
                    }
                    Handle(c, at - 2, 16, brass); Handle(c, at + 2, 16, brass);
                    break;
                }
                case BalSliding:
                {
                    int at = x0 + w / 2;
                    Leaf(c, x0 + 1, at + 1, z0 + 1, z1 - 1, f); Leaf(c, at - 1, x1 - 1, z0 + 2, z1 - 1, f);
                    c.Up(at - 1, z0 + 1, z1 - 1, gap); c.Up(at, z0 + 2, z1 - 1, hi);
                    c.Across(x0 + 1, x1 - 1, z0, C(Ramp.Steel, 3));
                    c.Fill(at - 3, at - 2, 13, 19, C(Ramp.Steel, 3)); c.Fill(at - 2, at - 1, 13, 19, C(Ramp.Steel, 0));
                    c.Across(x0 + 2, at - 1, 17, C(Ramp.White, 3));                      // the strip that keeps one from walking into the glass
                    c.Across(at + 1, x1 - 2, 17, C(Ramp.White, 3));
                    break;
                }
                default:                                                             // one leaf under a fanlight, with a side light
                {
                    int top = z1 - 8;
                    c.Fill(x0 + 1, x1 - 1, top, top + 2, mid); c.Across(x0 + 1, x1 - 1, top + 1, hi);
                    Leaf(c, x0 + 1, x1 - 1, top + 2, z1 - 1, f);
                    for (int n = 1; n < 3; n++) c.Up(x0 + w * n / 3, top + 3, z1 - 2, mid);
                    DoorLeaf(c, x0 + 1, x1 - 1, z0, top, f, 6);
                    c.Across(x0 + 3, x1 - 3, z0 + 6 + (top - z0 - 6) / 2, mid);
                    Handle(c, m.North ? x1 - 4 : x0 + 3, 15, brass);
                    break;
                }
            }
        }

        // ---------- the sill and what stands on it ----------

        const int SillOut = 2;                      // how far the sill stands out of the wall

        static void WinSillBoard(WinCanvas c, WinFrame m, WinLook k)
        {
            int top = C(k.Sill, 3), front = C(k.Sill, 2), edge = C(k.Sill, 1);
            if (k.Sill == Ramp.White) { front = C(Ramp.White, 2); edge = C(Ramp.White, 0); }
            for (int d = 0; d <= SillOut; d++)
            {
                int shift = m.North ? -d : d, z = m.Z0 - d;
                c.Across(-3 + shift, m.N + 3 + shift, z, top);
            }
            int s = m.North ? -SillOut : SillOut, low = m.Z0 - SillOut;
            c.Across(-3 + s, m.N + 3 + s, low - 1, front);
            c.Across(-3 + s, m.N + 3 + s, low - 2, edge);
            for (int x = -3; x < m.N + 3; x++) { c.Veil(x, low - 3, 0x201810, 0.30); c.Veil(x, low - 4, 0x201810, 0.14); }
            if (k.Sill == Ramp.Stone) for (int x = -2; x < m.N + 2; x += 5) c.Set(x, m.Z0 - 1 + (x % 2 == 0 ? 0 : 1), C(Ramp.Stone, 2));       // flecks of the stone
            if (k.Sill == Ramp.Wood) c.Across(2 - (m.North ? 1 : -1), m.N - 4, m.Z0 - 1, C(Ramp.Wood, 2));                                     // the grain
        }

        // a pot, a few pots or a cat on the sill; set towards the side the curtain does not cover
        static void SillThing(WinCanvas c, WinFrame m, WinLook k)
        {
            int[] before = c.Copy();
            StandOnSill(c, m, k);
            c.OutlineSince(before, 0x181410, 0.55);                                  // a dark edge parts it from the view and the sill
        }

        static void StandOnSill(WinCanvas c, WinFrame m, WinLook k)
        {
            int z = m.Z0 - 1, x = k.Seed % 2 == 0 ? 6 : m.N - 11;
            if (m.N < 22) x = m.N / 2 - 2;
            x = Math.Max(1, x);
            Action<int, int, Ramp> pot = delegate(int at, int wide, Ramp r)
            {
                c.Fill(at, at + wide, z, z + 4, C(r, 2)); c.Up(at + wide - 1, z, z + 4, C(r, 1)); c.Across(at - 1, at + wide + 1, z + 3, C(r, 3));
                c.Set(at - 1, z + 3, C(r, 2)); c.Across(at, at + wide, z - 1, C(r, 0));
            };
            switch (k.Pot)
            {
                case 1:                                                              // a geranium
                    pot(x, 5, Ramp.Terra);
                    c.Fill(x - 1, x + 6, z + 4, z + 6, C(Ramp.Leaf, 1)); c.Fill(x, x + 5, z + 6, z + 7, C(Ramp.Leaf, 2));
                    c.Set(x - 1, z + 5, C(Ramp.Leaf, 3)); c.Set(x + 3, z + 5, C(Ramp.Leaf, 3));
                    c.Fill(x, x + 2, z + 7, z + 9, C(Ramp.Red, 2)); c.Set(x, z + 8, C(Ramp.Red, 3));
                    c.Fill(x + 3, x + 5, z + 6, z + 8, C(Ramp.Red, 2)); c.Set(x + 4, z + 7, C(Ramp.Red, 3));
                    break;
                case 2:                                                              // a cactus
                    pot(x, 4, Ramp.Yellow);
                    c.Fill(x + 1, x + 3, z + 4, z + 10, C(Ramp.Green, 1)); c.Up(x + 1, z + 4, z + 10, C(Ramp.Green, 2));
                    c.Fill(x - 1, x + 1, z + 6, z + 7, C(Ramp.Green, 2)); c.Up(x - 1, z + 6, z + 9, C(Ramp.Green, 2));
                    c.Set(x + 3, z + 7, C(Ramp.Green, 1)); c.Set(x + 3, z + 8, C(Ramp.Green, 1));
                    c.Set(x + 1, z + 10, Pal.Shift(0xF28AB0));
                    break;
                case 3:                                                              // two small pots of herbs
                    pot(x - 1, 3, Ramp.Terra); pot(x + 5, 3, Ramp.Blue);
                    c.Fill(x - 1, x + 2, z + 4, z + 7, C(Ramp.Grass, 2)); c.Set(x, z + 7, C(Ramp.Grass, 3)); c.Set(x - 1, z + 5, C(Ramp.Grass, 1)); c.Set(x + 2, z + 6, C(Ramp.Grass, 3));
                    c.Up(x + 5, z + 4, z + 7, C(Ramp.Pine, 2)); c.Up(x + 7, z + 4, z + 8, C(Ramp.Pine, 3)); c.Set(x + 6, z + 5, C(Ramp.Pine, 1));
                    break;
                case 4:                                                              // a trailing plant
                    pot(x, 5, Ramp.Terra);
                    c.Across(x, x + 5, z + 4, C(Ramp.Leaf, 1)); c.Across(x - 1, x + 4, z + 5, C(Ramp.Leaf, 2)); c.Across(x + 1, x + 6, z + 6, C(Ramp.Leaf, 2));
                    c.Set(x, z + 7, C(Ramp.Leaf, 2)); c.Set(x + 2, z + 7, C(Ramp.Leaf, 3)); c.Set(x + 4, z + 8, C(Ramp.Leaf, 3)); c.Set(x + 4, z + 7, C(Ramp.Leaf, 2));
                    c.Set(x - 2, z + 6, C(Ramp.Leaf, 3)); c.Set(x + 6, z + 7, C(Ramp.Leaf, 3)); c.Set(x + 3, z + 5, C(Ramp.Leaf, 3)); c.Set(x + 1, z + 6, C(Ramp.Leaf, 1));
                    // one long runner over the edge of the sill, leaf by leaf, and a short one
                    c.Set(x - 1, z + 4, C(Ramp.Leaf, 2)); c.Up(x - 2, z - 5, z + 4, C(Ramp.Leaf, 1));
                    for (int rz = z - 5; rz < z + 3; rz += 3) { c.Set(x - 3, rz, C(Ramp.Leaf, 3)); c.Set(x - 1, rz + 1, C(Ramp.Leaf, 2)); }
                    c.Set(x + 5, z + 4, C(Ramp.Leaf, 2)); c.Set(x + 5, z + 3, C(Ramp.Leaf, 1)); c.Set(x + 6, z + 2, C(Ramp.Leaf, 3));
                    break;
                default:                                                             // a cat sitting there, looking into the room, its tail over the edge
                {
                    Ramp fur = k.Seed % 3 == 0 ? Ramp.Orange : k.Seed % 3 == 1 ? Ramp.Asphalt : Ramp.Stone;
                    int body = C(fur, 2), light = C(fur, 3), dark = C(fur, 1), stripe = C(fur, 0);
                    // the cat is held upright, not sloped like the wall: each column is moved back by the slope
                    Action<int, int, int> put = delegate(int cx, int cz, int rgb)
                    {
                        int slope = WinCanvas.Half(cx) - WinCanvas.Half(x + 4);
                        c.Set(cx, cz + (m.North ? slope : -slope), rgb);
                    };
                    Action<int, int, int, int> row = delegate(int x0, int x1, int rz, int rgb) { for (int cx = x0; cx < x1; cx++) put(cx, rz, rgb); };
                    row(x, x + 8, z, dark); row(x, x + 8, z + 1, body); row(x, x + 8, z + 2, body);                  // haunches
                    row(x + 1, x + 7, z + 3, body); row(x + 1, x + 7, z + 4, body); row(x + 2, x + 6, z + 5, body);  // back and shoulders
                    for (int cz = z + 1; cz < z + 5; cz++) row(x + 3, x + 5, cz, C(Ramp.White, 3));                  // the white of its chest
                    row(x + 2, x + 6, z, C(Ramp.White, 2));                                                          // and of its paws
                    put(x + 1, z + 2, stripe); put(x + 6, z + 2, stripe); put(x + 1, z + 4, stripe); put(x + 6, z + 4, stripe);
                    for (int hx = x + 1; hx < x + 7; hx++)
                        for (int hz = z + 6; hz < z + 10; hz++) put(hx, hz, hz == z + 6 || hz == z + 9 && hx > x + 1 && hx < x + 6 ? light : body);
                    put(x + 1, z + 10, body); put(x + 2, z + 10, body); put(x + 1, z + 11, dark);                    // ears
                    put(x + 5, z + 10, body); put(x + 6, z + 10, body); put(x + 6, z + 11, dark);
                    put(x + 2, z + 8, C(Ramp.Yellow, 3)); put(x + 5, z + 8, C(Ramp.Yellow, 3));                      // eyes
                    put(x + 3, z + 7, Pal.Shift(0xE88090)); put(x + 4, z + 7, Pal.Shift(0xE88090));
                    row(x + 8, x + 10, z + 1, body);                                                                 // the tail over the edge
                    for (int cz = z - 4; cz < z + 2; cz++) put(x + 9, cz, cz == z - 4 ? light : body);
                    break;
                }
            }
        }

        // ---------- the parts the room asks for ----------

        static int AlongWall(Interior r, WallThing w) { return w.North ? (int)Math.Round(w.A * Iso.HW) : 1000 + (int)Math.Round((r.D - w.B) * Iso.HW); }

        // where the left end of a window as seen stands on the floor
        static Point WinFoot(Iso g, WallThing w) { return w.North ? g.Pt(w.A, 0, 0) : g.Pt(0, w.B, 0); }

        // the window by day and without curtains is kept in the picture of the room (it is what the catalogue sees); the hour is painted over it
        static bool WindowWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.Window) return false;
            Sprite s = PaintWindowSprite(FrameOf(r, w), LookOfWindow(r, w), 12, AlongWall(r, w), false);
            Point at = WinFoot(g, w);
            g.P.G.DrawImageUnscaled(s.Bmp, at.X - s.Ax, at.Y - s.Ay);
            s.Free();
            return true;
        }

        sealed class WinKept { public string Stamp; public Sprite Picture; }
        static readonly Dictionary<string, WinKept> winKept = new Dictionary<string, WinKept>();

        // one kept picture per window and light, made again when the sky or the curtains change
        static Sprite KeptWindow(Interior r, WallThing w, int index, WinLook k, double hour)
        {
            string key = r.Kind.ToString() + r.Variant + ":" + index + roomLight;
            HomeLayout lay = r.Data as HomeLayout;
            double step = Math.Floor(hour * 4) / 4;
            string stamp = step + "|" + (lay == null ? 0 : lay.Theme) + "|" + k.Type + "," + k.Door + "," + k.Curtain + "," + k.Pot + "," + k.Level + "," + (int)k.Frame + (int)k.Cloth + "|" + w.A + "," + w.B + "|" + (int)(Pal.Warmth * 20) + "," + (int)(Pal.Level * 50);
            WinKept kept;
            if (winKept.TryGetValue(key, out kept))
            {
                if (kept.Stamp == stamp) return kept.Picture;
                kept.Picture.Free();
            }
            else
            {
                if (winKept.Count >= 96) { foreach (WinKept old in winKept.Values) old.Picture.Free(); winKept.Clear(); }
                kept = new WinKept(); winKept[key] = kept;
            }
            kept.Stamp = stamp;
            kept.Picture = PaintWindowSprite(FrameOf(r, w), k, step, AlongWall(r, w), true);
            return kept.Picture;
        }

        static void WindowLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            Interior r = life.Room;
            double hour = f.Hour;
            // the light on the floor first, so that no patch lies over the foot of a curtain
            foreach (WallThing w in r.Walls)
                if (w.Kind == HomeThing.Window) WindowLight(p, g, r, w, LookOfWindow(r, w), hour);
            for (int index = 0; index < r.Walls.Count; index++)
            {
                WallThing w = r.Walls[index];
                if (w.Kind != HomeThing.Window) continue;
                Sprite s = KeptWindow(r, w, index, LookOfWindow(r, w), hour);
                Point at = WinFoot(g, w);
                p.G.DrawImageUnscaled(s.Bmp, at.X - s.Ax, at.Y - s.Ay);
            }
        }

        // ---------- the light a window lets in ----------

        // the part of a polygon (pairs of i, j) on one side of a line
        static List<double[]> CutAt(List<double[]> poly, int axis, double limit, bool below)
        {
            List<double[]> kept = new List<double[]>();
            for (int n = 0; n < poly.Count; n++)
            {
                double[] a = poly[n], b = poly[(n + 1) % poly.Count];
                bool inA = below ? a[axis] <= limit : a[axis] >= limit, inB = below ? b[axis] <= limit : b[axis] >= limit;
                if (inA) kept.Add(a);
                if (inA != inB)
                {
                    double t = (limit - a[axis]) / (b[axis] - a[axis]);
                    kept.Add(new[] { a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t });
                }
            }
            return kept;
        }

        static void WindowLight(Px p, Iso g, Interior r, WallThing w, WinLook k, double hour)
        {
            bool night = hour < 5.5 || hour >= 20;
            if (CurtainClosed(k, hour)) return;
            if (!night && (hour < 6.5 || hour >= 19)) return;
            HomeRoom room = RoomOfWindow(r, w);
            double i0 = room == null ? 0 : room.I0, i1 = room == null ? r.W : room.I1, j0 = room == null ? 0 : room.J0, j1 = room == null ? r.D : room.J1;
            // how high the sun (or the moon) stands says how far into the room its light reaches
            double high = night ? 46 : Math.Max(20, 56 * Math.Sin(Math.PI * (hour - 6) / 13.5)), tan = Math.Tan(high * Math.PI / 180);
            double near = Math.Max(0.12, w.Z0 / HomeScale.PxPerCm / 150.0 / tan), far = Math.Min(3.2, w.Z1 / HomeScale.PxPerCm / 150.0 / tan);
            double lean = night ? 0.35 : Math.Max(-0.8, Math.Min(0.8, (hour - 12.5) / 6.0));
            bool warm = !night && (hour < 8 || hour >= 17);
            int colour = night ? 0xA8C0FF : warm ? 0xFFB870 : 0xFFF2C0;
            int alpha = night ? 22 : warm ? 46 : 44;
            if (k.Type == WinFrosted) alpha = alpha * 2 / 3;
            if (k.Sheer || k.Curtain == CurStrips) alpha = alpha * 3 / 4;
            // the shadow of the bars parts the patch: two panes beside one another, or slats across
            List<double[]> bits = new List<double[]>();                              // along from, along to, depth from, depth to (0..1)
            double mid = 0.5;
            if (k.Curtain == CurSlats) for (int n = 0; n < 5; n++) bits.Add(new[] { 0.06, 0.94, n / 5.0, n / 5.0 + 0.11 });
            else if (k.Curtain == CurRoller || k.Curtain == CurRoman) { bits.Add(new[] { 0.06, mid - 0.04, 0, 0.45 }); bits.Add(new[] { mid + 0.04, 0.94, 0, 0.45 }); }
            else { bits.Add(new[] { 0.06, mid - 0.04, 0, 1 }); bits.Add(new[] { mid + 0.04, 0.94, 0, 1 }); }
            foreach (double[] bit in bits)
            {
                double a = w.A + (w.B - w.A) * bit[0], b = w.A + (w.B - w.A) * bit[1];
                double d0 = near + (far - near) * bit[2], d1 = near + (far - near) * bit[3];
                double s0 = lean * d0 * 0.7, s1 = lean * d1 * 0.7;
                List<double[]> poly = new List<double[]>();
                if (w.North) { poly.Add(new[] { a + s0, d0 }); poly.Add(new[] { b + s0, d0 }); poly.Add(new[] { b + s1, d1 }); poly.Add(new[] { a + s1, d1 }); }
                else { poly.Add(new[] { d0, a + s0 }); poly.Add(new[] { d0, b + s0 }); poly.Add(new[] { d1, b + s1 }); poly.Add(new[] { d1, a + s1 }); }
                poly = CutAt(CutAt(CutAt(CutAt(poly, 0, i0 + 0.08, false), 0, i1 - 0.08, true), 1, j0 + 0.08, false), 1, j1 - 0.08, true);
                if (poly.Count < 3) continue;
                Point[] pts = new Point[poly.Count];
                for (int n = 0; n < poly.Count; n++) pts[n] = g.Pt(poly[n][0], poly[n][1], 0);
                Glaze(p.G, colour, alpha, pts);
            }
        }

        // ---------- a room of windows to look at (tools/dev/homekit.ps1 -What windows:0) ----------

        /// <summary>Windows side by side on both far walls: 0 the joineries, 1 curtains and blinds open, 2 balcony doors and the views from different heights, 3 sills.</summary>
        static Interior WindowShowroom(int page)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Home; r.Variant = 9500 + page; r.W = 13; r.D = 13;
            HomeLayout lay = new HomeLayout(); r.Data = lay; lay.Seed = page;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Hall; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            Ramp[] frames = { Ramp.White, Ramp.Asphalt, Ramp.Wood, Ramp.Asphalt, Ramp.Wood, Ramp.White, Ramp.Wood, Ramp.Green, Ramp.White, Ramp.Blue };
            winForced.Clear();
            for (int n = 0; n < 12; n++)
            {
                bool north = n < 6;
                double a = 0.7 + (n % 6) * 2.05;
                bool balcony = page == 2 && n % 2 == 0;
                WallThing w = new WallThing(); w.Kind = HomeThing.Window; w.North = north; w.A = a; w.B = a + 1.2;
                w.Z0 = balcony ? 0 : HomeScale.Px(HomeScale.SillCm); w.Z1 = HomeScale.Px(HomeScale.WindowTopCm); w.Seed = balcony ? 1 : 0;
                WinLook k = new WinLook(); k.Seed = n * 13 + page * 5; k.Level = n % 4; k.Cloth = HomeFabrics[n % HomeFabrics.Length]; k.Trim = Ramp.Cream;
                if (page == 0) { k.Type = n < 10 ? n : n - 10; k.Frame = frames[n % frames.Length]; k.Door = n % 4; k.Level = 1 + n % 2; }
                else if (page == 1) { k.Type = n % 2 == 0 ? WinTwo : WinTransom; k.Curtain = 1 + n % 9; k.Sheer = n == 0 || n == 9; k.Floor = n < 6 || n % 2 == 0; k.ClosesAtNight = true; k.Frame = n % 3 == 0 ? Ramp.Wood : Ramp.White; }
                else if (page == 2) { k.Type = WinTwo; k.Door = (n / 2) % 4; k.Rail = (n / 2 + n / 8) % 4; k.Frame = frames[(n / 2) % frames.Length]; k.Level = n < 8 ? n % 4 : 3 - n % 4; k.Curtain = n % 2 == 1 ? CurDrapes : n > 5 ? CurDrapes : CurNone; k.ClosesAtNight = n > 5; k.Sheer = n > 5; }
                else { k.Type = n % 8; k.Frame = frames[(n + 2) % frames.Length]; k.Pot = 1 + n % 5; k.Seed = n; k.Curtain = CurNone; }
                k.Casing = k.Frame == Ramp.Wood ? Ramp.Wood : Ramp.White;
                k.Sill = k.Frame == Ramp.Wood ? Ramp.Wood : n % 3 == 0 ? Ramp.Stone : Ramp.White;
                r.Walls.Add(w); winForced[w] = k;
            }
            return r;
        }
    }
}
