using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class DwarfRabbit : ForestAnimal, IVariedMob
{
    private const double Health = 3.0;
    private const double Pace = 0.3;
    private const double Walk = 0.8;
    private const double Dash = 1.1;
    private const double PlayerDash = 1.33;
    private const float PlayerDistance = 2.0f;
    private const float HunterDistance = 8.0f;
    private const int OddCoatChance = 20;

    private static readonly Bait s_bait = new("dwarf_rabbit");
    private static readonly GroundTaste s_taste = new(-1.0f, -1.0f, 10.0f);

    private static EntityDataAccessor<int> s_variant;

    public DwarfRabbit(Level level) : base(level)
    {
        MaxUpStep = 1.0f;
    }

    public int Variant
    {
        get => EntityData.Get(s_variant);
        private set => EntityData.Set(s_variant, value, true);
    }

    internal static VariantNames Variants { get; } = new("brown", "dutch", "white");

    internal override MobKind Kind => TwilightAnimals.DwarfRabbit;

    internal static void DefineData(ulong type) =>
        s_variant = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Int);

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_variant, 0);
    }

    public override void RegisterGoals()
    {
        GoalSelector.AddGoal(0, new FloatGoal(this), true);
        GoalSelector.AddGoal(1, new PanicGoal(this, 2.0), true);
        GoalSelector.AddGoal(2, new BreedGoal(this, Walk), true);
        GoalSelector.AddGoal(2, new TemptGoal(this, 1.0, s_bait.Items, false), true);
        GoalSelector.AddGoal(3, new AvoidEntityGoal(this, typeof(Player), PlayerDistance, Walk, PlayerDash), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Ocelot), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Cat), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Wolf), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Fox), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(5, new WaterAvoidingRandomStrollGoal(this, Walk), true);
        GoalSelector.AddGoal(6, new WaterAvoidingRandomStrollGoal(this, 1.0), true);
        GoalSelector.AddGoal(7, new LookAtPlayerGoal(this, typeof(Player), 6.0f), true);
        GoalSelector.AddGoal(8, new RandomLookAroundGoal(this), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(Pace);
    }

    public override AgableMob GetBreedOffspring(AgableMob partner)
    {
        int variant = Variants.Pick(Random);
        if (partner is DwarfRabbit other && Random.NextInt(OddCoatChance) != 0)
            variant = Random.NextBoolean() ? Variant : other.Variant;
        return new DwarfRabbit(Level) { Variant = variant };
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        Variant = Variants.Pick(Random);
        return base.FinalizeMobSpawn(difficulty, group, name);
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        Variants.Save(tag, Variant);
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        Variant = Variants.Load(tag);
    }

    public override bool RemoveWhenFarAway() => false;

    public override float GetWalkTargetValue(BlockPos pos) => s_taste.Rate(Level, pos);

    public override bool IsFood(ItemInstance stack) => s_bait.Contains(stack);
}
