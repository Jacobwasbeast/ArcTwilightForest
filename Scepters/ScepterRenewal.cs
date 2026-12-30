using System.Collections.Generic;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcTwilightForest.Scepters;

internal static class ScepterRenewal
{
    internal static void Recharge(Player player, ItemInstance scepter)
    {
        ItemInstance[] carried = player.Inventory.Items.Items;
        foreach (ItemInstance stack in carried)
        {
            if (stack.GetItem() != TwilightScepters.ExanimateEssence)
                continue;
            stack.Shrink(1);
            scepter.AuxValue = 0;
            return;
        }

        foreach (List<Recipe> category in Recipes.GetInstance().ByCategory)
        foreach (Recipe recipe in category)
        {
            if (recipe is not ScepterRepairRecipe repair || !repair.IsFor(scepter) || !Consume(repair, carried))
                continue;
            scepter.AuxValue = System.Math.Max(0, scepter.AuxValue - repair.Durability);
            return;
        }
    }

    private static bool Consume(ScepterRepairRecipe repair, ItemInstance[] carried)
    {
        foreach (ScepterIngredient ingredient in repair.Ingredients)
            if (Find(ingredient, carried) == null)
                return false;
        foreach (ScepterIngredient ingredient in repair.Ingredients)
            Find(ingredient, carried).Shrink(1);
        return true;
    }

    private static ItemInstance Find(ScepterIngredient ingredient, ItemInstance[] carried)
    {
        foreach (ItemInstance stack in carried)
            if (ingredient.Matches(stack))
                return stack;
        return null;
    }
}
