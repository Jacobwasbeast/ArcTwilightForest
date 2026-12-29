using Arc.Api.ObjectBuilder;
using Arc.Api.Registries;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal static class TwilightRegistry
{
    internal static T AddBlock<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        return Registry.Register(Registry.Blocks, TwilightForestMod.Id + ":" + name, settings.Apply(block));
    }

    internal static Item AddItem(string name, Item item, TwilightShelf shelf)
    {
        shelf.Items.Add(item);
        return Registry.Register(Registry.Items, TwilightForestMod.Id + ":" + name, item);
    }
}
