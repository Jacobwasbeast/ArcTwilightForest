using System;
using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Loot;

namespace ArcTwilightForest.Gear;

internal static class FierySmelting
{
    internal static void Apply(BlockState state, LootTableContext context, List<ItemInstance> drops)
    {
        if (context.Tool == null || context.Tool.GetItem() is not FieryPickaxeItem)
            return;
        FurnaceRecipes recipes = FurnaceRecipes.GetInstance(FurnaceRecipesType.Smelting);
        float experience = 0.0f;
        for (int i = 0; i < drops.Count; ++i)
        {
            ItemInstance result = recipes.GetResult(drops[i]);
            if (result == null || result.IsEmpty())
                continue;
            experience += recipes.GetRecipeValue(result);
            ItemInstance smelted = result.Copy();
            smelted.SetCount(result.GetCount() * drops[i].GetCount());
            drops[i] = smelted;
        }

        int points = (int)MathF.Round(experience);
        if (points > 0 && context.BlockPosition is { } pos)
            state.GetBlock().PopExperience(context.Level, pos, points);
    }
}
