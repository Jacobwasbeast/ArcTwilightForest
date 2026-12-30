using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class TrapBeamParticle : Particle
{
    private const int ItemAtlas = 2;
    private const float Magnified = 2.25f;
    private const float Growth = 32.0f;
    private const double LifeFactor = 10.0;
    private const float Brightest = 0.4f;

    private readonly double _x;
    private readonly double _y;
    private readonly double _z;
    private readonly float _fullSize;

    internal TrapBeamParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x + xa, y + ya, z + za, 0.0, 0.0, 0.0)
    {
        _x = x;
        _y = y;
        _z = z;
        Xd = xa;
        Yd = ya;
        Zd = za;
        float brightness = Random.NextFloat() * Brightest;
        SetColor(1.0f, Tint(brightness), Tint(brightness));
        _fullSize = Size * Magnified;
        Lifetime = (int)(LifeFactor / (Random.NextDouble() * 0.8 + 0.2));
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override void Render(BufferBuilder builder, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        Size = _fullSize * Mth.Clamp((Age + partialTicks) / Lifetime * Growth, 0.0f, 1.0f);
        base.Render(builder, camera, partialTicks, xa, ya, za, xa2, za2);
    }

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        double left = 1.0 - (double)Age / Lifetime;
        SetPos(_x + Xd * left, _y + Yd * left, _z + Zd * left);
        if (Age++ >= Lifetime)
            Remove();
    }

    private float Tint(float brightness) => (Random.NextFloat() * 0.2f + 0.8f) * brightness;
}
