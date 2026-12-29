using System.Collections.Generic;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Landmarks.Hills;

internal sealed class HillSize
{
    private const int ChunkWidth = 16;

    internal int Level { get; init; }
    internal int Height { get; init; }
    internal int Depth { get; init; }
    internal int Reach { get; init; }
    internal string Loot { get; init; }
    internal SpikeSet Spikes { get; init; }
    internal ulong[] SpawnerMobs { get; init; }
    internal List<MobSpawnerData> Monsters { get; init; }
    internal int Width => (Level * 2 + 1) * ChunkWidth;
    internal int Radius => Width / 2 - 6;
}
