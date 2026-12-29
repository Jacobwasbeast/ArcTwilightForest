using System;
using System.Collections.Generic;
using Arc.Api.ItemGroups;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ConsolesForever.Items;

namespace ArcTwilightForest;

internal sealed class TwilightShelf
{
    private readonly string _name;
    private readonly List<Func<ItemInstance>> _stacks = new();

    internal TwilightShelf(string name) => _name = name;

    internal void Add(Item item) => Add(() => GearEnchantments.MakeStack(item));

    internal void Add(Func<ItemInstance> makeStack) => _stacks.Add(makeStack);

    internal void Register(Func<ItemInstance> icon)
    {
        ArcItemGroupBuilder.Create(new Identifier(TwilightForestMod.Id, _name)).Icon(icon)
            .AppendItems(stacks =>
            {
                foreach (Func<ItemInstance> makeStack in _stacks)
                    stacks.Add(makeStack());
            }).Build();
    }
}
