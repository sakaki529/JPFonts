using JPFonts.Utilities;
using System;
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace JPFonts.Common.Configs
{
    public class FontConfig : ModConfig
    {
        public event EventHandler OnSaveConfig;

        public override ConfigScope Mode => ConfigScope.ClientSide;

        [DefaultValue(true)]
        public bool UseKanamojiFonts { get; set; } = true;

        public override void OnLoaded()
        {
            JPFonts.Instance.FontConfig = this;

            var detourMethod = ReflectionUtils.FindMethod(typeof(ConfigManager), "Save");
            MonoModHooks.Add(detourMethod, OnSave);
        }

        private delegate void orig_SaveConfig(ModConfig config);

        private void OnSave(orig_SaveConfig orig, ModConfig config)
        {
            orig(config);
            if (config is FontConfig translationConfig)
            {
                // Set and pass a config in args because current instance has pre save values.
                JPFonts.Instance.FontConfig = translationConfig;
                OnSaveConfig(translationConfig, EventArgs.Empty);
            }
        }
    }
}
