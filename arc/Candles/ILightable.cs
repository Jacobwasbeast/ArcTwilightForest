using ArcTwilightForest.Geometry;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Candles;

internal interface ILightable
{
    CandleLighting GetLighting(BlockState state);

    BlockState WithLighting(BlockState state, CandleLighting lighting);

    Vector3d[] GetFlames(BlockState state);
}
