using ArcTwilightForest.Combat;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Projectiles;

public sealed class ThrownBlock : ForestProjectile
{
    internal const float Width = 1.0f;
    private const string BlockTag = "BlockState";
    private const float Damage = 6.0f;
    private const int Crumbs = 20;
    private const double CrumbSpread = 0.05;
    private const double CrumbLift = 0.2;

    private static EntityDataAccessor<int> s_block;

    public ThrownBlock(Level level) : base(level) => SetSize(Width, Width);

    internal ThrownBlock(Level level, LivingEntity owner, BlockState block) : base(level, owner)
    {
        SetSize(Width, Width);
        Block = block;
    }

    internal BlockState Block
    {
        get => ConsolesForever.Blocks.Block.StateById(EntityData.Get(s_block));
        private set => EntityData.Set(s_block, ConsolesForever.Blocks.Block.GetStateId(value), true);
    }

    internal static void DefineData() => s_block = SynchedEntityData.DefineId(
        TwilightProjectiles.ThrownBlockType.GetGameType(), EntityType.Entity, EntityDataSerializers.Int);

    public override ulong GetType() => TwilightProjectiles.ThrownBlockType.GetGameType();

    public override void DefineSynchedData()
    {
        base.DefineSynchedData();
        EntityData.Define(s_block, ConsolesForever.Blocks.Block.GetStateId(Blocks.Stone.DefaultBlockState));
    }

    public override void Tick()
    {
        if (IsPassenger())
            BaseTick();
        else
            base.Tick();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.Put(BlockTag, NbtUtils.WriteBlockState(Block));
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        if (NbtUtils.ReadBlockState(tag.GetCompound(BlockTag)) is { } block)
            Block = block;
    }

    protected override void HitBlock(HitResult wall) => Burst();

    protected override void HitEntity(Entity target)
    {
        if (Level.IsClientSide || target is not LivingEntity || target is Troll)
            return;
        target.Hurt(TwilightDamage.ThrownBlock, Damage);
        Burst();
    }

    protected override void ShowBurst()
    {
        int[] crumb = { EntityData.Get(s_block) };
        for (int i = 0; i < Crumbs; ++i)
            Level.AddParticle(ParticleType.ParticleBlockCrack, X, Y, Z, Random.NextGaussian() * CrumbSpread,
                Random.NextDouble() * CrumbLift, Random.NextGaussian() * CrumbSpread, crumb);
    }
}
