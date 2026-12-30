using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Candles;

public abstract class SkullCandleBlock : CandleHolderBlock
{
    private const int NormalLight = 3;
    private const int OminousLight = 2;
    private const int DimLight = 1;

    private protected SkullCandleBlock(SkullKind kind) : base(Material.Decoration, MaterialColor.None) => Kind = kind;

    internal static AbstractProperty<int> Candles => CandleStackBlock.Candles;

    internal SkullKind Kind { get; }

    public override BlockEntity NewBlockEntity(Level level, int data) => TwilightCandles.SkullType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override int GetLightEmission(BlockState state)
    {
        CandleLighting lighting = state.GetValue(CandleLighting.Property);
        if (lighting == CandleLighting.None)
            return 0;
        int each = lighting == CandleLighting.Ominous ? OminousLight : DimLight;
        return (lighting == CandleLighting.Normal ? NormalLight : each) * state.GetValue(Candles);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.ForCandle(this, tooltipData) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        return CanStack(level, pos, state, player, held) || CandleFlames.CanTend(level, pos, state, player, held) ||
               CanTake(player, held);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (CanStack(level, pos, state, player, held))
        {
            if (level.IsClientSide)
                return true;
            Stack(level, pos, state);
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
            return true;
        }

        if (CandleFlames.Tend(level, pos, state, player, held))
            return true;
        if (!CanTake(player, held))
            return false;
        if (!level.IsClientSide)
            Take(level, pos, state, player);
        return true;
    }

    internal abstract BlockState GetBareSkull(BlockState state);

    private protected override ItemInstance MakeItem(BlockState state, BlockEntity blockEntity) =>
        SkullCandles.MakeItem(Kind, ColourOf(blockEntity), state.GetValue(Candles));

    private protected override void DropParts(Level level, BlockPos pos, BlockState state, BlockEntity blockEntity)
    {
        PopResource(level, pos, new ItemInstance(SkullItem.FromType(Kind.Type)));
        PopResource(level, pos, ColourOf(blockEntity).MakeItem(state.GetValue(Candles)));
    }

    private static CandleColour ColourOf(BlockEntity blockEntity) =>
        blockEntity is SkullCandleEntity candle ? candle.Colour : CandleColour.Get(0);

    private static bool CanStack(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held) =>
        player.Abilities.MayBuild && !player.IsSneaking() && state.GetValue(Candles) < CandleLayout.Most &&
        CandleColour.Of(held) is { } colour && colour == ColourOf(level.GetBlockEntity(pos));

    internal static bool TryStack(Level level, BlockPos pos, SkullCandleEntity skull, CandleColour colour)
    {
        BlockState state = level.GetBlockState(pos);
        if (skull.Colour != colour || state.GetValue(Candles) >= CandleLayout.Most)
            return false;
        Stack(level, pos, state);
        return true;
    }

    private static void Stack(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlockAndUpdate(pos, state.SetValue(Candles, state.GetValue(Candles) + 1));
        CandlePlacing.PlaySound(level, pos);
    }

    private static bool CanTake(Player player, ItemInstance held) =>
        held.IsEmpty() && player.IsSneaking() && player.Abilities.MayBuild;

    private void Take(Level level, BlockPos pos, BlockState state, Player player)
    {
        CandleColour colour = ColourOf(level.GetBlockEntity(pos));
        int left = state.GetValue(Candles) - 1;
        level.SetBlockAndUpdate(pos, left > 0 ? state.SetValue(Candles, left) : GetBareSkull(state));
        CandlePlacing.PlaySound(level, pos);
        CandlePlacing.GiveBack(player, colour);
    }
}
