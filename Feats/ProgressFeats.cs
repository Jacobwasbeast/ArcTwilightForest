using ArcTwilightForest.Mobs.Bosses;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Giants;
using ArcTwilightForest.Terrain;

namespace ArcTwilightForest.Feats;

internal static class ProgressFeats
{
    private const string Entity = "entity.twilightforest.";
    private const string Items = "item.twilightforest.";

    private static Feat s_urGhast;

    internal static Feat Naga { get; private set; }
    internal static Feat Lich { get; private set; }
    internal static Feat Labyrinth { get; private set; }
    internal static Feat Hydra { get; private set; }
    internal static Feat Pedestal { get; private set; }
    internal static Feat Knights { get; private set; }
    internal static Feat Yeti { get; private set; }
    internal static Feat Glacier { get; private set; }
    internal static Feat Merge { get; private set; }
    internal static Feat Troll { get; private set; }

    internal static FeatClue ForestEntered { get; private set; }
    internal static FeatClue PortalLit { get; private set; }
    internal static FeatClue TrophyPlaced { get; private set; }
    internal static FeatClue KnightsSettled { get; private set; }
    internal static FeatClue TrapSprung { get; private set; }
    internal static FeatClue BeansPlanted { get; private set; }
    internal static FeatClue PlateauReached { get; private set; }

    internal static void Register(FeatPage page)
    {
        AddArrival(page);
        AddFirstBosses(page);
        AddDarkForest(page);
        Yeti = AddBoss(page, TwilightBosses.AlphaYeti, new FeatLook("alpha_yeti_fur")
            { Words = new[] { Entity + "alpha_yeti" } }, "yeti", new[] { "alpha_yeti_trophy", "alpha_yeti_fur" }, Lich);
        Glacier = AddBoss(page, TwilightBosses.SnowQueen, new FeatLook("snow_queen_trophy")
            { Words = new[] { Entity + "snow_queen" } }, "glacier", new[] { "snow_queen_trophy" }, Yeti);
        Merge = page.Add("progress_merge", new FeatLook("uberous_soil")
        {
            Words = new[] { Entity + "hydra", Entity + "ur_ghast", Entity + "snow_queen" }
        }, Hydra, s_urGhast, Glacier);
        AddHighlands(page);
    }

    private static void AddArrival(FeatPage page)
    {
        Feat root = page.Add("root", new FeatLook("twilight_portal_miniature_structure"));
        FeatClue[] ways = root.AddChoices("in_forest", "portal");
        ForestEntered = ways[0];
        PortalLit = ways[1];
    }

    private static void AddFirstBosses(FeatPage page)
    {
        Naga = AddBoss(page, TwilightBosses.Naga, new FeatLook("naga_courtyard_miniature_structure")
        {
            Text = "kill_naga",
            Words = new[] { Entity + "naga", Items + "naga_scale" }
        }, "naga", new[] { "naga_trophy", "naga_scale" });
        Lich = AddBoss(page, TwilightBosses.Lich, new FeatLook("lich_tower_miniature_structure")
        {
            Text = "kill_lich",
            Words = new[] { Entity + "lich" }
        }, "lich", new[]
        {
            "lich_trophy", "lifedrain_scepter", "twilight_scepter", "zombie_scepter", "fortification_scepter"
        }, Naga);
        Labyrinth = page.Add("progress_labyrinth", new FeatLook("minotaur_labyrinth_miniature_structure"), Lich);
        ItemClues.Eaten.Add(Labyrinth.AddClue("stroganoff"), "meef_stroganoff");
        Hydra = AddBoss(page, TwilightBosses.Hydra, new FeatLook("hydra_trophy")
        {
            Text = "kill_hydra",
            Words = new[] { Entity + "hydra" }
        }, "hydra", new[] { "hydra_trophy" }, Labyrinth);
    }

    private static void AddDarkForest(FeatPage page)
    {
        Pedestal = page.Add("progress_trophy_pedestal", new FeatLook("trophy_pedestal"), Lich);
        TrophyPlaced = Pedestal.AddClue("placed");
        Knights = page.Add("progress_knights", new FeatLook("knight_phantom_trophy"), Pedestal);
        FeatClue[] ways = Knights.AddChoices("settled", "trophy");
        KnightsSettled = ways[0];
        ItemClues.Found.Add(ways[1], "knight_phantom_trophy");
        TrapSprung = page.Add("ghast_trap", new FeatLook("ghast_trap")
        {
            Words = new[] { Entity + "carminite_ghastling", "block.twilightforest.ghast_trap", Entity + "ur_ghast" }
        }).AddClue("sprung");
        s_urGhast = AddBoss(page, TwilightBosses.UrGhast, new FeatLook("dark_tower_miniature_structure")
            { Words = new[] { Entity + "ur_ghast" } }, "ur_ghast", new[] { "ur_ghast_trophy" }, Knights);
    }

    private static void AddHighlands(FeatPage page)
    {
        Feat hunt = page.Add("troll", new FeatLook("magic_beans") { Words = new[] { Entity + "troll" } });
        DefeatClues.Add(hunt.AddClue("troll"), LairMonsters.Troll, Landmark.TrollCaves);
        Feat stalk = page.Add("beanstalk", new FeatLook("huge_stalk") { Words = new[] { Items + "magic_beans" } });
        ItemClues.Found.Add(stalk.AddClue("beans"), "magic_beans");
        BeansPlanted = stalk.AddClue("planted");
        Feat giants = page.Add("giants", new FeatLook("giant_pickaxe")
            { Words = new[] { Entity + "giant_miner", Items + "giant_pickaxe" } });
        DefeatClues.Add(giants.AddClue("giant"), GiantMonsters.Miner);
        ItemClues.Found.Add(giants.AddClue("pickaxe"), "giant_pickaxe");
        Troll = page.Add("progress_troll", new FeatLook("lamp_of_cinders")
            { Words = new[] { Items + "lamp_of_cinders" } }, Merge);
        ItemClues.Found.Add(Troll.AddClue("lamp"), "lamp_of_cinders");
        PlateauReached = page.Add("progression_end", new FeatLook("minecraft:structure_void"), Troll)
            .AddClue("plateau");
    }

    private static Feat AddBoss(FeatPage page, BossKind boss, FeatLook look, string name, string[] proofs,
        params Feat[] needed)
    {
        Feat feat = page.Add("progress_" + name, look, needed);
        var names = new string[proofs.Length + 1];
        names[0] = "defeated";
        proofs.CopyTo(names, 1);
        FeatClue[] ways = feat.AddChoices(names);
        DefeatClues.Add(ways[0], boss.Mob);
        for (int i = 0; i < proofs.Length; ++i)
            ItemClues.Found.Add(ways[i + 1], proofs[i]);
        return feat;
    }
}
