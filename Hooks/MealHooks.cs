using Arc;
using Arc.Api.Achievements;
using ArcTwilightForest.Experiments;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Food;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntity))]
public static class MealHooks
{
    [Inject("CompleteUsingItem", At.Head)]
    public static void NoteMeal(LivingEntity self, ref CallbackInfo ci)
    {
        if (self is not Player player || player.Level.IsClientSide || player.UseItem.IsEmpty())
            return;
        Item meal = player.UseItem.GetItem();
        if (meal == TwilightFood.HydraChop && player.FoodData.GetFoodLevel() <= 0)
            GearFeats.HungryChop.Give(player);
        else if (meal == TwilightExperiments.Slice)
            ArcAchievements.Award(player, GearFeats.SlicesEaten);
        ItemClues.Eaten.Note(player, meal);
    }
}
