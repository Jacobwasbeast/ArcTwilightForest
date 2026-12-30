using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class AtriumRoom : StrongholdPiece
{
    private const float GrassShare = 0.5f;
    private const int LowestJungleTree = 4;
    private const int JungleTreeRange = 7;

    private readonly bool _isAscending;

    internal AtriumRoom(int depth, Direction facing, BlockPos entry)
        : base(depth, Frame(entry, facing, EntersBelow(entry) ? 4 : 13, EntersBelow(entry) ? 1 : 8, 18, 14, 18),
            facing) => _isAscending = EntersBelow(entry);

    internal override void Grow(StrongholdGrowth growth)
    {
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

        growth.Extend(this, Rotation.None, 13, 1, 18);
        growth.Extend(this, Rotation.None, 4, 8, 18);
    }

    internal override void Build(PieceCanvas canvas)
    {
        StrongholdWalls.Build(canvas, 17, 13, 17);
        canvas.Fill(StrongholdBlocks.PickWall, 1, 6, 1, 16, 7, 16);
        canvas.Fill(StrongholdBlocks.Fence, 5, 8, 5, 12, 8, 12);
        canvas.Clear(6, 6, 6, 11, 8, 11);
        foreach (Rotation turn in Rotation.Values)
            BuildPillar(canvas.Turn(turn));
        StrongholdDecor.BuildCorners(canvas, 12);
        BlockState grass = GameBlocks.GrassBlock.DefaultBlockState;
        canvas.Shell(grass, grass, 6, 0, 6, 11, 0, 11, false, GrassShare);
        canvas.Fill(grass, 7, 0, 7, 10, 0, 10);
        BlockPos trunk = canvas.Find(8, 1, 8);
        if (canvas.Clip.IsInside(trunk))
            PlanterTrees.Grow(canvas.Level, canvas.Random, trunk, canvas.Random.NextInt(PlanterTrees.Kinds),
                LowestJungleTree + canvas.Random.NextInt(JungleTreeRange));
        StrongholdDecor.BuildCornerStatue(canvas, 2, 8, 2, Direction.East, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 2, 1, 15, Direction.East, Direction.North);
        StrongholdDecor.BuildCornerStatue(canvas, 15, 1, 2, Direction.West, Direction.South);
        StrongholdDecor.BuildCornerStatue(canvas, 15, 8, 15, Direction.West, Direction.North);
        BuildDoors(canvas);
    }

    private static void BuildPillar(PieceCanvas canvas)
    {
        canvas.Fill(StrongholdBlocks.Pillar, 5, 1, 5, 5, 12, 5);
        StrongholdDecor.AddBraces(canvas, 5, 5, Direction.South, 5, 12);
        StrongholdDecor.AddBraces(canvas, 5, 5, Direction.East, 5, 12);
    }
}
