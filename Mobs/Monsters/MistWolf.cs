using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Monsters;

public sealed class MistWolf : HostileWolf
{
    private const double Health = 30.0;
    private const double Pace = 0.3;
    private const double Bite = 6.0;
    private const int BlindTicks = 140;
    private const int LongBlindTicks = 300;

    public MistWolf(Level level) : base(level)
    {
    }

    internal override MobKind Kind => TwilightMonsters.MistWolf;

    private protected override SoundEvent TargetSound => TwilightMonsters.MistWolfTarget;

    public override void RegisterAttributes()
    {
        base.RegisterAttributes();
        SetStats(Health, Pace, Bite);
    }

    public override bool DoHurtTarget(Entity target)
    {
        if (!base.DoHurtTarget(target))
            return false;
        Difficulty difficulty = Level.GetDifficulty();
        if (target is LivingEntity victim && difficulty != Difficulty.Easy &&
            Level.GetRawBrightness(new BlockPos(this)) == 0)
            victim.AddEffect(new MobEffectInstance(MobEffects.Blindness,
                difficulty == Difficulty.Hard ? LongBlindTicks : BlindTicks), null);
        return true;
    }
}
