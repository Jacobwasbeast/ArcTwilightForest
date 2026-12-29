using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers.Moves;

internal static class GradualGlide
{
    private const double KeptSpeed = 5.0 / 6.0;
    private const double Gravity = 0.08;

    internal static bool IsGliding(Player player, double fallSpeed) =>
        fallSpeed > 0.0 && player.IsSneaking() && !player.OnGround && !player.IsFallFlying() && !player.IsInWater() &&
        !player.IsInLava() && !player.Abilities.Flying && Upgrades.GradualGlide.IsWorking(player);

    internal static void Slow(Player player)
    {
        if (!IsGliding(player, -player.Yd))
            return;
        player.Yd *= KeptSpeed;
        Soften(player, player.Yd);
    }

    internal static void Soften(Player player, double fallSpeed) =>
        player.FallDistance = (float)(fallSpeed * fallSpeed / (2.0 * Gravity));
}
