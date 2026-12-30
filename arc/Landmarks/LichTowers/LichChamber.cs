using System;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class LichChamber : TowerPart
{
    private const int PaintingTries = 3;
    private const int PaintingOdds = 3;
    private const int Candles = 20;
    private const int CandleHeight = 9;
    private const int CandleRise = 3;
    private const float NearestCandle = 7.0f;
    private const float CandleSpread = 4.0f;

    internal LichChamber(JoinedTemplate join) : base(join, PartRole.Plain, TowerMasonry.Aged)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        BlockPos center = Join.Source.Pos.Above(CandleHeight);
        var random = new Random(Mth.GetSeed(center.X, center.Y, center.Z));
        BlockState candle = TwilightRegistry.FindBlock(RoomLights.PlainCandle).DefaultBlockState
            .SetValue(CandleBlock.Lit, true);
        float angle = 0.0f;
        for (int i = 0; i < Candles; ++i)
        {
            angle += random.NextFloat();
            float range = NearestCandle + random.NextFloat() * CandleSpread;
            BlockPos pos = center.Offset((int)MathF.Round(MathF.Cos(angle) * range), random.NextInt(CandleRise),
                (int)MathF.Round(MathF.Sin(angle) * range));
            if (canvas.Clip.IsInside(pos) && canvas.Level.IsEmptyBlock(pos) && canvas.Level.IsEmptyBlock(pos.Below()))
                canvas.Put(candle, pos);
        }
    }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
        TowerPaintings.Hang(canvas, marker, pos, Rotation, PaintingTries, PaintingOdds);
    }
}
