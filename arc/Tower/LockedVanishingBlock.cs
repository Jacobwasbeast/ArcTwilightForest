using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Tower;

public sealed class LockedVanishingBlock : VanishingBlock
{
    private const float LockedResistance = 6000000.0f;
    private const float UnlockPitch = 0.6f;

    internal LockedVanishingBlock() : base(0) => RegisterDefaultState(DefaultBlockState.SetValue(Locked, true));

    internal static BooleanProperty Locked { get; } = (BooleanProperty)BooleanProperty.Create("locked");

    public override float GetExplosionResistance(BlockState state, LevelSource levelSource, BlockPos pos,
        Entity entity)
    {
        return state.GetValue(Locked)
            ? LockedResistance
            : base.GetExplosionResistance(state, levelSource, pos, entity);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!state.GetValue(Locked) || held.GetItem() != TwilightDevices.TowerKey)
            return base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide);
        if (level.IsClientSide)
            return true;
        held.Shrink(1);
        level.SetBlockAndUpdate(pos, state.SetValue(Locked, false));
        level.PlaySound(null, pos, TwilightSounds.VanishUnlock, SoundSource.Blocks, QuietVolume, UnlockPitch,
            TwilightSounds.Range);
        return true;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Active, Locked }, 2);
    }
}
