using Arc.Api.Entity;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs;

internal sealed class AttributeBoost
{
    internal const int Add = 0;
    internal const int MultiplyBase = 1;
    internal const int MultiplyTotal = 2;

    private readonly Attribute _attribute;
    private readonly AttributeModifier _modifier;

    internal AttributeBoost(Attribute attribute, string name, double amount, int operation)
    {
        _attribute = attribute;
        _modifier = new AttributeModifier(AttributeModifierIds.Get(TwilightRegistry.Id(name)), amount, operation);
    }

    internal void Set(Mob mob, bool isActive)
    {
        AttributeInstance attribute = mob.GetAttribute(_attribute);
        if (attribute.HasModifier(_modifier) == isActive)
            return;
        if (isActive)
            attribute.AddModifier(new AttributeModifier(_modifier));
        else
            attribute.RemoveModifier(_modifier);
    }
}
