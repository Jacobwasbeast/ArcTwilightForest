using Arc.Api.Client.Particles;
using ConsolesForever.Client.Particles;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class GlowProvider : ParticleProvider
{
    private const int StillLife = 10;
    private const int RoamingLife = 30;
    private const double SideSpeed = 0.39;
    private const double FallSpeed = 0.025;

    private readonly ISpriteProvider _sprites;
    private readonly bool _roams;
    private readonly bool _needsSky;

    internal GlowProvider(ISpriteProvider sprites, bool roams, bool needsSky)
    {
        _sprites = sprites;
        _roams = roams;
        _needsSky = needsSky;
    }

    public override Particle CreateParticle(ParticleTypeId type, Level level, double x, double y, double z, double xa,
        double ya, double za, int[] @params)
    {
        Random random = level.Random;
        var particle = new GlowParticle(level, x, y, z, _sprites.GetSprite(random), _roams ? RoamingLife : StillLife,
            _needsSky);
        if (!_roams)
            return particle;
        particle.Xd = Drift(random);
        particle.Yd = -FallSpeed * random.NextFloat() * random.NextFloat();
        particle.Zd = Drift(random);
        return particle;
    }

    private static double Drift(Random random)
    {
        return (random.NextBoolean() ? -SideSpeed : SideSpeed) * random.NextFloat() * random.NextFloat();
    }
}
