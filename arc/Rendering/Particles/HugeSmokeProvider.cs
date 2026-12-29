using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Particles.Smoke;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class HugeSmokeProvider : ParticleProvider
{
    private const float Scale = 4.0f;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        return new SmokeParticle(level, x, y, z, xa, ya, za, Scale);
    }
}
