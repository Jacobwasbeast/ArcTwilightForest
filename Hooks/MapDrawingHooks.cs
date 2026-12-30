using Arc;
using ArcTwilightForest.Rendering.Maps;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(MapInstance))]
public static class MapDrawingHooks
{
    [Inject("Draw", At.Return)]
    public static void Drawing(MapInstance self, Player player, ref CallbackInfo ci) => LandmarkIcons.Draw(self.Data);
}
