using System;
using ArcTwilightForest.Jars;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Critters;

public sealed class FireflySpawnerBlock : Block
{
    private const int WidestRadius = 10;
    private const int SparkOdds = 5;
    private const string RadiusKey = "misc.twilightforest.firefly_spawner_radius";

    internal FireflySpawnerBlock() : base(Material.Glass)
    {
        DerivedInit();
        RegisterDefaultState(GetBlockState(1));
    }

    private static IntegerProperty Radius { get; } =
        (IntegerProperty)IntegerProperty.Create("particle_radius", 1, WidestRadius);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsCubeShaped(BlockState state) => false;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => JarBlock.Glass;

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        int radius = state.GetValue(Radius);
        for (int i = 0; i < (radius + 1) / 2; ++i)
        {
            BlockPos spot = pos.Offset(random.NextInt(radius * 2 + 1) - radius, random.NextInt(radius * 2 + 1) - radius,
                random.NextInt(radius * 2 + 1) - radius);
            if (!level.GetBlockState(spot).IsCubeShaped())
                level.AddParticle(TwilightCritters.RoamingSpark, spot.X + random.NextDouble(),
                    spot.Y + random.NextDouble(), spot.Z + random.NextDouble(), 0.0, 0.0, 0.0, Array.Empty<int>());
        }

        if (random.NextInt(SparkOdds) == 0)
            JarSparks.Show(level, pos, random);
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) =>
        UseHint.For(this, tooltipData, StringId.TooltipsUse) ??
        base.GetInteractTooltip(tooltipData);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return CanWiden(state, player, player.GetMainHandItem()) || CanNarrow(state, player);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        bool widens = CanWiden(state, player, held);
        if (!widens && !CanNarrow(state, player))
            return false;
        if (level.IsClientSide)
            return true;
        int radius = state.GetValue(Radius) + (widens ? 1 : -1);
        level.SetBlockAndUpdate(pos, state.SetValue(Radius, radius));
        if (!widens)
            PopResource(level, pos.Above(), new ItemInstance(TwilightCritters.Firefly));
        else if (!player.Abilities.Instabuild)
            held.Shrink(1);
        PlayerNotice.Tell(player, RadiusKey, radius);
        return true;
    }

    public override BlockState GetBlockState(int data)
    {
        return StateDefinition.Any().SetValue(Radius, Math.Clamp(data, 1, WidestRadius));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Radius);

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Radius }, 1);
    }

    private static bool CanWiden(BlockState state, Player player, ItemInstance held)
    {
        return !player.IsSneaking() && held.GetItem() == Item.ByBlock(TwilightCritters.Firefly) &&
               state.GetValue(Radius) < WidestRadius;
    }

    private static bool CanNarrow(BlockState state, Player player)
    {
        return player.IsSneaking() && state.GetValue(Radius) > 1;
    }
}
