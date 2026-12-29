using Arc.Api.Client.Particles;
using ArcTwilightForest.Clouds;
using ArcTwilightForest.Critters;
using ArcTwilightForest.MagicWood;

namespace ArcTwilightForest.Rendering.Particles;

internal static class TwilightParticles
{
    internal static void Register()
    {
        ParticleFactoryRegistry factories = ParticleFactoryRegistry.Instance;
        factories.Register(TwilightCritters.Spark, sprites => new GlowProvider(sprites, false, false));
        factories.Register(TwilightCritters.WanderingSpark, sprites => new GlowProvider(sprites, true, true));
        factories.Register(TwilightCritters.RoamingSpark, sprites => new GlowProvider(sprites, true, false));
        factories.Register(CoreSparks.Log, sprites => new CoreProvider(sprites));
        factories.Register(CoreSparks.Sorted, sprites => new SortingProvider(sprites));
        factories.Register(CloudPuffs.Puff, new CloudPuffProvider());
    }
}
