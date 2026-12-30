using System;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class CrumbleHornItem : Item
{
    private const int Uses = 1024;
    private const int LongestUse = 72000;
    private const int BlowTicks = 5;
    private const double Reach = 3.0;
    private const int Radius = 2;
    private const float Pitch = 0.8f;

    internal CrumbleHornItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Uses);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Rare;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        player.StartUsingItem(hand);
        Toot(level, player);
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }

    public override void OnUseTick(Level level, LivingEntity entity, ItemInstance itemInstance, int remainingTicks)
    {
        if (level.IsClientSide || remainingTicks % BlowTicks != 0 || LongestUse - remainingTicks < BlowTicks ||
            entity is not Player player)
            return;
        Crumble(level, player, itemInstance);
        Toot(level, player);
    }

    private static void Crumble(Level level, Player player, ItemInstance horn)
    {
        Vec3 look = player.GetLookAngle();
        int x = (int)Math.Floor(player.X + look.X * Reach);
        int y = (int)Math.Floor(player.Y + player.GetEyeHeight() + look.Y * Reach);
        int z = (int)Math.Floor(player.Z + look.Z * Reach);
        foreach (BlockPos pos in BlockBox.Each(new BlockPos(x - Radius, y - Radius, z - Radius),
                     new BlockPos(x + Radius - 1, y + Radius - 1, z + Radius - 1)))
        {
            if (!Crumbling.TryCrumble(level, pos, player))
                continue;
            horn.HurtAndBreak(1, player);
            if (horn.IsEmpty() || Wear.IsSpent(horn))
                return;
        }
    }

    private static void Toot(Level level, Player player)
    {
        if (!level.IsClientSide)
            level.PlaySound(null, player.X, player.Y, player.Z, TwilightAnimals.QuestRam.Voice.Ambient,
                player.GetSoundSource(), 1.0f, Pitch, TwilightSounds.Range);
    }
}
