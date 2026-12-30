using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceRoom
{
    private const string Loot = "aurora_cache";

    private readonly Direction _facing;
    private readonly bool _hasTreasure;

    internal PalaceRoom(PieceCanvas canvas, Direction facing, Rotation turn, int bottom, int top, bool hasTreasure)
    {
        _facing = turn.Rotate(facing);
        _hasTreasure = hasTreasure;
        Up = canvas.Turn(turn);
        Down = canvas.Turn(turn.GetRotated(Rotation.Clockwise90));
        Back = canvas.Turn(turn.GetRotated(Rotation.Clockwise180));
        Side = canvas.Turn(turn.GetRotated(Rotation.Counterclockwise90));
        CrossBeam = _facing.Axis == DirectionAxis.Z ? PalaceBlocks.BeamX : PalaceBlocks.BeamZ;
        Bottom = bottom;
        Top = top;
    }

    internal PieceCanvas Up { get; }
    internal PieceCanvas Down { get; }
    internal PieceCanvas Back { get; }
    internal PieceCanvas Side { get; }
    internal BlockState CrossBeam { get; }
    internal int Bottom { get; }
    internal int Top { get; }

    internal bool TryPlaceTreasure(PieceCanvas canvas, Rotation look, int x, int y, int z)
    {
        if (_hasTreasure)
            canvas.SetChest(Loot, x, Bottom + y, z, look.Rotate(_facing));
        return _hasTreasure;
    }
}
