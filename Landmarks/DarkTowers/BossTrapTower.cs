using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class BossTrapTower : TowerSection
{
    internal const int Width = 11;

    private const int Tall = 9;
    private const int FloorSpacing = 4;

    internal BossTrapTower(int depth, BlockPos corner, Direction facing) : base(depth, corner, facing, Width, Tall)
    {
    }

    internal override int SpawnList => -1;

    internal override void Grow(LandmarkLayout layout)
    {
        AddDoor(FindLowDoor(Rotation.Clockwise180));
        layout.Add(new TowerBeard(this));
        foreach (Rotation turn in Rotation.Values)
        {
            if (turn != Rotation.Clockwise180 && layout.Random.NextBoolean())
                TryAddBalcony(layout, turn, FindLowDoor(turn));
        }
    }

    internal override void Build(PieceCanvas canvas)
    {
        Random random = MakeRandom(canvas.Level);
        TowerWalls.Build(canvas, Size, Height);
        BuildDoors(canvas);
        WingFloors.BuildFull(canvas, Size, FloorSpacing);
        for (int inset = 2; inset <= 3; ++inset)
        {
            WingFloors.BuildStairs(canvas.Turn(Rotation.Counterclockwise90), Size, FloorSpacing, Size - inset,
                FloorSpacing);
            WingFloors.BuildStairs(canvas.Turn(Rotation.Clockwise90), Size, Height - 1, Size - inset, FloorSpacing);
        }

        TowerDamage.Strike(canvas, random, 5, Height + 2, 5, 4);
        TowerDamage.Strike(canvas, random, 0, Height, 0, 3);
        TowerDamage.Strike(canvas, random, 0, Height, 8, 4);
        TowerDamage.Strike(canvas, random, 5, 6, 5, 2);
        BuildTrap(canvas);
    }

    private static void BuildTrap(PieceCanvas canvas)
    {
        canvas.Fill(TowerBlocks.Towerwood, 1, 0, 1, Width / 2, 0, Width - 2);
        canvas.Clear(1, 1, 1, Width / 2, 1, Width - 2);
        canvas.Set(TowerBlocks.GhastTrap, 5, 1, 5);
        canvas.Fill(TowerBlocks.Wire, 5, 1, 6, 5, 1, 8);
        canvas.Fill(TowerBlocks.Wire, 3, 1, 8, 4, 1, 8);
        canvas.Set(TowerBlocks.Plate, 2, 1, 8);
    }
}
