using ArcTwilightForest.Materials;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Woods;

public sealed class LiverootBlock : Block
{
    internal LiverootBlock() : base(Material.Wood)
    {
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsStrip) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) =>
        player.GetMainHandItem().GetItem() is AxeItem;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance tool = player.GetItemInHand(hand);
        if (tool.GetItem() is not AxeItem)
            return false;
        if (level.IsClientSide)
            return true;
        int fortune = EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.BlockFortune, tool);
        int count = fortune > 0 ? System.Math.Max(level.Random.NextInt(fortune + 2), 1) : 1;
        level.SetBlock(pos, TwilightWoods.Root.DefaultBlockState, UpdateAll, false);
        PopResource(level, pos, new ItemInstance(TwilightMaterials.Liveroot, count, 0));
        tool.HurtAndBreak(1, player);
        return true;
    }
}
