using Arc;
using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(NaturalMobSpawner))]
public static class AnywhereSpawnHooks
{
    [Inject("IsSpawnPositionOk", At.Head)]
    public static void CheckingPosition(SpawnPlacementType placementType, Level level, BlockPos pos, int xSize,
        int zSize, ref CallbackInfo ci, ref bool result)
    {
        if (placementType != TwilightAnimals.Anywhere)
            return;
        result = level.HasChunkAt(pos) && NaturalMobSpawner.IsValidEmptySpawnBlock(level.GetBlockState(pos)) &&
                 NaturalMobSpawner.IsValidEmptySpawnBlock(level.GetBlockState(pos.Above()));
        ci.Cancel();
    }
}
