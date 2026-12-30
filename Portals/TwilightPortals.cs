using Arc.Api.Event.Lifecycle;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Portals;

internal static class TwilightPortals
{
    private const float Unbreakable = -1.0f;
    private const int Glow = 11;

    internal static TwilightPortalBlock Portal { get; private set; }

    internal static void Register()
    {
        Portal = TwilightRegistry.AddBlock("twilight_portal", new TwilightPortalBlock(),
            ArcBlockSettings.Of(Material.Portal).Strength(Unbreakable).Sounds(SoundType.Glass).Luminance(Glow)
                .NonOpaque());
        ServerTickEvents.EndWorldTick.Register(PortalLighter.Tick);
        ServerTickEvents.EndWorldTick.Register(PortalWaits.Tick);
    }
}
