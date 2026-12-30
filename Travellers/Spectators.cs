using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers;

internal static class Spectators
{
    internal static bool Has(LivingEntity entity) => entity is Player player && player.IsSpectator();
}
