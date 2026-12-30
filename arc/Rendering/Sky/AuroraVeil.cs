using System;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Rendering.Critters;
using ArcTwilightForest.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Sky;

internal sealed class AuroraVeil
{
    private const float Ceiling = 288.0f;
    private const float FarthestReach = 1.6f;
    private const float FullPart = 0.7f;
    private const float Opacity = 0.5f;
    private const float SampleScale = 2.0f;
    private const float Curtain = 0.35f;
    private const float LayerFade = 0.65f;
    private const float ColorStretch = 1.0f / 512.0f;
    private const float ColorDrift = 720.0f / 24000.0f;
    private const int Layers = 8;
    private const int Steps = 16;
    private const int Sides = 16;
    private const int RowsPerTick = 4;
    private const float MostGlow = 60.0f;

    private static readonly float[] s_rings = { 0.0f, 0.35f, FullPart, 1.0f };
    private static readonly float[] s_ringAlpha = { 1.0f, 1.0f, 1.0f, 0.0f };

    private readonly AuroraSheet _sheet = new();
    private readonly float[] _greens = new float[s_rings.Length * Sides];
    private float _glow;
    private float _oldGlow;

    private bool IsHidden => _glow <= 0.0f && _oldGlow <= 0.0f;

    internal void Hide()
    {
        _glow = 0.0f;
        _oldGlow = 0.0f;
    }

    internal void Tick(Player player)
    {
        bool isGlacier = player.Level.GetBiome(new BlockPos(player)) is TwilightBiome { Kind: ForestBiome.Glacier };
        if (isGlacier && IsHidden)
            _sheet.Fill(player.X, player.Z, player.Level.GetGameTime());
        _oldGlow = _glow;
        _glow = Math.Clamp(_glow + (isGlacier ? 1.0f : -1.0f), 0.0f, MostGlow);
        if (IsHidden)
            return;
        for (int i = 0; i < RowsPerTick; ++i)
            _sheet.Advance(player.X, player.Z, player.Level.GetGameTime());
    }

    internal void Render(WorldRenderContext context)
    {
        if (IsHidden)
            return;
        float alpha = (_oldGlow + (_glow - _oldGlow) * context.TickDelta()) / MostGlow * Opacity;
        Vec3 camera = context.CameraPosition();
        float reach = context.GameRenderer().FogDistance * FarthestReach;
        Mix(camera, reach, context.World().GetGameTime());
        GlowingPass.Begin(1.0f);
        GlStateManager.DisableFog();
        GlStateManager.DisableLighting();
        _sheet.Bind(Minecraft.GetInstance().Textures);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        for (int layer = 0; layer < Layers; ++layer)
            DrawLayer(builder, camera, reach, layer, alpha * GetWeight(layer));
        builder.End();
        GlStateManager.EnableFog();
        GlowingPass.End(null);
    }

    private static float GetWeight(int layer)
    {
        int step = layer * Steps / Layers;
        float weight = 0.0f;
        for (int i = step; i < step + Steps / Layers; ++i)
            weight += i == 0 ? 1.0f : LayerFade * (Steps - i) / Steps;
        return weight * Opacity;
    }

    private static float GetX(int side) => Mth.Cos(side * MathF.Tau / Sides);

    private static float GetZ(int side) => Mth.Sin(side * MathF.Tau / Sides);

    private void Mix(Vec3 camera, float reach, long time)
    {
        for (int i = 0; i < _greens.Length; ++i)
        {
            float distance = s_rings[i / Sides] * reach * SampleScale;
            float noise = SimplexNoise.Sample((float)(camera.X + GetX(i % Sides) * distance) * ColorStretch,
                (float)(camera.Z + GetZ(i % Sides) * distance) * ColorStretch, time * ColorDrift);
            _greens[i] = Math.Clamp((noise + 1.0f) * 0.25f, 0.0f, 0.5f);
        }
    }

    private void DrawLayer(BufferBuilder builder, Vec3 camera, float reach, int layer, float alpha)
    {
        float spread = SampleScale * (1.0f + Curtain * layer / Layers) * reach / AuroraSheet.Width;
        float u = (float)(camera.X % AuroraSheet.Width) / AuroraSheet.Width;
        float v = (float)(camera.Z % AuroraSheet.Width) / AuroraSheet.Width;
        float y = Ceiling - (float)camera.Y;
        for (int ring = 0; ring < s_rings.Length - 1; ++ring)
        {
            for (int side = 0; side < Sides; ++side)
            {
                for (int corner = 0; corner < 4; ++corner)
                {
                    int across = (side + (corner is 1 or 2 ? 1 : 0)) % Sides;
                    int outward = ring + (corner is 2 or 3 ? 1 : 0);
                    float x = GetX(across) * s_rings[outward];
                    float z = GetZ(across) * s_rings[outward];
                    float green = _greens[outward * Sides + across];
                    builder.SetColor(0.0f, 0.5f + green, 1.0f - green, alpha * s_ringAlpha[outward]);
                    builder.VertexUV(x * reach, y, z * reach, u + x * spread, v + z * spread);
                }
            }
        }
    }
}
