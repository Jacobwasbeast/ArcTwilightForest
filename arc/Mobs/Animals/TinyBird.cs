using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Movement;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class TinyBird : FlyingBird, IVariedMob
{
    private const double Health = 4.0;
    private const double Walk = 1.0;
    private const double Dash = 1.25;
    private const float HunterDistance = 8.0f;
    private const double FeederDistance = 4.0;
    private const int SongChance = 20;

    private static readonly Bait s_bait = new("tiny_bird");

    private static EntityDataAccessor<bool> s_landed;
    private static EntityDataAccessor<int> s_variant;

    public TinyBird(Level level) : base(level)
    {
    }

    public int Variant
    {
        get => EntityData.Get(s_variant);
        private set => EntityData.Set(s_variant, value, true);
    }

    internal static VariantNames Variants { get; } = new("red", "blue", "gold", "brown");

    internal override MobKind Kind => TwilightAnimals.TinyBird;

    protected override EntityDataAccessor<bool> LandedData => s_landed;

    protected override bool IsSpooked
    {
        get
        {
            if (GetLastHurtByMob() != null)
                return true;
            Player player = Level.GetNearestPlayer(X, Y, Z, FeederDistance, true, -1.0);
            return player != null &&
                   (s_bait.Contains(player.GetMainHandItem()) || s_bait.Contains(player.GetOffhandItem()));
        }
    }

    private protected override Bait Bait => s_bait;

    internal static void DefineData(ulong type)
    {
        s_landed = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);
        s_variant = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Int);
    }

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_variant, 0);
    }

    public override void RegisterGoals()
    {
        base.RegisterGoals();
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Cat), HunterDistance, Walk, Dash), true);
        GoalSelector.AddGoal(4, new AvoidEntityGoal(this, typeof(Ocelot), HunterDistance, Walk, Dash), true);
    }

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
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

    public override SoundEvent GetAmbientSound() =>
        Random.NextInt(SongChance) == 0 ? TwilightAnimals.BirdSong : base.GetAmbientSound();
}
