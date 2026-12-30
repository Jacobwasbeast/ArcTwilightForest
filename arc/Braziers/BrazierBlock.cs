using ArcTwilightForest.Building;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Braziers;

public sealed class BrazierBlock : BoxedBlock, IEntityBlock
{
    private static readonly AABB[] s_lower = { PixelBox.Make(2, 0, 2, 14, 16, 14) };
    private static readonly AABB[] s_upper = { PixelBox.Make(2, 0, 2, 14, 12, 14) };

    internal BrazierBlock() : base(Material.Wood, MaterialColor.Wood)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(BrazierLight.Property, BrazierLight.Off)
            .SetValue(Half, DoublePlantBlock.LowerHalf));
    }

    private static AbstractProperty<DoublePlantBlockHalf> Half => DoublePlantBlock.Half;

    internal static bool IsTop(BlockState state) => state.GetValue(Half) == DoublePlantBlock.UpperHalf;

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightBraziers.Type.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override int GetLightEmission(BlockState state) =>
        IsTop(state) ? state.GetValue(BrazierLight.Property).Glow : 0;

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;

    public override bool MayPlace(Level level, BlockPos pos) =>
        pos.Y < level.GetMaxBuildHeight() - 1 && base.MayPlace(level, pos) && base.MayPlace(level, pos.Above()) &&
        Stands(level, pos);

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        level.SetBlockAndUpdate(pos.Above(), state.SetValue(Half, DoublePlantBlock.UpperHalf));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        bool isTop = IsTop(state);
        if (level.GetBlock(isTop ? pos.Below() : pos.Above()) != this)
            level.RemoveBlock(pos);
        else if (!isTop && !Stands(level, pos))
            level.DestroyBlock(pos, true);
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        BlockPos below = pos.Below();
        if (IsTop(state) && level.GetBlock(below) == this)
            level.DestroyBlock(below, !player.Abilities.Instabuild);
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, tooltipData.ItemInstance.GetItem() == Items.WaterBucket
            ? StringId.TooltipsEmpty
            : StringId.TooltipsIgnite) ?? base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) =>
        Choose(state, player.GetMainHandItem()) != null;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (Choose(state, held) is not { } next)
            return false;
        if (level.IsClientSide)
            return true;
        SetLight(level, pos, next);
        SetLight(level, pos.Below(), next);
        level.PlaySound(null, pos, next.IsLit ? SoundEvents.FlintandsteelUse : SoundEvents.FireExtinguish,
            SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
        Spend(player, hand, held);
        return true;
    }

    public override BlockStateDefinition CreateBlockStateDefinition() =>
        new(this, new Property[] { BrazierLight.Property, Half }, 2);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    protected override AABB[] GetBoxes(BlockState state) => IsTop(state) ? s_upper : s_lower;

    private static BrazierLight Choose(BlockState state, ItemInstance held)
    {
        if (!IsTop(state))
            return null;
        BrazierLight light = state.GetValue(BrazierLight.Property);
        if (held.GetItem() == Items.WaterBucket)
            return light.IsLit ? BrazierLight.Off : null;
        return light != BrazierLight.Full && CandleFlames.IsLighter(held)
            ? state.Cycle(BrazierLight.Property).GetValue(BrazierLight.Property)
            : null;
    }

    private static void Spend(Player player, InteractionHand hand, ItemInstance held)
    {
        if (held.GetItem() == Items.FlintAndSteel)
            held.HurtAndBreak(1, player);
        else if (player.Abilities.Instabuild)
            return;
        else if (held.GetItem() == Items.WaterBucket)
            player.SetItemInHand(hand, new ItemInstance(Items.Bucket));
        else
            held.Shrink(1);
    }

    private void SetLight(Level level, BlockPos pos, BrazierLight light)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() == this)
            level.SetBlockAndUpdate(pos, state.SetValue(BrazierLight.Property, light));
    }

    private static bool Stands(Level level, BlockPos pos) => ForestPlantBlock.HasSolidTop(level, pos.Below());
}
