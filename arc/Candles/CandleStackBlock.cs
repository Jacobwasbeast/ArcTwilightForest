using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Candles;

public abstract class CandleStackBlock : Block
{
    private protected CandleStackBlock(CandleColour colour) : base(Material.Decoration, colour.MapColor)
    {
        Colour = colour;
        StoresAllStates = true;
    }

    internal static AbstractProperty<int> Candles { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("candles", 1, CandleLayout.Most);

    internal CandleColour Colour { get; }

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        CandleLayout.GetBox(state.GetValue(Candles));

    public override bool MayPlace(Level level, BlockPos pos) =>
        base.MayPlace(level, pos) && CanSurvive(level, pos, DefaultBlockState);

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) =>
        CanSupportCenter(level, pos.Below(), Direction.UP);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !CanSurvive(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.ForCandle(this, tooltipData) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) =>
        CanStack(state, player, player.GetMainHandItem());

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanStack(state, player, held))
            return false;
        if (level.IsClientSide)
            return true;
        level.SetBlockAndUpdate(pos, state.SetValue(Candles, state.GetValue(Candles) + 1));
        CandlePlacing.PlaySound(level, pos);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) =>
        Colour.MakeItem(1);

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide)
            PopResource(level, pos, Colour.MakeItem(state.GetValue(Candles)));
    }

    public override bool IsSilkTouchable() => false;

    private bool CanStack(BlockState state, Player player, ItemInstance held) =>
        player.Abilities.MayBuild && !player.IsSneaking() && CandleColour.Of(held) == Colour &&
        state.GetValue(Candles) < CandleLayout.Most;
}
