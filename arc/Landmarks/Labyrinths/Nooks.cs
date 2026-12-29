using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class Nooks
{
    internal const int Unpeopled = int.MaxValue;

    private const int DeadEndKinds = 8;
    private const int CorridorKinds = 5;

    private static readonly Nook s_gate = new(DeadEnds.BuildGate);
    private static readonly Nook s_chest = new(DeadEnds.BuildChest, Unpeopled);
    private static readonly Nook s_tripwire = new(DeadEnds.BuildTripwireChest, Unpeopled);
    private static readonly Nook s_trappedChest = new(DeadEnds.BuildTrappedChest, Unpeopled);
    private static readonly Nook s_torches = new(DeadEnds.BuildTorches);
    private static readonly Nook s_fountain = new(DeadEnds.BuildFountain);
    private static readonly Nook s_lavaFountain = new(DeadEnds.BuildLavaFountain);
    private static readonly Nook s_lamps = new(DeadEnds.BuildLamps);
    private static readonly Nook s_roots = new(DeadEnds.BuildRoots);
    private static readonly Nook s_mushrooms = new(DeadEnds.BuildMushrooms);
    private static readonly Nook s_corridorGate = new(Corridors.BuildGate);
    private static readonly Nook s_corridorBars = new(Corridors.BuildBars);
    private static readonly Nook s_corridorRoots = new(Corridors.BuildRoots);
    private static readonly Nook s_corridorMushrooms = new(Corridors.BuildMushrooms);

    internal static Nook PickDeadEnd(Random random, bool isDeep) => random.NextInt(DeadEndKinds) switch
    {
        1 => s_chest,
        2 => random.NextBoolean() ? s_tripwire : s_trappedChest,
        3 => s_torches,
        4 => s_fountain,
        5 => s_lavaFountain,
        6 => s_lamps,
        7 => isDeep ? s_mushrooms : s_roots,
        _ => s_gate
    };

    internal static Nook PickCorridor(Random random, bool isDeep) => random.NextInt(CorridorKinds) switch
    {
        1 => s_corridorGate,
        2 => s_corridorBars,
        4 => isDeep ? s_corridorMushrooms : s_corridorRoots,
        _ => null
    };
}
