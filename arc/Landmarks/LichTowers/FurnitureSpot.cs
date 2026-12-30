using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal readonly record struct FurnitureSpot(PieceCanvas Canvas, BlockPos Pos, Direction Facing)
{
    internal Random Random => Canvas.Random;
    internal FurnitureSpot Above => this with { Pos = Pos.Above() };

    internal void Put(BlockState state) => Canvas.Put(state, Pos);

    internal void PutTurned(BlockState state) =>
        Put(state.GetBlock().Rotate(state, QuarterTurns.Between(Direction.North, Facing)));
}
