using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal sealed class TrollHall : TrollCavern
{
    private const int Width = 30;
    private const int Tall = 20;
    private const int TunnelSize = 18;
    private const int Patches = 32;

    internal TrollHall(BlockPos top) : base(0, new BoundingBox(top.X - Width / 2, top.Y - Tall, top.Z - Width / 2,
        top.X + Width / 2, top.Y, top.Z + Width / 2), Direction.South, Width, Tall)
    {
    }

    internal void Grow(LandmarkLayout layout)
    {
        foreach (Rotation turn in Rotation.Values)
            TryAddTunnel(layout, turn, PickOpening(layout.Random, turn), TunnelSize);
        layout.Add(new TrollVault(Depth + 1,
            new BlockPos((Box.X0 + Box.X1) / 2, Box.Y0, (Box.Z0 + Box.Z1) / 2)));
    }

    internal override void Build(PieceCanvas canvas)
    {
        Hollow(canvas);
        GrowSpikes(canvas);
        Random random = MakeRandom(canvas.Level);
        for (int i = 0; i < Patches; ++i)
            ScatterAbove(canvas, CaveSoils.WideUberous, random, PickSpot(random));
    }
}
