using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Bushes;

public sealed class DarkTowerBerryBushBlock : BerryBushBlock
{
    private static readonly Tag<Block> s_soils =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":dark_tower_berry_bushes_survive"));
    private static readonly Tag<Block> s_poisons =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":dark_tower_berry_bushes_die"));

    internal DarkTowerBerryBushBlock(string berries) : base(berries)
    {
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (IsDying(level, pos))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (IsDying(level, pos))
            level.DestroyBlock(pos, true);
    }

    protected override bool CanStandOn(Block soil) => s_soils.Contains(soil);

    protected override bool CanGrowAt(Level level, BlockPos pos, BlockState state)
    {
        return base.CanGrowAt(level, pos, state) && BushSnow.LayersOf(state) == 0;
    }

    private static bool IsDying(Level level, BlockPos pos) => s_poisons.Contains(level.GetBlock(pos.Below()));
}
