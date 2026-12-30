using System;
using System.Collections.Generic;
using Arc.Api.ItemGroups;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Shelves;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal sealed class TwilightShelf
{
    private readonly string _name;
    private readonly ShelfOrder _order;
    private readonly List<Func<ItemInstance>> _stacks = new();

    internal TwilightShelf(string name, ShelfOrder order)
    {
        _name = name;
        _order = order;
    }

    internal void Add(Item item) => Add(() => GearEnchantments.MakeStack(item));

    internal void Add(Func<ItemInstance> makeStack) => _stacks.Add(makeStack);

    internal void Register(Func<ItemInstance> icon)
    {
        ArcItemGroupBuilder.Create(new Identifier(TwilightForestMod.Id, _name)).Icon(icon)
            .AppendItems(stacks =>
            {
                var ordered = new List<ItemInstance>();
                foreach (Func<ItemInstance> makeStack in _stacks)
                    ordered.Add(makeStack());
                _order.Sort(ordered);
                foreach (ItemInstance stack in ordered)
                    stacks.Add(stack);
            }).Build();
    }
}
