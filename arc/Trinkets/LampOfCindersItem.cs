using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Thorns;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class LampOfCindersItem : Item
{
    private const int Uses = 1024;
    private const int LongestUse = 72000;
    private const int ChargeTicks = 12;
    private const int Range = 4;
    private const int Puffs = 6;
    private const int BurnSeconds = 5;
    private const double Reach = 2.0;
    private const int TouchSparks = 10;
    private const double TouchSpread = 0.3;
    private const float TouchVolume = 0.5f;
    private const float TouchPitch = 1.5f;
    private const float BlastVolume = 1.5f;
    private const float BlastPitch = 0.8f;

    internal LampOfCindersItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;

    public override int GetEnchantmentValue() => 0;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (!TwilightThorns.HoldsLeaves(level.GetBlock(pos)))
            return InteractionResult.Pass;
        if (simulate || level is not ServerLevel server)
            return InteractionResult.Success;
        Burn(level, pos);
        level.PlaySound(null, pos, TwilightSounds.LampBurn, player.GetSoundSource(), TouchVolume, TouchPitch,
            TwilightSounds.Range);
        Spark(server, ParticleType.ParticleSmoke, pos);
        Spark(server, ParticleType.ParticleFlame, pos);
        return InteractionResult.Success;
    }

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity,
        int remainingTicks)
    {
        if (level.IsClientSide || LongestUse - remainingTicks <= ChargeTicks || Wear.GetLeft(itemInstance) <= 1)
            return;
        Vec3 look = entity.GetLookAngle();
        var center = new BlockPos(entity.X + look.X * Reach, entity.Y + entity.GetEyeHeight() + look.Y * Reach,
            entity.Z + look.Z * Reach);
        level.PlaySound(null, entity.X, entity.Y, entity.Z, TwilightSounds.LampBurn, entity.GetSoundSource(),
            BlastVolume, BlastPitch, TwilightSounds.Range);
        foreach (BlockPos pos in BlockBox.Each(center.Offset(-Range, -Range, -Range),
                     center.Offset(Range, Range, Range)))
            Burn(level, pos);
        for (int i = 0; i < Puffs; ++i)
            level.LevelEvent(LevelEvent.ParticlesMobblockSpawn,
                center.Offset(Stray(level), level.Random.NextInt(2), Stray(level)), 0);
        Ignite(level, center);
    }

    private static int Stray(Level level) => level.Random.NextInt(Range) - level.Random.NextInt(Range);

    private static void Ignite(Level level, BlockPos center)
    {
        var box = new AABB(center.X - Range, center.Y - 2 - Range, center.Z - Range, center.X + 1 + Range,
            center.Y - 1 + Range, center.Z + 1 + Range);
        foreach (Entity target in level.GetEntitiesOfClass(typeof(LivingEntity), box))
            if (target is not Player)
                target.SetSecondsOnFire(BurnSeconds);
    }

    private static void Burn(Level level, BlockPos pos)
    {
        ConsolesForever.Blocks.States.BlockState state = level.GetBlockState(pos);
        if (TwilightThorns.HoldsLeaves(state.GetBlock()))
            level.SetBlockAndUpdate(pos, StateCopy.Carry(state, TwilightThorns.BurntThorns));
    }

    private static void Spark(ServerLevel level, ParticleType type, BlockPos pos)
    {
        level.SendParticles(type, false, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, TouchSparks, TouchSpread,
            TouchSpread, TouchSpread, 0.0, null);
    }
}
