using ArcTwilightForest.Gear;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

public sealed class FortificationScepterItem : ScepterItem
{
    private const int Uses = 9;
    private const int ShieldCount = 5;
    private const int RestTicks = 1200;
    private const float PitchRange = 0.2f;

    internal FortificationScepterItem() : base(Uses)
    {
    }

    protected override InteractionResult Cast(Level level, Player player, InteractionHand hand, ItemInstance held)
    {
        if (!level.IsClientSide)
        {
            Fortification.Raise(player, ShieldCount);
            Wear.Spend(held, 1, player);
        }

        level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.ShieldRaise, SoundSource.Players, 1.0f,
            (level.Random.NextFloat() - level.Random.NextFloat()) * PitchRange + 1.0f, TwilightSounds.Range);
        if (!player.Abilities.Instabuild)
            player.Field0x738.AddCooldown(this, RestTicks);
        return InteractionResult.Success;
    }
}
