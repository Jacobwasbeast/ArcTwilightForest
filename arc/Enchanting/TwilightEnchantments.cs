using Arc.Api.Registries;
using ConsolesForever.Items.Enchantments;

namespace ArcTwilightForest.Enchanting;

internal static class TwilightEnchantments
{
    internal static void Register()
    {
        Add("fire_react", new FireReactEnchantment());
        Add("chill_aura", new ChillAuraEnchantment());
    }

    private static void Add(string name, Enchantment enchantment) =>
        Registry.Register(Registry.Enchantments, TwilightForestMod.Id + ":" + name, enchantment);
}
