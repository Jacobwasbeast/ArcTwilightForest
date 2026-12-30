using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class KeepTowers
{
    private const int LeastBranches = 6;
    private const int BranchSpread = 4;
    private const int Tiers = 3;

    internal static void Decorate(PieceCanvas canvas, Random random, CastleColour colour, int length, int height)
    {
        int branches = LeastBranches + random.NextInt(BranchSpread);
        for (int i = 0; i < branches; ++i)
            RuneBranches.Grow(canvas, random, colour.Runes, length, height);
        for (int i = 1; i <= Tiers; ++i)
            canvas.Fill(CastleBlocks.PickWall, i, -i * 2, i, length - 1 - i, 1 - i * 2, length - 1 - i);
        canvas.Set(CastleBlocks.Brick, length / 2, -Tiers * 2 - 1, length / 2);
    }
}
