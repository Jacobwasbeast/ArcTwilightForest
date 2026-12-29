using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Travellers;

internal sealed class VestGlovesRecipe : ShapelessRecipe
{
    private VestGlovesRecipe(ShapelessRecipe recipe) : base(recipe.ResultItem, recipe.Ingredients, recipe.Group) =>
        VestGloves.Join(ResultItem);

    public override bool Matches(CraftingContainer craftingContainer, Level level) =>
        base.Matches(craftingContainer, level) && !VestGloves.AreShown(FindVest(craftingContainer));

    public override ItemInstance Assemble(CraftingContainer craftingContainer)
    {
        if (craftingContainer == null)
            return ResultItem.Copy();
        ItemInstance vest = FindVest(craftingContainer).Copy();
        VestGloves.Join(vest);
        return vest;
    }

    internal static Recipe Read(JsonValue json) =>
        new VestGlovesRecipe(CraftingRecipeTypeRegistry.ReadShapeless(json));

    private static ItemInstance FindVest(CraftingContainer grid)
    {
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            if (grid.GetItem(i).GetItem() == TravellersGear.Vest)
                return grid.GetItem(i);
        return ItemInstance.Empty;
    }
}
