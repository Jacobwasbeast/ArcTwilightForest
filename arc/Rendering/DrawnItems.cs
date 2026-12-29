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
        Register(Item.ByBlock(block), Block.BlockRegistry.GetKey(block).Path, renderer);
    }

    internal static void Register(Item item, string name, BuiltinItemRendererRegistry.Renderer renderer)
    {
        var model = new Identifier(TwilightForestMod.Id, "item/" + name);
        ItemModelRegistry.RegisterModel(item, model);
        BuiltinItemRendererRegistry.Register(item, renderer);
    }
}
