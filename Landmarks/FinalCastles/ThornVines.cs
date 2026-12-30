using System;
using ArcTwilightForest.Building;
using ArcTwilightForest.Thorns;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class ThornVines : CastlePiece
{
    private const int Overhang = 5;
    private const int Start = 7;
    private const int Edge = 3;
    private const int Spread = 13;
    private const int LowestVine = 122;
    private const int Twists = 4;

    private readonly int _span;

    internal ThornVines(int depth, BoundingBox tower, Direction facing)
        : base(depth, Skirt(tower, tower.Y1 - 1, 2, Overhang), facing) => _span = Box.X1 - Box.X0 + 1;

    internal override void Build(PieceCanvas canvas)
    {
        Random random = MakeRandom(canvas.Level);
        foreach (Rotation rotation in Rotation.Values)
            GrowVine(canvas.Turn(rotation), random);
    }

    private void GrowVine(PieceCanvas canvas, Random random)
    {
        int x = Edge + random.NextInt(Spread);
        int z = Edge + random.NextInt(Spread);
        int twist = random.NextInt(Twists);
        int twistLength = 3 + random.NextInt(3);
        var branches = new Random(random.NextLong());
        BlockState thorns = TwilightThorns.BrownThorns.DefaultBlockState;
        for (int y = Start; Box.Y0 + y > LowestVine; --y)
        {
            if (canvas.Get(x, y, z).GetBlock() == TwilightMasonry.Deadrock)
                return;
            int stepX = twist < 2 ? 1 : -1;
            int stepZ = twist is 0 or 3 ? 1 : -1;
            canvas.Fill(thorns, Math.Min(x, x + stepX), y, Math.Min(z, z + stepZ), Math.Max(x, x + stepX), y,
                Math.Max(z, z + stepZ));
            int phase = Math.Abs(y % twistLength);
            if (phase == 1)
                GrowBranch(canvas, new Random(branches.NextLong()), x, y, z);
            if (phase == 0)
                twist = (twist + 1) % Twists;
        }
    }

    private void GrowBranch(PieceCanvas canvas, Random random, int x, int y, int z)
    {
        Direction direction = DirectionPlane.Horizontal.GetRandomDirection(random);
        int length = 2 + random.NextInt(3);
        int endX = x + length * direction.StepX;
        int endZ = z + length * direction.StepZ;
        if (endX <= 0 || endX >= _span || endZ <= 0 || endZ >= _span)
            return;
        BlockState level = Lay(direction.Axis);
        BlockState upright = Lay(DirectionAxis.Y);
        for (int i = 0; i < length; ++i)
        {
            if (i > 0)
                canvas.Set(level, x + direction.StepX * i, y, z + direction.StepZ * i);
            canvas.Set(upright, endX, y + i, endZ);
            if (i > length / 2)
                canvas.Set(level, x + direction.StepX * i, y + length - 1, z + direction.StepZ * i);
        }
    }

    private static BlockState Lay(DirectionAxis axis) => TwilightThorns.GreenThorns.DefaultBlockState
        .SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty, axis);
}
