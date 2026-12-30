using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Thorns;

internal static class ThornSides
{
    private const double Low = 0.1875;
    private const double High = 0.8125;
    private static readonly BooleanProperty[] s_sides = MakeSides();
    private static readonly AABB[] s_arms = MakeArms();

    internal static BooleanProperty Of(Direction direction) => s_sides[direction.Data3D];

    internal static AABB ArmOf(Direction direction) => s_arms[direction.Data3D];

    private static BooleanProperty[] MakeSides()
    {
        var sides = new BooleanProperty[Direction.Values.Count];
        foreach (Direction direction in Direction.Values)
            sides[direction.Data3D] = (BooleanProperty)BooleanProperty.Create(direction.GetSerializedName());
        return sides;
    }

    private static AABB[] MakeArms()
    {
        var arms = new AABB[Direction.Values.Count];
        foreach (Direction direction in Direction.Values)
        {
            arms[direction.Data3D] = AABB.NewPermanent(Start(direction.StepX), Start(direction.StepY),
                Start(direction.StepZ), End(direction.StepX), End(direction.StepY), End(direction.StepZ));
        }

        return arms;
    }

    private static double Start(int step) => step < 0 ? 0.0 : step > 0 ? High : Low;

    private static double End(int step) => step > 0 ? 1.0 : step < 0 ? Low : High;
}
