using System;
using System.Numerics;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Rendering.Weather;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Progression;

internal static class LockedWeather
{
    private const string Folder = "twilightforest:textures/environment/";
    private const int FastCycle = 32;
    private const int Cycle = 512;
    private const int AshCycle = 1024;

    private static readonly ResourceLocation[] s_textures =
    {
        new(Folder + "darkstream.png"), new(Folder + "mosquitoes.png"), new(Folder + "ashes.png"),
        new(Folder + "blizzard.png"), new(Folder + "bigrain.png")
    };
    private static readonly ResourceLocation s_sparkles = new(Folder + "sparkles.png");
    private static readonly Random s_random = new();

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(LockedArea.Tick);
        WorldRenderEvents.AfterTranslucent.Register(Render);
    }

    private static void Render(WorldRenderContext context)
    {
        if (LockedArea.All[context.PlayerId] is not { } area || area.Columns.Count == 0 && !area.HasSparkles)
            return;
        RainSheets.Begin(context);
        for (int kind = 0; kind < s_textures.Length; ++kind)
            DrawBiomes(context, area, (PenaltyKind)kind);
        if (area.HasSparkles)
            DrawSparkles(context, area);
        RainSheets.End(context);
    }

    private static void DrawBiomes(WorldRenderContext context, LockedArea area, PenaltyKind kind)
    {
        bool isStarted = false;
        foreach (LockedColumn column in area.Columns)
        {
            if (column.Kind != kind)
                continue;
            if (!isStarted)
                RainSheets.Start(s_textures[(int)kind]);
            isStarted = true;
            Draw(context, area, column);
        }
    }

    private static void Draw(WorldRenderContext context, LockedArea area, LockedColumn column)
    {
        int seed = Seed(column.X, column.Z);
        if (column.Kind == PenaltyKind.Darkness && s_random.NextBoolean())
            return;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        int ticks = context.GameRenderer().TickCount;
        float partialTick = context.TickDelta();
        float time = ticks + partialTick;
        float alpha = RainSheets.GetNearness(column.X, column.Z, area.Range) * 0.3f + 0.5f;
        float shade = 1.0f;
        float shiftU = 0.0f;
        float shiftV;
        int light = RainSheets.FullBright;
        switch (column.Kind)
        {
            case PenaltyKind.Frost:
                shiftU = Drift(time, 0.05f);
                shiftV = ((ticks & Cycle - 1) + partialTick) / Cycle + Drift(time, 0.0025f);
                break;
            case PenaltyKind.Hunger:
                shiftU = Drift(time, 0.03f);
                shiftV = Drift(time, 0.003f);
                builder.SetColor(s_random.NextFloat() * 0.3f, s_random.NextFloat() * 0.3f,
                    s_random.NextFloat() * 0.3f, 1.0f);
                break;
            case PenaltyKind.Fire:
                shiftU = Drift(time, 0.0025f);
                shiftV = Drift(time, 0.005f) - ((ticks & AshCycle - 1) + partialTick) / AshCycle;
                shade = s_random.NextFloat() * 0.2f + 0.8f;
                break;
            case PenaltyKind.Darkness:
                shiftV = Drift(time, 0.005f) - ((ticks & Cycle - 1) + partialTick) / Cycle;
                break;
            default:
                shiftV = ((ticks + seed & FastCycle - 1) + partialTick) / FastCycle * (3.0f + s_random.NextFloat());
                shiftU = s_random.NextFloat();
                shiftV += s_random.NextFloat();
                light = context.World().GetLightColor(new BlockPos(column.X, area.Y + area.Range, column.Z), 0, -1);
                break;
        }

        if (column.Kind != PenaltyKind.Hunger)
            builder.SetColor(shade, shade, shade, alpha);
        RainSheets.Draw(column.X, column.Z, Math.Max(area.Y, 0), area.Y + area.Width - 1, shiftU, shiftV, light);
    }

    private static void DrawSparkles(WorldRenderContext context, LockedArea area)
    {
        RainSheets.Start(s_sparkles);
        for (int stepZ = 0; stepZ < area.Width; ++stepZ)
        {
            for (int stepX = 0; stepX < area.Width; ++stepX)
            {
                uint heights = area.GetSparkles(stepX, stepZ);
                int bottom = area.Y;
                while (heights != 0)
                {
                    int gap = BitOperations.TrailingZeroCount(heights);
                    heights >>= gap;
                    int run = BitOperations.TrailingZeroCount(~heights);
                    DrawSparkle(context, area, area.X + stepX, area.Z + stepZ, bottom + gap, bottom + gap + run);
                    heights >>= run;
                    bottom += gap + run;
                }
            }
        }
    }

    private static void DrawSparkle(WorldRenderContext context, LockedArea area, int x, int z, int bottom, int top)
    {
        Seed(x, z);
        int ticks = context.GameRenderer().TickCount;
        float time = ticks + context.TickDelta();
        float shiftU = Drift(time, 0.02f);
        float shiftV = Drift(time, 0.02f) + ((ticks & Cycle - 1) + context.TickDelta()) / Cycle;
        float alpha = (RainSheets.GetNearness(x, z, area.Range) * 0.3f + 0.5f) * s_random.NextFloat();
        Tesselator.GetInstance().Builder.SetColor(1.0f, 1.0f, 1.0f, alpha);
        RainSheets.Draw(x, z, bottom, top, shiftU, shiftV, RainSheets.FullBright);
    }

    private static int Seed(int x, int z)
    {
        int seed = x * x * 3121 + x * 45238971 ^ z * z * 418711 + z * 13761;
        s_random.SetSeed(seed);
        return seed;
    }

    private static float Drift(float time, float pace) =>
        s_random.NextFloat() + time * pace * (float)s_random.NextGaussian();
}
