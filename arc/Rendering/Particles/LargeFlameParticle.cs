using ConsolesForever.Client.Particles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class LargeFlameParticle : FlameParticle
{
    private const float Growth = 5.0f;
    private const double Lift = 0.004;

    internal LargeFlameParticle(Level level, double x, double y, double z, double xa, double ya, double za)
        : base(level, x, y, z, xa, ya, za)
    {
        OriginalSize *= Growth;
        HasPhysics = false;
    }

    public override void Tick()
    {
        Yd += Lift;
        base.Tick();
    }
}
