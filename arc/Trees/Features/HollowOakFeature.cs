using System;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trees.Features;

internal sealed class HollowOakFeature : TwilightTreeFeature
{
    private const int Shortest = 32;
    private const int Heights = 64;
    private const int LowestAllowed = 16;
    private const int Radii = 4;
    private const int ClearRadius = 3;
    private const int ClearHeight = 128;
    private const int LoadedRadius = 40;

    internal HollowOakFeature(TreePalette palette, bool notifies) : base(palette, notifies)
    {
    }

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        int height = Math.Min(Shortest + tree.Random.NextInt(Heights), Level.MaxBuildHeight - origin.Y);
        int radius = 1 + tree.Random.NextInt(Radii);
        if (height < LowestAllowed || !tree.Level.HasChunksAt(origin, LoadedRadius) || !IsClear(tree.Level, origin))
            return false;
        new HollowTree(tree, origin, height, radius).Build();
        return true;
    }

    private static bool IsClear(Level level, BlockPos origin)
    {
        int top = Math.Min(origin.Y + ClearHeight, Level.MaxBuildHeight - 1);
        for (int y = Math.Max(origin.Y - ClearRadius, 0); y <= top; ++y)
        {
            for (int x = -ClearRadius; x <= ClearRadius; ++x)
            {
                for (int z = -ClearRadius; z <= ClearRadius; ++z)
                {
                    BlockState state = level.GetBlockState(new BlockPos(origin.X + x, y, origin.Z + z));
                    if (!TreeSpace.IsGroundOrFlower(state))
                        return false;
                }
            }
        }

        return true;
    }
}
