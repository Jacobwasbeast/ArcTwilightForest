using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class TowerRoof : TowerPiece
{
    internal const int GuardList = 1;

    private const int Height = 12;

    private static readonly Action<PieceCanvas, int>[] s_shapes =
    {
        TowerSpires.BuildAntenna, TowerSpires.BuildAntenna, TowerSpires.BuildCactus, TowerSpires.BuildRings,
        TowerSpires.BuildPosts
    };

    private readonly int _size;
    private readonly int _shape;

    internal TowerRoof(TowerSection tower, Random random)
        : base(tower.Depth, new BoundingBox(tower.Box.X0, tower.Box.Y1, tower.Box.Z0, tower.Box.X1,
            tower.Box.Y1 + Height, tower.Box.Z1), tower.Facing)
    {
        _size = tower.Size;
        _shape = random.NextInt(s_shapes.Length);
    }

    internal override int SpawnList => GuardList;

    internal override void Build(PieceCanvas canvas) => s_shapes[_shape](canvas, _size);
}
