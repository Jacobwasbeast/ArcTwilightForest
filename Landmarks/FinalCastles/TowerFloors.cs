using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal readonly record struct TowerFloors(int Count, int Entry)
{
    internal const int Rise = 8;

    private const int Fewest = 2;
    private const int Spread = 3;
    private const int LowestDoor = 140;
    private const int HighestDoor = 218;

    internal int Height => Count * Rise + 1;
    internal int EntryHeight => Entry * Rise;

    internal static TowerFloors Roll(Random random, int doorY)
    {
        int count = Fewest + random.NextInt(Spread);
        int entry = random.NextInt(count);
        if (doorY - entry * Rise < LowestDoor)
            entry = 0;
        if (doorY + (count - entry) * Rise > HighestDoor)
            entry = count - 1;
        return new TowerFloors(count, entry);
    }
}
