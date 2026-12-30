using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;

namespace ArcTwilightForest.Food;

internal static class TwilightFood
{
    private const float WaferCompost = 0.65f;
    private const float PlainSaturation = 0.6f;
    private const float MeatSaturation = 1.18f;
    private const int BoostTicks = 600;
    private const int HydraTicks = 100;
    private const int FireproofTicks = 3600;
    private const int StrengthTicks = 2400;

    internal static Item HydraChop { get; private set; }
    internal static Item DeerCracker { get; private set; }

    internal static void Register()
    {
        AddBowl("berry_medley");
        AddBowl("moss_soup");
        AddMeat("raw_venison", 2, 0.3f);
        AddMeat("cooked_venison", 6, PlainSaturation);
        AddMeat("raw_meef", 2, 0.2f);
        AddMeat("cooked_meef", 7, PlainSaturation);
        AddJerky();
        Add("gelatinous_slime_drop", new MealItem(1, 0.2f, new MealEffect(MobEffects.MovementSpeed, BoostTicks)));
        Add("gelatinous_maze_slime_drop",
            new MealItem(2, 0.3f, new MealEffect(MobEffects.DamageResistance, BoostTicks)));
        CompostingChanceRegistry.Instance.Add(Add("maze_wafer", new MealItem(4, PlainSaturation)), WaferCompost);
        DeerCracker = Add("shika_senbei", new MealItem(4, 1.0f));
        AddFeasts();
    }

    private static void AddJerky()
    {
        AddMeat("beef_jerky", 6, MeatSaturation);
        AddMeat("chicken_jerky", 4, 1.075f);
        AddMeat("pork_jerky", 6, MeatSaturation);
        AddMeat("mutton_jerky", 4, 1.35f);
        AddMeat("rabbit_jerky", 4, 0.925f);
        AddMeat("meef_jerky", 6, MeatSaturation);
        AddMeat("venison_jerky", 6, MeatSaturation);
        AddMeat("monster_jerky", 4, 0.275f);
        AddMeat("cod_jerky", 4, 0.875f);
        AddMeat("salmon_jerky", 4, 1.35f);
        AddMeat("tropical_fish_jerky", 2, PlainSaturation);
        AddMeat("fugu_jerky", 2, PlainSaturation);
    }

    private static void AddFeasts()
    {
        var stroganoff = new MealItem(14, 1.2f, new MealEffect(MobEffects.FireResistance, FireproofTicks),
            new MealEffect(MobEffects.DamageBoost, StrengthTicks))
        {
            Dish = Items.Bowl, Rarity = Rarity.Uncommon, CanAlwaysEat = true, CountsAsMeat = true
        };
        Add("meef_stroganoff", new ArcItemSettings().MaxCount(1).Fireproof().Apply(stroganoff));
        HydraChop = new MealItem(18, 2.0f, new MealEffect(MobEffects.Regeneration, HydraTicks))
        {
            Rarity = Rarity.Uncommon, CountsAsMeat = true
        };
        Add("hydra_chop", new ArcItemSettings().Fireproof().Apply(HydraChop));
    }

    private static void AddBowl(string name) =>
        Add(name, new ArcItemSettings().MaxCount(1).Apply(new MealItem(5, PlainSaturation) { Dish = Items.Bowl }));

    private static void AddMeat(string name, int nutrition, float saturation) =>
        Add(name, new MealItem(nutrition, saturation) { CountsAsMeat = true });

    private static Item Add(string name, Item food) => TwilightRegistry.AddItem(name, food, TwilightShelves.Food);
}
