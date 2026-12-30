using ConsolesForever.Client.Particles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class GuardSparkParticle : SuspendedTownParticle
{
    private const int Glint = 0x52;
    private const int FullBright = 0xF000F0;

    internal GuardSparkParticle(Level level, double x, double y, double z, double xa, double ya, double za)
        : base(level, x, y, z, xa, ya, za)
    {
        SetMiscTex(Glint);
        SetColor(1.0f, 1.0f, 1.0f);
    }

    public override int GetLightColor(float partialTick) => FullBright;
}
