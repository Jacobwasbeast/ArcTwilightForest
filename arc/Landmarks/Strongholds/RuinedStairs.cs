using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class RuinedStairs : StrongholdPiece
{
    private const int HighestClimb = TerrainHeights.SeaLevel + 5;
    private const int Steps = 5;

    private readonly bool _isAscending;

    internal RuinedStairs(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 2, entry.Y < HighestClimb ? 1 : 6, 5, 10, 10), facing) =>
        _isAscending = entry.Y < HighestClimb;

    internal override bool IsGuarded => false;

    internal override BeardKind Beard => BeardKind.None;
    internal override int SpawnList => -1;

    internal override void Grow(StrongholdGrowth growth) =>
        growth.ExtendRuins(this, Rotation.None, 2, _isAscending ? 6 : 1, 10);

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.BuildRuins(canvas, 4, 9, 9);
        StrongholdWalls.OpenRuinDoor(canvas, 2, _isAscending ? 1 : 6, 0, false);
        StrongholdWalls.OpenRuinDoor(canvas, 2, _isAscending ? 6 : 1, 9, false);
        BlockState stair = StrongholdBlocks.MakeStair(_isAscending ? Direction.North : Direction.South);
        for (int step = 1; step <= Steps; ++step)
            BuildStep(canvas, stair, step, _isAscending ? step + 2 : 7 - step);
        BuildStep(canvas, GameBlocks.StoneBricks.DefaultBlockState, Steps, _isAscending ? 8 : 1);
    }

    private static void BuildStep(PieceCanvas canvas, BlockState state, int y, int z)
    {
        if (canvas.Get(0, y, z).GetMaterial() != Material.Air || canvas.Get(4, y, z).GetMaterial() != Material.Air)
            canvas.Fill(state, 1, y, z, 3, y, z);
    }
}
