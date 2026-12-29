using System.Collections.Generic;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Caskets;

public class CasketBlock : BaseEntityBlock
{
    private static readonly AABB s_foot = PixelBox.Make(1, 0, 2, 15, 6, 14);
    private static readonly AABB s_lid = PixelBox.Make(0, 6, 1, 16, 14, 15);
    private static readonly AABB s_whole = PixelBox.Make(0, 0, 1, 16, 14, 15);
    private static readonly AABB s_block = PixelBox.Make(0, 0, 0, 16, 16, 16);
    private static readonly AABB s_casing = PixelBox.Make(0, 0, 0, 16, 12, 16);

    internal CasketBlock(CasketSounds sounds) : base(Material.Metal)
    {
        Sounds = sounds;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North)
            .SetValue(Casing, CasketCasing.None));
    }

    internal static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    internal static EnumProperty<CasketCasing> Casing { get; } = new("multilogged", typeof(CasketCasing),
        CasketCasing.All);

    internal CasketSounds Sounds { get; }

    public override BlockEntity NewBlockEntity(Level level, int data) => new CasketBlockEntity();

    public override BlockRenderShape GetRenderShape(BlockState state) =>
        IsCased(state) ? BlockRenderShape.Model : BlockRenderShape.Invisible;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool CanContainLiquid(BlockState state) => !IsCased(state);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        PixelBox.Turn(IsCased(state) ? s_block : s_whole, state.GetValue(Facing));

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction facing = state.GetValue(Facing);
        AddCollisionAABB(pos, entityBox, collidingBoxes, IsCased(state) ? s_casing : PixelBox.Turn(s_foot, facing));
        AddCollisionAABB(pos, entityBox, collidingBoxes, PixelBox.Turn(s_lid, facing));
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (IsCased(state))
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is CasketBlockEntity casket)
            player.OpenContainer(casket);
        return true;
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsOpen;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random) =>
        (level.GetBlockEntity(pos) as CasketBlockEntity)?.RecheckOpen();

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam) =>
        level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) ?? false;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (CasketFluids.FindCasing(level, pos) is not { } casing || IsCased(state))
            return;
        level.SetBlockAndUpdate(pos, state.SetValue(Casing, casing));
        level.LevelEvent(null, LevelEvent.SoundExtinguishFire, pos, 0);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlock(pos) == this)
            return;
        if (level.GetBlockEntity(pos) is CasketBlockEntity casket)
        {
            Containers.DropContents(level, pos, casket);
            level.UpdateNeighbourForOutputSignal(pos, this);
        }

        base.OnRemove(level, pos, state);
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (itemInstance.HasCustomHoverName() && level.GetBlockEntity(pos) is CasketBlockEntity casket)
            casket.SetCustomName(itemInstance.GetHoverNameUnfiltered(), itemInstance.GetOwnerUUID(),
                itemInstance.WasCreatedByRestrictedPlayer(), itemInstance.WasCreatedOnHost());
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => MakeItem(state);

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (level.IsClientSide)
            return;
        PopResource(level, pos, MakeItem(state));
        if (state.GetValue(Casing) == CasketCasing.Obsidian)
            PopResource(level, pos, new ItemInstance(Blocks.Obsidian));
        else if (state.GetValue(Casing) == CasketCasing.Stone)
            PopResource(level, pos, new ItemInstance(Blocks.Stone));
        else if (state.GetValue(Casing) == CasketCasing.Basalt)
            PopResource(level, pos, new ItemInstance(Blocks.Basalt));
    }

    public override bool IsSilkTouchable() => false;

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) =>
        AbstractContainerMenu.GetRedstoneSignalFromBlockEntity(level.GetBlockEntity(pos));

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        placer == null ? DefaultBlockState : DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { Facing, Casing }, 2);

    protected virtual ItemInstance MakeItem(BlockState state) => new(this);

    internal static bool IsCased(BlockState state) => state.GetValue(Casing) != CasketCasing.None;
}
