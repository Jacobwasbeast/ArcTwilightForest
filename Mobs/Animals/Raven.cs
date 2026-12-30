using ConsolesForever.Entities;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Raven : FlyingBird
{
    private const double Health = 10.0;

    private static readonly Bait s_bait = new("raven");

    private static EntityDataAccessor<bool> s_landed;

    public Raven(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightAnimals.Raven;

    protected override EntityDataAccessor<bool> LandedData => s_landed;

    protected override bool IsSpooked => GetLastHurtByMob() != null;

    private protected override Bait Bait => s_bait;

    internal static void DefineData(ulong type) =>
        s_landed = SynchedEntityData.DefineId(type, EntityType.Animal, EntityDataSerializers.Boolean);

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(Health);
    }
}
