using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class TowerBeard : TowerPiece
{
    private readonly int _size;

    internal TowerBeard(TowerSection tower)
        : base(tower.Depth + 1, new BoundingBox(tower.Box.X0, tower.Box.Y0 - tower.Size / 2, tower.Box.Z0,
            tower.Box.X1, tower.Box.Y1, tower.Box.Z1), tower.Facing) => _size = tower.Size;

    internal override void Build(PieceCanvas canvas)
    {
        int last = _size - 1;
        for (int step = 0; step <= last; ++step)
        {
            BuildColumn(canvas, step, 0);
            BuildColumn(canvas, step, last);
            BuildColumn(canvas, 0, step);
            BuildColumn(canvas, last, step);
        }
    }

    private void BuildColumn(PieceCanvas canvas, int x, int z)
    {
        int height = _size / 2;
        int length = Math.Min(Math.Abs(x - height), Math.Abs(z - height)) - 1;
        if (length == height - 1)
            ++length;
        else if (length < 0)
            length = 1;
        canvas.Fill(TowerBlocks.Encased, x, height - length, z, x, height - 1, z);
    }
}
