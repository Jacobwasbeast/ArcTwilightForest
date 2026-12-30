using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Candles;

public abstract class CandleHolderBlock : BoxedBlock, IEntityBlock, ILightable
{
    private protected CandleHolderBlock(Material material, MaterialColor color) : base(material, color)
    {
        BlockEntity = true;
        StoresAllStates = true;
    }

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    public override void OnProjectileHit(Level level, BlockState state, HitResult hit, Entity projectile) =>
        CandleFlames.Catch(level, hit.AsBlockPos, state, projectile);

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random) =>
        CandleFlames.Drown(level, pos, state);

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random) =>
        CandleFlames.Animate(level, pos, state, random);

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (level.GetBlock(pos) == this)
            return;
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) =>
        MakeItem(state, level.GetBlockEntity(pos));

    public override bool IsSilkTouchable() => true;

    public override ItemInstance GetSilkTouchItemInstance(BlockState state, BlockEntity blockEntity) =>
        MakeItem(state, blockEntity);

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is { } holder)
            DropParts(level, pos, state, holder);
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity != null && EnchantmentHelper.GetItemEnchantmentLevel(Enchantments.SilkTouch, tool) == 0)
            DropParts(level, pos, state, blockEntity);
    }

    CandleLighting ILightable.GetLighting(BlockState state) => state.GetValue(CandleLighting.Property);

    BlockState ILightable.WithLighting(BlockState state, CandleLighting lighting) =>
        state.SetValue(CandleLighting.Property, lighting);

    Vector3d[] ILightable.GetFlames(BlockState state) => FindFlames(state);

    private protected abstract Vector3d[] FindFlames(BlockState state);

    private protected abstract ItemInstance MakeItem(BlockState state, BlockEntity blockEntity);

    private protected abstract void DropParts(Level level, BlockPos pos, BlockState state, BlockEntity blockEntity);
}
