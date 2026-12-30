using System;
using System.Collections.Generic;
using Arc.Api.Achievements;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Feats;

internal sealed class Feat
{
    private static readonly List<Feat> s_all = new();

    private readonly List<FeatClue[]> _groups = new();
    private readonly List<Feat> _followers = new();
    private readonly Feat[] _needed;
    private readonly FeatClue _done;
    private readonly int _experience;

    internal Feat(string name, Achievement achievement, int experience, params Feat[] needed)
    {
        Name = name;
        Achievement = achievement;
        _experience = experience;
        _needed = needed;
        _done = new FeatClue(this, "done");
        foreach (Feat feat in needed)
            feat._followers.Add(this);
        s_all.Add(this);
    }

    internal static IReadOnlyList<Feat> All => s_all;

    internal string Name { get; }
    internal Achievement Achievement { get; }
    internal IReadOnlyList<string> Words { get; init; } = Array.Empty<string>();
    internal string DescriptionKey { get; init; }

    internal FeatClue AddClue(string name) => AddChoices(name)[0];

    internal FeatClue[] AddChoices(params string[] names) => AddGroup(null, names);

    internal FeatClue[] AddGroup(Stat step, params string[] names)
    {
        FeatClue[] group = Array.ConvertAll(names, name => new FeatClue(this, name, step));
        _groups.Add(group);
        return group;
    }

    internal bool IsDoneBy(Player player) => FeatLog.Has(player, _done);

    internal void Review(ServerPlayer player, FeatLog log)
    {
        if (log.Has(_done) || !IsReady(log) || !log.Add(_done))
            return;
        if (Achievement.Goal == null)
            ArcAchievements.Award(player, Achievement);
        if (_experience > 0)
            player.IncreaseXp(_experience);
        foreach (Feat feat in _followers)
            feat.Review(player, log);
    }

    private bool IsReady(FeatLog log)
    {
        foreach (Feat feat in _needed)
        {
            if (!log.Has(feat._done))
                return false;
        }

        foreach (FeatClue[] group in _groups)
        {
            if (!Array.Exists(group, log.Has))
                return false;
        }

        return true;
    }
}
