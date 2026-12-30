using Arc.Api.Registries;
using ConsolesForever.Items.Enchantments;

namespace ArcTwilightForest.Enchanting;

internal static class TwilightEnchantments
{
    internal static Enchantment Destruction { get; private set; }
    internal static Enchantment Renewal { get; private set; }

    internal static void Register()
    {
        Add("fire_react", new FireReactEnchantment());
        Add("chill_aura", new ChillAuraEnchantment());
        Destruction = Add("destruction", new DestructionEnchantment());
        Renewal = Add("renewal", new RenewalEnchantment());
    }

    private static Enchantment Add(string name, Enchantment enchantment) =>
        Registry.Register(Registry.Enchantments, TwilightForestMod.Id + ":" + name, enchantment);
}
