using Arc;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(PistonMovingBlockEntity))]
public static class PistonBounceHooks
{
    [WrapCall("MoveCollidedEntities", "BlockState::GetBlock", ExpectedMatches = 1)]
    public static bool Pushing(BlockState state, ref Block result) => PistonGripHooks.Replace(state, ref result);
}
