using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class AnnihilateParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int FullBright = 240 | 240 << 16;
    private const float Growth = 0.75f * 0.75f;
    private const double OldMotion = 0.1;
    private const double NewMotion = 0.4;
    private const double Friction = 0.96;
    private const double GroundFriction = 0.7;
    private const float Shrink = 0.97f;
    private const float Darken = 0.985f;
    private const float SmallestSize = 0.4f;

    internal AnnihilateParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd = Xd * OldMotion + xa * NewMotion;
        Yd = Yd * OldMotion + ya * NewMotion;
        Zd = Zd * OldMotion + za * NewMotion;
        SetColor(1.0f, 1.0f, 1.0f);
        Size *= Growth;
        Lifetime = (int)(60.0 / (Random.NextDouble() * 0.8 + 0.6) * 0.75);
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => FullBright;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        Size *= Shrink;
        if (Age++ >= Lifetime || Size < SmallestSize)
        {
            Remove();
            return;
        }

        Move(Xd, Yd, Zd);
        double friction = OnGround ? Friction * GroundFriction : Friction;
        Xd *= friction;
        Yd *= Friction;
        Zd *= friction;
        SetColor(Red * Darken, Green * Darken, Blue * Darken);
    }
}
