using ArcTwilightForest.Combat;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Projectiles;

public sealed class MoonwormShot : ForestProjectile
{
    private const float Speed = 1.5f;
    private const float PickRadius = 1.0f;
    private const int PainChance = 3;
    private const int SplatCount = 8;
    private const double SplatLift = 0.1;

    private static readonly int[] s_splat = new int[1];

    public MoonwormShot(Level level) : base(level)
    {
    }

    internal MoonwormShot(Level level, LivingEntity owner) : base(level, owner) =>
        ShootFromRotation(owner, owner.XRot, owner.YRot, 0.0f, Speed, 1.0f);

    public override ulong GetType() => TwilightProjectiles.MoonwormType.GetGameType();

    public override bool IsPickable() => true;

    public override float GetPickRadius() => PickRadius;

    protected override void HitBlock(HitResult wall)
    {
        if (Level.IsClientSide)
            return;
        BlockPos pos = wall.AsBlockPos.Relative(wall.Direction);
        if (CanSettle(pos, wall.Direction))
        {
            Level.SetBlockAndUpdate(pos,
                TwilightCritters.Moonworm.DefaultBlockState.SetValue(DirectionalBlock.Facing, wall.Direction));
            Level.PlaySound(null, pos, TwilightSounds.MoonwormSquish, SoundSource.Blocks, 1.0f, 1.0f,
                TwilightSounds.Range);
        }
        else
        {
            Squish();
        }

        Burst();
    }

    protected override void HitEntity(Entity target)
    {
        if (Level.IsClientSide)
            return;
        if (target is Player player && player.GetItemSlot(EquipmentSlot.Head).IsEmpty())
        {
            player.SetItemSlot(EquipmentSlot.Head, new ItemInstance(TwilightCritters.Moonworm));
        }
        else
        {
            target.Hurt(ForestStrike.Worm(this, GetOwner()), Random.NextInt(PainChance) == 0 ? 1.0f : 0.0f);
            Squish();
        }

        Burst();
    }

    protected override void ShowBurst()
    {
        s_splat[0] = Block.GetStateId(Blocks.SlimeBlock.DefaultBlockState);
        for (int i = 0; i < SplatCount; ++i)
            Level.AddParticle(ParticleType.ParticleBlockCrack, X, Y + SplatLift, Z, 0.0, 0.0, 0.0, s_splat);
    }

    private bool CanSettle(BlockPos pos, Direction facing)
    {
        Material material = Level.GetBlockState(pos).GetMaterial();
        return material.IsReplaceable() && material != Material.Fire && material != Material.Lava &&
               CritterBlock.CanSitOn(Level, pos, facing);
    }

    private void Squish()
    {
        SpawnAtLocation(new ItemInstance(TwilightCritters.Moonworm), 0.0f);
        Level.PlaySound(null, X, Y, Z, TwilightSounds.BugSquish, SoundSource.Neutral, 1.0f, 1.0f,
            TwilightSounds.Range);
    }
}
