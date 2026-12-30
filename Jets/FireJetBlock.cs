using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Jets;

public class FireJetBlock : Block, IEntityBlock
{
    private const int Glow = 15;
    private const int LavaTries = 3;

    internal FireJetBlock(Material material, MaterialColor color) : base(material, color)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Phase, JetPhase.Idle));
    }

    internal static EnumProperty<JetPhase> Phase { get; } = new("state", typeof(JetPhase), JetPhase.All);

    internal virtual JetPhase PhaseAfterFlame => JetPhase.Idle;

    public BlockEntity NewBlockEntity(Level level, int data) => TwilightJets.JetType.Instantiate();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override int GetLightEmission(BlockState state) => state.GetValue(Phase) == JetPhase.Flame ? Glow : 0;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type)
    {
        return state.GetValue(Phase) == JetPhase.Idle && base.IsPathfindable(state, levelSource, pos, type);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || state.GetValue(Phase) != JetPhase.Idle)
            return;
        BlockPos lava = pos.Below();
        for (int i = 0; i < LavaTries && !IsLava(level, lava); ++i)
            lava = pos.Offset(random.NextInt(3) - 1, -1, random.NextInt(3) - 1);
        if (!IsLava(level, lava))
            return;
        level.SetBlockAndUpdate(lava, GameBlocks.Air.DefaultBlockState);
        level.SetBlockAndUpdate(pos, state.SetValue(Phase, JetPhase.Popping));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Phase }, 1);
    }

    private static bool IsLava(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetMaterial() == Material.Lava;
    }
}
