using System;
using System.Collections.Generic;
using Arc.Api.ItemGroups;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal sealed class TwilightShelf
{
    private readonly string _name;

    internal TwilightShelf(string name) => _name = name;

    internal List<Item> Items { get; } = new();

    internal void Register(Func<ItemInstance> icon)
    {
        ArcItemGroupBuilder.Create(new Identifier(TwilightForestMod.Id, _name)).Icon(icon)
            .AppendItems(stacks =>
            {
                foreach (Item item in Items)
                    stacks.Add(new ItemInstance(item));
            }).Build();
    }
}
