using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Networking;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Rendering.Critters;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Progression;

internal static class GuardGlowView
{
    private const int SparkCount = 20;
    private const double SparkPace = 0.02;
    private const double Edge = 1.0 / 16.0;
    private const float TextureScale = 0.5f;
    private const float DriftU = 0.06f;
    private const float DriftV = 0.035f;
    private const int Corners = 4;

    private static readonly ResourceLocation s_texture = new("twilightforest:textures/entity/protectionbox.png");
    private static readonly List<GuardGlow> s_glows = new();

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(GuardNotice.Channel, (client, handler, buffer, sender) =>
            Show(client.LocalPlayers[handler.PlayerId]?.Level, buffer));
        ClientTickEvents.EndClientTick.Register(client => s_glows.RemoveAll(glow => !glow.Advance()));
        WorldRenderEvents.AfterTranslucent.Register(Render);
    }

    private static void Show(Level level, PacketByteBuf buffer)
    {
        if (level == null)
            return;
        BlockPos pos = buffer.ReadBlockPos();
        int count = buffer.ReadInt();
        for (int i = 0; i < count; ++i)
        {
            BoundingBox box = BoxPackets.Read(buffer);
            if (s_glows.Find(glow => glow.Covers(level, box)) is { } shown)
                shown.Renew();
            else
                s_glows.Add(new GuardGlow(level, box));
        }

        Random random = level.Random;
        for (int i = 0; i < SparkCount; ++i)
            level.AddParticle(GuardNotice.Spark, Scatter(random, pos.X), Scatter(random, pos.Y),
                Scatter(random, pos.Z), random.NextGaussian() * SparkPace, random.NextGaussian() * SparkPace,
                random.NextGaussian() * SparkPace, Array.Empty<int>());
    }

    private static double Scatter(Random random, int middle) =>
        middle + 0.5 + random.NextFloat() - random.NextFloat();

    private static void Render(WorldRenderContext context)
    {
        if (s_glows.Count == 0)
            return;
        Minecraft client = Minecraft.GetInstance();
        client.Textures.BindTexture(s_texture);
        GlStateManager.DisableLighting();
        Vec3 camera = context.CameraPosition();
        float time = context.GameRenderer().TickCount + context.TickDelta();
        foreach (GuardGlow glow in s_glows)
        {
            if (glow.Level != context.World())
                continue;
            GlowingPass.Begin(glow.Alpha);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef((float)(glow.Box.X0 - Edge - camera.X), (float)(glow.Box.Y0 - Edge - camera.Y),
                (float)(glow.Box.Z0 - Edge - camera.Z));
            Draw(glow.Box, -time * DriftU % 1.0f, -time * DriftV % 1.0f);
            GlStateManager.PopMatrix();
            GlowingPass.End(null);
        }
    }

    private static void Draw(BoundingBox box, float shiftU, float shiftV)
    {
        float width = (float)(box.GetXSpan() + Edge * 2.0);
        float height = (float)(box.GetYSpan() + Edge * 2.0);
        float depth = (float)(box.GetZSpan() + Edge * 2.0);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        for (int corner = 0; corner < Corners * 2; ++corner)
        {
            float side = corner / Corners;
            float across = corner % Corners is 1 or 2 ? 1.0f : 0.0f;
            float along = corner % Corners is 2 or 3 ? 1.0f : 0.0f;
            builder.VertexUV(side * width, along * height, across * depth, across * depth * TextureScale + shiftU,
                along * height * TextureScale + shiftV);
        }

        for (int corner = 0; corner < Corners * 2; ++corner)
        {
            float side = corner / Corners;
            float across = corner % Corners is 1 or 2 ? 1.0f : 0.0f;
            float along = corner % Corners is 2 or 3 ? 1.0f : 0.0f;
            builder.VertexUV(across * width, along * height, side * depth, across * width * TextureScale + shiftU,
                along * height * TextureScale + shiftV);
        }

        for (int corner = 0; corner < Corners * 2; ++corner)
        {
            float side = corner / Corners;
            float across = corner % Corners is 1 or 2 ? 1.0f : 0.0f;
            float along = corner % Corners is 2 or 3 ? 1.0f : 0.0f;
            builder.VertexUV(across * width, side * height, along * depth, across * width * TextureScale + shiftU,
                along * depth * TextureScale + shiftV);
        }

        builder.End();
    }
}
