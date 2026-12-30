using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Bows;

public sealed class EnderBowItem : ForestBowItem
{
    private const int SafeTicks = 40;
    private const int SparkCount = 32;
    private const double SparkSpeed = 0.5;

    internal override void Strike(Arrow arrow, Player shooter, LivingEntity target)
    {
        if (target.CanChangeDimensions() && shooter.Level == target.Level)
            Swap(shooter, target);
    }

    private static void Swap(Player shooter, LivingEntity target)
    {
        (double x, double y, double z) = (shooter.X, shooter.Y, shooter.Z);
        Entity shooterRide = shooter.GetVehicle();
        Entity targetRide = target.GetVehicle();
        shooter.StopRiding();
        target.StopRiding();
        shooter.YRot = target.YRot;
        Move(shooter, target.X, target.Y, target.Z);
        shooter.InvulnerableTime = SafeTicks;
        Move(target, x, y, z);
        if (targetRide != null)
            shooter.StartRiding(targetRide, true);
        if (shooterRide != null)
            target.StartRiding(shooterRide, true);
    }

    private static void Move(LivingEntity traveller, double x, double y, double z)
    {
        traveller.TeleportTo(x, y, z);
        traveller.Level.PlaySound(null, x, y, z, SoundEvents.ChorusFruitTeleport, traveller.GetSoundSource(), 1.0f,
            1.0f, TwilightSounds.Range);
        if (traveller.Level is ServerLevel level)
            level.SendParticles(ParticleType.ParticlePortal, false, x, y + traveller.BbHeight / 2.0f, z, SparkCount,
                traveller.BbWidth / 2.0f, traveller.BbHeight / 2.0f, traveller.BbWidth / 2.0f, SparkSpeed,
                System.Array.Empty<int>());
    }
}
