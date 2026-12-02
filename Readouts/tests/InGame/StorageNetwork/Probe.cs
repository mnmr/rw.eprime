using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using EPrimeReadouts;
using EPrimeReadouts.Core;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using StorageNetwork;
using Verse;

namespace ReadoutsStorageNetworkProbe;

/// Builds a real Storage Network (units plus an input station) in a fresh
/// colony and compares what Readouts publishes with what the colony holds:
/// network contents alone, next to stockpiled and scattered stacks, for an
/// item vanilla does not count, for rotten food, and after the input station
/// itself absorbs a stack. Mode "strata" repeats the count across two linked
/// Strata floors with combined resources on and off.
[StaticConstructorOnStartup]
public static class Probe
{
    private static readonly List<string> results = new();
    private static readonly Type RenderData = typeof(ReadoutStore).Assembly.GetType("EPrimeReadouts.GameRenderData");
    private static readonly IntVec3 origin = new(30, 0, 30);
    private static int stage, frames, started;
    private static bool done, failed;
    private static Map lower, upper;
    private static Network network;
    private static string Root => GenFilePaths.SaveDataFolderPath;

    static Probe()
    {
        var harmony = new Harmony("eprime.readouts.storagenetworkprobe");
        harmony.Patch(AccessTools.Method(typeof(Root_Play), "Update"), postfix: new HarmonyMethod(typeof(Probe), nameof(Update)));
        // Fresh quick-test colony; the run's copied save is never loaded.
        harmony.Patch(AccessTools.Method(typeof(SavedGameLoaderNow), "LoadGameFromSaveFileNow"), prefix: new HarmonyMethod(typeof(Probe), nameof(NewColony)));
    }
    private static bool NewColony()
    {
        Root_Play.SetupForQuickTestPlay();
        Find.GameInitData.PrepForMapGen();
        Find.Scenario.PreMapGenerate();
        Current.Game.InitNewGame();
        return false;
    }
    private static object Call(Type type, string method, params object[] args) => AccessTools.Method(type, method).Invoke(null, args);
    private static void Check(bool condition, string message)
    {
        if (!condition) failed = true;
        results.Add((condition ? "PASS " : "FAIL ") + message);
        File.WriteAllLines(Path.Combine(Root, "sn-results.txt"), results);
    }
    private static void Finish(Exception error = null)
    {
        Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
        done = true;
        if (error != null) results.Add("ERROR " + error);
        File.WriteAllLines(Path.Combine(Root, "sn-results.txt"), results);
        File.WriteAllText(Path.Combine(Root, "sn-done.txt"), error == null && !failed ? "PASS" : "FAIL");
    }
    private static void Update()
    {
        if (done || Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null
            || LongEventHandler.AnyEventNowOrWaiting || ++frames < 10) return;
        frames = 0;
        try
        {
            AccessTools.Field(typeof(EditWindow_Log), "canAutoOpen").SetValue(null, false);
            EditWindow_Log.wantsToOpen = false;
            if (stage == 0)
            {
                Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
                for (int i = Find.WindowStack.Count - 1; i >= 0; i--) Find.WindowStack[i].Close(false);
                lower = upper = Find.CurrentMap;
                foreach (Pawn pawn in lower.mapPawns.FreeColonistsSpawned) pawn.drafter.Drafted = true;
                if (File.ReadAllText(Path.Combine(Root, "sn-mode.txt")).Trim() == "strata") { TestStrata(); Finish(); return; }
                PrepareArea(lower);
                TestPlain();
                // The station takes the stack by itself: no probe call moves it.
                Spawn(lower, "Steel", 30, origin + new IntVec3(-2, 0, 0));
                var stock = Snapshot(lower).SearchCountOf("Steel");
                Check(stock.Total == 210 && stock.Stored == 200,
                    $"SN06 30 steel waiting on the input station: total 210 stored 200; Readouts total={stock.Total} stored={stock.Stored}");
                started = Find.TickManager.TicksGame; Find.TickManager.CurTimeSpeed = TimeSpeed.Superfast; stage = 1;
            }
            else if (stage == 1)
            {
                if (network.CountOf(ThingDefOf.Steel) < 180)
                {
                    if (Find.TickManager.TicksGame - started > 5000) throw new Exception("input station never absorbed the steel");
                    return;
                }
                Find.TickManager.CurTimeSpeed = TimeSpeed.Paused;
                int onMap = lower.listerThings.ThingsOfDef(ThingDefOf.Steel).Sum(t => t.stackCount);
                var snapshot = Snapshot(lower); var stock = snapshot.SearchCountOf("Steel");
                Check(onMap == 30 && stock.Total == 210 && stock.Stored == 200,
                    $"SN07 input station absorbed the stack ({onMap} steel left on the map, 180 in the network): total 210 stored 200; Readouts total={stock.Total} stored={stock.Stored}");
                int vanilla = lower.resourceCounter.GetCount(ThingDefOf.Steel);
                snapshot.Counts.TryGetValue("Steel", out int basis);
                Check(vanilla == 200 && basis == 200, $"SN08 group basis equals the game's own readout: game={vanilla} Readouts={basis}");
                // Published data follows the player's count options.
                EPrimeReadoutsMod.Settings.searchStorageOnly = false;
                Call(RenderData, "Reset");
                object published = Call(RenderData, "Get", lower, ReadoutStore.Current);
                var counts = (RenderCountSnapshot)published.GetType().GetProperty("Counts").GetValue(published);
                Check(counts.SearchCountOf("Steel").Total == 210, $"SN09 published panel data shows 210 steel; shows {counts.SearchCountOf("Steel").Total}");
                Finish();
            }
        }
        catch (Exception error) { Finish(error); }
    }
    private static void PrepareArea(Map map)
    {
        foreach (IntVec3 cell in CellRect.CenteredOn(origin, 12))
        {
            foreach (Thing thing in cell.GetThingList(map).ToArray())
                if (thing is not Pawn && thing is not MapPortal) thing.Destroy(DestroyMode.Vanish);
            map.terrainGrid.SetTerrain(cell, TerrainDefOf.Concrete);
            map.roofGrid.SetRoof(cell, null);
            map.fogGrid.Unfog(cell);
        }
        var zone = new Zone_Stockpile(StorageSettingsPreset.DefaultStockpile, map.zoneManager);
        zone.settings.filter.SetAllowAll(null); map.zoneManager.RegisterZone(zone);
        foreach (IntVec3 cell in new CellRect(origin.x + 3, origin.z - 2, 8, 5)) zone.AddCell(cell);
        foreach (string def in new[] { "Steel", "Gun_Revolver", "Meat_Cow" })
            foreach (Thing thing in map.listerThings.ThingsOfDef(ThingDef.Named(def)).ToArray()) thing.Destroy(DestroyMode.Vanish);
    }
    private static Thing Make(string def, int count)
    {
        var thing = ThingMaker.MakeThing(ThingDef.Named(def)); thing.stackCount = count; return thing;
    }
    private static Thing Spawn(Map map, string def, int count, IntVec3 position) => GenSpawn.Spawn(Make(def, count), position, map);
    private static Building Build(Map map, string def, IntVec3 position)
    {
        var building = (Building)ThingMaker.MakeThing(ThingDef.Named(def));
        building.SetFaction(Faction.OfPlayer);
        return (Building)GenSpawn.Spawn(building, position, map);
    }
    /// Two adjacent 8-stack units and an input station beside them.
    private static Network BuildNetwork(Map map, bool withInput)
    {
        Building unit = Build(map, "NS_Unit_Basic", origin + new IntVec3(-3, 0, 0));
        Build(map, "NS_Unit_Basic", origin + new IntVec3(-4, 0, 0));
        if (withInput) Build(map, "NS_InputStation", origin + new IntVec3(-2, 0, 0));
        Network built = unit.GetComp<CompNetNode>().Network;
        Check(built != null && built.Units.Count == 2 && built.Inputs.Count == (withInput ? 1 : 0),
            $"real network on map {map.uniqueID}: {built?.Units.Count} units, {built?.Inputs.Count} input stations");
        return built;
    }
    private static void Absorb(Network into, string def, int count)
    {
        Thing thing = Make(def, count);
        int taken = into.TryAbsorb(thing);
        if (taken != count) throw new Exception($"network took {taken} of {count} {def}");
    }
    private static RenderCountSnapshot Snapshot(Map map)
    {
        foreach (Map level in new[] { lower, upper }.Distinct()) level.resourceCounter.UpdateResourceCounts();
        return (RenderCountSnapshot)Call(typeof(GameCounts), "BuildSnapshot", map,
            new CountSnapshotOptions(false, true,new PlannedWorkOptions(false, false, false)));
    }
    private static string Show(RenderCountSnapshot snapshot, string def)
    {
        var stock = snapshot.SearchCountOf(def); snapshot.Counts.TryGetValue(def, out int basis);
        return $"Readouts total={stock.Total} stored={stock.Stored} group basis={basis}";
    }
    private static bool Is(RenderCountSnapshot snapshot, string def, int total, int stored, int basis)
    {
        var stock = snapshot.SearchCountOf(def); snapshot.Counts.TryGetValue(def, out int counted);
        return stock.Total == total && stock.Stored == stored && stock.Unforbidden == total && counted == basis;
    }
    private static void TestPlain()
    {
        network = BuildNetwork(lower, withInput: true);
        Absorb(network, "Steel", 75); Absorb(network, "Steel", 75);
        var snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 150, 150, 150), "SN01 150 steel in the network, none on the map: 150; " + Show(snapshot, "Steel"));
        Spawn(lower, "Steel", 20, origin + new IntVec3(4, 0, 0));
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 170, 170, 170), "SN02 plus 20 steel in a stockpile: 170; " + Show(snapshot, "Steel"));
        Spawn(lower, "Steel", 10, origin + new IntVec3(-6, 0, 4));
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 180, 170, 170), "SN03 plus 10 steel lying outside storage: total 180 stored 170; " + Show(snapshot, "Steel"));
        Absorb(network, "Gun_Revolver", 1);
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Gun_Revolver", 1, 1, 1), "SN04 a revolver (not counted by the game) in the network: 1; " + Show(snapshot, "Gun_Revolver"));
        Thing rotten = Make("Meat_Cow", 10);
        rotten.TryGetComp<CompRottable>().RotProgress = 1e9f;
        if (network.TryAbsorb(rotten) != 10) throw new Exception("network refused rotten meat");
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Meat_Cow", 0, 0, 0), "SN05 10 rotten meat in the network: 0, as the game counts it; " + Show(snapshot, "Meat_Cow"));
    }
    // Reflection only: a Strata-typed field or lambda breaks type loading when Strata is absent.
    private static void Combined(bool value) => AccessTools.Field(AccessTools.TypeByName("Strata.StrataResources"), "Combined").SetValue(null, value);
    private static void TestStrata()
    {
        DebugSettings.godMode = true;
        PrepareArea(lower);
        var stairs = (MapPortal)ThingMaker.MakeThing(ThingDef.Named("Strata_StairsBuildUp"));
        stairs.SetFaction(Faction.OfPlayer); GenSpawn.Spawn(stairs, origin + new IntVec3(-8, 0, 0), lower);
        upper = stairs.GetOtherMap();
        Check(upper != null && upper != lower, "ST00 real Strata stairs open a linked upper floor");
        PrepareArea(upper);
        Combined(true);
        Network high = BuildNetwork(upper, withInput: false);
        Absorb(high, "Steel", 75); Absorb(high, "Steel", 75);
        var snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 150, 150, 150), "ST01 150 steel in the upstairs network seen from downstairs: 150; " + Show(snapshot, "Steel"));
        Spawn(lower, "Steel", 20, origin + new IntVec3(4, 0, 0));
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 170, 170, 170), "ST02 plus 20 steel in a downstairs stockpile: 170; " + Show(snapshot, "Steel"));
        Check(snapshot.Equals(Snapshot(upper)), "ST03 both floors publish equal counts");
        Network low = BuildNetwork(lower, withInput: false);
        Absorb(low, "Steel", 40); Absorb(high, "Gun_Revolver", 1);
        snapshot = Snapshot(lower);
        Check(Is(snapshot, "Steel", 210, 210, 210), "ST04 plus a downstairs network holding 40: 210, each network once; " + Show(snapshot, "Steel"));
        Check(Is(snapshot, "Gun_Revolver", 1, 1, 1), "ST05 a revolver in the upstairs network seen from downstairs: 1; " + Show(snapshot, "Gun_Revolver"));
        Combined(false);
        snapshot = Snapshot(lower); var above = Snapshot(upper);
        Check(Is(snapshot, "Steel", 60, 60, 60) && Is(above, "Steel", 150, 150, 150),
            "ST06 combined resources off: downstairs 60, upstairs 150; downstairs " + Show(snapshot, "Steel") + "; upstairs " + Show(above, "Steel"));
        Combined(true);
        snapshot = Snapshot(upper);
        Check(Is(snapshot, "Steel", 210, 210, 210), "ST07 combined resources back on: 210 from upstairs; " + Show(snapshot, "Steel"));
        Call(RenderData, "Reset");
        object published = Call(RenderData, "Get", lower, ReadoutStore.Current);
        var counts = (RenderCountSnapshot)published.GetType().GetProperty("Counts").GetValue(published);
        Check(counts.SearchCountOf("Steel").Total == 210, $"ST08 published panel data shows 210 steel; shows {counts.SearchCountOf("Steel").Total}");
    }
}
