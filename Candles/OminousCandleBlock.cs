using System;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Candles;

public sealed class OminousCandleBlock : CandleStackBlock, IEntityBlock
{
    private const int LightPerCandle = 2;
    private const double DriftSpeed = 0.014;
    private const double DriftHeight = 0.25;
    private const double FlameHeight = 0.5;

    internal OminousCandleBlock(CandleColour colour) : base(colour)
    {
        BlockEntity = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Candles, 1));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightCandles.OminousType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override int GetLightEmission(BlockState state) => LightPerCandle * state.GetValue(Candles);

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) =>
        base.TestUse(level, pos, state, player) || CanSnuff(player, player.GetMainHandItem());

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!CanSnuff(player, player.GetItemInHand(hand)))
            return base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide);
        if (!level.IsClientSide)
            CandleFlames.Extinguish(level, pos, Colour.Candle.DefaultBlockState
                .SetValue(Candles, state.GetValue(Candles)).SetValue(CandleBlock.Lit, true));
        return true;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        Vector3d[] flames = CandleLayout.GetFlames(state.GetValue(Candles));
        for (int i = 0; i < flames.Length; ++i)
            CandleFlames.Flicker(level, pos.X + flames[i].X,
                pos.Y + FlameHeight + GetDrift(level.GetGameTime(), pos, i), pos.Z + flames[i].Z,
                CandleLighting.Ominous, random);
    }

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Candles }, 1);

    internal static double GetDrift(double time, BlockPos pos, int candle)
    {
        double slow = time * DriftSpeed;
        int phase = candle + 1;
        double sway = Math.Sin(slow * 7.0 + pos.X * phase) + Math.Sin(slow * 4.2 + pos.Y * phase) +
                      Math.Sin(slow * 3.0 + pos.Z * phase);
        return (sway / 4.0 * 0.5 + 0.5) * DriftHeight;
    }

    private static bool CanSnuff(Player player, ItemInstance held) => held.IsEmpty() && player.Abilities.MayBuild;
}
