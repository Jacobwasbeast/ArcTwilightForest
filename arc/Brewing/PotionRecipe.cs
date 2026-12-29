using System;
using System.Collections.Generic;
using Arc.Api.Recipes;
using ConsolesForever.Items;
using ConsolesForever.Items.Brewing;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Brewing;

internal sealed class PotionRecipe : ShapelessRecipe
{
    private readonly Potion _potion;

    private PotionRecipe(ItemInstance result, List<ItemInstance> ingredients, GroupType group, Potion potion)
        : base(result, ingredients, group)
    {
        _potion = potion;
        foreach (ItemInstance ingredient in ingredients)
            if (ingredient.GetItem() == Items.Potion)
                PotionUtils.SetPotion(ingredient, potion);
    }

    public override bool Matches(CraftingContainer craftingContainer, Level level)
    {
        for (uint i = 0; i < craftingContainer.GetContainerSize(); ++i)
        {
            ItemInstance stack = craftingContainer.GetItem(i);
            if (stack.GetItem() == Items.Potion && PotionUtils.GetPotion(stack) != _potion)
                return false;
        }

        return base.Matches(craftingContainer, level);
    }

    internal static void Register() =>
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("potion_shapeless"), Read);

    private static Recipe Read(JsonValue json)
    {
        string name = json.Members["potion"].Text;
        Potion potion = Potion.ByName(name) ?? throw new FormatException("Unknown potion " + name);
        ShapelessRecipe recipe = CraftingRecipeTypeRegistry.ReadShapeless(json);
        return new PotionRecipe(recipe.GetResultItem(), recipe.Ingredients, recipe.Group, potion);
    }
}
