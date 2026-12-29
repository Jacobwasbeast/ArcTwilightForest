using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Recipes;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Gear;

internal static class EnchantedRecipe
{
    private const string EnchantmentsKey = "enchantments";

    internal static void Register()
    {
        CraftingRecipeTypeRegistry.Register(new Identifier(TwilightForestMod.Id, "enchanted_shaped"), ReadShaped);
        CraftingRecipeTypeRegistry.Register(new Identifier(TwilightForestMod.Id, "enchanted_shapeless"),
            ReadShapeless);
    }

    private static Recipe ReadShaped(JsonValue json)
    {
        ShapedRecipe recipe = CraftingRecipeTypeRegistry.ReadShaped(json);
        Enchant(recipe.Result, json);
        return recipe;
    }

    private static Recipe ReadShapeless(JsonValue json)
    {
        ShapelessRecipe recipe = CraftingRecipeTypeRegistry.ReadShapeless(json);
        Enchant(recipe.GetResultItem(), json);
        return recipe;
    }

    private static void Enchant(ItemInstance result, JsonValue json)
    {
        foreach (KeyValuePair<string, JsonValue> entry in json.Members[EnchantmentsKey].Members)
        {
            Enchantment enchantment = Enchantment.ByName(entry.Key) ??
                                      throw new FormatException("Unknown enchantment " + entry.Key);
            result.Enchant(enchantment, int.Parse(entry.Value.Text, CultureInfo.InvariantCulture));
        }
    }
}
