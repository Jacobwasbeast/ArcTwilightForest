using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Clouds;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Weather;

internal static class CloudWeatherRenderer
{
    private const int GridWidth = 32;
    private const int GridCenter = 16;
    private const int NormalBlendSource = 4;
    private const int NormalBlendTarget = 5;
    private const int Greater = 4;
    private const float FaintestPixel = 0.01f;
    private const float TextureRate = 0.25f;
    private const int CycleTicks = 32;
    private const int SnowCycleTicks = 512;
    private const int FullBright = 0xF000F0;
    private static readonly ResourceLocation s_rain = new(TextureName.EnvironmentRain);
    private static readonly ResourceLocation s_snow = new(TextureName.EnvironmentSnow);
    private static readonly Dictionary<int, CloudColumns> s_columns = new();
    private static readonly Random s_random = new();

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(Tick);
        WorldRenderEvents.AfterTranslucent.Register(Render);
    }

    private static void Tick(Minecraft client)
    {
        foreach (var player in client.LocalPlayers)
        {
            if (player?.Level == null)
                continue;
            if (!s_columns.TryGetValue(player.UserIndex, out CloudColumns columns))
                s_columns.Add(player.UserIndex, columns = new CloudColumns());
            columns.Tick(player.Level, player);
            CloudSplashes.Tick(client, player, columns.All);
        }
    }

    private static void Render(WorldRenderContext context)
    {
        if (!s_columns.TryGetValue(context.PlayerId, out CloudColumns columns) || columns.All.Count == 0)
            return;
        GameRenderer renderer = context.GameRenderer();
        float partialTick = context.TickDelta();
        renderer.TurnOnLightLayer(partialTick);
        GlStateManager.DisableCull();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(NormalBlendSource, NormalBlendTarget);
        GlStateManager.AlphaFunc(Greater, FaintestPixel);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        DrawAll(context, renderer, columns.All, CloudRain.Rain, s_rain);
        DrawAll(context, renderer, columns.All, CloudRain.Snow, s_snow);
        GlStateManager.EnableCull();
        GlStateManager.DisableBlend();
        renderer.TurnOffLightLayer(partialTick);
    }

    private static void DrawAll(WorldRenderContext context, GameRenderer renderer, List<CloudColumn> columns,
        CloudRain falling, ResourceLocation texture)
    {
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        Entity camera = renderer.GetCamera();
        float partialTick = context.TickDelta();
        double cameraX = Mth.Lerp(camera.XOld, camera.X, partialTick);
        double cameraY = Mth.Lerp(camera.YOld, camera.Y, partialTick);
        double cameraZ = Mth.Lerp(camera.ZOld, camera.Z, partialTick);
        bool isDrawing = false;
        foreach (CloudColumn column in columns)
        {
            if (column.Falling != falling)
                continue;
            if (!isDrawing)
            {
                renderer.Minecraft.Textures.BindTexture(texture);
                builder.Begin();
                isDrawing = true;
            }

            float strength = column.Weather.StrengthAt(context.World(), partialTick);
            Draw(builder, renderer, context.World(), column, strength, cameraX, cameraY, cameraZ, partialTick);
        }

        if (isDrawing)
            builder.End();
        builder.Offset(0.0f, 0.0f, 0.0f);
    }

    private static void Draw(BufferBuilder builder, GameRenderer renderer, Level level, CloudColumn column,
        float strength, double cameraX, double cameraY, double cameraZ, float partialTick)
    {
        int gridX = Math.Clamp(column.X - Mth.Floor(cameraX) + GridCenter, 0, GridWidth - 1);
        int gridZ = Math.Clamp(column.Z - Mth.Floor(cameraZ) + GridCenter, 0, GridWidth - 1);
        float halfX = renderer.RainSizeX[gridZ * GridWidth + gridX] * 0.5f;
        float halfZ = renderer.RainSizeZ[gridZ * GridWidth + gridX] * 0.5f;
        int seed = column.X * column.X * 3121 + column.X * 45238971 ^ column.Z * column.Z * 418711 + column.Z * 13761;
        s_random.SetSeed(seed);
        bool isRain = column.Falling == CloudRain.Rain;
        float shiftU = 0.0f;
        float shiftV;
        int light = level.GetLightColor(new BlockPos(column.X, Math.Clamp(Mth.Floor(cameraY), column.Bottom,
            column.Top - 1), column.Z), 0, -1);
        if (isRain)
        {
            int phase = renderer.TickCount + seed & CycleTicks - 1;
            shiftV = (phase + partialTick) / CycleTicks * (3.0f + s_random.NextFloat());
        }
        else
        {
            float time = renderer.TickCount + partialTick;
            shiftU = s_random.NextFloat() + time * 0.01f * (float)s_random.NextGaussian();
            shiftV = ((renderer.TickCount & SnowCycleTicks - 1) + partialTick) / SnowCycleTicks + s_random.NextFloat()
                + time * 0.001f * (float)s_random.NextGaussian();
            light = (light * 3 + FullBright) / 4;
        }

        float x = (float)(column.X + 0.5 - cameraX);
        float z = (float)(column.Z + 0.5 - cameraZ);
        float distance = MathF.Sqrt(x * x + z * z) / CloudColumns.Radius;
        float alpha = Math.Max((1.0f - distance * distance) * (isRain ? 0.5f : 0.3f) + 0.5f, 0.0f) * strength;
        float bottom = (float)(column.Bottom - cameraY);
        float top = (float)(column.Top - cameraY);
        float lowV = column.Bottom * TextureRate + shiftV;
        float highV = column.Top * TextureRate + shiftV;
        builder.Tex2(light);
        builder.SetColor(1.0f, 1.0f, 1.0f, alpha);
        builder.VertexUV(x - halfX, bottom, z - halfZ, shiftU, lowV);
        builder.VertexUV(x + halfX, bottom, z + halfZ, 1.0f + shiftU, lowV);
        builder.VertexUV(x + halfX, top, z + halfZ, 1.0f + shiftU, highV);
        builder.VertexUV(x - halfX, top, z - halfZ, shiftU, highV);
    }
}
