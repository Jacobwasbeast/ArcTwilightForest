using System.Numerics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Building;

internal static class SideFlags
{
    internal static BooleanProperty[] All { get; } =
    {
        Make("down"), Make("up"), Make("north"), Make("south"), Make("west"), Make("east")
    };

    internal static bool Has(BlockState state, Direction side) => state.GetValue(All[side.Data3D]);

    internal static BlockState With(BlockState state, Direction side, bool isSet) =>
        state.SetValue(All[side.Data3D], isSet);

    internal static BlockState Clear(BlockState state)
    {
        foreach (BooleanProperty side in All)
            state = state.SetValue(side, false);
        return state;
    }

    internal static int GetMask(BlockState state)
    {
        int mask = 0;
        for (int i = 0; i < All.Length; ++i)
            if (state.GetValue(All[i]))
                mask |= 1 << i;
        return mask;
    }

    internal static int Count(BlockState state) => BitOperations.PopCount((uint)GetMask(state));

    internal static BlockState Rotate(BlockState state, Rotation rotation)
    {
        BlockState turned = state;
        foreach (Direction side in Direction.Values)
            turned = With(turned, rotation.Rotate(side), Has(state, side));
        return turned;
    }

    internal static BlockState Mirror(BlockState state, Mirror mirror)
    {
        BlockState turned = state;
        foreach (Direction side in Direction.Values)
            turned = With(turned, mirror.Apply(side), Has(state, side));
        return turned;
    }

    private static BooleanProperty Make(string name) => (BooleanProperty)BooleanProperty.Create(name);
}
