using BepInEx.Configuration;

namespace MinimalQoL;

internal static class ModConfig
{
    internal static ConfigEntry<bool> FreeNeedolin = null!;
    internal static ConfigEntry<bool> FreeSprint = null!;
    internal static ConfigEntry<bool> FreeClawline = null!;
    internal static ConfigEntry<bool> AlwaysMagnet = null!;
    internal static ConfigEntry<bool> AlwaysCompass = null!;
    internal static ConfigEntry<bool> DebugSilk = null!;

    internal static void Bind(ConfigFile config)
    {
        FreeNeedolin = config.Bind("Silk", "FreeNeedolin", true, "The Needolin does not consume silk");
        FreeSprint = config.Bind("Silk", "FreeSprint", true, "Silkspeed Anklets do not consume silk");
        FreeClawline = config.Bind("Silk", "FreeClawline", true, "Clawline does not consume silk");
        AlwaysMagnet = config.Bind("Tools", "AlwaysMagnet", true, "Magnetite Brooch works without being equipped");
        AlwaysCompass = config.Bind("Tools", "AlwaysCompass", true, "Compass works without being equipped");
        DebugSilk = config.Bind("Debug", "DebugSilk", false, "Log every silk consumption");
    }
}
