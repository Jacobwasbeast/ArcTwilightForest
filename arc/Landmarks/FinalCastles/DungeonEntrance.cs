using ArcTwilightForest.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class DungeonEntrance : DungeonRoom
{
    private const int Headroom = 6;

    internal DungeonEntrance(BlockPos pos, Direction facing) : base(0, pos, facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        BlockState stair = CastleBlocks.MakeStair(Direction.South);
        const int x = Length / 2 - 2;
        for (int y = 0; y <= Height; ++y)
        {
            int z = Length / 2 - y + 2;
            canvas.Fill(TwilightMasonry.Deadrock.DefaultBlockState, x, 0, z, x + 4, y - 1, z);
            canvas.Fill(stair, x, y, z, x + 4, y, z);
            canvas.Clear(x, y + 1, z, x + 4, y + Headroom, z);
        }

        BuildDoor(canvas, 23, 12);
    }

    protected override CastleColour PickColour(Random random) => CastleColour.Pink;
}
