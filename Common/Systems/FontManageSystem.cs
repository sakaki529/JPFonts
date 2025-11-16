using JPFonts.Common.Assets;
using JPFonts.Common.Configs;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace JPFonts.Common.Systems
{
    public class FontManageSystem : ModSystem
    {
        private FontConfig _fontConfig;

        private bool _isUsingKanaFonts;

        public override void PostSetupContent()
        {
            if (Main.dedServ)
            {
                return;
            }

            _fontConfig = JPFonts.Instance.FontConfig;
            _fontConfig.OnSaveConfig += OnSaveConfig;

            SwitchFonts(_fontConfig);
        }

        public override void Unload()
        {
            if (Main.dedServ)
            {
                return;
            }

            _fontConfig.OnSaveConfig -= OnSaveConfig;
            _fontConfig = null;

            SetVanillaFonts();
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Switch fonts according to mod config.
        /// </summary>
        // ---------------------------------------------------------------------
        internal void SwitchFonts(FontConfig config)
        {
            var shouldUseKanaFonts = config.UseKanamojiFonts;
            if (!_isUsingKanaFonts && shouldUseKanaFonts)
            {
                SetJaFonts();
            }
            else if (_isUsingKanaFonts && !shouldUseKanaFonts)
            {
                SetVanillaFonts();
            }
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Set Japanese fonts as current fonts.
        /// </summary>
        // ---------------------------------------------------------------------
        private void SetJaFonts()
        {
            // TODO: How does workshop change fonts?

            FontAssets.ItemStack = FontHub.Japanese.ItemStack;
            FontAssets.MouseText = FontHub.Japanese.MouseText;
            FontAssets.DeathText = FontHub.Japanese.DeathText;
            FontAssets.CombatText[0] = FontHub.Japanese.CombatText;
            FontAssets.CombatText[1] = FontHub.Japanese.CombatCrit;

            _isUsingKanaFonts = true;
        }

        // ---------------------------------------------------------------------
        /// <summary>
        /// Set Vanilla fonts as current fonts.
        /// </summary>
        // ---------------------------------------------------------------------
        private void SetVanillaFonts()
        {
            FontAssets.ItemStack = FontHub.Vanilla.ItemStack;
            FontAssets.MouseText = FontHub.Vanilla.MouseText;
            FontAssets.DeathText = FontHub.Vanilla.DeathText;
            FontAssets.CombatText[0] = FontHub.Vanilla.CombatText;
            FontAssets.CombatText[1] = FontHub.Vanilla.CombatCrit;

            _isUsingKanaFonts = false;
        }

        private void OnSaveConfig(object sender, EventArgs eventArgs)
        {
            if (sender is not FontConfig config)
            {
                return;
            }

            SwitchFonts(config);
        }
    }
}
