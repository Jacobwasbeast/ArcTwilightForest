using System.Collections.Generic;
using Arc.Api.Achievements;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Feats;

internal sealed class FeatClue
{
    private static readonly List<FeatClue> s_all = new();

    private readonly Feat _feat;
    private readonly Stat _step;

    internal FeatClue(Feat feat, string name, Stat step = null)
    {
        _feat = feat;
        _step = step;
        Name = feat.Name + "/" + name;
        Index = s_all.Count;
        s_all.Add(this);
    }

    internal static IReadOnlyList<FeatClue> All => s_all;

    internal string Name { get; }
    internal int Index { get; }

    internal void Give(Player player)
    {
        if (player is not ServerPlayer server || server.HasDisconnected())
            return;
        FeatLog log = FeatLog.Of(server);
        if (!log.Add(this))
            return;
        if (_step != null)
            ArcAchievements.Award(server, _step);
        _feat.Review(server, log);
        FeatLog.Share(server, log);
    }

    internal void GiveNear(Level level, BlockPos pos, double reach)
    {
        AABB area = AABB.NewTemp(pos).Grow(reach);
        foreach (Player player in level.Players)
        {
            if (player.BoundingBox.Intersects(area))
                Give(player);
        }
    }
}
