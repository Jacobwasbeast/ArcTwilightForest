using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Food;

internal sealed class MealEffect
{
    private readonly MobEffect _effect;
    private readonly int _ticks;
    private readonly float _chance;

    internal MealEffect(MobEffect effect, int ticks, float chance = 1.0f)
    {
        _effect = effect;
        _ticks = ticks;
        _chance = chance;
    }

    internal void Apply(LivingEntity eater, Random random)
    {
        if (random.NextFloat() < _chance)
            eater.AddEffect(new MobEffectInstance(_effect, _ticks, 0), null);
    }
}
