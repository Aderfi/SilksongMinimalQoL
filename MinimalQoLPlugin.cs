using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace MinimalQoL;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.aderfi.minimalqol")]
[BepInDependency("org.silksong-modding.modmenu", BepInDependency.DependencyFlags.SoftDependency)]
public partial class MinimalQoLPlugin : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;

    private void Awake()
    {
        Log = Logger;
        ModConfig.Bind(Config);
        new Harmony(Id).PatchAll();
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
