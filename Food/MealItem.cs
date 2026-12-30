using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Food;

public sealed class MealItem : FoodItem
{
    private readonly MealEffect[] _effects;

    internal MealItem(int nutrition, float saturation, params MealEffect[] effects) : base(nutrition, saturation,
        false)
    {
        _effects = effects;
    }

    internal Item Dish { get; init; }
    internal Rarity Rarity { get; init; } = Rarity.Common;

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity;

    public override void AddEatEffect(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        foreach (MealEffect effect in _effects)
            effect.Apply(entity, level.Random);
    }

    public override ItemInstance FinishUsingItem(ItemInstance itemInstance, Level level, LivingEntity entity)
    {
        ItemInstance left = base.FinishUsingItem(itemInstance, level, entity);
        bool isKept = Dish == null || entity is Player { Abilities.Instabuild: true };
        return isKept ? left : new ItemInstance(Dish);
    }
}
