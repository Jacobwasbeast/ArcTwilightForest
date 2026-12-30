using System;
using ArcTwilightForest.Mushrooms;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal static class CaveMushrooms
{
    private const int GloomRarity = 3;

    internal static Feature Gloom { get; } = new GiantMushgloomFeature(false);

    internal static Feature Brown { get; } = new HugeMushroomFeature { Block = GameBlocks.BrownMushroomBlock };

    internal static Feature Red { get; } = new HugeMushroomFeature { Block = GameBlocks.RedMushroomBlock };

    internal static bool IsCap(Block block) => block == GameBlocks.RedMushroomBlock ||
                                               block == GameBlocks.BrownMushroomBlock ||
                                               block == TwilightMushrooms.HugeCap;

    internal static Block PickCap(Random random)
    {
        if (random.NextInt(GloomRarity) == 0)
            return TwilightMushrooms.HugeCap;
        return random.NextBoolean() ? GameBlocks.BrownMushroomBlock : GameBlocks.RedMushroomBlock;
    }

    internal static void BuildBracket(PieceCanvas canvas, Block cap, int last, int y, int z, int width, int depth)
    {
        int tip = last - depth;
        int side = width - 1;
        canvas.Fill(Show(cap), tip + 1, y, z - side, last - 1, y, z + side);
        canvas.Fill(Show(cap, Direction.East), tip, y, z - side, tip, y, z + side);
        canvas.Fill(Show(cap, Direction.South), tip + 1, y, z - width, last - 1, y, z - width);
        canvas.Set(Show(cap, Direction.South, Direction.East), tip, y, z - width);
        canvas.Fill(Show(cap, Direction.North), tip + 1, y, z + width, last - 1, y, z + width);
        canvas.Set(Show(cap, Direction.North, Direction.East), tip, y, z + width);
    }

    private static BlockState Show(Block cap, params Direction[] sides)
    {
        BlockState state = HugeMushroomBlock.WithFace(cap.DefaultBlockState, Direction.Down, false);
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            state = HugeMushroomBlock.WithFace(state, side, Array.IndexOf(sides, side) >= 0);
        return state;
    }
}
