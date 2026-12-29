using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Bosses;

public sealed class BossSpawnerBlock : Block, IEntityBlock
{
    internal BossSpawnerBlock(BossSummons summons) : base(Material.Stone)
    {
        Summons = summons;
        BlockEntity = true;
        DerivedInit();
    }

    internal BossSummons Summons { get; }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightBosses.SpawnerType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;
}
