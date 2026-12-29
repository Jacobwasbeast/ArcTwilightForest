using ArcTwilightForest.Candles;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Candles;

internal sealed class SkullCandleRenderer : BlockEntityRenderer
{
    private const float DegreesPerTurn = 360.0f / 16.0f;
    private const float FloorLift = (float)StandingSkullCandleBlock.CandleLift;
    private const float WallLift = (float)WallSkullCandleBlock.CandleLift;
    private const float WallReach = (float)WallSkullCandleBlock.CandleReach;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        BlockState state = blockEntity.Level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not SkullCandleBlock skull || blockEntity is not SkullCandleEntity holder)
            return;
        bool onWall = skull is WallSkullCandleBlock;
        Direction side = onWall ? state.GetValue(WallSkullCandleBlock.Facing) : Direction.UP;
        float turn = onWall ? 0.0f : state.GetValue(SkullBlock.Rotation) * DegreesPerTurn;
        SkullBlockRenderer.Instance.RenderSkull((float)x, (float)y, (float)z, side, turn, 0.0f, skull.Kind.Type,
            breakProgress, 0.0f, useDisplayList);
        DrawnCandles.Draw(holder.Colour, state.GetValue(SkullCandleBlock.Candles),
            state.GetValue(CandleLighting.Property) != CandleLighting.None, (float)x - side.StepX * WallReach,
            (float)y + (onWall ? WallLift : FloorLift), (float)z - side.StepZ * WallReach);
    }
}
