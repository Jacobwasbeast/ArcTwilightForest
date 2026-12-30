using ConsolesForever.Client.Particles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class MagicDustParticle : SpellParticle
{
    private const int FullBright = 0xF000F0;

    internal MagicDustParticle(Level level, double x, double y, double z) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
    }

    public override int GetLightColor(float partialTicks) => FullBright;
}
