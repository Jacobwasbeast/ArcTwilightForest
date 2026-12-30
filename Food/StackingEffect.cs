using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Food;

internal sealed class StackingEffect
{
    private const int TicksPerSecond = 20;

    private readonly MobEffect _effect;
    private readonly int _ticks;
    private readonly float _chance;

    internal StackingEffect(MobEffect effect, int seconds, float chance)
    {
        _effect = effect;
        _ticks = seconds * TicksPerSecond;
        _chance = chance;
    }

    internal void Apply(LivingEntity eater, Random random)
    {
        if (_chance < random.NextFloat())
            return;
        MobEffectInstance active = eater.GetEffect(_effect);
        int remaining = active == null ? 0 : active.Duration;
        eater.AddEffect(new MobEffectInstance(_effect, remaining + _ticks, 0), null);
    }
}
