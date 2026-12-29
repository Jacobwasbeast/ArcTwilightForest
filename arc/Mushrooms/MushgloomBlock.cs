using ArcTwilightForest.Plants;
using ArcTwilightForest.Soil;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mushrooms;

public sealed class MushgloomBlock : MushroomBlock
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 0.5, 0.875);

    internal MushgloomBlock()
    {
    }

    internal static void GrowGiant(Level level, BlockPos pos, Random random)
    {
        BlockState small = level.GetBlockState(pos);
        level.RemoveBlock(pos);
        if (!new GiantMushgloomFeature(true).Place(level, random, pos))
            level.SetBlockAndUpdate(pos, small);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        return false;
    }

    public override bool MayPlaceOn(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is UberousSoilBlock || ForestPlantBlock.HasSolidTop(level, pos);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return MayPlaceOn(level, pos.Below(), level.GetBlockState(pos.Below()));
    }
}
