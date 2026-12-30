using System;
using Arc.Api.Achievements;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Feats;

internal sealed class FeatPage
{
    private const string TextPrefix = "advancement.twilightforest.";
    private const string DescriptionSuffix = ".desc";

    private readonly AchievementPage _page;

    internal FeatPage(string name, string icon) =>
        _page = ArcAchievements.RegisterPage(TwilightRegistry.Id(name), new ItemInstance(FindItem(icon)));

    internal static Item FindItem(string name)
    {
        var id = new Identifier(name.Contains(':') ? name : TwilightForestMod.Id + ":" + name);
        return Registry.Items.Get(id) ?? throw new ArgumentException("There is no item " + name);
    }

    internal Feat Add(string name, FeatLook look, params Feat[] needed)
    {
        string title = TextPrefix + (look.Text ?? name);
        var achievement = new Achievement(new ItemInstance(FindItem(look.Icon)))
        {
            Title = title,
            Description = title + DescriptionSuffix,
            IsHidden = look.IsHidden
        };
        ArcAchievements.Register(TwilightRegistry.Id(name), _page, achievement);
        return new Feat(name, achievement, look.Experience, needed)
        {
            Words = look.Words,
            DescriptionKey = title + DescriptionSuffix
        };
    }

    internal void AddSet(string name, FeatLook look, ItemClues source, params string[] items)
    {
        var groups = new string[items.Length][];
        for (int i = 0; i < items.Length; ++i)
            groups[i] = new[] { items[i] };
        AddSet(name, look, source, true, groups);
    }

    internal void AddSet(string name, FeatLook look, ItemClues source, bool showsIcons, string[][] groups)
    {
        Feat feat = Add(name, look);
        var steps = new AchievementStep[groups.Length];
        for (int i = 0; i < groups.Length; ++i)
        {
            Stat stat = ArcAchievements.RegisterStat(TwilightRegistry.Id(name + "_" + groups[i][0]));
            steps[i] = new AchievementStep(showsIcons ? new ItemInstance(FindItem(groups[i][0])) : null, stat);
            source.AddAll(feat.AddGroup(stat, groups[i]), groups[i]);
        }

        feat.Achievement.SetGoal(new AchievementGoal(steps));
    }
}
