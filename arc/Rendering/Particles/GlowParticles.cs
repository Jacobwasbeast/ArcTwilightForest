using Arc.Api.Client.Particles;
using ArcTwilightForest.Critters;

namespace ArcTwilightForest.Rendering.Particles;

internal static class GlowParticles
{
    internal static void Register()
    {
        ParticleFactoryRegistry factories = ParticleFactoryRegistry.Instance;
        factories.Register(TwilightCritters.Spark, sprites => new GlowProvider(sprites, false, false));
        factories.Register(TwilightCritters.WanderingSpark, sprites => new GlowProvider(sprites, true, true));
        factories.Register(TwilightCritters.RoamingSpark, sprites => new GlowProvider(sprites, true, false));
    }
}
