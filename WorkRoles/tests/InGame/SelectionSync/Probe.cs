using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using WorkRoles;
using WorkRoles.Core;
using WorkRoles.UI;

// Selection sync and shared recommendations (user request 2026-11-29).
// Another tab is opened first: Numbers when loaded, else the Assign tab.
//  S1 pawns selected in the game while another mod's tab is open become the
//     Colonists tab's row selection when WorkRoles opens (all of them).
//  S2 the multi-selection panel offers a role every selected colonist is
//     recommended; a real click assigns it to each colonist who lacks it,
//     at the index the panel published for that colonist.
//  S3 a real row click, then a Ctrl-click, replace the game's selection
//     with the row selection.
namespace WorkRolesSelectionSyncVerification
{
    [StaticConstructorOnStartup]
    public static class Probe
    {
        private static readonly Harmony Patches = new Harmony("tests.workroles.selectionsync");
        private static MainTabWindow_WorkRoles window;
        private static MainButtonDef button, other;
        private static RoleStore store;
        private static int stage, settle, attempts, roleId = -1;
        private static List<Pawn> chosen;
        private static List<int> expectedIndex;
        private static Pawn rowD, rowE;
        private static string chipPoint;
        private static readonly Dictionary<Pawn, (Vector2 point, int frame)> Rows =
            new Dictionary<Pawn, (Vector2, int)>();
        private static string Root => GenFilePaths.SaveDataFolderPath;
        private static readonly BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic
            | BindingFlags.Instance | BindingFlags.Static;

        static Probe()
        {
            Patches.Patch(AccessTools.Method(typeof(Root_Play), "Update"),
                postfix: new HarmonyMethod(typeof(Probe), nameof(Update)));
            Patches.Patch(AccessTools.Method(typeof(ColonistsTabView), "DrawSharedRecommendations"),
                prefix: new HarmonyMethod(typeof(Probe), nameof(SharedPanel)));
            Patches.Patch(AccessTools.Method(typeof(ColonistsTabView), "DrawRow"),
                prefix: new HarmonyMethod(typeof(Probe), nameof(Row)));
        }

        private static void Log(string message)
        {
            Verse.Log.Message("[SelectionSyncProbe] " + message);
            File.AppendAllText(Path.Combine(Root, "selection-sync.txt"), message + Environment.NewLine);
        }
        private static void Assert(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
            Log("PASS " + message);
        }
        private static void Mark(string value) => File.WriteAllText(Path.Combine(Root, "sync-stage.txt"), value);
        private static string Stage() => File.ReadAllText(Path.Combine(Root, "sync-stage.txt")).Trim();

        private static Vector2 Screen(Vector2 local)
        {
            Vector2 point = GUIUtility.GUIToScreenPoint(local);
            return point + GUIUtility.GUIToScreenPoint(Vector2.zero) * (Prefs.UIScale - 1f);
        }
        private static string Text(Vector2 point) =>
            Math.Round(point.x).ToString(CultureInfo.InvariantCulture) + ","
            + Math.Round(point.y).ToString(CultureInfo.InvariantCulture);

        private static object Get(object instance, string name)
        {
            Type type = instance.GetType();
            PropertyInfo property = type.GetProperty(name, All);
            return property != null ? property.GetValue(instance)
                : AccessTools.Field(type, name).GetValue(instance);
        }

        /// Records the centre of the target role's chip in the shared panel.
        private static void SharedPanel(Rect rect, object shared)
        {
            if (Event.current.type != EventType.Repaint || roleId < 0) return;
            int count = (int)Get(shared, "ChipCount");
            for (int i = 0; i < count; i++)
            {
                object chip = shared.GetType().GetMethod("ChipAt", All).Invoke(shared, new object[] { i });
                if ((int)Get(Get(chip, "Chip"), "RoleId") != roleId) continue;
                Rect local = (Rect)Get(chip, "Rect");
                string value = Text(Screen(new Vector2(rect.x + 12f + local.center.x,
                    rect.y + 8f + local.center.y)));
                if (value == chipPoint) return;
                chipPoint = value;
                File.WriteAllText(Path.Combine(Root, "sync-chip.txt"), value);
                return;
            }
        }

        /// Records where each drawn row's name cell is on screen.
        private static void Row(Rect rect, Pawn pawn)
        {
            if (Event.current.type != EventType.Repaint) return;
            Rows[pawn] = (Screen(new Vector2(rect.x + 100f, rect.center.y)), Time.frameCount);
        }

        private static ColonistsTabView View => (ColonistsTabView)Get(window, "colonistsTab");
        private static ListSelection<Pawn> Selection => (ListSelection<Pawn>)Get(View, "selection");
        private static IReadOnlyList<Pawn> Listed() =>
            (IReadOnlyList<Pawn>)typeof(ColonistsTabView).GetMethod("ListedPawns", All).Invoke(View, null);

