using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Food;

public sealed class BerryItem : FoodItem
{
    private const int BerryNutrition = 1;
    private const float BerrySaturation = 0.4f;

    private readonly StackingEffect[] _effects;

    internal BerryItem(params StackingEffect[] effects) : base(BerryNutrition, BerrySaturation, false)
    {
        _effects = effects;
        SetIsFastFood();
    }

    public override void AddEatEffect(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        foreach (StackingEffect effect in _effects)
            effect.Apply(entity, level.Random);
    }
}
