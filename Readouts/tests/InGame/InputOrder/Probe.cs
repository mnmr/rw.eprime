using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using EPrimeReadouts;
using EPrimeReadouts.Core;
using EPrimeReadouts.UI;
using HarmonyLib;
using LudeonTK;
using RimShared.Common;
using RimWorld;
using UnityEngine;
using Verse;

namespace ReadoutsInputOrderProbe
{
    /// Drives real pointer input (through the run's pipe; the script performs
    /// each request this probe writes) at points the probe measures from the
    /// live panel and inspect-pane geometry, then asserts the observable result.
    [StaticConstructorOnStartup]
    public static class Probe
    {
        private static readonly List<string> results = new List<string>();
        private static int stage, frames, seq, escalation;
        private static bool done, waiting;
        private static string ack = "";
        private static Pawn pawn;
        private static MainTabWindow_Inspect pane;
        private static Type tabType;
        private static string depthKey;
        private static int depthBefore;
        private static float scrollBefore, zoomBefore;
        private static IReadOnlyList<string> slotMembers;
        private static string Root => GenFilePaths.SaveDataFolderPath;

        static Probe()
        {
            new Harmony("eprime.readouts.inputorderprobe").Patch(
                AccessTools.Method(typeof(Root_Play), "Update"),
                postfix: new HarmonyMethod(typeof(Probe), nameof(Update)));
        }

        private static T Panel<T>(string field) =>
            (T)AccessTools.Field(typeof(ReadoutPanel), field).GetValue(null);
        private static ReadoutSettings Settings => EPrimeReadoutsMod.Settings;
        private static float ContentTop => Settings.offsetY + Panel<float>("SearchRowH");
        private static float ContentHeight(RenderModel model) =>
            Mathf.Min(model.TotalHeight, Verse.UI.screenHeight - ContentTop - Settings.bottomMargin);
        private static Rect Screen(RectF rect) => new Rect(
            Settings.offsetX + rect.X, ContentTop + rect.Y - Panel<Vector2>("scroll").y, rect.W, rect.H);
        private static Rect TabStrip => new Rect(0f, pane.PaneTopY - 30f, InspectPaneUtility.PaneWidthFor(pane), 30f);
        private static float Zoom =>
            (float)AccessTools.Field(typeof(CameraDriver), "desiredSize").GetValue(Find.CameraDriver);

        private static void Note(string line)
        {
            results.Add(line);
            File.WriteAllLines(Path.Combine(Root, "io-results.txt"), results);
        }
        private static void Check(bool condition, string message) =>
            Note((condition ? "PASS " : "FAIL ") + message + (ack == "ok" ? "" : " [input: " + ack + "]"));
        private static void Finish(Exception error = null)
        {
            done = true;
            if (error != null) Note("ERROR " + error);
            bool passed = error == null && !results.Any(r => r.StartsWith("FAIL", StringComparison.Ordinal));
            File.WriteAllText(Path.Combine(Root, "io-done.txt"), passed ? "PASS" : "FAIL");
        }
        private static void Request(string text)
        {
            seq++;
            string temp = Path.Combine(Root, "io-request.tmp"), path = Path.Combine(Root, "io-request.txt");
            File.WriteAllText(temp, seq + "|" + text);
            if (File.Exists(path)) File.Delete(path);
            File.Move(temp, path);
            waiting = true;
        }
        private static void Click(Vector2 point) => Request(string.Format(CultureInfo.InvariantCulture,
            "click|{0}|{1}", Mathf.RoundToInt(point.x * Prefs.UIScale), Mathf.RoundToInt(point.y * Prefs.UIScale)));

        /// Covered by a window or the inspect tab strip: not a plain panel point.
        private static bool Covered(Vector2 point)
        {
            if (TabStrip.Contains(point)) return true;
            for (int i = 0; i < Find.WindowStack.Count; i++)
                if (Find.WindowStack[i].windowRect.Contains(point)) return true;
            return false;
        }
        private static bool InViewport(RenderModel model, Rect rect) =>
            rect.yMin >= ContentTop && rect.yMax <= ContentTop + ContentHeight(model);

