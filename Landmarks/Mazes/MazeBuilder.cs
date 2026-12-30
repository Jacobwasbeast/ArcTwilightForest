using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Landmarks.Mazes;

internal sealed class MazeBuilder
{
    private const int TorchHeight = 1;

    private readonly PieceCanvas _canvas;
    private readonly MazeGrid _grid;
    private readonly MazeLook _look;
    private readonly int _left;
    private readonly int _floor;
    private readonly int _front;

    internal MazeBuilder(PieceCanvas canvas, MazeGrid grid, MazeLook look, int left, int floor, int front)
    {
        _canvas = canvas;
        _grid = grid;
        _look = look;
        _left = left;
        _floor = floor;
        _front = front;
    }

    internal void Build()
    {
        for (int column = 0; column < _grid.Width; ++column)
        for (int row = 0; row < _grid.Width; ++row)
        {
            int spot = _grid.Get(column, row);
            if (spot == MazeGrid.Wall)
                BuildSpot(column, row, null);
            else if (spot == MazeGrid.Door && _look.Door != null)
                BuildSpot(column, row, _look.Door);
        }
    }

    private void BuildSpot(int column, int row, BlockState door)
    {
        int x = _left + column / 2 * (_look.CorridorWidth + 1);
        int z = _front + row / 2 * (_look.CorridorWidth + 1);
        bool isPost = (column & 1) == 0 && (row & 1) == 0;
        if (isPost)
            BuildPost(column, row, x, z);
        else if ((column & 1) == 0)
            for (int step = 1; step <= _look.CorridorWidth; ++step)
                BuildColumn(x, z + step, door);
        else if ((row & 1) == 0)
            for (int step = 1; step <= _look.CorridorWidth; ++step)
                BuildColumn(x + step, z, door);
    }

    private void BuildPost(int column, int row, int x, int z)
    {
        if (!_canvas.Contains(x, _floor, z) || _look.Post?.Place(_canvas, _grid, column, row, x, _floor, z) == true)
            return;
        bool isCorner = !_grid.IsOnEdge(column, row) && IsCorner(column, row);
        BuildColumn(x, z, isCorner ? _look.Pillar : null);
        if (isCorner && _look.Torch != null && _canvas.Random.NextFloat() <= _look.TorchChance)
            _canvas.Set(_look.Torch, x, _floor + TorchHeight, z);
    }

    private void BuildColumn(int x, int z, BlockState filling)
    {
        if (!_canvas.Contains(x, _floor, z))
            return;
        for (int y = 1; y <= _look.RootDepth; ++y)
            _canvas.Set(_look.Root, x, _floor - y, z);
        for (int y = 0; y < _look.Tall; ++y)
            _canvas.Set(filling ?? _look.Wall(_canvas.Random), x, _floor + y, z);
        for (int y = 0; y < _look.HeadHeight; ++y)
            _canvas.Set(_look.Head, x, _floor + _look.Tall + y, z);
    }

    private bool IsCorner(int column, int row) =>
        (IsOpen(column + 1, row) || IsOpen(column - 1, row)) && (IsOpen(column, row + 1) || IsOpen(column, row - 1));

    private bool IsOpen(int column, int row) => _grid.Get(column, row) != MazeGrid.Wall;
}
