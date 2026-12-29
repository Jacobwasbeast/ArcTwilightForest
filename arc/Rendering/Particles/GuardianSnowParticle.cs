using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class GuardianSnowParticle : SnowParticle
{
    private const int ShortestLife = 10;
    private const int LifeSpread = 15;
    private const float Darkest = 0.75f;

    internal GuardianSnowParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, xa, ya, za, sprite)
    {
        Lifetime = ShortestLife + Random.NextInt(LifeSpread);
        float shade = Darkest + Random.NextFloat() * (1.0f - Darkest);
        SetColor(shade, shade, shade);
    }
}
