using ArcTwilightForest.Landmarks.Mazes;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Woods;
using ConsolesForever.Levels.Generation.Features;

namespace ArcTwilightForest.Landmarks.HedgeMazes;

internal sealed class HedgePost : IMazePost
{
    private const int TreeRarity = 50;

    private readonly Feature _tree = TreeRecipes.MakeCanopy(
        TreePalette.Of(TwilightWoods.Canopy, TwilightTrees.CanopyLeaves), false);

    public bool Place(PieceCanvas canvas, MazeGrid grid, int column, int row, int x, int y, int z) =>
        HasTree(canvas, grid, column, row) && _tree.Place(canvas.Level, canvas.Random, canvas.Find(x, y, z));

    private static bool HasTree(PieceCanvas canvas, MazeGrid grid, int column, int row)
    {
        bool besideExit = IsOutside(grid, column) && (IsOpen(grid, column, row + 1) || IsOpen(grid, column, row - 1)) ||
                          IsOutside(grid, row) && (IsOpen(grid, column + 1, row) || IsOpen(grid, column - 1, row));
        return besideExit || canvas.Random.NextInt(TreeRarity) == 0;
    }

    private static bool IsOutside(MazeGrid grid, int line) => line == 0 || line == grid.Width - 1;

    private static bool IsOpen(MazeGrid grid, int column, int row) => grid.Get(column, row) != MazeGrid.Wall;
}
