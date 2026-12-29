using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Travellers;

internal static class PerfectDodge
{
    private const float Chance = 0.3f;
    private const float Volume = 1.5f;
    private const int SparkCount = 20;
    private const float SparkSpread = 0.5f;

    internal static ParticleType Spark { get; private set; }

    internal static void Register() => Spark = TwilightRegistry.AddParticle("perfect_dodge");

    internal static bool Avoids(Entity projectile, Entity target)
    {
        if (target is not LivingEntity wearer || !Upgrades.PerfectDodge.IsWorking(wearer))
            return false;
        Level level = wearer.Level;
        if (level.IsClientSide)
            return true;
        if (level.Random.NextFloat() >= Chance)
            return false;
        double x = projectile.X + projectile.Xd;
        double y = projectile.Y + projectile.Yd;
        double z = projectile.Z + projectile.Zd;
        level.PlaySound(null, x, y, z, TwilightSounds.PerfectDodge, wearer.GetSoundSource(), Volume,
            wearer.GetVoicePitch(), TwilightSounds.Range);
        ((ServerLevel)level).SendParticles(Spark, false, x, y, z, SparkCount, 0.0, 0.0, 0.0, SparkSpread, null);
        return true;
    }
}
