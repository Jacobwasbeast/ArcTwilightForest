namespace ArcTwilightForest.Landmarks.Mazes;

internal interface IMazePost
{
    bool Place(PieceCanvas canvas, MazeGrid grid, int column, int row, int x, int y, int z);
}
