using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Recipes;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Scepters;

internal sealed class ScepterRepairRecipe : SpecialCraftingRecipe
{
    private const string ScepterKey = "scepter";
    private const string DurabilityKey = "durability";
    private const string IngredientsKey = "repair_ingredients";

    private readonly Item _scepter;
    private readonly List<ScepterIngredient> _ingredients = new();

    private ScepterRepairRecipe(JsonValue json)
    {
        _scepter = Registry.Items.Get(new Identifier(json.Members[ScepterKey].Text));
        Durability = int.Parse(json.Members[DurabilityKey].Text, CultureInfo.InvariantCulture);
        foreach (JsonValue ingredient in json.Members[IngredientsKey].Items)
            _ingredients.Add(new ScepterIngredient(ingredient));
    }

    internal int Durability { get; }

    internal IReadOnlyList<ScepterIngredient> Ingredients => _ingredients;

    internal static Recipe Read(JsonValue json) => new ScepterRepairRecipe(json);

    internal bool IsFor(ItemInstance scepter) => scepter.GetItem() == _scepter;

    public override bool Matches(CraftingContainer craftingContainer, Level level)
    {
        ItemInstance scepter = FindScepter(craftingContainer);
        int rounds = CountRounds(craftingContainer);
        return !scepter.IsEmpty() && rounds > 0 && scepter.AuxValue > (rounds - 1) * Durability;
    }

    public override ItemInstance Assemble(CraftingContainer craftingContainer)
    {
        ItemInstance repaired = FindScepter(craftingContainer).Copy();
        repaired.AuxValue = System.Math.Max(0,
            repaired.AuxValue - CountRounds(craftingContainer) * Durability);
        return repaired;
    }

    private ItemInstance FindScepter(CraftingContainer grid)
    {
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            if (IsFor(grid.GetItem(i)))
                return grid.GetItem(i);
        return ItemInstance.Empty;
    }

    private int CountRounds(CraftingContainer grid)
    {
        int filled = 0;
        int scepters = 0;
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
        {
            ItemInstance stack = grid.GetItem(i);
            if (stack.IsEmpty())
                continue;
            ++filled;
            if (IsFor(stack))
                ++scepters;
        }

        int rounds = (filled - scepters) / _ingredients.Count;
        if (scepters != 1 || filled != rounds * _ingredients.Count + 1 || _ingredients.Count > 1 && rounds > 1)
            return 0;
        foreach (ScepterIngredient ingredient in _ingredients)
            if (Count(grid, ingredient) != rounds)
                return 0;
        return rounds;
    }

    private static int Count(CraftingContainer grid, ScepterIngredient ingredient)
    {
        int found = 0;
        for (uint i = 0; i < grid.GetContainerSize(); ++i)
            if (ingredient.Matches(grid.GetItem(i)))
                ++found;
        return found;
    }
}
