using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Charms;

internal sealed class CharmOrbit
{
    private const int LongestAge = 200;

    internal CharmOrbit(Player player, ItemInstance charm)
    {
        Player = player;
        Charm = charm;
    }

    internal Player Player { get; }
    internal ItemInstance Charm { get; }
    internal int Age { get; private set; }

    internal bool Advance() => ++Age <= LongestAge && !Player.Removed && Player.IsAlive() && !Player.IsInvisible();
}
