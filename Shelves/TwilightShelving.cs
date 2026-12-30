using Arc.Api.BlockEntities;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Shelves;

internal static class TwilightShelving
{
    private const float Hardness = 2.5f;
    private const int Ignition = 30;
    private const int Burning = 20;
    private const string Name = "chiseled_canopy_bookshelf";

    internal static BlockEntityType<ChiseledShelfBlockEntity> Type { get; private set; }

    internal static ChiseledShelfBlock Shelf { get; private set; }

    internal static void Register()
    {
        Shelf = BuildingBlocks.Add(Name, new ChiseledShelfBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.ColorBrown).Strength(Hardness).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Axes));
        FlammableBlockRegistry.GetDefaultInstance().Add(Shelf, Ignition, Burning);
        Type = TwilightRegistry.AddType(Name, () => new ChiseledShelfBlockEntity(), Shelf);
    }
}
