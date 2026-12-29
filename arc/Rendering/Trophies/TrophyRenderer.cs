using ArcTwilightForest.Trophies;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class TrophyRenderer : BlockEntityRenderer
{
    private const long ClockSpan = 1 << 20;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is TrophyBlock trophy)
            TrophyRendering.Find(trophy.Kind).DrawBlock(state, (float)x, (float)y, (float)z,
                blockEntity.Level.GetGameTime() % ClockSpan + a);
    }
}
