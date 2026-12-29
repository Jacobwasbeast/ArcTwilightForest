using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Spawners;

public sealed class SinisterSpawnerBlock : MobSpawnerBlock
{
    public override BlockEntity NewBlockEntity(Level level, int data) => TwilightSpawners.SinisterType.Instantiate();

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(this);

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (level.GetBlockEntity(pos) is not SinisterSpawnerEntity entity)
            return false;
        bool isEgg = SpawnEggItem.IsSpawnEgg(held.GetItem());
        ParticleType[] sparks = null;
        if (!isEgg && !(player.Abilities.Instabuild && SpawnerSparks.TryGet(held.GetItem(), out sparks)))
            return false;
        if (level.IsClientSide)
            return true;
        if (isEgg)
        {
            entity.Spawner.SetEntityId(EntityIO.GetKey(SpawnEggItem.FjGetType(held)));
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
        }
        else
        {
            entity.Spawner.SetSparks(sparks);
        }

        entity.SetChanged();
        entity.Sync();
        return true;
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        (blockEntity as SinisterSpawnerEntity)?.DropLoot(player);
    }
}
