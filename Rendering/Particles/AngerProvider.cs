using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;


namespace ArcTwilightForest.Rendering.Particles;

internal sealed class AngerProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal AngerProvider(ISpriteProvider sprites) => _sprites = sprites;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params) => new AngerParticle(level, x, y, z, _sprites.GetSprite(level.Random));
}
