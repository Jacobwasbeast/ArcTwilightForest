using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Magnets;

public sealed class OreMagnetItem : Item
{
    private const int Durability = 64;
    private const int LongestPull = 72000;
    private const int ShortestPull = 10;
    private const double Reach = 32.0;
    private const float Wiggle = 10.0f;

    private static readonly Tag<Block> s_ignored =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":ore_magnet/ignored_ores"));

    private static readonly (float Yaw, float Pitch)[] s_aims =
    {
        (0.0f, 0.0f), (Wiggle, 0.0f), (Wiggle, Wiggle), (0.0f, Wiggle), (-Wiggle, Wiggle), (-Wiggle, 0.0f),
        (-Wiggle, -Wiggle), (0.0f, -Wiggle), (Wiggle, -Wiggle)
    };

    internal OreMagnetItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool IsEnchantable(ItemInstance itemInstance) => false;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestPull;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity, int timeLeft)
    {
        if (level.IsClientSide || LongestPull - timeLeft <= ShortestPull)
            return;
        foreach ((float yaw, float pitch) in s_aims)
        {
            List<BlockPos> moved = PullAlong(level, entity, yaw, pitch);
            if (moved.Count == 0)
                continue;
            itemInstance.HurtAndBreak(moved.Count, entity);
            level.PlaySound(null, entity.X, entity.Y, entity.Z, TwilightSounds.MagnetGrab,
                entity.GetSoundSource(), 1.0f, 1.0f, TwilightSounds.Range);
            return;
        }
    }

    private static List<BlockPos> PullAlong(Level level, LivingEntity entity, float yaw, float pitch)
    {
        double x = entity.X;
        double y = entity.Y + entity.GetEyeHeight();
        double z = entity.Z;
        Vec3 look = entity.CalculateViewVector(entity.XRot + pitch, entity.YRot + yaw);
        var end = new BlockPos(x + look.X * Reach, y + look.Y * Reach, z + look.Z * Reach);
        return OreVeins.Pull(level, new BlockPos(x, y, z), end, s_ignored);
    }
}
