using ArcTwilightForest.Combat;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameEntityType = ConsolesForever.Entities.EntityType;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

public sealed class ThrownWeapon : ForestProjectile
{
    internal const float Width = 0.5f;
    private const float AxeDamage = 6.0f;
    private const float PickaxeDamage = 3.0f;
    private const float AxeFall = 0.001f;
    private const float PickaxeFall = 0.015f;
    private const int Smoke = 8;

    private static EntityDataAccessor<bool> s_isPickaxe;

    public ThrownWeapon(Level level) : base(level) => SetSize(Width, Width);

    internal ThrownWeapon(Level level, LivingEntity owner, bool isPickaxe) : base(level, owner)
    {
        SetSize(Width, Width);
        EntityData.Set(s_isPickaxe, isPickaxe, true);
    }

    internal bool IsPickaxe => EntityData.Get(s_isPickaxe);

    internal static void DefineData() => s_isPickaxe = SynchedEntityData.DefineId(
        TwilightKnights.WeaponType.GetGameType(), GameEntityType.Entity, EntityDataSerializers.Boolean);

    public override ulong GetType() => TwilightKnights.WeaponType.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_isPickaxe, false);
    }

    public override float GetGravity() => IsPickaxe ? PickaxeFall : AxeFall;

    public override bool IsPickable() => true;

    protected override void HitEntity(Entity target)
    {
        if (!Level.IsClientSide && target is not KnightPhantom && target != GetOwner())
            target.Hurt(IsPickaxe ? TwilightDamage.ThrownPickaxe : TwilightDamage.ThrownAxe,
                IsPickaxe ? PickaxeDamage : AxeDamage);
        Burst();
    }

    protected override void HitBlock(HitResult wall) => Burst();

    protected override void ShowBurst() => Trail(ParticleType.ParticleLargeSmoke, 0.0, 0.0, Smoke);
}
