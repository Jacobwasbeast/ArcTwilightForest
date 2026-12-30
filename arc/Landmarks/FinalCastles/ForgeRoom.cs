using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class ForgeRoom : CastlePiece
{
    internal const int Drop = 31;

    private const int Inset = 15;
    private const int Length = 50;
    private const int Rise = 30;
    private const int Middle = 25;

    internal ForgeRoom(BlockPos pos, Direction facing)
        : base(0, Stretch(pos, facing, -Inset, 0, -Inset, Length - Inset, Rise, Length - Inset), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        canvas.Clear(0, 0, 0, Length, Rise, Length);
        canvas.Set(GameBlocks.OakSign.DefaultBlockState, Middle, 0, Middle);
        if (!canvas.Contains(Middle, 0, Middle) ||
            canvas.Level.GetBlockEntity(canvas.Find(Middle, 0, Middle)) is not SignBlockEntity sign)
            return;
        string title = "Mini-boss 2";
        string prize = "Gives talisman";
        sign.SetMessage(1, ref title);
        sign.SetMessage(2, ref prize);
    }
}
