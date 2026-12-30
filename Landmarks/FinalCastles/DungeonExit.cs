using System;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class DungeonExit : DungeonRoom
{
    internal DungeonExit(int depth, BlockPos pos, Direction facing) : base(depth, pos, facing)
    {
    }

    internal DungeonSteps MakeStairs(DungeonRoom from)
    {
        const int middle = Length / 2;
        var pos = new BlockPos(Box.X0 + middle, Box.Y0, Box.Z0 + middle);
        return new DungeonSteps(0, pos, FindWayBack(pos.X - from.Box.X0, pos.Z - from.Box.Z0));
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        BuildDoor(canvas, 7, 16);
    }

    protected override CastleColour PickColour(Random random) => CastleColour.Pink;

    private static Direction FindWayBack(int alongX, int alongZ)
    {
        if (Math.Abs(alongZ) >= Math.Abs(alongX))
            return alongZ >= 0 ? Direction.North : Direction.South;
        return alongX >= 0 ? Direction.East : Direction.West;
    }
}
