using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Landmarks.Hills;

internal sealed class SpikeSet
{
    internal const float Wide = 4.5f;
    private const float Narrow = 3.5f;
    private const float RowShift = 0.8660254f;
    private const float LineShift = 0.5f;

    internal float Spacing { get; init; } = Narrow;
    internal Spike[] Hanging { get; init; } = { SpikeKinds.Stone };
    internal Spike[] Ores { get; init; }
    internal float OreChance { get; init; }
    internal float FloorChance { get; init; }

    internal Spike PickHanging(Random random) => Pick(random.NextFloat() < OreChance ? Ores : Hanging, random);

    internal IEnumerable<BlockPos> EachSpot(BoundingBox clip)
    {
        float rowWidth = RowShift * 2.0f * Spacing;
        for (int grid = 0; grid < 2; ++grid)
        {
            float shiftX = grid * RowShift * Spacing;
            float shiftZ = grid * LineShift * Spacing;
            int lastX = Mth.Floor((clip.X1 + 1 - shiftX) / rowWidth);
            int lastZ = Mth.Floor((clip.Z1 + 1 - shiftZ) / Spacing);
            for (int x = Mth.Floor((clip.X0 - shiftX) / rowWidth); x < lastX; ++x)
            for (int z = Mth.Floor((clip.Z0 - shiftZ) / Spacing); z < lastZ; ++z)
                yield return new BlockPos((int)(shiftX + x * rowWidth), 0, (int)(shiftZ + z * Spacing));
        }
    }

    private static Spike Pick(Spike[] spikes, Random random)
    {
        int total = 0;
        foreach (Spike spike in spikes)
            total += spike.Weight;
        int roll = random.NextInt(total);
        int index = 0;
        while (roll >= spikes[index].Weight)
            roll -= spikes[index++].Weight;
        return spikes[index];
    }
}
