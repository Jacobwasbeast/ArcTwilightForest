using System;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Critters;

public sealed class CritterBlock : Block, IEntityBlock
{
    private const double Near = 0.2;
    private const double Far = 0.8;
    private const double BugHeight = 0.15;
    private static readonly AABB[] s_shapes = MakeShapes();

    private readonly Func<BlockEntity> _create;
    private readonly Func<JarBlock> _jar;

    internal CritterBlock(Func<BlockEntity> create, Func<JarBlock> jar) : base(Material.Decoration)
    {
        _create = create;
        _jar = jar;
        BlockEntity = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(DirectionalBlock.Facing, Direction.UP));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => _create();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[state.GetValue(DirectionalBlock.Facing).Data3D];
    }

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => NullAABB;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && FindPerch(level, pos, Direction.UP) != null;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(DirectionalBlock.Facing, FindPerch(level, pos, direction) ?? direction);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return CanSitOn(level, pos, state.GetValue(DirectionalBlock.Facing));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !CanSurvive(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsCollect) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return CanCatchWith(player.GetMainHandItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanCatchWith(held))
            return false;
        if (level.IsClientSide)
            return true;
        ItemInstance caught = JarContents.MakeJar(_jar(), JarContents.GetLid(held));
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        if (player.AddItem(caught) == 0)
            player.Drop(caught, false);
        level.RemoveBlock(pos);
        return true;
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (level.IsClientSide || entity is not (IProjectile or Fireball or FallingBlockEntity))
            return;
        level.RemoveBlock(pos);
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, GetStateId(GameBlocks.SlimeBlock.DefaultBlockState));
        level.PlaySound(null, pos, TwilightSounds.BugSquish, SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
        LootTableContext context = new LootTableContextBuilder(level).Build();
        context.BlockState = state;
        context.BlockPosition = pos;
        context.Tool = ItemInstance.Empty;
        foreach (ItemInstance drop in LootTables.ByName(SquishedTable).GetRandomItems(level.Random, context))
            PopResource(level, pos, drop);
        if (this == TwilightCritters.Cicada)
            WanderFeats.CicadaSquished.Give(FindThrower(entity));
    }

    private static Player FindThrower(Entity missile) => missile switch
    {
        ThrowableProjectile thrown => thrown.GetOwner() as Player,
        AbstractRotatedItemProjectile arrow => arrow.Owner as Player,
        Fireball fireball => fireball.Owner as Player,
        _ => null
    };

    public override BlockState GetBlockState(int data)
    {
        return StateDefinition.Any().SetValue(DirectionalBlock.Facing, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return state.GetValue(DirectionalBlock.Facing).Data3D;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(DirectionalBlock.Facing, rotation.Rotate(state.GetValue(DirectionalBlock.Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(DirectionalBlock.Facing, mirror.Apply(state.GetValue(DirectionalBlock.Facing)));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { DirectionalBlock.Facing }, 1);
    }

    internal static bool CanSitOn(Level level, BlockPos pos, Direction facing)
    {
        BlockPos perch = pos.Relative(facing.GetOpposite());
        return CanSupportCenter(level, perch, facing) || level.GetBlock(perch) is LeafBlock;
    }

    private static Direction FindPerch(Level level, BlockPos pos, Direction preferred)
    {
        if (CanSitOn(level, pos, preferred))
            return preferred;
        foreach (Direction direction in Direction.Values)
        {
            if (CanSitOn(level, pos, direction))
                return direction;
        }

        return null;
    }

    private string SquishedTable
    {
        get
        {
            return TwilightForestMod.Id + ":blocks/" + BlockRegistry.GetKey(this).Path + "_squish";
        }
    }

    private bool CanCatchWith(ItemInstance held)
    {
        return _jar != null && held.GetItem() == Item.ByBlock(TwilightJars.MasonJar) &&
               JarContents.GetStored(held).IsEmpty();
    }

    private static AABB[] MakeShapes()
    {
        var shapes = new AABB[Direction.Values.Count];
        foreach (Direction direction in Direction.Values)
        {
            shapes[direction.Data3D] = AABB.NewPermanent(Start(direction.StepX), Start(direction.StepY),
                Start(direction.StepZ), End(direction.StepX), End(direction.StepY), End(direction.StepZ));
        }

        return shapes;
    }

    private static double Start(int step) => step > 0 ? 0.0 : step < 0 ? 1.0 - BugHeight : Near;

    private static double End(int step) => step > 0 ? BugHeight : step < 0 ? 1.0 : Far;
}
