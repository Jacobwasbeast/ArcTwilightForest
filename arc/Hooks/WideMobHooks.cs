using System.Collections.Generic;
using Arc;
using ArcTwilightForest.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Level))]
public static class WideMobHooks
{
    [Inject("GetEntities", At.Return)]
    public static void AddDistantParts(Level self, Entity excluded, AABB box, Predicate<Entity> predicate,
        List<Entity> entities, ref CallbackInfo ci, ref List<Entity> result) =>
        WideMobs.AddParts(self, excluded, box, predicate, result);
}
