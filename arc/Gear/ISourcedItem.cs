using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

namespace ArcTwilightForest.Gear;

internal interface ISourcedItem
{
    DamageSource GetSource(LivingEntity attacker);
}
