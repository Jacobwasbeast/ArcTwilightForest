using ArcTwilightForest.Scepters;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class MagicDustProvider : ParticleProvider
{
    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        var particle = new MagicDustParticle(level, x, y, z);
        particle.SetColor(MagicDust.GetRed(@params[0]), MagicDust.GetGreen(@params[0]),
            MagicDust.GetBlue(@params[0]));
        return particle;
    }
}
