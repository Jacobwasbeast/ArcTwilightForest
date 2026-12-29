using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SnowParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int FullBright = 240 | 240 << 16;
    private const float Shrink = 0.75f;
    private const double OldMotion = 0.1;
    private const double NewMotion = 0.4;
    private const double Friction = 0.7;
    private const double Fall = 0.02;

    internal SnowParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd = Xd * OldMotion + xa * NewMotion;
        Yd = Yd * OldMotion + ya * NewMotion;
        Zd = Zd * OldMotion + za * NewMotion;
        SetColor(1.0f, 1.0f, 1.0f);
        Size *= Shrink;
        Lifetime = (int)(6.0 / (Random.NextDouble() * 0.8 + 0.6));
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
        if (Age++ >= Lifetime)
        {
            Remove();
            return;
        }

        Move(Xd, Yd, Zd);
        double friction = OnGround ? Friction * Friction : Friction;
        Xd *= friction;
        Yd = Yd * Friction - Fall;
        Zd *= friction;
    }
}
