using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerTreasure
{
    internal const string Loot = "darktower_cache";
    internal const string KeyLoot = "darktower_key";

    internal static void Build(PieceCanvas canvas, BlockState platform, int size, int y, string loot)
    {
        int middle = size / 2;
        TowerFurniture.BuildCage(canvas, middle - 1, y, middle - 1);
        canvas.Set(platform, middle, y + 1, middle);
        canvas.SetChest(loot, middle, y + 2, middle);
    }
}
