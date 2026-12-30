using ArcTwilightForest.Materials;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Projectiles;

public sealed class ChainBlockItem : Item
{
    private const string ThrownTag = "ThrownBlock";
    private const int Durability = 99;
    private const int LongestUse = 72000;
    private const float Volume = 0.5f;

    internal ChainBlockItem()
    {
        SetMaxStackSize(1);
        SetMaxDamage(Durability);
    }

    internal static bool IsThrown(ItemInstance stack) => stack.Tag != null && stack.Tag.Contains(ThrownTag);

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override int GetEnchantmentValue() => 1;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Block;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        repairItem.GetItem() == TwilightMaterials.KnightmetalIngot;

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (!level.IsClientSide && IsThrown(itemInstance) &&
            level.GetEntity(itemInstance.Tag.GetInt(ThrownTag)) is not SpikedBall)
            itemInstance.Tag.Remove(ThrownTag);
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (IsThrown(held))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.ChainFired, SoundSource.Players, Volume,
            1.0f / (level.Random.NextFloat() * 0.4f + 1.2f), TwilightSounds.Range);
        if (!level.IsClientSide)
        {
            var ball = new SpikedBall(level, player, held);
            level.AddEntity(ball);
            held.Tag ??= new CompoundTag();
            held.Tag.PutInt(ThrownTag, ball.Id);
        }

        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }
}
