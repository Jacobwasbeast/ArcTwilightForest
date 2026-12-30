using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Trees.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class WinterTreeFeature : TwilightTreeFeature
{
    private const int Shortest = 35;
    private const int LeafStart = 3;

    private readonly BlockState _log;

    internal WinterTreeFeature(TreePalette palette) : base(palette, false) => _log = palette.Log;

    protected override bool Grow(TreePlacer tree, BlockPos origin)
    {
        Random random = tree.Random;
        int height = Shortest;
        if (random.NextInt(3) == 0)
        {
            height += random.NextInt(10);
            if (random.NextInt(8) == 0)
                height += random.NextInt(10);
        }

        if (origin.Y + height + LeafStart >= Level.MaxBuildHeight ||
            !TreeSpace.IsFree(tree.Level.GetBlockState(origin)))
            return false;
        for (int y = 0; y < height; ++y)
        {
            for (int i = 0; i < 4; ++i)
            {
                BlockPos pos = origin.Offset(i % 2, y, i / 2);
                if (tree.PlaceLog(pos) && y == 0)
                    tree.Place(pos.Below(), GameBlocks.Dirt.DefaultBlockState);
            }
        }

        for (int y = 0; y < height; ++y)
        {
            int radius = (int)(4.0f * y / height + 0.75f * y % 3);
            BlockPos center = origin.Above(LeafStart + height - y);
            PlaceLeaves(tree, center, radius);
            PlaceBranches(tree, center, radius > 4 ? radius - 1 : radius - 2);
        }

        int roots = 4 + random.NextInt(3);
        float turn = random.NextFloat();
        for (int i = 0; i < roots; ++i)
            TreeRoots.PlaceStrand(tree, origin, turn, i);
        return true;
    }

    private static void PlaceLeaves(TreePlacer tree, BlockPos center, int radius)
    {
        tree.PlaceLeaf(center);
        for (int x = 0; x <= radius; ++x)
        {
            for (int z = 0; z <= radius; ++z)
            {
                if (x * x + z * z > radius * radius)
                    continue;
                tree.PlaceLeaf(center.Offset(1 + x, 0, 1 + z));
                tree.PlaceLeaf(center.Offset(-x, 0, -z));
                tree.PlaceLeaf(center.Offset(-x, 0, 1 + z));
                tree.PlaceLeaf(center.Offset(1 + x, 0, -z));
            }
        }
    }

    private void PlaceBranches(TreePlacer tree, BlockPos center, int length)
    {
        int shift = center.Y % 2;
        BlockState alongX = _log.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.X);
        BlockState alongZ = _log.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, DirectionAxis.Z);
        for (int i = 1; i <= length; ++i)
        {
            tree.Place(center.Offset(-i, 0, shift), alongX);
            tree.Place(center.Offset(shift, 0, i + 1), alongZ);
            tree.Place(center.Offset(i + 1, 0, 1 - shift), alongX);
            tree.Place(center.Offset(1 - shift, 0, -i), alongZ);
        }
    }
}
