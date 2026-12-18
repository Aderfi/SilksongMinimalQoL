using System.Collections.Generic;
using System.Reflection;
using GlobalSettings;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace MinimalQoL.Patches;

[HarmonyPatch]
internal static class FreeSprint
{
    const string FsmName = "Sprint Silk Usage";
    const string StateName = "Use Silk";

    // Filters the FSM actions, not HeroController.TakeSilk: the game also uses that one to trim silk above the maximum.
#pragma warning disable HARMONIZE004 // False positive: the analyzer does not know TargetMethods
    static IEnumerable<MethodBase> TargetMethods() => SilkActions.ConsumeMethods;
#pragma warning restore HARMONIZE004

    static bool Prefix(FsmStateAction __instance)
    {
        if (!ModConfig.FreeSprint.Value || __instance.Fsm.Name != FsmName || __instance.State.Name != StateName || !Gameplay.SprintmasterTool.IsEquipped) return true;
        __instance.Finish();
        return false;
    }
}
