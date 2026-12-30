using ArcTwilightForest.Combat;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Ai.Goals.Targeting;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Scepters;

public sealed class LoyalZombie : TamableAnimal
{
    internal const float Width = 0.6f;
    internal const float Height = 1.95f;
    private const double Health = 40.0;
    private const double Pace = 0.3;
    private const double Toughness = 3.0;
    private const float Bite = 7.0f;
    private const double Toss = 0.2;
    private const int StrongTicks = 1200;
    private const int CheckTicks = 20;
    private const float Decay = 2.0f;
    private const float StepVolume = 0.15f;
    private const int AlwaysYoung = int.MinValue;

    public LoyalZombie(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Width, Height);
    }

    public override ulong GetType() => TwilightScepters.ZombieType.GetGameType();

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(1, new FloatGoal(this), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, true), true);
        GoalSelector.AddGoal(5, new FollowOwnerGoal(this, 1.0, 10.0f, 2.0f), true);
        GoalSelector.AddGoal(7, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(9, new LookAtPlayerGoal(this, typeof(Player), 8.0f), true);
        GoalSelector.AddGoal(9, new RandomLookAroundGoal(this), true);
        TargetSelector.AddGoal(1, new OwnerHurtByTargetGoal(this), true);
        TargetSelector.AddGoal(2, new OwnerHurtTargetGoal(this), true);
        TargetSelector.AddGoal(3, new HurtByTargetGoal(this, false, System.Array.Empty<ulong>()), true);
        TargetSelector.AddGoal(4, new NearestAttackableTargetGoal(this, typeof(Monster), true, false, false), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
        GetAttribute(SharedMonsterAttributes.Armor).SetBaseValue(Toughness);
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (!target.Hurt(DamageSource.CreateMobAttack(this), Bite))
            return false;
        target.Push(0.0, Toss, 0.0);
        return true;
    }

    public override void AiStep()
    {
        if (!Level.IsClientSide && TickCount % CheckTicks == 0 && !HasEffect(MobEffects.DamageBoost))
            Hurt(TwilightDamage.Expired, Decay);
        base.AiStep();
    }

    public override string GetInteractTooltip(EntityTooltipDataHolder tooltipData) =>
        IsOwnedBy(tooltipData.Player) &&
        tooltipData.ItemInstance.GetItem() == ConsolesForever.Items.Items.RottenFlesh
            ? StringId.TooltipsHeal
            : base.GetInteractTooltip(tooltipData);

    public override bool MobInteract(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!IsOwnedBy(player) || held.GetItem() != ConsolesForever.Items.Items.RottenFlesh)
            return base.MobInteract(player, hand);
        if (!Level.IsClientSide)
        {
            RemoveEffect(MobEffects.DamageBoost);
            Strengthen();
            Heal(1.0f);
            PlaySound(SoundEvents.ZombieInfect, GetSoundVolume(), GetVoicePitch());
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
        }

        return true;
    }

    public override bool WantsToAttack(LivingEntity target, LivingEntity owner)
    {
        return target switch
        {
            Creeper or Ghast => false,
            LoyalZombie zombie => !zombie.IsTame() || zombie.GetOwner() != owner,
            Player rival when owner is Player player => player.CanHarmPlayer(rival) != 0,
            AbstractHorse horse => !horse.IsTamed(),
            TamableAnimal pet => !pet.IsTame(),
            _ => true
        };
    }

    public override void SetBaby(bool baby)
    {
        SetAge(baby ? AlwaysYoung : 0);
        if (Level.IsClientSide)
            return;
        AttributeInstance speed = GetAttribute(SharedMonsterAttributes.MovementSpeed);
        speed.RemoveModifier(Zombie.SpeedModifierBaby);
        if (baby)
            speed.AddModifier(new AttributeModifier(Zombie.SpeedModifierBaby));
    }

    public override AgableMob GetBreedOffspring(AgableMob partner) => null;

    public override bool IsFood(ItemInstance itemInstance) => false;

    public override int GetExperienceReward(Player player) => 0;

    public override SoundEvent GetAmbientSound() => TwilightSounds.LoyalZombieAmbient;

    public override SoundEvent GetHurtSound(DamageSource source) => TwilightSounds.LoyalZombieHurt;

    public override SoundEvent GetDeathSound() => TwilightSounds.LoyalZombieDeath;

    public override void PlayStepSound(BlockPos pos, Block block) =>
        PlaySound(TwilightSounds.LoyalZombieStep, StepVolume, 1.0f);

    internal void Strengthen() =>
        AddEffect(new MobEffectInstance(MobEffects.DamageBoost, StrongTicks, 1), null);
}
