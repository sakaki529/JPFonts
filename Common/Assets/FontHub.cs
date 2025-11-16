using JPFonts.ID;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria.ModLoader;
using static JPFonts.Utilities.FontLoadUtils;

namespace JPFonts.Common.Assets
{
    // ---------------------------------------------------------------------
    /// <summary>
    /// Load and hold font assets.
    /// </summary>
    // ---------------------------------------------------------------------
    [Autoload(true, Side = ModSide.Client)]
    public static class FontHub
    {
        // ---------------------------------------------------------------------
        /// <summary>
        /// Vanilla fonts
        /// </summary>
        // ---------------------------------------------------------------------
        public static class Vanilla
        {
            public static readonly Asset<DynamicSpriteFont> ItemStack = GetVanillaFont(FontNames.ItemStack);

            public static readonly Asset<DynamicSpriteFont> MouseText = GetVanillaFont(FontNames.MouseText);

            public static readonly Asset<DynamicSpriteFont> DeathText = GetVanillaFont(FontNames.DeathText);

            public static readonly Asset<DynamicSpriteFont> CombatText = GetVanillaFont(FontNames.CombatText);

            public static readonly Asset<DynamicSpriteFont> CombatCrit = GetVanillaFont(FontNames.CombatCrit);
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Fonts that contains kanamoji
        /// </summary>
        // ---------------------------------------------------------------------
        public static class Japanese
        {
            public static readonly Asset<DynamicSpriteFont> ItemStack = GetModFont(FontNames.ItemStack);

            public static readonly Asset<DynamicSpriteFont> MouseText = GetModFont(FontNames.MouseText);

            public static readonly Asset<DynamicSpriteFont> DeathText = GetModFont(FontNames.DeathText);

            public static readonly Asset<DynamicSpriteFont> CombatText = GetModFont(FontNames.CombatText);

            public static readonly Asset<DynamicSpriteFont> CombatCrit = GetModFont(FontNames.CombatCrit);
        }
    }
}
