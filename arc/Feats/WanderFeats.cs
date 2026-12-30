using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Terrain;

namespace ArcTwilightForest.Feats;

internal static class WanderFeats
{
    private const string Entity = "entity.twilightforest.";
    private const string Items = "item.twilightforest.";

    internal static FeatClue Hunted { get; private set; }
    internal static FeatClue RamHelped { get; private set; }
    internal static FeatClue CicadaSquished { get; private set; }

    internal static void Register(FeatPage page)
    {
        Hunted = page.Add("twilight_hunter", new FeatLook("raven_feather")).AddClue("hunted");
        AddHill(page, "hill1", "minecraft:iron_boots", "redcap", TwilightMonsters.Redcap, Landmark.SmallHollowHill);
        AddHill(page, "hill2", "ironwood_pickaxe", "redcap_sapper", TwilightMonsters.RedcapSapper,
            Landmark.MediumHollowHill);
        AddHill(page, "hill3", "minecraft:glowstone_dust", "wraith", TwilightMonsters.Wraith,
            Landmark.LargeHollowHill);
        FeatClue[] spiders = page.Add("hedge", new FeatLook("hedge")).AddChoices("hedge_spider", "swarm_spider");
        DefeatClues.Add(spiders[0], TwilightMonsters.HedgeSpider, Landmark.HedgeMaze);
        DefeatClues.Add(spiders[1], TwilightMonsters.SwarmSpider, Landmark.HedgeMaze);
        AddMaps(page);
        RamHelped = page.Add("quest_ram", new FeatLook("quest_ram_trophy")
            { Experience = 100, Words = new[] { Entity + "quest_ram" } }).AddClue("helped");
        page.AddSet("twilight_dinner", new FeatLook("minecraft:bowl") { Text = "twilight_dining", Experience = 75 },
            ItemClues.Eaten, true, ForestMenu.Courses);
        page.AddSet("arborist", new FeatLook("twilight_oak_fence") { Experience = 1000 }, ItemClues.Found, false,
            TreeParts.List());
        CicadaSquished = page.Add("kill_cicada", new FeatLook("cicada") { IsHidden = true }).AddClue("squished");
        DefeatClues.SetJerky(page.Add("chicken_jerky", new FeatLook("chicken_jerky") { IsHidden = true })
            .AddClue("jerky"), FeatPage.FindItem("chicken_jerky"));
    }

    private static void AddHill(FeatPage page, string name, string icon, string mob, MobKind kind, Landmark hill) =>
        DefeatClues.Add(page.Add(name, new FeatLook(icon) { Words = new[] { Entity + mob } }).AddClue(mob), kind, hill);

    private static void AddMaps(FeatPage page)
    {
        Feat focus = page.Add("magic_map_focus", new FeatLook("magic_map_focus")
        {
            Words = new[]
            {
                Items + "magic_map_focus", Items + "raven_feather", "item.minecraft.glowstone_dust",
                Items + "torchberries"
            }
        });
        ItemClues.Found.Add(focus.AddClue("focus"), "magic_map_focus");
        ItemClues.Found.Add(AddMap(page, "magic_map", false), "filled_magic_map");
        ItemClues.Crafted.Add(AddMap(page, "maze_map", false), "filled_maze_map");
        ItemClues.Crafted.Add(AddMap(page, "ore_map", true), "filled_ore_map");
    }

    private static FeatClue AddMap(FeatPage page, string name, bool isHidden) =>
        page.Add(name, new FeatLook("filled_" + name)
            { IsHidden = isHidden, Words = new[] { Items + "filled_" + name } }).AddClue("map");
}
