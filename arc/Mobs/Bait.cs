using Arc.Api.Resource;
using Arc.Api.Tags;
using ConsolesForever.Items;

namespace ArcTwilightForest.Mobs;

internal sealed class Bait
{
    private readonly Tag<Item> _tag;
    private Item[] _items;

    internal Bait(string name)
    {
        _tag = TagRegistry.Item(TwilightRegistry.Id(name + "_tempt_items"));
        ResourceManagerHelper.Get(ResourceType.ServerData).AfterReload.Register((manager, success) => _items = null);
    }

    internal Item[] Items => _items ??= _tag.Values().ToArray();

    internal bool Contains(ItemInstance stack) => _tag.Contains(stack.GetItem());
}
