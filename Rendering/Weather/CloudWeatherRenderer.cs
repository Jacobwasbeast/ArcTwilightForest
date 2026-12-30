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
    private const int CycleTicks = 32;
    private const int SnowCycleTicks = 512;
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
        RainSheets.Begin(context);
        DrawAll(context, columns.All, CloudRain.Rain, s_rain);
        DrawAll(context, columns.All, CloudRain.Snow, s_snow);
        RainSheets.End(context);
    }

    private static void DrawAll(WorldRenderContext context, List<CloudColumn> columns, CloudRain falling,
        ResourceLocation texture)
    {
        bool isStarted = false;
        foreach (CloudColumn column in columns)
        {
            if (column.Falling != falling)
                continue;
            if (!isStarted)
                RainSheets.Start(texture);
            isStarted = true;
            Draw(context, column);
        }
    }

    private static void Draw(WorldRenderContext context, CloudColumn column)
    {
        Level level = context.World();
        float partialTick = context.TickDelta();
        int ticks = context.GameRenderer().TickCount;
        int seed = column.X * column.X * 3121 + column.X * 45238971 ^ column.Z * column.Z * 418711 + column.Z * 13761;
        s_random.SetSeed(seed);
        bool isRain = column.Falling == CloudRain.Rain;
        float shiftU = 0.0f;
        float shiftV;
        int height = Math.Clamp(Mth.Floor(context.CameraPosition().Y), column.Bottom, column.Top - 1);
        int light = level.GetLightColor(new BlockPos(column.X, height, column.Z), 0, -1);
        if (isRain)
        {
            int phase = ticks + seed & CycleTicks - 1;
            shiftV = (phase + partialTick) / CycleTicks * (3.0f + s_random.NextFloat());
        }
        else
        {
            float time = ticks + partialTick;
            shiftU = s_random.NextFloat() + time * 0.01f * (float)s_random.NextGaussian();
            shiftV = ((ticks & SnowCycleTicks - 1) + partialTick) / SnowCycleTicks + s_random.NextFloat()
                + time * 0.001f * (float)s_random.NextGaussian();
            light = (light * 3 + RainSheets.FullBright) / 4;
        }

        float nearness = RainSheets.GetNearness(column.X, column.Z, CloudColumns.Radius);
        float alpha = (nearness * (isRain ? 0.5f : 0.3f) + 0.5f) * column.Weather.StrengthAt(level, partialTick);
        Tesselator.GetInstance().Builder.SetColor(1.0f, 1.0f, 1.0f, alpha);
        RainSheets.Draw(column.X, column.Z, column.Bottom, column.Top, shiftU, shiftV, light);
    }
}
