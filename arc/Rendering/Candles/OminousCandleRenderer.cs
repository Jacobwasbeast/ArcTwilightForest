using ArcTwilightForest.Candles;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;

namespace ArcTwilightForest.Rendering.Candles;

internal sealed class OminousCandleRenderer : BlockEntityRenderer
{
    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not OminousCandleBlock candle)
            return;
        Vector3d[] places = CandleLayout.GetFlames(state.GetValue(CandleStackBlock.Candles));
        double time = blockEntity.Level.GetGameTime() + (double)a;
        for (int i = 0; i < places.Length; ++i)
            DrawnCandles.Draw(candle.Colour, 1, true, (float)(x + places[i].X - 0.5),
                (float)(y + OminousCandleBlock.GetDrift(time, blockEntity.Pos, i)), (float)(z + places[i].Z - 0.5));
    }
}
