using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerRooms
{
    private const int HeatLevel = 96;

    internal static void Furnish(PieceCanvas canvas, Random random, int y, int altitude, bool isFirst, bool isLast)
    {
        bool isHot = altitude > HeatLevel;
        if (isLast)
            FurnishLast(canvas, random, y);
        else if (isFirst)
            FurnishFirst(canvas, random, y, isHot);
        else
            FurnishMiddle(canvas, random, y, isHot);
    }

    private static void FurnishLast(PieceCanvas canvas, Random random, int y)
    {
        switch (random.NextInt(3))
        {
            case 1:
                Gardens.BuildGreenhouse(canvas, random, y);
                break;
            case 2:
                Gardens.BuildWartFarm(canvas, random, y, 4);
                break;
            default:
                Aquarium.Build(canvas, y);
                break;
        }
    }

    private static void FurnishFirst(PieceCanvas canvas, Random random, int y, bool isHot)
    {
        switch (random.NextInt(4))
        {
            case 0:
                Aquarium.Build(canvas, y);
                break;
            case 1:
                Gardens.BuildGreenhouse(canvas, random, y);
                break;
            case 2 when isHot:
                Gardens.BuildWartFarm(canvas, random, y, 9);
                break;
            default:
                Forge.Build(canvas, random, y);
                break;
        }
    }

    private static void FurnishMiddle(PieceCanvas canvas, Random random, int y, bool isHot)
    {
        switch (random.NextInt(8))
        {
            case 2:
                AntibuilderRoom.Build(canvas, random, y);
                break;
            case 3:
                Aquarium.Build(canvas, y);
                break;
            case 4:
                Gardens.BuildGreenhouse(canvas, random, y);
                break;
            case 5 when isHot:
                Gardens.BuildWartFarm(canvas, random, y, 9);
                break;
            case 5:
            case 6:
                Lounge.Build(canvas, random, y);
                break;
            case 7:
                Forge.Build(canvas, random, y);
                break;
            default:
                DoorMaze.Build(canvas, random, y);
                break;
        }
    }
}
