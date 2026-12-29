using ArcTwilightForest.Giants;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Thorns;
using ArcTwilightForest.Trees;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Rendering;

internal static class LeafTints
{
    private const int CanopyShade = 0x469A66;
    private const int MangroveShade = 0xC0E694;
    private const int WaterPad = 0x208030;
    private const int HeldPad = 0x71C35C;
    private const int EvenChannels = 0xFEFEFE;
    private const int Opaque = 0xFFFFFF;
    private const double HalfClimate = 0.5;
    private const double FullClimate = 1.0;

    internal static void Register()
    {
        BlockTints.Register(GetFoliage, GetPlainFoliage, TwilightTrees.OakLeaves, TwilightTrees.DarkLeaves,
            TwilightTrees.HardenedDarkLeaves, TwilightPlants.FallenLeaves, TwilightGiants.Leaves);
        BlockTints.Register(GetGrass, () => (int)GrassColor.Get(HalfClimate, FullClimate) & Opaque,
            TwilightPlants.Fiddlehead, TwilightPlants.PottedFiddlehead);
        BlockTints.Register((view, pos) => Blend(GetFoliage(view, pos), CanopyShade),
            () => (int)FoliageColor.GetEvergreenColor() & Opaque, TwilightTrees.CanopyLeaves);
        BlockTints.Register((view, pos) => Blend(GetFoliage(view, pos), MangroveShade),
            () => (int)FoliageColor.GetBirchColor() & Opaque, TwilightTrees.MangroveLeaves);
        BlockTints.Register((view, pos) => (int)FoliageColor.GetEvergreenColor() & Opaque,
            () => (int)FoliageColor.GetEvergreenColor() & Opaque, TwilightTrees.BeanstalkLeaves,
            TwilightThorns.Leaves);
        BlockTints.Register((view, pos) => WaterPad, () => HeldPad, TwilightPlants.HugeLilyPad);
        BlockTints.Register((view, pos) => GetRainbow(pos), GetPlainFoliage, TwilightTrees.RainbowOakLeaves);
        Register(new FadingTint(new BlockPos(16, 16, 16), 0x6A9C17, 0xFB6C1B), TwilightTrees.TimeLeaves);
        Register(new FadingTint(new BlockPos(27, 63, 39), 0x6CCCEA, 0x606B79), TwilightTrees.TransformationLeaves);
        Register(new FadingTint(new BlockPos(31, 33, 32), 0xFCF144, 0xEDAC09), TwilightTrees.MiningLeaves);
        Register(new FadingTint(new BlockPos(63, 63, 63), 0x364C03, 0xA8C72B), TwilightTrees.SortingLeaves);
    }

    private static void Register(FadingTint tint, TwilightLeafBlock leaves)
    {
        BlockTints.Register((view, pos) => tint.At(pos), () => tint.First, leaves);
    }

    private static int GetFoliage(LevelSource view, BlockPos pos)
    {
        return (int)BiomeColors.GetAverageFoliageColor(view, pos) & Opaque;
    }

    private static int GetGrass(LevelSource view, BlockPos pos)
    {
        return (int)BiomeColors.GetAverageGrassColor(view, pos) & Opaque;
    }

    private static int GetPlainFoliage() => (int)FoliageColor.GetDefaultColor() & Opaque;

    private static int Blend(int color, int shade) => ((color & EvenChannels) + shade) / 2;

    private static int GetRainbow(BlockPos pos)
    {
        int red = FadingTint.Fold(pos.X * 32 + pos.Y * 16);
        int green = FadingTint.Fold(pos.Y * 32 + pos.Z * 16) ^ byte.MaxValue;
        int blue = FadingTint.Fold(pos.X * 16 + pos.Z * 32);
        return red << 16 | green << 8 | blue;
    }
}
