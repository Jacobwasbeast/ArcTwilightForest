using System;
using System.Collections.Generic;
using Arc.Api.ScreenHandler;
using ArcTwilightForest.Feats;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcTwilightForest.Uncrafting;

public sealed class UncraftingMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int InputSlot = 0;
    internal const int ResultSlot = 1;
    internal const int PartsStart = 2;
    internal const int GridStart = PartsStart + UncraftingParts.Slots;
    internal const int InventoryStart = GridStart + UncraftingParts.Slots;
    private const int InventorySize = 27;
    private const int HotbarSize = 9;
    private const int BoxSize = 27;

    private readonly UncraftingInput _input;
    private readonly UncraftingParts _parts = new();
    private readonly CraftingContainer _grid;
    private readonly CraftingContainer _combined = new(null, UncraftingParts.Columns, UncraftingParts.Columns);
    private readonly ResultContainer _result = new();
    private readonly List<UncraftingRecipe> _uncrafting = new();
    private readonly List<Recipe> _crafting = new();
    private readonly int[] _turns = new int[(int)UncraftingChoice.Count];
    private readonly Player _player;
    private readonly BlockPos _pos;
    private bool _isSettling;

    internal UncraftingMenu(Inventory inventory, BlockPos pos)
    {
        _player = inventory.Player;
        _pos = pos;
        _input = new UncraftingInput(this);
        _grid = new CraftingContainer(this, UncraftingParts.Columns, UncraftingParts.Columns);
        AddSlot(new Slot(_input, 0, 0, 0));
        AddSlot(new UncraftingResultSlot(this, _player, _grid, _result));
        for (int slot = 0; slot < UncraftingParts.Slots; ++slot)
            AddSlot(new UncraftingPartSlot(this, _parts, slot));
        for (int slot = 0; slot < UncraftingParts.Slots; ++slot)
            AddSlot(new Slot(_grid, slot, 0, 0));
        for (int slot = 0; slot < InventorySize; ++slot)
            AddSlot(new Slot(inventory, slot + HotbarSize, 0, 0));
        for (int slot = 0; slot < HotbarSize; ++slot)
            AddSlot(new Slot(inventory, slot, 0, 0));
    }

    internal bool UsesInput { get; private set; }
    internal int RecraftingCost { get; private set; }
    internal int UncraftingCost => _grid.IsEmpty() ? _parts.Cost : 0;

    public ScreenHandlerTypeBase GetHandlerType() => TwilightUncrafting.MenuType;

    public override bool StillValid(Player player) => player.Level.IsClientSide ||
        (player.Level.GetBlockState(_pos).GetBlock() == TwilightUncrafting.Table && player.ReachesMenu(_pos));

    public override bool ClickMenuButton(Player player, int id)
    {
        var choice = (UncraftingChoice)(id / 2);
        if (id < 0 || choice >= UncraftingChoice.Count)
            return false;
        _turns[(int)choice] += id % 2 == 0 ? 1 : -1;
        if (choice == UncraftingChoice.Recipe)
            ReadGrid();
        else
            ReadInput();
        return true;
    }

    public override ItemInstance Clicked(int index, int button, ClickType type, Player player) =>
        base.Clicked(TakesPart(index, button, type, player) ? index - UncraftingParts.Slots : index, button, type,
            player);

    public override void SlotsChanged() => ReadGrid();

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (player.Level.IsClientSide)
            return;
        ClearContainer(player, player.Level, _grid);
        ClearContainer(player, player.Level, _input);
    }

    public override bool CanTakeItemForPickAll(ItemInstance item, Slot slot) =>
        slot.Container != _result && slot.Container != _parts;

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (!slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool hasMoved = index >= InventoryStart
            ? MoveItemStackTo(stack, InputSlot, InputSlot + 1, false, true, true)
            : MoveItemStackTo(stack, InventoryStart, Slots.Count, index == ResultSlot, true, true);
        if (!hasMoved)
            return ItemInstance.Empty;
        slot.OnQuickCraft(stack, before);
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        slot.OnTake(player, before);
        if (index == ResultSlot && !stack.IsEmpty())
            player.Drop(stack, false);
        return index >= PartsStart && index < GridStart ? ItemInstance.Empty : before;
    }

    internal static bool CanPay(Player player, int cost) =>
        player.Abilities.Instabuild || player.ExperienceLevel >= cost;

    internal static int Wrap(int turn, int count) => (turn % count + count) % count;

    internal bool HasChoices(UncraftingChoice choice) => choice switch
    {
        UncraftingChoice.Uncrafting => _uncrafting.Count > 1,
        UncraftingChoice.Ingredients => GetUncrafting()?.HasChoices() == true,
        _ => _crafting.Count > 1
    };

    internal bool CanTakePart(Player player, int slot) =>
        _grid.IsEmpty() && !_parts.IsLost(slot) && CanPay(player, _parts.Cost);

    internal ItemInstance GetGhost(int slot) => Slots[GridStart + slot].HasItem()
        ? ItemInstance.Empty
        : Slots[PartsStart + slot].GetItem();

    internal bool IsLost(int slot) => _parts.IsLost(slot);

    internal void ReadInput()
    {
        if (_isSettling)
            return;
        ItemInstance input = _input.GetItem(0);
        _uncrafting.Clear();
        if (!input.IsEmpty())
        {
            foreach (Recipe recipe in Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting))
                if (recipe is ShapedRecipe { Id: not null } shaped &&
                    shaped.GetResultItem().GetItem() == input.GetItem() &&
                    shaped.GetResultItem().GetCount() <= input.GetCount())
                    _uncrafting.Add(new UncraftingRecipe(shaped));
            SpecialUncrafting.Find(input, _uncrafting);
        }

        _parts.Read(input, GetUncrafting(), _turns[(int)UncraftingChoice.Ingredients]);
        ReadGrid();
    }

    internal void TakeApart(Player player)
    {
        _isSettling = true;
        Pay(player, _parts.Cost);
        for (int slot = 0; slot < UncraftingParts.Slots; ++slot)
        {
            ItemInstance part = _parts.GetItem((uint)slot);
            if (!part.IsEmpty() && !_parts.IsLost(slot))
                _grid.SetItem((uint)slot, part.Copy());
        }

        ItemInstance input = _input.GetItem(0);
        if (!player.Level.IsClientSide && input.GetItem() == Item.ByBlock(TwilightUncrafting.Table))
            GearFeats.TableUncrafted.Give(player);
        Unpack(player, input);
        _input.RemoveItem(0, _parts.InputCount);
        Settle();
    }

    internal void Recraft(Player player)
    {
        _isSettling = true;
        Pay(player, RecraftingCost);
        for (uint slot = 0; slot < UncraftingParts.Slots; ++slot)
        {
            ItemInstance used = _grid.RemoveItem(slot, 1);
            if (used.IsEmpty() || !used.GetItem().HasCraftingRemainingItem())
                continue;
            var remainder = new ItemInstance(used.GetItem().CraftingRemainingItem);
            if (_grid.GetItem(slot).IsEmpty())
                _grid.SetItem(slot, remainder);
            else
                Give(player, remainder);
        }

        _input.RemoveItem(0, _parts.InputCount);
        Settle();
    }

    private static void Pay(Player player, int cost)
    {
        if (cost > 0 && !player.Abilities.Instabuild)
            player.GiveExperienceLevels(-cost);
    }

    private static void Give(Player player, ItemInstance stack)
    {
        if (!player.Level.IsClientSide && !player.Inventory.Add(stack))
            player.Drop(stack, false);
    }

    private static void Unpack(Player player, ItemInstance box)
    {
        if (box.GetTagElement(BlockItem.BlockEntityTag) is not CompoundTag contents)
            return;
        NonNullList<ItemInstance> items = NonNullList<ItemInstance>.WithSize(BoxSize, ItemInstance.Empty);
        ContainerHelper.LoadAllItems(contents, items);
        for (uint slot = 0; slot < BoxSize; ++slot)
            if (!items.OpIndex(slot).IsEmpty())
                Give(player, items.OpIndex(slot));
    }

    private bool TakesPart(int index, int button, ClickType type, Player player)
    {
        if (index < GridStart || index >= InventoryStart || type == ClickType.QuickCraft || !_grid.IsEmpty() ||
            !player.Inventory.Carried.IsEmpty())
            return false;
        return type != ClickType.Swap || player.Inventory.GetItem((uint)button).IsEmpty();
    }

    private UncraftingRecipe GetUncrafting() => _uncrafting.Count == 0
        ? null
        : _uncrafting[Wrap(_turns[(int)UncraftingChoice.Uncrafting], _uncrafting.Count)];

    private void Settle()
    {
        _isSettling = false;
        ReadInput();
    }

    private void ReadGrid()
    {
        if (_isSettling)
            return;
        UsesInput = false;
        RecraftingCost = 0;
        _crafting.Clear();
        ItemInstance input = _input.GetItem(0);
        ItemInstance result = ItemInstance.Empty;
        if (input.IsEmpty())
            result = Craft(_grid);
        else if (!_parts.IsEmpty() && !_grid.IsEmpty())
            result = Combine(input);
        _result.SetItem(0, result);
        BroadcastChanges();
    }

    private ItemInstance Combine(ItemInstance input)
    {
        int added = 0;
        for (int slot = 0; slot < UncraftingParts.Slots; ++slot)
        {
            ItemInstance part = _grid.GetItem((uint)slot);
            if (!part.IsEmpty())
                ++added;
            else if (!_parts.IsLost(slot))
                part = _parts.GetItem((uint)slot);
            _combined.SetItem((uint)slot, part);
        }

        ItemInstance result = Craft(_combined);
        if (result.IsEmpty())
            return result;
        bool keepsEnchantments = ItemRemaking.CanKeepEnchantments(input, result);
        if (keepsEnchantments)
            ItemRemaking.KeepEnchantments(input, result);
        ItemInstance alone = Recipes.GetInstance().GetItemFor(_grid, _player.Level, null, RecipeCategory.Crafting);
        UsesInput = !ItemInstance.IsSame(alone, result) || !ItemInstance.TagMatches(alone, result);
        if (UsesInput && keepsEnchantments)
            RecraftingCost = ItemRemaking.GetCost(input, result, added, _parts.CountDamaged(input));
        return result;
    }

    private ItemInstance Craft(CraftingContainer grid)
    {
        foreach (Recipe recipe in Recipes.GetInstance().GetRecipes(RecipeCategory.Crafting))
            if (recipe.Matches(grid, _player.Level))
                _crafting.Add(recipe);
        Recipe chosen = _crafting.Count == 0
            ? null
            : _crafting[Wrap(_turns[(int)UncraftingChoice.Recipe], _crafting.Count)];
        return Recipes.GetInstance().GetItemFor(grid, _player.Level, chosen, RecipeCategory.Crafting);
    }
}
