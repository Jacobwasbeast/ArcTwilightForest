using ArcTwilightForest.Critters;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Projectiles;

public sealed class MoonwormQueenItem : Item
{
    internal const int FiringTime = 12;
    internal const int LongestUse = 72000;
    private const int Durability = 256;
    internal const int ShotCost = 2;
    private const float PlacePitch = 0.8f;

    internal MoonwormQueenItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Rare;

    public override bool IsEnchantable(ItemInstance itemInstance) => false;

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) => false;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (Wear.IsSpent(held))
            return new InteractionResultHolder(InteractionResult.Fail, held);
        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        BlockPos place = level.GetBlockState(pos).GetMaterial().IsReplaceable() ? pos : pos.Relative(direction);
        Block worm = TwilightCritters.Moonworm;
        if (Wear.IsSpent(held) || !player.MayUseItemAt(place, direction, held) ||
            !level.MayPlace(worm, place, false, direction, null))
            return InteractionResult.Fail;
        if (simulate)
            return InteractionResult.Success;
        BlockState state = worm.GetStateForPlacement(level, place, direction, hitX, hitY, hitZ, 0, player);
        if (!level.SetBlockAndUpdate(place, state))
            return InteractionResult.Fail;
        SoundType sound = worm.GetSoundType();
        level.PlaySound(player, place, sound.PlaceSound, SoundSource.Blocks, (sound.Volume + 1.0f) / 2.0f,
            sound.Pitch * PlacePitch, TwilightSounds.Range);
        Wear.Spend(held, 1, player);
        return InteractionResult.Success;
    }

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity, int timeLeft)
    {
        if (level.IsClientSide || LongestUse - timeLeft <= FiringTime || Wear.GetLeft(itemInstance) < ShotCost)
            return;
        level.AddEntity(new MoonwormShot(level, entity));
        Wear.Spend(itemInstance, ShotCost, entity);
        level.PlaySound(null, entity.X, entity.Y, entity.Z, TwilightSounds.MoonwormSquish, entity.GetSoundSource(),
            1.0f, 1.0f, TwilightSounds.Range);
    }
}
