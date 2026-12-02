using WorkRoles.Core.Recs;

namespace WorkRoles.Core.Tests.Planner;

/// User report 2026-11-29: Doctor with colonyMin 2 / coverage 25% and the
/// path Nurse 0-5, Medic 5-15, Doctor 15-21. The colony's best medic
/// (Medicine 12) must hold Doctor rather than a 0-skill colonist.
public class DoctorMinimumPathScenarioTests
{
    private const int Doctor = 1, Medic = 2, Nurse = 3;

    private static RecsProjection Catalog()
    {
        var recs = new RecsProjection().WorkType("Doctoring", "Medicine", 100, "Operate", "Tend", "Feed");
        recs.RoleByGiver(Doctor, 2, 25, "Operate", "Tend", "Feed");
        recs.RoleByGiver(Medic, 0, 0, "Tend", "Feed");
        recs.RoleByGiver(Nurse, 0, 0, "Feed");
        recs.Path(RecsTestBed.Path(10, (Nurse, 0, 5), (Medic, 5, 15), (Doctor, 15, 21)));
        return recs;
    }

    private static PawnView Pawn(int medicine, SignalBucket signal)
    {
        var pawn = new PawnView { CapableWorkTypes = { "Doctoring" } };
        pawn.SkillLevels["Medicine"] = medicine;
        pawn.SignalBuckets["Medicine"] = signal;
        return pawn;
    }

    private static string Roles(RecommendationPlan plan, int pawn) =>
        string.Join(",", Enumerable.Range(0, plan.RoleCountAt(pawn)).Select(index => plan.RoleAt(pawn, index)));

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task BestMedicBelowTheDoctorBandHoldsDoctorOverAnUnskilledHolder(bool unskilledHolderPinned)
    {
        PawnView best = Pawn(12, SignalBucket.Great);
        PawnView second = Pawn(8, SignalBucket.Neutral);
        PawnView unskilled = Pawn(0, SignalBucket.Neutral);
        unskilled.Existing.Add(new AssignmentView { RoleId = Doctor, Enabled = true, Pinned = unskilledHolderPinned });

        RecommendationPlan plan = Catalog().Plan(best, second, unskilled);
        Console.WriteLine($"pinned={unskilledHolderPinned} best=[{Roles(plan, 0)}] second=[{Roles(plan, 1)}] unskilled=[{Roles(plan, 2)}]");

        await Assert.That(RecsProjection.Holds(plan, 0, Doctor)).IsTrue();
        // Colony minimum 2 is two Doctors: a pinned holder is one of them,
        // otherwise the second-best medic is, below the Doctor band or not.
        await Assert.That(RecsProjection.Holds(plan, 1, Doctor)).IsEqualTo(!unskilledHolderPinned);
        await Assert.That(RecsProjection.Holds(plan, 2, Doctor)).IsEqualTo(unskilledHolderPinned);
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task PathTargetStaysAboveTheBroaderRoleThatCoversIt(bool targetPathActive)
    {
        // Smith includes the fabrication bench; Fabricator is that one job and
        // the target of a path Smith trains toward. Fabricator is only useful
        // above Smith (bench bills first), so Smith's minimum-pick bonus must
        // not lift it past Fabricator. Below the Fabricator band the colonist
        // holds only Smith.
        var recs = new RecsProjection().WorkType("Crafting", "Crafting", 100, "Fabricate", "MakeWeapons");
        const int smith = 1, fabricator = 2;
        recs.RoleByGiver(smith, 2, 0, "Fabricate", "MakeWeapons");
        recs.RoleByGiver(fabricator, 0, 100, "Fabricate");
        recs.Path(RecsTestBed.Path(fabricator, (smith, 4, 21), (fabricator, 8, 21)));
        var pawn = new PawnView { CapableWorkTypes = { "Crafting" } };
        pawn.SkillLevels["Crafting"] = targetPathActive ? 20 : 6;
        pawn.SignalBuckets["Crafting"] = SignalBucket.Great;

        RecommendationPlan plan = recs.Plan(pawn);

        await Assert.That(Roles(plan, 0)).IsEqualTo(targetPathActive ? "2,1" : "1");
    }

    [Test]
    public async Task TrainingPlacesComeOnlyFromCoverageAboveTheColonyMinimum()
    {
        // Eight colonists at 50% coverage need four medical workers; colony
        // minimum 2 makes two of them Doctors and leaves two training places.
        PawnView[] pawns =
        [
            Pawn(12, SignalBucket.Neutral), Pawn(11, SignalBucket.Neutral),
            Pawn(10, SignalBucket.Neutral), Pawn(9, SignalBucket.Neutral),
            Pawn(0, SignalBucket.Neutral), Pawn(0, SignalBucket.Neutral),
            Pawn(0, SignalBucket.Neutral), Pawn(0, SignalBucket.Neutral),
        ];
        var recs = new RecsProjection().WorkType("Doctoring", "Medicine", 100, "Operate", "Tend", "Feed");
        recs.RoleByGiver(Doctor, 2, 50, "Operate", "Tend", "Feed");
        recs.RoleByGiver(Medic, 0, 0, "Tend", "Feed");
        recs.RoleByGiver(Nurse, 0, 0, "Feed");
        recs.Path(RecsTestBed.Path(10, (Nurse, 0, 5), (Medic, 5, 15), (Doctor, 15, 21)));

        RecommendationPlan plan = recs.Plan(pawns);
        string[] roles = [.. Enumerable.Range(0, pawns.Length).Select(pawn => Roles(plan, pawn))];

        await Assert.That(roles).IsEquivalentTo(["1", "1", "2", "2", "", "", "", ""]);
    }
}
