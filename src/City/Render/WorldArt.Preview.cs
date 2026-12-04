// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace ClaudeTogether
{
    // The pictures of assets for the asset manager: a recipe asset is painted (as the city paints it), a PNG asset is read from the assets folder of the user.
    static partial class WorldArt
    {
        /// <summary>A building of a sample size, to show the kind of building (the city has many sizes of each).</summary>
        static CityBuilding SampleBuilding(int kind)
        {
            CityBuilding b = new CityBuilding();
            b.Kind = kind; b.I0 = 0; b.J0 = 0; b.W = 3.4; b.D = 2.8; b.Floors = 3; b.FloorH = 12; b.Wall = 0xC8765A; b.Roof = 0x4A4658; b.Trim = 0xF2EEE6; b.Seed = 5;
            switch (kind)
            {
                case 0: b.Floors = 2; b.W = 2.6; b.D = 2.2; break;
                case 1: b.Floors = 5; b.Wall = 0x7A6E8A; break;
                case 2: b.Floors = 6; b.Wall = 0x9AA6B4; break;
                case 3: b.Floors = 2; b.Wall = 0xC7A58A; b.W = 4.4; break;
                case 4: b.Floors = 3; b.Name = null; b.W = 4.6; b.D = 3.4; break;
                case 5: b.Floors = 2; b.Wall = 0xD8D2C0; b.W = 4.0; break;
                case 6: b.Floors = 2; b.Wall = 0xE8E4D8; b.W = 3.6; b.D = 3.6; break;
                case 7: b.Floors = 3; b.Wall = 0x8A9AB0; break;
                case 8: case 9: b.Floors = 1; b.W = 3.0; b.D = 2.4; break;
                case 10: b.Floors = 6; b.Wall = 0xA89C8A; break;
                case 11: b.Floors = 12; b.W = 2.6; b.D = 2.6; b.Wall = 0x6A8AA8; break;
                case 12: b.Floors = 1; b.W = 3.2; b.D = 2.6; break;
                case 13: b.Floors = 1; b.W = 1.0; b.D = 3.0; break;
                case 14: b.Floors = 5; b.FloorH = 9; b.W = 3.0; b.D = 2.6; break;
                case 15: b.Floors = 4; b.FloorH = 14; b.W = 6.0; b.D = 5.0; break;
                case 16: b.Floors = 6; b.FloorH = 9; b.W = 4.6; b.D = 3.6; break;
                case 18: b.Floors = 3; b.W = 4.4; b.D = 3.4; break;
                case 20: b.Floors = 2; b.FloorH = 14; b.W = 4.6; b.D = 3.0; break;
                case 21: b.Floors = 1; b.FloorH = 22; b.W = 3.4; b.D = 3.0; break;
                case 22: b.Floors = 2; b.FloorH = 14; b.W = 4.6; b.D = 3.2; break;
                case 31: b.Floors = 1; b.FloorH = 20; b.W = 4.4; b.D = 3.0; break;
                case 29: b.Floors = 1; b.FloorH = 64; b.W = 22; b.D = 8.45; b.Wall = 0xE6E8EA; break;
                case 30: b.Floors = 1; b.FloorH = 22; b.W = 10; b.D = 2; b.Wall = 0xE6E8EA; break;
                case 23: b.Floors = 5; b.FloorH = 10; b.W = 4.8; b.D = 3.7; break;
                case 24: b.Floors = 2; b.W = 3.8; b.D = 3.0; break;
                case 25: b.Floors = 2; b.FloorH = 15; b.W = 4.8; b.D = 3.9; break;
                case 26: b.Floors = 1; b.FloorH = 18; b.W = 12; b.D = 3; break;
                case 27: b.Floors = 1; b.FloorH = 78; b.W = 2; b.D = 2; break;
                case 28: b.Floors = 1; b.FloorH = 22; b.W = 6; b.D = 3; break;
            }
            b.DoorI = b.I0 + b.W / 2;
            return b;
        }

        static Bitmap GroundPreview(string name)
        {
            Dictionary<string, int> col = new Dictionary<string, int>();
            int rgb = 0x5F9C48;
            switch (name)
            {
                case "road": case "parking": rgb = Pal.C(Ramp.Asphalt, 1); break;
                case "sidewalk": case "walk": case "boardwalk": rgb = Pal.C(Ramp.Concrete, 2); break;
                case "path": case "plaza": rgb = Pal.C(Ramp.Cream, 2); break;
                case "water": rgb = Pal.C(Ramp.Water, 2); break;
                case "sea": rgb = Pal.C(Ramp.Sea, 2); break;
                case "sand": rgb = Pal.C(Ramp.Sand, 2); break;
                case "wet-sand": rgb = Pal.C(Ramp.Sand, 1); break;
                case "rock": rgb = Pal.C(Ramp.Stone, 1); break;
                case "dirt": case "pit": rgb = Pal.C(Ramp.Wood, 2); break;
                case "slab": rgb = Pal.C(Ramp.Concrete, 1); break;
                case "tram": rgb = Pal.C(Ramp.Stone, 2); break;
                case "court": rgb = 0xC4673E; break;
                default: rgb = Pal.C(name == "flowers" ? Ramp.Leaf : Ramp.Grass, 2); break;
            }
            Bitmap bmp = new Bitmap(60, 36, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                for (int r = 0; r < 24; r++)
                {
                    int hw = r < 12 ? 2 * r + 2 : 2 * (23 - r) + 2;
                    p.R(30 - hw, 6 + r, hw * 2, 1, rgb);
                }
            }
            return bmp;
        }

        static Bitmap FromSprite(Sprite sp) { return sp == null ? null : sp.Bmp; }

        /// <summary>The picture of one view of an asset (a new bitmap the caller owns), or null when there is none yet.</summary>
        public static Bitmap AssetPicture(AssetDef d, ViewDir dir)
        {
            try
            {
                AssetView v = d.ViewOf(dir);
                if (d.Source == AssetSource.Png || (v != null && v.MirrorOf < 0 && v.Ref.EndsWith(".png", StringComparison.OrdinalIgnoreCase)))
                {
                    if (v == null)
                    {
                        if (dir == ViewDir.MinusI) return Flip(AssetPicture(d, ViewDir.PlusI));
                        if (dir == ViewDir.MinusJ) return Flip(AssetPicture(d, ViewDir.PlusJ));
                        return null;
                    }
                    if (v.MirrorOf >= 0) return Flip(AssetPicture(d, (ViewDir)v.MirrorOf));
                    string path = Path.Combine(AssetRegistry.Current.UserFolder, v.Ref);
                    if (!File.Exists(path)) return null;
                    using (Image im = Image.FromFile(path)) return new Bitmap(im);
                }
                if (v != null && v.MirrorOf >= 0) return Flip(AssetPicture(d, (ViewDir)v.MirrorOf));
                if (dir == ViewDir.MinusI) return Flip(AssetPicture(d, ViewDir.PlusI));
                if (dir == ViewDir.MinusJ) return Flip(AssetPicture(d, ViewDir.PlusJ));
                return RecipePicture(d);
            }
            catch (Exception) { return null; }
        }

        static Bitmap Flip(Bitmap b) { if (b != null) b.RotateFlip(RotateFlipType.RotateNoneFlipX); return b; }

        static Bitmap RecipePicture(AssetDef d)
        {
            int k = d.LegacyKind;
            InteriorPiece piece = AssetInteriors.Of(d);
            if (piece != null) return RoomPiecePicture(piece);
            switch (d.LegacyTable)
            {
                case "prop":
                    if (k == 48 || k == 40) return null;
                    return FromSprite(MakeProp(k, 0));
                case "tree": return FromSprite(MakeTree(k, 0));
                case "car": return FromSprite(MakeCar(k, 0, 0, 1, false, false));
                case "aircraft": return FromSprite(MakeAircraft(k, 0, 2, 0, true, true));
                case "building": return FromSprite(MakeBuilding(SampleBuilding(k)));
                case "ground": return GroundPreview(d.Id.Substring(d.Id.IndexOf('.') + 1));
                case "special":
                    if (k == 0 || k == 1 || k == 5) return FromSprite(PaintChunk(TerrainOf(), k == 0 ? 1 : (k == 1 ? -1 : 0), -5));
                    if (k == 3) return FromSprite(MakeTram(0));
                    if (k == 4)
                    {
                        Bitmap bmp = new Bitmap(40, 50, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                        using (Graphics g = Graphics.FromImage(bmp)) using (Px p = new Px(g)) Citizen(p, 12345, 0, 20, 44, 0, 1, 0, false);
                        return bmp;
                    }
                    return null;
            }
            return null;
        }
    }
}
