// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Pictures for looking at the art of the homes (tools/dev/homekit.ps1): a sheet of one piece in all its looks and four directions with people on it,
    // a flat or an entrance with somebody at every place. Drawn exactly as a room is drawn, only into a bitmap of its own.
    static partial class WorldArt
    {
        sealed class PreviewLife : InteriorLife
        {
            public PreviewLife(Interior r) : base(r, 1) { }
            protected override void Think(double dt, double hour) { }
            protected override void Act(RoomPerson p, double dt, double hour) { }
            public void Use(RoomSpot s, int style) { Staff(0, style, s); }
            public void Stand(double i, double j, Heading face, int style)
            {
                RoomPerson p = new RoomPerson(); p.Id = 5000 + People.Count; p.Style = style; p.I = i; p.J = j; p.Face = face; p.Arrived = true;
                People.Add(p);
            }
        }

        /// <summary>
        /// what: "piece:&lt;kind&gt;", "flat:&lt;key&gt;" or "entrance:&lt;design&gt;". theme: the colours (-1 keeps the flat's own). people: 0 nobody, 1 one standing for size,
        /// 2 somebody at every place. zoom: how many screen pixels for one picture pixel.
        /// </summary>
        public static Bitmap HomePreview(string what, int theme, double hour, int people, int zoom)
        {
            string[] w = what.Split(':');
            int number = w.Length > 1 ? int.Parse(w[1], System.Globalization.CultureInfo.InvariantCulture) : 0;
            PreviewLife life;
            if (w[0] == "piece") life = PieceRoom(number, people);
            else if (w[0] == "windows") life = new PreviewLife(WindowShowroom(number));          // WorldArt.HomeWindows.cs
            else if (w[0] == "garage") life = new PreviewLife(GarageInterior.Make(number));      // garages share the windows of homes
            else if (w[0] == "kitchen") life = KitchenPreview(number, people);      // a test kitchen with the wall things (WorldArt.Pieces.KitchenWall.cs)
            else if (w[0] == "wall")
                // wall:<kind>:<low cm>:<top cm>:<width cm>: the thing on both far walls with the seeds 0 to 11
                life = WallRoom(number, double.Parse(w[2], System.Globalization.CultureInfo.InvariantCulture), double.Parse(w[3], System.Globalization.CultureInfo.InvariantCulture),
                                double.Parse(w[4], System.Globalization.CultureInfo.InvariantCulture), people);
            else
            {
                Interior r = w[0] == "entrance" ? HomeInterior.Entrance(number) : HomeInterior.Flat(number);
                life = new PreviewLife(r);
                if (people == 1) life.Stand(r.W / 2.0, r.D / 2.0, Heading.South, 3);
                if (people == 2)
                {
                    int k = 0;
                    foreach (RoomSpot s in r.Spots) if (s.Group != "door") life.Use(s, 17 * ++k);
                }
            }
            HomeLayout lay = life.Room.Data as HomeLayout;
            if (lay != null && theme >= 0) lay.Theme = theme;
            return PreviewPicture(life, hour, Math.Max(1, zoom));
        }

        static PreviewLife WallRoom(int kind, double lowCm, double topCm, double widthCm, int people)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Home; r.Variant = 9500 + kind; r.W = 8; r.D = 8;
            HomeLayout lay = new HomeLayout(); r.Data = lay;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Living; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            double wide = HomeScale.Tiles(widthCm);
            for (int k = 0; k < 12; k++)
            {
                double a = 0.35 + (k % 6) * 1.25;
                r.Wall(kind, k < 6, a, a + wide, HomeScale.Px(lowCm), HomeScale.Px(topCm)).Seed = k;
            }
            PreviewLife life = new PreviewLife(r);
            if (people >= 1) life.Stand(1.2, 1.1, Heading.South, 3);
            return life;
        }

        static PreviewLife PieceRoom(int kind, int people)
        {
            HomePiece piece = HomePieces.Get(kind);
            if (piece == null) throw new ArgumentException("no piece " + kind);
            double di, dj;
            HomePieces.Footprint(piece, Heading.South, out di, out dj);
            double cell = Math.Ceiling(Math.Max(di, dj) + 1.6);
            int rows = Math.Min(6, Math.Max(1, piece.Variants));
            Interior r = new Interior();
            r.Kind = InteriorKind.Home; r.Variant = 9000 + kind; r.W = (int)cell * 4; r.D = (int)cell * rows;
            HomeLayout lay = new HomeLayout(); r.Data = lay;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Living; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            PreviewLife life = new PreviewLife(r);
            Heading[] fronts = { Heading.South, Heading.East, Heading.North, Heading.West };
            for (int row = 0; row < rows; row++)
                for (int col = 0; col < 4; col++)
                {
                    HomePieces.Footprint(piece, fronts[col], out di, out dj);
                    double i = col * cell + (cell - di) / 2, j = row * cell + (cell - dj) / 2;
                    int spots = r.Spots.Count;
                    HomePieces.Put(r, kind, i, j, fronts[col], row);
                    if (people == 2) for (int k = spots; k < r.Spots.Count; k++) life.Use(r.Spots[k], 17 * (k + 1));
                    if (people >= 1) life.Stand(col * cell + cell - 0.35, row * cell + 0.45, Heading.South, 3);
                }
            return life;
        }

        static Bitmap PreviewPicture(InteriorLife life, double hour, int zoom)
        {
            Interior r = life.Room;
            AnimFrame f = new AnimFrame();
            f.Now = new DateTime(2026, 6, 15).AddHours(hour); f.Hour = hour; f.Level = hour >= 7 && hour < 19 ? 1 : 0.3; f.Ms = 5000;
            double keepLevel = Pal.Level, keepWarm = Pal.Warmth;
            string keepLight = roomLight;
            bool evening = f.Level < 0.55;
            Pal.Level = evening ? 0.88 : 1.0; Pal.Warmth = evening ? 0.35 : 0;
            roomLight = evening ? "n" : "d";
            try
            {
                roomShells.Remove(r.Kind.ToString() + r.Variant + roomLight);
                int bw = (r.W + r.D) * Iso.HW + 32, bh = (r.W + r.D) * Iso.HH + WallH + 56;
                using (Bitmap buf = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb))
                {
                    using (Graphics bg = Graphics.FromImage(buf))
                    using (Px bp = new Px(bg))
                    {
                        bg.Clear(Color.FromArgb(255, 0x1C, 0x1E, 0x2A));
                        Iso g = new Iso(bp, r.D * Iso.HW + 16, WallH + 32);
                        Sprite shell = RoomShell(r);
                        bg.DrawImageUnscaled(shell.Bmp, g.Ox - shell.Ax, g.Oy - shell.Ay);
                        StyleOf(r).Live(bp, g, life, f);
                        List<Item> items = new List<Item>();
                        foreach (RoomThing t in r.Things) AddThing(items, g, life, t, f);
                        if (!StyleOf(r).NearWalls(items, g, life, 0)) AddNearWalls(items, g, life, 0);
                        foreach (RoomPerson person in life.People) AddPerson(items, g, life, person, f);
                        List<SortItem> unsorted = new List<SortItem>(), sorted = new List<SortItem>();
                        foreach (Item it in items) unsorted.Add(it);
                        DepthSorter.Order(unsorted, sorted);
                        foreach (SortItem it in sorted) ((Item)it).Draw(bp);
                    }
                    Bitmap big = new Bitmap(bw * zoom, bh * zoom, PixelFormat.Format32bppPArgb);
                    using (Graphics gr = Graphics.FromImage(big))
                    {
                        gr.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                        gr.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                        gr.DrawImage(buf, new Rectangle(0, 0, big.Width, big.Height), 0, 0, bw, bh, GraphicsUnit.Pixel);
                    }
                    roomShells.Remove(r.Kind.ToString() + r.Variant + roomLight);
                    return big;
                }
            }
            finally { Pal.Level = keepLevel; Pal.Warmth = keepWarm; roomLight = keepLight; }
        }
    }
}
