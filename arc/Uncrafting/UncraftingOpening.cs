using Arc.Api.ScreenHandler;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingOpening : INamedScreenHandlerFactory
{
    private const string Title = "container.twilightforest.uncrafting_table";

    private readonly BlockPos _pos;

    internal UncraftingOpening(BlockPos pos) => _pos = pos;

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player) =>
        new UncraftingMenu(inventory, _pos);

    public string GetDisplayName() => L10N.GetString(Title);
}
