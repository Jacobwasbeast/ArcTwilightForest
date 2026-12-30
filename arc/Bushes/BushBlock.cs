using System.Collections.Generic;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Bushes;

public abstract class BushBlock : Block
{
    internal const int RipeAge = 3;
    protected const int GrownAge = 2;
    private const int GrowthOdds = 20;
    private const float SoundRange = 16.0f;

    private readonly string _berries;

    protected BushBlock(string berries) : base(Material.Cactus)
    {
        _berries = TwilightForestMod.Id + ":blocks/" + berries;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Age, 0).SetValue(BushSnow.Layers, 0));
    }

    internal static IntegerProperty Age { get; } = (IntegerProperty)IntegerProperty.Create("age", 0, RipeAge);

    public sealed override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public sealed override bool IsSolidRender(BlockState state) => false;

    public sealed override bool IsCubeShaped(BlockState state) => false;

    public sealed override float GetShadeBrightness(BlockState state) => 1.0f;

    public sealed override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return BushShape.IsFull(state.GetValue(Age)) ? BlockFaceShape.Solid : BlockFaceShape.Undefined;
    }

    public sealed override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return BushShape.OfAll(state.GetValue(Age), BushSnow.LayersOf(state));
    }

    public sealed override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        int layers = BushSnow.LayersOf(state);
        HitResult twigs = Clip(pos, from, to, BushShape.OfTwigs(state.GetValue(Age), layers));
        HitResult snow = layers == 0 ? null : Clip(pos, from, to, BushShape.OfSnow(layers));
        if (twigs == null || snow == null)
            return twigs ?? snow;
        return snow.Location.DistanceToSqr(from) <= twigs.Location.DistanceToSqr(from) ? snow : twigs;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        int layers = BushSnow.LayersOf(state);
        AddCollisionAABB(pos, entityBox, collidingBoxes, BushShape.OfTwigs(state.GetValue(Age), layers));
        if (layers > 0)
            AddCollisionAABB(pos, entityBox, collidingBoxes, BushShape.OfSnow(layers));
    }

    public sealed override PistonPushReaction GetPistonPushReaction(BlockState state)
    {
        return state.GetValue(Age) < GrownAge ? PistonPushReaction.Destroy : PistonPushReaction.Normal;
    }

    public sealed override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && CanSurvive(level, pos, DefaultBlockState);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        BlockState below = level.GetBlockState(pos.Below());
        return CanStandOn(below.GetBlock()) || below.GetBlock() == this && below.GetValue(Age) >= GrownAge;
    }

    public sealed override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return BushSnow.IsSnow(level.GetBlockState(pos))
            ? DefaultBlockState.SetValue(BushSnow.Layers, 1)
            : DefaultBlockState;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide)
            BushSnow.Slide(level, pos, state);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (state.GetValue(Age) < RipeAge && random.NextInt(GrowthOdds) == 0 && CanGrowAt(level, pos, state))
            Grow(level, pos, state, state.GetValue(Age) + 1);
        BushSnow.Melt(level, pos, level.GetBlockState(pos));
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData,
            tooltipData.BlockState.GetValue(Age) == RipeAge ? StringId.TooltipsCollect : StringId.TooltipsPlace) ??
        base.GetInteractTooltip(tooltipData);

    public sealed override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return state.GetValue(Age) == RipeAge || CanAddSnow(level, pos, state, player.GetMainHandItem());
    }

    public sealed override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (CanAddSnow(level, pos, state, held))
        {
            AddSnow(level, pos, state, player, held);
            return true;
        }

        if (state.GetValue(Age) != RipeAge)
            return false;
        if (!level.IsClientSide)
            Pick(level, pos, state, player);
        return true;
    }

    public sealed override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!BushSnow.IsBrokenApart(state, player))
            return false;
        BushSnow.BreakApart(level, pos, state, player);
        return true;
    }

    public sealed override BlockState GetBlockState(int data) => DefaultBlockState;

    public sealed override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public sealed override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Age, BushSnow.Layers }, 2);
    }

    protected abstract bool CanStandOn(Block soil);

    protected virtual bool CanGrowAt(Level level, BlockPos pos, BlockState state) => CanSurvive(level, pos, state);

    protected static void Grow(Level level, BlockPos pos, BlockState state, int age)
    {
        level.SetBlock(pos, state.SetValue(Age, age), UpdateClients, false);
        if (age != GrownAge || BushSnow.LayersOf(state) == 0)
            return;
        BlockPos top = pos.Above();
        BlockState above = level.GetBlockState(top);
        if (above.GetBlock() is BushBlock && BushSnow.LayersOf(above) == 0)
            level.SetBlock(top, above.SetValue(BushSnow.Layers, 1), UpdateClients, false);
        else if (TreeSpace.IsOpen(above))
            level.SetBlock(top, BushSnow.MakeSnow(1), UpdateClients, false);
    }

    private static bool CanAddSnow(Level level, BlockPos pos, BlockState state, ItemInstance held)
    {
        int layers = BushSnow.LayersOf(state);
        return held.GetItem() == Item.ByBlock(GameBlocks.Snow) && layers < BushSnow.MostLayers &&
               BushSnow.CanLieAt(level, pos) && level.IsUnobstructed(BushShape.OfSnow(layers + 1).Move(pos));
    }

    private static void AddSnow(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held)
    {
        level.SetBlock(pos, state.SetValue(BushSnow.Layers, BushSnow.LayersOf(state) + 1), UpdateAll, false);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        SoundType sound = SoundType.Snow;
        level.PlaySound(player, pos, sound.PlaceSound, SoundSource.Blocks, sound.Volume, sound.Pitch, SoundRange);
    }

    private void Pick(Level level, BlockPos pos, BlockState state, Player player)
    {
        LootTableContext context = new LootTableContextBuilder(level).Build();
        context.BlockState = state;
        context.BlockPosition = pos;
        context.Tool = ItemInstance.Empty;
        foreach (ItemInstance berries in LootTables.ByName(_berries).GetRandomItems(level.Random, context))
        {
            if (player.AddItem(berries) == 0)
                player.Drop(berries, false);
        }

        level.PlaySound(null, pos, SoundEvents.SweetBerryBushPickBerries, SoundSource.Blocks, 1.0f,
            0.8f + level.Random.NextFloat() * 0.4f, SoundRange);
        level.SetBlock(pos, state.SetValue(Age, GrownAge), UpdateClients, false);
    }
}
