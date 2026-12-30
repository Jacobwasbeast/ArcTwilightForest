using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class CoreProvider : ParticleProvider
{
    private readonly ISpriteProvider _sprites;

    internal CoreProvider(ISpriteProvider sprites) => _sprites = sprites;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double red,
        double green, double blue, int[] @params)
    {
        var particle = new CoreParticle(level, x, y, z, _sprites.GetSprite(level.Random));
        particle.SetColor((float)red, (float)green, (float)blue);
        return particle;
    }
}
