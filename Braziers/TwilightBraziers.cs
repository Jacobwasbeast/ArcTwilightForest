using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Braziers;

internal static class TwilightBraziers
{
    internal static Block Brazier { get; private set; }
    internal static BlockEntityType<BrazierEntity> Type { get; private set; }

    internal static void Register()
    {
        Brazier = BuildingBlocks.Add("brazier", new BrazierBlock(),
            ArcBlockSettings.Of(Material.Wood).BreakInstantly().Sounds(SoundType.Wood).NonOpaque());
        Type = TwilightRegistry.AddType("brazier", () => new BrazierEntity(), Brazier);
    }
}
