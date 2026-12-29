using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public abstract class ForestMonster : Monster
{
    private const float StepVolume = 0.15f;

    protected ForestMonster(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.Width, Kind.Height);
    }

    internal abstract MobKind Kind { get; }

    protected virtual float StepPitch => 1.0f;

    public override ulong GetType() => Kind.GameType;

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override float GetVoicePitch() => base.GetVoicePitch() + Kind.Voice.PitchShift;

    public override void CauseFallDamage(float fallDistance, float damageMultiplier)
    {
        if (!Kind.IsFallProof)
            base.CauseFallDamage(fallDistance, damageMultiplier);
    }

    public override void PlayStepSound(BlockPos pos, Block block)
    {
        if (Kind.Voice.Step == null)
            base.PlayStepSound(pos, block);
        else
            PlaySound(Kind.Voice.Step, StepVolume, StepPitch);
    }

    protected void SetStats(double health, double speed, double attack)
    {
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(speed);
        GetAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(attack);
    }
}
