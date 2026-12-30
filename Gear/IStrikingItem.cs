using ConsolesForever.Entities;

namespace ArcTwilightForest.Gear;

internal interface IStrikingItem
{
    float Strengthen(LivingEntity attacker, LivingEntity target, float damage);
}
