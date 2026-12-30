using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Combat;

internal static class FighterNames
{
    internal static string Of(Entity fighter)
    {
        string name = fighter.GetNetworkName();
        return name.Length > 0 ? name : MinecraftApp.Instance.GetEntityName(fighter.GetType(), -1);
    }
}
