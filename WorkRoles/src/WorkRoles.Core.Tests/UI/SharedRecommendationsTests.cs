namespace WorkRoles.Core.Tests.UI;

/// The roles offered for a multi-selection: recommended for every selected
/// colonist and still missing from at least one of them.
public class SharedRecommendationsTests
{
    private static string Shared(int[][] recommended, int[][] held)
    {
        var into = new List<int>();
        SharedRecommendations.Collect(recommended, held, into);
        return string.Join(",", into);
    }

    [Test]
    public async Task OffersRolesEveryColonistIsRecommendedAndSomeoneStillLacks()
    {
        // Miner 1, Cook 2, Hauler 3, Doctor 4.
        int[][] recommended =
        [
            [3, 1, 2],      // first colonist's order decides the chip order
            [1, 3, 4],
            [2, 1, 3],
        ];
        int[][] held =
        [
            [3],            // holds Hauler
            [3, 4],         // holds Hauler and Doctor
            [3, 2],         // holds Hauler and Cook
        ];

        // Hauler: all hold it. Cook and Doctor: not recommended for everyone.
        await Assert.That(Shared(recommended, held)).IsEqualTo("1");

        // One colonist drops Hauler: it is offered again, in the first
        // colonist's recommended order.
        held[1] = [4];
        await Assert.That(Shared(recommended, held)).IsEqualTo("3,1");
    }

    [Test]
    public async Task AColonistWithoutRecommendationsLeavesNothingShared()
    {
        await Assert.That(Shared([[1, 2], []], [[], []])).IsEqualTo("");
        await Assert.That(Shared([], [])).IsEqualTo("");
    }

    [Test]
    public async Task SelectionRevisionMovesOnlyWhenMembershipChanges()
    {
        string[] order = ["a", "b", "c"];
        var selection = new ListSelection<string>();
        selection.Click("a");
        int clicked = selection.Revision;

        selection.Retain(order);
        selection.Retain(new[] { "a", "b" });
        await Assert.That(selection.Revision).IsEqualTo(clicked);

        selection.Toggle("b");
        int toggled = selection.Revision;
        await Assert.That(toggled).IsNotEqualTo(clicked);

        selection.Retain(new[] { "a", "c" });
        await Assert.That(selection.Revision).IsNotEqualTo(toggled);
        await Assert.That(selection.Single).IsEqualTo("a");
    }
}
