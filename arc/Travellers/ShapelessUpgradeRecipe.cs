using Arc.Api.Recipes;
using ArcTwilightForest.Brewing;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Travellers;

internal sealed class ShapelessUpgradeRecipe : ShapelessRecipe
{
    private readonly Upgrade _upgrade;
    private readonly PotionLimit _potions;

    private ShapelessUpgradeRecipe(ShapelessRecipe recipe, Upgrade upgrade, PotionLimit potions)
        : base(recipe.ResultItem, recipe.Ingredients, recipe.Group)
    {
        _upgrade = upgrade;
        _potions = potions;
        potions.Fill(recipe.Ingredients);
        upgrade.Fit(ResultItem);
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level) =>
        GearGrid.CanFit(craftingContainer, _upgrade) && _potions.Allows(craftingContainer) &&
        base.Matches(craftingContainer, level);

    public override ItemInstance Assemble(CraftingContainer craftingContainer) =>
        craftingContainer == null ? ResultItem.Copy() : GearGrid.Assemble(craftingContainer, _upgrade);

    internal static Recipe Read(JsonValue json) =>
        new ShapelessUpgradeRecipe(CraftingRecipeTypeRegistry.ReadShapeless(json),
            Upgrades.Find(json.Members["upgrade"].Text), PotionLimit.Read(json));
}
