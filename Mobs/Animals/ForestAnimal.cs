using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Animals;

public abstract class ForestAnimal : Animal
{
    private const float StepVolume = 0.15f;

    protected ForestAnimal(Level level) : base(level)
    {
        FjDerivedCtorCalls();
        SetSize(Kind.Width, Kind.Height);
    }

    internal abstract MobKind Kind { get; }

    public override ulong GetType() => Kind.GameType;

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override AgableMob GetBreedOffspring(AgableMob partner) => null;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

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
            PlaySound(Kind.Voice.Step, StepVolume, 1.0f);
    }
}
