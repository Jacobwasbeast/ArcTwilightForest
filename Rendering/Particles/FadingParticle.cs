using System;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal abstract class FadingParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int BrightestBlock = 240;
    private const int LightMask = 0xFF;
    private const int SkyMask = 0xFF0000;
    private const float FadeSpeed = 1.35f;

    protected FadingParticle(Level level, double x, double y, double z, TextureAtlasSprite sprite)
        : base(level, x, y, z)
    {
        HasPhysics = false;
        Alpha = 0.0f;
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks)
    {
        float part = Math.Clamp((Age + partialTicks) / Lifetime, 0.0f, 1.0f);
        int light = base.GetLightColor(partialTicks);
        return light & SkyMask | Math.Min((light & LightMask) + (int)(part * BrightestBlock), BrightestBlock);
    }

    public override void Tick()
    {
        base.Tick();
        Alpha = Math.Min((float)Age / Lifetime * FadeSpeed, 1.0f);
    }
}
