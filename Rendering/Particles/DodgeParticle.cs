using ConsolesForever.Client.Particles;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class DodgeParticle : NetherPortalParticle
{
    private const int ShortestLife = 10;
    private const float LifeSpread = 1.5f;

    internal DodgeParticle(Level level, double x, double y, double z, double xa, double ya, double za)
        : base(level, x, y, z, xa, ya, za) =>
        Lifetime = (int)(ShortestLife * (1.0f + Random.NextFloat() / LifeSpread));

    public override void Tick()
    {
        float progress = Age / (float)Lifetime;
        base.Tick();
        Y -= 1.0f - progress;
    }
}
