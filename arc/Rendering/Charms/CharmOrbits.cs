using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Charms;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Charms;

internal static class CharmOrbits
{
    private const double Distance = 0.75;
    private const float TicksPerRadian = 10.0f;
    private const double Scatter = 0.25;
    private const double SparkRise = 0.2;
    private const float FullLight = 240.0f;
    private const float Size = 0.5f;
    private const float HalfTurn = 180.0f;

    private static readonly List<CharmOrbit> s_orbits = new();
    private static readonly Random s_random = new();
    private static readonly int[] s_spark = new int[1];

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(CharmNotice.Channel, (client, handler, buffer, sender) =>
            Add(client, handler, buffer.ReadItemStack()));
        ClientTickEvents.EndClientTick.Register(client => Tick());
        WorldRenderEvents.AfterTranslucent.Register(Render);
    }

    private static void Add(Minecraft client, ClientPacketListener handler, ItemInstance charm)
    {
        foreach (var player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                s_orbits.Add(new CharmOrbit(player, charm));
    }

    private static void Tick()
    {
        for (int i = s_orbits.Count - 1; i >= 0; --i)
        {
            CharmOrbit orbit = s_orbits[i];
            if (!orbit.Advance())
            {
                s_orbits.RemoveAt(i);
                continue;
            }

            Vec3 place = Find(orbit, 1.0f);
            s_spark[0] = Item.GetId(orbit.Charm.GetItem());
            orbit.Player.Level.AddParticle(ParticleType.ParticleIconCrack, place.X + Spread(), place.Y + Spread(),
                place.Z + Spread(), 0.0, SparkRise, 0.0, s_spark);
        }
    }

    private static void Render(WorldRenderContext context)
    {
        if (s_orbits.Count == 0)
            return;
        Minecraft client = Minecraft.GetInstance();
        Vec3 camera = context.CameraPosition();
        foreach (CharmOrbit orbit in s_orbits)
        {
            if (orbit.Player.Level != context.World())
                continue;
            Vec3 place = Find(orbit, context.TickDelta());
            GlStateManager.PushMatrix();
            GlStateManager.Translatef((float)(place.X - camera.X), (float)(place.Y - camera.Y),
                (float)(place.Z - camera.Z));
            GlStateManager.Rotatef(HalfTurn - client.EntityRenderDispatcher.CameraYRot, 0.0f, 1.0f, 0.0f);
            GlStateManager.Rotatef(-client.EntityRenderDispatcher.CameraXRot, 1.0f, 0.0f, 0.0f);
            GlStateManager.Scalef(Size, Size, Size);
            GlStateManager.MultiTexCoord2f(FullLight, FullLight);
            client.ItemRenderer.RenderStatic(orbit.Charm, null, TransformType.None, 1.0f, false, null);
            GlStateManager.PopMatrix();
        }
    }

    private static Vec3 Find(CharmOrbit orbit, float partialTicks)
    {
        Player player = orbit.Player;
        double angle = (orbit.Age + partialTicks) / TicksPerRadian + Math.PI;
        return new Vec3(player.Xo + (player.X - player.Xo) * partialTicks + Math.Cos(angle) * Distance,
            player.Yo + (player.Y - player.Yo) * partialTicks + player.GetEyeHeight(),
            player.Zo + (player.Z - player.Zo) * partialTicks - Math.Sin(angle) * Distance);
    }

    private static double Spread() => Scatter * (s_random.NextDouble() - s_random.NextDouble());
}
