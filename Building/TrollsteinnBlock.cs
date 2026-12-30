using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Building;

public sealed class TrollsteinnBlock : Block
{
    private const int DarkestLit = 8;
    private const double Surface = 0.5625;
    private const double Red = 0.25;
    private const double Blue = 0.5;

    private static readonly BooleanProperty[] s_lit =
    {
        MakeLit("down"), MakeLit("up"), MakeLit("north"), MakeLit("south"), MakeLit("west"), MakeLit("east")
    };

    internal TrollsteinnBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any();
        foreach (BooleanProperty lit in s_lit)
            state = state.SetValue(lit, false);
        RegisterDefaultState(state);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Light(DefaultBlockState, level, pos);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        BlockState lit = Light(state, level, pos);
        if (lit != state)
            level.SetBlockAndUpdate(pos, lit);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        int peak = 0;
        foreach (Direction side in Direction.Values)
            peak = Math.Max(peak, level.GetRawBrightness(pos.Relative(side)));
        return peak;
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (!random.NextBoolean())
            return;
        foreach (Direction side in Direction.Values)
        {
            BlockPos next = pos.Relative(side);
            if (level.IsSolidRender(next) || level.GetRawBrightness(next) >= DarkestLit)
                continue;
            level.AddParticle(ParticleType.ParticleRedDust, pos.X + Spot(side.StepX, random),
                pos.Y + Spot(side.StepY, random), pos.Z + Spot(side.StepZ, random), Red, 0.0, Blue,
                Array.Empty<int>());
        }
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, Array.ConvertAll(s_lit, lit => (Property)lit), (uint)s_lit.Length);
    }

    private static double Spot(int step, Random random)
    {
        return step == 0 ? random.NextFloat() : 0.5 + Surface * step;
    }

    private static BlockState Light(BlockState state, Level level, BlockPos pos)
    {
        foreach (Direction side in Direction.Values)
            state = state.SetValue(s_lit[side.Data3D], level.GetRawBrightness(pos.Relative(side)) >= DarkestLit);
        return state;
    }

    private static BooleanProperty MakeLit(string name) => (BooleanProperty)BooleanProperty.Create(name);
}
