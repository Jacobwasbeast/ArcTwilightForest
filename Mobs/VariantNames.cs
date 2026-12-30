using System;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs;

internal sealed class VariantNames
{
    private const string Key = "variant";

    internal VariantNames(params string[] names)
    {
        Names = names;
    }

    internal string[] Names { get; }

    internal int Pick(ConsolesForever.Util.Math.Random random) => random.NextInt(Names.Length);

    internal void Save(CompoundTag tag, int variant) =>
        tag.PutString(Key, TwilightRegistry.Id(Names[variant]).ToString());

    internal int Load(CompoundTag tag)
    {
        string saved = tag.GetString(Key);
        return Math.Max(0, Array.FindIndex(Names, name => TwilightRegistry.Id(name).ToString() == saved));
    }
}
