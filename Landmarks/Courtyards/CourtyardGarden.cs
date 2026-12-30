using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardGarden
{
    internal const int CellSize = 12;
    internal const int CellMiddle = 6;

    private const int PostSize = 5;
    private const int StatueRarity = 150;
    private const int TerraceDepth = 3;

    private static readonly string[] s_terraces =
    {
        "terrace_fire", "terrace_duct", "terrace_channel", "terrace_reservoir"
    };

    private readonly LandmarkLayout _layout;
    private readonly CourtyardMaze _maze;
    private readonly BlockPos _corner;

    internal CourtyardGarden(LandmarkLayout layout, CourtyardMaze maze, BlockPos corner)
    {
        _layout = layout;
        _maze = maze;
        _corner = corner;
    }

    internal void Lay()
    {
        for (int column = 0; column < CourtyardMaze.Cells; ++column)
        {
            for (int row = 0; row < CourtyardMaze.Cells; ++row)
            {
                if (_maze.IsTaken(column, row) && column != CourtyardMaze.Center && row != CourtyardMaze.Center)
                    continue;
                BlockPos post = _corner.Offset(column * CellSize + CellMiddle, 0, row * CellSize + CellMiddle);
                if (column == CourtyardMaze.Center && row == CourtyardMaze.Center)
                    LayPath(post, 0, 0);
                else
                    _layout.Add(MakePost(_maze[column, row], post));
                LayHedges(column, row, post);
                if ((_maze[column, row] & Paths.All) != 0)
                    LayPaths(column, row, post);
            }
        }
    }

    private CourtyardPiece MakePost(Paths ways, BlockPos post) => (ways & Paths.All) switch
    {
        Paths.West => MakeEnd(post, Rotation.None),
        Paths.North => MakeEnd(post, Rotation.Clockwise90),
        Paths.East => MakeEnd(post, Rotation.Clockwise180),
        Paths.South => MakeEnd(post, Rotation.Counterclockwise90),
        Paths.South | Paths.East => MakeCorner(post, Rotation.None),
        Paths.South | Paths.West => MakeCorner(post, Rotation.Clockwise90),
        Paths.North | Paths.West => MakeCorner(post, Rotation.Clockwise180),
        Paths.North | Paths.East => MakeCorner(post, Rotation.Counterclockwise90),
        Paths.All & ~Paths.West => MakeFork(post, Rotation.None),
        Paths.All & ~Paths.North => MakeFork(post, Rotation.Clockwise90),
        Paths.All & ~Paths.East => MakeFork(post, Rotation.Clockwise180),
        Paths.All & ~Paths.South => MakeFork(post, Rotation.Counterclockwise90),
        Paths.East | Paths.West => MakeLine(post, Rotation.None),
        Paths.North | Paths.South => MakeLine(post, Rotation.Clockwise90),
        Paths.All => CourtyardPiece.MakeHedge("hedge_intersection", post, Rotation.None),
        _ => MakeTerrace(post.Offset(-CellMiddle, -TerraceDepth, -CellMiddle))
    };

    private CourtyardPiece MakeEnd(BlockPos post, Rotation rotation) =>
        CourtyardPiece.MakeHedge(_layout.Random.NextBoolean() ? "hedge_end" : "hedge_end_pillar", post, rotation);

    private static CourtyardPiece MakeCorner(BlockPos post, Rotation rotation) =>
        CourtyardPiece.MakeHedge("hedge_corner", post, rotation);

    private static CourtyardPiece MakeFork(BlockPos post, Rotation rotation) =>
        CourtyardPiece.MakeHedge("hedge_t", post, rotation);

    private static CourtyardPiece MakeLine(BlockPos post, Rotation rotation) =>
        CourtyardPiece.MakeHedge("hedge_line", post, rotation);

    private CourtyardPiece MakeTerrace(BlockPos corner)
    {
        if (_layout.Random.NextInt(StatueRarity) == 0)
            return CourtyardPiece.MakeTerrace("terrace_statue", corner);
        int kind = _layout.Random.NextInt(s_terraces.Length + 1);
        return kind == s_terraces.Length
            ? CourtyardPiece.MakeHedgeTerrace(corner)
            : CourtyardPiece.MakeTerrace(s_terraces[kind], corner);
    }

    private void LayHedges(int column, int row, BlockPos post)
    {
        Paths ways = _maze[column, row];
        if ((ways & Paths.West) != 0)
        {
            LayHedge(post, -1, -PostSize - 1, Rotation.None);
            if (column > 0 && !_maze.IsTaken(column - 1, row))
                LayJoint(post, -PostSize - 2, Rotation.None);
        }

        if ((ways & Paths.North) != 0)
        {
            LayHedge(post, -1, -PostSize - 1, Rotation.Clockwise90);
            if (row > 0 && !_maze.IsTaken(column, row - 1))
                LayJoint(post, -PostSize - 2, Rotation.Clockwise90);
        }

        if ((ways & Paths.East) != 0 && IsEdge(column + 1, row))
            LayHedge(post, PostSize, PostSize + 1, Rotation.None);
        if ((ways & Paths.South) != 0 && IsEdge(column, row + 1))
            LayHedge(post, PostSize, PostSize + 1, Rotation.Clockwise90);
    }

    private void LayHedge(BlockPos post, int joint, int line, Rotation rotation)
    {
        LayJoint(post, joint, rotation);
        BlockPos corner = rotation == Rotation.None ? post.Offset(line, 0, 0) : post.Offset(0, 0, line);
        _layout.Add(MakeLine(corner, rotation));
    }

    private void LayJoint(BlockPos post, int joint, Rotation rotation)
    {
        BlockPos corner = rotation == Rotation.None ? post.Offset(joint, 0, 0) : post.Offset(PostSize - 1, 0, joint);
        _layout.Add(CourtyardPiece.MakeHedge("hedge_between", corner, rotation));
    }

    private void LayPaths(int column, int row, BlockPos post)
    {
        Paths ways = _maze[column, row];
        bool isWestOpen = IsEdge(column - 1, row) || (_maze[column - 1, row] & Paths.All) != 0;
        bool isNorthOpen = IsEdge(column, row - 1) || (_maze[column, row - 1] & Paths.All) != 0;
        bool isEastOpen = IsEdge(column + 1, row);
        bool isSouthOpen = IsEdge(column, row + 1);
        if (isWestOpen && (ways & Paths.West) == 0)
            LayPath(post, -1, 0);
        if (isNorthOpen && (ways & Paths.North) == 0)
            LayPath(post, 0, -1);
        if (isEastOpen)
            LayPath(post, 1, 0);
        if (isSouthOpen)
            LayPath(post, 0, 1);
        if (isWestOpen && isNorthOpen && IsUsed(column - 1, row - 1))
            LayPath(post, -1, -1);
        if (isWestOpen && isSouthOpen && IsUsed(column - 1, row + 1))
            LayPath(post, -1, 1);
        if (isEastOpen && isNorthOpen && IsUsed(column + 1, row - 1))
            LayPath(post, 1, -1);
        if (isEastOpen && isSouthOpen && IsUsed(column + 1, row + 1))
            LayPath(post, 1, 1);
    }

    private void LayPath(BlockPos post, int columns, int rows) => _layout.Add(
        CourtyardPiece.MakePath(post.Offset(columns * CellMiddle - 1, -1, rows * CellMiddle - 1)));

    private bool IsEdge(int column, int row) => _maze.IsOutside(column, row) || _maze.IsTaken(column, row);

    private bool IsUsed(int column, int row) => _maze.IsOutside(column, row) || _maze[column, row] != Paths.None;
}
