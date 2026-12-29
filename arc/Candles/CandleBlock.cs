using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Candles;

public sealed class CandleBlock : CandleStackBlock, ILightable
{
    private const int LightPerCandle = 3;

    internal CandleBlock(CandleColour colour) : base(colour)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Candles, 1).SetValue(Lit, false));
    }

    internal static AbstractProperty<bool> Lit { get; } = (AbstractProperty<bool>)BooleanProperty.Create("lit");

    public override int GetLightEmission(BlockState state) =>
        state.GetValue(Lit) ? LightPerCandle * state.GetValue(Candles) : 0;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) =>
        base.TestUse(level, pos, state, player) ||
        CandleFlames.CanTend(level, pos, state, player, player.GetMainHandItem());

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide) =>
        base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide) ||
        CandleFlames.Tend(level, pos, state, player, player.GetItemInHand(hand));

    public override void OnProjectileHit(Level level, BlockState state, HitResult hit, Entity projectile) =>
        CandleFlames.Catch(level, hit.AsBlockPos, state, projectile);

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random) =>
        CandleFlames.Drown(level, pos, state);

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random) =>
        CandleFlames.Animate(level, pos, state, random);

    public override BlockStateDefinition CreateBlockStateDefinition() => new(this, new Property[] { Candles, Lit }, 2);

    CandleLighting ILightable.GetLighting(BlockState state) =>
        state.GetValue(Lit) ? CandleLighting.Normal : CandleLighting.None;

    BlockState ILightable.WithLighting(BlockState state, CandleLighting lighting) =>
        state.SetValue(Lit, lighting != CandleLighting.None);

    Vector3d[] ILightable.GetFlames(BlockState state) => CandleLayout.GetFlames(state.GetValue(Candles));
}