        /// In a section that passes the tab's filters (collapsed or not).
        private static bool Visible(Pawn pawn)
        {
            object roster = Get(View, "rosterState");
            object sections = roster.GetType().GetMethod("Sections", All).Invoke(roster, new object[] { store });
            int count = (int)Get(sections, "Count");
            for (int i = 0; i < count; i++)
            {
                object section = sections.GetType().GetMethod("SectionAt", All).Invoke(sections, new object[] { i });
                if ((bool)section.GetType().GetMethod("Contains", All).Invoke(section, new object[] { pawn }))
                    return true;
            }
            return false;
        }

        private static List<int> Held(Pawn pawn) =>
            store.pawnSets.TryGetValue(pawn, out PawnRoleSet set)
                ? set.assignments.Select(a => a.roleId).ToList() : new List<int>();

        /// Pawn -> recommended role ids, from the window's keyed colony plan.
        private static Dictionary<Pawn, List<int>> Targets()
        {
            object plans = Get(Get(View, "recommendationState"), "plans");
            if (plans == null) return null;
            var result = new Dictionary<Pawn, List<int>>();
            foreach (object plan in (IEnumerable)plans)
                result[(Pawn)Get(plan, "Pawn")] =
                    ((List<RoleAssignment>)Get(plan, "Target")).Select(a => a.roleId).ToList();
            return result;
        }

        private static string Names(IEnumerable<Pawn> pawns) =>
            string.Join(", ", pawns.Select(p => p.LabelShort).OrderBy(n => n));
        private static string Label(int id) => store.roles.First(r => r.id == id).label;

        private static void Open()
        {
            Find.MainTabsRoot.SetCurrentTab(button);
            FieldInfo field = AccessTools.Field(window.GetType(), "curTab");
            field.SetValue(window, Enum.Parse(field.FieldType, "Colonists"));
        }

