using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Spawners;

internal static class TwilightSpawners
{
    private const float Hardness = 5.0f;

    internal static Block Sinister { get; private set; }
    internal static BlockEntityType<SinisterSpawnerEntity> SinisterType { get; private set; }

    internal static void Register()
    {
        SpawnerSparks.Register();
        Sinister = BuildingBlocks.Add("sinister_spawner", new SinisterSpawnerBlock(),
            ArcBlockSettings.Of(Material.Stone).Strength(Hardness).Sounds(SoundType.Metal).NonOpaque()
                .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false));
        SinisterType = TwilightRegistry.AddType("sinister_spawner", () => new SinisterSpawnerEntity(), Sinister);
    }
}
