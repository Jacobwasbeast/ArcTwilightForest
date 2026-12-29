using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Bushes;

public class BerryBushBlock : BushBlock, IBonemealableBlock
{
    private const int SpreadOdds = 20;
    private const int SproutOdds = 3;
    private const int TallestStack = 2;
    private const int DimmestGrowth = 8;
    private const float ShearSpeed = 0.2f;
    private static readonly Tag<Block> s_soils =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":tf_berry_bushes_survive"));

    internal BerryBushBlock(string berries) : base(berries)
    {
    }

    public sealed override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        base.RandomTick(level, pos, state, random);
        if (random.NextInt(SpreadOdds) == 0 && !IsStackFull(level, pos) && CanGrowAt(level, pos, state))
            Sprout(level, pos, state, random);
    }

    public sealed override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        return player.GetMainHandItem().GetItem() is ShearsItem
            ? ShearSpeed
            : base.GetDestroyProgress(state, player, level, pos);
    }

    public bool IsValidBonemealTarget(Level level, BlockPos pos, BlockState state, bool isClientSide)
    {
        BlockState above = level.GetBlockState(pos.Above());
        return state.GetValue(Age) < GrownAge || above.GetMaterial() == Material.Air || BushSnow.IsSnow(above);
    }

    public bool IsBonemealSuccess(Level level, Random random, BlockPos pos, BlockState state) => true;

    public void PerformBonemeal(Level level, Random random, BlockPos pos, BlockState state)
    {
        int age = state.GetValue(Age);
        if (age < GrownAge)
            Grow(level, pos, state, Math.Min(age + 1 + random.NextInt(2), GrownAge));
        Sprout(level, pos, state, random);
    }

    protected override bool CanStandOn(Block soil) => s_soils.Contains(soil);

    protected override bool CanGrowAt(Level level, BlockPos pos, BlockState state)
    {
        return level.GetDaytimeRawBrightness(pos) >= DimmestGrowth && base.CanGrowAt(level, pos, state);
    }

    private bool IsStackFull(Level level, BlockPos pos)
    {
        for (int i = 1; i < TallestStack; ++i)
        {
            if (level.GetBlock(pos.Below(i)) != this)
                return false;
        }

        return true;
    }

    private void Sprout(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (random.NextInt(SproutOdds) != 0 || state.GetValue(Age) < GrownAge)
            return;
        BlockPos top = pos.Above();
        BlockState above = level.GetBlockState(top);
        if (above.GetMaterial() == Material.Air)
            level.SetBlock(top, DefaultBlockState, UpdateClients, false);
        else if (BushSnow.IsSnow(above))
            level.SetBlock(top, DefaultBlockState.SetValue(BushSnow.Layers, above.GetValue(SnowLayerBlock.Layers)),
                UpdateClients, false);
    }
}
