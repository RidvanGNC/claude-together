// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The map of new places: the view (dragging and zooming), the ground, and the order of drawing. Everything is sorted by its box like in the city.
    static partial class WorldArt
    {
        static readonly double[] AnnexZooms = { 0.5, 1.0, 2.0, 3.0 };
        static int annexZoom = 1;
        static double annexPanX, annexPanY;                  // how far the middle of the view is from the middle of the map (map pixels)
        static Bitmap annexBuf;
        static AnnexSheet annexSheet = AnnexSheets.All[0];     // the map shown
        static Sprite annexGround;
        static string annexGroundKey = "";

        /// <summary>The signs over the four places as they were drawn (picture pixels).</summary>
        static readonly List<KeyValuePair<Rectangle, int>> annexSigns = new List<KeyValuePair<Rectangle, int>>();
        /// <summary>The bubbles over the buildings one can go into, as they were drawn (picture pixels), with the room each leads to.</summary>
        static readonly List<KeyValuePair<Rectangle, string>> annexEnters = new List<KeyValuePair<Rectangle, string>>();

        public static void ResetAnnexView() { annexZoom = 0; annexPanX = 0; annexPanY = -20; }      // one comes in seeing the whole of it

        /// <summary>The map shown (see AnnexSheets).</summary>
        public static AnnexSheet AnnexNow { get { return annexSheet; } }

        /// <summary>Shows another map: the ground made for the old one is thrown away and the view starts again.</summary>
        public static void UseAnnexSheet(string id)
        {
            AnnexSheet next = AnnexSheets.Get(id);
            if (next == annexSheet) return;
            annexSheet = next;
            // the pictures of the old map are let go, so that many maps do not add up; they are made again when it is shown again
            List<string> gone = new List<string>();
            foreach (string key in sprites.Keys) if (key.StartsWith("ax:", StringComparison.Ordinal)) gone.Add(key);
            foreach (string key in gone) { if (sprites[key] != null) sprites[key].Free(); sprites.Remove(key); }
            if (annexGround != null) { annexGround.Free(); annexGround = null; }
            annexGroundKey = "";
            annexSigns.Clear(); annexEnters.Clear();
            ResetAnnexView();
        }

        static bool AnnexIsMain { get { return annexSheet.Id == "main"; } }

        static double AnnexScale { get { return AnnexZooms[annexZoom]; } }

        static void ClampAnnex()
        {
            double mx = annexSheet.Size * Iso.HW * 0.9, my = annexSheet.Size * Iso.HH * 0.9;
            annexPanX = Math.Max(-mx, Math.Min(mx, annexPanX));
            annexPanY = Math.Max(-my - 120, Math.Min(my, annexPanY));
        }

        /// <summary>Drags the map of new places by an amount of picture pixels.</summary>
        public static void DragAnnex(int dx, int dy)
        {
            annexPanX -= dx / AnnexScale; annexPanY -= dy / AnnexScale;
            ClampAnnex();
        }

        /// <summary>Zooms one step in or out, keeping the place under the mouse where it is.</summary>
        public static void ZoomAnnex(int steps, Point at)
        {
            int next = Math.Max(0, Math.Min(AnnexZooms.Length - 1, annexZoom + steps));
            if (next == annexZoom) return;
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double k = 1.0 / AnnexScale - 1.0 / AnnexZooms[next];
            annexPanX += (at.X - (clip.X + clip.Width / 2.0)) * k;
            annexPanY += (at.Y - (clip.Y + clip.Height / 2.0)) * k;
            annexZoom = next;
            ClampAnnex();
        }

        /// <summary>Brings one of the places into the middle of the view, at the ordinary size.</summary>
        public static void ShowAnnexPlace(int place)
        {
            double i, j, h;
            annexSheet.PlaceCentre(place, out i, out j, out h);
            annexZoom = 1;
            annexPanX = (i - j) * Iso.HW;
            annexPanY = (i + j) * Iso.HH - annexSheet.Size * Iso.HH - h * 0.4;
            ClampAnnex();
        }

        /// <summary>The place whose sign is under a point of the picture, or -1.</summary>
        /// <summary>The room that the bubble under a point of the picture leads to ("entrance:2"), or null.</summary>
        public static string AnnexEnterAt(Point at)
        {
            foreach (KeyValuePair<Rectangle, string> e in annexEnters) if (e.Key.Contains(at)) return e.Value;
            return null;
        }

        public static int AnnexSignAt(Point at)
        {
            foreach (KeyValuePair<Rectangle, int> s in annexSigns) if (s.Key.Contains(at)) return s.Value;
            return -1;
        }

        static Sprite AnnexSprite(string key, Func<Sprite> make) { return GetSprite("ax:" + key, make, true); }

        static void Stamp(Px p, Sprite s, int x, int y) { p.G.DrawImageUnscaled(s.Bmp, x - s.Ax, y - s.Ay); }

        /// <summary>A thing that stands on its box, drawn with a sprite whose origin is the near-left corner (I0, J0) of the box.</summary>
        static Item Standing(Iso g, ItemKind kind, AnnexThing t, Sprite s, Action<Px> after)
        {
            int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
            Sprite sp = s;
            return Mk(kind, new Box3(t.I0, t.I1, t.J0, t.J1, 0, t.Height), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height,
                delegate(Px q) { Stamp(q, sp, x, y); if (after != null) after(q); });
        }

        /// <summary>Something that moves, with its box in tiles and the room its picture needs on the screen (pixels).</summary>
        static Item MovingItem(Iso g, ItemKind kind, double i0, double i1, double j0, double j1, double z0, double z1, int margin, Action<Px> draw)
        {
            Box3 b = new Box3(i0, i1, j0, j1, z0, z1);
            return Mk(kind, b, g.X(i0, j1) - margin, g.Y(i0, j0, z1) - margin, g.X(i1, j0) + margin, g.Y(i1, j1, z0) + margin, draw);
        }

        /// <summary>Light and smoke that float over everything.</summary>
        static Item Over(Iso g, double i, double j, double z, int margin, Action<Px> draw)
        {
            return Mk(ItemKind.Floating, Box3.Around(i, j, 0.1, 0.1, z, z + 1), g.X(i, j) - margin, g.Y(i, j, z) - margin, g.X(i, j) + margin, g.Y(i, j, z) + margin, draw);
        }

        /// <summary>One puff of smoke or steam: a few soft squares.</summary>
        static void Puff(Px p, int x, int y, int r, int rgb, int alpha) { PuffOf(p, x, y, r, Pal.Shift(rgb), Pal.Shift(Pal.Light(rgb, 0.35)), alpha); }

        /// <summary>Smoke that a fire lights from below keeps its colour whatever the hour.</summary>
        static void LitPuff(Px p, int x, int y, int r, int rgb, int alpha) { PuffOf(p, x, y, r, rgb, Pal.Light(rgb, 0.35), alpha); }

        static void PuffOf(Px p, int x, int y, int r, int c, int top, int alpha)
        {
            if (alpha <= 4 || r < 1) return;
            p.RA(x - r, y - r / 2, r * 2, r, c, alpha);
            p.RA(x - r * 2 / 3, y - r * 3 / 4, r * 4 / 3, r * 3 / 2, c, alpha);
            p.RA(x - r / 3, y - r, r * 2 / 3, r / 2 + 1, c, alpha);
            p.RA(x - r / 2, y - r * 2 / 3, r, r / 3 + 1, top, alpha);
        }

        // ---------- the signs on walls ----------

        /// <summary>A board on a face that looks towards +v, wide enough for its word: put into the scene before it is rendered, lettered afterwards with SignText.</summary>
        static void SignBoard(RayScene s, RMat board, string text, double mid, double v, double zTop)
        {
            double half = PixelFont.Width(text) + 4;
            s.Box(board, mid - half, mid + half, v - 1.0, v, zTop - 8, zTop + 1);
        }

        static void SignText(Sprite sp, string text, double mid, double v, double zTop, int rgb)
        {
            FaceText(sp, text, mid - PixelFont.Width(text) + 1, v + 0.2, zTop - 1, rgb, 2, false);
        }

        // ---------- the picture ----------

        public static void DrawAnnex(Px p, AnimFrame f)
        {
            int step = (int)(f.Hour * 4.0);
            Pal.Level = f.Level; Pal.Warmth = f.Warmth;
            if (step != cacheStep) cacheStep = step;
            frameWatch.Reset(); frameWatch.Start();
            ClampAnnex();
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double z = AnnexScale;
            int bw = (int)Math.Ceiling(clip.Width / z), bh = (int)Math.Ceiling(clip.Height / z);
            int ox = (int)Math.Round(bw / 2.0 - annexPanX), oy = (int)Math.Round(bh / 2.0 - annexSheet.Size * Iso.HH - annexPanY);
            double seconds = f.Hour * 3600.0;
            if (annexBuf == null || annexBuf.Width != bw || annexBuf.Height != bh) { if (annexBuf != null) annexBuf.Dispose(); annexBuf = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb); }
            using (Graphics bg = Graphics.FromImage(annexBuf))
            using (Px bp = new Px(bg))
            {
                bg.Clear(Color.FromArgb(unchecked((int)0xFF000000) | Pal.C(Ramp.Grass, 1)));
                Iso g = new Iso(bp, ox, oy);
                Sprite ground = AnnexGroundSprite();
                if (annexSheet.Id == "sea") SeaBackdrop(g);
                bg.DrawImageUnscaled(ground.Bmp, ox - ground.Ax, oy - ground.Ay);
                if (AnnexIsMain) AnnexGroundLive(bp, g, seconds, f);
                else if (annexSheet.Id == "sites") SitesGroundLive(bp, g, seconds, f);
                else if (annexSheet.Id == "sea") SeaGroundLive(bp, g, seconds, f, bw, bh);
                else if (annexSheet.Id == "zoo") ZooGroundLive(bp, g, seconds);
                List<Item> items = new List<Item>();
                annexHeads.Clear();
                if (AnnexIsMain)
                {
                    foreach (AnnexThing t in AnnexMap.Things)
                    {
                        if (t.Kind < 20) SquareThing(items, g, t, seconds, f);
                        else if (t.Kind < 40) StationThing(items, g, t, seconds, f);
                        else if (t.Kind < 60) WorksThing(items, g, t, seconds, f);
                        else BaseThing(items, g, t, seconds, f);
                    }
                    SquareLife(items, g, seconds, f);
                    StationLife(items, g, seconds, f);
                    WorksLife(items, g, seconds, f);
                    BaseLife(items, g, seconds, f);
                    AnnexTraffic(items, g, seconds, f);
                    AnnexWalkers(items, g, seconds, f);
                }
                else AnnexSheetItems(items, g, seconds, f);
                AnnexWoods(items, g);
                sortIn.Clear();
                foreach (Item it in items) sortIn.Add(it);
                DepthSorter.Order(sortIn, sortOut);
                foreach (SortItem it in sortOut) ((Item)it).Draw(bp);
            }
            p.G.SetClip(clip);
            p.G.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            p.G.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            p.G.DrawImage(annexBuf, new Rectangle(clip.X, clip.Y, (int)Math.Round(bw * z), (int)Math.Round(bh * z)), 0, 0, bw, bh, GraphicsUnit.Pixel);
            AnnexSigns(p, f, clip, ox, oy, z);
            AnnexFeelings(p, f, clip, ox, oy, z, seconds);
            Weather(p, f);
            p.G.ResetClip();
        }

        // the name of each place in a bubble over it; a click on it brings the place into view
        static void AnnexSigns(Px p, AnimFrame f, Rectangle clip, int ox, int oy, double z)
        {
            annexSigns.Clear();
            annexEnters.Clear();
            foreach (AnnexThing t in annexSheet.Things)
            {
                if (t.Enter == null) continue;
                int x = clip.X + (int)Math.Round((ox + (t.CentreI - t.CentreJ) * Iso.HW) * z), y = clip.Y + (int)Math.Round((oy + (t.CentreI + t.CentreJ) * Iso.HH - t.Height) * z);
                string text = Loc.T(AnnexEnterName(t));
                int w = PixelFont.Width(text) + 11;
                if (x + w / 2 < clip.X || x - w / 2 > clip.Right || y < clip.Y - 150 || y - 20 > clip.Bottom) continue;
                BubbleOver(p, f, "annexin:" + t.Enter, text, x, y);
                annexEnters.Add(new KeyValuePair<Rectangle, string>(new Rectangle(x - w / 2, y - 19, w, 19), t.Enter));
            }
            for (int place = 0; place < annexSheet.PlaceCount; place++)
            {
                double i, j, h;
                annexSheet.PlaceCentre(place, out i, out j, out h);
                int x = clip.X + (int)Math.Round((ox + (i - j) * Iso.HW) * z), y = clip.Y + (int)Math.Round((oy + (i + j) * Iso.HH - h) * z);
                string text = Loc.T(annexSheet.PlaceName(place));
                int w = PixelFont.Width(text) + 11;
                if (x + w / 2 < clip.X || x - w / 2 > clip.Right || y < clip.Y - 150 || y - 20 > clip.Bottom) continue;
                y = Math.Max(y, clip.Y + 22);                                      // the sign of a tall place stays in the picture while the place is
                x = Math.Max(clip.X + w / 2 + 2, Math.Min(clip.Right - w / 2 - 2, x));
                BubbleOver(p, f, "annex:" + place, text, x, y);
                annexSigns.Add(new KeyValuePair<Rectangle, int>(new Rectangle(x - w / 2, y - 19, w, 19), place));
            }
        }

        // ---------- the traffic and the people ----------

        static void AnnexTraffic(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            for (int k = 0; k < AnnexShow.Cars; k++)
            {
                AnnexCar a = AnnexShow.Car(k, seconds);
                CityCar c = new CityCar();
                c.I = a.I; c.J = a.J; c.Axis = a.Axis; c.Dir = a.Dir; c.Kind = a.Kind; c.Style = a.Style; c.Len = AssetLights.CarLen[a.Kind] / Iso.HW;
                items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, false); }));
            }
        }

        static void AnnexPerson(List<Item> items, Iso g, AnnexMover m, int style, int kind)
        {
            annexHeads.Add(new Head(style, m.I, m.J, 0, 0));
            items.Add(MkAt(g, ItemKind.Walker, m.I, m.J, delegate(Px q) { Citizen(q, style, kind, g.X(m.I, m.J), g.Y(m.I, m.J, 0), m.Di, m.Dj, m.Walked, m.Moving); }));
        }

        static void AnnexWalkers(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            foreach (AnnexWalker w in AnnexPeople.Walkers)
                if (!w.Away(seconds)) AnnexPerson(items, g, w.At(seconds), w.Style, w.Kind);
        }

        // trees beyond the edge of the map, so that it does not end in bare grass
        static void AnnexWoods(List<Item> items, Iso g)
        {
            int size = annexSheet.Size, margin = annexSheet.Margin;
            for (int a = -margin; a < size + margin; a++)
                for (int b = -margin; b < size + margin; b++)
                {
                    if (a >= 0 && b >= 0 && a < size && b < size) continue;
                    if (annexSheet.OnRoad(a + 0.5, b + 0.5) || annexSheet.LaneBeyond(a, b) || b + 1 > annexSheet.ShoreJ || City.Hash(a, b, 517) % 3 == 0) continue;
                    double i = a + 0.3 + (City.Hash(a, b, 518) % 40) / 100.0, j = b + 0.3 + (City.Hash(a, b, 519) % 40) / 100.0;
                    int kind = City.Hash(a, b, 520) % 5 < 2 ? 1 : 0, seed = City.Hash(a, b, 521) % 3;
                    Sprite s = GetSprite("tr:" + kind + ":" + seed, delegate { return MakeTree(kind, seed); }, true);
                    int x = g.X(i, j), y = g.Y(i, j, 0);
                    items.Add(MkAt(g, ItemKind.Tree, i, j, delegate(Px q) { Stamp(q, s, x, y); }));
                }
        }

        // ---------- the ground ----------

        static Sprite AnnexGroundSprite()
        {
            string key = annexSheet.Id + ":" + cacheStep + ":" + Pal.Level.ToString("0.00");
            if (annexGround != null && annexGroundKey == key) return annexGround;
            if (annexGround != null) annexGround.Free();
            int lo = -annexSheet.Margin, hi = annexSheet.Size + annexSheet.Margin;
            Iso g; Graphics gr; Px px;
            Sprite s = NewSprite((lo - hi) * Iso.HW - 4, lo * 2 * Iso.HH - 4, (hi - lo) * Iso.HW + 4, hi * 2 * Iso.HH + 4, out g, out gr, out px);
            g.Ox = s.Ax; g.Oy = s.Ay;
            for (int sum = lo * 2; sum < hi * 2; sum++)
                for (int i = lo; i < hi; i++)
                {
                    int j = sum - i;
                    if (j >= lo && j < hi) AnnexTile(g, px, i, j);
                }
            AnnexRoadMarks(g, px);
            if (AnnexIsMain) AnnexMarks(g, px);
            else if (annexSheet.Id == "sites") SitesMarks(g, px);
            else if (annexSheet.Id == "civic") CivicMarks(g, px);
            else if (annexSheet.Id == "commerce") { DriveMarks(g, px); FuelMarks(g, px); }
            else if (annexSheet.Id == "transport") CoachMarks(g, px);
            else if (annexSheet.Id == "sea") SeaMarks(g, px);
            else if (annexSheet.Id == "zoo") ZooMarks(g, px);
            FinishSprite(s, gr, px);
            annexGround = s; annexGroundKey = key;
            return s;
        }

        static void AnnexTile(Iso g, Px p, int i, int j)
        {
            AnnexGround kind = annexSheet.GroundAt(i, j);
            Ramp ramp = Ramp.Grass; int tone = 2, speck = 1, specks = 7;
            switch (kind)
            {
                case AnnexGround.Road: ramp = Ramp.Asphalt; tone = 1; speck = 2; specks = 4; break;
                case AnnexGround.Pavement: ramp = Ramp.Concrete; tone = 2; speck = 1; specks = 2; break;
                case AnnexGround.Plaza: ramp = ((i + j) & 1) == 0 ? Ramp.Cream : Ramp.Stone; tone = ((i + j) & 1) == 0 ? 2 : 3; speck = tone - 1; specks = 3; break;
                case AnnexGround.PlazaRing: ramp = Ramp.Terra; tone = 2; speck = 3; specks = 6; break;
                case AnnexGround.Concrete: ramp = Ramp.Concrete; tone = 1; speck = 0; specks = 4; break;
                case AnnexGround.Gravel: ramp = Ramp.Stone; tone = 1; speck = 2; specks = 26; break;
                case AnnexGround.Dirt: ramp = Ramp.Sand; tone = 0; speck = 1; specks = 14; break;
                case AnnexGround.Asphalt: ramp = Ramp.Asphalt; tone = 2; speck = 3; specks = 4; break;
                case AnnexGround.Trench: ramp = Ramp.Dark; tone = 1; speck = 2; specks = 6; break;
                case AnnexGround.Drill: ramp = Ramp.Sand; tone = 1; speck = 2; specks = 12; break;
                case AnnexGround.Water: ramp = Ramp.Sea; tone = 2; speck = 3; specks = 3; break;
                case AnnexGround.Deck: ramp = ((i + j) & 1) == 0 ? Ramp.Cream : Ramp.Stone; tone = 3; speck = 2; specks = 2; break;
                case AnnexGround.Court: ramp = Ramp.Blue; tone = ((i / 3 + j / 3) & 1) == 0 ? 1 : 2; speck = 0; specks = 3; break;
                case AnnexGround.Path: ramp = Ramp.Sand; tone = 3; speck = 2; specks = 4; break;
                case AnnexGround.Lawn: ramp = Ramp.Grass; tone = ((i / 2 + j) & 1) == 0 ? 2 : 3; speck = 1; specks = 8; break;
                case AnnexGround.Savanna: ramp = Ramp.Sand; tone = City.Hash(i / 3, j / 3, 29) % 3 == 0 ? 1 : 2; speck = City.Hash(i, j, 31) % 2 == 0 ? 3 : 0; specks = 11; break;
                case AnnexGround.Sand: ramp = Ramp.Sand; tone = 3; speck = 2; specks = 9; break;
                case AnnexGround.Ice: ramp = Ramp.White; tone = City.Hash(i / 2, j / 2, 37) % 4 == 0 ? 2 : 3; speck = 1; specks = 3; break;
                default: tone = City.Hash(i, j, 23) % 6 == 0 ? 1 : 2; speck = 3; specks = 6; break;
            }
            if (annexSheet.Id == "zoo") ZooTile(i, j, ref kind, ref ramp, ref tone, ref speck, ref specks);
            g.Top(i, j, 0, 1, 1, Pal.C(ramp, tone));
            int c = Pal.C(ramp, speck);
            for (int k = 0; k < specks; k++)
            {
                double a = (City.Hash(i * 31 + k, j, 41) % 100) / 100.0, b = (City.Hash(i, j * 17 + k, 43) % 100) / 100.0;
                p.R(g.X(i + a, j + b), g.Y(i + a, j + b, 0), kind == AnnexGround.Grass ? 1 : 2, 1, c);
            }
            if (kind == AnnexGround.Pavement || kind == AnnexGround.Concrete || kind == AnnexGround.Deck || kind == AnnexGround.Path)
            {
                Point n = g.Pt(i, j, 0), e = g.Pt(i + 1, j, 0), w = g.Pt(i, j + 1, 0);
                int joint = Pal.C(ramp, tone - 1);
                g.Line(n.X, n.Y, e.X, e.Y, joint, 1); g.Line(n.X, n.Y, w.X, w.Y, joint, 1);
            }
        }

        // what is painted on the ground: the lines of the roads and their crossings, the kerbs, the landing place, the edges of the pad
        // the lines of the two crossing roads of the map shown: the dashes, the zebra stripes and the kerbs
        static void AnnexRoadMarks(Iso g, Px p)
        {
            int white = Pal.C(Ramp.White, 2), kerb = Pal.C(Ramp.Concrete, 3);
            double a0 = annexSheet.RoadA, b0 = annexSheet.RoadB, lo = -annexSheet.Margin, hi = annexSheet.Size + annexSheet.Margin, mid = (a0 + b0) / 2, shore = Math.Min(hi, annexSheet.ShoreJ);
            Action<double, double, double, double, int> flat = delegate(double i0, double j0, double i1, double j1, int rgb)
            {
                g.Poly(rgb, g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            };
            for (double a = lo; a < hi; a += 1)
            {
                if (a > a0 - 2.4 && a < b0 + 1.4) continue;
                flat(a + 0.15, mid - 0.03, a + 0.65, mid + 0.03, white);
                if (a + 0.65 < shore) flat(mid - 0.03, a + 0.15, mid + 0.03, a + 0.65, white);
            }
            // zebra stripes on the four ways into the crossing
            for (double s = a0 + 0.12; s < b0 - 0.1; s += 0.34)
            {
                flat(a0 - 0.85, s, a0 - 0.15, s + 0.17, white);
                flat(b0 + 0.15, s, b0 + 0.85, s + 0.17, white);
                flat(s, a0 - 0.85, s + 0.17, a0 - 0.15, white);
                flat(s, b0 + 0.15, s + 0.17, b0 + 0.85, white);
            }
            foreach (double edge in new[] { a0, b0 })
            {
                foreach (double[] span in new[] { new[] { lo, a0 }, new[] { b0, hi } })
                {
                    Point a = g.Pt(span[0], edge, 0), b = g.Pt(span[1], edge, 0), c = g.Pt(edge, span[0], 0), d = g.Pt(edge, Math.Min(shore, span[1]), 0);
                    g.Line(a.X, a.Y, b.X, b.Y, kerb, 1); g.Line(c.X, c.Y, d.X, d.Y, kerb, 1);
                }
            }
        }

        // what is painted on the ground of the first map: the edges of the pad, the landing place, the bays
        static void AnnexMarks(Iso g, Px p)
        {
            int white = Pal.C(Ramp.White, 2), yellow = Pal.C(Ramp.Yellow, 2);
            Action<double, double, double, double, int> flat = delegate(double i0, double j0, double i1, double j1, int rgb)
            {
                g.Poly(rgb, g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            };
            // the pad: a yellow line round it and the dark lips of the flame trench
            Action<double, double, double, double, int> frame = delegate(double i0, double j0, double i1, double j1, int rgb)
            {
                Point a = g.Pt(i0, j0, 0), b = g.Pt(i1, j0, 0), c = g.Pt(i1, j1, 0), d = g.Pt(i0, j1, 0);
                g.Line(a.X, a.Y, b.X, b.Y, rgb, 2); g.Line(b.X, b.Y, c.X, c.Y, rgb, 2); g.Line(c.X, c.Y, d.X, d.Y, rgb, 2); g.Line(d.X, d.Y, a.X, a.Y, rgb, 2);
            };
            frame(10.15, 8.15, 18.85, 15.85, yellow);
            frame(14, 12, 15, 18, Pal.C(Ramp.Concrete, 3));
            for (double j = 12.2; j < 17.8; j += 0.5) flat(14.15, j, 14.85, j + 0.12, Pal.C(Ramp.Dark, 3));
            foreach (double side in new[] { -0.55, 0.55 })                            // the two tracks of the crawler
                for (double i = 6.4; i < 13.4; i += 0.35) flat(i, AnnexMap.PadJ + side - 0.12, i + 0.18, AnnexMap.PadJ + side + 0.12, Pal.C(Ramp.Stone, 0));
            // the landing place: a ring and an H
            for (int k = 0; k < 72; k++)
            {
                double a0 = k * Math.PI / 36, a1 = (k + 1) * Math.PI / 36;
                Point a = g.Pt(AnnexMap.HeliI + Math.Cos(a0) * AnnexMap.HeliR, AnnexMap.HeliJ + Math.Sin(a0) * AnnexMap.HeliR, 0), b = g.Pt(AnnexMap.HeliI + Math.Cos(a1) * AnnexMap.HeliR, AnnexMap.HeliJ + Math.Sin(a1) * AnnexMap.HeliR, 0);
                g.Line(a.X, a.Y, b.X, b.Y, yellow, 2);
            }
            double hi0 = AnnexMap.HeliI, hj = AnnexMap.HeliJ;
            flat(hi0 - 0.8, hj - 0.9, hi0 - 0.55, hj + 0.9, white); flat(hi0 + 0.55, hj - 0.9, hi0 + 0.8, hj + 0.9, white); flat(hi0 - 0.55, hj - 0.12, hi0 + 0.55, hj + 0.12, white);
            // the bays of the vehicle park
            for (int k = 0; k < 4; k++) flat(26.2, 13.2 + k * 1.5, 28.4, 13.26 + k * 1.5, white);
        }
    }
}
