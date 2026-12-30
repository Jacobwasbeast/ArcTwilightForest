using Arc.Api.Entity;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Shelves;
using ConsolesForever.Items;

namespace ArcTwilightForest.Annihilation;

internal static class TwilightAnnihilation
{
    private const int Range = 80;
    private const int Updates = 1;

    internal static Item Cube { get; private set; }
    internal static EntityType<AnnihilationCube> CubeType { get; private set; }

    internal static void Register()
    {
        CubeType = TwilightProjectiles.Add<AnnihilationCube>("cube_of_annihilation",
            (type, level) => new AnnihilationCube(level), AnnihilationCube.Width, Range, Updates);
        ArcItemSettings settings = new ArcItemSettings().Fireproof();
        TwilightRegistry.AddItem("cube_talisman", settings.Apply(new CubeTalismanItem()), TwilightShelves.Items);
        Cube = TwilightRegistry.AddItem("cube_of_annihilation", settings.Apply(new AnnihilationCubeItem()),
            TwilightShelves.Equipment);
    }
}
