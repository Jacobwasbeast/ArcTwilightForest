using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Plants;

public abstract class HangingPlantBlock : Bush
{
    private static readonly Tag<Block> s_holders =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":plants_hang_on"));

    private readonly AABB _shape;

    protected HangingPlantBlock(AABB shape)
    {
        _shape = shape;
        SetTicking(false);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => _shape;

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetMaterial().IsReplaceable() && CanSurvive(level, pos, DefaultBlockState);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return CanHangFrom(level.GetBlockState(pos.Above()));
    }

    protected virtual bool CanHangFrom(BlockState above) => s_holders.Contains(above.GetBlock());
}
