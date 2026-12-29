using System.Collections.Generic;
using System.Globalization;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Candles;

public sealed class SkullCandleItem : BlockItem
{
    private const string OneKey = "item.twilightforest.skull_candle.desc";
    private const string ManyKey = "item.twilightforest.skull_candle.desc.multiple";
    private const float TurnsPerDegree = 16.0f / 360.0f;
    private const int LastTurn = 15;

    private readonly SkullKind _kind;

    internal SkullCandleItem(SkullKind kind) : base(kind.Floor) => _kind = kind;

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        int count = SkullCandles.GetCount(itemInstance);
        HoverLines.AddPlain(lines, HoverLines.Fill(count > 1 ? ManyKey : OneKey,
            count.ToString(CultureInfo.InvariantCulture), SkullCandles.GetColour(itemInstance).Title));
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (direction == Direction.Down)
            return InteractionResult.Fail;
        BlockPos place = level.GetBlock(pos).MayReplaceWithPlace(level, pos) ? pos : pos.Relative(direction);
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty() || !player.MayUseItemAt(place, direction, held) ||
            !level.MayPlace(_kind.Floor, place, false, direction, null))
            return InteractionResult.Fail;
        if (simulate || level.IsClientSide)
            return InteractionResult.Success;
        BlockState state = direction == Direction.UP
            ? _kind.Floor.DefaultBlockState.SetValue(SkullBlock.Rotation,
                Mth.Floor(player.YRot * TurnsPerDegree + 0.5) & LastTurn)
            : _kind.Wall.DefaultBlockState.SetValue(WallSkullCandleBlock.Facing, direction);
        level.SetBlock(place, state.SetValue(SkullCandleBlock.Candles, SkullCandles.GetCount(held)),
            Block.UpdateAll | Block.UpdateImmediate, false);
        if (level.GetBlockEntity(place) is SkullCandleEntity candle)
            candle.Colour = SkullCandles.GetColour(held);
        CandlePlacing.PlaySound(level, place);
        held.Shrink(1);
        return InteractionResult.Success;
    }
}
