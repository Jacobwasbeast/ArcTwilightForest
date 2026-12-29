using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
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
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Racks;

public sealed class DryingRackBlock : Block, IEntityBlock
{
    private const float RailHeight = 0.75f;
    private const float RailDepth = 0.25f;
    private const float RemovalVolume = 0.75f;
    private const float LowestPitch = 0.75f;
    private const float PitchRange = 0.5f;
    private const int SparkChance = 5;
    private const double SparkOffset = 0.55;
    private const double SparkSpread = 0.6;

    private static readonly AABB s_north = AABB.NewPermanent(0.0, RailHeight, 0.0, 1.0, 1.0, RailDepth);

    internal DryingRackBlock() : base(Material.Wood)
    {
        BlockEntity = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    internal static DirectionProperty Facing => HorizontalDirectionalBlock.Facing;

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightRacks.Type.Instantiate();

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool CanContainLiquid(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) =>
        BlockFaceShape.Undefined;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) =>
        PixelBox.Turn(s_north, state.GetValue(Facing));

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.GetBlockEntity(pos) is not DryingRackBlockEntity rack)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (rack.IsEmpty() && held.IsEmpty())
            return false;
        if (level.IsClientSide)
            return true;
        if (rack.IsEmpty())
        {
            rack.SetItem(0, player.Abilities.Instabuild ? CopyOne(held) : held.Split(1));
            Play(level, pos, TwilightSounds.RackFill, 1.0f);
            return true;
        }

        ItemInstance taken = rack.RemoveItem(0, 1);
        if (!player.Inventory.Add(taken))
            player.Drop(taken, false);
        Play(level, pos, TwilightSounds.RackEmpty, RemovalVolume);
        return true;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (level.GetBlockEntity(pos) is not DryingRackBlockEntity { IsDrying: true } ||
            random.NextInt(SparkChance) != 0)
            return;
        Direction facing = state.GetValue(Facing);
        double side = (random.NextDouble() - 0.5) * SparkSpread;
        level.AddParticle(TwilightRacks.Haze, pos.X + 0.5 + facing.StepX * SparkOffset + facing.StepZ * side,
            pos.Y + random.NextDouble(), pos.Z + 0.5 + facing.StepZ * SparkOffset + facing.StepX * side, 0.0, 0.0, 0.0,
            null);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlockEntity(pos) is DryingRackBlockEntity rack)
            Containers.DropContents(level, pos, rack);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) =>
        placer == null ? DefaultBlockState : DefaultBlockState.SetValue(Facing, placer.GetDirection());

    public override BlockState Rotate(BlockState state, Rotation rotation) =>
        state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));

    public override BlockState Mirror(BlockState state, Mirror mirror) =>
        state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));

    public override BlockState GetBlockState(int data) =>
        StateDefinition.Any().SetValue(Facing, Direction.From2DDataValue(data));

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Facing }, 1);

    private static ItemInstance CopyOne(ItemInstance stack)
    {
        ItemInstance copy = stack.Copy();
        copy.SetCount(1);
        return copy;
    }

    private static void Play(Level level, BlockPos pos, SoundEvent sound, float volume) =>
        level.PlaySound(null, pos, sound, SoundSource.Blocks, volume,
            LowestPitch + level.Random.NextFloat() * PitchRange, TwilightSounds.Range);
}
