using Arc.Api.Achievements;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Feats;

internal static class GearFeats
{
    private const string Items = "item.twilightforest.";
    private const int Feast = 115;

    private static readonly string[] s_travellers =
    {
        "travellers_goggles", "travellers_vest", "travellers_wings", "travellers_belt", "travellers_gloves",
        "travellers_boots"
    };
    private static readonly string[] s_scepters =
    {
        "lifedrain_scepter", "twilight_scepter", "zombie_scepter", "fortification_scepter"
    };

    internal static FeatClue GearMade { get; private set; }
    internal static FeatClue GearImproved { get; private set; }
    internal static FeatClue TableUncrafted { get; private set; }
    internal static FeatClue DeadlyDoses { get; private set; }
    internal static FeatClue HungryChop { get; private set; }
    internal static FeatClue EndlessExperiment { get; private set; }
    internal static FeatClue SwordShattered { get; private set; }
    internal static Stat SlicesEaten { get; private set; }

    internal static void Register(FeatPage page)
    {
        page.AddSet("naga_armors", new FeatLook("naga_chestplate")
            { Experience = 25, Words = new[] { Items + "naga_chestplate", Items + "naga_leggings" } },
            ItemClues.Crafted, "naga_chestplate", "naga_leggings");
        page.AddSet("arctic_armor_dyed", new FeatLook("arctic_chestplate") { Text = "arctic_dyed", Experience = 25 },
            ItemClues.Dyed, "arctic_helmet", "arctic_chestplate", "arctic_leggings", "arctic_boots");
        Feat fiery = page.Add("fiery_set", new FeatLook("fiery_sword") { Experience = 75 });
        AddFound(fiery, "fiery_pickaxe", "fiery_sword");
        AddFound(fiery, "fiery_helmet", "fiery_chestplate", "fiery_leggings", "fiery_boots");
        AddFound(page.Add("mazebreaker", new FeatLook("mazebreaker_pickaxe")
            { Experience = 50, Words = new[] { Items + "mazebreaker_pickaxe" } }), "mazebreaker_pickaxe");
        AddTravellers(page);
        AddMeals(page);
        page.AddSet("lich_scepters", new FeatLook("zombie_scepter") { Experience = 100, IsHidden = true },
            ItemClues.Found, s_scepters);
        DeadlyDoses = page.Add("full_mettle_alchemist", new FeatLook("brittle_potion_flask")
            { Experience = 100, IsHidden = true }).AddClue("doses");
        SwordShattered = page.Add("break_glass_sword", new FeatLook("glass_sword")
            { Text = "glass_sword", Experience = 42, IsHidden = true }).AddClue("shattered");
        TableUncrafted = page.Add("uncraft_uncrafting_table", new FeatLook("uncrafting_table") { IsHidden = true })
            .AddClue("uncrafted");
    }

    private static void AddTravellers(FeatPage page)
    {
        GearMade = page.Add("craft_travellers_gear", new FeatLook("travellers_boots")).AddClue("made");
        GearImproved = page.Add("modify_travellers_gear", new FeatLook("travellers_boots")).AddClue("improved");
        foreach (string item in s_travellers)
            ItemClues.Crafted.Add(GearMade, item);
    }

    private static void AddMeals(FeatPage page)
    {
        HungryChop = page.Add("hydra_chop", new FeatLook("hydra_chop")
            { Words = new[] { "entity.twilightforest.hydra" } }).AddClue("eaten");
        ItemClues.Eaten.Add(page.Add("experiment_115", new FeatLook("experiment_115")).AddClue("eaten"),
            "experiment_115");
        EndlessExperiment = page.Add("experiment_115_self_replenishing", new FeatLook("experiment_115")
            { Text = "experiment_115_2", IsHidden = true }).AddClue("completed");
        SlicesEaten = ArcAchievements.RegisterStat(TwilightRegistry.Id("e115_slices_eaten"));
        page.Add("experiment_115_115", new FeatLook("experiment_115") { Text = "experiment_115_3", IsHidden = true })
            .Achievement.SetGoal(AchievementGoal.Count(Feast, SlicesEaten));
    }

    private static void AddFound(Feat feat, params string[] items) =>
        ItemClues.Found.AddAll(feat.AddChoices(items), items);
}
