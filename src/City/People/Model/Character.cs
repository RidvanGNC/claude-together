// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    enum HairStyle { None, Short, Parted, Curly, Bob, Long, Bun, Ponytail, Pigtails }

    /// <summary>One person: the body, the skin, the hair and (see the wardrobe) what is worn. Without clothes it is a plain mannequin.</summary>
    sealed partial class CharacterLook
    {
        public BodyKind Body = BodyKind.Man;
        public int Skin = 1;                  // which of Skins
        public HairStyle Hair = HairStyle.Short;
        public int HairColour = 1;            // which of HairColours
        public int Scarf = -1;                // a scarf in the colour of a side (a game), -1 for none: not a garment, not kept with a saved character
        public int Pack = -1;                 // a pack on the back (a soldier), -1 for none
        public int Trim = -1;                 // the marks on the shoulders of a uniform, -1 for the usual

        public static readonly int[] Skins = { 0xF4D0AC, 0xEBB88C, 0xCC9066, 0xA4704A, 0x7A5036 };
        public static readonly int[] HairColours = { 0x1E1A1C, 0x3A261A, 0x6A4222, 0x9A5A2C, 0xC8963E, 0xE6C878, 0x8C3526, 0x8E8E96, 0xDADADE };

        /// <summary>The mannequin of a body: plain, bald, in its grey under things.</summary>
        public static CharacterLook Bare(BodyKind body)
        {
            CharacterLook l = new CharacterLook();
            l.Body = body; l.Hair = HairStyle.None;
            return l;
        }

        /// <summary>Everything that decides how it looks, in one line: two looks with the same key are drawn alike.</summary>
        public string Key { get { return (int)Body + "." + Wrap(Skin, Skins.Length) + "." + (int)Hair + "." + Wrap(HairColour, HairColours.Length) + WornKey + (Scarf < 0 && Pack < 0 && Trim < 0 ? "" : "+" + Scarf + "," + Pack + "," + Trim); } }

        public int SkinColour { get { return Skins[Wrap(Skin, Skins.Length)]; } }
        public int HairRgb { get { return HairColours[Wrap(HairColour, HairColours.Length)]; } }

        static int Wrap(int k, int n) { return ((k % n) + n) % n; }

        /// <summary>The hair styles a body offers.</summary>
        public static HairStyle[] HairOf(BodyKind body)
        {
            if (body == BodyKind.Man) return new[] { HairStyle.None, HairStyle.Short, HairStyle.Parted, HairStyle.Curly };
            if (body == BodyKind.Woman) return new[] { HairStyle.Short, HairStyle.Bob, HairStyle.Long, HairStyle.Bun, HairStyle.Ponytail, HairStyle.Curly };
            return new[] { HairStyle.Short, HairStyle.Parted, HairStyle.Curly, HairStyle.Bob, HairStyle.Pigtails };
        }
    }
}
