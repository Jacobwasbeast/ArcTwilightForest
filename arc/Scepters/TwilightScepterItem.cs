using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

public sealed class TwilightScepterItem : ScepterItem
{
    private const int Uses = 99;
    private const float PitchRange = 0.2f;

    internal TwilightScepterItem() : base(Uses)
    {
    }

    protected override InteractionResult Cast(Level level, Player player, InteractionHand hand, ItemInstance held)
    {
        float pitch = (level.Random.NextFloat() - level.Random.NextFloat()) * PitchRange + 1.0f;
        level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.TwilightCast, SoundSource.Players, 1.0f,
            pitch, TwilightSounds.Range);
        if (!level.IsClientSide)
        {
            level.AddEntity(new TwilightBolt(level, player));
            Spend(held, player);
        }

        return InteractionResult.Success;
    }
}
