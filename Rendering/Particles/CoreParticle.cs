using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class CoreParticle : FadingParticle
{
    private const double RiseSpeed = 0.02;
    private const float ShortestLife = 8.0f;
    private const int ExtraLife = 4;

    private readonly float _fullSize;

    internal CoreParticle(Level level, double x, double y, double z, TextureAtlasSprite sprite)
        : base(level, x, y, z, sprite)
    {
        Yd = RiseSpeed;
        Lifetime = (int)(ShortestLife / (Random.NextFloat() * 0.8f + 0.2f)) + ExtraLife;
        _fullSize = Random.NextFloat() + 1.0f;
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        float part = (Age + partialTicks) / Lifetime;
        Size = _fullSize * (1.0f - part * part * 0.5f);
        base.Render(buffer, camera, partialTicks, xa, ya, za, xa2, za2);
    }
}
