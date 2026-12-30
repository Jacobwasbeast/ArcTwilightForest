using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal class DungeonRoom : CastlePiece
{
    protected const int Length = 31;
    protected const int Height = 7;

    private const int Wall = 7;
    private const int Radius = Length / 2;
    private const int Gap = 9;
    private const int SlideSpread = 15;
    private const int BiomeStep = 4;
    private const int PillarGap = 4;
    private const int LineSpread = 3;

    internal DungeonRoom(int depth, BlockPos pos, Direction facing)
        : base(depth, Center(pos, Radius, Height - 1), facing)
    {
    }

    internal override BeardKind Beard => BeardKind.Bury;

    internal BlockPos FindNext(Random random, Rotation turn)
    {
        int slide = random.NextInt(SlideSpread) - Gap + (random.NextBoolean() ? Length : 0);
        if (turn == Rotation.None)
            return new BlockPos(Box.X1 + Gap, Box.Y0, Box.Z0 + slide);
        if (turn == Rotation.Clockwise90)
            return new BlockPos(Box.X0 + slide, Box.Y0, Box.Z1 + Gap);
        return turn == Rotation.Clockwise180
            ? new BlockPos(Box.X0 - Gap, Box.Y0, Box.Z0 + slide)
            : new BlockPos(Box.X0 + slide, Box.Y0, Box.Z0 - Gap);
    }

    internal bool IsUnderPlateau(GroundLevels ground)
    {
        for (int x = Box.X0 - 1; x <= Box.X1 + BiomeStep; x += BiomeStep)
        for (int z = Box.Z0 - 1; z <= Box.Z1 + BiomeStep; z += BiomeStep)
        {
            if (ground.GetKind(x, z) is not (ForestBiome.FinalPlateau or ForestBiome.Thornlands))
                return false;
        }

        return true;
    }

    internal override void Build(PieceCanvas canvas)
    {
        const int last = Length - 1;
        Dig(canvas, CastleBlocks.Air, CastleBlocks.Air, 0, 0, Height - 1, last);
        Dig(canvas, CastleBlocks.Thick, CastleBlocks.Brick, Wall, -1, -1, last - Wall);
        Dig(canvas, CastleBlocks.Thick, CastleBlocks.Brick, Wall, Height, Height, last - Wall);
        Random random = MakeRandom(canvas.Level);
        CastleColour colour = PickColour(random);
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            side.Fill(colour.Field, Wall, 0, Wall + 1, Wall, Height - 1, last - Wall - 1);
            for (int z = Wall; z < last - Wall; z += PillarGap)
            {
                side.Fill(colour.Runes, Wall, 0, z, Wall, Height - 1, z);
                int y = random.NextInt(LineSpread) + ((z - Wall) % (PillarGap * 2) == 0 ? 0 : PillarGap);
                side.Fill(colour.Runes, Wall, y, z + 1, Wall, y, z + 3);
            }
        }
    }

    protected static void BuildDoor(PieceCanvas canvas, int x, int z)
    {
        canvas.Fill(CastleColour.Pink.Door, x, 0, z, x, 3, z + 2);
        canvas.Fill(CastleColour.Pink.Runes, x, 4, z, x, 4, z + 2);
    }

    protected virtual CastleColour PickColour(Random random) =>
        random.NextBoolean() ? CastleColour.Yellow : CastleColour.Blue;

    private static void Dig(PieceCanvas canvas, BlockState edge, BlockState inside, int start, int y0, int y1, int end)
    {
        BoundingBox part = canvas.Reach;
        for (int y = y0; y <= y1; ++y)
        for (int x = Math.Max(start, part.X0); x <= Math.Min(end, part.X1); ++x)
        for (int z = Math.Max(start, part.Z0); z <= Math.Min(end, part.Z1); ++z)
        {
            if (IsDiggable(canvas.Get(x, y, z)))
                canvas.Set(x == start || x == end || z == start || z == end ? edge : inside, x, y, z);
        }
    }

    private static bool IsDiggable(BlockState state)
    {
        Block block = state.GetBlock();
        return state.GetMaterial() == Material.Air || block == TwilightMasonry.Deadrock ||
            block == TwilightMasonry.CrackedDeadrock || block == TwilightMasonry.WeatheredDeadrock;
    }
}
