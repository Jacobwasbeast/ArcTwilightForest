using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers;

internal static class FrugalMovement
{
    private const float Share = 0.5f;

    internal static float FindShare(Player player) => Upgrades.EfficientEater.IsWorking(player) ? Share : 1.0f;
}
