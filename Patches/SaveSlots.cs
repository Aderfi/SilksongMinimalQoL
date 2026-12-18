using System;
using System.Linq;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static MinimalQoL.Patches.SaveSlots;

namespace MinimalQoL.Patches;

// Always active. The four vanilla slot buttons are reused: each page shifts the save file they point to.
internal static class SaveSlots
{
    internal const int MaxSaves = 8;

    internal const int SlotsPerPage = 4;
    internal const int PageCount = MaxSaves / SlotsPerPage;

    // Does not compile unless MaxSaves is greater than 4 and a multiple of 4.
    const byte MaxSavesCheck = MaxSaves > SlotsPerPage && MaxSaves % SlotsPerPage == 0 ? 0 : -1;

    internal static int Page;

    internal static SaveSlotButton[] Slots(UIManager ui) => new[] { ui.slotOne, ui.slotTwo, ui.slotThree, ui.slotFour };

    internal static int LastIndex() => Platform.Current.LocalSharedData.GetInt("lastProfileIndex", 0);

    internal static int PageOf(int index) => index >= 1 && index <= MaxSaves ? (index - 1) / SlotsPerPage : 0;

    // A read that ends after turning the page would put the data of one save in the slot of another.
    internal static bool IsSettled(SaveSlotButton slot) =>
        slot.saveFileState is not (SaveSlotButton.SaveFileStates.NotStarted or SaveSlotButton.SaveFileStates.OperationInProgress)
        && slot.State is (SaveSlotButton.SlotState.EmptySlot or SaveSlotButton.SlotState.SavePresent
            or SaveSlotButton.SlotState.Defeated or SaveSlotButton.SlotState.Corrupted
            or SaveSlotButton.SlotState.Incompatible or SaveSlotButton.SlotState.BlackThreadInfected)
        && !slot.coroutineQueue.isRunning;

    internal static void ShowNumbers(UIManager ui)
    {
        foreach (SaveSlotButton slot in Slots(ui))
        {
            Text? label = slot.slotNumberText.GetComponentsInChildren<Text>(true).FirstOrDefault(t => Regex.IsMatch(t.text, @"\d"));
            if (label != null)
            {
                label.text = Regex.Replace(label.text, @"\d+", slot.SaveSlotIndex.ToString());
                continue;
            }
            string found = string.Join(", ", slot.slotNumberText.GetComponentsInChildren<Graphic>(true).Select(g => $"{g.GetType().Name} {g.name}"));
            MinimalQoLPlugin.Log.LogWarning($"Save slot {slot.SaveSlotIndex}: no text with the slot number. Found: {found}");
        }
    }
}

[HarmonyPatch]
internal static class SaveSlotsPatches
{
    [HarmonyPatch(typeof(Platform), nameof(Platform.IsSaveSlotIndexValid)), HarmonyPostfix]
    static void AllowExtraSlots(int slotIndex, ref bool __result) => __result = slotIndex >= 0 && slotIndex <= MaxSaves;

    [HarmonyPatch(typeof(SaveSlotButton), nameof(SaveSlotButton.SaveSlotIndex), MethodType.Getter), HarmonyPostfix]
    static void ShiftIndex(ref int __result) => __result += Page * SlotsPerPage;

    [HarmonyPatch(typeof(UIManager), nameof(UIManager.Start)), HarmonyPrefix]
    static void OpenLastPage(UIManager __instance)
    {
        if (!__instance.slotOne) return;
        Page = Platform.Current.IsSharedDataMounted ? PageOf(LastIndex()) : 0;
        ShowNumbers(__instance);
    }

    // The game only knows how to preselect slots 1 to 4.
    [HarmonyPatch(typeof(PreselectOption), nameof(PreselectOption.HighlightDefault)), HarmonyPrefix]
    static void PreselectLastSlot(PreselectOption __instance)
    {
        if (Page == 0) return;
        UIManager ui = UIManager.instance;
        if (__instance != ui.saveSlots) return;
        int last = LastIndex();
        if (PageOf(last) == Page) __instance.itemToHighlight = Slots(ui)[(last - 1) % SlotsPerPage];
    }

    [HarmonyPatch(typeof(Selectable), nameof(Selectable.OnMove)), HarmonyPrefix]
    static bool TurnPage(Selectable __instance, AxisEventData eventData)
    {
        if (__instance is not SaveSlotButton) return true;
        UIManager ui = UIManager.instance;
        int step = 0;
        if (__instance == ui.slotFour && eventData.moveDir == MoveDirection.Right) step = 1;
        if (__instance == ui.slotOne && eventData.moveDir == MoveDirection.Left) step = -1;
        if (step == 0) return true;

        SaveSlotButton[] slots = Slots(ui);
        int next = Page + step;
        if (next < 0 || next >= PageCount || !Array.TrueForAll(slots, IsSettled)) return false;

        Page = next;
        foreach (SaveSlotButton slot in slots)
        {
            slot.ClearCache();
            slot.ResetButton(GameManager.instance, true, true);
        }
        ShowNumbers(ui);
        eventData.selectedObject = (step > 0 ? ui.slotOne : ui.slotFour).gameObject;
        return false;
    }
}
