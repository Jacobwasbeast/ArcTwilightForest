using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConsolesForever.Core;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Levels.Generation.Structures;

namespace ArcTwilightForest.Terrain;

internal static class StructureStages
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Prepare")]
    internal static extern void Prepare(StructureSet set, int chunkX, int chunkZ, ChunkPrimer primer,
        List<BoundingBox> beards);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Place")]
    internal static extern void Place(StructureSet set, ChunkPos chunk, int? step);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Restore")]
    internal static extern void Restore(StructureSet set);
}
