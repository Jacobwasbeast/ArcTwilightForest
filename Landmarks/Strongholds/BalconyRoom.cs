using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class BalconyRoom : StrongholdPiece
{
    private readonly bool _isAscending;

    internal BalconyRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, EntersBelow(entry) ? 4 : 13, EntersBelow(entry) ? 1 : 8, 18, 14, 27),
            facing) => _isAscending = EntersBelow(entry);

    internal override void Grow(StrongholdGrowth growth)
    {
        growth.Extend(this, Rotation.None, 13, 1, 27);
        growth.Extend(this, Rotation.Clockwise90, -1, 1, 13);
        growth.Extend(this, Rotation.Counterclockwise90, 18, 1, 13);
        growth.Extend(this, Rotation.None, 4, 8, 27);
        growth.Extend(this, Rotation.Clockwise90, -1, 8, 4);
        growth.Extend(this, Rotation.Counterclockwise90, 18, 8, 22);
        if (_isAscending)
        {
            AddDoor(4, 1, 0);
            growth.Extend(this, Rotation.Clockwise180, 13, 8, -1);
        }
        else
        {
            AddDoor(13, 8, 0);
            growth.Extend(this, Rotation.Clockwise180, 4, 1, -1);
        }
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 13, 26);
        canvas.Fill(StrongholdBlocks.PickWall, 1, 6, 1, 16, 7, 25);
        canvas.Fill(StrongholdBlocks.Fence, 4, 8, 4, 13, 8, 22);
        canvas.Clear(5, 6, 5, 12, 8, 21);
        BuildHalf(canvas);
        BuildHalf(canvas.Turn(Rotation.Clockwise180));
        BuildDoors(canvas);
    }

    private static void BuildHalf(PieceCanvas canvas)
    {
        canvas.Fill(StrongholdBlocks.Pillar, 4, 1, 4, 4, 12, 4);
        StrongholdDecor.AddBraces(canvas, 4, 4, Direction.South, 5, 12);
        StrongholdDecor.AddBraces(canvas, 4, 4, Direction.East, 5, 12);
        canvas.Fill(StrongholdBlocks.Pillar, 13, 1, 4, 13, 12, 4);
        StrongholdDecor.AddBraces(canvas, 13, 4, Direction.South, 5, 12);
        StrongholdDecor.AddBraces(canvas, 13, 4, Direction.West, 5, 12);
        canvas.Fill(StrongholdBlocks.Pillar, 13, 1, 8, 13, 12, 8);
        StrongholdDecor.AddBraces(canvas, 13, 8, Direction.South, 5, 12);
        StrongholdDecor.AddBraces(canvas, 13, 8, Direction.North, 5, 12);
        StrongholdDecor.AddBraces(canvas, 13, 8, Direction.West, 12);
        for (int step = 1; step < 8; ++step)
        {
            canvas.Clear(step + 6, step + 1, 5, step + 6, step + 1, 7);
            canvas.Fill(StrongholdBlocks.MakeStair(Direction.West), step + 6, step, 5, step + 6, step, 7);
            canvas.Fill(StrongholdBlocks.Underbrick, step + 6, step - 1, 5, step + 6, step - 1, 7);
        }
    }
}
