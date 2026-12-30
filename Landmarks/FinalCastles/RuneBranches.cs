using System;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class RuneBranches
{
    private const float HighestRoot = 0.66f;
    private const int Edge = 3;
    private const int LongestArm = 3;

    private static readonly Tag<Block> s_masonry = TagRegistry.Block(TwilightRegistry.Id("castle_blocks"));

    internal static void Grow(PieceCanvas canvas, Random random, BlockState runes, int size, int height)
    {
        PieceCanvas side = canvas.Turn(Rotation.GetRandom(random));
        int root = random.NextInt((int)(height * HighestRoot));
        int middle = Edge + random.NextInt(size - Edge * 2);
        DrawRoot(side, runes, side.Find(0, root, middle));
        DrawArm(side, runes, root, middle, -1 - random.NextInt(LongestArm), random.NextInt(height - root), size);
        DrawArm(side, runes, root, middle, 1 + random.NextInt(LongestArm), random.NextInt(height - root), size);
    }

    private static void DrawRoot(PieceCanvas side, BlockState runes, BlockPos pos)
    {
        if (!side.Clip.IsInside(pos))
            return;
        for (; pos.Y > 0 && IsMasonry(side.Level.GetBlockState(pos)); pos = pos.Below())
            side.Put(runes, pos);
    }

    private static void DrawArm(PieceCanvas side, BlockState runes, int root, int middle, int reach, int rise, int size)
    {
        int end = middle + reach;
        if (end < 0 || end >= size - 1)
            return;
        side.Fill(runes, 0, root, Math.Min(middle, end + 1), 0, root, Math.Max(middle, end - 1));
        side.Fill(runes, 0, root, end, 0, root + rise - 1, end);
    }

    private static bool IsMasonry(BlockState state) =>
        s_masonry.Contains(state.GetBlock()) && state.IsSolidBlockingCube();
}
