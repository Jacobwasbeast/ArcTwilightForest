using ArcTwilightForest.Candles;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class FoyerShelf : TowerPart
{
    private const int Finds = 5;
    private const int Sights = 5;
    private const int ChestRoll = 4;
    private const int CandelabraRoll = 3;
    private const int SkullCandleRoll = 3;
    private const int MostCandles = 3;
    private const int SkullTurn = 7;
    private const int SkullTurnSpread = 3;

    internal FoyerShelf(JoinedTemplate join) : base(join, PartRole.Plain, TowerMasonry.Aged)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        BlockPos pos = Join.Source.Pos;
        if (!canvas.Clip.IsInside(pos))
            return;
        Random random = canvas.Random;
        bool isUnderCarving = canvas.Level.GetBlockState(pos.Above()).GetBlock() == GameBlocks.ChiseledStoneBricks;
        int roll = random.NextInt(Finds) - (isUnderCarving ? 1 : 0);
        if (roll == ChestRoll)
            PlaceChest(canvas, pos);
        else if (roll == CandelabraRoll)
            PlaceCandelabra(canvas, pos);
        else
            PlaceSmallThing(canvas, random, pos);
    }

    private void PlaceChest(PieceCanvas canvas, BlockPos pos)
    {
        Direction front = Turn(Direction.South);
        canvas.PlaceChest(TowerLoot.Foyer, front, pos);
        canvas.Put(GameBlocks.StoneBrickStairs.DefaultBlockState.SetValue(StairBlock.Facing, front)
            .SetValue(StairBlock.Half, StairBlockHalf.Top), pos.Above());
    }

    private void PlaceCandelabra(PieceCanvas canvas, BlockPos pos)
    {
        BlockState state = TwilightCandles.Candelabra.DefaultBlockState
            .SetValue(CandelabraBlock.Facing, Turn(Direction.North))
            .SetValue(CandleLighting.Property, CandleLighting.Dim);
        canvas.Put(state, pos);
        if (canvas.Level.GetBlockEntity(pos) is not CandelabraEntity holder)
            return;
        for (int place = 0; place < CandelabraBlock.Places; ++place)
            holder.SetCandle(place, CandleColour.Get(0));
        CandelabraBlock.ShowCandles(canvas.Level, pos, state, holder);
    }

    private void PlaceSmallThing(PieceCanvas canvas, Random random, BlockPos pos)
    {
        var spot = new FurnitureSpot(canvas, pos, Turn(Direction.South));
        int roll = random.NextInt(Sights);
        int turn = SkullTurn + random.NextInt(SkullTurnSpread);
        int count = 1 + random.NextInt(MostCandles);
        if (roll == SkullCandleRoll)
            RoomLights.PutSkullCandles(spot, RoomLights.Skeleton, count, turn);
        else if (roll is 1 or 2)
            RoomLights.PutSkull(spot, RoomLights.Skeleton, turn);
        else
            RoomLights.PutCandles(spot, RoomLights.PlainCandle, count);
    }
}
