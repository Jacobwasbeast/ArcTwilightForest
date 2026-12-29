using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Water;

public sealed class HugeLilyPadBlock : WaterlilyBlock
{
    private const int PieceMask = 3;
    private const int FacingShift = 2;
    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.0625, 1.0);

    internal HugeLilyPadBlock() => RegisterDefaultState(GetBlockState(Direction.North.Data2D << FacingShift));

    internal static EnumProperty<LilyPadPiece> Piece { get; } = new("piece", typeof(LilyPadPiece), LilyPadPiece.All);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (level.IsClientSide)
            return;
        BlockPos corner = state.GetValue(Piece).CornerOf(pos);
        foreach (LilyPadPiece piece in LilyPadPiece.Values)
        {
            BlockPos other = piece.From(corner);
            if (!other.Equals(pos) && level.GetBlock(other) == this)
                level.DestroyBlock(other, false);
        }
    }

    public override BlockState GetBlockState(int data)
    {
        return StateDefinition.Any().SetValue(Piece, LilyPadPiece.Values[data & PieceMask])
            .SetValue(HorizontalDirectionalBlock.Facing, Direction.From2DDataValue(data >> FacingShift));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return state.GetValue(HorizontalDirectionalBlock.Facing).Data2D << FacingShift | state.GetValue(Piece).Index;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { HorizontalDirectionalBlock.Facing, Piece }, 2);
    }
}
