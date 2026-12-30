using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Bosses;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Mobs.Bosses;

internal sealed class BossKind
{
    internal BossKind(MobKind mob, string title, Landmark lair, uint tint)
    {
        Mob = mob;
        Lair = lair;
        Tint = BossTints.Add(tint);
        NameKey = L10N.LocationKey("entity", TwilightRegistry.Id(title));
    }

    internal MobKind Mob { get; }
    internal Landmark Lair { get; }
    internal BossBarColor Tint { get; }
    internal string NameKey { get; }
    internal Block Spawner { get; set; }
}
