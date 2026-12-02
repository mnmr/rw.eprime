using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Analyzer.Profiling;
using HarmonyLib;
using QualityJobs;
using QualityJobs.UI;
using RimWorld;
using UnityEngine;
using Verse;
using Dpa = Analyzer.Profiling.Analyzer;

namespace QualityJobsPerfProbe;

// Measures Quality Jobs with Dubs Performance Analyzer, driven through the
// analyzer's own entry points. One scenario per run, named by
// qj-perf-scenario.txt in the run profile:
//   idle     no managed bill or plan
//   active   a managed bill and a construction plan, colony running at 3x
//   bill     active + the bill window (with the Quality Jobs panel) open
//   options  the Quality Jobs options window open
//   plan     active + the construction plan panel open
// idle and options first unmanage the save's own managed bills; the others
// keep them. Per scenario it samples three analyzer views for 4 s each and
// dumps every row: Harmony Patches, Harmony Transpilers and the analyzer's
// whole-mod profile of Quality Jobs (all phases, per frame).
[StaticConstructorOnStartup]
public static class Probe
{
    const string Package = "eprime.qualityjobs.perfprobe";
    const double WarmSeconds = 1.0, SampleSeconds = 4.0;

    static readonly (string name, Action swap)[] Views =
    {
        ("Harmony Patches", () => GUIController.SwapToEntry("entry.update.harmonypatches".Translate().ToString())),
        ("Harmony Transpilers", () => GUIController.SwapToEntry("entry.update.harmonytranspilers".Translate().ToString())),
        // Every Quality Jobs method plus every window's DoWindowContents, so
        // the wrapper's own time (self) separates from the windows it wraps.
        ("Quality Jobs whole-mod profile + window contents", () =>
        {
            Utility.PatchAssembly("eprime.qualityjobs", Category.Patches);
            MethodTransplanting.UpdateMethods(GUIController.CurrentEntry.type,
                Utility.SubClassImplementationsOf(typeof(Window), m => m.Name == "DoWindowContents"));
        }),
    };

    static int phase, view, frames, startTick, captureSeq;
    static string scenario = "idle";
    static DateTime until, deadline, sampleStart;
    static double frameMsSum;
    static string Root => GenFilePaths.SaveDataFolderPath;

    static Probe() => new Harmony(Package).Patch(
        AccessTools.Method(typeof(Root_Play), "Update"),
        postfix: new HarmonyMethod(typeof(Probe), nameof(Update)));

    static void Write(string message) =>
        File.AppendAllText(Path.Combine(Root, "qj-perf.txt"), message + Environment.NewLine);

    static void Update()
    {
        if (phase == 99 || Current.ProgramState != ProgramState.Playing
            || Find.CurrentMap == null || LongEventHandler.AnyEventNowOrWaiting) return;
        try
        {
            if (phase > 0 && DateTime.UtcNow > deadline) throw new Exception("Timed out at phase " + phase + " view " + view);
            if (phase > 0) Find.TickManager.CurTimeSpeed = TimeSpeed.Superfast;
            switch (phase)
            {
                case 0:
                    deadline = DateTime.UtcNow.AddSeconds(55);
                    Setup();
                    until = DateTime.UtcNow.AddSeconds(10); // the colony settles after load
                    phase = 1;
                    return;
                case 1: // swap to the next analyzer view
                    if (DateTime.UtcNow < until) return;
                    Views[view].swap();
                    phase = 2;
                    return;
                case 2: // patched: warm up
                    if (GUIController.CurrentEntry == null || !GUIController.CurrentEntry.isPatched) return;
                    until = DateTime.UtcNow.AddSeconds(WarmSeconds);
                    phase = 3;
                    return;
                case 3: // start a clean sample
                    if (DateTime.UtcNow < until) return;
                    GUIController.ResetProfilers();
                    frames = 0; frameMsSum = 0; startTick = Find.TickManager.TicksGame;
                    sampleStart = DateTime.UtcNow;
                    until = sampleStart.AddSeconds(SampleSeconds);
                    phase = 4;
                    return;
                case 4:
                    frames++; frameMsSum += Time.unscaledDeltaTime * 1000.0;
                    if (DateTime.UtcNow < until) return;
                    Dump();
                    File.WriteAllText(Path.Combine(Root, "qj-perf-capture.txt"),
                        ++captureSeq + " " + scenario + "-" + (view + 1));
                    until = DateTime.UtcNow.AddSeconds(2.0);
                    if (++view < Views.Length) { phase = 1; return; }
                    phase = 5;
                    return;
                case 5:
                    if (DateTime.UtcNow < until) return;
                    phase = 99;
                    File.WriteAllText(Path.Combine(Root, "qj-perf-stage.txt"), "SUCCESS");
                    return;
            }
        }
        catch (Exception ex)
        {
            Write("ERROR " + ex);
            File.WriteAllText(Path.Combine(Root, "qj-perf-stage.txt"), "FAILED " + ex.Message);
            phase = 99;
        }
    }

