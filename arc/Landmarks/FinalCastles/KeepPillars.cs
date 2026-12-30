using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class KeepPillars
{
    private const int First = 11;
    private const int Gap = 12;
    private const int Limit = 47;
    private const int Top = 40;
    private const int Doorway = 23;

    private static readonly (int Y, bool IsUpsideDown)[] s_bases = { (1, false), (19, true), (21, false), (39, true) };

    internal static void Build(PieceCanvas canvas)
    {
        for (int x = First; x < Limit; x += Gap)
        for (int z = First; z < Limit; z += Gap)
        {
            canvas.Shell(CastleBlocks.Pillar, CastleBlocks.Brick, x, 1, z, x + 2, Top, z + 2);
            foreach ((int y, bool isUpsideDown) in s_bases)
                BuildBase(canvas, x, y, z, isUpsideDown);
        }

        foreach (Rotation rotation in Rotation.Values)
        {
            bool hasDoorway = rotation == Rotation.None || rotation == Rotation.Clockwise180;
            for (int z = First; z < Limit; z += Gap)
            {
                if (z != Doorway || !hasDoorway)
                    BuildHalf(canvas.Turn(rotation), z);
            }
        }
    }

    private static void BuildHalf(PieceCanvas side, int z)
    {
        side.Fill(CastleBlocks.Pillar, 1, 1, z, 1, Top, z + 2);
        foreach ((int y, bool isUpsideDown) in s_bases)
        {
            side.Fill(CastleBlocks.MakeStair(Direction.East, isUpsideDown), 2, y, z - 1, 2, y, z + 3);
            side.Set(CastleBlocks.MakeStair(Direction.North, isUpsideDown), 1, y, z - 1);
            side.Set(CastleBlocks.MakeStair(Direction.South, isUpsideDown), 1, y, z + 3);
        }
    }

    private static void BuildBase(PieceCanvas canvas, int x, int y, int z, bool isUpsideDown)
    {
        canvas.Fill(CastleBlocks.MakeStair(Direction.South, isUpsideDown), x, y, z + 3, x + 3, y, z + 3);
        canvas.Fill(CastleBlocks.MakeStair(Direction.North, isUpsideDown), x - 1, y, z - 1, x + 2, y, z - 1);
        canvas.Fill(CastleBlocks.MakeStair(Direction.East, isUpsideDown), x + 3, y, z - 1, x + 3, y, z + 2);
        canvas.Fill(CastleBlocks.MakeStair(Direction.West, isUpsideDown), x - 1, y, z, x - 1, y, z + 3);
    }
}
