using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Particles.Smoke;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class WingPuffProvider : ParticleProvider
{
    private const float Scale = 0.5f;

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        var puff = new ExplodeParticle(level, x, y, z, xa, ya, za);
        puff.Size *= Scale;
        return puff;
    }
}
