using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal class MazeTower : CastlePiece
{
    internal const int Radius = 6;
    internal const int BridgeGap = 7;

    private const int LeastBranches = 2;
    private const int ShortestBridge = 14;
    private const int BridgeSpread = 24;
    private const int Berth = 6;

    private readonly List<BlockPos> _doors = new();
    private int _openSides;
    private int _highestDoor;

    internal MazeTower(int depth, BlockPos pos, Direction facing, CastleColour colour, TowerFloors floors)
        : this(depth, Center(pos.Below(floors.EntryHeight), Radius, floors.Height), facing, colour, floors)
    {
    }

    protected MazeTower(int depth, BoundingBox box, Direction facing, CastleColour colour, TowerFloors floors)
        : base(depth, box, facing)
    {
        Colour = colour;
        Size = box.X1 - box.X0 + 1;
        Height = floors.Height;
        OpenDoor(new BlockPos(0, floors.EntryHeight, Size / 2), facing.GetOpposite());
    }

    internal CastleColour Colour { get; }
    internal int Size { get; }
    internal int Height { get; }
    protected virtual bool HasRoofStairs => Height - _highestDoor <= TowerFloors.Rise + 1;

    internal virtual void Dress(LandmarkLayout layout)
    {
        layout.Add(new TowerFooting(Depth, Box, Facing, layout.Ground));
        layout.Add(layout.Random.NextBoolean()
            ? new ConicalRoof(Depth, Box, Facing, layout.Random)
            : new CrenellatedRoof(Depth, Box, Facing));
    }

    internal BlockPos FindDoor(Direction facing, int y)
    {
        Rotation turn = QuarterTurns.Between(Facing, facing);
        int middle = Size / 2;
        int last = Size - 1;
        if (turn == Rotation.None)
            return new BlockPos(last, y, middle);
        if (turn == Rotation.Clockwise180)
            return new BlockPos(0, y, middle);
        return new BlockPos(middle, y, turn == Rotation.Clockwise90 ? last : 0);
    }

    internal int PickDoorHeight(Random random) => random.NextInt(Height / TowerFloors.Rise) * TowerFloors.Rise;

    internal BlockPos Locate(BlockPos door) => Locate(door.X, door.Y, door.Z);

    internal bool TryConnect(LandmarkLayout layout, MazeTower tower, BlockPos door, Direction facing, int distance)
    {
        if (layout.FindCollision(Skirt(tower.Box, tower.Box.Y0, tower.Box.Y1 - tower.Box.Y0 + 1, Berth)) != null)
            return false;
        layout.Add(tower);
        tower.Dress(layout);
        AddBridge(layout, door, facing, distance);
        return true;
    }

    internal void AddBridge(LandmarkLayout layout, BlockPos door, Direction facing, int distance)
    {
        layout.Add(new CastleBridge(Depth, Step(Locate(door), facing, 1), facing, distance - BridgeGap));
        OpenDoor(door, facing);
    }

    internal void AddRuin(LandmarkLayout layout)
    {
        Direction facing = DirectionPlane.Horizontal.GetRandomDirection(layout.Random);
        if ((_openSides & 1 << facing.Data2D) == 0 && !TryAddRuin(layout, facing))
            TryAddRuin(layout, DirectionPlane.Horizontal.GetRandomDirection(layout.Random));
    }

    internal override void Build(PieceCanvas canvas)
    {
        int last = Size - 1;
        CastleBlocks.BuildHall(canvas, 0, 0, 0, last, Height - 1, last);
        for (int x = 0; x < Size; ++x)
        for (int z = 0; z < Size; ++z)
            canvas.FillDown(CastleBlocks.Brick, x, -1, z);
        Random random = MakeRandom(canvas.Level);
        int branches = LeastBranches + random.NextInt(4) + random.NextInt(3);
        for (int i = 0; i < branches; ++i)
            RuneBranches.Grow(canvas, random, Colour.Runes, Size, Height);
        BuildFloors(canvas);
        foreach (BlockPos door in _doors)
            BuildDoor(canvas, door);
    }

    internal static int PickDistance(Random random) => ShortestBridge + random.NextInt(BridgeSpread);

    protected virtual MazeTower MakeRuin(BlockPos pos, Direction facing, Random random) =>
        new DamagedTower(Depth + 1, pos, facing, random);

    protected void OpenDoor(BlockPos door, Direction facing)
    {
        _doors.Add(door);
        _openSides |= 1 << facing.Data2D;
        _highestDoor = Math.Max(_highestDoor, door.Y);
    }

    protected virtual void BuildFloors(PieceCanvas canvas)
    {
        int floors = _highestDoor / TowerFloors.Rise + 1;
        Rotation turn = Rotation.Clockwise90;
        for (int floor = 1; floor < floors; ++floor)
        {
            int y = floor * TowerFloors.Rise;
            canvas.Fill(CastleBlocks.Brick, 1, y, 1, 11, y, 11);
            turn = turn.GetRotated(Rotation.Clockwise180);
            TowerStairs.Build(canvas.Turn(turn), y);
        }

        if (HasRoofStairs)
            TowerStairs.Build(canvas.Turn(Rotation.Values[floors + 2 & 3]), Height - 1);
    }

    private bool TryAddRuin(LandmarkLayout layout, Direction facing)
    {
        BlockPos door = FindDoor(facing, PickDoorHeight(layout.Random));
        int distance = PickDistance(layout.Random);
        MazeTower ruin = MakeRuin(Step(Locate(door), facing, distance), facing, layout.Random);
        return TryConnect(layout, ruin, door, facing, distance);
    }

    private void BuildDoor(PieceCanvas canvas, BlockPos door)
    {
        bool isOnSide = door.X == 0 || door.X == Size - 1;
        int stepX = isOnSide ? 0 : 1;
        int stepZ = isOnSide ? 1 : 0;
        canvas.Fill(CastleBlocks.Accent, door.X - stepX * 2, door.Y, door.Z - stepZ * 2, door.X + stepX * 2,
            door.Y + 5, door.Z + stepZ * 2);
        canvas.Fill(Colour.Door, door.X - stepX, door.Y + 1, door.Z - stepZ, door.X + stepX, door.Y + 4,
            door.Z + stepZ);
    }
}
