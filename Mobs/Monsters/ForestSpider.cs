using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public abstract class ForestSpider : Spider
{
    private const float StepVolume = 0.15f;

    protected ForestSpider(Level level) : base(level) => SetSize(Kind.Width, Kind.Height);

    internal abstract MobKind Kind { get; }

    public override ulong GetType() => Kind.GameType;

    public override ResourceLocation GetDefaultLootTable() => Kind.Loot;

    public override SoundEvent GetAmbientSound() => Kind.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => Kind.Voice.Hurt;

    public override SoundEvent GetDeathSound() => Kind.Voice.Death;

    public override float GetVoicePitch() => base.GetVoicePitch() + Kind.Voice.PitchShift;

    public override void PlayStepSound(BlockPos pos, Block block) => PlaySound(Kind.Voice.Step, StepVolume, 1.0f);

    protected void SetStats(double health, double speed, double attack)
    {
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(health);
        GetAttribute(SharedMonsterAttributes.MovementSpeed).SetBaseValue(speed);
        GetAttribute(SharedMonsterAttributes.AttackDamage).SetBaseValue(attack);
    }
}
