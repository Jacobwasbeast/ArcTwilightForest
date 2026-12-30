using Arc;
using ArcTwilightForest.Shelves;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(FireBlock))]
public static class ShelfFireHooks
{
    [Inject("CheckBurnOut", At.Invoke, Target = "Level::SetBlock")]
    [Inject("CheckBurnOut", At.Invoke, Target = "Level::RemoveBlock")]
    public static void Release(FireBlock self, Level level, BlockPos pos, int odds, Random random, int age,
        ref CallbackInfo ci) => ChiseledShelfBlock.Burn(level, pos);
}
