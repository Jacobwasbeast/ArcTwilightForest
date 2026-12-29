using System;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class CloudPuffParticle : Particle
{
    private const int LastFrame = 7;
    private const float Friction = 0.96f;
    private const double OldMotion = 0.1;
    private const float SizeFactor = 0.875f;
    private const float GrowthRate = 32.0f;
    private const float Shading = 0.3f;

    private readonly float _fullSize;

    internal CloudPuffParticle(Level level, double x, double y, double z, double xa, double ya, double za)
        : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd = Xd * OldMotion + xa;
        Yd = Yd * OldMotion + ya;
        Zd = Zd * OldMotion + za;
        float shade = 1.0f - Random.NextFloat() * Shading;
        SetColor(shade, shade, shade);
        _fullSize = Size * SizeFactor;
        Lifetime = (int)((int)(8.0 / (Random.NextDouble() * 0.8 + 0.3)) * 2.5f);
        HasPhysics = false;
        SetMiscTex(LastFrame);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        Size = _fullSize * Math.Clamp((Age + partialTicks) / Lifetime * GrowthRate, 0.0f, 1.0f);
        base.Render(buffer, camera, partialTicks, xa, ya, za, xa2, za2);
    }

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (Age++ >= Lifetime)
        {
            Remove();
            return;
        }

        SetMiscTex(Math.Max(LastFrame - Age * (LastFrame + 1) / Lifetime, 0));
        Move(Xd, Yd, Zd);
        Xd *= Friction;
        Yd *= Friction;
        Zd *= Friction;
    }
}
