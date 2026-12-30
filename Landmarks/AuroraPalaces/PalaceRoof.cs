using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceRoof : TowerPiece
{
    private readonly int _size;

    internal PalaceRoof(PalaceTower tower)
        : base(tower.Depth + 1, new BoundingBox(tower.Box.X0, tower.Box.Y1, tower.Box.Z0,
            tower.Box.X1, tower.Box.Y1 + IceWedge.GetHeight(tower.Size, tower.Size), tower.Box.Z1), tower.Facing) =>
        _size = tower.Size;

    internal override int SpawnList => -1;

    internal override void Build(PieceCanvas canvas) => IceWedge.Build(canvas, _size, 0, 1);
}
