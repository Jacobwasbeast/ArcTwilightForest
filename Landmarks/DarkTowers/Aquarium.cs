using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class Aquarium
{
    internal static void Build(PieceCanvas canvas, int y)
    {
        BlockState water = GameBlocks.Water.DefaultBlockState;
        TowerFurniture.BuildFrame(canvas, 12, y, 3, 4, 4, 13, false);
        canvas.Fill(water, 13, y + 4, 4, 14, y + 4, 14);
        TowerFurniture.BuildFrame(canvas, 6, y, 12, 4, 4, 4, false);
        canvas.Fill(TowerBlocks.Encased, 6, y + 5, 12, 9, y + 5, 15);
        canvas.Fill(water, 7, y + 4, 13, 8, y + 5, 14);
    }
}
