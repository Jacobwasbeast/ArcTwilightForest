using System.Collections.Generic;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Brewing;

internal sealed class PotionRecipe : ShapelessRecipe
{
    private readonly PotionLimit _potions;

    private PotionRecipe(ShapelessRecipe recipe, PotionLimit potions)
        : base(recipe.ResultItem, recipe.Ingredients, recipe.Group)
    {
        _potions = potions;
        potions.Fill(recipe.Ingredients);
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level) =>
        _potions.Allows(craftingContainer) && base.Matches(craftingContainer, level);

    internal static void Register() =>
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("potion_shapeless"), Read);

    private static Recipe Read(JsonValue json) =>
        new PotionRecipe(CraftingRecipeTypeRegistry.ReadShapeless(json), PotionLimit.Read(json));
}
