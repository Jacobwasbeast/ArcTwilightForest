using System;
using Arc.Api.Tags;
using ArcTwilightForest.Mobs.Goals;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals.Combat;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class Kobold : ForestMonster, IPanicking
{
    private const string EatingTag = "EatingTimeLeft";
    private const string MunchTag = "TimeSinceBreadLastEaten";
    private const double Health = 13.0;
    private const double Pace = 0.28;
    private const double Bite = 4.0;
    private const double PanicPace = 2.0;
    private const double FleePace = 1.5;
    private const float FleeRange = 8.0f;
    private const float Leap = 0.3f;
    private const int EasyMeal = 400;
    private const int NormalMeal = 200;
    private const int HardMeal = 100;
    private const int MealSpread = 600;
    private const int MunchInterval = 60;
    private const float MunchChance = 0.1f;
    private const float MunchVolume = 0.75f;
    private const float MunchPitch = 0.9f;
    private const float AlwaysDrops = 2.0f;
    private const int Tears = 2;
    private const double TearSpread = 0.5;

    private static readonly Tag<Item> s_breads =
        TagRegistry.Item(TwilightRegistry.Id("kobold_pacification_breads"));

    private static EntityDataAccessor<bool> s_panicked;

    private int _munchTicks;
    private int _mealTicks;

    public Kobold(Level level) : base(level) => SetCanPickUpLoot(true);

    bool IPanicking.IsPanicked
    {
        get => IsPanicked;
        set => EntityData.Set(s_panicked, value, true);
    }

    internal override MobKind Kind => TwilightMonsters.Kobold;

    internal bool HasBread => IsBread(GetMainHandItem());

    internal bool IsPanicked => EntityData.Get(s_panicked);

    internal static void DefineData(ulong type) =>
        s_panicked = SynchedEntityData.DefineId(type, EntityType.Monster, EntityDataSerializers.Boolean);

    internal static bool IsBread(ItemInstance stack) => s_breads.Contains(stack.GetItem());

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new FlockPanicGoal<Kobold>(this, PanicPace), true);
        GoalSelector.AddGoal(2, new SeekBreadGoal(this), true);
        GoalSelector.AddGoal(2, new GuardBreadGoal(this, FleeRange, FleePace), true);
        GoalSelector.AddGoal(3, new LeapAtTargetGoal(this, Leap), true);
        GoalSelector.AddGoal(4, new MeleeAttackGoal(this, 1.0, false), true);
        GoalSelector.AddGoal(5, new FlockTogetherGoal<Kobold>(this, 1.0, () => !HasBread), true);
        CommonGoals.AddIdling(this, 6, 7);
        CommonGoals.AddRevenge(this);
        TargetSelector.AddGoal(2, new HungryTargetGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_panicked, false);
    }

    public override void AiStep()
    {
        base.AiStep();
        if (Level.IsClientSide)
            Weep();
        else if (IsAlive() && HasBread)
            Eat();
    }

    public override void HandleEntityEvent(byte @event, int data)
    {
        if (@event == (byte)EntityEvent.FoxEat)
            FoodCrumbs.Show(this, GetMainHandItem());
        else
            base.HandleEntityEvent(@event, data);
    }

    public override bool CanHoldItem(ItemInstance item) =>
        GetMainHandItem().IsEmpty() && IsBread(item) && !IsPanicked;

    public override void PickUpItem(ItemEntity item)
    {
        ItemInstance stack = item.GetItem();
        if (!CanHoldItem(stack))
            return;
        if (stack.GetCount() > 1)
            Level.AddEntity(new ItemEntity(Level, X, Y, Z, stack.Split(stack.GetCount() - 1)));
        SetItemSlot(EquipmentSlot.Mainhand, stack.Split(1));
        SetDropChance(EquipmentSlot.Mainhand, AlwaysDrops);
        Take(item, 1);
        item.Remove();
        _munchTicks = 1;
        _mealTicks = GetMealTime() + Random.NextInt(MealSpread);
        SetTarget(null);
    }

    public override int GetMaxSpawnClusterSize() => 1;

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.PutInt(EatingTag, _mealTicks);
        tag.PutInt(MunchTag, _munchTicks);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _mealTicks = tag.GetInt(EatingTag);
        _munchTicks = tag.GetInt(MunchTag);
    }

    private void Weep()
    {
        if (!IsPanicked)
            return;
        double width = BbWidth * TearSpread;
        for (int i = 0; i < Tears; ++i)
            Level.AddParticle(ParticleType.ParticleSplash, X + (Random.NextDouble() - 0.5) * width,
                Y + GetEyeHeight(), Z + (Random.NextDouble() - 0.5) * width, 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    private void Eat()
    {
        ++_munchTicks;
        if (_mealTicks > 0)
            --_mealTicks;
        if (IsPanicked)
            return;
        if (_mealTicks <= 0)
            SetItemSlot(EquipmentSlot.Mainhand, GetMainHandItem().FinishUsingItem(Level, this));
        if (_munchTicks <= MunchInterval || Random.NextFloat() >= MunchChance)
            return;
        PlaySound(TwilightMonsters.KoboldMunch, MunchVolume, MunchPitch);
        Level.BroadcastEntityEvent(this, (byte)EntityEvent.FoxEat, 0);
        _munchTicks = 0;
    }

    private int GetMealTime()
    {
        Difficulty difficulty = Level.GetDifficulty();
        if (difficulty == Difficulty.Easy)
            return EasyMeal;
        return difficulty == Difficulty.Hard ? HardMeal : NormalMeal;
    }
}
