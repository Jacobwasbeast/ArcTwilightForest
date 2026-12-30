using ArcTwilightForest.Plants;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Water;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class HugeLilyPadFeature : Feature
{
    private const int Tries = 10;
    private const int Spread = 8;
    private const int Rise = 4;

    internal HugeLilyPadFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos pos = origin.Offset(random.NextInt(Spread) - random.NextInt(Spread),
                random.NextInt(Rise) - random.NextInt(Rise), random.NextInt(Spread) - random.NextInt(Spread));
            Direction facing = DirectionPlane.Horizontal.GetRandomDirection(random);
            if (!IsFree(level, pos) || !IsFree(level, pos.East()) || !IsFree(level, pos.South()) ||
                !IsFree(level, pos.East().South()))
                continue;
            BlockState pad = TwilightPlants.HugeLilyPad.DefaultBlockState
                .SetValue(HorizontalDirectionalBlock.Facing, facing);
            foreach (LilyPadPiece piece in LilyPadPiece.Values)
                ForestEdits.Set(level, piece.From(pos), pad.SetValue(HugeLilyPadBlock.Piece, piece));
        }

        return true;
    }

    private static bool IsFree(Level level, BlockPos pos)
    {
        return level.IsEmptyBlock(pos) && level.GetBlock(pos.Below()) == GameBlocks.Water;
    }
}
