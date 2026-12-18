using HarmonyLib;

namespace MinimalQoL.Patches;

// Always active. The game deletes userN_<version>.dat files when a new game starts and, on every save, all but the newest ones.
[HarmonyPatch]
internal static class KeepVersionBackups
{
    [HarmonyPatch(typeof(Platform), nameof(Platform.DeleteVersionBackupsForSlot)), HarmonyPrefix]
    static bool KeepOnNewGame() => false;

    [HarmonyPatch(typeof(DesktopSaveRestoreHandler), nameof(DesktopSaveRestoreHandler.TrimVersionBackups)), HarmonyPrefix]
    static bool KeepOnSave() => false;
}
