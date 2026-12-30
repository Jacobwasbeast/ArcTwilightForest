using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal static class HeadAttacks
{
    private const float FlameDamage = 19.0f;
    private const int FlameSeconds = 3;
    private const double FlameRange = 30.0;
    private const double FlameWidth = 0.3;
    private const float BiteDamage = 48.0f;
    private const int BiteShieldDamage = 112;
    private const int ShieldRest = 200;
    private const float ShatterPitchSpread = 0.2f;
    private const double BitePush = 0.5;
    private const double BiteLift = 0.1;
    private const int MortarInterval = 10;
    private const int FlameSoundInterval = 5;
    private const int RoarInterval = 10;
    private const int WarnTick = 60;

    internal static void Run(Hydra hydra, HydraHead head)
    {
        switch (head.State)
        {
            case HeadState.MortarShooting when head.Progress % MortarInterval == 0:
                ShootMortar(hydra, head);
                break;
            case HeadState.Biting:
                Bite(hydra, head);
                break;
            case HeadState.Flaming:
                Burn(hydra, head);
                break;
            case HeadState.Roaring when head.Progress % RoarInterval == 0:
                Play(head, HydraSounds.Roar, 1.25f, 0.7f + head.Skull.Level.Random.NextFloat() * 0.3f);
                break;
            case HeadState.BiteReady when head.Progress == WarnTick:
                Play(head, HydraSounds.Warn, 2.0f, 0.7f + head.Skull.Level.Random.NextFloat() * 0.3f);
                break;
        }
    }

    private static void ShootMortar(Hydra hydra, HydraHead head)
    {
        Level level = hydra.Level;
        bool isBlasting = head.Target is { } target &&
                          level.Clip(Vec3.NewTemp(head.Skull.X, head.Skull.Y + head.Skull.GetEyeHeight(),
                              head.Skull.Z), Vec3.NewTemp(target.X, target.Y + target.GetEyeHeight(), target.Z)) !=
                          null;
        Play(head, HydraSounds.Shoot, 10.0f, 1.0f + (level.Random.NextFloat() - level.Random.NextFloat()) * 0.2f);
        level.AddEntity(new HydraMortar(hydra, head, isBlasting));
    }

    private static void Bite(Hydra hydra, HydraHead head)
    {
        Direction way = Direction.From2DDataValue(Mth.Floor(head.Skull.YRot * 4.0f / 360.0f + 0.5f) & 3);
        foreach (Entity entity in hydra.Level.GetEntitiesOfClass(typeof(LivingEntity),
                     head.Skull.BoundingBox.Grow(0.0, 1.0, 0.0)))
        {
            if (entity == hydra)
                continue;
            if (entity is Player { } player && player.IsBlocking())
                BreakShield(player);
            entity.Hurt(ForestStrike.Bite(hydra), BiteDamage);
            entity.Push(-way.StepX * BitePush, BiteLift, -way.StepZ * BitePush);
            entity.HurtMarked = true;
        }
    }

    private static void BreakShield(Player player)
    {
        ItemInstance shield = player.UseItem;
        Item item = shield.GetItem();
        shield.HurtAndBreak(BiteShieldDamage, player);
        player.Field0x738.AddCooldown(item, ShieldRest);
        player.StopUsingItem();
        Random random = player.Level.Random;
        player.Level.PlaySound(null, player.X, player.Y, player.Z,
            item == Items.Shield ? TwilightSounds.WoodShieldShatters : TwilightSounds.MetalShieldShatters,
            SoundSource.Players, 1.0f, 1.0f + (random.NextFloat() - random.NextFloat()) * ShatterPitchSpread,
            TwilightSounds.Range);
    }

    private static void Burn(Hydra hydra, HydraHead head)
    {
        Random random = hydra.Level.Random;
        if (hydra.Level.GetGameTime() % FlameSoundInterval == 0)
            Play(head, HydraSounds.ShootFire, 0.5f + random.NextFloat(), 0.3f + random.NextFloat() * 0.7f);
        if (FindFlameVictim(hydra, head) is { } victim && !victim.IsFireImmune() &&
            victim.Hurt(ForestStrike.Roast(hydra), FlameDamage))
            victim.SetSecondsOnFire(FlameSeconds);
    }

    private static Entity FindFlameVictim(Hydra hydra, HydraHead head)
    {
        Vector3d start = head.Aim.Mouth;
        Vector3d way = head.Aim.Direction * FlameRange;
        Vec3 from = Vec3.NewTemp(start.X, start.Y, start.Z);
        Vec3 to = Vec3.NewTemp(start.X + way.X, start.Y + way.Y, start.Z + way.Z);
        if (hydra.Level.Clip(from, to) is { } wall)
            to = Vec3.NewTemp(wall.Location.X, wall.Location.Y, wall.Location.Z);
        Entity nearest = null;
        double nearestDistance = double.MaxValue;
        foreach (Entity entity in hydra.Level.GetEntities(hydra,
                     head.Skull.BoundingBox.Expand(to.X - start.X, to.Y - start.Y, to.Z - start.Z), null))
        {
            if (!entity.IsPickable() || (entity is HydraPart part && part.LockParent() == hydra))
                continue;
            AABB box = entity.BoundingBox.Grow(FlameWidth, FlameWidth, FlameWidth);
            double distance = box.Contains(from) ? 0.0 : box.Clip(from, to)?.Location.DistanceToSqr(from) ??
                                                          double.MaxValue;
            if (distance >= nearestDistance)
                continue;
            nearest = entity;
            nearestDistance = distance;
        }

        return nearest;
    }

    private static void Play(HydraHead head, SoundEvent sound, float volume, float pitch) =>
        head.Skull.PlaySound(sound, volume, pitch);
}
