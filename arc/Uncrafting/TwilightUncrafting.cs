using Arc.Api.ObjectBuilder;
using Arc.Api.Resource;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcTwilightForest.Uncrafting;

internal static class TwilightUncrafting
{
    private const string Name = "uncrafting_table";
    private const float Hardness = 2.5f;

    internal static UncraftingTableBlock Table { get; private set; }
    internal static ScreenHandlerType<UncraftingMenu> MenuType { get; private set; }

    internal static void Register()
    {
        Table = BuildingBlocks.Add(Name, new UncraftingTableBlock(),
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Fire).Strength(Hardness).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Axes));
        MenuType = ScreenHandlerRegistry.RegisterSimple(TwilightRegistry.Id(Name),
            (_, inventory) => new UncraftingMenu(inventory, BlockPos.Zero));
        ResourceManagerHelper.Get(ResourceType.ServerData).RegisterReloadListener(new SpecialUncrafting());
    }
}
