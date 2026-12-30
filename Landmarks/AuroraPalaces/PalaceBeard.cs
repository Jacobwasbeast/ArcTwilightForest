using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceBeard : TowerPiece
{
    private readonly int _size;

    internal PalaceBeard(PalaceTower tower)
        : base(tower.Depth + 1, new BoundingBox(tower.Box.X0, tower.Box.Y0 - IceWedge.GetHeight(tower.Size, tower.Size),
            tower.Box.Z0, tower.Box.X1, tower.Box.Y0, tower.Box.Z1), tower.Facing) => _size = tower.Size;

    internal override void Build(PieceCanvas canvas) =>
        IceWedge.Build(canvas, _size, IceWedge.GetHeight(_size, _size), -1);
}
