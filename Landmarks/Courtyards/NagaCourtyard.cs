using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class NagaCourtyard : LandmarkPiece
{
    private const int Radius = 22;
    private const int Height = 9;
    private const int SpawnerHeight = 2;

    private readonly BlockPos _spawner;

    internal NagaCourtyard(BlockPos center) : base(new BoundingBox(center.X - Radius, center.Y - 1, center.Z - Radius,
        center.X + Radius, center.Y + Height, center.Z + Radius), Direction.South) =>
        _spawner = center.Above(SpawnerHeight);

    internal override BeardKind Beard => BeardKind.Thin;

    internal override void Build(PieceCanvas canvas)
    {
        if (canvas.Clip.IsInside(_spawner))
        {
            canvas.Level.SetBlock(_spawner, TwilightBosses.Naga.Spawner.DefaultBlockState, Block.UpdateClients,
                false);
        }
    }
}
