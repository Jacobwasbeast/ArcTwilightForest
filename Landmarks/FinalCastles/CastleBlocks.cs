using System;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class CastleBlocks
{
    private const float WornShare = 0.1f;
    private const float CrackedShare = 0.2f;

    private static readonly BlockState s_worn = Find("worn_castle_brick");
    private static readonly BlockState s_cracked = Find("cracked_castle_brick");

    internal static BlockState Brick { get; } = Find("castle_brick");
    internal static BlockState Thick { get; } = Find("thick_castle_brick");
    internal static BlockState RoofTile { get; } = Find("castle_roof_tile");
    internal static BlockState Pillar { get; } = Find("bold_castle_brick_pillar");
    internal static BlockState Accent { get; } = GameBlocks.ChiseledQuartzBlock.DefaultBlockState;
    internal static BlockState Fence { get; } = GameBlocks.OakFence.DefaultBlockState;
    internal static BlockState Air { get; } = GameBlocks.Air.DefaultBlockState;

    internal static BlockState Beam { get; } =
        Pillar.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.X);

    internal static BlockState MakeStair(Direction facing, bool isUpsideDown = false) =>
        Fittings.MakeStair(GameBlocks.QuartzStairs, facing, isUpsideDown);

    internal static BlockState PickWall(Random random)
    {
        float roll = random.NextFloat();
        if (roll < WornShare)
            return s_worn;
        return roll < CrackedShare ? s_cracked : Brick;
    }

    internal static void BuildHall(PieceCanvas canvas, int x0, int y0, int z0, int x1, int y1, int z1)
    {
        BoundingBox part = canvas.Reach;
        for (int y = y0; y <= y1; ++y)
        for (int x = Math.Max(x0, part.X0); x <= Math.Min(x1, part.X1); ++x)
        for (int z = Math.Max(z0, part.Z0); z <= Math.Min(z1, part.Z1); ++z)
        {
            bool isWall = x == x0 || x == x1 || y == y0 || y == y1 || z == z0 || z == z1;
            canvas.Set(isWall ? PickWall(canvas.Random) : Air, x, y, z);
        }
    }

    private static BlockState Find(string name) => TwilightRegistry.FindBlock(name).DefaultBlockState;
}
