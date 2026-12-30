using System;
using Arc.Api.Event.Player;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Candles;

internal static class SkullCandles
{
    private const string ColourTag = "CandleColor";
    private const string CountTag = "CandleAmount";

    internal static void Register() => UseBlockCallback.Event.Register(PutOnSkull);

    internal static ItemInstance MakeItem(SkullKind kind, CandleColour colour, int count)
    {
        var made = new ItemInstance(kind.Item);
        var tag = new CompoundTag();
        WriteColour(tag, colour);
        tag.PutInt(CountTag, count);
        made.AddTagElement(BlockItem.BlockEntityTag, tag);
        return made;
    }

    internal static CandleColour ReadColour(CompoundTag tag) => CandleColour.Get(tag?.GetInt(ColourTag) ?? 0);

    internal static void WriteColour(CompoundTag tag, CandleColour colour) => tag.PutInt(ColourTag, colour.Index);

    internal static CandleColour GetColour(ItemInstance stack) => ReadColour(TagOf(stack));

    internal static int GetCount(ItemInstance stack) =>
        Math.Clamp(TagOf(stack)?.GetInt(CountTag) ?? 1, 1, CandleLayout.Most);

    private static CompoundTag TagOf(ItemInstance stack) =>
        (CompoundTag)stack.GetTagElement(BlockItem.BlockEntityTag);

    private static InteractionResult PutOnSkull(Player player, Level level, InteractionHand hand, HitResult hitResult)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (player.IsSneaking() || !player.Abilities.MayBuild || CandleColour.Of(held) is not { } colour)
            return InteractionResult.Pass;
        BlockPos pos = hitResult.AsBlockPos;
        if (!IsBareSkull(level, pos))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        Top(level, pos, colour);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return InteractionResult.Success;
    }

    internal static bool IsBareSkull(Level level, BlockPos pos) =>
        level.GetBlock(pos) is SkullBlock skull && SkullKind.Of(skull) != null;

    internal static void Top(Level level, BlockPos pos, CandleColour colour)
    {
        BlockState state = level.GetBlockState(pos);
        var skull = (SkullBlock)state.GetBlock();
        SkullKind kind = SkullKind.Of(skull);
        BlockState topped = skull.IsWall()
            ? kind.Wall.DefaultBlockState.SetValue(WallSkullCandleBlock.Facing,
                state.GetValue(HorizontalDirectionalBlock.FacingProperty))
            : kind.Floor.DefaultBlockState.SetValue(SkullBlock.Rotation, state.GetValue(SkullBlock.Rotation));
        level.SetBlockAndUpdate(pos, topped);
        if (level.GetBlockEntity(pos) is SkullCandleEntity candle)
            candle.Colour = colour;
        CandlePlacing.PlaySound(level, pos);
    }
}
