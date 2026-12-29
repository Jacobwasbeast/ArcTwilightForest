using Random = ConsolesForever.Util.Math.Random;
using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

internal static class TowerDust
{
    internal static void Show(Mob mob)
    {
        Random random = mob.GetRandom();
        if (random.NextBoolean())
            mob.Level.AddParticle(ParticleType.ParticleRedDust, mob.X + (random.NextDouble() - 0.5) * mob.BbWidth,
                mob.Y + random.NextDouble() * mob.BbHeight, mob.Z + (random.NextDouble() - 0.5) * mob.BbWidth, 0.0,
                0.0, 0.0, Array.Empty<int>());
    }
}
