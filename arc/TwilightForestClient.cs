using Arc;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Rendering;
using ArcTwilightForest.Rendering.Critters;
using ArcTwilightForest.Rendering.Jars;
using ArcTwilightForest.Rendering.Particles;

namespace ArcTwilightForest;

public sealed class TwilightForestClient : IClientModInitializer
{
    public void OnInitializeClient()
    {
        TwilightModels.Register();
        BlockLayers.Register();
        RuneTints.Register();
        LeafTints.Register();
        ItemLayers.Register();
        PulledItems.Register();
        ClientNotices.Register();
        CritterRendering.Register();
        JarRendering.Register();
        TwilightParticles.Register();
    }
}
