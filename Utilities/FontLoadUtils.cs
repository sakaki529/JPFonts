using JPFonts.ID;
using ReLogic.Content;
using ReLogic.Graphics;
using static Terraria.ModLoader.ModContent;

namespace JPFonts.Utilities
{
    // ---------------------------------------------------------------------
    /// <summary>
    /// Utility class to support loading fonts.
    /// </summary>
    // ---------------------------------------------------------------------
    public static class FontLoadUtils
    {
        private const AssetRequestMode LoadMode = AssetRequestMode.ImmediateLoad;

        // ---------------------------------------------------------------------
        /// <summary>
        /// Load font asset from vanilla font directory.
        /// </summary>
        /// <param name="name"> Font file name </param>
        /// <returns> Asset that wraps vanilla font </returns>
        // ---------------------------------------------------------------------
        public static Asset<DynamicSpriteFont> GetVanillaFont(string name)
        {
            return Request<DynamicSpriteFont>($"{FontPath.Vanilla}{name}", LoadMode);
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Load font asset from own font directory.
        /// </summary>
        /// <param name="name"> Font file name </param>
        /// <returns> Asset that wraps modded font </returns>
        // ---------------------------------------------------------------------
        public static Asset<DynamicSpriteFont> GetModFont(string name)
        {
            return Request<DynamicSpriteFont>($"{FontPath.Japanese}{name}", LoadMode);
        }
    }
}
