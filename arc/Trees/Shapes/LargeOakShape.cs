using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features.Trees;

namespace ArcTwilightForest.Trees.Shapes;

internal sealed class LargeOakShape : BigTreeFeature
{
    private readonly TreePalette _palette;

    internal LargeOakShape(TreePalette palette, bool notifies) : base(notifies) => _palette = palette;

    public override bool SetBlock(Level level, BlockPos pos, BlockState state, int flags)
    {
        BlockState planted = state.GetBlock() is LeafBlock
            ? _palette.Leaves
            : _palette.Log.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty,
                state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty));
        return base.SetBlock(level, pos, planted, flags);
    }
}
