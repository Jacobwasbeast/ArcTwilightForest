using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Thorns;

public sealed class BurntThornsBlock : ThornsBlock
{
    internal BurntThornsBlock() : base(MaterialColor.Stone)
    {
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!level.IsClientSide && entity is LivingEntity or IProjectile or Fireball)
            level.DestroyBlock(pos, false);
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player) => false;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;
}
