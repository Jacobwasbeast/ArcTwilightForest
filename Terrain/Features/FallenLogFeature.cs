using ArcTwilightForest.Bushes;
using ArcTwilightForest.HollowLogs;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class FallenLogFeature : Feature
{
    private const int Shortest = 3;
    private const int Lengths = 4;
    private const int HighestFloat = 10;

    private readonly Block _log;
    private readonly LyingHollowLogBlock _hollow;

    internal FallenLogFeature(Block log, LyingHollowLogBlock hollow) : base(false)
    {
        _log = log;
        _hollow = hollow;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        bool isAllHollow = random.NextBoolean();
        bool isAlongX = random.NextBoolean();
        int length = Shortest + random.NextInt(Lengths);
        if (!ForestSurface.IsClear(level, origin, isAlongX ? length : 2, 2, isAlongX ? 2 : length, true))
            return false;
        if (level.GetBlockState(origin).GetMaterial().IsLiquid() && random.NextInt(5) == 0)
            origin = Float(level, origin);
        Direction along = isAlongX ? Direction.East : Direction.South;
        Direction across = isAlongX ? Direction.South : Direction.East;
        BlockState solid = Lay(along);
        BlockState hollow = _hollow.Along(along.Axis)
            .SetValue(LyingHollowLogBlock.Lining, PickLining(level, random, origin));
        for (int i = 0; i < length; ++i)
        {
            BlockPos pos = origin.Relative(across).Relative(along, i);
            ForestEdits.Set(level, pos, isAllHollow || random.NextInt(3) == 0 ? hollow : solid);
            if (random.NextInt(3) > 0)
                PlaceMoss(level, pos.Above());
        }

        if (random.NextInt(3) > 0)
        {
            BlockPos branch = origin.Relative(along, random.NextInt(length)).Relative(across, random.NextInt(2) * 2);
            ForestEdits.Set(level, branch, Lay(across));
            if (random.NextBoolean())
                PlaceMoss(level, branch.Above());
        }

        return true;
    }

    private BlockState Lay(Direction direction)
    {
        return _log.DefaultBlockState.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, direction.Axis);
    }

    private static BlockPos Float(Level level, BlockPos origin)
    {
        for (int i = 0; i < HighestFloat; ++i)
        {
            if (level.IsEmptyBlock(origin.Above(i + 1)))
                return origin.Above(i);
        }

        return origin;
    }

    private static void PlaceMoss(Level level, BlockPos pos)
    {
        if (BushSnow.IsSnow(level.GetBlockState(pos.Below(2))))
            return;
        bool isWet = level.GetBlock(pos) == GameBlocks.Water;
        ForestEdits.Set(level, pos,
            isWet ? GameBlocks.Seagrass.DefaultBlockState : TwilightPlants.MossPatch.DefaultBlockState);
    }

    private static LogLining PickLining(Level level, Random random, BlockPos pos)
    {
        if (BushSnow.IsSnow(level.GetBlockState(pos)))
            return LogLining.Snow;
        if (level.GetBlockState(pos).GetMaterial().IsLiquid())
            return LogLining.Empty;
        if (random.NextInt(5) == 0)
            return LogLining.MossAndGrass;
        return random.NextInt(3) == 0 ? LogLining.Moss : LogLining.Empty;
    }
}
