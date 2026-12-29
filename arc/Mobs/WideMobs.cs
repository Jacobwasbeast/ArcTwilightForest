using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Util;

namespace ArcTwilightForest.Mobs;

internal static class WideMobs
{
    private static readonly List<Mob> s_server = new();
    private static readonly List<Mob> s_client = new();

    internal static void Watch(Mob mob)
    {
        List<Mob> mobs = Get(mob.Level);
        if (!mobs.Contains(mob))
            mobs.Add(mob);
    }

    internal static void AddParts(Level level, Entity excluded, AABB box, Predicate<Entity> filter,
        List<Entity> found)
    {
        List<Mob> mobs = Get(level);
        for (int i = mobs.Count - 1; i >= 0; --i)
        {
            Mob mob = mobs[i];
            if (mob.Removed || mob.Released)
                mobs.RemoveAt(i);
            else if (mob.Level == level && !found.Contains(mob))
                AddMob(mob, excluded, box, filter, found);
        }
    }

    private static void AddMob(Mob mob, Entity excluded, AABB box, Predicate<Entity> filter, List<Entity> found)
    {
        AddPart(mob, excluded, box, filter, found);
        if (mob.GetSubEntities() is not { } parts)
            return;
        foreach (Entity part in parts)
            if (!found.Contains(part))
                AddPart(part, excluded, box, filter, found);
    }

    private static void AddPart(Entity part, Entity excluded, AABB box, Predicate<Entity> filter, List<Entity> found)
    {
        if (part != excluded && part.BoundingBox.Intersects(box) && (filter == null || filter.Apply(part)))
            found.Add(part);
    }

    private static List<Mob> Get(Level level) => level.IsClientSide ? s_client : s_server;
}
