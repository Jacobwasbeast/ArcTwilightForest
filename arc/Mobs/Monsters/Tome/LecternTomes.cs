using Arc.Api.Event.Player;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Tome;

internal static class LecternTomes
{
    internal static void Register() => UseBlockCallback.Event.Register(Place);

    private static InteractionResult Place(Player player, Level level, InteractionHand hand, HitResult hitResult)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.Abilities.MayBuild || !SpawnEggItem.IsSpawnEgg(held.GetItem()) ||
            SpawnEggItem.FjGetType(held) != TomeMonsters.DeathTome.GameType)
            return InteractionResult.Pass;
        BlockPos pos = hitResult.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not LecternBlock || state.GetValue(LecternBlock.HasBook))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        var tome = new DeathTome(level) { IsOnLectern = true };
        tome.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, state.GetValue(LecternBlock.Facing()).ToYRot(), 0.0f);
        level.AddEntity(tome);
        level.PlaySound(null, pos, SoundEvents.BookPut, SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }
}
