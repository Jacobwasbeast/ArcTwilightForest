using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public sealed class SeekerArrow : ForestArrow
{
    private const int NoTarget = -1;
    private const double BaseStrength = 1.0;
    private const double SeekShare = 0.8;
    private const double SeekThreshold = 0.5;
    private const double Lift = 0.045;

    private static EntityDataAccessor<int> s_target;

    public SeekerArrow(Level level) : base(level) => SetBaseDamage(BaseStrength);

    internal SeekerArrow(Level level, LivingEntity owner, Arrow plain) : base(level, owner, plain) =>
        SetBaseDamage(BaseStrength);

    private Entity Target
    {
        get => Level.GetEntity(EntityData.Get(s_target));
        set => EntityData.Set(s_target, value == null ? NoTarget : value.Id, true);
    }

    internal static void DefineData()
    {
        s_target = SynchedEntityData.DefineId(TwilightBows.SeekerArrowType.GetGameType(), EntityType.Arrow,
            EntityDataSerializers.Int);
    }

    public override ulong GetType() => TwilightBows.SeekerArrowType.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_target, NoTarget);
    }

    public override void Tick()
    {
        var course = new Vector3d(Xd, Yd, Zd);
        if (!InGround && course.LengthSquared > 1.0)
        {
            if (Level.IsClientSide)
                Trail(ParticleType.ParticleWitchMagic, Array.Empty<int>());
            else
                Seek(course);
            if (Target is { } target)
                Steer(course, target);
        }

        base.Tick();
    }

    public override void OnHitEntity(HitResult result)
    {
        SetCritArrow(false);
        base.OnHitEntity(result);
    }

    private void Seek(Vector3d course)
    {
        Entity target = Target;
        if (target != null && target.IsAlive())
            return;
        Entity found = ArrowSeeking.Find(this, Owner, course, SeekThreshold);
        if (found != target)
            Target = found;
    }

    private void Steer(Vector3d course, Entity target)
    {
        Vector3d wanted = ArrowSeeking.GetPath(this, target) * SeekShare;
        double speed = course.Length;
        double reach = wanted.Length;
        if (Vector3d.Dot(course, wanted) <= SeekThreshold * speed * reach)
        {
            if (!Level.IsClientSide)
                Target = null;
            return;
        }

        Vector3d motion = (course + wanted) * (speed / Math.Sqrt(speed * speed + reach * reach));
        (Xd, Yd, Zd) = (motion.X, motion.Y + Lift, motion.Z);
    }
}
