using JPFonts.Common.Configs;
using Terraria.ModLoader;

namespace JPFonts
{
    public class JPFonts : Mod
	{
        internal static JPFonts Instance { get; private set; }

        public FontConfig FontConfig { get; internal set; }

        public JPFonts()
        {
            Instance = this;
        }

        public override void Unload()
        {
            FontConfig = null;
            Instance = null;
        }
    }
}
