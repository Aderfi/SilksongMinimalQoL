namespace MinimalQoL.Patches;

internal static class ToolRules
{
    // Same cases in which the game itself reports every tool as unequipped.
    internal static bool IsUsable(ToolItem tool) =>
        tool.IsUnlocked
        && !ToolItemManager.IsCursed
        && ToolItemManager.ActiveState == ToolsActiveStates.Active
        && !CollectableItemManager.IsInHiddenMode();
}
