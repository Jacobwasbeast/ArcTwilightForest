using System;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Brain;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;

namespace ArcTwilightForest.Woods.Boats;

internal static class ChestBoatUse
{
    private const float SeatOffset = 0.15f;

    internal static bool OpensChest(Boat boat, Player player) =>
        player.IsSneaking() || boat.GetPassengers().Count > 0;

    internal static bool Open(Boat boat, Player player)
    {
        if (!PlayerPermissions.IsAllowedToInteract(player, boat))
            return false;
        if (boat.Level.IsClientSide)
            return true;
        player.OpenContainer(WoodBoats.GetChest(boat));
        PiglinAi.AngerNearbyPiglins(player, true);
        return true;
    }

    internal static void Seat(Boat boat, Entity passenger)
    {
        float turn = boat.YRot * MathF.PI / 180.0f;
        passenger.SetPos(passenger.X - MathF.Sin(turn) * SeatOffset, passenger.Y,
            passenger.Z + MathF.Cos(turn) * SeatOffset);
    }
}
