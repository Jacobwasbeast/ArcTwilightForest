using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering;

internal static class DrawnItems
{
    internal static void Register(Block block, BuiltinItemRendererRegistry.Renderer renderer)
    {
        Item item = Item.ByBlock(block);
        var model = new Identifier(TwilightForestMod.Id, "item/" + Block.BlockRegistry.GetKey(block).Path);
        ItemModelRegistry.RegisterModel(item, model);
        BuiltinItemRendererRegistry.Register(item, renderer);
    }
}
