namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class RoofParts
{
    internal static void BuildCorner(PieceCanvas side, int top)
    {
        side.Fill(CastleBlocks.Brick, 0, -1, 0, 3, top, 3);
        BuildCorbel(side);
    }

    internal static void BuildCorbel(PieceCanvas side)
    {
        side.Fill(CastleBlocks.Brick, 1, -2, 1, 2, -2, 1);
        side.Set(CastleBlocks.Brick, 1, -2, 2);
    }

    internal static void BuildCornice(PieceCanvas side)
    {
        side.Fill(CastleBlocks.Brick, 4, 0, 1, 12, 1, 1);
        for (int x = 3; x < 13; x += 2)
            side.Fill(CastleBlocks.Brick, x, -1, 1, x, 2, 1);
    }
}
