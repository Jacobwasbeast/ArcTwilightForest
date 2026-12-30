using ArcTwilightForest.Gear;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Annihilation;

public sealed class AnnihilationCubeItem : Item
{
    private const string ThrownTag = "ThrownCube";
    private const int LongestUse = 72000;

    internal AnnihilationCubeItem() => SetMaxStackSize(1);

    internal static bool IsThrown(ItemInstance stack) => stack.Tag != null && stack.Tag.Contains(ThrownTag);

    public override Rarity GetRarity(ItemInstance itemInstance) => GearTraits.Uncommon.RarityOf(itemInstance);

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsThrow;

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Block;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override void InventoryTick(ItemInstance itemInstance, Level level, Entity entity, int slot, bool selected)
    {
        if (!level.IsClientSide && IsThrown(itemInstance) &&
            level.GetEntity(itemInstance.Tag.GetInt(ThrownTag)) is not AnnihilationCube)
            itemInstance.Tag.Remove(ThrownTag);
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (IsThrown(held))
            return new InteractionResultHolder(InteractionResult.Pass, held);
        if (!level.IsClientSide)
        {
            var cube = new AnnihilationCube(level, player, held);
            level.AddEntity(cube);
            held.Tag ??= new CompoundTag();
            held.Tag.PutInt(ThrownTag, cube.Id);
        }

        player.StartUsingItem(hand);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }
}
