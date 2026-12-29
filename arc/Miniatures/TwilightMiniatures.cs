using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Miniatures;

internal static class TwilightMiniatures
{
    private const float Hardness = 0.75f;

    internal static Block Portal { get; private set; }
    internal static Block NagaCourtyard { get; private set; }
    internal static Block LichTower { get; private set; }
    internal static Block Labyrinth { get; private set; }
    internal static Block DarkTower { get; private set; }

    internal static void Register()
    {
        Portal = Add("twilight_portal");
        NagaCourtyard = Add("naga_courtyard");
        LichTower = Add("lich_tower");
        Labyrinth = Add("minotaur_labyrinth");
        DarkTower = Add("dark_tower");
    }

    private static Block Add(string name)
    {
        return BuildingBlocks.Add(name + "_miniature_structure", new MiniatureBlock(),
            ArcBlockSettings.Of(Material.Stone).Strength(Hardness).Sounds(SoundType.Stone).NonOpaque()
                .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
    }
}
