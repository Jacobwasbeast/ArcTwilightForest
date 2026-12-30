using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class MainTower : TowerSection
{
    private const int Width = 19;
    private const int Tallest = 245;
    private const int LowestHeight = 56;
    private const int HeightRange = 32;
    private const int Top = 2;
    private const int WingSize = 11;
    private const int LowestWing = 21;
    private const int WingRange = 10;
    private const int LowestEntrance = 10;
    private const int EntranceRange = 5;
    private const int Keys = 4;

    internal MainTower(int depth, BlockPos corner, Direction facing, Random random)
        : base(depth, corner, facing, Width, PickHeight(corner.Y, random))
    {
    }

    protected override int DoorDepth => TowerFloors.Spacing;

    private bool IsTop => Depth == Top;

    internal override void Grow(LandmarkLayout layout)
    {
        if (Depth > 0)
            AddDoor(FindLowDoor(Rotation.Clockwise180));
        Rotation next = null;
        if (IsTop)
        {
            foreach (Rotation turn in Rotation.Values)
                AddBossTrap(layout, turn);
        }
        else
        {
            next = Rotation.Values[layout.Random.NextInt(Rotation.Values.Length)];
            foreach (Rotation turn in Rotation.Values)
            {
                if (turn != next)
                    TryAddWing(layout, turn, FindDoor(turn));
            }
        }

        GrowBottom(layout);
        if (IsTop)
            return;
        AddNextTower(layout, next);
        layout.Add(new TowerRoof(this, layout.Random));
        HideKeys(layout);
    }

    internal override void Build(PieceCanvas canvas)
    {
        Random random = MakeRandom(canvas.Level);
        TowerWalls.Build(canvas, Size, Height);
        if (Depth == 0)
            TowerWalls.BuildFoundation(canvas, Size);
        new TowerFloors(canvas, random, Size, Height, Box.Y0, IsTop).Build();
        BuildDoors(canvas);
    }

    private static int PickHeight(int ground, Random random)
    {
        int spacing = TowerFloors.Spacing;
        int height = LowestHeight + random.NextInt(HeightRange) / spacing * spacing;
        int excess = ground + height - 1 - Tallest;
        return excess > 0 ? height - (excess / spacing + 1) * spacing : height;
    }

    private void GrowBottom(LandmarkLayout layout)
    {
        if (Depth == 0)
        {
            AddEntrance(layout, Rotation.None);
            AddEntrance(layout, Rotation.Clockwise180);
            return;
        }

        foreach (Rotation turn in Rotation.Values)
        {
            if (turn != Rotation.Clockwise180)
                TryAddWing(layout, turn, FindLowDoor(turn));
        }

        layout.Add(new TowerBeard(this));
    }

    private void TryAddWing(LandmarkLayout layout, Rotation turn, BlockPos door) =>
        TryAddWing(layout, turn, door, WingSize, RoundHeight(LowestWing + layout.Random.NextInt(WingRange)));

    private void AddEntrance(LandmarkLayout layout, Rotation turn)
    {
        int height = RoundHeight(LowestEntrance + layout.Random.NextInt(EntranceRange));
        TowerBridge bridge = AddBridge(layout, turn, FindLowDoor(turn));
        Add(layout, new EntranceTower(bridge.FindNextCorner(EntranceTower.Width), bridge.Facing, height));
    }

    private void AddNextTower(LandmarkLayout layout, Rotation turn)
    {
        TowerBridge bridge = AddBridge(layout, turn, FindDoor(turn), TowerDoorKind.Locked);
        Add(layout, new MainTower(Depth + 1, bridge.FindNextCorner(Width), bridge.Facing, layout.Random));
    }

    private void AddBossTrap(LandmarkLayout layout, Rotation turn)
    {
        TowerBridge bridge = AddBridge(layout, turn, FindDoor(turn));
        Add(layout, new BossTrapTower(Depth, bridge.FindNextCorner(BossTrapTower.Width), bridge.Facing));
    }

    private static void Add(LandmarkLayout layout, TowerSection tower)
    {
        layout.Add(tower);
        tower.Grow(layout);
    }

    private void HideKeys(LandmarkLayout layout)
    {
        var hides = new List<WingTower>();
        foreach (LandmarkPiece piece in layout.Pieces)
        {
            if (piece is WingTower { Size: WingTower.SmallSize } wing && wing.Depth == Depth)
                hides.Add(wing);
        }

        for (int i = 0; i < Keys && hides.Count > 0; ++i)
        {
            int pick = layout.Random.NextInt(hides.Count);
            hides[pick].HoldsKey = true;
            hides.RemoveAt(pick);
        }
    }
}