        private static void Update()
        {
            if (stage == 99 || Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null
                || LongEventHandler.AnyEventNowOrWaiting) return;
            try
            {
                if (settle++ < 6) return;
                Map map = Find.CurrentMap;
                switch (stage)
                {
                    case 0:
                        Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
                        AccessTools.Field(typeof(LudeonTK.EditWindow_Log), "canAutoOpen").SetValue(null, false);
                        foreach (Window popup in Find.WindowStack.Windows.ToArray())
                            if (!(popup is MainTabWindow)) popup.Close(false);
                        store = RoleStore.Current;
                        Assert(store != null, "real save loaded");
                        Find.Selector.ClearSelection();
                        button = DefDatabase<MainButtonDef>.AllDefsListForReading.First(d => d.TabWindow is MainTabWindow_WorkRoles);
                        window = (MainTabWindow_WorkRoles)button.TabWindow;
                        Open();
                        stage = 1; settle = 0;
                        return;
                    case 1:
                    {
                        Dictionary<Pawn, List<int>> targets = Targets();
                        if (targets == null) return;
                        List<Pawn> onMap = Listed().Where(p => p.Spawned && p.Map == map
                            && targets.ContainsKey(p) && Visible(p)).ToList();
                        Log(onMap.Count + " of " + Listed().Count + " listed colonists are visible rows on this map");
                        // A role recommended for at least two colonists who lack it.
                        var best = onMap.SelectMany(p => targets[p].Except(Held(p)).Select(id => (id, p)))
                            .GroupBy(pair => pair.id).OrderByDescending(g => g.Count()).ThenBy(g => g.Key)
                            .FirstOrDefault();
                        if (best == null || best.Count() < 2)
                        {
                            // None in this colony state: take a recommended role
                            // away from two holders and read the plan again.
                            Assert(attempts++ < 3, "a shared recommendation can be arranged");
                            var kept = onMap.SelectMany(p => targets[p].Intersect(Held(p)).Select(id => (id, p)))
                                .GroupBy(pair => pair.id).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First();
                            foreach (var pair in kept.Take(2))
                                RoleCommands.RemoveRoleFromPawn(pair.p, pair.id);
                            Log("arranged: removed '" + Label(kept.Key) + "' from two holders");
                            settle = 0;
                            return;
                        }
                        roleId = best.Key;
                        chosen = best.Select(pair => pair.p).Take(3).ToList();
                        Log("target role '" + Label(roleId) + "' for " + Names(chosen));
                        Find.MainTabsRoot.EscapeCurrentTab(false);
                        // Numbers when the fixture has it (1.6 only), else
                        // the vanilla Assign tab stands in for "another table".
                        other = DefDatabase<MainButtonDef>.AllDefsListForReading
                            .FirstOrDefault(d => d.tabWindowClass?.Namespace == "Numbers")
                            ?? DefDatabase<MainButtonDef>.AllDefsListForReading
                                .First(d => d.tabWindowClass == typeof(MainTabWindow_Assign));
                        Assert(other != button, "the other tab is not WorkRoles");
                        Find.MainTabsRoot.SetCurrentTab(other);
                        stage = 2; settle = 0;
                        return;
                    }
                    case 2:
                        Assert(Find.MainTabsRoot.OpenTab == other, "another tab is open: " + other.defName);
                        Find.Selector.ClearSelection();
                        foreach (Pawn pawn in chosen) Find.Selector.Select(pawn, false, false);
                        stage = 3; settle = 0; Mark("numbers-selected");
                        return;
                    case 3:
                        if (Stage() != "go-open") return;
                        Open();
                        stage = 4; settle = 0;
                        return;
                    case 4:
                    {
                        var picked = new List<Pawn>();
                        Selection.CopyOrdered(Listed(), picked);
                        if (!File.Exists(Path.Combine(Root, "sync-chip.txt")))
                        {
                            if (settle < 120) return;
                            object state = Get(Get(View, "recommendationState"), "shared");
                            string chips = state == null ? "no snapshot" : string.Join(", ",
                                Enumerable.Range(0, (int)Get(state, "ChipCount")).Select(i => Label((int)Get(Get(
                                    state.GetType().GetMethod("ChipAt", All).Invoke(state, new object[] { i }), "Chip"), "RoleId"))));
                            throw new InvalidOperationException("no chip point; selected: " + Names(picked)
                                + "; game: " + Names(Find.Selector.SelectedPawns) + "; shared chips: " + chips
                                + "; held: " + string.Join(" | ", chosen.Select(p => string.Join(",", Held(p).Select(Label)))));
                        }
                        Assert(picked.Count == chosen.Count && chosen.All(picked.Contains),
                            "S1 opening WorkRoles selects the " + chosen.Count + " game-selected colonists: " + Names(picked));
                        object shared = Get(Get(View, "recommendationState"), "shared");
                        object chip = Enumerable.Range(0, (int)Get(shared, "ChipCount"))
                            .Select(i => shared.GetType().GetMethod("ChipAt", All).Invoke(shared, new object[] { i }))
                            .First(c => (int)Get(Get(c, "Chip"), "RoleId") == roleId);
                        var lacking = (List<Pawn>)Get(chip, "lacking");
                        Assert(lacking.Count == chosen.Count && chosen.All(lacking.Contains),
                            "S2 the panel offers '" + Label(roleId) + "' for every selected colonist");
                        chosen = lacking.ToList();
                        expectedIndex = ((List<int>)Get(chip, "insertIndices")).ToList();
                        stage = 5; settle = 0; Mark("adopted");
                        return;
                    }
                    case 5:
                    {
                        if (!chosen.All(p => Held(p).Contains(roleId))) return;
                        Dictionary<Pawn, List<int>> targets = Targets();
                        for (int i = 0; i < chosen.Count; i++)
                        {
                            List<int> held = Held(chosen[i]);
                            int at = held.IndexOf(roleId);
                            Assert(at == (expectedIndex[i] < 0 ? held.Count - 1 : expectedIndex[i]),
                                "S2 " + chosen[i].LabelShort + " got it at position " + at + " of " + held.Count
                                + ": " + string.Join(" > ", held.Select(Label)));
                        }
                        // Rows drawn this frame nearest the focused row are in view.
                        int frame = Rows.Values.Max(r => r.frame);
                        Pawn focus = Selection.Focus;
                        float focusY = Rows[focus].point.y;
                        List<Pawn> near = Rows.Where(r => r.Value.frame == frame && r.Key != focus
                                && !chosen.Contains(r.Key) && r.Key.Spawned && r.Key.Map == map)
                            .OrderBy(r => Math.Abs(r.Value.point.y - focusY)).Select(r => r.Key).Take(2).ToList();
                        Assert(near.Count == 2, "two other rows are in view");
                        rowD = near[0]; rowE = near[1];
                        File.WriteAllText(Path.Combine(Root, "sync-rows.txt"),
                            Text(Rows[rowD].point) + ";" + Text(Rows[rowE].point));
                        stage = 6; settle = 0; Mark("assigned");
                        return;
                    }
                    case 6:
                        // Whichever row the click landed on (the recorded
                        // points are approximate inside the scroll view).
                        if (Selection.Count != 1 || chosen.Contains(Selection.Single)) return;
                        rowD = Selection.Single;
                        Assert(rowD.Spawned && rowD.Map == map, rowD.LabelShort + " is on the current map");
                        Assert(Find.Selector.SelectedPawns.SequenceEqual(new[] { rowD }),
                            "S3 a row click on " + rowD.LabelShort + " makes it the game's only selection");
                        stage = 7; settle = 0; Mark("row-clicked");
                        return;
                    case 7:
                    {
                        if (Selection.Count != 2 || !Selection.Contains(rowD)) return;
                        var pair = new List<Pawn>();
                        Selection.CopyOrdered(Listed(), pair);
                        rowE = pair.First(p => p != rowD);
                        Assert(rowE.Spawned && rowE.Map == map, rowE.LabelShort + " is on the current map");
                        Assert(Find.Selector.SelectedPawns.Count == 2
                            && Find.Selector.SelectedPawns.Contains(rowD)
                            && Find.Selector.SelectedPawns.Contains(rowE),
                            "S3 Ctrl-click adds " + rowE.LabelShort + " to the game's selection: "
                            + Names(Find.Selector.SelectedPawns));
                        stage = 99; Mark("SUCCESS");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("ERROR " + ex);
                stage = 99;
                Mark("FAILED " + ex.Message);
            }
        }
    }
}
