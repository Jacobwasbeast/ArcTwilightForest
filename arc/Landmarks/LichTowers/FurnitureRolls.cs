using System;
using System.Globalization;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class FurnitureRolls
{
    private const char Between = '-';
    private const char Plus = '+';
    private const int Turns = 16;

    internal static int RollCount(string text, Random random)
    {
        int cut = text.IndexOf(Between);
        if (cut < 0)
            return int.Parse(text, CultureInfo.InvariantCulture);
        int least = int.Parse(text.AsSpan(0, cut), provider: CultureInfo.InvariantCulture);
        int most = int.Parse(text.AsSpan(cut + 1), provider: CultureInfo.InvariantCulture);
        return least + random.NextInt(most - least + 1);
    }

    internal static int RollTurn(string text, Random random)
    {
        int cut = text.IndexOf(Plus);
        if (cut < 0)
            return int.Parse(text, CultureInfo.InvariantCulture);
        int first = int.Parse(text.AsSpan(0, cut), provider: CultureInfo.InvariantCulture);
        int spread = int.Parse(text.AsSpan(cut + 1), provider: CultureInfo.InvariantCulture);
        return first + random.NextInt(spread + 1) & Turns - 1;
    }
}
