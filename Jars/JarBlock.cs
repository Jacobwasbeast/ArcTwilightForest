using System.Collections.Generic;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Jars;

public abstract class JarBlock : Block, IEntityBlock
{
    private const float LidHeight = 14.0f / 16.0f;
    private static readonly AABB s_glass = AABB.NewPermanent(0.1875, 0.0, 0.1875, 0.8125, LidHeight, 0.8125);
    private static readonly AABB s_lid = AABB.NewPermanent(0.25, LidHeight, 0.25, 0.75, 1.0, 0.75);
    private static readonly AABB s_whole = AABB.NewPermanent(0.1875, 0.0, 0.1875, 0.8125, 1.0, 0.8125);

    private readonly Block _defaultLid;

    protected JarBlock(Block defaultLid) : base(Material.Glass)
    {
        _defaultLid = defaultLid;
        BlockEntity = true;
    }

    internal static AABB Glass => s_glass;

    internal Item DefaultLid => Item.ByBlock(_defaultLid);

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool CanContainLiquid(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BlockFaceShape.Undefined;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_whole;

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        HitResult glass = Clip(pos, from, to, s_glass);
        HitResult lid = Clip(pos, from, to, s_lid);
        if (glass == null || lid == null)
            return glass ?? lid;
        return lid.Location.DistanceToSqr(from) <= glass.Location.DistanceToSqr(from) ? lid : glass;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_glass);
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_lid);
    }

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        return JarLids.CanSwapTo(tooltipData.ItemInstance.GetItem()) ? StringId.TooltipsSwap : StringId.TooltipsUse;
    }

    public sealed override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.GetBlockEntity(pos) is not JarBlockEntity jar)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        Item lid = held.GetItem();
        if (hitY < LidHeight || lid == jar.Lid || !JarLids.CanSwapTo(lid))
            return UseContents(level, pos, player, hand, jar);
        jar.Lid = lid;
        if (level.IsClientSide)
            return true;
        jar.SetChanged();
        Play(level, pos, TwilightSounds.JarLidSwap, 1.0f);
        jar.StartWobble(JarWobble.Nod);
        return true;
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) ?? false;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is JarBlockEntity jar ? jar.MakeItem() : new ItemInstance(this);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is JarBlockEntity jar &&
            level.Random.NextFloat() <= chance)
            PopResource(level, pos, jar.MakeItem());
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity is JarBlockEntity jar)
            PopResource(level, pos, jar.MakeItem());
    }

    private protected abstract bool UseContents(Level level, BlockPos pos, Player player, InteractionHand hand,
        JarBlockEntity jar);

    private protected static bool Shake(Level level, BlockPos pos, JarBlockEntity jar)
    {
        if (level.IsClientSide)
            return true;
        Play(level, pos, TwilightSounds.JarWiggle, 1.0f);
        jar.StartWobble(JarWobble.Shake);
        return true;
    }

    private protected static void Play(Level level, BlockPos pos, SoundEvent sound, float pitch)
    {
        level.PlaySound(null, pos, sound, SoundSource.Blocks, 1.0f, pitch, TwilightSounds.Range);
    }
}
