using Arc.Api.Recipes;
using ArcTwilightForest.Brewing;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Travellers;

internal sealed class ShapedUpgradeRecipe : ShapedRecipe
{
    private readonly Upgrade _upgrade;
    private readonly PotionLimit _potions;

    private ShapedUpgradeRecipe(ShapedRecipe recipe, Upgrade upgrade, PotionLimit potions)
        : base(recipe.Width, recipe.Height, recipe.Ingredients, recipe.Result, (int)recipe.Group)
    {
        _upgrade = upgrade;
        _potions = potions;
        potions.Fill(recipe.Ingredients);
        upgrade.Fit(Result);
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level) =>
        GearGrid.CanFit(craftingContainer, _upgrade) && _potions.Allows(craftingContainer) &&
        base.Matches(craftingContainer, level);

    public override ItemInstance Assemble(CraftingContainer craftingContainer) =>
        craftingContainer == null ? Result.Copy() : GearGrid.Assemble(craftingContainer, _upgrade);

    internal static Recipe Read(JsonValue json) =>
        new ShapedUpgradeRecipe(CraftingRecipeTypeRegistry.ReadShaped(json),
            Upgrades.Find(json.Members["upgrade"].Text), PotionLimit.Read(json));
}
