namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class Corridors
{
    private const int Width = 5;
    private const int Evenly = 2;
    private const int Deepest = 4;

    internal static void BuildGate(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Fence, 1, 1, 2, 4, 4, 3);
        canvas.Clear(2, 1, 2, 3, 3, 3);
    }

    internal static void BuildBars(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Decorative, 1, 4, 2, 4, 4, 3);
        canvas.Fill(LabyrinthBlocks.Cut, 1, 1, 2, 4, 3, 3);
        canvas.Fill(LabyrinthBlocks.Bars, 2, 1, 2, 3, 3, 3);
    }

    internal static void BuildRoots(PieceCanvas canvas)
    {
        for (int x = 1; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
            Overgrowth.HangRoots(canvas, x, z, x);
    }

    internal static void BuildMushrooms(PieceCanvas canvas)
    {
        for (int x = 1; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
        {
            Overgrowth.SpreadMycelium(canvas, x, z, Evenly);
            if (canvas.Random.NextInt(Evenly) > 0)
                canvas.Set(Overgrowth.PickMushroom(canvas.Random), x, 1, z);
        }

        bool isRed = canvas.Random.NextBoolean();
        Overgrowth.GrowAgainstWall(canvas, Overgrowth.GetCap(isRed), 1, 2, Deepest);
        Overgrowth.GrowAgainstWall(canvas, Overgrowth.GetCap(!isRed), 4, 3, Deepest);
    }
}
