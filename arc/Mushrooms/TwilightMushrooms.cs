using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Mushrooms;

internal static class TwilightMushrooms
{
    private const int SmallLight = 3;
    private const int HugeLight = 5;
    private const float HugeHardness = 0.2f;
    private const float FungusCompost = 0.65f;
    private const float CapCompost = 0.85f;

    internal static Block Mushgloom { get; private set; }
    internal static Block PottedMushgloom { get; private set; }
    internal static Block HugeCap { get; private set; }
    internal static Block HugeStem { get; private set; }

    internal static void Register()
    {
        Mushgloom = BuildingBlocks.Add("mushgloom", new MushgloomBlock(), ArcBlockSettings.Of(Material.Plant)
            .BreakInstantly().Sounds(SoundType.Fungus).Luminance(SmallLight).TicksRandomly());
        PottedMushgloom = TwilightRegistry.AddBlock("potted_mushgloom", new PottedPlantBlock(Mushgloom),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
        HugeCap = AddHuge("huge_mushgloom", SoundType.Shroomlight);
        HugeStem = AddHuge("huge_mushgloom_stem", SoundType.Nylium);
        CompostingChanceRegistry compost = CompostingChanceRegistry.Instance;
        compost.Add(Mushgloom, FungusCompost);
        compost.Add(HugeStem, FungusCompost);
        compost.Add(HugeCap, CapCompost);
    }

    private static Block AddHuge(string name, SoundType sound)
    {
        return BuildingBlocks.Add(name, new HugeMushgloomBlock(), ArcBlockSettings.Of(Material.Wood)
            .Strength(HugeHardness).Sounds(sound).Luminance(HugeLight));
    }
}
