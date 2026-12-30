using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class IceBeamParticle : SnowParticle
{
    private const float BeamSize = 0.75f;
    private const int BeamLife = 50;
    private const double Drag = 0.96;
    private const double GroundDrag = 0.7;

    internal IceBeamParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, xa, ya, za, sprite)
    {
        Size *= BeamSize;
        Lifetime = BeamLife;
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

        Move(Xd, Yd, Zd);
        double sideways = OnGround ? Drag * GroundDrag : Drag;
        Xd *= sideways;
        Yd *= Drag;
        Zd *= sideways;
    }
}
