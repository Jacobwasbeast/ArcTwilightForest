using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class FoundryRoom : StrongholdPiece
{
    private const int LowDoor = 6;
    private const int MiddleDoor = 13;
    private const int HighDoor = 20;
    private const int AlwaysHigh = 17;
    private const int AlwaysLow = 11;

    private readonly int _door;

    internal FoundryRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, FindDoor(entry), 18, 26, 18), facing) => _door = FindDoor(entry);

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, _door, 0);
        switch (_door)
        {
            case LowDoor:
                growth.Extend(this, Rotation.Clockwise90, -1, MiddleDoor, 13);
                growth.Extend(this, Rotation.Counterclockwise90, 18, MiddleDoor, 4);
                growth.Extend(this, Rotation.None, 13, HighDoor, 18);
                break;
            case MiddleDoor:
                growth.Extend(this, Rotation.Clockwise90, -1, LowDoor, 13);
                growth.Extend(this, Rotation.Counterclockwise90, 18, HighDoor, 4);
                growth.Extend(this, Rotation.None, 13, MiddleDoor, 18);
                break;
            default:
                growth.Extend(this, Rotation.None, 13, LowDoor, 18);
                growth.Extend(this, Rotation.Clockwise90, -1, MiddleDoor, 13);
                growth.Extend(this, Rotation.Counterclockwise90, 18, MiddleDoor, 4);
                break;
        }
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 25, 17);
        canvas.Fill(GameBlocks.Lava.DefaultBlockState, 1, 0, 1, 16, 4, 16);
        BuildLedge(canvas, HighDoor - 1);
        BuildLedge(canvas, MiddleDoor - 1);
        BuildLedge(canvas, LowDoor - 1);
        StrongholdDecor.BuildCorners(canvas, 24);
        BlockPos corner = canvas.Find(0, 0, 0);
        new OreMass(new Random(canvas.Level.GetSeed() ^ ChunkPos.AsLong(corner.X, corner.Z))).Build(canvas);
        BuildDoors(canvas);
    }

    private static void BuildLedge(PieceCanvas canvas, int y)
    {
        canvas.Fill(StrongholdBlocks.PickWall, 1, y, 1, 16, y, 16);
        canvas.Clear(2, y, 2, 15, y, 15);
    }

    private static int FindDoor(BlockPos entry)
    {
        if (entry.Y > AlwaysHigh)
            return HighDoor;
        return entry.Y < AlwaysLow ? LowDoor : MiddleDoor;
    }
}
