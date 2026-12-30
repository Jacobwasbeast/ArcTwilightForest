using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcTwilightForest.Shelves;

internal sealed class ShelfOrder
{
    private const char Separator = ' ';
    private const string WoodMark = "*";

    private readonly Dictionary<string, int> _ranks = new();

    private ShelfOrder(params string[] lists)
    {
        foreach (string list in lists)
            Append(list);
    }

    internal static ShelfOrder Blocks { get; } = new ShelfOrder().AppendWoods(ShelfNames.Woods, ShelfNames.WoodParts)
        .Append(ShelfNames.Blocks);
    internal static ShelfOrder Items { get; } = new(ShelfNames.Items, ShelfNames.Eggs);
    internal static ShelfOrder Equipment { get; } = new(ShelfNames.Equipment);
    internal static ShelfOrder Food { get; } = new(ShelfNames.Food);

    internal void Sort(List<ItemInstance> stacks)
    {
        var places = new long[stacks.Count];
        for (int i = 0; i < places.Length; ++i)
            places[i] = (long)GetRank(stacks[i]) << 32 | (uint)i;
        System.Array.Sort(places);
        ItemInstance[] unsorted = stacks.ToArray();
        for (int i = 0; i < places.Length; ++i)
            stacks[i] = unsorted[(int)(uint)places[i]];
    }

    private int GetRank(ItemInstance stack) =>
        _ranks.TryGetValue(Item.ItemRegistry.GetKey(stack.GetItem()).Path, out int rank) ? rank : _ranks.Count;

    private ShelfOrder AppendWoods(string woods, string parts)
    {
        foreach (string wood in woods.Split(Separator))
            Append(parts.Replace(WoodMark, wood));
        return this;
    }

    private ShelfOrder Append(string list)
    {
        foreach (string name in list.Split(Separator))
            _ranks.TryAdd(name, _ranks.Count);
        return this;
    }
}
