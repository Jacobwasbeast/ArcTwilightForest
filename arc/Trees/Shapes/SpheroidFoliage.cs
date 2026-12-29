using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees.Shapes;

internal sealed class SpheroidFoliage
{
    private const float TuftHeight = 0.25f;

    internal float Width { get; init; }
    internal float Height { get; init; }
    internal float Bias { get; init; }
    internal int ExtraWidth { get; init; }
    internal int Tufts { get; init; }

    internal void Place(TreePlacer tree, BlockPos center)
    {
        PlaceBody(tree, center, Width + tree.Random.NextInt(ExtraWidth + 1));
        for (int i = 0; i < Tufts; ++i)
            PlaceTuft(tree, center);
    }

    private void PlaceBody(TreePlacer tree, BlockPos center, float width)
    {
        for (int y = 0; y <= Height; ++y)
        {
            tree.PlaceLeaf(center.Above(y));
            tree.PlaceLeaf(center.Below(y));
        }

        for (int x = 0; x <= width; ++x)
        {
            for (int z = 1; z <= width; ++z)
            {
                float flat = (x * x + z * z) / (width * width);
                if (flat > 1.0f)
                    continue;
                FoliageShapes.PlaceTurned(tree, center, x, z);
                for (int y = 1; y <= Height; ++y)
                {
                    if (flat + Rise(y - Bias) <= 1.0f)
                        FoliageShapes.PlaceTurned(tree, center.Above(y), x, z);
                    if (flat + Rise(y + Bias) <= 1.0f)
                        FoliageShapes.PlaceTurned(tree, center.Below(y), x, z);
                }
            }
        }
    }

    private float Rise(float y) => y * y / (Height * Height);

    private void PlaceTuft(TreePlacer tree, BlockPos center)
    {
        float yaw = tree.Random.NextFloat() * MathF.Tau;
        float rise = tree.Random.NextFloat() * 2.0f - 1.0f;
        float reach = MathF.Sqrt(1.0f - rise * rise) * (Width - 1.0f);
        BlockPos corner = center.Offset(RoundOut(reach * MathF.Cos(yaw)),
            (int)(rise * (Height + TuftHeight) + Bias), RoundOut(reach * MathF.Sin(yaw)));
        tree.PlaceLeaf(corner);
        tree.PlaceLeaf(corner.East());
        tree.PlaceLeaf(corner.South());
        tree.PlaceLeaf(corner.East().South());
    }

    private static int RoundOut(float value)
    {
        int whole = (int)value;
        return whole < 0 ? whole - 1 : whole;
    }
}
