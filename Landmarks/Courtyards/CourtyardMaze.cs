using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardMaze
{
    internal const int Cells = 7;
    internal const int Center = 3;

    private static readonly Paths[] s_ways = { Paths.East, Paths.South, Paths.West, Paths.North };

    private readonly Paths[,] _cells = new Paths[Cells, Cells];
    private readonly CourtyardCorner[] _corners = new CourtyardCorner[CourtyardCorner.Count];

    internal CourtyardMaze(Random random)
    {
        Paths[,] turns = Scatter(random);
        for (int row = 0; row < Cells; ++row)
        {
            for (int column = 0; column < Cells; ++column)
            {
                if (column != Center || row != Center)
                    Join(turns, column, row);
            }
        }

        foreach (Paths way in s_ways)
        {
            (int column, int row) = Step(Center, Center, way);
            _cells[column, row] &= ~Reverse(way);
        }

        _cells[Center, Center] = Paths.Taken;
        LinkEmptyCells();
        for (int i = 0; i < _corners.Length; ++i)
        {
            _corners[i] = CourtyardCorner.Roll(i, random);
            Clip(_corners[i]);
        }
    }

    internal Paths this[int column, int row] => _cells[column, row];

    internal CourtyardCorner GetCorner(int index) => _corners[index];

    internal bool IsOutside(int column, int row) => column < 0 || row < 0 || column >= Cells || row >= Cells;

    internal bool IsTaken(int column, int row) => (_cells[column, row] & Paths.Taken) != 0;

    private static Paths Reverse(Paths way) => way switch
    {
        Paths.East => Paths.West,
        Paths.West => Paths.East,
        Paths.South => Paths.North,
        _ => Paths.South
    };

    private static (int Column, int Row) Step(int column, int row, Paths way) => way switch
    {
        Paths.East => (column + 1, row),
        Paths.West => (column - 1, row),
        Paths.South => (column, row + 1),
        _ => (column, row - 1)
    };

    private Paths[,] Scatter(Random random)
    {
        var turns = new Paths[Cells, Cells];
        for (int column = 0; column < Cells; ++column)
        {
            for (int row = 0; row < Cells; ++row)
                _cells[column, row] = turns[column, row] = s_ways[random.NextInt(s_ways.Length)];
        }

        return turns;
    }

    private void Join(Paths[,] turns, int column, int row)
    {
        Paths way = turns[column, row];
        (int nextColumn, int nextRow) = Step(column, row, way);
        if (IsOutside(nextColumn, nextRow))
            return;
        if ((_cells[nextColumn, nextRow] & way) == 0)
        {
            _cells[nextColumn, nextRow] |= Reverse(way);
            return;
        }

        _cells[column, row] &= ~way;
        _cells[nextColumn, nextRow] &= ~Reverse(turns[nextColumn, nextRow]);
    }

    private void LinkEmptyCells()
    {
        for (int column = 1; column < Cells; ++column)
        {
            for (int row = 1; row < Cells; ++row)
            {
                if (_cells[column, row] != Paths.None)
                    continue;
                Link(column, row, Paths.West);
                Link(column, row, Paths.North);
            }
        }
    }

    private void Link(int column, int row, Paths way)
    {
        (int nextColumn, int nextRow) = Step(column, row, way);
        if (_cells[nextColumn, nextRow] != Paths.None)
            return;
        _cells[column, row] |= way;
        _cells[nextColumn, nextRow] |= Reverse(way);
    }

    private void Clip(CourtyardCorner corner)
    {
        for (int row = 0; row < corner.Rows; ++row)
        {
            for (int column = 0; column < corner.Columns; ++column)
                _cells[corner.FindColumn(column, Cells - 1), corner.FindRow(row, Cells - 1)] |= Paths.Taken;
        }
    }
}
