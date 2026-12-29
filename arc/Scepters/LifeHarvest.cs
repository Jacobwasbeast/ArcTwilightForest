using ArcTwilightForest.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Golems;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

internal static class LifeHarvest
{
    private const float LastHealth = 1.0f;
    private const int MostFlesh = 2;
    private const int CrumbCount = 50;
    private const int CrumbsPerWidth = 25;
    private const double CrumbSpeed = 0.1;

    internal static bool CanFinish(LivingEntity target) =>
        target.GetHealth() <= LastHealth && (target is Player || target.CanChangeDimensions());

    internal static void Finish(LivingEntity target, DamageSource drain)
    {
        int flesh = HasFlesh(target) ? target.Random.NextInt(MostFlesh + 1) : 0;
        if (flesh > 0)
            target.SpawnAtLocation(new ItemInstance(ConsolesForever.Items.Items.RottenFlesh, flesh), 0.0f);
        (target as Mob)?.SpawnAnim();
        Shatter(target);
        if (target is Player)
        {
            target.InvulnerableTime = 0;
            target.Hurt(drain, float.MaxValue);
        }
        else if (target.IsAlive())
        {
            target.Die(drain);
            target.Remove();
        }
    }

    internal static void Shatter(LivingEntity target)
    {
        if (HasFlesh(target))
            ShowCrumbs(target);
        if (target.GetDeathSound() is { } cry)
            target.Level.PlaySound(null, target.X, target.Y, target.Z, cry, SoundSource.Hostile, 1.0f,
                target.GetVoicePitch(), Sounds.TwilightSounds.Range);
    }

    private static bool HasFlesh(LivingEntity target) => !MobTag.Fleshless.Contains(target);

    private static void ShowCrumbs(LivingEntity target)
    {
        if (target.Level is not ServerLevel level)
            return;
        float height = target.BbHeight / 2.0f;
        level.SendParticles(ParticleType.ParticleIconCrack, false, target.X, target.Y + height, target.Z,
            CrumbCount + (int)target.BbWidth * CrumbsPerWidth, target.BbWidth / 2.0f, height / 2.0f,
            target.BbWidth / 2.0f, CrumbSpeed, new[] { Item.GetId(ConsolesForever.Items.Items.RottenFlesh) });
    }
}
