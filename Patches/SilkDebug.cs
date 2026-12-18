using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;

namespace MinimalQoL.Patches;

[HarmonyPatch]
internal static class SilkDebug
{
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeSilk), typeof(int), typeof(SilkSpool.SilkTakeSource)), HarmonyPrefix]
    static void Hero(int amount, SilkSpool.SilkTakeSource source, HeroController __instance)
    {
        if (ModConfig.DebugSilk.Value)
            MinimalQoLPlugin.Log.LogInfo($"TakeSilk {amount} src={source} sprint={__instance.cState.isSprinting}\n{System.Environment.StackTrace}");
    }
}

[HarmonyPatch]
internal static class SilkDebugFsm
{
#pragma warning disable HARMONIZE004 // False positive: the analyzer does not know TargetMethods
    static IEnumerable<MethodBase> TargetMethods() => SilkActions.ConsumeMethods;
#pragma warning restore HARMONIZE004

    static void Prefix(FsmStateAction __instance)
    {
        if (ModConfig.DebugSilk.Value)
            MinimalQoLPlugin.Log.LogInfo($"FSM {__instance.GetType().Name}: {__instance.Fsm.GameObjectName}/{__instance.Fsm.Name}/{__instance.State.Name}");
    }
}
