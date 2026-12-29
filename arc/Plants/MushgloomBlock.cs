using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Plants;

public sealed class MushgloomBlock : MushroomBlock
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 0.5, 0.875);

    internal MushgloomBlock()
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        return false;
    }

    public override bool MayPlaceOn(Level level, BlockPos pos, BlockState state)
    {
        return ForestPlantBlock.HasSolidTop(level, pos);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return MayPlaceOn(level, pos.Below(), level.GetBlockState(pos.Below()));
    }
}
