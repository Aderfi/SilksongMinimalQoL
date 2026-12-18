using GlobalSettings;
using HarmonyLib;

namespace MinimalQoL.Patches;

[HarmonyPatch]
internal static class AlwaysCompass
{
    [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.IsEquipped), MethodType.Getter), HarmonyPostfix]
    static void Item(ToolItem __instance, ref bool __result) { if (ModConfig.AlwaysCompass.Value && __instance == Gameplay.CompassTool && ToolRules.IsUsable(__instance)) __result = true; }

    [HarmonyPatch(typeof(ToolItemManager.ToolStatus), nameof(ToolItemManager.ToolStatus.IsEquipped), MethodType.Getter), HarmonyPostfix]
    static void Status(ToolItemManager.ToolStatus __instance, ref bool __result) { if (ModConfig.AlwaysCompass.Value && __instance.tool == Gameplay.CompassTool && ToolRules.IsUsable(__instance.tool)) __result = true; }
}