using Arc.Api.Entity.Event;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Ominous;

internal static class TwilightOminous
{
    private const int FireLight = 15;

    internal static OminousFireBlock Fire { get; private set; }

    internal static void Register()
    {
        Fire = TwilightRegistry.AddBlock("ominous_fire", new OminousFireBlock(),
            ArcBlockSettings.Of(Material.Fire).BreakInstantly().Luminance(FireLight).Sounds(SoundType.Cloth));
        ZombieRemains.Register();
        ServerLivingEntityEvents.AllowDeath.Register(UndeadChange.AllowDeath);
    }
}
