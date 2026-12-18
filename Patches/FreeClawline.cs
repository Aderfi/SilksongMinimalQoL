using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace MinimalQoL.Patches;

[HarmonyPatch]
internal static class FreeClawline
{
    const string FsmName = "Harpoon Dash";
    const string StateName = "Take Control";

#pragma warning disable HARMONIZE004 // False positive: the analyzer does not know TargetMethods
    static IEnumerable<MethodBase> TargetMethods() => SilkActions.ConsumeMethods;
#pragma warning restore HARMONIZE004

    static bool Prefix(FsmStateAction __instance)
    {
        if (!ModConfig.FreeClawline.Value || __instance.Fsm.Name != FsmName || __instance.State.Name != StateName) return true;
        __instance.Finish();
        return false;
    }
}
