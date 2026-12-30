using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal sealed class TrollTunnel : TrollCavern
{
    private const int Deepest = 3;
    private const int BranchSize = 20;
    private const int GardenGap = 30;
    private const int FeatureRarity = 3;

    private readonly bool[] _isOpen = { false, false, true, false };

    internal TrollTunnel(int depth, BlockPos corner, Direction facing, int size)
        : base(depth, Frame(corner, facing, size, TunnelHeight), facing, size, TunnelHeight)
    {
    }

    internal void Grow(LandmarkLayout layout)
    {
        if (Depth >= Deepest)
            return;
        for (int i = 0; i < _isOpen.Length; ++i)
        {
            Rotation turn = Rotation.Values[i];
            BlockPos opening = PickOpening(layout.Random, turn);
            if (!layout.Random.NextBoolean() && TryAddGarden(layout, turn, opening) ||
                TryAddTunnel(layout, turn, opening, BranchSize))
                _isOpen[i] = true;
        }
    }

    internal override void Build(PieceCanvas canvas)
    {
        Hollow(canvas);
        Random random = MakeRandom(canvas.Level);
        int ways = 0;
        for (int i = 0; i < _isOpen.Length; ++i)
        {
            if (_isOpen[i])
                ++ways;
            else
                CaveWalls.Build(canvas.Turn(Rotation.Values[i]), random, Size, Height);
        }

        GrowSpikes(canvas);
        if (ways == 1 && random.NextInt(FeatureRarity) == 0)
            CaveWalls.BuildCrate(canvas, Size);
        else if (random.NextInt(FeatureRarity) == 0)
            CaveWalls.BuildMonolith(canvas, random, Size);
    }

    private bool TryAddGarden(LandmarkLayout layout, Rotation turn, BlockPos opening)
    {
        Direction facing = turn.Rotate(Facing);
        var garden = new TrollGarden(Depth + 1, FindCaveCorner(opening, TrollGarden.Width, facing), facing);
        BoundingBox box = garden.Box;
        LandmarkPiece obstacle = layout.FindCollision(box);
        if (obstacle != null && obstacle != this)
            return false;
        var corner = new BoundingBox(box.X0 - GardenGap, box.Y0 - GardenGap, box.Z0 - GardenGap,
            box.X1 - GardenGap, box.Y1 - GardenGap, box.Z1 - GardenGap);
        foreach (LandmarkPiece piece in layout.Pieces)
        {
            if (piece is TrollGarden && piece.Box.Intersects(corner))
                return false;
        }

        layout.Add(garden);
        return true;
    }
}
