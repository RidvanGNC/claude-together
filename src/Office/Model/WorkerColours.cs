// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.

namespace ClaudeTogether
{
    /// <summary>
    /// What a worker looks like by its number (which comes from the account's name): skin, hair, shirt, trousers and whether the hair is long. The office floor
    /// draws its workers with these, and the same colours go with a worker into the city.
    /// </summary>
    static class WorkerColours
    {
        static readonly int[] Skins = { 0xF2C9A0, 0xE0A87C, 0xB97A57, 0x8A5A3C };
        static readonly int[] Hairs = { 0x2B2118, 0x5A3A1E, 0xA8652B, 0xD9B25B, 0x1C1C24, 0x8C3B2E };
        static readonly int[] Shirts = { 0xD97757, 0x4C8DD6, 0x58B97B, 0xB58CF2, 0xE0C060, 0xE0617A, 0x6BB5C9, 0x9AA5B8 };
        static readonly int[] Trousers = { 0x2F3A55, 0x3C3C46, 0x5A4632, 0x2C4A3E };

        public static void Of(int style, out int skin, out int hair, out int shirt, out int trousers, out bool longHair)
        {
            skin = Skins[(style >> 3) % Skins.Length];
            hair = Hairs[(style >> 6) % Hairs.Length];
            shirt = Shirts[(style >> 10) % Shirts.Length];
            trousers = Trousers[(style >> 14) % Trousers.Length];
            longHair = ((style >> 17) & 1) == 1;
        }
    }
}
