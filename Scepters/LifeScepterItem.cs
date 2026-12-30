using ArcTwilightForest.Combat;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

public sealed class LifeScepterItem : ScepterItem
{
    private const int Uses = 99;
    private const int LongestUse = 72000;
    private const int DrainTicks = 5;
    private const int HealTicks = 10;
    private const int SlowTicks = 20;
    private const int SlowStrength = 2;
    private const float Saturation = 0.1f;
    private const double Lift = 0.15;

    internal LifeScepterItem() : base(Uses)
    {
    }

    public override int GetUseAnimation(ItemInstance itemInstance) => (int)UseAnim.Bow;

    public override int GetUseDuration(ItemInstance itemInstance) => LongestUse;

    public override void OnUseTick(Level level, LivingEntity entity, ItemInstance itemInstance, int remainingTicks)
    {
        if (Wear.IsSpent(itemInstance) && entity is not Player { Abilities.Instabuild: true })
        {
            entity.StopUsingItem();
            return;
        }

        if (level.IsClientSide || remainingTicks % DrainTicks != 0 || SightLine.Find(entity) is not { } target)
            return;
        if (target.IsAlive())
        {
            LifeTrail.Send(entity, target);
            level.PlaySound(null, entity.X, entity.Y, entity.Z, TwilightSounds.LifeDrain, SoundSource.Players, 1.0f,
                1.0f, TwilightSounds.Range);
        }

        DamageSource drain = ForestStrike.Drain(entity);
        if (target.Hurt(drain, 1.0f))
        {
            if (LifeHarvest.CanFinish(target))
                LifeHarvest.Finish(target, drain);
            else
                Feed(entity, target, remainingTicks);
            if (entity is Player player)
                Spend(itemInstance, player);
        }

        if (target.GetHealth() > entity.GetHealth())
            return;
        target.Xd = 0.0;
        target.Yd = Lift;
        target.Zd = 0.0;
        target.HurtMarked = true;
    }

    protected override InteractionResult Cast(Level level, Player player, InteractionHand hand, ItemInstance held)
    {
        player.StartUsingItem(hand);
        return InteractionResult.Success;
    }

    private static void Feed(LivingEntity user, LivingEntity target, int remainingTicks)
    {
        target.AddEffect(new MobEffectInstance(MobEffects.MovementSlowdown, SlowTicks, SlowStrength), user);
        if (remainingTicks % HealTicks != 0)
            return;
        user.Heal(1.0f);
        (user as Player)?.FoodData.Eat(1, Saturation);
    }
}
