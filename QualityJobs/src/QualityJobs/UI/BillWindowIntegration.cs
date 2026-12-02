using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimShared.UiLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace QualityJobs.UI
{
    internal static class BillWindowIntegration
    {
        // Owner: window, partitioned by window reference (weak keys). Value:
        // window-owned panel and its revision-gated immutable presentation data.
        // Dependencies: bill identity; panel dependencies documented in
        // BillQualityPanel. Refresh: factory/open lifecycle, never during drawing.
        // Equality: repeated attachment retains the same panel. Teardown: successful
        // WindowStack removal removes the entry; game disposal replaces the table;
        // abandoned factory results are collectible without an explicit close.
        private static ConditionalWeakTable<Window, BillQualityPanel> panels =
            new ConditionalWeakTable<Window, BillQualityPanel>();
        private static readonly AccessTools.FieldRef<Dialog_BillConfig, Bill_Production> ReadBill =
            AccessTools.FieldRefAccess<Dialog_BillConfig, Bill_Production>("bill");

        internal static void Attach(Window? window, Bill_Production? bill)
        {
            if (window == null || QualityJobsStore.Active == null
                || bill is not Bill_ProductionWithUft uft
                || !ManagedRecipes.IsManagedRecipe(bill.recipe)
                || bill.billStack?.billGiver is not Thing
                || panels.TryGetValue(window, out _)) return;
            panels.Add(window, new BillQualityPanel(uft));
        }

        internal static void Opened(Window window)
        {
            if (window is Dialog_BillConfig dialog) Attach(window, ReadBill(dialog));
            Resize(window);
        }

        internal static void Resize(Window window)
        {
            if (!panels.TryGetValue(window, out _)) return;
            Rect rect = window.windowRect;
            float center = rect.center.x;
            rect.width = Mathf.Min(rect.width + BillQualityPanel.PanelWidth, Verse.UI.screenWidth);
            rect.x = Mathf.Clamp(center - rect.width / 2f, 0f, Verse.UI.screenWidth - rect.width);
            window.windowRect = rect.Rounded();
        }

        internal static void Closed(Window window) => panels.Remove(window);
        internal static void Reset() => panels = new ConditionalWeakTable<Window, BillQualityPanel>();

        // The panel and full rect of the window whose contents are being drawn
        // right now; null for every window without a panel.
        private static BillQualityPanel? drawing;
        private static Rect drawingRect;

        // These two calls bracket Window's own virtual contents call, which
        // stays in place: the window's contents are never run from Quality Jobs
        // code, so profilers bill them to the window, not to this mod. Vanilla's
        // proportional columns share the available width on compact screens;
        // the QJ column keeps its measured width. This geometry changes only on
        // open/resolution events.
        internal static Rect BeforeContents(Rect rect, Window window)
        {
            if (!panels.TryGetValue(window, out drawing)) { drawing = null; return rect; }
            drawingRect = rect;
            rect.width -= BillQualityPanel.PanelWidth;
            return rect;
        }

        internal static void AfterContents()
        {
            BillQualityPanel? panel = drawing;
            if (panel == null) return;
            drawing = null;
            using (GuiStateScope.Capture()) panel.Draw(drawingRect);
        }
    }

    [HarmonyPatch(typeof(WindowStack), nameof(WindowStack.Add))]
    internal static class Patch_BillWindowOpen
    {
        private static void Postfix(Window window) => BillWindowIntegration.Opened(window);
    }

    [HarmonyPatch(typeof(Window), nameof(Window.Notify_ResolutionChanged))]
    internal static class Patch_BillWindowResolution
    {
        private static void Postfix(Window __instance) => BillWindowIntegration.Resize(__instance);
    }

    [HarmonyPatch(typeof(WindowStack), nameof(WindowStack.TryRemove), new[] { typeof(Window), typeof(bool) })]
    internal static class Patch_BillWindowClose
    {
        private static void Postfix(Window window, bool __result)
        { if (__result) BillWindowIntegration.Closed(window); }
    }

    [HarmonyPatch(typeof(Window), "InnerWindowOnGUI")]
    internal static class Patch_BillWindowContents
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var original = AccessTools.Method(typeof(Window), nameof(Window.DoWindowContents));
            var before = AccessTools.Method(typeof(BillWindowIntegration), nameof(BillWindowIntegration.BeforeContents));
            var after = AccessTools.Method(typeof(BillWindowIntegration), nameof(BillWindowIntegration.AfterContents));
            var result = new List<CodeInstruction>(instructions);
            int matches = 0;
            for (int i = 0; i < result.Count; i++)
            {
                if (!result[i].Calls(original)) continue;
                // Stack is [window, rect]: swap in the narrowed rect, leave the call.
                result.Insert(i, new CodeInstruction(OpCodes.Ldarg_0));
                result.Insert(i + 1, new CodeInstruction(OpCodes.Call, before));
                result.Insert(i + 3, new CodeInstruction(OpCodes.Call, after));
                i += 3;
                matches++;
            }
            if (matches != 1)
                throw new System.InvalidOperationException("Quality Jobs could not locate the bill-window content call.");
            return result;
        }
    }
}