    static void Setup()
    {
        string file = Path.Combine(Root, "qj-perf-scenario.txt");
        if (File.Exists(file)) scenario = File.ReadAllText(file).Trim();
        AccessTools.Field(typeof(LudeonTK.EditWindow_Log), "canAutoOpen").SetValue(null, false);
        foreach (Window window in Find.WindowStack.Windows.ToArray())
            if (!(window is MainTabWindow)) window.Close(false);
        Find.MainTabsRoot.EscapeCurrentTab(false);
        Find.Selector.ClearSelection();

        QualityJobsStore store = QualityJobsStore.Active ?? throw new Exception("no Quality Jobs store");
        Map map = Find.CurrentMap;
        Write($"SCENARIO {scenario}: save has {store.billManaged.Count(p => p.Value)} managed bill(s), {store.plans.Count} plan(s), "
            + $"{map.mapPawns.FreeColonistsSpawnedCount} colonists");
        if (scenario == "idle" || scenario == "options")
        {
            foreach (string id in store.billManaged.Where(p => p.Value).Select(p => p.Key).ToList())
                Commands.SetBillManaged(id, false);
            Write($"  unmanaged all: {store.billManaged.Count(p => p.Value)} managed bill(s)");
        }

        Analyzer.Settings.disableThreadedPatching = true; // patch on this frame, not on a pool thread
        Find.WindowStack.Add(new Analyzer.Window_Analyzer());

        Bill_Production bill = null;
        Thing blueprint = null;
        if (scenario == "active" || scenario == "bill" || scenario == "plan")
        {
            RecipeDef recipe = DefDatabase<RecipeDef>.GetNamed("Make_Apparel_CowboyHat");
            Building_WorkTable bench = map.listerBuildings.allBuildingsColonist.OfType<Building_WorkTable>()
                .First(b => b.def.AllRecipes.Contains(recipe));
            bill = (Bill_Production)BillUtility.MakeNewBill(recipe);
            bench.BillStack.AddBill(bill);
            Commands.SetBillManaged(bill.GetUniqueLoadID(), true);
            Commands.SetBillAutoBest(bill.GetUniqueLoadID(), true);
            Commands.SetBillTargetQuality(bill.GetUniqueLoadID(), 3);

            Building_Bed bed = map.listerBuildings.allBuildingsColonist.OfType<Building_Bed>().First();
            IntVec3 cell = GenRadial.RadialCellsAround(bed.Position, 30f, false)
                .First(c => c.InBounds(map) && c.Standable(map) && c.GetEdifice(map) == null && c.GetFirstItem(map) == null);
            blueprint = GenConstruct.PlaceBlueprintForBuild(DefDatabase<ThingDef>.GetNamed("Armchair"),
                cell, map, Rot4.North, Faction.OfPlayer, ThingDefOf.Cloth);
            Commands.SetPlanMinSkill(blueprint.thingIDNumber, 15);
            Commands.SetPlanMinQuality(blueprint.thingIDNumber, 4);
            Write($"  added managed bill {bill.LabelCap} and plan {blueprint.LabelCap}: "
                + $"{store.billManaged.Count(p => p.Value)} managed bill(s), {store.plans.Count} plan(s)");
        }
        if (scenario == "bill")
            Find.WindowStack.Add((Window)AccessTools.Method(typeof(Bill_Production), "GetBillDialog").Invoke(bill, null));
        if (scenario == "options") Find.WindowStack.Add(new Dialog_QualityJobs());
        if (scenario == "plan")
        {
            Find.Selector.Select(blueprint, playSound: false);
            Find.WindowStack.Add(new Dialog_ConstructionPlanConfig(
                new List<int> { blueprint.thingIDNumber }, map, Rect.zero));
        }
        // The run's stall guard needs advancing ticks; pausing does not change what a window draws.
        foreach (Window window in Find.WindowStack.Windows) window.forcePause = false;
    }

    static void Dump()
    {
        double seconds = (DateTime.UtcNow - sampleStart).TotalSeconds;
        int ticks = Find.TickManager.TicksGame - startTick;
        List<ProfileLog> rows;
        lock (Dpa.LogicLock) rows = Dpa.Logs.ToList();
        var text = new StringBuilder();
        text.AppendLine($"VIEW {Views[view].name} | scenario {scenario} | frames {frames} | frame {frameMsSum / frames:0.000} ms "
            + $"| fps {frames / seconds:0} | tps {ticks / seconds:0} | paused {Find.TickManager.Paused} "
            + $"| analyzer root {ProfileController.updateAverage:0.000} ms over {Dpa.GetCurrentLogCount} cycles "
            + $"| windows {string.Join(",", Find.WindowStack.Windows.Where(w => !(w is ImmediateWindow)).Select(w => w.GetType().Name))}");
        text.AppendLine("  avg_ms\tself_ms\tmax_ms\tcalls/cycle\tpercent\tassembly\tlabel");
        foreach (ProfileLog row in rows.OrderByDescending(r => r.average))
            text.AppendLine($"  {row.average:0.0000}\t{row.self:0.0000}\t{row.max:0.000}\t{row.calls / Math.Max(1, row.entries):0.00}\t"
                + $"{row.percent * 100:0.00}%\t{row.meth?.DeclaringType?.Assembly.GetName().Name ?? "-"}\t{row.label}");
        Write(text.ToString());
    }
}
