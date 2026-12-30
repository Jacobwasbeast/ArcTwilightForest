using System;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Shapes;
using ArcTwilightForest.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.HollowTrees;

internal sealed class HollowOak : LandmarkPiece
{
    private const int RootDepth = 8;
    private const int CrownRoom = 3;

    private static readonly TreePalette s_palette = TreePalette.Of(TwilightWoods.TwilightOak, TwilightTrees.OakLeaves);

    private readonly BlockPos _foot;
    private readonly int _height;
    private readonly int _radius;
    private readonly long _seed;

    internal HollowOak(BlockPos foot, int height, int radius, long seed)
        : base(Frame(foot, height, radius), Direction.South)
    {
        _foot = foot;
        _height = height;
        _radius = radius;
        _seed = seed;
    }

    internal override void Build(PieceCanvas canvas)
    {
        var tree = new TreePlacer(canvas.Level, new Random(_seed), s_palette, false, canvas.Clip);
        new HollowTree(tree, _foot, _height, _radius).Build();
    }

    private static BoundingBox Frame(BlockPos foot, int height, int radius)
    {
        int crown = HollowTree.GetCrownReach(radius);
        int reach = radius + 2 * crown;
        return new BoundingBox(foot.X - reach, Math.Max(foot.Y - RootDepth, 0), foot.Z - reach, foot.X + reach,
            Math.Min(foot.Y + height + crown + CrownRoom, Level.MaxBuildHeight - 1), foot.Z + reach);
    }
}
