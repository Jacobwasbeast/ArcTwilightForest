using ArcTwilightForest.Building;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal static class PalaceBlocks
{
    internal static BlockState Wall { get; } = TwilightMasonry.AuroraBlock.DefaultBlockState;
    internal static BlockState Pillar { get; } = Lay(DirectionAxis.Y);
    internal static BlockState BeamX { get; } = Lay(DirectionAxis.X);
    internal static BlockState BeamZ { get; } = Lay(DirectionAxis.Z);
    internal static BlockState Planks { get; } = GameBlocks.BirchPlanks.DefaultBlockState;
    internal static BlockState Slab { get; } = MakeSlab(HalfSlabBlock.Bottom);
    internal static BlockState TopSlab { get; } = MakeSlab(HalfSlabBlock.Top);
    internal static BlockState Ice { get; } = GameBlocks.Ice.DefaultBlockState;
    internal static BlockState PackedIce { get; } = GameBlocks.PackedIce.DefaultBlockState;
    internal static BlockState Glowstone { get; } = GameBlocks.Glowstone.DefaultBlockState;

    internal static BlockState PickSlab(bool isTop) => isTop ? TopSlab : Slab;

    private static BlockState Lay(DirectionAxis axis) => TwilightMasonry.AuroraPillar.DefaultBlockState
        .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, axis);

    private static BlockState MakeSlab(HalfSlabBlockHalf half) =>
        GameBlocks.BirchSlab.DefaultBlockState.SetValue(HalfSlabBlock.Type, half);
}
