using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingRecipe
{
    internal const int CostOfParts = -1;

    private static readonly Tag<Item> s_banned = TagRegistry.Item(TwilightRegistry.Id("banned_uncrafting_ingredients"));

    private readonly ItemInstance[] _ingredients;

    internal UncraftingRecipe(ShapedRecipe recipe) : this(recipe.Width, recipe.Ingredients,
        recipe.GetResultItem().GetCount(), CostOfParts)
    {
    }

    internal UncraftingRecipe(int width, ItemInstance[] ingredients, int count, int cost)
    {
        Width = width;
        _ingredients = ingredients;
        Count = count;
        Cost = cost;
    }

    internal int Width { get; }
    internal int Size => _ingredients.Length;
    internal int Count { get; }
    internal int Cost { get; }

    internal bool HasChoices()
    {
        foreach (ItemInstance ingredient in _ingredients)
            if (CountChoices(ingredient) > 1)
                return true;
        return false;
    }

    internal ItemInstance GetPart(int index, int turn)
    {
        ItemInstance ingredient = _ingredients[index];
        int count = CountChoices(ingredient);
        if (count == 0)
            return ItemInstance.Empty;
        List<Item> choices = GetChoices(ingredient);
        if (choices == null)
            return new ItemInstance(ingredient.GetItem(), 1, Math.Max(ingredient.AuxValue, 0));
        int left = UncraftingMenu.Wrap(turn, count);
        foreach (Item choice in choices)
            if (!s_banned.Contains(choice) && left-- == 0)
                return new ItemInstance(choice, 1, 0);
        return ItemInstance.Empty;
    }

    private static List<Item> GetChoices(ItemInstance ingredient) =>
        ItemTags.IsTagAux(ingredient.AuxValue) ? DataTags.ItemTag(ItemTags.TagOf(ingredient.AuxValue)) : null;

    private static int CountChoices(ItemInstance ingredient)
    {
        if (ingredient == null || ingredient.IsEmpty())
            return 0;
        List<Item> choices = GetChoices(ingredient);
        if (choices == null)
            return s_banned.Contains(ingredient.GetItem()) ? 0 : 1;
        int count = 0;
        foreach (Item choice in choices)
            if (!s_banned.Contains(choice))
                ++count;
        return count;
    }
}
