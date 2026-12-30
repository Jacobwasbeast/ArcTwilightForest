using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class WingTower : TowerSection
{
    internal const int SmallSize = 9;

    private const int HeightDrop = 4;
    private const int HeightRange = 10;
    private const int TimberRarity = 3;
    private const int BalconyRarity = 4;
    private const int LowestStrike = 2;
    private const int StrikeMargin = 7;
    private const int StrikeStrength = 3;

    internal WingTower(int depth, BlockPos corner, Direction facing, int size, int height)
        : base(depth, corner, facing, size, height)
    {
    }

    internal bool HoldsKey { get; set; }

    private bool IsSmall => Size <= SmallSize;

    internal override void Grow(LandmarkLayout layout)
    {
        Random random = layout.Random;
        AddDoor(FindLowDoor(Rotation.Clockwise180));
        layout.Add(new TowerRoof(this, random));
        layout.Add(new TowerBeard(this));
        if (!IsSmall)
        {
            foreach (Rotation turn in Rotation.Values)
                GrowSide(layout, turn);
        }
        else if (random.NextInt(BalconyRarity) == 0)
        {
            Rotation turn = Rotation.Values[random.NextInt(Rotation.Values.Length)];
            TryAddBalcony(layout, turn, FindDoor(turn));
        }
    }

    internal override void Build(PieceCanvas canvas)
    {
        Random random = MakeRandom(canvas.Level);
        TowerWalls.Build(canvas, Size, Height);
        string loot = !IsDeadEnd() ? null : HoldsKey ? TowerTreasure.KeyLoot : TowerTreasure.Loot;
        if (IsSmall && random.NextInt(TimberRarity) == 0)
            WingTimber.Build(canvas, random, Size, Height, loot);
        else
            WingFloors.Build(canvas, random, Size, Height, Box.Y0, loot);
        BuildDoors(canvas);
        if (!random.NextBoolean() || HoldsKey)
            return;
        int strikes = !IsSmall && random.NextBoolean() ? 2 : 1;
        for (int i = 0; i < strikes; ++i)
            TowerDamage.Strike(canvas, random, random.NextInt(Size),
                random.NextInt(Height - StrikeMargin) + LowestStrike, random.NextInt(Size), StrikeStrength);
    }

    private void GrowSide(LandmarkLayout layout, Rotation turn)
    {
        Random random = layout.Random;
        BlockPos door = FindDoor(turn);
        int height = RoundHeight(Height - HeightDrop + random.NextInt(HeightRange) - random.NextInt(HeightRange));
        if (!TryAddWing(layout, turn, door, SmallSize, height) &&
            (turn == Rotation.Clockwise180 || random.NextBoolean()))
            TryAddBalcony(layout, turn, door);
    }
}
