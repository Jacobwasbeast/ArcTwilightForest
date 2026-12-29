using System;
using Arc.Api.Tags;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcTwilightForest.Uncrafting;

internal sealed class UncraftingParts : SimpleContainer
{
    internal const int Columns = 3;
    internal const int Slots = Columns * Columns;
    private const int FewestDamageable = 4;

    private static readonly Tag<Item> s_free = TagRegistry.Item(TwilightRegistry.Id("uncrafting_ignores_cost"));

    private readonly bool[] _isLost = new bool[Slots];

    internal UncraftingParts() : base("", Slots)
    {
    }

    internal int InputCount { get; private set; }

    internal int Cost { get; private set; }

    internal bool IsLost(int slot) => _isLost[slot];

    internal void Read(ItemInstance input, UncraftingRecipe recipe, int turn)
    {
        for (uint slot = 0; slot < Slots; ++slot)
            SetItem(slot, ItemInstance.Empty);
        Array.Clear(_isLost);
        InputCount = recipe?.Count ?? 0;
        for (int index = 0; recipe != null && index < recipe.Size; ++index)
            SetItem((uint)(index / recipe.Width * Columns + index % recipe.Width), recipe.GetPart(index, turn));
        int damaged = CountDamaged(input);
        for (int slot = 0; slot < Slots; ++slot)
        {
            ItemInstance part = GetItem((uint)slot);
            if (part.IsEmpty())
                continue;
            bool isDamaged = damaged > 0 && !s_free.Contains(part.GetItem());
            if (isDamaged)
                --damaged;
            _isLost[slot] = isDamaged || part.GetItem().HasCraftingRemainingItem();
        }

        Cost = recipe is { Cost: not UncraftingRecipe.CostOfParts } ? recipe.Cost : CountPaid();
    }

    internal int CountDamaged(ItemInstance input)
    {
        if (!input.IsDamaged())
            return 0;
        float damage = (float)input.AuxValue / input.GetItem().MaxDamage;
        return (int)MathF.Ceiling(Math.Max(FewestDamageable, CountPaid()) * damage);
    }

    private int CountPaid()
    {
        int count = 0;
        for (int slot = 0; slot < Slots; ++slot)
        {
            ItemInstance part = GetItem((uint)slot);
            if (!part.IsEmpty() && !_isLost[slot] && !part.GetItem().HasCraftingRemainingItem() &&
                !s_free.Contains(part.GetItem()))
                ++count;
        }

        return count;
    }
}
