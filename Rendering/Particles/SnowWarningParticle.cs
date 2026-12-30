using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SnowWarningParticle : SnowParticle
{
    private const double ExtraFall = 0.02;

    internal SnowWarningParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite, int lifetime) : base(level, x, y, z, xa, ya, za, sprite) => Lifetime = lifetime;

    public override void Tick()
    {
        base.Tick();
        Yd -= ExtraFall;
    }
}
