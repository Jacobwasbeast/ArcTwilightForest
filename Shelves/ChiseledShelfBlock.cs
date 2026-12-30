using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Mobs.Monsters.Tome;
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
using ConsolesForever.Server.Levels;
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

    private const float ConvertVolume = 0.35f;
    private const int GhostCount = 20;
    private const double GhostSpread = 0.02;

    private static readonly BooleanProperty s_haunted = (BooleanProperty)BooleanProperty.Create("spawner");

    private static readonly Tag<Item> s_books =
        TagRegistry.Item(new Identifier("minecraft:bookshelf_books"));

    internal ChiseledShelfBlock() : base(Material.Wood)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(s_haunted, false);
        foreach (BooleanProperty slot in s_filled)
            state = state.SetValue(slot, false);
        RegisterDefaultState(state);
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    internal static bool IsBook(ItemInstance stack) => !stack.IsEmpty() && s_books.Contains(stack.GetItem());

    internal static BlockState Fill(BlockState state, int slot, bool isFilled) =>
        state.SetValue(s_filled[slot], isFilled);

    internal static Direction GetFront(BlockState state) => state.GetValue(Facing);

    internal static bool IsHaunted(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is ChiseledShelfBlock && state.GetValue(s_haunted);
    }

    internal static void StartHaunting(Level level, BlockPos pos) =>
        level.SetBlockAndUpdate(pos, level.GetBlockState(pos).SetValue(s_haunted, true));

    internal static void StopHaunting(Level level, BlockPos pos) =>
        level.SetBlockAndUpdate(pos, level.GetBlockState(pos).SetValue(s_haunted, false));

    internal static void Burn(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && IsHaunted(level, pos) &&
            level.GetBlockEntity(pos) is ChiseledShelfBlockEntity shelf)
            shelf.Spawner.ReleaseBurning(shelf);
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightShelving.Type.Instantiate();

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.GetBlockEntity(pos) is not ChiseledShelfBlockEntity shelf)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (SpawnEggItem.IsSpawnEgg(held.GetItem()))
            return Haunt(level, pos, state, shelf, player, held);
        if (direction != state.GetValue(Facing) || state.GetValue(s_haunted))
            return false;
        int slot = FindSlot(direction, hitX, hitY, hitZ);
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
        if (state.GetValue(s_haunted))
            ShowGhosts(level, pos);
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
        var properties = new Property[SlotCount + 2];
        properties[0] = Facing;
        properties[1] = s_haunted;
        s_filled.CopyTo(properties, 2);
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

    private static bool Haunt(Level level, BlockPos pos, BlockState state, ChiseledShelfBlockEntity shelf,
        Player player, ItemInstance egg)
    {
        if (level.IsClientSide || shelf.IsEmpty())
            return true;
        shelf.Spawner.SetEntity(SpawnEggItem.FjGetType(egg));
        level.SetBlockAndUpdate(pos, state.SetValue(s_haunted, true));
        shelf.SetChanged();
        level.PlaySound(null, pos, TwilightSounds.BookshelfConvert, SoundSource.Blocks, ConvertVolume,
            0.6f + level.Random.NextFloat() * 0.4f, TwilightSounds.Range);
        if (!player.Abilities.Instabuild)
            egg.Shrink(1);
        return true;
    }

    private static void ShowGhosts(Level level, BlockPos pos)
    {
        if (level is not ServerLevel server)
            return;
        level.PlaySound(null, pos, TomeMonsters.DeathTome.Voice.Death, SoundSource.Blocks, 1.0f, 1.0f,
            TwilightSounds.Range);
        server.SendParticles(ParticleType.ParticleExplode, false, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, GhostCount,
            0.5, 0.5, 0.5, GhostSpread, null);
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
