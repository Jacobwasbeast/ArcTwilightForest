using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Jars;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Critters;

internal static class TwilightCritters
{
    private const int FireflyLight = 15;
    private const int MoonwormLight = 14;

    internal static Block Firefly { get; private set; }
    internal static Block Cicada { get; private set; }
    internal static Block Moonworm { get; private set; }
    internal static BlockEntityType<FireflyBlockEntity> FireflyType { get; private set; }
    internal static BlockEntityType<CicadaBlockEntity> CicadaType { get; private set; }
    internal static BlockEntityType<MoonwormBlockEntity> MoonwormType { get; private set; }
    internal static ParticleType Spark { get; private set; }
    internal static ParticleType WanderingSpark { get; private set; }
    internal static ParticleType RoamingSpark { get; private set; }

    internal static void Register()
    {
        Spark = TwilightRegistry.AddParticle("firefly");
        WanderingSpark = TwilightRegistry.AddParticle("wandering_firefly");
        RoamingSpark = TwilightRegistry.AddParticle("particle_spawner_firefly");
        Firefly = Add("firefly", new CritterBlock(() => FireflyType.Instantiate(), () => TwilightJars.FireflyJar),
            FireflyLight);
        Cicada = Add("cicada", new CritterBlock(() => CicadaType.Instantiate(), () => TwilightJars.CicadaJar), 0);
        Moonworm = Add("moonworm", new CritterBlock(() => MoonwormType.Instantiate(), null), MoonwormLight);
        FireflyType = TwilightRegistry.AddType("firefly", () => new FireflyBlockEntity(), Firefly);
        CicadaType = TwilightRegistry.AddType("cicada", () => new CicadaBlockEntity(), Cicada);
        MoonwormType = TwilightRegistry.AddType("moonworm", () => new MoonwormBlockEntity(), Moonworm);
    }

    private static Block Add(string name, CritterBlock block, int light)
    {
        Item item = new ArcItemSettings().EquipmentSlot(stack => EquipmentSlot.Head).Apply(new BlockItem(block));
        HeadwearDispensing.Register(item);
        return BuildingBlocks.Add(name, block, item, ArcBlockSettings.Of(Material.Decoration).BreakInstantly()
            .Sounds(SoundType.Slime).Luminance(light));
    }
}
