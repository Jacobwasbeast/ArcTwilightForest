using Arc.Api.Event.Player;
using Arc.Api.Recipes;
using ArcTwilightForest.Materials;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;

namespace ArcTwilightForest.Cloth;

internal static class TwilightCloth
{
    internal static void Register()
    {
        Item cloth = TwilightRegistry.AddItem("emperors_cloth", new UncommonItem(), TwilightShelves.Equipment);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("emperors_cloth_recipe"),
            json => new ShroudRecipe(cloth));
        SmithingRecipes.RegisterSerializer(TwilightForestMod.Id + ":no_template_smithing",
            json => new ShroudSmithing(cloth));
        UseBlockCallback.Event.Register(ShroudWashing.Wash);
    }
}
