using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class TreasureRoom : StrongholdPiece
{
    private const string Loot = "stronghold_room";

    internal TreasureRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, 1, 9, 7, 18), facing)
    {
    }

    internal override void Grow(StrongholdGrowth growth) => AddDoor(4, 1, 0);

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 6, 17);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 4, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 1, 1, 13, Direction.East);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 4, Direction.West);
        StrongholdDecor.BuildWallStatue(canvas, 7, 1, 13, Direction.West);
        StrongholdDecor.BuildWallStatue(canvas, 4, 1, 16, Direction.North);
        canvas.Fill(StrongholdBlocks.PickWall, 1, 1, 8, 7, 5, 9);
        canvas.Fill(StrongholdBlocks.Bars, 3, 1, 8, 5, 4, 9);
        canvas.SetSpawner(LairMonsters.HelmetCrab.GameType, 4, 1, 4);
        canvas.SetSpawner(LairMonsters.HelmetCrab.GameType, 4, 4, 15);
        canvas.SetChest(Loot, 2, 4, 13, canvas.Turn(Direction.West));
        canvas.SetChest(Loot, 6, 4, 13, canvas.Turn(Direction.East));
        BuildDoors(canvas);
    }

    protected override void BuildDoor(PieceCanvas canvas, BlockPos door, int stepX, int stepZ)
    {
        canvas.Fill(StrongholdBlocks.Bars, door.X - stepX, door.Y, door.Z - stepZ, door.X + stepX, door.Y + 3,
            door.Z + stepZ);
    }
}
