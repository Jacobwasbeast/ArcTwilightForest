using ConsolesForever.Blocks;

namespace ArcTwilightForest.Landmarks.Hills;

internal static class SpikeKinds
{
    private static readonly Spike s_iron = new(Blocks.IronOre, 0.7f, 8, 40);
    private static readonly Spike s_coal = new(Blocks.CoalOre, 0.8f, 12, 30);
    private static readonly Spike s_glowstone = new(Blocks.Glowstone, 0.5f, 8, 20);
    private static readonly Spike s_gold = new(Blocks.GoldOre, 0.6f, 6, 10);
    private static readonly Spike s_redstone = new(Blocks.RedstoneOre, 0.8f, 8, 20);

    internal static Spike Stone { get; } = new(Blocks.Stone, 0.25f, 11, 1);

    internal static SpikeSet SmallHill { get; } = MakeHill(s_iron, s_coal, s_glowstone);

    internal static SpikeSet MediumHill { get; } = MakeHill(s_iron, s_coal, s_glowstone, s_gold, s_redstone);

    internal static SpikeSet LargeHill { get; } = MakeHill(s_iron, s_coal, s_glowstone, s_gold, s_redstone,
        new Spike(Blocks.DiamondOre, 0.5f, 4, 8), new Spike(Blocks.LapisOre, 0.8f, 8, 12),
        new Spike(Blocks.EmeraldOre, 0.5f, 3, 8));

    internal static SpikeSet HydraLair { get; } = new()
    {
        Spacing = SpikeSet.Wide, Ores = new[] { s_iron, s_coal, s_glowstone, s_gold, s_redstone },
        OreChance = 1.0f, FloorChance = 0.0625f
    };

    internal static SpikeSet YetiLair { get; } = new()
    {
        Hanging = new[]
        {
            new Spike(Blocks.Ice, 0.6f, 10, 1), new Spike(Blocks.PackedIce, 0.5f, 9, 1),
            new Spike(Blocks.BlueIce, 1.0f, 8, 1)
        }
    };

    internal static SpikeSet TrollCaves { get; } = new() { Spacing = SpikeSet.Wide, FloorChance = 0.25f };

    private static SpikeSet MakeHill(params Spike[] ores) =>
        new() { Ores = ores, OreChance = 0.2f, FloorChance = 0.8f };
}
