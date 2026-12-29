using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers.Moves;

internal static class StraightAhead
{
    internal const float Boost = 1.4f;

    internal static float FindBoost(Player player) =>
        player.Level.IsClientSide && GearMotion.Of(player).IsStriding ? Boost : 1.0f;
}
