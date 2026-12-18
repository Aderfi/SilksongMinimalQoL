using HarmonyLib;

namespace MinimalQoL.Patches;

[HarmonyPatch(typeof(CurrencyObjectBase), nameof(CurrencyObjectBase.MagnetToolIsEquipped))]
internal static class MagnetiteAlways
{
    static void Postfix(CurrencyObjectBase __instance, ref bool __result)
    {
        if (!ModConfig.AlwaysMagnet.Value || !__instance.hasMagnetTool) return;
        if (ToolRules.IsUsable(__instance.magnetTool)) __result = true;
    }
}