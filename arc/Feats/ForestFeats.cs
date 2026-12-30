using Arc.Api.Event.Lifecycle;
using ArcTwilightForest.Flasks;

namespace ArcTwilightForest.Feats;

internal static class ForestFeats
{
    internal static void Register()
    {
        var page = new FeatPage("forest", "twilight_portal_miniature_structure");
        ProgressFeats.Register(page);
        WanderFeats.Register(page);
        GearFeats.Register(page);
        FeatLog.Register();
        FlaskStreak.Register();
        DefeatClues.Register();
        ServerTickEvents.EndWorldTick.Register(FeatWatch.Tick);
    }
}
