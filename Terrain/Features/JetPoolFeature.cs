using System;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class JetPoolFeature : Feature
{
    private const int Tries = 4;
    private const int Spread = 8;
    private const int Rise = 4;
    private const int Radius = 2;

    private readonly Block _jet;

    internal JetPoolFeature(Block jet) : base(false) => _jet = jet;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (!ForestSurface.IsClear(level, origin, 5, 2, 5, false))
            return false;
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos pos = origin.Offset(random.NextInt(Spread) - random.NextInt(Spread),
                random.NextInt(Rise) - random.NextInt(Rise), random.NextInt(Spread) - random.NextInt(Spread));
            if (CanStand(level, pos))
                Build(level, pos);
        }

        return true;
    }

    private void Build(Level level, BlockPos pos)
    {
        for (int x = -Radius; x <= Radius; ++x)
        {
            for (int z = -Radius; z <= Radius; ++z)
            {
                BlockPos column = pos.Offset(x, 0, z);
                bool isPool = Math.Abs(x) < Radius && Math.Abs(z) < Radius;
                ForestEdits.Set(level, column.Below(), GameBlocks.GrassBlock.DefaultBlockState);
                if (isPool)
                    ForestEdits.Set(level, column.Below(2), GameBlocks.Lava.DefaultBlockState);
                else if (level.GetBlock(column.Below(2)) != GameBlocks.Lava)
                    ForestEdits.Set(level, column.Below(2), GameBlocks.Stone.DefaultBlockState);
                ForestEdits.Set(level, column.Below(3), GameBlocks.Stone.DefaultBlockState);
            }
        }

        ForestEdits.Set(level, pos.Below(), _jet.DefaultBlockState);
    }

    private static bool CanStand(Level level, BlockPos pos)
    {
        if (!level.IsEmptyBlock(pos) || !level.CanSeeSky(pos) || !TreeSpace.IsSoil(level.GetBlockState(pos.Below())))
            return false;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (!TreeSpace.IsSoil(level.GetBlockState(pos.Below().Relative(side))))
                return false;
        }

        return true;
    }
}
