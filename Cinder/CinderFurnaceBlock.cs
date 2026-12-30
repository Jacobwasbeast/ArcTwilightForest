using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Cinder;

public sealed class CinderFurnaceBlock : AbstractFurnaceBlock
{
    private const int Glow = 15;
    private const double FlameSpread = 0.6;
    private const double FlameHeight = 0.5625;
    private const double FaceOffset = 0.52;

    internal CinderFurnaceBlock() : base(FurnaceBlockEntityKind.Furnace)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => TwilightCinders.FurnaceType.Instantiate();

    public override int GetLightEmission(BlockState state) => Glow;

    public override bool TestUse() => false;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => false;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide) => false;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => null;

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        base.AnimateTick(state, level, pos, random);
        if (!state.GetValue(Lit))
            return;
        Direction facing = state.GetValue(Facing());
        double side = (random.NextDouble() - 0.5) * FlameSpread;
        double x = facing.Axis == DirectionAxis.X ? facing.StepX * FaceOffset : side;
        double z = facing.Axis == DirectionAxis.Z ? facing.StepZ * FaceOffset : side;
        level.AddParticle(ParticleType.ParticleFlame, pos.X + 0.5 + x, pos.Y + random.NextDouble() * FlameHeight,
            pos.Z + 0.5 + z, 0.0, 0.0, 0.0, System.Array.Empty<int>());
    }
}
