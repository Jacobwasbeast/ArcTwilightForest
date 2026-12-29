using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Plants;

public sealed class RootStrandBlock : HangingPlantBlock, IBonemealableBlock
{
    internal RootStrandBlock() : base(AABB.NewPermanent(0.125, 0.0, 0.125, 0.875, 1.0, 0.875))
    {
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        return CanGrowInto(level, FindTip(level, pos));
    }

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) => true;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        BlockPos tip = FindTip(level, pos);
        if (CanGrowInto(level, tip))
            level.SetBlockAndUpdate(tip, DefaultBlockState);
    }

    protected override bool CanHangFrom(BlockState above) => above.GetBlock() == this || base.CanHangFrom(above);

    private BlockPos FindTip(Level level, BlockPos pos)
    {
        do
        {
            pos = pos.Below();
        }
        while (level.GetBlockState(pos).GetBlock() == this);

        return pos;
    }

    private static bool CanGrowInto(Level level, BlockPos pos)
    {
        return pos.Y >= 0 && level.GetBlockState(pos).GetMaterial().IsReplaceable();
    }
}
