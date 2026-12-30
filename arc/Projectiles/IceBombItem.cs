using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Projectiles;

public sealed class IceBombItem : Item
{
    private const int StackLimit = 16;
    private const float Offset = -5.0f;
    private const float Speed = 1.25f;
    private const float Volume = 0.5f;

    internal IceBombItem() => SetMaxStackSize(StackLimit);

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.IceBombFired, SoundSource.Players, Volume,
            0.4f / (level.Random.NextFloat() * 0.4f + 0.8f), TwilightSounds.Range);
        if (!level.IsClientSide)
        {
            var bomb = new IceBomb(level, player);
            bomb.ShootFromRotation(player, player.XRot, player.YRot, Offset, Speed, 1.0f);
            level.AddEntity(bomb);
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
        }

        return new InteractionResultHolder(InteractionResult.Success, held);
    }
}
