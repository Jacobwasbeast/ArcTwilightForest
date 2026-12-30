using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class StairRoom : StrongholdPiece
{
    private const int TrapRarity = 3;

    private readonly bool _isAscending;
    private bool _hasCache;
    private bool _isTrapped;

    internal StairRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, 4, EntersBelow(entry) ? 1 : 8, 9, 14, 9), facing) =>
        _isAscending = EntersBelow(entry);

    internal override void Grow(StrongholdGrowth growth)
    {
        AddDoor(4, _isAscending ? 1 : 8, 0);
        growth.Extend(this, Rotation.None, 4, _isAscending ? 8 : 1, 9);
        _hasCache = growth.Random.NextBoolean();
        _isTrapped = growth.Random.NextInt(TrapRarity) == 0;
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 8, 13, 8);
        BlockState platform = GameBlocks.SmoothStoneSlab.DefaultBlockState.SetValue(HalfSlabBlock.Type,
            HalfSlabBlock.Top);
        canvas.Fill(platform, 1, 7, 1, 7, 7, 7);
        canvas.Clear(2, 7, 2, 6, 7, 6);
        PieceCanvas flight = canvas.Turn(_isAscending ? Rotation.None : Rotation.Clockwise180);
        for (int step = 1; step < 8; ++step)
        {
            flight.Clear(3, step + 1, step, 5, step + 1, step);
            flight.Fill(StrongholdBlocks.MakeStair(Direction.North), 3, step, step, 5, step, step);
            flight.Fill(StrongholdBlocks.Underbrick, 3, step - 1, step, 5, step - 1, step);
        }

        if (_hasCache)
            StrongholdDecor.BuildCache(flight, 4, 6, _isTrapped);
        if (_isAscending)
            StrongholdDecor.BuildWallStatue(canvas, 4, 8, 1, Direction.South);
        else
            StrongholdDecor.BuildWallStatue(canvas, 4, 8, 7, Direction.North);
        BuildDoors(canvas);
    }
}
