using Arc;
using ArcTwilightForest.Rendering;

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
    }
}