        private static void Update()
        {
            if (done || Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null
                || LongEventHandler.AnyEventNowOrWaiting || ++frames < 6) return;
            frames = 0;
            try
            {
                AccessTools.Field(typeof(EditWindow_Log), "canAutoOpen").SetValue(null, false);
                EditWindow_Log.wantsToOpen = false;
                if (waiting)
                {
                    string path = Path.Combine(Root, "io-ack-" + seq + ".txt");
                    if (!File.Exists(path)) return;
                    ack = File.ReadAllText(path).Trim();
                    waiting = false;
                    frames = -12;
                    return;
                }
                var store = ReadoutStore.Current;
                var draw = Panel<DrawModel>("draw");
                switch (stage)
                {
                    case 0:
                        Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
                        for (int i = Find.WindowStack.Count - 1; i >= 0; i--)
                            if (Find.WindowStack[i].layer >= WindowLayer.Dialog) Find.WindowStack[i].Close(false);
                        // In-memory only: steady geometry between measuring and clicking.
                        Settings.useVanillaReadout = false;
                        Settings.expandOnHover = false;
                        Settings.collapseWhenIdle = false;
                        Settings.selectJumpCamera = false;
                        foreach (ReadoutGroup group in store.Model.InDisplayOrder())
                            Settings.enabledGroups[store.DepthKey(group.Id)] = true;
                        ReadoutPanel.BumpView();
                        pawn = Find.CurrentMap.mapPawns.FreeColonistsSpawned.First();
                        Find.Selector.ClearSelection();
                        Find.Selector.Select(pawn, false, false);
                        if (Find.MainTabsRoot.OpenTab != MainButtonDefOf.Inspect)
                            Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Inspect, false);
                        pane = (MainTabWindow_Inspect)MainButtonDefOf.Inspect.TabWindow;
                        pane.OpenTabType = null;
                        stage = 1; frames = -30;
                        break;
                    case 1:
                    {
                        // The tab buttons as InspectPaneUtility.DoTabs lays them out.
                        var hot = Panel<List<Rect>>("hotRects");
                        float x = InspectPaneUtility.PaneWidthFor(pane) - 72f;
                        Vector2 point = default;
                        foreach (InspectTabBase tab in pane.CurTabs)
                        {
                            if (!tab.IsVisible) continue;
                            if (tab.Hidden) continue;
                            var rect = new Rect(x, pane.PaneTopY - 30f, 72f, 30f);
                            x -= 72f;
                            for (int i = 1; i < hot.Count && tabType == null; i++)
                            {
                                float left = Mathf.Max(rect.xMin, hot[i].xMin), right = Mathf.Min(rect.xMax, hot[i].xMax);
                                float top = Mathf.Max(rect.yMin, hot[i].yMin), bottom = Mathf.Min(rect.yMax, hot[i].yMax);
                                if (right - left < 10f || bottom - top < 6f) continue;
                                tabType = tab.GetType();
                                point = new Vector2((left + right) / 2f, (top + bottom) / 2f);
                            }
                        }
                        if (tabType == null)
                        {
                            // Make the panel taller until it reaches the tab strip.
                            if (escalation == 0)
                                foreach (ReadoutGroup group in store.Model.InDisplayOrder())
                                    Settings.tierDepths[store.DepthKey(group.Id)] = group.TierCount;
                            else if (escalation == 1) Settings.verticalTiers = true;
                            else throw new Exception("Fixture: the panel never reaches the inspect tab strip; bands=" + (hot.Count - 1));
                            escalation++;
                            ReadoutPanel.BumpView();
                            frames = -30;
                            break;
                        }
                        Note(string.Format(CultureInfo.InvariantCulture,
                            "INFO scale={0} screen={1}x{2} bands={3} escalation={4} pawn={5} tab={6} point={7}",
                            Prefs.UIScale, Verse.UI.screenWidth, Verse.UI.screenHeight, hot.Count - 1, escalation, pawn.LabelShort, tabType.Name, point));
                        Click(point);
                        stage = 2;
                        break;
                    }
                    case 2:
                        Check(pane.OpenTabType == tabType,
                            "IO1 clicking the inspect tab button drawn over a panel band opens that tab (open=" + (pane.OpenTabType?.Name ?? "none") + ")");
                        Request("capture|tab-click");
                        stage = 3;
                        break;
                    case 3:
                        pane.OpenTabType = null;
                        stage = 4; frames = -12;
                        break;
                    case 4:
                    {
                        // A panel point with no slot or marker: the click must not reach the map.
                        var hot = Panel<List<Rect>>("hotRects");
                        Vector2? stray = null;
                        for (int i = 1; i < hot.Count && stray == null; i++)
                            for (float y = hot[i].yMin + 2f; y < hot[i].yMax - 2f && stray == null; y += 3f)
                                for (float x = hot[i].xMin + 2f; x < hot[i].xMax - 2f && stray == null; x += 3f)
                                {
                                    var point = new Vector2(x, y);
                                    if (Covered(point)) continue;
                                    bool hit = false;
                                    foreach (SlotHit slot in draw.Model.SlotHits) hit |= Screen(slot.Rect).ExpandedBy(2f).Contains(point);
                                    foreach (MarkerHit marker in draw.Model.MarkerHits) hit |= Screen(marker.Rect).ExpandedBy(2f).Contains(point);
                                    if (!hit) stray = point;
                                }
                        if (stray == null) { Note("SKIP IO2 no panel point without a slot or marker"); stage = 6; break; }
                        Note("INFO stray point=" + stray.Value);
                        Click(stray.Value);
                        stage = 5;
                        break;
                    }
                    case 5:
                        Check(Find.Selector.NumSelected == 1 && Find.Selector.IsSelected(pawn),
                            "IO2 a click on a panel band outside its slots does not reach the map (colonist stays selected)");
                        stage = 6;
                        break;
                    case 6:
                    {
                        MarkerHit? target = null;
                        foreach (MarkerHit marker in draw.Model.MarkerHits)
                        {
                            Rect rect = Screen(marker.Rect);
                            ReadoutGroup group = store.Model.GroupById(marker.GroupId);
                            int depth = Settings.tierDepths.TryGetValue(store.DepthKey(marker.GroupId), out int stored) ? stored : 1;
                            if (group == null || Markers.NextDepth(group.TierCount, depth) == depth
                                || !InViewport(draw.Model, rect) || Covered(rect.center)) continue;
                            target = marker; depthKey = store.DepthKey(marker.GroupId); depthBefore = depth;
                            break;
                        }
                        if (target == null) { Note("SKIP IO3 no clickable tier marker"); stage = 8; break; }
                        Note("INFO marker point=" + Screen(target.Value.Rect).center + " depth=" + depthBefore);
                        Click(Screen(target.Value.Rect).center);
                        stage = 7;
                        break;
                    }
                    case 7:
                    {
                        int depth = Settings.tierDepths.TryGetValue(depthKey, out int stored) ? stored : 1;
                        Check(depth != depthBefore, "IO3 a real click on a tier marker cycles the group's depth (" + depthBefore + " -> " + depth + ")");
                        stage = 8; frames = -12;
                        break;
                    }
                    case 8:
                    {
                        float height = ContentHeight(draw.Model);
                        if (draw.Model.TotalHeight <= height) { Note("SKIP IO4 the panel does not scroll"); stage = 10; break; }
                        Vector2? point = null;
                        var hot = Panel<List<Rect>>("hotRects");
                        for (int i = 1; i < hot.Count && point == null; i++)
                            if (!Covered(hot[i].center)) point = hot[i].center;
                        if (point == null) { Note("SKIP IO4 no uncovered band"); stage = 10; break; }
                        scrollBefore = Panel<Vector2>("scroll").y; zoomBefore = Zoom;
                        Request(string.Format(CultureInfo.InvariantCulture, "scroll|{0}|{1}|-3",
                            Mathf.RoundToInt(point.Value.x * Prefs.UIScale), Mathf.RoundToInt(point.Value.y * Prefs.UIScale)));
                        stage = 9;
                        break;
                    }
                    case 9:
                        Check(Panel<Vector2>("scroll").y > scrollBefore && Zoom == zoomBefore,
                            "IO4 the wheel over the panel scrolls it and does not zoom the map (scroll " + scrollBefore + " -> "
                            + Panel<Vector2>("scroll").y + ", zoom " + zoomBefore + " -> " + Zoom + ")");
                        stage = 20; frames = -12;
                        break;
                    case 20:
                    {
                        // Visual evidence: the hover highlight sits on its slot while scrolled.
                        stage = 10;
                        foreach (SlotHit slot in draw.Model.SlotHits)
                        {
                            Rect rect = Screen(slot.Rect);
                            if (!InViewport(draw.Model, rect) || Covered(rect.center)) continue;
                            Note("INFO scrolled hover rect=" + rect);
                            Request(string.Format(CultureInfo.InvariantCulture, "hover|{0}|{1}",
                                Mathf.RoundToInt(rect.center.x * Prefs.UIScale), Mathf.RoundToInt(rect.center.y * Prefs.UIScale)));
                            stage = 21;
                            break;
                        }
                        break;
                    }
                    case 21:
                        Request("capture|scrolled-hover");
                        stage = 10;
                        break;
                    case 10:
                    {
                        SlotHit? target = null;
                        foreach (SlotHit slot in draw.Model.SlotHits)
                        {
                            Rect rect = Screen(slot.Rect);
                            if (draw.Counts[slot.CellIndex] <= 0 || !InViewport(draw.Model, rect) || Covered(rect.center)) continue;
                            target = slot;
                            break;
                        }
                        if (target == null) { Note("SKIP IO5 no visible slot with stock"); stage = 12; break; }
                        slotMembers = target.Value.Members;
                        Note("INFO slot point=" + Screen(target.Value.Rect).center + " token=" + target.Value.Token);
                        Click(Screen(target.Value.Rect).center);
                        stage = 11;
                        break;
                    }
                    case 11:
                    {
                        Thing first = Find.Selector.SelectedObjects.OfType<Thing>().FirstOrDefault();
                        Check(first != null && !Find.Selector.IsSelected(pawn)
                            && slotMembers.Contains(first.GetInnerIfMinified().def.defName),
                            "IO5 a real click on a slot selects its things on the map (selected=" + Find.Selector.NumSelected
                            + ", first=" + (first?.def.defName ?? "none") + ")");
                        stage = 12;
                        break;
                    }
                    case 12:
                        Request("capture|final");
                        stage = 13;
                        break;
                    default:
                        Finish();
                        break;
                }
            }
            catch (Exception error) { Finish(error); }
        }
    }
}
