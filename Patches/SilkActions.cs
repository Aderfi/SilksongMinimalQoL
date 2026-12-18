using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace MinimalQoL.Patches;

internal static class SilkActions
{
    // TakeSilkDelayed spends the silk in TakeSilk(), not in OnEnter, when it has a delay.
    internal static IEnumerable<MethodBase> ConsumeMethods => new MethodBase[]
    {
        AccessTools.Method(typeof(TakeSilk), nameof(TakeSilk.OnEnter)),
        AccessTools.Method(typeof(TakeSilkV2), nameof(TakeSilkV2.OnEnter)),
        AccessTools.Method(typeof(TakeSilkDelayed), nameof(TakeSilkDelayed.TakeSilk)),
    };
}
