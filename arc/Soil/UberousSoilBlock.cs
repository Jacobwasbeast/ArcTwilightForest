using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Beanstalk;
using ArcTwilightForest.Mushrooms;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.Plants.Crops;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using ConsolesForever.Util.Text;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Soil;

public sealed class UberousSoilBlock : Block, IBonemealableBlock
{
    private const int Meals = 15;
    private const int WettestSoil = 7;
    private const int LevelsPerSide = 3;
    private const int SparkleOdds = 5;
    private const int Sparkles = 2;
    private const double SparkleHeight = 1.25;
    private const double SparkleRange = 32.0;
    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 0.9375, 1.0);
    private static readonly Tag<Block> s_dirt = TagRegistry.Block(new Identifier("minecraft:dirt"));

    internal UberousSoilBlock() : base(Material.Dirt)
    {
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return direction == Direction.UP ? BlockFaceShape.Undefined : BlockFaceShape.Solid;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return IsSmothering(level.GetBlockState(pos.Above())) ? GameBlocks.Dirt.DefaultBlockState : DefaultBlockState;
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state) => Wake(level, pos);

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        Wake(level, pos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        BlockState above = level.GetBlockState(pos.Above());
        if (IsFed(above))
        {
            Spend(level, pos, SoilUnder(above.GetBlock()));
            if (above.GetBlock() is MushgloomBlock)
                MushgloomBlock.GrowGiant(level, pos.Above(), random);
            else
                Feed(level, pos.Above());
        }
        else if (IsSmothering(above))
        {
            Spend(level, pos, GameBlocks.Dirt.DefaultBlockState);
        }
        else if (IsFed(level.GetBlockState(pos.Below())))
        {
            Spend(level, pos, GameBlocks.Dirt.DefaultBlockState);
            Feed(level, pos.Below());
        }
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        tooltipData.ItemInstance.GetItem() == TwilightBeanstalk.Beans
            ? StringId.TooltipsPlant
            : base.GetInteractTooltip(tooltipData);

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(SparkleOdds) != 0 || !IsBeanCarrierNear(level, pos))
            return;
        for (int i = 0; i < Sparkles; ++i)
        {
            level.AddParticle(ParticleType.ParticleHappyVillager, pos.X + random.NextDouble(), pos.Y + SparkleHeight,
                pos.Z + random.NextDouble(), 0.0, 0.0, 0.0, System.Array.Empty<int>());
        }
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (FindSpread(level, pos.Relative(side), out _))
                return true;
        }

        return false;
    }

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) => true;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        Direction[] sides = DirectionPlane.Horizontal.Iterator();
        int first = random.NextInt(sides.Length);
        for (int i = 0; i < sides.Length; ++i)
        {
            if (!FindSpread(level, pos.Relative(sides[(first + i) % sides.Length]), out BlockPos target))
                continue;
            level.SetBlockAndUpdate(target, DefaultBlockState);
            return;
        }
    }

    private static bool IsBeanCarrierNear(Level level, BlockPos pos)
    {
        Player player = level.GetNearestPlayer(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SparkleRange,
            false, SparkleRange);
        return player != null && (player.GetMainHandItem().GetItem() == TwilightBeanstalk.Beans ||
                                  player.GetOffhandItem().GetItem() == TwilightBeanstalk.Beans);
    }

    private void Wake(Level level, BlockPos pos)
    {
        if (level.IsClientSide)
            return;
        BlockState above = level.GetBlockState(pos.Above());
        if (IsFed(above) || IsSmothering(above) || IsFed(level.GetBlockState(pos.Below())))
            level.AddToTickNextTick(pos, this, 1);
    }

    private bool IsFed(BlockState plant) => plant.GetBlock() is IBonemealableBlock and not UberousSoilBlock ||
                                            plant.GetBlock() is MushgloomBlock;

    private bool IsSmothering(BlockState above) => above.GetMaterial().IsSolid() && !IsFed(above);

    private bool FindSpread(Level level, BlockPos beside, out BlockPos target)
    {
        for (int i = 0; i < LevelsPerSide; ++i)
        {
            target = i == 0 ? beside : i == 1 ? beside.Above() : beside.Below();
            Block block = level.GetBlock(target);
            if (block != this && (s_dirt.Contains(block) || block == GameBlocks.Farmland) &&
                !level.GetBlockState(target.Above()).GetMaterial().IsSolid())
                return true;
        }

        target = BlockPos.Zero;
        return false;
    }

    private static BlockState SoilUnder(Block plant)
    {
        return plant switch
        {
            CropBlock or StemBlock =>
                GameBlocks.Farmland.DefaultBlockState.SetValue(FarmBlock.Moisture, WettestSoil),
            MushroomBlock => GameBlocks.Mycelium.DefaultBlockState,
            Bush => GameBlocks.GrassBlock.DefaultBlockState,
            _ => GameBlocks.Dirt.DefaultBlockState
        };
    }

    private static void Spend(Level level, BlockPos pos, BlockState soil)
    {
        level.SetBlockAndUpdate(pos, soil);
        AABB box = soil.GetClipAABB(level, pos).Move(pos);
        foreach (Entity entity in level.GetEntities(null, box, null))
            entity.TeleportTo(entity.X, box.MaxY, entity.Z);
    }

    private static void Feed(Level level, BlockPos plant)
    {
        level.LevelEvent(LevelEvent.ParticlesPlantGrowth, plant, Meals);
        var meals = new ItemInstance(ConsolesForever.Items.Items.BoneMeal, Meals);
        for (int i = 0; i < Meals; ++i)
            BoneMealItem.GrowCrop(meals, level, plant, false);
    }
}
