using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Bushes;

internal static class BushSnow
{
    internal const int MostLayers = 8;
    private const int MeltingLight = 11;
    private const double Reach = 6.0;

    internal static IntegerProperty Layers { get; } =
        (IntegerProperty)IntegerProperty.Create("layers", 0, MostLayers);

    internal static int LayersOf(BlockState state) => state.GetValue(Layers);

    internal static double HeightOf(BlockState state) => LayersOf(state) / (double)MostLayers;

    internal static bool IsSnow(BlockState state) => state.GetBlock() == GameBlocks.Snow;

    internal static BlockState MakeSnow(int layers)
    {
        return GameBlocks.Snow.DefaultBlockState.SetValue(SnowLayerBlock.Layers, layers);
    }

    internal static bool CanLieAt(Level level, BlockPos pos) => GameBlocks.Snow.MayPlace(level, pos);

    internal static void Melt(Level level, BlockPos pos, BlockState bush)
    {
        int layers = LayersOf(bush);
        if (layers is 0 or MostLayers || level.GetBrightness(LightLayerVariety.Block, pos) <= MeltingLight)
            return;
        GameBlocks.Snow.SpawnResources(level, pos, MakeSnow(layers), 0);
        level.SetBlock(pos, bush.SetValue(Layers, 0), Block.UpdateClients, false);
    }

    internal static void Slide(Level level, BlockPos pos, BlockState bush)
    {
        if (LayersOf(bush) == 0 || CanLieAt(level, pos))
            return;
        level.SetBlock(pos, bush.SetValue(Layers, 0), Block.UpdateClients, false);
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(MakeSnow(1)));
    }

    internal static bool IsBrokenApart(BlockState bush, Player player) => LayersOf(bush) > 0 && !player.IsSneaking();

    internal static void BreakApart(Level level, BlockPos pos, BlockState bush, Player player)
    {
        HitResult hit = player.Pick(Reach, 1.0f);
        bool hitsSnow = hit != null && hit.Type == HitResultType.Block &&
                        hit.Location.Y - pos.Y <= HeightOf(bush);
        BlockState left = hitsSnow ? bush.SetValue(Layers, 0) : MakeSnow(LayersOf(bush));
        level.SetBlock(pos, left, Block.UpdateAll, false);
    }
}
