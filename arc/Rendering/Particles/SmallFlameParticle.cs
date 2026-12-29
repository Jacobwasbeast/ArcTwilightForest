using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SmallFlameParticle : FlameParticle
{
    private const int ItemAtlas = 2;
    private const float Shrink = 0.5f;

    internal SmallFlameParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, xa, ya, za)
    {
        OriginalSize *= Shrink;
        Sprite = sprite;
    }

    public override ulong GetType() => Sprite == null ? base.GetType() : ParticleKind.Particle;

    public override int GetParticleTexture() => Sprite == null ? base.GetParticleTexture() : ItemAtlas;
}
