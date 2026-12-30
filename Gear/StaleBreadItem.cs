using ArcTwilightForest.Combat;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Gear;

public sealed class StaleBreadItem : SwordItem, ISourcedItem
{
    internal StaleBreadItem() : base(ItemTier.Wood)
    {
    }

    DamageSource ISourcedItem.GetSource(LivingEntity attacker) => ForestStrike.StaleSandwich(attacker);
}
