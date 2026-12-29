using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Shelves;

public sealed class ChiseledShelfBlock : Block, IEntityBlock
{
    internal const int SlotCount = 6;
    private const int Columns = 3;
    private const float RowEdge = 0.5f;
    private const float FirstColumnEdge = 0.375f;
    private const float SecondColumnEdge = 0.6875f;

    private static readonly BooleanProperty[] s_filled = MakeSlots();

    private static readonly Tag<Item> s_books =
        TagRegistry.Item(new Identifier("minecraft:bookshelf_books"));

    internal ChiseledShelfBlock() : base(Material.Wood)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any().SetValue(Facing, Direction.North);
        foreach (BooleanProperty slot in s_filled)
            state = state.SetValue(slot, false);
        RegisterDefaultState(state);
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    internal static bool IsBook(ItemInstance stack) => !stack.IsEmpty() && s_books.Contains(stack.GetItem());

    internal static BlockState Fill(BlockState state, int slot, bool isFilled) =>
        state.SetValue(s_filled[slot], isFilled);

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightShelving.Type.Instantiate();

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (direction != state.GetValue(Facing) || level.GetBlockEntity(pos) is not ChiseledShelfBlockEntity shelf)
            return false;
        int slot = FindSlot(direction, hitX, hitY, hitZ);
        ItemInstance held = player.GetItemInHand(hand);
        bool isTaking = state.GetValue(s_filled[slot]);
        if (!isTaking && !IsBook(held))
            return false;
        if (level.IsClientSide)
            return true;
        if (isTaking)
            Take(shelf, slot, player);
        else
            shelf.SetItem((uint)slot, player.Abilities.Instabuild ? CopyOne(held) : held.Split(1));
        level.PlaySound(null, pos, isTaking ? SoundEvents.BookPageTurn : SoundEvents.BookPut, SoundSource.Blocks, 1.0f,
            1.0f, TwilightSounds.Range);
        return true;
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) =>
        level.GetBlockEntity(pos) is ChiseledShelfBlockEntity shelf ? shelf.LastSlot + 1 : 0;

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is ChiseledShelfBlockEntity shelf)
            Containers.DropContents(level, pos, shelf);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        placer == null ? DefaultBlockState : DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockState GetBlockState(int data) =>
        DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        var properties = new Property[SlotCount + 1];
        properties[0] = Facing;
        s_filled.CopyTo(properties, 1);
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    private static BooleanProperty[] MakeSlots()
    {
        var slots = new BooleanProperty[SlotCount];
        for (int i = 0; i < SlotCount; ++i)
            slots[i] = (BooleanProperty)BooleanProperty.Create("slot_" + (char)('0' + i) + "_occupied");
        return slots;
    }

    private static int FindSlot(Direction front, float hitX, float hitY, float hitZ)
    {
        float along = front.Axis == DirectionAxis.Z ? hitX : hitZ;
        float fromLeft = front == Direction.North || front == Direction.East ? 1.0f - along : along;
        int column = fromLeft < FirstColumnEdge ? 0 : fromLeft < SecondColumnEdge ? 1 : 2;
        return hitY >= RowEdge ? column : column + Columns;
    }

    private static void Take(ChiseledShelfBlockEntity shelf, int slot, Player player)
    {
        ItemInstance taken = shelf.RemoveItem((uint)slot, 1);
        if (!player.Inventory.Add(taken))
            player.Drop(taken, false);
    }

    private static ItemInstance CopyOne(ItemInstance stack)
    {
        ItemInstance copy = stack.Copy();
        copy.SetCount(1);
        return copy;
    }
}
