using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Sounds;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Jars;

internal static class TwilightJars
{
    private const int FireflyLight = 15;
    private const float Hardness = 0.3f;
    private const float Resistance = 3.0f;

    internal static MasonJarBlock MasonJar { get; private set; }
    internal static JarBlock FireflyJar { get; private set; }
    internal static JarBlock CicadaJar { get; private set; }
    internal static Block FireflySpawner { get; private set; }
    internal static BlockEntityType<JarBlockEntity> JarType { get; private set; }
    internal static BlockEntityType<MasonJarBlockEntity> MasonJarType { get; private set; }

    internal static void Register()
    {
        JarLids.Register();
        MasonJar = new MasonJarBlock(TwilightWoods.TwilightOak.Log);
        BuildingBlocks.Add("mason_jar", MasonJar, new MasonJarItem(MasonJar), MakeSettings().TicksRandomly());
        FireflyJar = BuildingBlocks.Add("firefly_jar", new FireflyJarBlock(TwilightCritters.Firefly,
            TwilightWoods.TwilightOak.Log), MakeSettings().Luminance(FireflyLight));
        CicadaJar = BuildingBlocks.Add("cicada_jar", new CicadaJarBlock(TwilightCritters.Cicada,
            TwilightWoods.Canopy.Log), MakeSettings().TicksRandomly());
        FireflySpawner = BuildingBlocks.Add("firefly_particle_spawner", new FireflySpawnerBlock(),
            MakeSettings().Luminance(FireflyLight));
        JarType = TwilightRegistry.AddType("jar", () => new JarBlockEntity(), FireflyJar, CicadaJar);
        MasonJarType = TwilightRegistry.AddType("mason_jar", () => new MasonJarBlockEntity(), MasonJar);
    }

    private static ArcBlockSettings MakeSettings()
    {
        return ArcBlockSettings.Of(Material.Glass).Strength(Hardness, Resistance).Sounds(TwilightSounds.Jar)
            .NonOpaque();
    }
}
