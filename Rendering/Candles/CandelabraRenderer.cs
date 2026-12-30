using ArcTwilightForest.Candles;
using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Candles;

internal sealed class CandelabraRenderer : BlockEntityRenderer
{
    private const float CandleHeight = 0.44f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not CandelabraBlock || blockEntity is not CandelabraEntity holder)
            return;
        bool isLit = state.GetValue(CandleLighting.Property) == CandleLighting.Normal;
        for (int place = 0; place < CandelabraBlock.Places; ++place)
            Draw(holder.GetCandle(place), isLit, x, y, z, state.GetValue(CandelabraBlock.OnWall),
                state.GetValue(CandelabraBlock.Facing), place);
    }

    internal static void Draw(CandleColour candle, bool isLit, double x, double y, double z, bool onWall,
        Direction facing, int place)
    {
        if (candle == null)
            return;
        Vector3d spot = CandelabraShapes.GetPlace(onWall, facing, place);
        DrawnCandles.Draw(candle, 1, isLit, (float)(x + spot.X - 0.5), (float)y + CandleHeight,
            (float)(z + spot.Z - 0.5));
    }
}
