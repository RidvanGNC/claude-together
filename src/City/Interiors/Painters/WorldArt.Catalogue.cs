// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The pictures of the furnishings of the rooms for the asset manager: one example of a piece, drawn alone by the painter of its room, as the room draws it.
    static partial class WorldArt
    {
        const int PieceW = 560, PieceH = 420;

        static InteriorLife PieceLife(InteriorPiece p, int floor)
        {
            switch (p.Room)
            {
                case InteriorKind.Market: return new MarketLife(0, 1);
                case InteriorKind.Library: return new LibraryLife(1);
                case InteriorKind.Mosque: return new MosqueLife(1);
                case InteriorKind.Police: return new PoliceLife(1);
                case InteriorKind.Lobby: return new LobbyLife(1);
                case InteriorKind.Gates: return new GatesLife(1);
                case InteriorKind.Mall: return new MallBuilding(1).Floors[floor];
                case InteriorKind.Hospital: return new HospitalBuilding(1).Floors[floor];
                case InteriorKind.School: return new SchoolLife(1);
                case InteriorKind.Barber: return new BarberLife(1);
                case InteriorKind.Gallery: return new GalleryLife(1);
                case InteriorKind.Restaurant: return new RestaurantLife(floor, 1);
                case InteriorKind.DriveThru: return new DriveLife(1);
                case InteriorKind.FuelShop: return new FuelLife(floor, 1);
                case InteriorKind.Station: return new StationBuilding(1).Floors[floor];
                case InteriorKind.CoachHall: return new CoachHallLife(1);
                case InteriorKind.Pier: return new PierLife(1);
                case InteriorKind.ZooHouse: return new ZooHouseLife(floor, 1);
                case InteriorKind.Changing: return new GymLife(1).Rooms[floor];
                case InteriorKind.Gym:
                    GymLife hall = new GymLife(1);
                    if (p.Kind == GymThing.NetPost)                                         // the net is only there while volleyball is played
                        for (int k = 0; k < 6000 && !hall.NetUp; k++) hall.Step(0.1, 10);
                    return hall;
                default: return new BankLife(1);
            }
        }

        static Bitmap RoomPiecePicture(InteriorPiece p)
        {
            int floor;
            if (AssetInteriors.Find(p, out floor).Count == 0) return null;
            InteriorLife life = PieceLife(p, floor);
            List<RoomThing> group = AssetInteriors.Example(life.Room, p);
            if (group.Count == 0) return null;
            AnimFrame f = new AnimFrame();
            f.Now = new DateTime(2026, 6, 15, 10, 0, 0); f.Hour = 10; f.Level = 1;
            double keepLevel = Pal.Level, keepWarm = Pal.Warmth;
            string keepLight = roomLight;
            Pal.Level = 1.0; Pal.Warmth = 0; roomLight = "d";
            try
            {
                using (Bitmap all = new Bitmap(PieceW, PieceH, PixelFormat.Format32bppPArgb))
                {
                    using (Graphics gr = Graphics.FromImage(all))
                    using (Px px = new Px(gr))
                    {
                        double ci = 0, cj = 0;
                        foreach (RoomThing t in group) { ci += t.CI / group.Count; cj += t.CJ / group.Count; }
                        Iso flat = new Iso(null, 0, 0);
                        Iso g = new Iso(px, PieceW / 2 - flat.X(ci, cj), PieceH * 2 / 3 - flat.Y(ci, cj, 0));
                        List<Item> items = new List<Item>();
                        foreach (RoomThing t in group) AddThing(items, g, life, t, f);
                        List<SortItem> sorted = new List<SortItem>(), unsorted = new List<SortItem>();
                        foreach (Item it in items) unsorted.Add(it);
                        DepthSorter.Order(unsorted, sorted);
                        foreach (SortItem it in sorted) ((Item)it).Draw(px);
                    }
                    return Trimmed(all);
                }
            }
            finally { Pal.Level = keepLevel; Pal.Warmth = keepWarm; roomLight = keepLight; }
        }

        // the part of a picture that has something in it, with a little room round it; null when it is empty
        static Bitmap Trimmed(Bitmap b)
        {
            int x0 = b.Width, y0 = b.Height, x1 = -1, y1 = -1;
            BitmapData data = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                int[] row = new int[b.Width];
                for (int y = 0; y < b.Height; y++)
                {
                    Marshal.Copy(new IntPtr(data.Scan0.ToInt64() + y * data.Stride), row, 0, b.Width);
                    for (int x = 0; x < b.Width; x++)
                        if (((row[x] >> 24) & 255) != 0) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
                }
            }
            finally { b.UnlockBits(data); }
            if (x1 < 0) return null;
            Rectangle part = Rectangle.FromLTRB(Math.Max(0, x0 - 2), Math.Max(0, y0 - 2), Math.Min(b.Width, x1 + 3), Math.Min(b.Height, y1 + 3));
            return b.Clone(part, PixelFormat.Format32bppPArgb);
        }
    }
}
