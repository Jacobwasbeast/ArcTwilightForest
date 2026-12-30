using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Trees;

public class TwilightLeafBlock : LeafBlock
{
    private const int PersistentBit = 4;
    private const int CheckBit = 8;

    private readonly Predicate<Block> _isHeldBy;

    internal TwilightLeafBlock() : this(LeafSupport.IsLog)
    {
    }

    internal TwilightLeafBlock(Predicate<Block> isHeldBy) : base(PlanksBlockVariant.Oak)
    {
        _isHeldBy = isHeldBy;
        ByWood[PlanksBlockVariant.Oak.Data] = GameBlocks.OakLeaves;
        RegisterDefaultState(DefaultBlockState.SetValue(CheckDecay, false));
    }

    private static bool IsFancy => GameBlocks.OakLeaves.IgnoreSimilarity;

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || !ShouldBlockTick(level, pos, state) ||
            !level.HasChunksAt(pos, LeafSupport.Reach))
            return;
        if (LeafSupport.IsHeld(level, pos, _isHeldBy))
            level.SetBlock(pos, state.SetValue(CheckDecay, false), UpdateInvisible, false);
        else
            Die(level, pos);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Decayable, false);
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Decayable, (data & PersistentBit) == 0)
            .SetValue(CheckDecay, (data & CheckBit) != 0);
    }

    public override bool IsSolidRender(BlockState state) => !IsFancy;

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos,
        Direction direction)
    {
        if (!IsFancy && levelSource.GetBlockState(pos.Relative(direction)).GetBlock() is LeafBlock)
            return false;
        return BlockShouldRenderFace(state, levelSource, pos, direction);
    }
}
