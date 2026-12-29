using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Travellers.Moves;

internal static class WingGust
{
    private const int Puffs = 10;
    private const double Height = 1.2;
    private const double Behind = 1.0 / 3.0;
    private const double Spread = 0.25;
    private const double Drop = 0.5;

    internal static void Blow(Player player)
    {
        if (player.GetItemSlot(EquipmentSlot.Legs).GetItem() != TravellersGear.Wings)
            return;
        float turn = player.YBodyRot * Mth.DegToRad;
        double x = player.X + Mth.Sin(turn) * Behind;
        double z = player.Z - Mth.Cos(turn) * Behind;
        Random random = player.Level.Random;
        for (int i = 0; i < Puffs; ++i)
            player.Level.AddParticle(DoubleJump.Puff, x, player.Y + Height, z,
                (random.NextDouble() - 0.5) * Spread + player.Xd, player.Yd - (random.NextDouble() + 1.0) * Drop,
                (random.NextDouble() - 0.5) * Spread + player.Zd, null);
    }
}
