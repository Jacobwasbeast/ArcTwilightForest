using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Thorns;

public sealed class ThornPotBlock : FlowerPotBlock
{
    private const int NoLegacyData = -1;

    internal ThornPotBlock(Block thorns) : base(thorns, NoLegacyData)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        level.SetBlock(pos, PottedFor(null).DefaultBlockState, UpdateAll, false);
        return true;
    }
}
