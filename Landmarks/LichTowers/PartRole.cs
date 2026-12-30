using ArcTwilightForest.Landmarks.Shaping;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal readonly record struct PartRole(int Order, BeardKind Beard = BeardKind.None, int GroundDelta = 0,
    int SpawnList = PartRole.NoSpawns, bool IsBuried = false)
{
    internal const int NoSpawns = -1;
    internal const int YardSpawns = 0;
    internal const int IndoorSpawns = 1;
    internal const int EmptySpawns = 2;

    private const int AfterBase = 2;

    internal static PartRole Plain { get; } = new(0);
    internal static PartRole Indoors { get; } = new(0, SpawnList: IndoorSpawns);
    internal static PartRole Fitting { get; } = new(AfterBase);
}
