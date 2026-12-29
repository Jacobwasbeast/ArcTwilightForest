using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class MazeSlime : Slime
{
    private const int HealthFactor = 3;
    private const int Reward = 3;
    private const float Volume = 0.1f;

    public MazeSlime(Level level) : base(level)
    {
    }

    public override ulong GetType() => TwilightMonsters.MazeSlime.GameType;

    public override ResourceLocation GetDefaultLootTable() =>
        IsTiny() ? TwilightMonsters.MazeSlime.Loot : TwilightMonsters.LargeMazeSlimeLoot;

    public override void SetSize(int size, bool reset)
    {
        base.SetSize(size, reset);
        GetAttribute(SharedMonsterAttributes.MaxHealth).SetBaseValue(size * size * HealthFactor);
        if (reset)
            SetHealth(GetMaxHealth());
        ExperienceReward = size + Reward;
    }

    public override Slime CreateChild() => new MazeSlime(Level);

    public override bool IsDealsDamage() => true;

    public override ParticleType GetParticleType() => TwilightMonsters.MazestoneDust;

    public override float GetSoundVolume() => Volume * GetSize();

    public override SoundEvent GetHurtSound(DamageSource source) => Voice.Hurt;

    public override SoundEvent GetDeathSound() => Voice.Death;

    public override SoundEvent GetSquishSound() => Voice.Step;

    public override SoundEvent GetJumpSound() => Voice.Step;

    public override bool CheckSpawnRules()
    {
        return Level.GetDifficulty() != Difficulty.Peaceful && SpawnRules.IsOnSpawnableGround(this) &&
               SpawnRules.IsDark(this, SpawnRules.NightLight);
    }

    private MobVoice Voice => IsTiny() ? TwilightMonsters.TinyMazeSlimeVoice : TwilightMonsters.MazeSlime.Voice;
}
