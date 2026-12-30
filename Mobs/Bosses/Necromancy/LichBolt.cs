using ArcTwilightForest.Combat;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

public sealed class LichBolt : ReturnableBolt
{
    private const float Weight = 0.001f;
    private const float Power = 6.0f;

    public LichBolt(Level level) : base(level)
    {
    }

    internal LichBolt(Level level, LivingEntity owner) : base(level, owner)
    {
    }

    public override ulong GetType() => TwilightLich.BoltType.GetGameType();

    public override float GetGravity() => Weight;

    protected override bool CanHit(Entity target) =>
        base.CanHit(target) &&
        !(target is Lich lich && (lich.IsVanished || (GetOwner() is not Player && lich.Phase == LichPhase.Shadows)));

    protected override void HitEntity(Entity target)
    {
        if (Level.IsClientSide)
            return;
        if (target is LivingEntity)
            target.Hurt(ForestStrike.Bolt(this, GetOwner()), Power);
        Burst();
    }

    protected override void ShowBurst() =>
        Crumble(ParticleType.ParticleIconCrack, new[] { Item.GetId(GameItems.EnderPearl) });
}
