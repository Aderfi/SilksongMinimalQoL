using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace MinimalQoL.Patches;

[HarmonyPatch]
internal static class FreeNeedolin
{
    // Sub-FSM from the needolin_play_sub template: PlayMaker leaves its default name.
    const string FsmName = "FSM";

#pragma warning disable HARMONIZE004 // False positive: the analyzer does not know TargetMethods
    static IEnumerable<MethodBase> TargetMethods() => SilkActions.ConsumeMethods;
#pragma warning restore HARMONIZE004

    static bool Prefix(FsmStateAction __instance)
    {
        if (!ModConfig.FreeNeedolin.Value || __instance.Fsm.Name != FsmName || __instance.State.Name is not ("Next Chunk?" or "Next Chunk? 2" or "Take Silk End")) return true;
        __instance.Finish();
        return false;
    }
}
