using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class TowerBase : TowerPart
{
    private const string CandleMarker = "candle:2";
    private const int GrandCandles = 3;
    private const int CandleOdds = 3;
    private const int MostCandles = 2;
    private const int Headroom = 30;

    internal TowerBase(JoinedTemplate join)
        : base(join, Raise(join.Spot.Box), new PartRole(1, BeardKind.Box, 1, PartRole.IndoorSpawns), TowerMasonry.Base)
    {
    }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        var spot = new FurnitureSpot(canvas, pos, Facing);
        if (marker == CandleMarker)
            RoomLights.PutCandles(spot, RoomLights.PlainCandle, GrandCandles);
        else if (canvas.Random.NextInt(CandleOdds) == 0)
            RoomLights.PutCandles(spot, RoomLights.PlainCandle, 1 + canvas.Random.NextInt(MostCandles));
    }

    private static BoundingBox Raise(BoundingBox box) =>
        new(box.X0, box.Y0, box.Z0, box.X1, box.Y1 + Headroom, box.Z1);
}
