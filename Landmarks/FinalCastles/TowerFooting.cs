using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class TowerFooting : CastlePiece
{
    private readonly int _ground;
    private readonly int _last;

    internal TowerFooting(int depth, BoundingBox tower, Direction facing, GroundLevels ground)
        : base(depth, Skirt(tower, tower.Y0 - 1, 2), facing)
    {
        _last = Box.X1 - Box.X0;
        _ground = ground.GetFloor((Box.X0 + Box.X1) / 2, (Box.Z0 + Box.Z1) / 2);
    }

    internal override void Build(PieceCanvas canvas)
    {
        int middle = -((Box.Y1 - _ground) / 2);
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            side.FillDown(CastleBlocks.Brick, 1, -1, 1);
            side.FillDown(CastleBlocks.Brick, 1, -1, 2);
            side.FillDown(CastleBlocks.Brick, 0, middle, 2);
            side.FillDown(CastleBlocks.Brick, 2, -1, 1);
            side.FillDown(CastleBlocks.Brick, 2, middle, 0);
            for (int x = 6; x < _last - 3; x += 4)
            {
                side.FillDown(CastleBlocks.Brick, x, -1, 1);
                side.FillDown(CastleBlocks.Brick, x, middle, 0);
            }
        }
    }
}
