using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Tower;

public sealed class AntibuilderBlock : Block, IEntityBlock
{
    internal AntibuilderBlock() : base(Material.Wood, MaterialColor.Sand)
    {
        BlockEntity = true;
        DerivedInit();
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightDevices.AntibuilderType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;
}
