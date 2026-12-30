using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardWalls
{
    private const string Wall = "courtyard_wall";
    private const string Pillar = "courtyard_wall_padding";
    private const string OuterCorner = "courtyard_wall_corner";
    private const string InnerCorner = "courtyard_wall_corner_inner";
    private const int Cells = CourtyardMaze.Cells;
    private const int CellSize = CourtyardGarden.CellSize;
    private const int WallStart = 3;
    private const int PillarStart = 2;
    private const int WallLength = 11;

    private readonly LandmarkLayout _layout;
    private readonly CourtyardMaze _maze;
    private readonly BlockPos _low;
    private readonly BlockPos _high;

    internal CourtyardWalls(LandmarkLayout layout, CourtyardMaze maze, BlockPos low, BlockPos high)
    {
        _layout = layout;
        _maze = maze;
        _low = low;
        _high = high;
    }

    internal void Lay()
    {
        for (int i = 0; i < CourtyardCorner.Count; ++i)
        {
            CourtyardCorner corner = _maze.GetCorner(i);
            LayNotchAlongX(corner);
            LayNotchAlongZ(corner);
            LayCorners(corner, Rotation.Values[i]);
        }

        CourtyardCorner topRight = _maze.GetCorner(CourtyardCorner.TopRight);
        CourtyardCorner bottomRight = _maze.GetCorner(CourtyardCorner.BottomRight);
        CourtyardCorner bottomLeft = _maze.GetCorner(CourtyardCorner.BottomLeft);
        CourtyardCorner topLeft = _maze.GetCorner(CourtyardCorner.TopLeft);
        LaySideAlongX(topLeft.Columns, Cells - topRight.Columns, _low.Z - 3);
        LaySideAlongX(bottomLeft.Columns, Cells - bottomRight.Columns, _high.Z + 1);
        LaySideAlongZ(topLeft.Rows, Cells - bottomLeft.Rows, _low.X - 1);
        LaySideAlongZ(topRight.Rows, Cells - bottomRight.Rows, _high.X + 3);
    }

    private void LaySideAlongX(int first, int end, int z)
    {
        for (int i = first; i <= end; ++i)
        {
            int x = _low.X + i * CellSize;
            if (i < end)
                Add(Wall, x + WallStart, z, Rotation.None);
            Add(Pillar, x + PillarStart, z, Rotation.None);
        }
    }

    private void LaySideAlongZ(int first, int end, int x)
    {
        for (int i = first; i <= end; ++i)
        {
            int z = _low.Z + i * CellSize;
            if (i < end)
                Add(Wall, x, z + WallStart, Rotation.Clockwise90);
            Add(Pillar, x, z + PillarStart, Rotation.Clockwise90);
        }
    }

    private void LayNotchAlongX(CourtyardCorner corner)
    {
        int z = corner.IsTop ? _low.Z + corner.Rows * CellSize - 3 : _high.Z - corner.Rows * CellSize + 1;
        Add(Pillar, corner.IsLeft ? _low.X + PillarStart : _high.X - PillarStart, z, Rotation.None);
        for (int i = 0; i < corner.Columns - 1; ++i)
        {
            int x = corner.IsLeft
                ? _low.X + i * CellSize + WallStart
                : _high.X - i * CellSize - WallLength - PillarStart;
            Add(Wall, x, z, Rotation.None);
            Add(Pillar, x + (corner.IsLeft ? WallLength : -1), z, Rotation.None);
        }
    }

    private void LayNotchAlongZ(CourtyardCorner corner)
    {
        int x = corner.IsLeft ? _low.X + corner.Columns * CellSize - 1 : _high.X - corner.Columns * CellSize + 3;
        Add(Pillar, x, corner.IsTop ? _low.Z + PillarStart : _high.Z - PillarStart, Rotation.Clockwise90);
        for (int i = 0; i < corner.Rows - 1; ++i)
        {
            int z = corner.IsTop
                ? _low.Z + i * CellSize + WallStart
                : _high.Z - i * CellSize - WallLength - PillarStart;
            Add(Wall, x, z, Rotation.Clockwise90);
            Add(Pillar, x, z + (corner.IsTop ? WallLength : -1), Rotation.Clockwise90);
        }
    }

    private void LayCorners(CourtyardCorner corner, Rotation rotation)
    {
        int x = _low.X + corner.FindColumn(corner.Columns, Cells) * CellSize;
        int z = _low.Z + corner.FindRow(corner.Rows, Cells) * CellSize;
        int edgeX = corner.IsLeft ? _low.X : _high.X - 1;
        int edgeZ = corner.IsTop ? _low.Z : _high.Z - 1;
        CornerOffsets offsets = CornerOffsets.Of(rotation);
        Add(OuterCorner, x + offsets.AlongX.X, edgeZ + offsets.AlongX.Z, rotation);
        Add(OuterCorner, edgeX + offsets.AlongZ.X, z + offsets.AlongZ.Z, rotation);
        Add(InnerCorner, x + offsets.Inner.X, z + offsets.Inner.Z, rotation);
    }

    private void Add(string name, int x, int z, Rotation rotation) =>
        _layout.Add(CourtyardPiece.MakeWall(name, new BlockPos(x, _low.Y, z), rotation));
}
