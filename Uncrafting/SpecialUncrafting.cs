using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Resource;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Uncrafting;

internal sealed class SpecialUncrafting : ISimpleSynchronousResourceReloadListener
{
    private const string Folder = "uncrafting";
    private const string Extension = ".json";

    private static readonly List<(Item Input, UncraftingRecipe Recipe)> s_all = new();

    public Identifier GetArcId() => TwilightRegistry.Id(Folder);

    public void Apply(IResourceManager manager)
    {
        s_all.Clear();
        foreach (Identifier file in manager.FindResources(Folder,
                     name => name.EndsWith(Extension, StringComparison.Ordinal)))
        {
            JsonValue json = TwilightData.Read(manager, file);
            s_all.Add((JavaRecipes.ItemNamed(json.Members["input"].Text), Read(json)));
        }
    }

    internal static void Find(ItemInstance input, List<UncraftingRecipe> found)
    {
        foreach ((Item item, UncraftingRecipe recipe) in s_all)
            if (input.GetItem() == item && input.GetCount() >= recipe.Count)
                found.Add(recipe);
    }

    private static UncraftingRecipe Read(JsonValue json)
    {
        List<JsonValue> pattern = json.Members["pattern"].Items;
        int width = 0;
        foreach (JsonValue row in pattern)
            width = Math.Max(width, row.Text.Length);
        var ingredients = new ItemInstance[width * pattern.Count];
        for (int index = 0; index < ingredients.Length; ++index)
        {
            string row = pattern[index / width].Text;
            int column = index % width;
            ingredients[index] = column < row.Length && row[column] != ' '
                ? JavaRecipes.Ingredient(json.Members["key"].Members[row[column].ToString()])
                : ItemInstance.Empty;
        }

        return new UncraftingRecipe(width, ingredients, ReadInt(json, "count"), ReadInt(json, "cost"));
    }

    private static int ReadInt(JsonValue json, string name) =>
        int.Parse(json.Members[name].Text, CultureInfo.InvariantCulture);
}
