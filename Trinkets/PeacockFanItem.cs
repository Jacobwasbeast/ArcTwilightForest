using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class PeacockFanItem : Item
{
    internal const float LowestPitch = 0.3f;
    internal const float PitchRange = 0.7f;
    private const int Uses = 1024;
    private const int WaveTicks = 20;
    private const double Leap = 1.5;
    private const double LeapDrift = 1.05;
    private const double GlideLift = 1.25;
    private const double GlidePush = 0.1;
    private const double GlideSpeed = 2.0;
    private const double GlideTurn = 0.5;

    internal PeacockFanItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Rare;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Block;

    public override int GetUseDuration(ItemInstance itemInstance) => WaveTicks;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance fan = player.GetItemInHand(hand);
        bool isLeap = !player.OnGround && !player.IsSwimming() && !FeatherFall.IsActive(player);
        if (level.IsClientSide)
        {
            Lift(player, isLeap);
            return new InteractionResultHolder(InteractionResult.Success, fan);
        }

        fan.HurtAndBreak(FanGust.Blow(level, player, this) + 1, player);
        if (isLeap)
            FeatherFall.Begin(player);
        else
            FanGust.Show(player);
        level.PlaySound(null, player.X, player.Y, player.Z, TwilightSounds.FanWhoosh, SoundSource.Players,
            1.0f + level.Random.NextFloat(), level.Random.NextFloat() * PitchRange + LowestPitch,
            TwilightSounds.Range);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, fan);
    }

    private static void Lift(Player player, bool isLeap)
    {
        if (player.IsFallFlying())
        {
            Vec3 look = player.GetLookAngle();
            player.Xd += Glide(look.X, player.Xd);
            player.Yd += Glide(look.Y, player.Yd) + GlideLift;
            player.Zd += Glide(look.Z, player.Zd);
        }

        if (!isLeap)
            return;
        player.Xd *= LeapDrift;
        player.Yd = Leap;
        player.Zd *= LeapDrift;
    }

    private static double Glide(double look, double speed) =>
        look * GlidePush + (look * GlideSpeed - speed) * GlideTurn;
}
