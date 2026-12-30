using System;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class GlowParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int FullBright = 0xF000F0;
    private const int DarkestSky = 12;
    private const int ExtraLife = 21;
    private const float ColourRange = 0.25f;

    private readonly int _halfLife;
    private readonly bool _needsSky;

    internal GlowParticle(Level level, double x, double y, double z, TextureAtlasSprite sprite, int life,
        bool needsSky) : base(level, x, y, z)
    {
        Red = 0.5f + Random.NextFloat() * ColourRange;
        Green = 0.85f - Random.NextFloat() * ColourRange;
        Blue = 0.0f;
        Size = 2.0f + Random.NextFloat();
        Lifetime = life + Random.NextInt(ExtraLife);
        _halfLife = Lifetime / 2;
        _needsSky = needsSky;
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => FullBright;

    public override void Tick()
    {
        if (_needsSky && Level.GetBrightness(LightLayerVariety.Sky, new BlockPos(X, Y, Z)) <= DarkestSky)
            Remove();
        base.Tick();
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        int left = Lifetime - Age;
        Alpha = left <= _halfLife ? (float)left / _halfLife : Math.Max(0.0f, 2.0f - (float)left / _halfLife);
        base.Render(buffer, camera, partialTicks, xa, ya, za, xa2, za2);
    }
}
