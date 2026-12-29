using System;
using Arc.Api.Client.Networking;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Scepters;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Scepters;

internal static class LifeTrailView
{
    private const double DotsPerBlock = 3.0;
    private const double HandSide = 0.35;
    private const double HandReach = 0.8;
    private const double HandDrop = 0.45;
    private const double ViewSide = 0.4;
    private const double ViewReach = 0.7;
    private const double ViewDrop = 0.2;
    private const double DegToRad = Math.PI / 180.0;

    private static readonly int s_colour = MagicDust.Pack(1.0f, 0.5f, 0.5f);

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(LifeTrail.Channel, (client, handler, buffer, sender) =>
        {
            int user = buffer.ReadVarInt();
            var end = new Vector3d(buffer.ReadDouble(), buffer.ReadDouble(), buffer.ReadDouble());
            foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            {
                if (player == null || player.PacketListener != handler)
                    continue;
                if (player.Level.GetEntity(user) is LivingEntity living)
                    Draw(living, end);
                return;
            }
        });
    }

    private static void Draw(LivingEntity user, Vector3d end)
    {
        Vector3d hand = FindHand(user);
        Vector3d way = end - hand;
        double dots = way.Length * DotsPerBlock;
        for (int i = 0; i <= dots; ++i)
        {
            Vector3d dot = hand + way * (i / dots);
            MagicDust.Add(user.Level, dot.X, dot.Y, dot.Z, s_colour);
        }
    }

    private static Vector3d FindHand(LivingEntity user)
    {
        double side = user.GetMainHandItem().GetItem() is LifeScepterItem ? 1.0 : -1.0;
        var eye = new Vector3d(user.X, user.Y + user.GetEyeHeight(), user.Z);
        bool isFirstPerson = user is LocalPlayer player && player.GetThirdPersonView(false) == 0;
        double yaw = (isFirstPerson ? user.YRot : user.YBodyRot) * DegToRad;
        var right = new Vector3d(-Math.Cos(yaw), 0.0, -Math.Sin(yaw));
        if (!isFirstPerson)
            return eye + right * (side * HandSide) + new Vector3d(-Math.Sin(yaw), 0.0, Math.Cos(yaw)) * HandReach +
                   new Vector3d(0.0, -HandDrop, 0.0);
        Vec3 look = user.GetViewVector(1.0f);
        return eye + right * (side * ViewSide) + new Vector3d(look.X, look.Y, look.Z) * ViewReach +
               new Vector3d(0.0, -ViewDrop, 0.0);
    }
}
