using Arc.Api.Entity;
using Arc.Api.Event.Player;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters.Tome;

internal static class TomeMonsters
{
    internal static MobKind DeathTome { get; private set; }
    internal static ResourceLocation TornPages { get; } =
        new(TwilightForestMod.Id, "entities/death_tome_hurt");

    internal static void Register()
    {
        DeathTome = MobRegistry.Add("death_tome",
            MobRegistry.Build<DeathTome>(SpawnGroup.Monster, (type, level) => new DeathTome(level), 0.75f, 1.5f),
            MobVoice.Of("death_tome"), 0x774E22, 0xDBCDBE).MakeFallProof();
        Tome.DeathTome.DefineData(DeathTome.GameType);
        UseBlockCallback.Event.Register(PutOnLectern);
    }

    private static InteractionResult PutOnLectern(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance egg = player.GetItemInHand(hand);
        if (!SpawnEggItem.IsSpawnEgg(egg.GetItem()) || SpawnEggItem.FjGetType(egg) != DeathTome.GameType)
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not LecternBlock || state.GetValue(LecternBlock.HasBook))
            return InteractionResult.Pass;
        level.PlaySound(null, pos, SoundEvents.BookPut, SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
        if (level.IsClientSide)
            return InteractionResult.Success;
        Place(level, pos);
        if (!player.Abilities.Instabuild)
            egg.Shrink(1);
        return InteractionResult.Success;
    }

    internal static void Place(Level level, BlockPos pos)
    {
        var tome = new DeathTome(level);
        tome.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5,
            level.GetBlockState(pos).GetValue(LecternBlock.Facing()).ToYRot(), 0.0f);
        tome.IsOnLectern = true;
        tome.FinalizeMobSpawn(level.GetCurrentDifficultyAt(pos), null, "");
        level.AddEntity(tome);
    }
}
