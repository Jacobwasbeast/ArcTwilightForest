using Arc;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone.Pistons;
using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PistonStructureResolver))]
public static class PistonGripHooks
{
    internal static bool Replace(BlockState state, ref Block result)
    {
        if (state.GetBlock() is not MazeSlimeBlock)
            return true;
        result = GameBlocks.SlimeBlock;
        return false;
    }

    [Inject("IsSticky", At.Return)]
    public static void Feeling(Block block, ref CallbackInfo ci, ref bool result)
    {
        result |= block is MazeSlimeBlock;
    }

    [Inject("CanStickToEachOther", At.Return)]
    public static void Joining(Block first, Block second, ref CallbackInfo ci, ref bool result)
    {
        if (first is MazeSlimeBlock || second is MazeSlimeBlock)
            result = MazeSlimeBlock.Grips(first) && MazeSlimeBlock.Grips(second);
    }

    [WrapCall("Resolve", "BlockState::GetBlock", ExpectedMatches = 1)]
    public static bool Branching(BlockState state, ref Block result) => Replace(state, ref result);
}
