using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Water;

public sealed class HugeLilyPadItem : FloatingPlantItem
{
    internal HugeLilyPadItem(HugeLilyPadBlock block) : base(block)
    {
    }

    protected override bool CanCover(Level level, Player player, ItemInstance stack, BlockPos water, Direction side)
    {
        foreach (LilyPadPiece piece in LilyPadPiece.Values)
        {
            if (!base.CanCover(level, player, stack, piece.From(water), side))
                return false;
        }

        return true;
    }

    protected override void Place(Level level, Player player, BlockPos pos)
    {
        BlockState pad = Block.DefaultBlockState.SetValue(HorizontalDirectionalBlock.Facing, player.GetDirection());
        foreach (LilyPadPiece piece in LilyPadPiece.Values)
        {
            level.SetBlock(piece.From(pos), pad.SetValue(HugeLilyPadBlock.Piece, piece),
                Block.UpdateAll | Block.UpdateImmediate, false);
        }
    }
}
