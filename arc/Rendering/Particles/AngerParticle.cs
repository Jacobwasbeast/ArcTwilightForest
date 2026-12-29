using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Levels;


namespace ArcTwilightForest.Rendering.Particles;

internal sealed class AngerParticle : Particle
{
    private const int ItemAtlas = 2;
    private const float Growth = 1.125f;
    private const double FirstRise = 0.05;
    private const double Friction = 0.86;
    private const double GroundFriction = 0.7;
    private const int Ticks = 10;

    internal AngerParticle(Level level, double x, double y, double z, TextureAtlasSprite sprite)
        : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd *= 0.01;
        Yd = Yd * 0.01 + FirstRise;
        Zd *= 0.01;
        Size *= Growth;
        Lifetime = Ticks;
        SetColor(1.0f, 1.0f, 1.0f);
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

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

        Move(Xd, Yd, Zd);
        double friction = OnGround ? Friction * GroundFriction : Friction;
        Xd *= friction;
        Yd *= Friction;
        Zd *= friction;
    }
}
